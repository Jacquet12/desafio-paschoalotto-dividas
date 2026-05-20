using Microsoft.Extensions.Caching.Memory;
using Paschoalotto.Debts.Application.Interfaces;

namespace Paschoalotto.Debts.Infrastructure.Cache;

public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;

    public MemoryCacheService(IMemoryCache memoryCache) => _memoryCache = memoryCache;

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        _memoryCache.TryGetValue(key, out T? value);
        return Task.FromResult(value);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default)
    {
        _memoryCache.Set(key, value, expiration);
        return Task.CompletedTask;
    }
}
