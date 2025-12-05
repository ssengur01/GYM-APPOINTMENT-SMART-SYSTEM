-- Tum kullanicilarin sifre hash'lerini kontrol et
SELECT 
    Id,
    Email,
    Role,
    IsActive,
    TenantId,
    LEFT(PasswordHash, 20) + '...' AS PasswordHashPreview,
    LEN(PasswordHash) AS HashLength
FROM Users
ORDER BY Id;
