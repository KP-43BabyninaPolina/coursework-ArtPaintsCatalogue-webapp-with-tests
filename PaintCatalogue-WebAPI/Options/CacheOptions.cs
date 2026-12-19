using Microsoft.Extensions.Caching.Distributed;

namespace PaintCatalogue_WebAPI.Options;

public class CacheOptions
{
    public const string SectionName = "CacheSettings";

    public CacheEntrySettings Brands { get; set; } = new();
    public CacheEntrySettings Pigments { get; set; } = new();
    public CacheEntrySettings Paints { get; set; } = new();
    public CacheEntrySettings BrandPaints { get; set; } = new();
    public CacheEntrySettings PigmentPaints { get; set; } = new();
}

public class CacheEntrySettings
{
    public int AbsoluteExpirationSeconds { get; set; } = 300;
    public int SlidingExpirationSeconds { get; set; } = 120;

    public DistributedCacheEntryOptions ToDistributedCacheOptions() => new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(AbsoluteExpirationSeconds),
        SlidingExpiration = TimeSpan.FromSeconds(SlidingExpirationSeconds)
    };
}