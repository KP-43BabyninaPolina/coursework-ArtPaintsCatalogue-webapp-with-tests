using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Dtos.Pigment;
using PaintCatalogue_WebAPI.Extensions;
using PaintCatalogue_WebAPI.Options;
using PaintCatalogue_WebAPI.Repositories.Contracts;
using PaintCatalogue_WebAPI.Services.Contracts;
using PaintCatalogue_WebAPI.Utils;

namespace PaintCatalogue_WebAPI.Services;

public class PigmentService : IPigmentService
{
    private readonly IPigmentRepository _pigments;
    private readonly IPaintRepository _paints;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _cache;
    private readonly ILogger<PigmentService> _logger;
    private readonly CacheOptions _cacheOptions;

    public PigmentService(
        IPigmentRepository pigments,
        IPaintRepository paints,
        IMapper mapper,
        IDistributedCache cache,
        ILogger<PigmentService> logger,
        IOptionsSnapshot<CacheOptions> cacheOptions)
    {
        _pigments = pigments;
        _paints = paints;
        _mapper = mapper;
        _cache = cache;
        _logger = logger;
        _cacheOptions = cacheOptions.Value;
    }

    public async Task<IEnumerable<PigmentOutputDto>> GetAllAsync()
    {
        var cached = await _cache.GetRecordAsync<List<PigmentOutputDto>>(CacheKeys.AllPigments);
        if (cached is not null)
        {
            _logger.LogCacheHit(CacheKeys.AllPigments);
            return cached;
        }

        _logger.LogCacheMiss(CacheKeys.AllPigments);

        var result = await _pigments.GetAll()
            .ProjectTo<PigmentOutputDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        await _cache.SetRecordAsync(
            CacheKeys.AllPigments,
            result,
            _cacheOptions.Pigments.ToDistributedCacheOptions());

        return result;
    }

    public async Task<PigmentOutputDto?> GetByIdAsync(int id)
    {
        var key = CacheKeys.Pigment(id);
        var cached = await _cache.GetRecordAsync<PigmentOutputDto>(key);
        if (cached is not null)
        {
            _logger.LogCacheHit(key);
            return cached;
        }

        _logger.LogCacheMiss(key);

        var pigment = await _pigments.FindAsync(id);
        if (pigment is null)
        {
            _logger.LogEntityNotFound(nameof(Pigment), id);
            return null;
        }

        var dto = _mapper.Map<PigmentOutputDto>(pigment);
        await _cache.SetRecordAsync(
            key,
            dto,
            _cacheOptions.Pigments.ToDistributedCacheOptions());

        return dto;
    }

    public async Task<ServiceResult<IEnumerable<PaintOutputDto>>> GetPaintsByPigmentIdAsync(int id)
    {
        var key = CacheKeys.PaintsByPigment(id);
        var cached = await _cache.GetRecordAsync<List<PaintOutputDto>>(key);
        if (cached is not null)
        {
            _logger.LogCacheHit(key);
            return new ServiceResult<IEnumerable<PaintOutputDto>>(true, cached);
        }

        _logger.LogCacheMiss(key);

        if (await _pigments.FindAsync(id) is null)
        {
            _logger.LogEntityNotFound(nameof(Pigment), id);
            return new ServiceResult<IEnumerable<PaintOutputDto>>(
                false,
                ErrorMessage: ErrorMessages.PigmentNotFound(id),
                StatusCode: StatusCodes.Status404NotFound);
        }

        var paints = await _paints.GetByPigmentId(id)
            .ProjectTo<PaintOutputDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        await _cache.SetRecordAsync(
            key,
            paints,
            _cacheOptions.PigmentPaints.ToDistributedCacheOptions());

        return new ServiceResult<IEnumerable<PaintOutputDto>>(true, paints);
    }

    public async Task<ServiceResult<PigmentOutputDto>> CreateAsync(PigmentCreateDto dto)
    {
        var code = dto.Code.Trim();
        if (await _pigments.ExistsByCodeAsync(code))
        {
            var errorMessage = ErrorMessages.DuplicatePigmentCode(code);
            _logger.LogBusinessConflictGlobal(errorMessage);

            return new ServiceResult<PigmentOutputDto>(
                false,
                ErrorMessage: errorMessage,
                StatusCode: StatusCodes.Status409Conflict);
        }

        var entity = _mapper.Map<Pigment>(dto);
        entity.Code = code;
        entity.IsNatural = entity.Code.StartsWith('N');

        await _pigments.AddAsync(entity);
        _logger.LogEntityCreated(nameof(Pigment), entity.Id);

        await RemoveCacheKeyAsync(CacheKeys.AllPigments);

        var output = _mapper.Map<PigmentOutputDto>(entity);
        return new ServiceResult<PigmentOutputDto>(true, output);
    }

