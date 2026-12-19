namespace PaintCatalogue_WebAPI.Dtos.Paint;

public class PaintIngredientOutputDto
{
    public int PigmentId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsNatural { get; set; }

    public bool IsPrimary { get; set; }
}