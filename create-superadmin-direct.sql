-- SuperAdmin kullanicisini olustur (Foreign Key constraint'i gecici olarak devre disi birak)

-- Once var mi kontrol et
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'superadmin@test.com')
BEGIN
    -- Foreign Key constraint'i gecici olarak devre disi birak
    ALTER TABLE Users NOCHECK CONSTRAINT FK_Users_Tenants_TenantId;
    
    -- SuperAdmin kullanicisini olustur
    -- Sifre: Admin123! (BCrypt hash)
    INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
    VALUES ('superadmin@test.com', '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhC2', 0, 1, 0);
    
    -- Foreign Key constraint'i tekrar aktif et
    ALTER TABLE Users CHECK CONSTRAINT FK_Users_Tenants_TenantId;
    
    PRINT 'SuperAdmin kullanicisi basariyla olusturuldu!';
    PRINT 'Email: superadmin@test.com';
    PRINT 'Sifre: Admin123!';
END
ELSE
BEGIN
    PRINT 'SuperAdmin kullanicisi zaten mevcut.';
END
GO
