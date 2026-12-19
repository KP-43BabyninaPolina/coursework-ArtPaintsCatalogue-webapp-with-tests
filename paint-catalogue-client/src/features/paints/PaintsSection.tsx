import { paintsApi } from '../../api/paintsApi';
import { FeedbackBanner } from '../../components/FeedbackBanner';
import { LookupByIdCard } from '../../components/LookupByIdCard';
import { PaintForm } from './PaintForm';
import { PaintsTable } from './PaintsTable';
import { usePaints } from './usePaints';
import { ConfirmDialog } from "../../components/ConfirmDialog";

interface PaintsSectionProps {
    initialBrandFilter: number | null;
    onClearInitialBrandFilter: () => void;
    initialPigmentFilter: number | null;
    onClearInitialPigmentFilter: () => void;
}

/**
 * Composes the Paints tab from specialized form, lookup, and table components.
 */
export function PaintsSection({
                                  initialBrandFilter,
                                  onClearInitialBrandFilter,
                                  initialPigmentFilter,
                                  onClearInitialPigmentFilter,
                              }: Readonly<PaintsSectionProps>) {
    const {
        paints,
        brands,
        pigments,
        selectedBrandFilter,
        changeBrandFilter,
        selectedNaturalnessFilter,
        changeNaturalnessFilter,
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
        refreshData,
        savePaint,
        pendingConfirm,
        confirmPendingAction,
        cancelConfirm,
        deletePaintById,
        deleteAllPaints,
    } = usePaints(
        initialBrandFilter,
        onClearInitialBrandFilter,
        initialPigmentFilter,
        onClearInitialPigmentFilter,
    );

    const defaultBrandId = brands[0]?.id ?? 0;

    return (
        <section className="section-container">
            <FeedbackBanner error={error} successMessage={successMessage} />

            <div className="grid-two-columns">
                <PaintForm
                    key={`${editingPaint?.id ?? 'create'}-${defaultBrandId}`}
                    brands={brands}
                    pigments={pigments}
                    defaultBrandId={defaultBrandId}
                    initialPaint={editingPaint}
                    submitting={submitting}
                    onSubmit={savePaint}
                    onCancelEdit={cancelEdit}
                />

                <LookupByIdCard
                    title="Find Paint by ID"
                    placeholder="Enter Paint ID..."
                    buttonLabel="Get Paint"
                    entityLabel="Paint"
                    item={inspectedPaint}
                    onItemChange={setInspectedPaint}
                    onLookup={paintsApi.getById}
                    onError={setError}
                    onClearFeedback={clearFeedback}
                    renderDetails={(paint, onClose) => (
                        <div className="details-box">
                            <div className="details-header">
                                <strong>
                                    #{paint.id} — {paint.fullTitle}
                                </strong>
                                <button type="button" className="btn-link" onClick={onClose}>
                                    Close
                                </button>
                            </div>
                            <p>
                                <strong>Brand:</strong> {paint.brand.name} (ID: {paint.brand.id})
                            </p>
                            <p>
                                <strong>Color:</strong> #{paint.colorCode} {paint.colorName}
                            </p>
                            <p>
                                <strong>Specs:</strong> {paint.type}, {paint.transparency}, Lightfastness{' '}
                                {paint.lightfastness}/5
                            </p>
                            <p>
                                <strong>Package & Price:</strong> {paint.volume} ml — {paint.price.toFixed(2)} UAH
                            </p>
                            <div className="ingredient-details">
                                <strong>Pigments:</strong>
                                {paint.ingredients.length === 0 ? (
                                    <span className="muted-text"> No pigments recorded.</span>
                                ) : (
                                    <ul className="ingredient-details-list">
                                        {[...paint.ingredients]
                                            .sort((a, b) => Number(b.isPrimary) - Number(a.isPrimary) || a.code.localeCompare(b.code))
                                            .map((ingredient) => (
                                                <li key={ingredient.pigmentId} data-testid={`paint-detail-pigment-${ingredient.pigmentId}`}>
                                                    <span className={`badge ${ingredient.isPrimary ? 'badge-primary' : 'badge-pigment'}`}>
                                                        {ingredient.code} — {ingredient.name}
                                                    </span>
                                                    {ingredient.isPrimary && (
                                                        <span className="badge badge-primary">Primary</span>
                                                    )}
                                                    {ingredient.isNatural && (
                                                        <span className="badge badge-natural">Natural</span>
                                                    )}
                                                </li>
                                            ))}
                                    </ul>
                                )}
                            </div>
                        </div>
                    )}
                />
            </div>

            <PaintsTable
                paints={paints}
                brands={brands}
                selectedNaturalnessFilter={selectedNaturalnessFilter}
                selectedBrandFilter={selectedBrandFilter}
                loading={loading}
                onFilterChange={changeBrandFilter}
                onNaturalnessFilterChange={changeNaturalnessFilter}
                onRefresh={() => refreshData()}
                onDeleteAll={deleteAllPaints}
                onEdit={startEdit}
                onDeleteById={deletePaintById}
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