namespace PaintCatalogue_WebAPI.DataModel.Entities;

public class Pigment : IEntity<int>
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsNatural { get; set; }

    public ICollection<PaintIngredient> PaintIngredients { get; set; } = [];
}