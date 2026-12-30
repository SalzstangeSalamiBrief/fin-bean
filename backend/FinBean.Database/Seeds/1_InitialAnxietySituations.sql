DO $$
DECLARE
    utc_now TIMESTAMP := now() AT TIME ZONE 'utc';
    system_user UUID := '00000000-0000-0000-0000-000000000000';
BEGIN
    INSERT INTO "AnxietySituations" ("EnName", "GerName", "CreatedAt", "UpdatedAt", "CreatedBy", "UpdatedBy")
    VALUES ('Taking a walk',  'Spazierengehen',   utc_now, utc_now, system_user, system_user),
           ('Riding a train', 'Bahnfahren',       utc_now, utc_now, system_user, system_user),
           ('Eat outside',    'Außerhalb essen', utc_now, utc_now, system_user, system_user);
END $$;