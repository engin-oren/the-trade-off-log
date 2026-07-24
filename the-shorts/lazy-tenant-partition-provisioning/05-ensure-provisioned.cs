public async Task EnsureProvisionedAsync(Guid tenantId, string connectionString)
{
    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();
    await using var tx = await conn.BeginTransactionAsync();

    // Serialize provisioning for this tenant across concurrent requests, pods, or processes.
    // Keep the transaction small: partition DDL still takes a short-lived lock on the parent partitioned table.
    var (ns, key) = PartitionLockKey(tenantId);
    await using (var lockCmd = new NpgsqlCommand(
        "SELECT pg_advisory_xact_lock(@ns, @key)", conn, tx))
    {
        lockCmd.Parameters.AddWithValue("ns", ns);
        lockCmd.Parameters.AddWithValue("key", key);
        await lockCmd.ExecuteNonQueryAsync();
    }

    // Re-check inside the lock: another request may have finished first.
    if (await PartitionsExistAsync(conn, tx, tenantId))
    {
        await tx.CommitAsync(); // Release the advisory lock and return
        return;
    }

    await CreateAllPartitionsAsync(conn, tx, tenantId);

    await tx.CommitAsync(); // Commit the DDL and release the advisory lock
}
