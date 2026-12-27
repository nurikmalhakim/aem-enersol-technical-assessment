WITH LatestUpdated AS (
    SELECT
        p.UniqueName AS PlatformName,
        w.Id,
        w.PlatformId,
        w.UniqueName,
        w.Latitude,
        w.Longitude,
        w.CreatedAt,
        w.UpdatedAt,
        ROW_NUMBER() OVER (PARTITION BY w.PlatformId ORDER BY w.UpdatedAt DESC) AS rn
    FROM dbo.Wells w
    INNER JOIN dbo.Platforms p ON p.Id = w.PlatformId
)
SELECT
    PlatformName,
    Id,
    PlatformId,
    UniqueName,
    Latitude,
    Longitude,
    CreatedAt,
    UpdatedAt
FROM LatestUpdated
WHERE rn = 1;