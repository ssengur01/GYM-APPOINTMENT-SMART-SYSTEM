using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// In-memory cache service implementation using IMemoryCache
/// </summary>
public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly ConcurrentDictionary<string, byte> _keys;

    public MemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
        _keys = new ConcurrentDictionary<string, byte>();
    }

    /// <inheritdoc/>
    public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration) where T : class
    {
        // Try to get from cache
        if (_cache.TryGetValue(key, out T? cached))
        {
            return cached;
        }

        // Not in cache, create new value
        var value = await factory();
        
        if (value != null)
        {
            // Set cache options
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            // Register callback to remove key from tracking when evicted
            cacheOptions.RegisterPostEvictionCallback((evictedKey, evictedValue, reason, state) =>
            {
                _keys.TryRemove(evictedKey.ToString()!, out _);
            });

            // Add to cache
            _cache.Set(key, value, cacheOptions);
            
            // Track the key
            _keys.TryAdd(key, 0);
        }

        return value;
    }

    /// <inheritdoc/>
    public void Remove(string key)
    {
        _cache.Remove(key);
        _keys.TryRemove(key, out _);
    }

    /// <inheritdoc/>
    public void RemoveByPrefix(string prefix)
    {
        // Find all keys that start with the prefix
        var keysToRemove = _keys.Keys.Where(k => k.StartsWith(prefix)).ToList();

        // Remove each matching key
        foreach (var key in keysToRemove)
        {
            Remove(key);
        }
    }
}