    public async Task<ServiceResult<PigmentOutputDto>> UpdateAsync(int id, PigmentCreateDto dto)
    {
        var existing = await _pigments.FindAsync(id);
        if (existing is null)
        {
            _logger.LogEntityNotFound(nameof(Pigment), id);

            return new ServiceResult<PigmentOutputDto>(
                false,
                ErrorMessage: ErrorMessages.PigmentNotFound(id),
                StatusCode: StatusCodes.Status404NotFound);
        }

        var trimmedCode = dto.Code.Trim();
        if (await _pigments.ExistsByCodeAsync(trimmedCode, id))
        {
            var errorMessage = ErrorMessages.DuplicatePigmentCode(trimmedCode);
            _logger.LogBusinessConflict(nameof(Pigment), id, errorMessage);

            return new ServiceResult<PigmentOutputDto>(
                false,
                ErrorMessage: errorMessage,
                StatusCode: StatusCodes.Status409Conflict);
        }

        var detailsChanged = !string.Equals(existing.Code, trimmedCode, StringComparison.Ordinal) ||
                             !string.Equals(existing.Name, dto.Name, StringComparison.Ordinal);

        _mapper.Map(dto, existing);
        existing.Code = trimmedCode;
        existing.IsNatural = existing.Code.StartsWith('N');

        await _pigments.UpdateAsync(existing);
        _logger.LogEntityUpdated(nameof(Pigment), id);

        await RemovePigmentRelatedCacheAsync(id, detailsChanged);

        var output = _mapper.Map<PigmentOutputDto>(existing);
        await _cache.SetRecordAsync(
            CacheKeys.Pigment(id),
            output,
            _cacheOptions.Pigments.ToDistributedCacheOptions());

        return new ServiceResult<PigmentOutputDto>(true, output);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var existing = await _pigments.FindAsync(id);
        if (existing is null)
        {
            _logger.LogEntityNotFound(nameof(Pigment), id);

            return new ServiceResult<bool>(
                false,
                ErrorMessage: ErrorMessages.PigmentNotFound(id),
                StatusCode: StatusCodes.Status404NotFound);
        }

        if (await _pigments.IsUsedInAnyPaintAsync(id))
        {
            _logger.LogBusinessConflict(nameof(Pigment), id, ErrorMessages.CannotDeletePigmentWithPaints);

            return new ServiceResult<bool>(
                false,
                ErrorMessage: ErrorMessages.CannotDeletePigmentWithPaints,
                StatusCode: StatusCodes.Status409Conflict);
        }

        await _pigments.DeleteAsync(existing);
        _logger.LogEntityDeleted(nameof(Pigment), id);

        await RemoveCacheKeyAsync(CacheKeys.AllPigments);
        await RemoveCacheKeyAsync(CacheKeys.Pigment(id));
        await RemoveCacheKeyAsync(CacheKeys.PaintsByPigment(id));

        return new ServiceResult<bool>(true, true);
    }

    public async Task<ServiceResult<bool>> DeleteAllAsync()
    {
        if (await _pigments.AnyPaintUsesPigmentsAsync())
        {
            _logger.LogBusinessConflictGlobal(ErrorMessages.CannotDeleteAllPigmentsCatalogueNotEmpty);

            return new ServiceResult<bool>(
                false,
                ErrorMessage: ErrorMessages.CannotDeleteAllPigmentsCatalogueNotEmpty,
                StatusCode: StatusCodes.Status409Conflict);
        }

        var existingPigmentIds = await _pigments.GetAll().Select(p => p.Id).ToListAsync();

        await _pigments.DeleteAllAsync();
        _logger.LogEntitiesDeletedAll(nameof(Pigment), existingPigmentIds.Count);

        await RemoveCacheKeyAsync(CacheKeys.AllPigments);
        foreach (var id in existingPigmentIds)
        {
            await RemoveCacheKeyAsync(CacheKeys.Pigment(id));
            await RemoveCacheKeyAsync(CacheKeys.PaintsByPigment(id));
        }

        return new ServiceResult<bool>(true, true);
    }

    private async Task RemovePigmentRelatedCacheAsync(int pigmentId, bool detailsChanged)
    {
        await RemoveCacheKeyAsync(CacheKeys.AllPigments);
        await RemoveCacheKeyAsync(CacheKeys.Pigment(pigmentId));
        await RemoveCacheKeyAsync(CacheKeys.PaintsByPigment(pigmentId));

        if (!detailsChanged)
        {
            return;
        }

        var relatedPaints = await _paints.GetByPigmentId(pigmentId)
            .Select(p => new { p.Id, p.BrandId })
            .ToListAsync();

        await RemoveCacheKeyAsync(CacheKeys.AllPaints);
        foreach (var paintId in relatedPaints.Select(p => p.Id))
        {
            await RemoveCacheKeyAsync(CacheKeys.Paint(paintId));
        }

        foreach (var brandId in relatedPaints.Select(p => p.BrandId).Distinct())
        {
            await RemoveCacheKeyAsync(CacheKeys.PaintsByBrand(brandId));
        }
    }

    private async Task RemoveCacheKeyAsync(string key)
    {
        await _cache.RemoveAsync(key);
        _logger.LogCacheInvalidated(key);
    }
}