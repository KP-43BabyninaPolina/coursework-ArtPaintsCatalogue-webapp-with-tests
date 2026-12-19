using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Repositories.Contracts;
using PaintCatalogue_WebAPI.Services;
using PaintCatalogue_WebAPI.Utils;
using WebAPI_Tests.TestSupport;

namespace WebAPI_Tests.Services;

public class BrandServiceTests
{
    private readonly Mock<IBrandRepository> _brands = new();
    private readonly Mock<IPaintRepository> _paints = new();
    private readonly Mock<IDistributedCache> _cache = ServiceTestSupport.CreateCacheMock();
    private readonly Mock<AutoMapper.IMapper> _mapper = new();

    /// <summary>
    /// Refuses to delete a brand while paints still reference it.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_BrandHasPaints_ReturnsConflictWithoutDeleting()
    {
        // Arrange
        _brands.Setup(x => x.FindAsync(12)).ReturnsAsync(new Brand { Id = 12, Name = "Winsor" });
        _paints.Setup(x => x.AnyByBrandIdAsync(12)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.DeleteAsync(12);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(StatusCodes.Status409Conflict, result.StatusCode);
        Assert.Equal(ErrorMessages.CannotDeleteBrandWithPaints, result.ErrorMessage);
        _brands.Verify(x => x.DeleteAsync(It.IsAny<Brand>()), Times.Never);
        _cache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Deletes an unused brand and invalidates its catalogue and per-brand cache entries.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_UnusedBrand_DeletesAndInvalidatesCache()
    {
        // Arrange
        var brand = new Brand { Id = 12, Name = "Winsor" };
        _brands.Setup(x => x.FindAsync(12)).ReturnsAsync(brand);
        _brands.Setup(x => x.DeleteAsync(brand)).Returns(Task.CompletedTask);
        _paints.Setup(x => x.AnyByBrandIdAsync(12)).ReturnsAsync(false);
        var service = CreateService();

        // Act
        var result = await service.DeleteAsync(12);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);
        _brands.Verify(x => x.DeleteAsync(It.Is<Brand>(b => b.Id == 12)), Times.Once);
        _cache.Verify(x => x.RemoveAsync(CacheKeys.AllBrands, It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(x => x.RemoveAsync(CacheKeys.Brand(12), It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.AtMost(2));
        _paints.Verify(x => x.AnyByBrandIdAsync(It.Is<int>(id => id == 12)), Times.AtLeastOnce);
    }

    /// <summary>
    /// Returns not found for a missing brand and does not check paint usage or delete data.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_MissingBrand_ReturnsNotFound()
    {
        // Arrange
        _brands.Setup(x => x.FindAsync(90)).ReturnsAsync((Brand?)null);
        var service = CreateService();

        // Act
        var result = await service.DeleteAsync(90);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        Assert.Null(result.ErrorMessage);
        _brands.Verify(x => x.DeleteAsync(It.IsAny<Brand>()), Times.Never);
        _paints.Verify(x => x.AnyByBrandIdAsync(It.IsAny<int>()), Times.Never);
        _cache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private BrandService CreateService() => new(
        _brands.Object,
        _paints.Object,
        _mapper.Object,
        _cache.Object,
        Mock.Of<ILogger<BrandService>>(),
        ServiceTestSupport.CreateCacheOptions());
}