-- Test Tenant Oluştur
IF NOT EXISTS (SELECT 1 FROM Tenants WHERE ContactEmail = 'test@sporsalonu.com')
BEGIN
    INSERT INTO Tenants (Name, ContactEmail, IsActive, CreatedAt)
    VALUES ('Test Spor Salonu', 'test@sporsalonu.com', 1, GETDATE());
END

DECLARE @TenantId INT = (SELECT TOP 1 Id FROM Tenants WHERE ContactEmail = 'test@sporsalonu.com');

-- Test Kullanıcıları Oluştur
-- Şifre: Admin123!
-- BCrypt hash for "Admin123!"
DECLARE @PasswordHash NVARCHAR(MAX) = '$2a$11$3U4dMTPQDuDUO18jlDHqdudzoriAfMn0PO8g3Q4XBrozANiFp2v5a';

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@test.com')
BEGIN
    INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
    VALUES ('admin@test.com', @PasswordHash, 0, 1, @TenantId);
    PRINT 'Admin kullanıcısı oluşturuldu: admin@test.com / Admin123!';
END

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'trainer@test.com')
BEGIN
    INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
    VALUES ('trainer@test.com', @PasswordHash, 1, 1, @TenantId);
    PRINT 'Trainer kullanıcısı oluşturuldu: trainer@test.com / Admin123!';
END

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'customer@test.com')
BEGIN
    INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
    VALUES ('customer@test.com', @PasswordHash, 2, 1, @TenantId);
    PRINT 'Customer kullanıcısı oluşturuldu: customer@test.com / Admin123!';
END

PRINT '';
PRINT '=== GİRİŞ BİLGİLERİ ===';
PRINT 'Admin: admin@test.com / Admin123!';
PRINT 'Trainer: trainer@test.com / Admin123!';
PRINT 'Customer: customer@test.com / Admin123!';
