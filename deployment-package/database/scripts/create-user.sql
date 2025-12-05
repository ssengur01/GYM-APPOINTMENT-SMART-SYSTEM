-- Create Application User for Spor Salonu Randevu Sistemi
-- This script creates a SQL login and database user with appropriate permissions

USE master;
GO

-- Variables (Update these values)
DECLARE @LoginName NVARCHAR(128) = 'sporsalonu_app';
DECLARE @Password NVARCHAR(128) = 'CHANGE_THIS_PASSWORD_123!';
DECLARE @DatabaseName NVARCHAR(128) = 'SporSalonuRandevuDB';

-- Check if login already exists
IF EXISTS (SELECT name FROM sys.server_principals WHERE name = @LoginName)
BEGIN
    PRINT 'Login ' + @LoginName + ' already exists.'
    PRINT 'If you want to recreate it, please drop it manually first.'
    -- Uncomment to drop and recreate
    -- DROP LOGIN sporsalonu_app;
    -- PRINT 'Existing login dropped.'
END
ELSE
BEGIN
    -- Create SQL login
    DECLARE @CreateLoginSQL NVARCHAR(MAX);
    SET @CreateLoginSQL = 'CREATE LOGIN ' + QUOTENAME(@LoginName) + 
                          ' WITH PASSWORD = ''' + @Password + ''', ' +
                          'DEFAULT_DATABASE = ' + QUOTENAME(@DatabaseName) + ', ' +
                          'CHECK_EXPIRATION = OFF, ' +
                          'CHECK_POLICY = OFF;';
    
    EXEC sp_executesql @CreateLoginSQL;
    PRINT 'Login ' + @LoginName + ' created successfully.';
END
GO

-- Switch to application database
USE SporSalonuRandevuDB;
GO

DECLARE @LoginName NVARCHAR(128) = 'sporsalonu_app';

-- Check if user already exists in database
IF EXISTS (SELECT name FROM sys.database_principals WHERE name = @LoginName)
BEGIN
    PRINT 'User ' + @LoginName + ' already exists in database.';
END
ELSE
BEGIN
    -- Create database user
    DECLARE @CreateUserSQL NVARCHAR(MAX);
    SET @CreateUserSQL = 'CREATE USER ' + QUOTENAME(@LoginName) + 
                         ' FOR LOGIN ' + QUOTENAME(@LoginName) + ';';
    
    EXEC sp_executesql @CreateUserSQL;
    PRINT 'User ' + @LoginName + ' created in database.';
END
GO

-- Grant permissions
DECLARE @LoginName NVARCHAR(128) = 'sporsalonu_app';

-- Add user to database roles
ALTER ROLE db_datareader ADD MEMBER sporsalonu_app;
ALTER ROLE db_datawriter ADD MEMBER sporsalonu_app;
ALTER ROLE db_ddladmin ADD MEMBER sporsalonu_app;

PRINT 'Permissions granted to ' + @LoginName + ':';
PRINT '  - db_datareader (read data)';
PRINT '  - db_datawriter (write data)';
PRINT '  - db_ddladmin (create/modify schema)';
GO

PRINT ''
PRINT 'User setup completed successfully!'
PRINT ''
PRINT 'IMPORTANT: Update the connection string in appsettings.Production.json:'
PRINT 'Server=YOUR_SERVER;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YOUR_PASSWORD;...'
PRINT ''
PRINT 'Next step: Run migrations using run-migrations.ps1'
GO
