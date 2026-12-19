using PaintCatalogue_WebAPI.DataModel.Entities;

namespace PaintCatalogue_WebAPI.Repositories.Contracts;

public interface IPigmentRepository : IGenericRepository<Pigment, int>
{
    Task<bool> ExistsByCodeAsync(string code, int? excludeId = null);
    Task<List<Pigment>> GetByIdsAsync(IEnumerable<int> ids);
    Task<bool> IsUsedInAnyPaintAsync(int pigmentId);
    Task<bool> AnyPaintUsesPigmentsAsync();
}