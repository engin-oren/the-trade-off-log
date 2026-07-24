// Process-local cache. Stores the provisioning version last applied per tenant.
private readonly ConcurrentDictionary<Guid, int> _provisioned = new();

public bool Contains(Guid tenantId) =>
    _provisioned.TryGetValue(tenantId, out var v) && v == ProvisioningVersion.Current;

public void Add(Guid tenantId) => _provisioned[tenantId] = ProvisioningVersion.Current;
