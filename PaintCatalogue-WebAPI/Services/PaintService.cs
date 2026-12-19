using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Services.Contracts;
using PaintCatalogue_WebAPI.Extensions;
using PaintCatalogue_WebAPI.Options;
using PaintCatalogue_WebAPI.Repositories.Contracts;
using PaintCatalogue_WebAPI.Utils;

namespace PaintCatalogue_WebAPI.Services;

public class PaintService : IPaintService
{
    private readonly IPaintRepository _paints;
    private readonly IBrandRepository _brands;
    private readonly IPigmentRepository _pigments;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _cache;
    private readonly ILogger<PaintService> _logger;
    private readonly CacheOptions _cacheOptions;

    public PaintService(
        IPaintRepository paints,
        IBrandRepository brands,
        IPigmentRepository pigments,
        IMapper mapper,
        IDistributedCache cache,
        ILogger<PaintService> logger,
        IOptionsSnapshot<CacheOptions> cacheOptions)
    {
        _paints = paints;
        _brands = brands;
        _pigments = pigments;
        _mapper = mapper;
        _cache = cache;
        _logger = logger;
        _cacheOptions = cacheOptions.Value;
    }

    public Task<IEnumerable<PaintOutputDto>> GetAllAsync() => GetAllAsync(null);

    public async Task<IEnumerable<PaintOutputDto>> GetAllAsync(bool? isNatural)
    {
        var cached = await _cache.GetRecordAsync<List<PaintOutputDto>>(CacheKeys.AllPaints);
        if (cached is not null)
        {
            _logger.LogCacheHit(CacheKeys.AllPaints);
            return FilterByNaturalness(cached, isNatural);
        }

        _logger.LogCacheMiss(CacheKeys.AllPaints);

        var paints = await _paints.GetAll().ToListAsync();
        var result = _mapper.Map<List<PaintOutputDto>>(paints);

        await _cache.SetRecordAsync(
            CacheKeys.AllPaints,
            result,
            _cacheOptions.Paints.ToDistributedCacheOptions());
        
        return FilterByNaturalness(result, isNatural);
    }

    public async Task<PaintOutputDto?> GetByIdAsync(int id)
    {
        var key = CacheKeys.Paint(id);
        var cached = await _cache.GetRecordAsync<PaintOutputDto>(key);
        if (cached is not null)
        {
            _logger.LogCacheHit(key);
            return cached;
        }

        _logger.LogCacheMiss(key);

        var paint = await _paints.FindAsync(id);
        if (paint is null)
        {
            _logger.LogEntityNotFound(nameof(Paint), id);
            return null;
        }

        var dto = _mapper.Map<PaintOutputDto>(paint);
        await _cache.SetRecordAsync(
            key,
            dto,
            _cacheOptions.Paints.ToDistributedCacheOptions());
        
        return dto;
    }

    public async Task<ServiceResult<PaintOutputDto>> CreateAsync(PaintCreateDto dto)
    {
        var brand = await _brands.FindAsync(dto.BrandId);
        if (brand is null)
        {
            var errorMessage = ErrorMessages.BrandDoesNotExistForPaint(dto.BrandId);
            _logger.LogBusinessConflict(nameof(Brand), dto.BrandId, errorMessage);

            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: errorMessage,
                StatusCode: StatusCodes.Status400BadRequest);
        }

        var (pigments, missingPigmentIds) = await GetPigmentsAsync(dto.Ingredients);
        if (missingPigmentIds.Count > 0)
        {
            return MissingPigmentsResult(missingPigmentIds);
        }

        var entity = _mapper.Map<Paint>(dto);
        entity.Brand = brand;
        foreach (var ingredientDto in dto.Ingredients)
        {
            entity.PaintIngredients.Add(new PaintIngredient
            {
                PigmentId = ingredientDto.PigmentId,
                IsPrimary = ingredientDto.IsPrimary,
                Pigment = pigments.Single(p => p.Id == ingredientDto.PigmentId)
            });
        }

        await _paints.AddAsync(entity);
        _logger.LogEntityCreated(nameof(Paint), entity.Id);

        await InvalidatePaintCachesAsync(
            [],
            [dto.BrandId],
            dto.Ingredients.Select(i => i.PigmentId));

