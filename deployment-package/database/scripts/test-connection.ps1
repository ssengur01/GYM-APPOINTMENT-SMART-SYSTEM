# Test Database Connection
# This script tests the database connection using the provided credentials

param(
    [Parameter(Mandatory=$false)]
    [string]$Server = "localhost",
    
    [Parameter(Mandatory=$false)]
    [string]$Database = "SporSalonuRandevuDB",
    
    [Parameter(Mandatory=$false)]
    [string]$Username = "sporsalonu_app",
    
    [Parameter(Mandatory=$false)]
    [string]$Password = "",
    
    [Parameter(Mandatory=$false)]
    [string]$ConnectionString = ""
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Database Connection Test" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Build connection string if not provided
if ([string]::IsNullOrEmpty($ConnectionString)) {
    if ([string]::IsNullOrEmpty($Password)) {
        Write-Host "ERROR: Password is required" -ForegroundColor Red
        Write-Host ""
        Write-Host "Usage:" -ForegroundColor Yellow
        Write-Host "  .\test-connection.ps1 -Server 'localhost' -Database 'SporSalonuRandevuDB' -Username 'sporsalonu_app' -Password 'YourPassword'" -ForegroundColor White
        Write-Host "  OR" -ForegroundColor Yellow
        Write-Host "  .\test-connection.ps1 -ConnectionString 'Server=...;Database=...;User Id=...;Password=...'" -ForegroundColor White
        Write-Host ""
        exit 1
    }
    
    $ConnectionString = "Server=$Server;Database=$Database;User Id=$Username;Password=$Password;TrustServerCertificate=True;Connection Timeout=10"
}

Write-Host "Testing connection..." -ForegroundColor Yellow
Write-Host "Server: $Server" -ForegroundColor White
Write-Host "Database: $Database" -ForegroundColor White
Write-Host "Username: $Username" -ForegroundColor White
Write-Host ""

try {
    # Load SQL Server assembly
    Add-Type -AssemblyName "System.Data"
    
    # Create connection
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $ConnectionString
    
    # Open connection
    Write-Host "Attempting to connect..." -ForegroundColor Yellow
    $connection.Open()
    
    Write-Host "✓ Connection successful!" -ForegroundColor Green
    Write-Host ""
    
    # Test query
    Write-Host "Running test query..." -ForegroundColor Yellow
    $command = $connection.CreateCommand()
    $command.CommandText = "SELECT @@VERSION AS Version, DB_NAME() AS CurrentDatabase, SYSTEM_USER AS CurrentUser"
    
    $reader = $command.ExecuteReader()
    
    if ($reader.Read()) {
        Write-Host ""
        Write-Host "Database Information:" -ForegroundColor Cyan
        Write-Host "  Current Database: $($reader['CurrentDatabase'])" -ForegroundColor White
        Write-Host "  Current User: $($reader['CurrentUser'])" -ForegroundColor White
        Write-Host "  SQL Server Version: $($reader['Version'].ToString().Split([Environment]::NewLine)[0])" -ForegroundColor White
    }
    
    $reader.Close()
    
    # Check if tables exist (to verify migrations)
    Write-Host ""
    Write-Host "Checking for application tables..." -ForegroundColor Yellow
    $command.CommandText = @"
SELECT COUNT(*) AS TableCount
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
AND TABLE_SCHEMA = 'dbo'
"@
    
    $tableCount = [int]$command.ExecuteScalar()
    
    if ($tableCount -eq 0) {
        Write-Host "  ⚠ No tables found - migrations may not have been run yet" -ForegroundColor Yellow
    } else {
        Write-Host "  ✓ Found $tableCount tables in database" -ForegroundColor Green
        
        # List some key tables
        $command.CommandText = @"
SELECT TOP 10 TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
AND TABLE_SCHEMA = 'dbo'
ORDER BY TABLE_NAME
"@
        
        $reader = $command.ExecuteReader()
        Write-Host ""
        Write-Host "  Sample tables:" -ForegroundColor Cyan
        while ($reader.Read()) {
            Write-Host "    - $($reader['TABLE_NAME'])" -ForegroundColor White
        }
        $reader.Close()
    }
    
    # Test permissions
    Write-Host ""
    Write-Host "Testing permissions..." -ForegroundColor Yellow
    
    # Check if user can read
    try {
        $command.CommandText = "SELECT 1"
        $command.ExecuteScalar() | Out-Null
        Write-Host "  ✓ Read permission: OK" -ForegroundColor Green
    } catch {
        Write-Host "  ✗ Read permission: FAILED" -ForegroundColor Red
    }
    
    # Check if user can write (try to create a temp table)
    try {
        $command.CommandText = "CREATE TABLE ##TestTable_$(Get-Random) (Id INT); DROP TABLE ##TestTable_$(Get-Random -Maximum 999999);"
        $command.ExecuteNonQuery() | Out-Null
        Write-Host "  ✓ Write permission: OK" -ForegroundColor Green
    } catch {
        Write-Host "  ✗ Write permission: FAILED" -ForegroundColor Red
    }
    
    # Check if user can modify schema
    try {
        $command.CommandText = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = '__MigrationTest')
BEGIN
    CREATE TABLE __MigrationTest (Id INT);
    DROP TABLE __MigrationTest;
END
"@
        $command.ExecuteNonQuery() | Out-Null
        Write-Host "  ✓ Schema modification permission: OK" -ForegroundColor Green
    } catch {
        Write-Host "  ✗ Schema modification permission: FAILED" -ForegroundColor Red
        Write-Host "    This is required for Entity Framework migrations" -ForegroundColor Yellow
    }
    
    $connection.Close()
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "Connection test completed successfully!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Connection string format for appsettings.Production.json:" -ForegroundColor Cyan
    Write-Host "Server=$Server;Database=$Database;User Id=$Username;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30" -ForegroundColor White
    Write-Host ""
    
    exit 0
    
} catch {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "Connection test FAILED" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Troubleshooting steps:" -ForegroundColor Yellow
    Write-Host "1. Verify SQL Server is running and accessible" -ForegroundColor White
    Write-Host "2. Check if the database exists (run create-database.sql)" -ForegroundColor White
    Write-Host "3. Verify the username and password are correct" -ForegroundColor White
    Write-Host "4. Ensure SQL Server authentication is enabled (not just Windows auth)" -ForegroundColor White
    Write-Host "5. Check firewall settings if connecting to a remote server" -ForegroundColor White
    Write-Host "6. Verify the user has been created (run create-user.sql)" -ForegroundColor White
    Write-Host ""
    
    if ($connection.State -eq 'Open') {
        $connection.Close()
    }
    
    exit 1
}
