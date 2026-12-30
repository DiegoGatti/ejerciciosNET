using System;
using System.Diagnostics.CodeAnalysis;

namespace GenericCacheService;

public interface ICacheService
{
    void Set<T>(string key, T value, TimeSpan? ttl = null);

    T Get<T>(string key);

    bool TryGet<T>(string key, [MaybeNullWhen(false)] out T? value);

    bool Remove(string key);

    bool Contains(string key);

    void Clear();

    int RemoveExpired();

    CacheStatistics GetStatistics();
}

public record CacheStatistics
{
    public int currentEntries;
    public int cacheHits;
    public int cacheMisses;
    public int expiredEntries;
}