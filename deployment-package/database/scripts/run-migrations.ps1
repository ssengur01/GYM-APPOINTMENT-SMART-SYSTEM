# Run Entity Framework Migrations
# This script applies all pending migrations to the production database
# with success validation and rollback support

param(
    [string]$ProjectPath = "..\..\..\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj",
    [string]$ConnectionString = "",
    [switch]$ListMigrations,
    [switch]$GenerateScript,
    [switch]$Rollback,
    [string]$TargetMigration = "",
    [switch]$ValidateOnly,
    [switch]$CreateBackup
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Entity Framework Migrations" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if project file exists
if (-not (Test-Path $ProjectPath)) {
    Write-Host "ERROR: Project file not found: $ProjectPath" -ForegroundColor Red
    Write-Host "Please ensure you are running this script from the correct location." -ForegroundColor Red
    exit 1
}

# Resolve full path
$ProjectPath = Resolve-Path $ProjectPath
Write-Host "Project: $ProjectPath" -ForegroundColor White
Write-Host ""

# Check if dotnet ef is installed
Write-Host "Checking dotnet ef tool..." -ForegroundColor Yellow
$efVersion = & dotnet ef --version 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: dotnet ef tool is not installed" -ForegroundColor Red
    Write-Host "Installing dotnet ef tool..." -ForegroundColor Yellow
    & dotnet tool install --global dotnet-ef
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "ERROR: Failed to install dotnet ef tool" -ForegroundColor Red
        exit 1
    }
    
    Write-Host "dotnet ef tool installed successfully" -ForegroundColor Green
} else {
    Write-Host "dotnet ef version: $efVersion" -ForegroundColor Green
}
Write-Host ""

# Function to get current migration
function Get-CurrentMigration {
    param([string]$ProjectPath)
    
    try {
        $output = & dotnet ef migrations list --project $ProjectPath --no-build 2>&1 | Out-String
        
        # Parse output to find current migration (marked with *)
        $lines = $output -split "`n"
        foreach ($line in $lines) {
            if ($line -match '^\s*\*\s*(\S+)') {
                return $matches[1]
            }
        }
        
        return $null
    } catch {
        Write-Host "Warning: Could not determine current migration" -ForegroundColor Yellow
        return $null
    }
}

# Function to validate database connection
function Test-DatabaseConnection {
    param([string]$ConnectionString)
    
    try {
        Add-Type -AssemblyName "System.Data"
        $connection = New-Object System.Data.SqlClient.SqlConnection
        $connection.ConnectionString = $ConnectionString
        $connection.Open()
        $connection.Close()
        return $true
    } catch {
        return $false
    }
}

# Function to create database backup
function New-DatabaseBackup {
    param(
        [string]$ConnectionString,
        [string]$BackupPath
    )
    
    try {
        Add-Type -AssemblyName "System.Data"
        $connection = New-Object System.Data.SqlClient.SqlConnection
        $connection.ConnectionString = $ConnectionString
        $connection.Open()
        
        $command = $connection.CreateCommand()
        $command.CommandText = "SELECT DB_NAME()"
        $dbName = $command.ExecuteScalar()
        
        $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
        $backupFile = Join-Path $BackupPath "${dbName}_PreMigration_${timestamp}.bak"
        
        Write-Host "Creating backup: $backupFile" -ForegroundColor Yellow
        
        $command.CommandText = @"
BACKUP DATABASE [$dbName]
TO DISK = '$backupFile'
WITH FORMAT, INIT, NAME = 'Pre-Migration Backup', COMPRESSION
"@
        $command.CommandTimeout = 300
        $command.ExecuteNonQuery() | Out-Null
        
        $connection.Close()
        
        Write-Host "✓ Backup created successfully" -ForegroundColor Green
        return $backupFile
    } catch {
        Write-Host "✗ Backup failed: $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# List migrations if requested
if ($ListMigrations) {
    Write-Host "Listing all migrations..." -ForegroundColor Green
    Write-Host ""
    
    & dotnet ef migrations list --project $ProjectPath --no-build
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "Note: Building project first..." -ForegroundColor Yellow
        & dotnet ef migrations list --project $ProjectPath
    }
    
    Write-Host ""
    Write-Host "Current migration is marked with *" -ForegroundColor Cyan
    Write-Host ""
    exit 0
}

# Generate SQL script if requested
if ($GenerateScript) {
    $scriptPath = Join-Path $PSScriptRoot "migration-script-$(Get-Date -Format 'yyyyMMdd-HHmmss').sql"
    
    Write-Host "Generating migration SQL script..." -ForegroundColor Green
    Write-Host "Output: $scriptPath" -ForegroundColor White
    Write-Host ""
    
    & dotnet ef migrations script --project $ProjectPath --output $scriptPath --idempotent
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "ERROR: Failed to generate migration script" -ForegroundColor Red
        exit $LASTEXITCODE
    }
    
    Write-Host ""
    Write-Host "Migration script generated successfully!" -ForegroundColor Green
    Write-Host "You can review and run this script manually in SQL Server Management Studio" -ForegroundColor White
    Write-Host ""
    exit 0
}

