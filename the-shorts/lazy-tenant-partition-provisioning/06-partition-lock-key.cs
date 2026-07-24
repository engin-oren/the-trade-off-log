// Stable advisory-lock key for one tenant.
// Fixed namespace for partition provisioning + hash of the full tenant id
static (int ns, int key) PartitionLockKey(Guid tenantId)
{
    const int ns = 0x50_41_52_54; // "PART" as ASCII
    Span<byte> bytes = stackalloc byte[16];
    tenantId.TryWriteBytes(bytes);
    int key = unchecked((int)Crc32.HashToUInt32(bytes));
    return (ns, key);
}
