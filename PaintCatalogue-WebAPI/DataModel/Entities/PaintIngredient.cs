namespace PaintCatalogue_WebAPI.DataModel.Entities;

public class PaintIngredient
{
    public int PaintId { get; set; }

    public int PigmentId { get; set; }

    public bool IsPrimary { get; set; }

    public Paint Paint { get; set; } = null!;

    public Pigment Pigment { get; set; } = null!;
}