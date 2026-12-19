namespace PaintCatalogue_WebAPI.Utils;

public static class CacheKeys
{
    public const string AllBrands = "brands:all";
    public const string AllPigments = "pigments:all";
    public const string AllPaints = "paints:all";

    public static string Brand(int id) => $"brand:{id}";
    public static string Pigment(int id) => $"pigment:{id}";
    public static string Paint(int id) => $"paint:{id}";
    public static string PaintsByBrand(int brandId) => $"brand:{brandId}:paints";
    public static string PaintsByPigment(int pigmentId) => $"pigment:{pigmentId}:paints";
}