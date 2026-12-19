import { useState, type SyntheticEvent } from 'react';
import type { PigmentCreateDto, PigmentOutputDto } from '../../types/dto';

interface PigmentFormProps {
    initialPigment: PigmentOutputDto | null;
    submitting: boolean;
    onSubmit: (dto: PigmentCreateDto, editingId: number | null) => Promise<boolean>;
    onCancelEdit: () => void;
}

const EMPTY_FORM: PigmentCreateDto = {
    code: '',
    name: '',
};

/**
 * Form component for creating or updating a pigment.
 */
export function PigmentForm({
                                  initialPigment,
                                  submitting,
                                  onSubmit,
                                  onCancelEdit,
                              }: Readonly<PigmentFormProps>) {
    const [formData, setFormData] = useState<PigmentCreateDto>(() =>
        initialPigment
            ? { code: initialPigment.code, name: initialPigment.name }
            : EMPTY_FORM,
    );
    const editingId = initialPigment?.id ?? null;

    const handleSubmit = async (event: SyntheticEvent<HTMLFormElement>) => {
        event.preventDefault();
        const succeeded = await onSubmit({
            code: formData.code.trim(),
            name: formData.name.trim(),
        }, editingId);
        if (succeeded && editingId === null) {
            setFormData(EMPTY_FORM);
        }
    };

    return (
        <div className="card">
            <h2>{editingId !== null ? `Edit Pigment #${editingId}` : 'Add New Pigment'}</h2>
            <form onSubmit={handleSubmit} className="form-stack" data-testid="pigment-form">
                <label className="form-field" htmlFor="pigment-code">
                    <span>Code *</span>
                    <input
                        id="pigment-code"
                        data-testid="pigment-code-input"
                        aria-label="C.I. pigment code"
                        type="text"
                        maxLength={6}
                        value={formData.code}
                        onChange={(event) => setFormData({ ...formData, code: event.target.value })}
                        placeholder="e.g. PB29 or NBr8"
                        required
                    />
                    <span className="form-hint">
                        C.I. (Color Index) code; a leading N automatically marks the pigment as Natural.
                    </span>
                </label>

                <label className="form-field" htmlFor="pigment-name">
                    <span>Name *</span>
                    <input
                        id="pigment-name"
                        data-testid="pigment-name-input"
                        aria-label="Pigment name"
                        type="text"
                        maxLength={50}
                        minLength={2}
                        value={formData.name}
                        onChange={(event) => setFormData({ ...formData, name: event.target.value })}
                        placeholder="e.g. Ultramarine Blue"
                        required
                    />
                </label>

                <div className="button-row">
                    <button
                        type="submit"
                        className="btn btn-primary"
                        data-testid="pigment-submit"
                        disabled={submitting}
                    >
                        {submitting ? 'Saving...' : editingId !== null ? 'Update Pigment' : 'Create Pigment'}
                    </button>
                    {editingId !== null && (
                        <button
                            type="button"
                            className="btn btn-secondary"
                            data-testid="pigment-cancel-edit"
                            onClick={onCancelEdit}
                        >
                            Cancel
                        </button>
                    )}
                </div>
            </form>
        </div>
    );
}