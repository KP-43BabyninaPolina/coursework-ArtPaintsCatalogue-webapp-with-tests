import { pigmentsApi } from '../../api/pigmentsApi';
import { ConfirmDialog } from '../../components/ConfirmDialog';
import { FeedbackBanner } from '../../components/FeedbackBanner';
import { LookupByIdCard } from '../../components/LookupByIdCard';
import { PigmentForm } from './PigmentForm';
import { PigmentsTable } from './PigmentsTable';
import { usePigments } from './usePigments';

interface PigmentsSectionProps {
    onViewPigmentPaints: (pigmentId: number) => void;
}

/**
 * Composes the Pigments tab from its form, lookup card, and catalogue table.
 */
export function PigmentsSection({ onViewPigmentPaints }: Readonly<PigmentsSectionProps>) {
    const {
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
    } = usePigments();

    return (
        <section className="section-container">
            <FeedbackBanner error={error} successMessage={successMessage} />

            <div className="grid-two-columns">
                <PigmentForm
                    key={editingPigment?.id ?? 'create'}
                    initialPigment={editingPigment}
                    submitting={submitting}
                    onSubmit={savePigment}
                    onCancelEdit={cancelEdit}
                />

                <LookupByIdCard
                    title="Find Pigment by ID"
                    placeholder="Enter Pigment ID..."
                    buttonLabel="Get Pigment"
                    entityLabel="Pigment"
                    item={inspectedPigment}
                    onItemChange={setInspectedPigment}
                    onLookup={pigmentsApi.getById}
                    onError={setError}
                    onClearFeedback={clearFeedback}
                    renderDetails={(pigment, onClose) => (
                        <div className="details-box">
                            <div className="details-header">
                                <strong>#{pigment.id} — {pigment.code}: {pigment.name}</strong>
                                <button type="button" className="btn-link" onClick={onClose}>
                                    Close
                                </button>
                            </div>
                            <p>
                                <strong>Origin:</strong>{' '}
                                <span className={`badge ${pigment.isNatural ? 'badge-natural' : 'badge-synthetic'}`}>
                                    {pigment.isNatural ? 'Natural' : 'Synthetic'}
                                </span>
                            </p>
                        </div>
                    )}
                />
            </div>

            <PigmentsTable
                pigments={pigments}
                loading={loading}
                onRefresh={() => loadPigments()}
                onDeleteAll={deleteAllPigments}
                onViewPigmentPaints={onViewPigmentPaints}
                onEdit={startEdit}
                onDeleteById={deletePigmentById}
            />

            <ConfirmDialog
                isOpen={pendingConfirm !== null}
                title="Warning"
                message={pendingConfirm?.message ?? ''}
                onConfirm={() => confirmPendingAction()}
                onCancel={cancelConfirm}
            />
        </section>
    );
}