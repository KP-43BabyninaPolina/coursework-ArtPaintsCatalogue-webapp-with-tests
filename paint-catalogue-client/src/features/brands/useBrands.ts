import { useCallback, useEffect, useRef, useState } from 'react';
import { brandsApi } from '../../api/brandsApi';
import type { BrandCreateDto, BrandOutputDto } from '../../types/dto';

/**
 * Encapsulates state management and Fetch API operations for art paint brands.
 */
export function useBrands() {
    const [brands, setBrands] = useState<BrandOutputDto[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [submitting, setSubmitting] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);
    const [successMessage, setSuccessMessage] = useState<string | null>(null);

    const [editingBrand, setEditingBrand] = useState<BrandOutputDto | null>(null);
    const [inspectedBrand, setInspectedBrand] = useState<BrandOutputDto | null>(null);
    const brandsLoadRequest = useRef(0);

    const clearFeedback = useCallback(() => {
        setError(null);
        setSuccessMessage(null);
    }, []);

    const loadBrands = useCallback(async () => {
        const requestId = ++brandsLoadRequest.current;
        setLoading(true);
        setError(null);
        try {
            const data = await brandsApi.getAll();
            if (requestId === brandsLoadRequest.current) {
                setBrands(data);
            }
        } catch (err: unknown) {
            if (requestId === brandsLoadRequest.current) {
                setError(err instanceof Error ? err.message : 'Failed to load brands.');
            }
        } finally {
            if (requestId === brandsLoadRequest.current) {
                setLoading(false);
            }
        }
    }, []);

    useEffect(() => {
        void loadBrands();
    }, [loadBrands]);

    const startEdit = (brand: BrandOutputDto) => {
        clearFeedback();
        setEditingBrand(brand);
    };

    const cancelEdit = () => {
        setEditingBrand(null);
    };

    const saveBrand = async (dto: BrandCreateDto, editingId: number | null): Promise<boolean> => {
        clearFeedback();
        setSubmitting(true);

        try {
            if (editingId !== null) {
                const updated = await brandsApi.update(editingId, dto);
                brandsLoadRequest.current += 1;
                setLoading(false);
                setBrands((prev) => prev.map((b) => (b.id === editingId ? updated : b)));
                if (inspectedBrand?.id === editingId) {
                    setInspectedBrand(updated);
                }
                setEditingBrand(null);
                setSuccessMessage(`Brand #${updated.id} ("${updated.name}") updated successfully.`);
            } else {
                const created = await brandsApi.create(dto);
                brandsLoadRequest.current += 1;
                setLoading(false);
                setBrands((prev) => [...prev, created]);
                setSuccessMessage(`Brand #${created.id} ("${created.name}") created successfully.`);
            }
            return true;
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to save brand.');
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

    const executeDeleteBrandById = async (brand: BrandOutputDto) => {
        clearFeedback();
        try {
            await brandsApi.deleteById(brand.id);
            brandsLoadRequest.current += 1;
            setLoading(false);
            setBrands((prev) => prev.filter((b) => b.id !== brand.id));
            if (editingBrand?.id === brand.id) {
                setEditingBrand(null);
            }
            if (inspectedBrand?.id === brand.id) {
                setInspectedBrand(null);
            }
            setSuccessMessage(`Brand "${brand.name}" deleted.`);
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to delete brand.');
        }
    };

    const deleteBrandById = (brand: BrandOutputDto) => {
        setPendingConfirm({
            message: `Delete brand "${brand.name}" (ID: ${brand.id})?`,
            onConfirm: () => executeDeleteBrandById(brand),
        });
    };

    const executeDeleteAllBrands = async () => {
        clearFeedback();
        try {
            await brandsApi.deleteAll();
            brandsLoadRequest.current += 1;
            setLoading(false);
            setBrands([]);
            setInspectedBrand(null);
            setEditingBrand(null);
            setSuccessMessage('All brands have been deleted.');
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to delete all brands.');
        }
    };

    const deleteAllBrands = () => {
        setPendingConfirm({
            message: 'Are you sure you want to delete ALL brands?',
            onConfirm: executeDeleteAllBrands,
        });
    };

    return {
        brands,
        loading,
        submitting,
        error,
        setError,
        successMessage,
        clearFeedback,
        editingBrand,
        startEdit,
        cancelEdit,
        inspectedBrand,
        setInspectedBrand,
        loadBrands,
        saveBrand,
        pendingConfirm,
        confirmPendingAction,
        cancelConfirm,
        deleteBrandById,
        deleteAllBrands,
    };
}