public async Task<TResponse> Handle(
    TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
{
    var spec = CacheAttribute.For(request);   // { Name, Scope } or null
    if (spec is null)
        return await next();                   // not cached — pass through

    var version = await _redis.GetCounterAsync(VersionKey(spec));  // 0 when absent
    var key = $"q:{spec.Name}:v{version}:{Hash(request)}{ScopeSuffix(spec)}";

    if (await _redis.GetAsync<TResponse>(key) is { } hit)
        return hit;

    var result = await next();
    await _redis.SetAsync(key, result, ttl: TimeSpan.FromMinutes(30));
    return result;
}

static string VersionKey(CacheSpec s) => $"ver:{s.Name}{ScopeSuffix(s)}";

static string Hash(object request)
{
    var json  = JsonSerializer.Serialize(request);
    var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(json));
    return Convert.ToHexString(bytes)[..16].ToLowerInvariant();  // arguments fingerprint
}
