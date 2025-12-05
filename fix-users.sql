-- Mevcut kullanıcıları sil
DELETE FROM Users WHERE Email IN ('admin@test.com', 'trainer@test.com', 'customer@test.com');

-- Tenant ID'yi al
DECLARE @TenantId INT = (SELECT TOP 1 Id FROM Tenants WHERE ContactEmail = 'test@sporsalonu.com');
DECLARE @PasswordHash NVARCHAR(MAX) = '$2a$11$3U4dMTPQDuDUO18jlDHqdudzoriAfMn0PO8g3Q4XBrozANiFp2v5a';

-- SuperAdmin (Role = 0) - Tenant'a bağlı değil, tüm platformu yönetir
INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
VALUES ('superadmin@test.com', @PasswordHash, 0, 1, @TenantId);

-- StudioAdmin (Role = 1) - Bir tenant'ın yöneticisi
INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
VALUES ('admin@test.com', @PasswordHash, 1, 1, @TenantId);

-- Trainer (Role = 2) - Eğitmen
INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
VALUES ('trainer@test.com', @PasswordHash, 2, 1, @TenantId);

-- Customer (Role = 3) - Müşteri
INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
VALUES ('customer@test.com', @PasswordHash, 3, 1, @TenantId);

PRINT '';
PRINT '=== 4 KULLANICI OLUŞTURULDU ===';
PRINT 'SuperAdmin: superadmin@test.com / Admin123!';
PRINT 'StudioAdmin: admin@test.com / Admin123!';
PRINT 'Trainer: trainer@test.com / Admin123!';
PRINT 'Customer: customer@test.com / Admin123!';
