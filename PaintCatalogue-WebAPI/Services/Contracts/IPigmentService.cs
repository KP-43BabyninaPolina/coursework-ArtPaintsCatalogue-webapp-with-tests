using PaintCatalogue_WebAPI.Dtos.Pigment;
using PaintCatalogue_WebAPI.Dtos.Paint;

namespace PaintCatalogue_WebAPI.Services.Contracts;

public interface IPigmentService : IGenericService<PigmentOutputDto, PigmentCreateDto>
{
    Task<ServiceResult<IEnumerable<PaintOutputDto>>> GetPaintsByPigmentIdAsync(int id);
}