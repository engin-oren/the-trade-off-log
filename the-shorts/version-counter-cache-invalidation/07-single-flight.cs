var gate = _locks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
await gate.WaitAsync(ct);
try
{
    if (await _redis.GetAsync<TResponse>(key) is { } hit)   // double-check inside the lock
        return hit;

    var result = await next();
    await _redis.SetAsync(key, result, ttl);
    return result;
}
finally { gate.Release(); }
