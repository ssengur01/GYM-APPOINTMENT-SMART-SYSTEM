-- SuperAdmin sifresini guncelle
UPDATE Users 
SET PasswordHash = '$2a$11$XSKq7AhwjEwMPzE/L6SzxucC12F8FdkV3D1EWV1FabOBq7uPE5AjS'
WHERE Email = 'superadmin@test.com';

SELECT 'SuperAdmin sifresi guncellendi!' AS Mesaj;
SELECT Id, Email, Role, IsActive, TenantId, LEN(PasswordHash) AS PasswordHashLength
FROM Users 
WHERE Email = 'superadmin@test.com';
