# Master Deployment Script
# This script orchestrates the complete deployment process

param(
    [string]$ApiUrl = "http://localhost:5000",
    [switch]$SkipBackup,
    [switch]$SkipDatabase,
    [switch]$SkipBackend,
    [switch]$SkipFrontend,
    [switch]$SkipPrerequisites
)

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Spor Salonu Randevu Sistemi" -ForegroundColor Cyan
Write-Host "Master Deployment Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Function to print section header
function Write-Section {
    param([string]$Title)
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Yellow
    Write-Host $Title -ForegroundColor Yellow
    Write-Host "========================================" -ForegroundColor Yellow
    Write-Host ""
}

# Function to check if running as administrator
function Test-Administrator {
    $currentUser = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($currentUser)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

# Check administrator privileges
if (-not (Test-Administrator)) {
    Write-Host "ERROR: This script must be run as Administrator" -ForegroundColor Red
    Write-Host "Please right-click PowerShell and select 'Run as Administrator'" -ForegroundColor Red
    exit 1
}

Write-Host "Running as Administrator: OK" -ForegroundColor Green
Write-Host ""

# Display deployment configuration
Write-Host "Deployment Configuration:" -ForegroundColor Cyan
Write-Host "  API URL: $ApiUrl" -ForegroundColor White
Write-Host "  Skip Backup: $SkipBackup" -ForegroundColor White
Write-Host "  Skip Database: $SkipDatabase" -ForegroundColor White
Write-Host "  Skip Backend: $SkipBackend" -ForegroundColor White
Write-Host "  Skip Frontend: $SkipFrontend" -ForegroundColor White
Write-Host "  Skip Prerequisites: $SkipPrerequisites" -ForegroundColor White
Write-Host ""

# Confirm deployment
Write-Host "WARNING: This will deploy the application to production!" -ForegroundColor Yellow
Write-Host "Press Ctrl+C to cancel, or any other key to continue..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""

$startTime = Get-Date

try {
    # Step 0: Pre-Deployment Validation
    Write-Section "Step 0: Pre-Deployment Validation"
    
    $preValidationScript = Join-Path $PSScriptRoot "scripts\pre-deployment-validation.ps1"
    if (Test-Path $preValidationScript) {
        & $preValidationScript -ApiPort 5000 -FrontendPort 80
        
        if ($LASTEXITCODE -ne 0) {
            Write-Host "ERROR: Pre-deployment validation failed" -ForegroundColor Red
            Write-Host "Please fix the issues above before proceeding" -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "WARNING: Pre-deployment validation script not found" -ForegroundColor Yellow
        Write-Host "Continuing with basic prerequisite check..." -ForegroundColor Yellow
        
        # Fallback to basic prerequisite check
        if (-not $SkipPrerequisites) {
            $prereqScript = Join-Path $PSScriptRoot "prerequisites\verify-prerequisites.ps1"
            if (Test-Path $prereqScript) {
                & $prereqScript
                
                if ($LASTEXITCODE -ne 0) {
                    Write-Host "ERROR: Prerequisites check failed" -ForegroundColor Red
                    Write-Host "Please run prerequisites\install-prerequisites.ps1 first" -ForegroundColor Red
                    exit 1
                }
            }
        }
    }
    
    # Step 1: Pre-Deployment Backup
    if (-not $SkipBackup) {
        Write-Section "Step 1: Pre-Deployment Backup"
        
        $backupScript = Join-Path $PSScriptRoot "scripts\backup-application.ps1"
        if (Test-Path $backupScript) {
            Write-Host "Creating backup before deployment..." -ForegroundColor Green
            & $backupScript
            
            if ($LASTEXITCODE -ne 0) {
                Write-Host "WARNING: Backup failed, but continuing with deployment" -ForegroundColor Yellow
                Write-Host "Press Ctrl+C to cancel, or any key to continue..." -ForegroundColor Yellow
                $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
            } else {
                Write-Host "Backup completed successfully" -ForegroundColor Green
            }
        } else {
            Write-Host "WARNING: Backup script not found, skipping backup" -ForegroundColor Yellow
        }
    } else {
        Write-Host "Skipping backup (as requested)" -ForegroundColor Yellow
    }

    # Step 2: Database Migration
    if (-not $SkipDatabase) {
        Write-Section "Step 2: Database Migration"
        
        Write-Host "Please ensure you have:" -ForegroundColor Yellow
        Write-Host "1. Created the database using database\scripts\create-database.sql" -ForegroundColor White
        Write-Host "2. Created the user using database\scripts\create-user.sql" -ForegroundColor White
        Write-Host "3. Updated the connection string in backend\config\appsettings.Production.json.template" -ForegroundColor White
        Write-Host ""
        Write-Host "Have you completed these steps? (Y/N)" -ForegroundColor Yellow
        $response = Read-Host
        
        if ($response -ne "Y" -and $response -ne "y") {
            Write-Host "Please complete database setup first" -ForegroundColor Red
            exit 1
        }
        
        Write-Host ""
        Write-Host "Running migrations..." -ForegroundColor Green
        $migrationScript = Join-Path $PSScriptRoot "database\scripts\run-migrations.ps1"
        if (Test-Path $migrationScript) {
            & $migrationScript
            
            if ($LASTEXITCODE -ne 0) {
                Write-Host "ERROR: Database migration failed" -ForegroundColor Red
                exit 1
            }
        } else {
            Write-Host "WARNING: Migration script not found" -ForegroundColor Yellow
        }
    } else {
        Write-Host "Skipping database setup (as requested)" -ForegroundColor Yellow
    }

    # Step 3: Build and Deploy Backend
    if (-not $SkipBackend) {
        Write-Section "Step 3: Building Backend API"
        
        $buildScript = Join-Path $PSScriptRoot "backend\scripts\build-api.ps1"
        if (Test-Path $buildScript) {
            & $buildScript
            
            if ($LASTEXITCODE -ne 0) {
                Write-Host "ERROR: Backend build failed" -ForegroundColor Red
                exit 1
            }
        } else {
            Write-Host "ERROR: Backend build script not found" -ForegroundColor Red
            exit 1
        }
        
        Write-Section "Step 3b: Deploying Backend API"
        
        $deployScript = Join-Path $PSScriptRoot "backend\scripts\deploy-api.ps1"
        if (Test-Path $deployScript) {
            if ($SkipBackup) {
                & $deployScript -SkipBackup
            } else {
                & $deployScript
            }
            
            if ($LASTEXITCODE -ne 0) {
                Write-Host "ERROR: Backend deployment failed" -ForegroundColor Red
                exit 1
            }
        } else {
            Write-Host "ERROR: Backend deployment script not found" -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "Skipping backend deployment (as requested)" -ForegroundColor Yellow
    }

    # Step 4: Build and Deploy Frontend
    if (-not $SkipFrontend) {
        Write-Section "Step 4: Building Frontend"
        
        $buildScript = Join-Path $PSScriptRoot "frontend\scripts\build-frontend.ps1"
        if (Test-Path $buildScript) {
            & $buildScript -ApiUrl $ApiUrl
            
            if ($LASTEXITCODE -ne 0) {
                Write-Host "ERROR: Frontend build failed" -ForegroundColor Red
                exit 1
            }
        } else {
            Write-Host "ERROR: Frontend build script not found" -ForegroundColor Red
            exit 1
        }
        
        Write-Section "Step 4b: Deploying Frontend"
        
        $deployScript = Join-Path $PSScriptRoot "frontend\scripts\deploy-frontend.ps1"
        if (Test-Path $deployScript) {
            if ($SkipBackup) {
                & $deployScript -SkipBackup
            } else {
                & $deployScript
            }
            
            if ($LASTEXITCODE -ne 0) {
                Write-Host "ERROR: Frontend deployment failed" -ForegroundColor Red
                exit 1
            }
        } else {
            Write-Host "ERROR: Frontend deployment script not found" -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "Skipping frontend deployment (as requested)" -ForegroundColor Yellow
    }

    # Step 5: Post-Deployment Validation
    Write-Section "Step 5: Post-Deployment Validation"
    
    $postValidationScript = Join-Path $PSScriptRoot "scripts\post-deployment-validation.ps1"
    if (Test-Path $postValidationScript) {
        & $postValidationScript -ApiUrl $ApiUrl -FrontendUrl "http://localhost" -TimeoutSeconds 30
        
        if ($LASTEXITCODE -ne 0) {
            Write-Host "WARNING: Post-deployment validation found issues" -ForegroundColor Yellow
            Write-Host "Please review the validation results above" -ForegroundColor Yellow
        }
    } else {
        Write-Host "WARNING: Post-deployment validation script not found" -ForegroundColor Yellow
        Write-Host "Performing basic validation..." -ForegroundColor Yellow
        
        Write-Host "Waiting for services to start..." -ForegroundColor Yellow
        Start-Sleep -Seconds 5
        
        # Test Backend API
        Write-Host "Testing Backend API..." -ForegroundColor Green
        try {
            $response = Invoke-WebRequest -Uri "$ApiUrl/health" -UseBasicParsing -TimeoutSec 10
            if ($response.StatusCode -eq 200) {
                Write-Host "  Backend API: OK" -ForegroundColor Green
            } else {
                Write-Host "  Backend API: WARNING - Unexpected status code $($response.StatusCode)" -ForegroundColor Yellow
            }
        } catch {
            Write-Host "  Backend API: ERROR - $($_.Exception.Message)" -ForegroundColor Red
            Write-Host "  Please check the API logs for details" -ForegroundColor Yellow
        }
        
        # Test Frontend
        Write-Host "Testing Frontend..." -ForegroundColor Green
        try {
            $response = Invoke-WebRequest -Uri "http://localhost" -UseBasicParsing -TimeoutSec 10
            if ($response.StatusCode -eq 200) {
                Write-Host "  Frontend: OK" -ForegroundColor Green
            } else {
                Write-Host "  Frontend: WARNING - Unexpected status code $($response.StatusCode)" -ForegroundColor Yellow
            }
        } catch {
            Write-Host "  Frontend: ERROR - $($_.Exception.Message)" -ForegroundColor Red
            Write-Host "  Please check IIS logs for details" -ForegroundColor Yellow
        }
    }

    $endTime = Get-Date
    $duration = $endTime - $startTime

    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "Deployment Completed Successfully!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Duration: $($duration.ToString('mm\:ss'))" -ForegroundColor White
    Write-Host ""
    Write-Host "Application URLs:" -ForegroundColor Cyan
    Write-Host "  Frontend: http://localhost" -ForegroundColor White
    Write-Host "  Backend:  $ApiUrl" -ForegroundColor White
    Write-Host "  Health:   $ApiUrl/health" -ForegroundColor White
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "1. Open browser and test the application" -ForegroundColor White
    Write-Host "2. Monitor logs for any errors" -ForegroundColor White
    Write-Host "3. Perform smoke tests" -ForegroundColor White
    Write-Host "4. Configure SSL if needed (see ssl\install-certificate.ps1)" -ForegroundColor White
    Write-Host ""

} catch {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "Deployment Failed!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please check the error message above and:" -ForegroundColor Yellow
    Write-Host "1. Review the logs" -ForegroundColor White
    Write-Host "2. Verify all prerequisites are met" -ForegroundColor White
    Write-Host "3. Check configuration files" -ForegroundColor White
    Write-Host "4. Consult docs\TROUBLESHOOTING.md" -ForegroundColor White
    Write-Host ""
    exit 1
}
