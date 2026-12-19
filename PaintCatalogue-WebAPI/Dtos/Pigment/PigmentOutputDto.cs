namespace PaintCatalogue_WebAPI.Dtos.Pigment;

public class PigmentOutputDto
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsNatural { get; set; }
}