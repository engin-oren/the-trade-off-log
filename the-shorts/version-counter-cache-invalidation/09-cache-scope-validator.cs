foreach (var q in CachedQueries(scope: CacheScope.All))
{
    if (q.HasAttribute<CacheScopeVerified>()) continue;     // explicit, reviewed opt-out
    if (HandlerDependsOn<ICurrentUser>(q))
        errors.Add($"{q.Name}: cached at CacheScope.All but the handler reads ICurrentUser " +
                   "— per-user data in a shared key.");
}
if (errors.Count > 0)
    throw new CacheConfigurationException(errors);          // fail closed, at boot
