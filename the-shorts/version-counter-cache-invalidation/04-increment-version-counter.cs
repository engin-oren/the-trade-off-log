// runs after a successful command in the same pipeline
foreach (var name in InvalidatesAttribute.For(request))
    await _redis.IncrementAsync(VersionKey(name, scope));   // INCR — O(1), no scan
