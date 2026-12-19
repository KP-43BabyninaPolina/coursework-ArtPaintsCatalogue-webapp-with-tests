using Microsoft.EntityFrameworkCore;
using PaintCatalogue_WebAPI.DataModel;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Repositories.Contracts;

namespace PaintCatalogue_WebAPI.Repositories;

internal class PaintRepository : GenericRepository<Paint, int>, IPaintRepository
{
    public PaintRepository(DataModelContext context) : base(context)
    {
    }

    public override Task<Paint?> FindAsync(int key) => 
        _context.Set<Paint>()
            .Include(p => p.Brand)
            .Include(p => p.PaintIngredients)
            .ThenInclude(pi => pi.Pigment)
            .FirstOrDefaultAsync(p => p.Id == key);

    public override IQueryable<Paint> GetAll() =>
        _context.Set<Paint>()
            .Include(p => p.Brand)
            .Include(p => p.PaintIngredients)
            .ThenInclude(pi => pi.Pigment)
            .OrderBy(p => p.Id);

    public override Task UpdateAsync(Paint entity) => _context.SaveChangesAsync();
    
    public IQueryable<Paint> GetByBrandId(int brandId) => 
        _context.Set<Paint>()
            .Where(p => p.BrandId == brandId)
            .OrderBy(p => p.Id);

    public IQueryable<Paint> GetByPigmentId(int pigmentId) =>
        _context.Set<Paint>()
            .Where(p => p.PaintIngredients.Any(pi => pi.PigmentId == pigmentId))
            .OrderBy(p => p.Id);
    
    public Task<bool> AnyByBrandIdAsync(int brandId) => 
        _context.Set<Paint>().AnyAsync(p => p.BrandId == brandId);

    public Task<bool> AnyAsync() => 
        _context.Set<Paint>().AnyAsync();
}