import type { PigmentOutputDto } from '../../types/dto';

interface PigmentsTableProps {
    pigments: PigmentOutputDto[];
    loading: boolean;
    onRefresh: () => void;
    onDeleteAll: () => void;
    onViewPigmentPaints: (pigmentId: number) => void;
    onEdit: (pigment: PigmentOutputDto) => void;
    onDeleteById: (pigment: PigmentOutputDto) => void;
}

/**
 * Displays pigments with their origin and row-level actions.
 */
export function PigmentsTable({
                                   pigments,
                                   loading,
                                   onRefresh,
                                   onDeleteAll,
                                   onViewPigmentPaints,
                                   onEdit,
                                   onDeleteById,
                               }: Readonly<PigmentsTableProps>) {
    const renderTableBody = () => {
        if (loading) {
            return <p className="muted-text">Loading pigments...</p>;
        }

        if (pigments.length === 0) {
            return <p className="muted-text">No pigments found in the catalogue.</p>;
        }

        return (
            <div className="table-wrapper">
                <table>
                    <thead>
                    <tr>
                        <th>ID</th>
                        <th>Code</th>
                        <th>Name</th>
                        <th>Origin</th>
                        <th>Actions</th>
                    </tr>
                    </thead>
                    <tbody>
                    {pigments.map((pigment) => (
                        <tr key={pigment.id} data-testid={`pigment-row-${pigment.id}`}>
                            <td>{pigment.id}</td>
                            <td><strong>{pigment.code}</strong></td>
                            <td>{pigment.name}</td>
                            <td>
                                <span
                                    className={`badge ${pigment.isNatural ? 'badge-natural' : 'badge-synthetic'}`}
                                    data-testid={`pigment-origin-${pigment.id}`}
                                    aria-label={pigment.isNatural ? 'Natural pigment' : 'Synthetic pigment'}
                                >
                                    {pigment.isNatural ? 'Natural' : 'Synthetic'}
                                </span>
                            </td>
                            <td className="actions-cell">
                                <button
                                    type="button"
                                    className="btn btn-small btn-secondary"
                                    data-testid={`pigment-view-paints-${pigment.id}`}
                                    aria-label={`View paints using ${pigment.code}`}
                                    onClick={() => onViewPigmentPaints(pigment.id)}
                                >
                                    View Paints
                                </button>
                                <button
                                    type="button"
                                    className="btn btn-small btn-secondary"
                                    data-testid={`pigment-edit-${pigment.id}`}
                                    aria-label={`Edit ${pigment.code}`}
                                    onClick={() => onEdit(pigment)}
                                >
                                    Edit
                                </button>
                                <button
                                    type="button"
                                    className="btn btn-small btn-danger"
                                    data-testid={`pigment-delete-${pigment.id}`}
                                    aria-label={`Delete ${pigment.code}`}
                                    onClick={() => onDeleteById(pigment)}
                                >
                                    Delete
                                </button>
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>
            </div>
        );
    };

    return (
        <div className="card">
            <div className="table-header">
                <h2>Pigments Catalogue ({pigments.length})</h2>
                <div className="button-row">
                    <button
                        type="button"
                        className="btn btn-secondary"
                        data-testid="pigments-refresh"
                        onClick={onRefresh}
                    >
                        Refresh
                    </button>
                    <button
                        type="button"
                        className="btn btn-danger"
                        data-testid="pigments-delete-all"
                        onClick={onDeleteAll}
                        disabled={pigments.length === 0}
                    >
                        Delete All Pigments
                    </button>
                </div>
            </div>
            {renderTableBody()}
        </div>
    );
}