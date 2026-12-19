using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Dtos.Pigment;
using PaintCatalogue_WebAPI.Repositories.Contracts;
using PaintCatalogue_WebAPI.Services;
using PaintCatalogue_WebAPI.Utils;
using WebAPI_Tests.TestSupport;

namespace WebAPI_Tests.Services;

public class PigmentServiceTests
{
    private readonly Mock<IPigmentRepository> _pigments = new();
    private readonly Mock<IPaintRepository> _paints = new();
    private readonly Mock<IDistributedCache> _cache = ServiceTestSupport.CreateCacheMock();
    private readonly Mock<AutoMapper.IMapper> _mapper = new();

    /// <summary>
    /// Trims a new pigment code, derives its natural status, stores it, and clears the catalogue cache.
    /// </summary>
    [Fact]
    public async Task CreateAsync_NewNaturalPigment_SavesAndInvalidatesCache()
    {
        // Arrange
        var dto = new PigmentCreateDto { Code = " NBr4 ", Name = "Natural brown" };
        _pigments.Setup(x => x.ExistsByCodeAsync("NBr4", It.IsAny<int?>())).ReturnsAsync(false);
        _pigments.Setup(x => x.AddAsync(It.IsAny<Pigment>())).Returns(Task.CompletedTask);
        _mapper.Setup(x => x.Map<Pigment>(It.IsAny<PigmentCreateDto>()))
            .Returns((PigmentCreateDto input) => new Pigment { Code = input.Code, Name = input.Name });
        _mapper.Setup(x => x.Map<PigmentOutputDto>(It.IsAny<Pigment>()))
            .Returns((Pigment pigment) => new PigmentOutputDto
            {
                Id = pigment.Id,
                Code = pigment.Code,
                Name = pigment.Name,
                IsNatural = pigment.IsNatural
            });
        var service = CreateService();

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("NBr4", result.Data.Code);
        Assert.True(result.Data.IsNatural);
        _pigments.Verify(x => x.AddAsync(It.Is<Pigment>(p => p.Code == "NBr4" && p.IsNatural)), Times.Once);
        _cache.Verify(x => x.RemoveAsync(CacheKeys.AllPigments, It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Rejects a pigment code already present in the catalogue without writing or invalidating cache.
    /// </summary>
    [Fact]
    public async Task CreateAsync_DuplicateCode_ReturnsConflictWithoutSaving()
    {
        // Arrange
        var dto = new PigmentCreateDto { Code = "PBk1", Name = "Black" };
        _pigments.Setup(x => x.ExistsByCodeAsync("PBk1", It.IsAny<int?>())).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(StatusCodes.Status409Conflict, result.StatusCode);
        Assert.Null(result.Data);
        Assert.NotEqual(StatusCodes.Status200OK, result.StatusCode);
        _pigments.Verify(x => x.AddAsync(It.IsAny<Pigment>()), Times.Never);
        _cache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Returns not found when updating a pigment ID that does not exist and avoids repository writes.
    /// </summary>
    [Fact]
    public async Task UpdateAsync_MissingPigment_ReturnsNotFound()
    {
        // Arrange
        _pigments.Setup(x => x.FindAsync(41)).ReturnsAsync((Pigment?)null);
        var service = CreateService();

        // Act
        var result = await service.UpdateAsync(41, new PigmentCreateDto { Code = "PBk1", Name = "Black" });

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        Assert.Equal(ErrorMessages.PigmentNotFound(41), result.ErrorMessage);
        _pigments.Verify(x => x.UpdateAsync(It.IsAny<Pigment>()), Times.Never);
        _pigments.Verify(x => x.ExistsByCodeAsync(It.IsAny<string>(), It.IsAny<int?>()), Times.Never);
        _cache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>
    /// Prevents deleting a pigment while it is referenced by a paint.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_PigmentInUse_ReturnsConflictWithoutDeleting()
    {
        // Arrange
        var pigment = new Pigment { Id = 8, Code = "PBk1", Name = "Black" };
        _pigments.Setup(x => x.FindAsync(8)).ReturnsAsync(pigment);
        _pigments.Setup(x => x.IsUsedInAnyPaintAsync(8)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.DeleteAsync(8);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(StatusCodes.Status409Conflict, result.StatusCode);
        Assert.Equal(ErrorMessages.CannotDeletePigmentWithPaints, result.ErrorMessage);
        _pigments.Verify(x => x.DeleteAsync(It.IsAny<Pigment>()), Times.Never);
        _cache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private PigmentService CreateService() => new(
        _pigments.Object,
        _paints.Object,
        _mapper.Object,
        _cache.Object,
        Mock.Of<ILogger<PigmentService>>(),
        ServiceTestSupport.CreateCacheOptions());
}