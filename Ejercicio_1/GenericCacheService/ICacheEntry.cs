using System;

namespace GenericCacheService;

public interface ICacheEntry
{
    public DateTime? ExpirationDate { get; }

    bool IsExpired(DateTime now);
}