        var output = _mapper.Map<PaintOutputDto>(entity);
        return new ServiceResult<PaintOutputDto>(true, output);
    }

    public async Task<ServiceResult<PaintOutputDto>> UpdateAsync(int id, PaintCreateDto dto)
    {
        var existing = await _paints.FindAsync(id);
        if (existing is null)
        {
            _logger.LogEntityNotFound(nameof(Paint), id);

            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: ErrorMessages.PaintNotFound(id),
                StatusCode: StatusCodes.Status404NotFound);
        }

        var brand = await _brands.FindAsync(dto.BrandId);
        if (brand is null)
        {
            var errorMessage = ErrorMessages.BrandDoesNotExistForPaint(dto.BrandId);
            _logger.LogBusinessConflict(nameof(Brand), dto.BrandId, errorMessage);

            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: errorMessage,
                StatusCode: StatusCodes.Status400BadRequest);
        }

        var (pigments, missingPigmentIds) = await GetPigmentsAsync(dto.Ingredients);
        if (missingPigmentIds.Count > 0)
        {
            return MissingPigmentsResult(missingPigmentIds);
        }

        var previousBrandId = existing.BrandId;
        var previousPigmentIds = existing.PaintIngredients.Select(i => i.PigmentId).ToList();
        SynchronizeIngredients(existing, dto.Ingredients, pigments);

        _mapper.Map(dto, existing);
        existing.Brand = brand;

        await _paints.UpdateAsync(existing);
        _logger.LogEntityUpdated(nameof(Paint), id);

        await InvalidatePaintCachesAsync(
            [id],
            [previousBrandId, dto.BrandId],
            previousPigmentIds.Concat(dto.Ingredients.Select(i => i.PigmentId)));

        _logger.LogCacheInvalidatedForEntity(nameof(Paint), id);

        var output = _mapper.Map<PaintOutputDto>(existing);
        await _cache.SetRecordAsync(
            CacheKeys.Paint(id),
            output,
            _cacheOptions.Paints.ToDistributedCacheOptions());

        return new ServiceResult<PaintOutputDto>(true, output);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var existing = await _paints.FindAsync(id);
        if (existing is null)
        {
            _logger.LogEntityNotFound(nameof(Paint), id);

            return new ServiceResult<bool>(false, StatusCode: StatusCodes.Status404NotFound);
        }

        var brandId = existing.BrandId;
        var pigmentIds = existing.PaintIngredients.Select(i => i.PigmentId).ToList();
        await _paints.DeleteAsync(existing);
        _logger.LogEntityDeleted(nameof(Paint), id);

        await InvalidatePaintCachesAsync([id], [brandId], pigmentIds);

        _logger.LogCacheInvalidatedForEntity(nameof(Paint), id);

        return new ServiceResult<bool>(true, true);
    }

    public async Task<ServiceResult<bool>> DeleteAllAsync()
    {
        var paints = await _paints.GetAll().ToListAsync();

        await _paints.DeleteAllAsync();
        _logger.LogEntitiesDeletedAll(nameof(Paint), paints.Count);

        await InvalidatePaintCachesAsync(
            paints.Select(p => p.Id),
            paints.Select(p => p.BrandId),
            paints.SelectMany(p => p.PaintIngredients.Select(i => i.PigmentId)));

        return new ServiceResult<bool>(true, true);
    }

    private async Task<(List<Pigment> Pigments, List<int> MissingIds)> GetPigmentsAsync(
        IEnumerable<PaintIngredientInputDto> ingredients)
    {
        var pigmentIds = ingredients.Select(i => i.PigmentId).Distinct().ToList();
        var pigments = await _pigments.GetByIdsAsync(pigmentIds);
        var foundIds = pigments.Select(p => p.Id).ToHashSet();
        var missingIds = pigmentIds.Where(id => !foundIds.Contains(id)).ToList();
        return (pigments, missingIds);
    }

    private ServiceResult<PaintOutputDto> MissingPigmentsResult(IEnumerable<int> missingIds)
    {
        var errorMessage = ErrorMessages.MissingPigments(missingIds);
        _logger.LogBusinessConflictGlobal(errorMessage);

        return new ServiceResult<PaintOutputDto>(
            false,
            ErrorMessage: errorMessage,
            StatusCode: StatusCodes.Status400BadRequest);
    }

    private static void SynchronizeIngredients(
        Paint paint,
        IEnumerable<PaintIngredientInputDto> ingredientDtos,
        IEnumerable<Pigment> pigments)
    {
        var inputs = ingredientDtos.ToList();
        var pigmentById = pigments.ToDictionary(p => p.Id);
        var desiredIds = inputs.Select(i => i.PigmentId).ToHashSet();

        foreach (var ingredient in paint.PaintIngredients.Where(i => !desiredIds.Contains(i.PigmentId)).ToList())
        {
            paint.PaintIngredients.Remove(ingredient);
        }

        foreach (var input in inputs)
        {
            var existing = paint.PaintIngredients.FirstOrDefault(i => i.PigmentId == input.PigmentId);
            if (existing is not null)
            {
                existing.IsPrimary = input.IsPrimary;
                continue;
            }

            paint.PaintIngredients.Add(new PaintIngredient
            {
                PaintId = paint.Id,
                PigmentId = input.PigmentId,
                IsPrimary = input.IsPrimary,
                Paint = paint,
                Pigment = pigmentById[input.PigmentId]
            });
        }
    }

    private static IEnumerable<PaintOutputDto> FilterByNaturalness(
        IEnumerable<PaintOutputDto> paints,
        bool? isNatural) =>
        isNatural is null
            ? paints
            : paints.Where(p => IsNatural(p) == isNatural.Value);

    private static bool IsNatural(PaintOutputDto paint) =>
        paint.Ingredients.Count > 0 && paint.Ingredients.All(i => i.IsNatural);

    private async Task InvalidatePaintCachesAsync(
        IEnumerable<int> paintIds,
        IEnumerable<int> brandIds,
        IEnumerable<int> pigmentIds)
    {
        await RemoveCacheKeyAsync(CacheKeys.AllPaints);

        foreach (var paintId in paintIds.Distinct())
        {
            await RemoveCacheKeyAsync(CacheKeys.Paint(paintId));
        }

        foreach (var brandId in brandIds.Distinct())
        {
            await RemoveCacheKeyAsync(CacheKeys.PaintsByBrand(brandId));
        }

        foreach (var pigmentId in pigmentIds.Distinct())
        {
            await RemoveCacheKeyAsync(CacheKeys.PaintsByPigment(pigmentId));
        }
    }

    private async Task RemoveCacheKeyAsync(string key)
    {
        await _cache.RemoveAsync(key);
        _logger.LogCacheInvalidated(key);
    }
}