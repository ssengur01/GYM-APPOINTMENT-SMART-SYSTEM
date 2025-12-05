namespace SporSalonuRandevuSistemi.Application.Interfaces;

/// <summary>
/// Service for caching data in memory to improve performance
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Gets a cached value or sets it using the factory function if not found
    /// </summary>
    /// <typeparam name="T">Type of the cached value</typeparam>
    /// <param name="key">Cache key</param>
    /// <param name="factory">Factory function to create the value if not cached</param>
    /// <param name="expiration">Cache expiration time</param>
    /// <returns>The cached or newly created value</returns>
    Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration) where T : class;

    /// <summary>
    /// Removes a specific cache entry
    /// </summary>
    /// <param name="key">Cache key to remove</param>
    void Remove(string key);

    /// <summary>
    /// Removes all cache entries that start with the specified prefix
    /// </summary>
    /// <param name="prefix">Prefix to match cache keys</param>
    void RemoveByPrefix(string prefix);
}
