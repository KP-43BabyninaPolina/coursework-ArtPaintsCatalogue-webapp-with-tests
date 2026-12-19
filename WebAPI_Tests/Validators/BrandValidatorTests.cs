using PaintCatalogue_WebAPI.Dtos.Brand;
using PaintCatalogue_WebAPI.Dtos.Validators;

namespace WebAPI_Tests.Validators;

public class BrandValidatorTests
{
    private readonly BrandValidator _validator = new();

    /// <summary>
    /// Confirms a brand with valid required fields passes validation.
    /// </summary>
    [Fact]
    public void Validate_ValidBrand_IsValid()
    {
        // Arrange
        var dto = new BrandCreateDto { Name = "Winsor", Country = "United Kingdom", Description = "Artist paints" };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    /// <summary>
    /// Rejects a brand name that is shorter than the minimum length.
    /// </summary>
    [Fact]
    public void Validate_NameTooShort_IsInvalid()
    {
        // Arrange
        var dto = new BrandCreateDto { Name = "A", Country = "France" };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Name));
    }

    /// <summary>
    /// Rejects an empty country value.
    /// </summary>
    [Fact]
    public void Validate_EmptyCountry_IsInvalid()
    {
        // Arrange
        var dto = new BrandCreateDto { Name = "Winsor", Country = "" };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    /// <summary>
    /// Accepts a description at the maximum length and rejects one character beyond it.
    /// </summary>
    [Theory]
    [InlineData(500, true)]
    [InlineData(501, false)]
    public void Validate_DescriptionLength_EnforcesMaximum(int length, bool isValid)
    {
        // Arrange
        var dto = new BrandCreateDto
        {
            Name = "Winsor",
            Country = "France",
            Description = new string('x', length)
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.Equal(isValid, result.IsValid);
    }
}