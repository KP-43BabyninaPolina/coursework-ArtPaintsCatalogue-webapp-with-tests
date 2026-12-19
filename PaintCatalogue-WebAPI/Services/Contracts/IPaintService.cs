using PaintCatalogue_WebAPI.Dtos.Paint;

namespace PaintCatalogue_WebAPI.Services.Contracts;

public interface IPaintService : IGenericService<PaintOutputDto, PaintCreateDto>
{
    Task<IEnumerable<PaintOutputDto>> GetAllAsync(bool? isNatural);
}