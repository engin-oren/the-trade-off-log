[Cache("my.dashboard", CacheScope.All)]          // one shared entry for everyone
public record GetMyDashboard() : IRequest<Dashboard>;

// handler:
var me = _currentUser.Id;                          // ...but the result is per-user
return await BuildDashboardFor(me);
