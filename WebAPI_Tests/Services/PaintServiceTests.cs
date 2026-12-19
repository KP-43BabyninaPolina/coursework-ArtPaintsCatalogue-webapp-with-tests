using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.DataModel.Entities.Enums;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Options;
using PaintCatalogue_WebAPI.Repositories.Contracts;
using PaintCatalogue_WebAPI.Services;
using PaintCatalogue_WebAPI.Utils;
using WebAPI_Tests.TestSupport;

namespace WebAPI_Tests.Services;

public class PaintServiceTests
{
    private readonly Mock<IPaintRepository> _paints = new();
    private readonly Mock<IBrandRepository> _brands = new();
    private readonly Mock<IPigmentRepository> _pigments = new();
    private readonly Mock<IDistributedCache> _cache = ServiceTestSupport.CreateCacheMock();
    private readonly Mock<AutoMapper.IMapper> _mapper = new();

    /// <summary>
    /// Rejects paint creation when its referenced brand does not exist.
    /// </summary>
    [Fact]
    public async Task CreateAsync_MissingBrand_ReturnsBadRequestWithoutAddingPaint()
    {
        // Arrange
        var dto = ValidPaint();
        _brands.Setup(x => x.FindAsync(dto.BrandId)).ReturnsAsync((Brand?)null);
        var service = CreateService();

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
        Assert.Contains(dto.BrandId.ToString(), result.ErrorMessage);
        _paints.Verify(x => x.AddAsync(It.IsAny<Paint>()), Times.Never);
        _pigments.Verify(x => x.GetByIdsAsync(It.IsAny<IEnumerable<int>>()), Times.Never);
        _cache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Rejects paint creation if any requested pigment is missing.
    /// </summary>
    [Fact]
    public async Task CreateAsync_MissingPigment_ReturnsBadRequestWithoutAddingPaint()
    {
        // Arrange
        var dto = ValidPaint();
        dto.Ingredients.Add(new PaintIngredientInputDto { PigmentId = 23, IsPrimary = true });
        _brands.Setup(x => x.FindAsync(dto.BrandId)).ReturnsAsync(new Brand { Id = dto.BrandId });
        _pigments.Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<int>>())).ReturnsAsync([]);
        var service = CreateService();

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
        Assert.Contains("23", result.ErrorMessage);
        _pigments.Verify(x => x.GetByIdsAsync(It.Is<IEnumerable<int>>(ids => ids.Contains(23))), Times.Once);
        _paints.Verify(x => x.AddAsync(It.IsAny<Paint>()), Times.Never);
        _cache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Creates a paint with its brand and pigment relationships and invalidates dependent cache entries.
    /// </summary>
    [Fact]
    public async Task CreateAsync_ValidPaint_SavesRelationshipsAndInvalidatesCaches()
    {
        // Arrange
        var dto = ValidPaint();
        dto.Ingredients.Add(new PaintIngredientInputDto { PigmentId = 23, IsPrimary = true });
        var brand = new Brand { Id = dto.BrandId, Name = "Winsor" };
        var pigment = new Pigment { Id = 23, Code = "PBk1", Name = "Black" };
        _brands.Setup(x => x.FindAsync(dto.BrandId)).ReturnsAsync(brand);
        _pigments.Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<int>>())).ReturnsAsync([pigment]);
        _paints.Setup(x => x.AddAsync(It.IsAny<Paint>())).Returns(Task.CompletedTask);
        _mapper.Setup(x => x.Map<Paint>(It.IsAny<PaintCreateDto>()))
            .Returns((PaintCreateDto input) => new Paint
            {
                ColorCode = input.ColorCode,
                ColorName = input.ColorName,
                BrandId = input.BrandId,
                Price = input.Price,
                Volume = input.Volume,
                Lightfastness = input.Lightfastness,
                Type = input.Type,
                Transparency = input.Transparency
            });
        _mapper.Setup(x => x.Map<PaintOutputDto>(It.IsAny<Paint>()))
            .Returns((Paint paint) => new PaintOutputDto { ColorCode = paint.ColorCode!, ColorName = paint.ColorName! });
        var service = CreateService();

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        _paints.Verify(x => x.AddAsync(It.Is<Paint>(paint =>
            paint.Brand == brand &&
            paint.PaintIngredients.Count == 1 &&
            paint.PaintIngredients.Single().Pigment == pigment &&
            paint.PaintIngredients.Single().IsPrimary)), Times.Once);
        _cache.Verify(x => x.RemoveAsync(CacheKeys.AllPaints, It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(x => x.RemoveAsync(CacheKeys.PaintsByBrand(dto.BrandId), It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(x => x.RemoveAsync(CacheKeys.PaintsByPigment(pigment.Id), It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Filters cached paints to those whose ingredient pigments are all natural.
    /// </summary>
    [Fact]
    public async Task GetAllAsync_NaturalFilter_ReturnsOnlyNaturalPaintsFromCache()
    {
        // Arrange
        var naturalPaint = new PaintOutputDto
        {
            Id = 1,
            Ingredients = [new PaintIngredientOutputDto { PigmentId = 2, IsNatural = true }]
        };
        var syntheticPaint = new PaintOutputDto
        {
            Id = 2,
            Ingredients = [new PaintIngredientOutputDto { PigmentId = 3, IsNatural = false }]
        };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new List<PaintOutputDto> { naturalPaint, syntheticPaint });
        _cache.Setup(x => x.GetAsync(CacheKeys.AllPaints, It.IsAny<CancellationToken>())).ReturnsAsync(bytes);
        var service = CreateService();

        // Act
        var result = (await service.GetAllAsync(true)).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(naturalPaint.Id, result[0].Id);
        Assert.DoesNotContain(result, paint => paint.Id == syntheticPaint.Id);
        _paints.Verify(x => x.GetAll(), Times.Never);
        _cache.Verify(x => x.GetAsync(CacheKeys.AllPaints, It.IsAny<CancellationToken>()), Times.Once);
    }

    private PaintService CreateService()
    {
        return new PaintService(
            _paints.Object,
            _brands.Object,
            _pigments.Object,
            _mapper.Object,
            _cache.Object,
            Mock.Of<ILogger<PaintService>>(),
            ServiceTestSupport.CreateCacheOptions());
    }

    private static PaintCreateDto ValidPaint() => new()
    {
        ColorCode = "007",
        ColorName = "Ultramarine",
        Type = PaintType.Watercolor,
        Price = 100,
        Volume = 12,
        Lightfastness = 3,
        Transparency = Transparency.Opaque,
        BrandId = 7
    };
}