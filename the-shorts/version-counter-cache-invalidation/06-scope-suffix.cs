static string ScopeSuffix(CacheSpec s) => s.Scope switch
{
    CacheScope.All          => "",
    CacheScope.Organization => $":org:{s.OrgId}",
    CacheScope.Unit         => $":unit:{s.UnitId}",
    CacheScope.User         => $":user:{s.UserId}",
    _ => throw new UnreachableException()
};
