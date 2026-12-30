using System;

namespace GenericCacheService;

public interface ICacheEntry
{
    public DateTimeOffset? ExpirationDate { get; }

    bool IsExpired(DateTimeOffset now);
}