# Validate database connection
if ($ValidateOnly) {
    Write-Host "Validating database connection and migrations..." -ForegroundColor Green
    Write-Host ""
    
    if ($ConnectionString) {
        Write-Host "Testing connection..." -ForegroundColor Yellow
        if (Test-DatabaseConnection -ConnectionString $ConnectionString) {
            Write-Host "✓ Database connection successful" -ForegroundColor Green
        } else {
            Write-Host "✗ Database connection failed" -ForegroundColor Red
            exit 1
        }
    }
    
    Write-Host ""
    Write-Host "Checking for pending migrations..." -ForegroundColor Yellow
    
    $currentMigration = Get-CurrentMigration -ProjectPath $ProjectPath
    if ($currentMigration) {
        Write-Host "Current migration: $currentMigration" -ForegroundColor White
    } else {
        Write-Host "No migrations applied yet" -ForegroundColor Yellow
    }
    
    Write-Host ""
    Write-Host "All migrations:" -ForegroundColor Cyan
    & dotnet ef migrations list --project $ProjectPath --no-build
    
    Write-Host ""
    Write-Host "Validation complete" -ForegroundColor Green
    exit 0
}

# Rollback to specific migration
if ($Rollback) {
    if ([string]::IsNullOrEmpty($TargetMigration)) {
        Write-Host "ERROR: -TargetMigration parameter is required for rollback" -ForegroundColor Red
        Write-Host ""
        Write-Host "Usage: .\run-migrations.ps1 -Rollback -TargetMigration 'MigrationName'" -ForegroundColor Yellow
        Write-Host "Use -ListMigrations to see available migrations" -ForegroundColor Yellow
        Write-Host ""
        exit 1
    }
    
    Write-Host "========================================" -ForegroundColor Yellow
    Write-Host "ROLLBACK MODE" -ForegroundColor Yellow
    Write-Host "========================================" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Target migration: $TargetMigration" -ForegroundColor White
    Write-Host ""
    
    $currentMigration = Get-CurrentMigration -ProjectPath $ProjectPath
    if ($currentMigration) {
        Write-Host "Current migration: $currentMigration" -ForegroundColor White
    }
    
    Write-Host ""
    Write-Host "WARNING: This will REVERT database changes!" -ForegroundColor Red
    Write-Host "All migrations after '$TargetMigration' will be rolled back." -ForegroundColor Red
    Write-Host ""
    Write-Host "Press Ctrl+C to cancel, or any other key to continue..." -ForegroundColor Yellow
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    Write-Host ""
    
    if ($ConnectionString) {
        $env:ConnectionStrings__DefaultConnection = $ConnectionString
    }
    
    Write-Host "Rolling back to migration: $TargetMigration" -ForegroundColor Yellow
    & dotnet ef database update $TargetMigration --project $ProjectPath
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "ERROR: Rollback failed with exit code $LASTEXITCODE" -ForegroundColor Red
        exit $LASTEXITCODE
    }
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "Rollback completed successfully!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    
    $newMigration = Get-CurrentMigration -ProjectPath $ProjectPath
    if ($newMigration) {
        Write-Host "Current migration is now: $newMigration" -ForegroundColor White
    }
    
    Write-Host ""
    exit 0
}

# Apply migrations
Write-Host "Applying migrations to database..." -ForegroundColor Green
Write-Host ""

if ($ConnectionString) {
    Write-Host "Using provided connection string" -ForegroundColor Yellow
    $env:ConnectionStrings__DefaultConnection = $ConnectionString
    
    # Validate connection before proceeding
    Write-Host "Validating database connection..." -ForegroundColor Yellow
    if (-not (Test-DatabaseConnection -ConnectionString $ConnectionString)) {
        Write-Host ""
        Write-Host "ERROR: Cannot connect to database" -ForegroundColor Red
        Write-Host "Please verify the connection string and ensure the database is accessible" -ForegroundColor Yellow
        Write-Host ""
        exit 1
    }
    Write-Host "✓ Connection validated" -ForegroundColor Green
    Write-Host ""
}

# Get current migration before applying changes
$migrationBefore = Get-CurrentMigration -ProjectPath $ProjectPath
if ($migrationBefore) {
    Write-Host "Current migration: $migrationBefore" -ForegroundColor White
} else {
    Write-Host "No migrations applied yet" -ForegroundColor Yellow
}
Write-Host ""

