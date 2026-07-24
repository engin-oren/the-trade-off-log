CREATE TABLE orders (
    id         uuid not null,
    tenant_id  uuid not null,
    -- ... columns ...
    primary key (id, tenant_id)
) PARTITION BY LIST (tenant_id);

-- Optional: if you keep a DEFAULT partition, do not treat it as a normal destination.
-- Without it, escaped writes fail loudly. With it, they are captured silently, so it should stay empty and be monitored.
CREATE TABLE orders_default PARTITION OF orders DEFAULT;
