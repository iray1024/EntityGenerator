using Microsoft.Extensions.Caching.Memory;
using SqlSugar;
using System.Collections.Concurrent;

namespace EntityGenerator.Core.Framework.Impl;

internal class InMemoryCacheService(IMemoryCache memoryCache) : ICacheService
{
    private static readonly ConcurrentDictionary<string, object?> _cacheKeys = new();

    public void Add<V>(string key, V value)
    {
        Add(key, value, 1000);
    }

    public void Add<V>(string key, V value, int cacheDurationInSeconds)
    {
        GetOrCreate(key, () => value, cacheDurationInSeconds);

        _cacheKeys.TryAdd(key, null);
    }

    public bool ContainsKey<V>(string key)
    {
        return memoryCache.TryGetValue(key, out _);
    }

    public V Get<V>(string key)
    {
        if (memoryCache.TryGetValue(key, out var value))
        {
            if (value is V v)
            {
                return v;
            }
        }

        return default!;
    }

    public IEnumerable<string> GetAllKey<V>()
    {
        return _cacheKeys.Keys;
    }

    public V GetOrCreate<V>(string cacheKey, Func<V> create, int cacheDurationInSeconds = int.MaxValue)
    {
        V factory(ICacheEntry x)
        {
            var entry = memoryCache.CreateEntry(cacheKey);

            var value = create();
            entry.Value = value;
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(cacheDurationInSeconds);

            return value;
        }

        return memoryCache.GetOrCreate(cacheKey, factory) ?? default!;
    }

    public void Remove<V>(string key)
    {
        memoryCache.Remove(key);
    }
}