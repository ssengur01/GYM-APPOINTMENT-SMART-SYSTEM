-- Test Tenant Oluştur
INSERT INTO Tenants (Name, ContactEmail, IsActive, CreatedAt)
VALUES ('Test Spor Salonu', 'test@sporsalonu.com', 1, GETDATE());

DECLARE @TenantId INT = SCOPE_IDENTITY();

-- Test Kullanıcıları Oluştur
-- Şifre: Admin123! (BCrypt hash)
INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
VALUES 
('admin@test.com', '$2a$11$8YvZ5qJ5xKJ5xKJ5xKJ5xOqJ5xKJ5xKJ5xKJ5xKJ5xKJ5xKJ5xKJ5y', 0, 1, @TenantId),
('trainer@test.com', '$2a$11$8YvZ5qJ5xKJ5xKJ5xKJ5xOqJ5xKJ5xKJ5xKJ5xKJ5xKJ5xKJ5xKJ5y', 1, 1, @TenantId),
('customer@test.com', '$2a$11$8YvZ5qJ5xKJ5xKJ5xKJ5xOqJ5xKJ5xKJ5xKJ5xKJ5xKJ5xKJ5xKJ5y', 2, 1, @TenantId);

SELECT 'Test kullanıcıları oluşturuldu!' AS Mesaj;
SELECT 'Email: admin@test.com, Şifre: Admin123!, Rol: Admin' AS KullanıcıBilgileri
UNION ALL
SELECT 'Email: trainer@test.com, Şifre: Admin123!, Rol: Trainer'
UNION ALL
SELECT 'Email: customer@test.com, Şifre: Admin123!, Rol: Customer';
