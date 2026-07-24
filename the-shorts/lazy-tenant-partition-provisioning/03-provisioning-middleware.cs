public async Task InvokeAsync(HttpContext context, ITenantPartitionProvisioner provisioner)
{
    var tenant = context.GetTenant();

    // Fast path: skip provisioning if this process already recorded the tenant.
    if (tenant is not null && !_provisioningCache.Contains(tenant.Id))
    {
        try
        {
            await provisioner.EnsureProvisionedAsync(tenant.Id, tenant.ConnectionString);
            _provisioningCache.Add(tenant.Id);
        }
        catch (Exception ex)
        {
            // Fail closed: return 503 instead of continuing with unready tenant storage.
            _logger.LogError(ex, "Partition provisioning failed for {TenantId}", tenant.Id);
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return;
        }
    }

    await _next(context);
}