# Create backup if requested
$backupFile = $null
if ($CreateBackup -and $ConnectionString) {
    $backupPath = Join-Path $PSScriptRoot "..\backups"
    if (-not (Test-Path $backupPath)) {
        New-Item -ItemType Directory -Path $backupPath -Force | Out-Null
    }
    
    $backupFile = New-DatabaseBackup -ConnectionString $ConnectionString -BackupPath $backupPath
    if (-not $backupFile) {
        Write-Host ""
        Write-Host "WARNING: Backup failed, but continuing with migration" -ForegroundColor Yellow
        Write-Host "Press Ctrl+C to cancel, or any other key to continue..." -ForegroundColor Yellow
        $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    }
    Write-Host ""
}

Write-Host "WARNING: This will modify the database schema!" -ForegroundColor Yellow
Write-Host "Press Ctrl+C to cancel, or any other key to continue..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""

# Run migrations
Write-Host "Executing migrations..." -ForegroundColor Yellow
$migrationStartTime = Get-Date

& dotnet ef database update --project $ProjectPath

$migrationExitCode = $LASTEXITCODE
$migrationEndTime = Get-Date
$migrationDuration = ($migrationEndTime - $migrationStartTime).TotalSeconds

if ($migrationExitCode -ne 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "ERROR: Migration failed!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Exit code: $migrationExitCode" -ForegroundColor Red
    Write-Host "Duration: $([math]::Round($migrationDuration, 2)) seconds" -ForegroundColor White
    Write-Host ""
    
    if ($backupFile) {
        Write-Host "A backup was created before migration:" -ForegroundColor Yellow
        Write-Host "  $backupFile" -ForegroundColor White
        Write-Host ""
    }
    
    Write-Host "Troubleshooting steps:" -ForegroundColor Yellow
    Write-Host "1. Verify the connection string is correct" -ForegroundColor White
    Write-Host "2. Ensure the database exists (run create-database.sql)" -ForegroundColor White
    Write-Host "3. Verify the user has appropriate permissions (run create-user.sql)" -ForegroundColor White
    Write-Host "4. Check the error message above for specific issues" -ForegroundColor White
    Write-Host "5. Review migration code for syntax errors" -ForegroundColor White
    
    if ($backupFile) {
        Write-Host ""
        Write-Host "To restore from backup, use:" -ForegroundColor Cyan
        Write-Host "  RESTORE DATABASE [DatabaseName] FROM DISK = '$backupFile' WITH REPLACE" -ForegroundColor White
    }
    
    Write-Host ""
    exit $migrationExitCode
}

# Verify migration success
Write-Host ""
Write-Host "Verifying migration success..." -ForegroundColor Yellow

$migrationAfter = Get-CurrentMigration -ProjectPath $ProjectPath
if ($migrationAfter) {
    Write-Host "✓ Current migration: $migrationAfter" -ForegroundColor Green
    
    if ($migrationBefore -ne $migrationAfter) {
        Write-Host "✓ Migration changed from '$migrationBefore' to '$migrationAfter'" -ForegroundColor Green
    } else {
        Write-Host "  No new migrations were applied (already up to date)" -ForegroundColor Cyan
    }
} else {
    Write-Host "⚠ Warning: Could not verify current migration" -ForegroundColor Yellow
}

# Additional validation if connection string is available
if ($ConnectionString) {
    try {
        Add-Type -AssemblyName "System.Data"
        $connection = New-Object System.Data.SqlClient.SqlConnection
        $connection.ConnectionString = $ConnectionString
        $connection.Open()
        
        $command = $connection.CreateCommand()
        $command.CommandText = "SELECT COUNT(*) FROM __EFMigrationsHistory"
        $migrationCount = [int]$command.ExecuteScalar()
        
        Write-Host "✓ Migration history table accessible ($migrationCount migrations recorded)" -ForegroundColor Green
        
        $connection.Close()
    } catch {
        Write-Host "⚠ Warning: Could not verify migration history table" -ForegroundColor Yellow
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Migrations applied successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Duration: $([math]::Round($migrationDuration, 2)) seconds" -ForegroundColor White
Write-Host "Database is ready for use." -ForegroundColor White

if ($backupFile) {
    Write-Host ""
    Write-Host "Backup location: $backupFile" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "Useful commands:" -ForegroundColor Cyan
Write-Host "  List migrations:    .\run-migrations.ps1 -ListMigrations" -ForegroundColor White
Write-Host "  Generate SQL:       .\run-migrations.ps1 -GenerateScript" -ForegroundColor White
Write-Host "  Validate only:      .\run-migrations.ps1 -ValidateOnly" -ForegroundColor White
Write-Host "  Create backup:      .\run-migrations.ps1 -CreateBackup" -ForegroundColor White
Write-Host "  Rollback:           .\run-migrations.ps1 -Rollback -TargetMigration 'MigrationName'" -ForegroundColor White
Write-Host ""
