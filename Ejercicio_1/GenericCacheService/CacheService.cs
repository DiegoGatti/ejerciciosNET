using System;
using System.Diagnostics.CodeAnalysis;

namespace GenericCacheService;

public class CacheService : ICacheService
{
    private readonly object _gate = new();
    private readonly Dictionary<string, ICacheEntry> _store = [];
    private readonly TimeProvider _timeProvider;

    public CacheService(TimeProvider? timeProvider = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public void Clear()
    {
        lock(_gate)
        {
            _store.Clear();
        }
    }

    public bool Contains(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        lock(_gate)
        {
            if(_store.TryGetValue(key, out var cacheEntry))
            {
                if(cacheEntry.IsExpired(_timeProvider.GetUtcNow()))
                {
                    _store.Remove(key);
                    return false;
                }
                return true;
            }
            return false;
        }
    }

    public T Get<T>(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        lock (_gate)
        {
            if(!_store.TryGetValue(key, out var cacheEntry))
            {
                throw new KeyNotFoundException($"key {key} was not found.");
            }

            if(cacheEntry.IsExpired(_timeProvider.GetUtcNow()))
            {
                _store.Remove(key);
                throw new KeyNotFoundException($"key {key} was not found.");
            }

            if(cacheEntry is not CacheEntry<T> typedCacheEntry)
            {
                throw new InvalidCastException($"key {key} does't contain a value of type {typeof(T)}");
            }

            return typedCacheEntry.Value;
        }
    }

    public CacheStatistics GetStatistics()
    {
        throw new NotImplementedException();
    }

    public bool Remove(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        lock(_gate)
        {
            return _store.Remove(key);
        }
    }

    public int RemoveExpired()
    {
        lock(_gate)
        {
            var now = _timeProvider.GetUtcNow();
            var toRemove = _store.Where(v => v.Value.IsExpired(now)).Select(v => v.Key).ToList();

            foreach (var key in toRemove)
            {
                _store.Remove(key);
            }

            return toRemove.Count;
        }
    }

    public void Set<T>(string key, T value, TimeSpan? ttl = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        if (ttl.HasValue && ttl <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(ttl), "TTL must be greater than zero.");
        }
        
        lock (_gate)
        {
            _store[key] = new CacheEntry<T>(value, ttl, _timeProvider);
        }
    }

    public bool TryGet<T>(string key, [MaybeNullWhen(false)] out T? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        lock(_gate)
        {
            if (_store.TryGetValue(key, out ICacheEntry? storedValue))
            {
                if (storedValue.IsExpired(_timeProvider.GetUtcNow()))
                {
                    _store.Remove(key);
                    value = default;
                    return false;
                }

                if (storedValue is CacheEntry<T> typedCacheEntry)
                {
                    value = typedCacheEntry.Value;
                    return true;
                }
            }
        }

        value = default;
        return false;
    }
}
