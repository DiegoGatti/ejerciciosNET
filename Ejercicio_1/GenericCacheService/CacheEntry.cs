using System;

namespace GenericCacheService;

public sealed class CacheEntry<T>(T value, TimeSpan? TTL, TimeProvider timeProvider) : ICacheEntry
{
    public T Value { get; } = value;
    public DateTimeOffset? ExpirationDate { get; } = TTL.HasValue ? timeProvider.GetUtcNow().Add(TTL.Value) : null;

    public bool IsExpired(DateTimeOffset now)
    {
        return ExpirationDate.HasValue && ExpirationDate <= now;
    }
}
