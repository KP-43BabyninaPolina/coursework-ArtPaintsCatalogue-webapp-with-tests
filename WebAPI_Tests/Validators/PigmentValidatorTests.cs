using PaintCatalogue_WebAPI.Dtos.Pigment;
using PaintCatalogue_WebAPI.Dtos.Validators;

namespace WebAPI_Tests.Validators;

public class PigmentValidatorTests
{
    private readonly PigmentValidator _validator = new();

    /// <summary>
    /// Accepts a correctly formatted pigment code and name.
    /// </summary>
    [Theory]
    [InlineData("PBk1")]
    [InlineData("NY3")]
    public void Validate_ValidPigmentCodes_AreValid(string code)
    {
        // Arrange
        var dto = new PigmentCreateDto { Code = code, Name = "Ultramarine" };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Rejects pigment codes that violate the pigment-code format.
    /// </summary>
    [Theory]
    [InlineData("XBk1")]
    [InlineData("PBk0")]
    [InlineData("Pxx1")]
    public void Validate_InvalidPigmentCodes_AreInvalid(string code)
    {
        // Arrange
        var dto = new PigmentCreateDto { Code = code, Name = "Ultramarine" };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Code));
    }

    /// <summary>
    /// Accepts a pigment name at the maximum length and rejects a name exceeding it.
    /// </summary>
    [Theory]
    [InlineData(50, true)]
    [InlineData(51, false)]
    public void Validate_NameLength_EnforcesMaximum(int length, bool isValid)
    {
        // Arrange
        var dto = new PigmentCreateDto { Code = "PBk1", Name = new string('x', length) };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.Equal(isValid, result.IsValid);
    }

    /// <summary>
    /// Rejects a pigment name shorter than the required minimum.
    /// </summary>
    [Fact]
    public void Validate_NameTooShort_IsInvalid()
    {
        // Arrange
        var dto = new PigmentCreateDto { Code = "PBk1", Name = "x" };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
    }
}