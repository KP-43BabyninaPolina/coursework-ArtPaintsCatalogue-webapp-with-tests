using Microsoft.EntityFrameworkCore;
using PaintCatalogue_WebAPI.DataModel;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Repositories.Contracts;

namespace PaintCatalogue_WebAPI.Repositories;

internal class PigmentRepository : GenericRepository<Pigment, int>, IPigmentRepository
{
    public PigmentRepository(DataModelContext context) : base(context)
    {
    }

    public Task<bool> ExistsByCodeAsync(string code, int? excludeId = null) =>
        _context.Set<Pigment>()
            .AnyAsync(p => p.Code == code && (!excludeId.HasValue || p.Id != excludeId.Value));

    public Task<List<Pigment>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToArray();
        return _context.Set<Pigment>()
            .Where(p => idList.Contains(p.Id))
            .ToListAsync();
    }

    public Task<bool> IsUsedInAnyPaintAsync(int pigmentId) =>
        _context.Set<PaintIngredient>().AnyAsync(pi => pi.PigmentId == pigmentId);

    public Task<bool> AnyPaintUsesPigmentsAsync() =>
        _context.Set<PaintIngredient>().AnyAsync();
}