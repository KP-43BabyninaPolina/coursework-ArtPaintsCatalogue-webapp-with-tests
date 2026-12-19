using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Moq;
using PaintCatalogue_WebAPI.Options;

namespace WebAPI_Tests.TestSupport;

internal static class ServiceTestSupport
{
    public static Mock<IDistributedCache> CreateCacheMock()
    {
        var cache = new Mock<IDistributedCache>();
        cache.Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);
        cache.Setup(x => x.SetAsync(
                It.IsAny<string>(),
                It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        cache.Setup(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        return cache;
    }

    public static IOptionsSnapshot<CacheOptions> CreateCacheOptions()
    {
        var options = new Mock<IOptionsSnapshot<CacheOptions>>();
        options.Setup(x => x.Value).Returns(new CacheOptions());
        return options.Object;
    }
}