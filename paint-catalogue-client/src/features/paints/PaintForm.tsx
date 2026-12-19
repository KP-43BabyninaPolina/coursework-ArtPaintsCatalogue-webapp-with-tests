import { useState, type SyntheticEvent } from 'react';
import type {
    BrandOutputDto,
    PaintCreateDto,
    PaintOutputDto,
    PigmentOutputDto,
} from '../../types/dto';
import { PAINT_TYPES, PaintType, TRANSPARENCIES, Transparency } from '../../types/enums';

interface PaintFormProps {
    brands: BrandOutputDto[];
    pigments: PigmentOutputDto[];
    defaultBrandId: number;
    initialPaint: PaintOutputDto | null;
    submitting: boolean;
    onSubmit: (dto: PaintCreateDto, editingId: number | null) => Promise<boolean>;
    onCancelEdit: () => void;
}

const createDefaultForm = (brandId: number): PaintCreateDto => ({
    colorCode: '',
    colorName: '',
    type: PaintType.Watercolor,
    price: 100,
    volume: 10,
    lightfastness: 5,
    transparency: Transparency.Transparent,
    brandId,
    ingredients: [],
});

/**
 * Form component for creating a new paint or updating an existing one.
 */
export function PaintForm({
                              brands,
                              pigments,
                              defaultBrandId,
                              initialPaint,
                              submitting,
                              onSubmit,
                              onCancelEdit,
                          }: Readonly<PaintFormProps>) {
    const [formData, setFormData] = useState<PaintCreateDto>(() =>
        initialPaint
            ? {
                colorCode: initialPaint.colorCode,
                colorName: initialPaint.colorName,
                type: initialPaint.type,
                price: initialPaint.price,
                volume: initialPaint.volume,
                lightfastness: initialPaint.lightfastness,
                transparency: initialPaint.transparency,
                brandId: initialPaint.brand.id,
                ingredients: initialPaint.ingredients.map(({ pigmentId, isPrimary }) => ({
                    pigmentId,
                    isPrimary,
                })),
            }
            : createDefaultForm(defaultBrandId),
    );

    const editingId = initialPaint?.id ?? null;

    const getSubmitButtonLabel = (): string => {
        if (submitting) {
            return 'Saving...';
        }
        return editingId !== null ? 'Update Paint' : 'Create Paint';
    };

    const handleSubmit = async (event: SyntheticEvent<HTMLFormElement>) => {
        event.preventDefault();

        const payload: PaintCreateDto = {
            ...formData,
            colorCode: formData.colorCode.trim(),
            colorName: formData.colorName.trim(),
            ingredients: [...formData.ingredients],
        };

        const succeeded = await onSubmit(payload, editingId);
        if (succeeded && editingId === null) {
            setFormData(createDefaultForm(defaultBrandId));
        }
    };

    const togglePigment = (pigmentId: number, selected: boolean) => {
        setFormData((previous) => {
            if (selected) {
                if (previous.ingredients.length >= 5 || previous.ingredients.some((item) => item.pigmentId === pigmentId)) {
                    return previous;
                }
                return {
                    ...previous,
                    ingredients: [...previous.ingredients, { pigmentId, isPrimary: false }],
                };
            }

            return {
                ...previous,
                ingredients: previous.ingredients.filter((item) => item.pigmentId !== pigmentId),
            };
        });
    };

    const togglePrimary = (pigmentId: number) => {
        const currentlyPrimary = formData.ingredients.some(
            (item) => item.pigmentId === pigmentId && item.isPrimary,
        );
        setFormData({
            ...formData,
            ingredients: formData.ingredients.map((item) => ({
                ...item,
                isPrimary: item.pigmentId === pigmentId && !currentlyPrimary,
            })),
        });
    };

    return (
        <div className="card">
            <h2>{editingId !== null ? `Edit Paint #${editingId}` : 'Add New Paint'}</h2>
            <form onSubmit={handleSubmit} className="form-stack">
                <div className="form-row">
                    <label className="form-field">
                        <span>Brand *</span>
                        <select
                            id="paint-brand-select"
                            data-testid="paint-brand-select"
                            value={formData.brandId}
                            onChange={(e) =>
                                setFormData({ ...formData, brandId: Number.parseInt(e.target.value, 10) })
                            }
                            required
                        >
                            <option value={0} disabled>
                                -- Select Brand --
                            </option>
                            {brands.map((brand) => (
                                <option key={brand.id} value={brand.id}>
                                    {brand.name} (ID: {brand.id})
                                </option>
                            ))}
                        </select>
                    </label>

                    <label className="form-field">
                        <span>Color Code (3 digits) *</span>
                        <input
                            id="paint-color-code"
                            data-testid="paint-color-code-input"
                            type="text"
                            maxLength={3}
                            value={formData.colorCode}
                            onChange={(e) => setFormData({ ...formData, colorCode: e.target.value })}
                            placeholder="e.g. 715"
                            required
                        />
                    </label>
                </div>

                <label className="form-field">
                    <span>Color Name *</span>
                    <input
                        id="paint-color-name"
                        data-testid="paint-color-name-input"
                        type="text"
                        value={formData.colorName}
                        onChange={(e) => setFormData({ ...formData, colorName: e.target.value })}
                        placeholder="e.g. Ultramarine"
                        required
                    />
                </label>

                <fieldset className="ingredient-picker" data-testid="paint-ingredient-picker">
                    <legend>Pigments ({formData.ingredients.length}/5)</legend>
                    <p className="form-hint">Select up to five pigments; use the star to set or clear the primary pigment.</p>
                    {pigments.length === 0 ? (
                        <p className="muted-text">No pigments are available yet.</p>
                    ) : (
                        <div className="ingredient-options">
                            {pigments.map((pigment) => {
                                const ingredient = formData.ingredients.find(
                                    (item) => item.pigmentId === pigment.id,
                                );
                                const isSelected = ingredient !== undefined;
                                const isPrimary = ingredient?.isPrimary ?? false;

                                return (
                                    <div className="ingredient-option" key={pigment.id}>
                                        <label className="ingredient-choice" htmlFor={`paint-pigment-${pigment.id}`}>
                                            <input
                                                id={`paint-pigment-${pigment.id}`}
                                                data-testid={`paint-pigment-checkbox-${pigment.id}`}
                                                type="checkbox"
                                                checked={isSelected}
                                                disabled={!isSelected && formData.ingredients.length >= 5}
                                                aria-label={`Add ${pigment.code} to this paint`}
                                                onChange={(event) => togglePigment(pigment.id, event.target.checked)}
                                            />
                                            <span>
                                                <strong>{pigment.code}</strong> — {pigment.name}{' '}
                                                <span
                                                    className={`badge ${pigment.isNatural ? 'badge-natural' : 'badge-synthetic'}`}
                                                    data-testid={`paint-form-origin-${pigment.id}`}
                                                >
                                                    {pigment.isNatural ? 'Natural' : 'Synthetic'}
                                                </span>
                                            </span>
                                        </label>
                                        {isSelected && (
                                            <button
                                                type="button"
                                                className={`btn btn-small ${isPrimary ? 'btn-primary' : 'btn-secondary'}`}
                                                data-testid={`paint-pigment-primary-${pigment.id}`}
                                                aria-label={`${isPrimary ? 'Clear primary status for' : 'Set as primary'} ${pigment.code}`}
                                                aria-pressed={isPrimary}
                                                onClick={() => togglePrimary(pigment.id)}
                                            >
                                                {isPrimary ? '★ Primary' : '☆ Set primary'}
                                            </button>
                                        )}
                                    </div>
                                );
                            })}
                        </div>
                    )}
                </fieldset>

                <div className="form-row">
                    <label className="form-field">
                        <span>Paint Type *</span>
                        <select
                            id="paint-type"
                            data-testid="paint-type-select"
                            value={formData.type}
                            onChange={(e) =>
                                setFormData({ ...formData, type: e.target.value as PaintCreateDto['type'] })
                            }
                        >
                            {PAINT_TYPES.map((type) => (
                                <option key={type} value={type}>
                                    {type}
                                </option>
                            ))}
                        </select>
                    </label>

                    <label className="form-field">
                        <span>Transparency *</span>
                        <select
                            id="paint-transparency"
                            data-testid="paint-transparency-select"
                            value={formData.transparency}
                            onChange={(e) =>
                                setFormData({
                                    ...formData,
                                    transparency: e.target.value as PaintCreateDto['transparency'],
                                })
                            }
                        >
                            {TRANSPARENCIES.map((transparency) => (
                                <option key={transparency} value={transparency}>
                                    {transparency}
                                </option>
                            ))}
                        </select>
                    </label>
                </div>

                <div className="form-row-three">
                    <label className="form-field">
                        <span>Price (UAH) *</span>
                        <input
                            id="paint-price"
                            data-testid="paint-price-input"
                            type="number"
                            step="0.01"
                            min={0.01}
                            value={formData.price}
                            onChange={(e) =>
                                setFormData({ ...formData, price: Number.parseFloat(e.target.value) || 0 })
                            }
                            required
                        />
                    </label>

                    <label className="form-field">
                        <span>Volume (ml) *</span>
                        <input
                            id="paint-volume"
                            data-testid="paint-volume-input"
                            type="number"
                            step="0.1"
                            min={0.1}
                            value={formData.volume}
                            onChange={(e) =>
                                setFormData({ ...formData, volume: Number.parseFloat(e.target.value) || 0 })
                            }
                            required
                        />
                    </label>

                    <label className="form-field">
                        <span>Lightfastness (1-5) *</span>
                        <input
                            id="paint-lightfastness"
                            data-testid="paint-lightfastness-input"
                            type="number"
                            min={1}
                            max={5}
                            value={formData.lightfastness}
                            onChange={(e) =>
                                setFormData({
                                    ...formData,
                                    lightfastness: Number.parseInt(e.target.value, 10) || 1,
                                })
                            }
                            required
                        />
                    </label>
                </div>

                <div className="button-row">
                    <button
                        type="submit"
                        className="btn btn-primary"
                        data-testid="paint-submit"
                        disabled={submitting}
                    >
                        {getSubmitButtonLabel()}
                    </button>
                    {editingId !== null && (
                        <button
                            type="button"
                            className="btn btn-secondary"
                            data-testid="paint-cancel-edit"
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