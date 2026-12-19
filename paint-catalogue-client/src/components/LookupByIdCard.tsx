import { useState, type ReactNode, type SyntheticEvent } from 'react';

interface LookupByIdCardProps<T> {
    title: string;
    placeholder: string;
    buttonLabel: string;
    entityLabel: string;
    item: T | null;
    onItemChange: (item: T | null) => void;
    onLookup: (id: number) => Promise<T>;
    onError: (message: string) => void;
    onClearFeedback: () => void;
    renderDetails: (item: T, onClose: () => void) => ReactNode;
}

/**
 * Reusable card component for fetching and inspecting a single entity by its numeric ID.
 */
export function LookupByIdCard<T>({
                                      title,
                                      placeholder,
                                      buttonLabel,
                                      entityLabel,
                                      item,
                                      onItemChange,
                                      onLookup,
                                      onError,
                                      onClearFeedback,
                                      renderDetails,
                                  }: Readonly<LookupByIdCardProps<T>>) {
    const [searchId, setSearchId] = useState<string>('');

    const handleSearch = async (event: SyntheticEvent<HTMLFormElement>) => {
        event.preventDefault();
        onClearFeedback();

        const id = Number.parseInt(searchId, 10);
        if (Number.isNaN(id) || id < 1) {
            onError(`Please enter a valid positive ${entityLabel} ID.`);
            return;
        }

        try {
            const found = await onLookup(id);
            onItemChange(found);
        } catch (err: unknown) {
            onItemChange(null);
            onError(err instanceof Error ? err.message : `${entityLabel} with ID ${id} not found.`);
        }
    };

    return (
        <div className="card">
            <h2>{title}</h2>
            <form onSubmit={handleSearch} className="inline-form" data-testid={`lookup-${entityLabel.toLowerCase()}-form`}>
                <input
                    id={`lookup-${entityLabel.toLowerCase()}-id`}
                    data-testid={`lookup-${entityLabel.toLowerCase()}-id`}
                    aria-label={`${entityLabel} ID`}
                    type="number"
                    min={1}
                    value={searchId}
                    onChange={(e) => setSearchId(e.target.value)}
                    placeholder={placeholder}
                />
                <button
                    type="submit"
                    className="btn btn-secondary"
                    data-testid={`lookup-${entityLabel.toLowerCase()}-submit`}
                >
                    {buttonLabel}
                </button>
            </form>

            {item !== null && renderDetails(item, () => onItemChange(null))}
        </div>
    );
}