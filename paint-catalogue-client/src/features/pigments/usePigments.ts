import { useCallback, useEffect, useState } from 'react';
import { pigmentsApi } from '../../api/pigmentsApi';
import type { PigmentCreateDto, PigmentOutputDto } from '../../types/dto';

/**
 * Encapsulates state management and Fetch API operations for pigments.
 */
export function usePigments() {
    const [pigments, setPigments] = useState<PigmentOutputDto[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [submitting, setSubmitting] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);
    const [successMessage, setSuccessMessage] = useState<string | null>(null);
    const [editingPigment, setEditingPigment] = useState<PigmentOutputDto | null>(null);
    const [inspectedPigment, setInspectedPigment] = useState<PigmentOutputDto | null>(null);

    const clearFeedback = useCallback(() => {
        setError(null);
        setSuccessMessage(null);
    }, []);

    const loadPigments = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setPigments(await pigmentsApi.getAll());
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to load pigments.');
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        void loadPigments();
    }, [loadPigments]);

    const startEdit = (pigment: PigmentOutputDto) => {
        clearFeedback();
        setEditingPigment(pigment);
    };

    const cancelEdit = () => setEditingPigment(null);

    const savePigment = async (dto: PigmentCreateDto, editingId: number | null): Promise<boolean> => {
        clearFeedback();
        setSubmitting(true);

        try {
            if (editingId !== null) {
                const updated = await pigmentsApi.update(editingId, dto);
                setPigments((previous) => previous.map((pigment) =>
                    pigment.id === editingId ? updated : pigment));
                if (inspectedPigment?.id === editingId) {
                    setInspectedPigment(updated);
                }
                setEditingPigment(null);
                setSuccessMessage(`Pigment #${updated.id} (${updated.code}) updated successfully.`);
            } else {
                const created = await pigmentsApi.create(dto);
                setPigments((previous) => [...previous, created]);
                setSuccessMessage(`Pigment #${created.id} (${created.code}) created successfully.`);
            }
            return true;
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to save pigment.');
            return false;
        } finally {
            setSubmitting(false);
        }
    };

    const [pendingConfirm, setPendingConfirm] = useState<{
        message: string;
        onConfirm: () => Promise<void>;
    } | null>(null);

    const cancelConfirm = () => setPendingConfirm(null);

    const confirmPendingAction = async () => {
        if (!pendingConfirm) {
            return;
        }
        const action = pendingConfirm.onConfirm;
        setPendingConfirm(null);
        await action();
    };

    const executeDeletePigmentById = async (pigment: PigmentOutputDto) => {
        clearFeedback();
        try {
            await pigmentsApi.deleteById(pigment.id);
            setPigments((previous) => previous.filter((item) => item.id !== pigment.id));
            if (editingPigment?.id === pigment.id) {
                setEditingPigment(null);
            }
            if (inspectedPigment?.id === pigment.id) {
                setInspectedPigment(null);
            }
            setSuccessMessage(`Pigment ${pigment.code} deleted.`);
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to delete pigment.');
        }
    };

    const deletePigmentById = (pigment: PigmentOutputDto) => {
        setPendingConfirm({
            message: `Delete pigment ${pigment.code} (ID: ${pigment.id})?`,
            onConfirm: () => executeDeletePigmentById(pigment),
        });
    };

    const executeDeleteAllPigments = async () => {
        clearFeedback();
        try {
            await pigmentsApi.deleteAll();
            setPigments([]);
            setEditingPigment(null);
            setInspectedPigment(null);
            setSuccessMessage('All pigments have been deleted.');
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to delete all pigments.');
        }
    };

    const deleteAllPigments = () => {
        setPendingConfirm({
            message: 'Are you sure you want to delete ALL pigments?',
            onConfirm: executeDeleteAllPigments,
        });
    };

    return {
        pigments,
        loading,
        submitting,
        error,
        setError,
        successMessage,
        clearFeedback,
        editingPigment,
        startEdit,
        cancelEdit,
        inspectedPigment,
        setInspectedPigment,
        loadPigments,
        savePigment,
        pendingConfirm,
        confirmPendingAction,
        cancelConfirm,
        deletePigmentById,
        deleteAllPigments,
    };
}