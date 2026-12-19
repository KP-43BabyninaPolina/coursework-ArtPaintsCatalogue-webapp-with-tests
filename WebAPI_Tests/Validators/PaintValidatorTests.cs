using PaintCatalogue_WebAPI.DataModel.Entities.Enums;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Dtos.Validators;

namespace WebAPI_Tests.Validators;

public class PaintValidatorTests
{
    private readonly PaintValidator _validator = new();

    /// <summary>
    /// Accepts a paint with valid values and a valid ingredient.
    /// </summary>
    [Fact]
    public void Validate_ValidPaint_IsValid()
    {
        // Arrange
        var dto = ValidPaint();
        dto.Ingredients.Add(new PaintIngredientInputDto { PigmentId = 1, IsPrimary = true });

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Rejects a color code that does not contain exactly three digits.
    /// </summary>
    [Fact]
    public void Validate_InvalidColorCode_IsInvalid()
    {
        // Arrange
        var dto = ValidPaint();
        dto.ColorCode = "12A";

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.ColorCode));
    }

    /// <summary>
    /// Accepts color names within the inclusive length limits and rejects names outside them.
    /// </summary>
    [Theory]
    [InlineData(2, true)]
    [InlineData(50, true)]
    [InlineData(1, false)]
    [InlineData(51, false)]
    public void Validate_ColorNameLength_EnforcesInclusiveLimits(int length, bool isValid)
    {
        // Arrange
        var dto = ValidPaint();
        dto.ColorName = new string('x', length);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.Equal(isValid, result.IsValid);
    }

    /// <summary>
    /// Accepts defined transparency values and rejects values outside the enum.
    /// </summary>
    [Theory]
    [InlineData(Transparency.Opaque, true)]
    [InlineData(Transparency.SemiTransparent, true)]
    [InlineData(Transparency.Transparent, true)]
    [InlineData((Transparency)(-1), false)]
    [InlineData((Transparency)3, false)]
    public void Validate_Transparency_RequiresDefinedEnumValue(Transparency transparency, bool isValid)
    {
        // Arrange
        var dto = ValidPaint();
        dto.Transparency = (Transparency)transparency;

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.Equal(isValid, result.IsValid);
    }

    /// <summary>
    /// Accepts defined paint type values and rejects values outside the enum.
    /// </summary>
    [Theory]
    [InlineData(PaintType.Watercolor, true)]
    [InlineData(PaintType.Gouache, true)]
    [InlineData(PaintType.Acrylic, true)]
    [InlineData(PaintType.Oil, true)]
    [InlineData((PaintType)(-1), false)]
    [InlineData((PaintType)4, false)]
    public void Validate_PaintType_RequiresDefinedEnumValue(PaintType type, bool isValid)
    {
        // Arrange
        var dto = ValidPaint();
        dto.Type = type;

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.Equal(isValid, result.IsValid);
    }

    /// <summary>
    /// Accepts both inclusive lightfastness limits and rejects values outside them.
    /// </summary>
    [Theory]
    [InlineData(1, true)]
    [InlineData(5, true)]
    [InlineData(0, false)]
    [InlineData(6, false)]
    public void Validate_Lightfastness_EnforcesInclusiveLimits(int lightfastness, bool isValid)
    {
        // Arrange
        var dto = ValidPaint();
        dto.Lightfastness = lightfastness;

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.Equal(isValid, result.IsValid);
    }

    /// <summary>
    /// Rejects a zero price because paint must cost more than zero.
    /// </summary>
    [Fact]
    public void Validate_ZeroPrice_IsInvalid()
    {
        // Arrange
        var dto = ValidPaint();
        dto.Price = 0;

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Price));
    }

    /// <summary>
    /// Rejects a zero volume because paint volume must be positive.
    /// </summary>
    [Fact]
    public void Validate_ZeroVolume_IsInvalid()
    {
        // Arrange
        var dto = ValidPaint();
        dto.Volume = 0;

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Volume));
    }

    /// <summary>
    /// Allows exactly five ingredients and rejects six ingredients.
    /// </summary>
    [Theory]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void Validate_IngredientCount_EnforcesMaximum(int ingredientCount, bool isValid)
    {
        // Arrange
        var dto = ValidPaint();
        dto.Ingredients = Enumerable.Range(1, ingredientCount)
            .Select(id => new PaintIngredientInputDto { PigmentId = id })
            .ToList();

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.Equal(isValid, result.IsValid);
    }

    /// <summary>
    /// Rejects a pigment that appears more than once in the ingredient list.
    /// </summary>
    [Fact]
    public void Validate_DuplicatePigment_IsInvalid()
    {
        // Arrange
        var dto = ValidPaint();
        dto.Ingredients =
        [
            new PaintIngredientInputDto { PigmentId = 3 },
            new PaintIngredientInputDto { PigmentId = 3 }
        ];

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.ErrorMessage.Contains("only be listed once"));
    }

    /// <summary>
    /// Rejects a paint with more than one primary pigment.
    /// </summary>
    [Fact]
    public void Validate_MultiplePrimaryPigments_IsInvalid()
    {
        // Arrange
        var dto = ValidPaint();
        dto.Ingredients =
        [
            new PaintIngredientInputDto { PigmentId = 1, IsPrimary = true },
            new PaintIngredientInputDto { PigmentId = 2, IsPrimary = true }
        ];

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.ErrorMessage.Contains("no more than one primary"));
    }

    /// <summary>
    /// Rejects undefined paint type enum values.
    /// </summary>
    [Fact]
    public void Validate_UnknownPaintType_IsInvalid()
    {
        // Arrange
        var dto = ValidPaint();
        dto.Type = (PaintType)999;

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    private static PaintCreateDto ValidPaint() => new()
    {
        ColorCode = "007",
        ColorName = "Ultramarine",
        Type = PaintType.Watercolor,
        Price = 1,
        Volume = 1,
        Lightfastness = 3,
        Transparency = Transparency.Opaque,
        BrandId = 1
    };
}