var keys = server.Keys(pattern: "orgtypes:*");
foreach (var key in keys)
    await db.KeyDeleteAsync(key);
