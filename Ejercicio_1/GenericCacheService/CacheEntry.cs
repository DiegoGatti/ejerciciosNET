using System;

namespace GenericCacheService;

public sealed class CacheEntry<T>(T value, TimeSpan? TTL) : ICacheEntry
{
    public T Value { get; } = value;
    public DateTime? ExpirationDate { get; } = TTL.HasValue ? DateTime.UtcNow.Add(TTL.Value) : null;

    public bool IsExpired(DateTime now)
    {
        return ExpirationDate.HasValue && ExpirationDate <= now;
    }
}
