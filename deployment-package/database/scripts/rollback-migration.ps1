# Rollback Database Migration
# This script provides an easy way to rollback to a previous migration

param(
    [Parameter(Mandatory=$false)]
    [string]$TargetMigration = "",
    
    [Parameter(Mandatory=$false)]
    [string]$ProjectPath = "..\..\..\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj",
    
    [Parameter(Mandatory=$false)]
    [string]$ConnectionString = "",
    
    [switch]$ListOnly,
    [switch]$RollbackOne,
    [switch]$RollbackAll
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Database Migration Rollback Tool" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if project file exists
if (-not (Test-Path $ProjectPath)) {
    Write-Host "ERROR: Project file not found: $ProjectPath" -ForegroundColor Red
    exit 1
}

$ProjectPath = Resolve-Path $ProjectPath

# Function to get migrations list
function Get-MigrationsList {
    param([string]$ProjectPath)
    
    $output = & dotnet ef migrations list --project $ProjectPath --no-build 2>&1 | Out-String
    return $output
}

# Function to get current migration
function Get-CurrentMigration {
    param([string]$ProjectPath)
    
    $output = Get-MigrationsList -ProjectPath $ProjectPath
    $lines = $output -split "`n"
    
    foreach ($line in $lines) {
        if ($line -match '^\s*\*\s*(\S+)') {
            return $matches[1]
        }
    }
    
    return $null
}

# Function to get previous migration
function Get-PreviousMigration {
    param([string]$ProjectPath)
    
    $output = Get-MigrationsList -ProjectPath $ProjectPath
    $lines = $output -split "`n"
    
    $foundCurrent = $false
    $previousMigration = $null
    
    foreach ($line in $lines) {
        if ($line -match '^\s*\*\s*(\S+)') {
            $foundCurrent = $true
        } elseif ($foundCurrent -and $line -match '^\s*(\S+)') {
            $previousMigration = $matches[1]
            break
        } elseif ($line -match '^\s*(\S+)') {
            $previousMigration = $matches[1]
        }
    }
    
    return $previousMigration
}

# List migrations
if ($ListOnly) {
    Write-Host "Available migrations:" -ForegroundColor Green
    Write-Host ""
    
    $output = Get-MigrationsList -ProjectPath $ProjectPath
    Write-Host $output
    
    Write-Host ""
    Write-Host "Current migration is marked with *" -ForegroundColor Cyan
    Write-Host ""
    exit 0
}

# Get current migration
$currentMigration = Get-CurrentMigration -ProjectPath $ProjectPath

if (-not $currentMigration) {
    Write-Host "No migrations have been applied yet" -ForegroundColor Yellow
    Write-Host "Nothing to rollback" -ForegroundColor White
    exit 0
}

Write-Host "Current migration: $currentMigration" -ForegroundColor White
Write-Host ""

# Rollback all migrations
if ($RollbackAll) {
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "WARNING: ROLLBACK ALL MIGRATIONS" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "This will remove ALL migrations and revert to an empty database!" -ForegroundColor Red
    Write-Host "All tables and data will be preserved, but migration history will be cleared." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Type 'ROLLBACK ALL' to confirm, or press Ctrl+C to cancel:" -ForegroundColor Yellow
    $confirmation = Read-Host
    
    if ($confirmation -ne "ROLLBACK ALL") {
        Write-Host ""
        Write-Host "Rollback cancelled" -ForegroundColor Yellow
        exit 0
    }
    
    $TargetMigration = "0"
}

# Rollback one migration
if ($RollbackOne) {
    $previousMigration = Get-PreviousMigration -ProjectPath $ProjectPath
    
    if (-not $previousMigration) {
        Write-Host "This is the first migration, cannot rollback further" -ForegroundColor Yellow
        Write-Host "Use -RollbackAll to remove all migrations" -ForegroundColor White
        exit 0
    }
    
    Write-Host "Previous migration: $previousMigration" -ForegroundColor White
    Write-Host ""
    Write-Host "This will rollback from '$currentMigration' to '$previousMigration'" -ForegroundColor Yellow
    Write-Host ""
    
    $TargetMigration = $previousMigration
}

# Validate target migration
if ([string]::IsNullOrEmpty($TargetMigration)) {
    Write-Host "ERROR: No target migration specified" -ForegroundColor Red
    Write-Host ""
    Write-Host "Usage:" -ForegroundColor Yellow
    Write-Host "  .\rollback-migration.ps1 -RollbackOne                    # Rollback to previous migration" -ForegroundColor White
    Write-Host "  .\rollback-migration.ps1 -TargetMigration 'MigrationName' # Rollback to specific migration" -ForegroundColor White
    Write-Host "  .\rollback-migration.ps1 -RollbackAll                    # Remove all migrations" -ForegroundColor White
    Write-Host "  .\rollback-migration.ps1 -ListOnly                       # List all migrations" -ForegroundColor White
    Write-Host ""
    exit 1
}

# Confirm rollback
Write-Host "========================================" -ForegroundColor Yellow
Write-Host "ROLLBACK CONFIRMATION" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
Write-Host ""
Write-Host "Current migration:  $currentMigration" -ForegroundColor White
Write-Host "Target migration:   $TargetMigration" -ForegroundColor White
Write-Host ""
Write-Host "This will REVERT database schema changes!" -ForegroundColor Red
Write-Host ""
Write-Host "Press Ctrl+C to cancel, or any other key to continue..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""

# Set connection string if provided
if ($ConnectionString) {
    $env:ConnectionStrings__DefaultConnection = $ConnectionString
}

# Execute rollback
Write-Host "Executing rollback..." -ForegroundColor Yellow
Write-Host ""

$rollbackStartTime = Get-Date

& dotnet ef database update $TargetMigration --project $ProjectPath

$rollbackExitCode = $LASTEXITCODE
$rollbackEndTime = Get-Date
$rollbackDuration = ($rollbackEndTime - $rollbackStartTime).TotalSeconds

if ($rollbackExitCode -ne 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "ERROR: Rollback failed!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Exit code: $rollbackExitCode" -ForegroundColor Red
    Write-Host "Duration: $([math]::Round($rollbackDuration, 2)) seconds" -ForegroundColor White
    Write-Host ""
    Write-Host "The database may be in an inconsistent state." -ForegroundColor Yellow
    Write-Host "Please review the error message and take appropriate action." -ForegroundColor Yellow
    Write-Host ""
    exit $rollbackExitCode
}

# Verify rollback
$newMigration = Get-CurrentMigration -ProjectPath $ProjectPath

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Rollback completed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Duration: $([math]::Round($rollbackDuration, 2)) seconds" -ForegroundColor White

if ($newMigration) {
    Write-Host "Current migration is now: $newMigration" -ForegroundColor White
} else {
    Write-Host "All migrations have been rolled back" -ForegroundColor White
}

Write-Host ""
Write-Host "To re-apply migrations, run:" -ForegroundColor Cyan
Write-Host "  .\run-migrations.ps1" -ForegroundColor White
Write-Host ""
