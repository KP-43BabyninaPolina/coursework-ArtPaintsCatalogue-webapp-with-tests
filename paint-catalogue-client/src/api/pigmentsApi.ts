import type { PaintOutputDto, PigmentCreateDto, PigmentOutputDto } from '../types/dto';
import { request } from './httpClient';

const PIGMENTS_ENDPOINT = '/api/pigments';

export const pigmentsApi = {
    /** GET /api/pigments — Retrieves all pigments. */
    getAll: (): Promise<PigmentOutputDto[]> =>
        request<PigmentOutputDto[]>(PIGMENTS_ENDPOINT),

    /** GET /api/pigments/{id} — Retrieves a specific pigment by ID. */
    getById: (id: number): Promise<PigmentOutputDto> =>
        request<PigmentOutputDto>(`${PIGMENTS_ENDPOINT}/${id}`),

    /** GET /api/pigments/{id}/paints — Retrieves paints that use a specific pigment. */
    getPaintsByPigmentId: (pigmentId: number): Promise<PaintOutputDto[]> =>
        request<PaintOutputDto[]>(`${PIGMENTS_ENDPOINT}/${pigmentId}/paints`),

    /** POST /api/pigments — Creates a new pigment. */
    create: (dto: PigmentCreateDto): Promise<PigmentOutputDto> =>
        request<PigmentOutputDto>(PIGMENTS_ENDPOINT, {
            method: 'POST',
            body: JSON.stringify(dto),
        }),

    /** PUT /api/pigments/{id} — Updates an existing pigment. */
    update: (id: number, dto: PigmentCreateDto): Promise<PigmentOutputDto> =>
        request<PigmentOutputDto>(`${PIGMENTS_ENDPOINT}/${id}`, {
            method: 'PUT',
            body: JSON.stringify(dto),
        }),

    /** DELETE /api/pigments/{id} — Deletes a pigment when no paints use it. */
    deleteById: (id: number): Promise<void> =>
        request<void>(`${PIGMENTS_ENDPOINT}/${id}`, {
            method: 'DELETE',
        }),

    /** DELETE /api/pigments — Deletes all pigments when no paints use them. */
    deleteAll: (): Promise<void> =>
        request<void>(PIGMENTS_ENDPOINT, {
            method: 'DELETE',
        }),
};