import { useCallback, useEffect, useState } from 'react';
import { brandsApi } from '../../api/brandsApi';
import { pigmentsApi } from '../../api/pigmentsApi';
import { paintsApi } from '../../api/paintsApi';
import type { BrandOutputDto, PaintCreateDto, PaintOutputDto, PigmentOutputDto } from '../../types/dto';

type NaturalnessFilter = 'all' | 'natural' | 'synthetic';

/**
 * Encapsulates state management, brand filtering, and Fetch API operations for paints.
 */
export function usePaints(
    initialBrandFilter: number | null,
    onClearInitialBrandFilter: () => void,
    initialPigmentFilter: number | null,
    onClearInitialPigmentFilter: () => void,
) {
    const [paints, setPaints] = useState<PaintOutputDto[]>([]);
    const [brands, setBrands] = useState<BrandOutputDto[]>([]);
    const [pigments, setPigments] = useState<PigmentOutputDto[]>([]);
    const [selectedBrandFilter, setSelectedBrandFilter] = useState<number | 'all'>(
        initialBrandFilter ?? 'all',
    );
    const [selectedPigmentFilter, setSelectedPigmentFilter] = useState<number | 'all'>(
        initialPigmentFilter ?? 'all',
    );
    const [selectedNaturalnessFilter, setSelectedNaturalnessFilter] = useState<NaturalnessFilter>('all');

    const [loading, setLoading] = useState<boolean>(true);
    const [submitting, setSubmitting] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);
    const [successMessage, setSuccessMessage] = useState<string | null>(null);

    const [editingPaint, setEditingPaint] = useState<PaintOutputDto | null>(null);
    const [inspectedPaint, setInspectedPaint] = useState<PaintOutputDto | null>(null);

    const clearFeedback = useCallback(() => {
        setError(null);
        setSuccessMessage(null);
    }, []);

    const loadData = useCallback(async (
        brandFilter: number | 'all',
        pigmentFilter: number | 'all',
    ) => {
        setLoading(true);
        setError(null);
        try {
            const [brandsData, pigmentsData, paintsData] = await Promise.all([
                brandsApi.getAll(),
                pigmentsApi.getAll(),
                brandFilter !== 'all'
                    ? brandsApi.getPaintsByBrandId(brandFilter)
                    : pigmentFilter !== 'all'
                        ? pigmentsApi.getPaintsByPigmentId(pigmentFilter)
                        : paintsApi.getAll(),
            ]);

            setBrands(brandsData);
            setPigments(pigmentsData);
            setPaints(paintsData);
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to load paints.');
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        if (initialBrandFilter !== null) {
            setSelectedBrandFilter(initialBrandFilter);
            setSelectedPigmentFilter('all');
        }
    }, [initialBrandFilter]);

    useEffect(() => {
        if (initialPigmentFilter !== null) {
            setSelectedPigmentFilter(initialPigmentFilter);
            setSelectedBrandFilter('all');
        }
    }, [initialPigmentFilter]);

    useEffect(() => {
        void loadData(selectedBrandFilter, selectedPigmentFilter);
    }, [loadData, selectedBrandFilter, selectedPigmentFilter]);

    const changeBrandFilter = (value: string) => {
        clearFeedback();
        if (initialBrandFilter !== null) {
            onClearInitialBrandFilter();
        }
        if (initialPigmentFilter !== null) {
            onClearInitialPigmentFilter();
        }
        setSelectedPigmentFilter('all');
        setSelectedBrandFilter(value === 'all' ? 'all' : Number.parseInt(value, 10));
    };

    const changeNaturalnessFilter = (value: string) => {
        setSelectedNaturalnessFilter(value as NaturalnessFilter);
    };

    const matchesCurrentFilters = (paint: PaintOutputDto) => {
        if (selectedBrandFilter !== 'all' && paint.brand.id !== selectedBrandFilter) {
            return false;
        }
        if (selectedPigmentFilter !== 'all' && !paint.ingredients.some((item) => item.pigmentId === selectedPigmentFilter)) {
            return false;
        }

        const isNatural = paint.ingredients.length > 0 && paint.ingredients.every((item) => item.isNatural);
        return selectedNaturalnessFilter === 'all' ||
            (selectedNaturalnessFilter === 'natural' ? isNatural : !isNatural);
    };

    const changeNaturalness = (value: string) => {
        clearFeedback();
        changeNaturalnessFilter(value);
    };

    const startEdit = (paint: PaintOutputDto) => {
        clearFeedback();
        setEditingPaint(paint);
    };

    const cancelEdit = () => {
        setEditingPaint(null);
    };

    const savePaint = async (dto: PaintCreateDto, editingId: number | null): Promise<boolean> => {
        clearFeedback();
        setSubmitting(true);

        try {
            if (editingId !== null) {
                const updated = await paintsApi.update(editingId, dto);
                setPaints((previous) => {
                    const remaining = previous.filter((paint) => paint.id !== editingId);
                    return matchesCurrentFilters(updated)
                        ? [...remaining, updated].sort((a, b) => a.id - b.id)
                        : remaining;
                });
                if (inspectedPaint?.id === editingId) {
                    setInspectedPaint(updated);
                }
                setEditingPaint(null);
                setSuccessMessage(`Paint #${updated.id} ("${updated.fullTitle}") updated successfully.`);
            } else {
                const created = await paintsApi.create(dto);
                if (matchesCurrentFilters(created)) {
                    setPaints((prev) => [...prev, created]);
                }
                setSuccessMessage(`Paint #${created.id} ("${created.fullTitle}") created successfully.`);
            }
            return true;
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to save paint.');
            return false;
        } finally {
            setSubmitting(false);
        }
    };
    
    const [pendingConfirm, setPendingConfirm] = useState<{
        message: string;
        onConfirm: () => Promise<void>;
    } | null>(null);

    const cancelConfirm = () => {
        setPendingConfirm(null);
    };

    const confirmPendingAction = async () => {
        if (!pendingConfirm) {
            return;
        }
        const action = pendingConfirm.onConfirm;
        setPendingConfirm(null);
        await action();
    };

    const executeDeletePaintById = async (paint: PaintOutputDto) => {
        clearFeedback();
        try {
            await paintsApi.deleteById(paint.id);
            setPaints((prev) => prev.filter((p) => p.id !== paint.id));
            if (editingPaint?.id === paint.id) {
                setEditingPaint(null);
            }
            if (inspectedPaint?.id === paint.id) {
                setInspectedPaint(null);
            }
            setSuccessMessage(`Paint "${paint.fullTitle}" deleted.`);
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to delete paint.');
        }
    };

    const deletePaintById = (paint: PaintOutputDto) => {
        setPendingConfirm({
            message: `Delete paint "${paint.fullTitle}" (ID: ${paint.id})?`,
            onConfirm: () => executeDeletePaintById(paint),
        });
    };

    const executeDeleteAllPaints = async () => {
        clearFeedback();
        try {
            await paintsApi.deleteAll();
            setPaints([]);
            setInspectedPaint(null);
            setEditingPaint(null);
            setSuccessMessage('All paints have been deleted.');
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to delete all paints.');
        }
    };

    const deleteAllPaints = () => {
        setPendingConfirm({
            message: 'Are you sure you want to delete ALL paints from the catalogue?',
            onConfirm: executeDeleteAllPaints,
        });
    };

    const visiblePaints = paints.filter(matchesCurrentFilters);

    return {
        paints: visiblePaints,
        brands,
        pigments,
        selectedBrandFilter,
        changeBrandFilter,
        selectedNaturalnessFilter,
        changeNaturalnessFilter: changeNaturalness,
        loading,
        submitting,
        error,
        setError,
        successMessage,
        clearFeedback,
        editingPaint,
        startEdit,
        cancelEdit,
        inspectedPaint,
        setInspectedPaint,
        refreshData: () => loadData(selectedBrandFilter, selectedPigmentFilter),
        savePaint,
        pendingConfirm,
        confirmPendingAction,
        cancelConfirm,
        deletePaintById,
        deleteAllPaints,
    };
}