# Pre-Deployment Validation Script
# Validates all prerequisites before deployment

#Requires -RunAsAdministrator

param(
    [string]$ApiPort = "5000",
    [string]$FrontendPort = "80",
    [string]$ConfigPath = ""
)

$ErrorActionPreference = "Continue"
$script:ValidationErrors = @()
$script:ValidationWarnings = @()

# Helper functions
function Write-ValidationSuccess {
    param([string]$Message)
    Write-Host "✓ $Message" -ForegroundColor Green
}

function Write-ValidationInfo {
    param([string]$Message)
    Write-Host "ℹ $Message" -ForegroundColor Cyan
}

function Write-ValidationWarning {
    param([string]$Message)
    Write-Host "⚠ $Message" -ForegroundColor Yellow
    $script:ValidationWarnings += $Message
}

function Write-ValidationError {
    param([string]$Message)
    Write-Host "✗ $Message" -ForegroundColor Red
    $script:ValidationErrors += $Message
}

function Write-ValidationStep {
    param([string]$Message)
    Write-Host "`n=== $Message ===" -ForegroundColor Magenta
}

Write-Host @"
╔════════════════════════════════════════════════════════════════╗
║         Pre-Deployment Validation                              ║
║         Spor Salonu Randevu Sistemi                            ║
╚════════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Cyan

$startTime = Get-Date

# 1. Prerequisites Check
Write-ValidationStep "1. Prerequisites Check"

# Check IIS
$IISInstalled = (Get-WindowsFeature -Name Web-Server -ErrorAction SilentlyContinue).Installed
if ($IISInstalled) {
    Write-ValidationSuccess "IIS is installed"
    
    $w3svc = Get-Service W3SVC -ErrorAction SilentlyContinue
    if ($w3svc -and $w3svc.Status -eq "Running") {
        Write-ValidationSuccess "IIS service is running"
    } else {
        Write-ValidationError "IIS service is not running"
    }
} else {
    Write-ValidationError "IIS is not installed"
}

# Check .NET Runtime
try {
    $dotnetVersion = & dotnet --version 2>$null
    if ($dotnetVersion) {
        Write-ValidationInfo ".NET Version: $dotnetVersion"
        
        $runtimeList = & dotnet --list-runtimes 2>$null
        $aspNetCoreRuntime = $runtimeList | Where-Object { $_ -like "*Microsoft.AspNetCore.App*10.*" }
        
        if ($aspNetCoreRuntime) {
            Write-ValidationSuccess "ASP.NET Core 10.0 Runtime is installed"
        } else {
            Write-ValidationError "ASP.NET Core 10.0 Runtime is not installed"
        }
    }
} catch {
    Write-ValidationError ".NET Runtime not found"
}

# Check ASP.NET Core Module
$aspNetCoreModule = Get-WebGlobalModule -Name "AspNetCoreModuleV2" -ErrorAction SilentlyContinue
if ($aspNetCoreModule) {
    Write-ValidationSuccess "ASP.NET Core Module V2 is installed"
} else {
    Write-ValidationError "ASP.NET Core Module V2 is not installed"
}

# Check URL Rewrite Module
$urlRewritePath = "C:\Program Files\IIS\Microsoft URL Rewrite"
if (Test-Path $urlRewritePath) {
    Write-ValidationSuccess "URL Rewrite Module is installed"
} else {
    Write-ValidationError "URL Rewrite Module is not installed"
}

# Check SQL Server connectivity (if connection info exists)
$sqlConnectionFile = Join-Path $PSScriptRoot "..\prerequisites\sql-connection-info.json"
if (Test-Path $sqlConnectionFile) {
    Write-ValidationSuccess "SQL Server connection info found"
} else {
    Write-ValidationWarning "SQL Server connection info not found - ensure database is accessible"
}

# 2. Port Availability Check
Write-ValidationStep "2. Port Availability Check"

$portsToCheck = @($ApiPort, $FrontendPort)

foreach ($port in $portsToCheck) {
    $portInUse = Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue
    
    if ($portInUse) {
        $process = Get-Process -Id $portInUse[0].OwningProcess -ErrorAction SilentlyContinue
        Write-ValidationWarning "Port $port is in use by: $($process.Name) (PID: $($process.Id))"
        Write-ValidationInfo "  This may be expected if redeploying"
    } else {
        Write-ValidationSuccess "Port $port is available"
    }
}

# 3. Permissions Check
Write-ValidationStep "3. Permissions Check"

# Check if running as administrator
$currentUser = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = New-Object Security.Principal.WindowsPrincipal($currentUser)
$isAdmin = $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

if ($isAdmin) {
    Write-ValidationSuccess "Running with Administrator privileges"
} else {
    Write-ValidationError "Not running as Administrator"
}

# Check write permissions to deployment directories
$deploymentPaths = @(
    "C:\inetpub\wwwroot",
    "C:\inetpub\api"
)

foreach ($path in $deploymentPaths) {
    if (Test-Path $path) {
        try {
            $testFile = Join-Path $path "test-write-$(Get-Random).tmp"
            New-Item -Path $testFile -ItemType File -Force | Out-Null
            Remove-Item -Path $testFile -Force
            Write-ValidationSuccess "Write permission OK for: $path"
        } catch {
            Write-ValidationError "No write permission for: $path"
        }
    } else {
        Write-ValidationInfo "Path does not exist (will be created): $path"
    }
}

# 4. Configuration Validation
Write-ValidationStep "4. Configuration Validation"

# Check backend configuration
$backendConfigTemplate = Join-Path $PSScriptRoot "..\backend\config\appsettings.Production.json.template"
if (Test-Path $backendConfigTemplate) {
    Write-ValidationSuccess "Backend config template found"
    
    try {
        $config = Get-Content $backendConfigTemplate -Raw | ConvertFrom-Json
        
        # Validate connection string
        if ($config.ConnectionStrings.DefaultConnection) {
            if ($config.ConnectionStrings.DefaultConnection -like "*PRODUCTION_PASSWORD*") {
                Write-ValidationError "Connection string contains placeholder - update with actual password"
            } else {
                Write-ValidationSuccess "Connection string appears configured"
            }
        } else {
            Write-ValidationError "Connection string not found in config"
        }
        
        # Validate JWT key
        if ($config.Jwt.Key) {
            if ($config.Jwt.Key -like "*PRODUCTION_JWT_KEY*") {
                Write-ValidationError "JWT Key contains placeholder - update with actual key"
            } elseif ($config.Jwt.Key.Length -lt 32) {
                Write-ValidationError "JWT Key is too short (minimum 32 characters)"
            } else {
                Write-ValidationSuccess "JWT Key appears configured"
            }
        } else {
            Write-ValidationError "JWT Key not found in config"
        }
        
        # Validate Encryption key
        if ($config.Encryption.Key) {
            if ($config.Encryption.Key -like "*PRODUCTION_ENCRYPTION_KEY*") {
                Write-ValidationError "Encryption Key contains placeholder - update with actual key"
            } elseif ($config.Encryption.Key.Length -lt 32) {
                Write-ValidationError "Encryption Key is too short (minimum 32 characters)"
            } else {
                Write-ValidationSuccess "Encryption Key appears configured"
            }
        } else {
            Write-ValidationError "Encryption Key not found in config"
        }
        
    } catch {
        Write-ValidationError "Failed to parse backend config: $($_.Exception.Message)"
    }
} else {
    Write-ValidationError "Backend config template not found"
}

# Check frontend build exists
$frontendBuildPath = Join-Path $PSScriptRoot "..\..\client\dist"
if (Test-Path $frontendBuildPath) {
    Write-ValidationSuccess "Frontend build directory exists"
    
    $indexHtml = Join-Path $frontendBuildPath "index.html"
    if (Test-Path $indexHtml) {
        Write-ValidationSuccess "Frontend index.html found"
    } else {
        Write-ValidationWarning "Frontend index.html not found - may need to build"
    }
} else {
    Write-ValidationWarning "Frontend build directory not found - will need to build"
}

# Check backend build exists
$backendBuildPath = Join-Path $PSScriptRoot "..\..\src\SporSalonuRandevuSistemi.API\bin\Release"
if (Test-Path $backendBuildPath) {
    Write-ValidationSuccess "Backend build directory exists"
} else {
    Write-ValidationWarning "Backend build directory not found - will need to build"
}

# 5. Disk Space Check
Write-ValidationStep "5. Disk Space Check"

$systemDrive = Get-PSDrive -Name C
$freeSpaceGB = [math]::Round($systemDrive.Free / 1GB, 2)
Write-ValidationInfo "C:\ Free Space: $freeSpaceGB GB"

if ($freeSpaceGB -ge 5) {
    Write-ValidationSuccess "Sufficient disk space available"
} else {
    Write-ValidationError "Insufficient disk space (minimum 5 GB recommended)"
}

# 6. Summary
Write-ValidationStep "Validation Summary"

$endTime = Get-Date
$duration = $endTime - $startTime

Write-Host ""
Write-Host "Validation completed in $($duration.TotalSeconds) seconds" -ForegroundColor Cyan
Write-Host ""

if ($script:ValidationErrors.Count -eq 0) {
    Write-Host @"
╔════════════════════════════════════════════════════════════════╗
║              ✓ Pre-Deployment Validation Passed                ║
╚════════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Green
    
    if ($script:ValidationWarnings.Count -gt 0) {
        Write-Host ""
        Write-Host "Warnings ($($script:ValidationWarnings.Count)):" -ForegroundColor Yellow
        foreach ($warning in $script:ValidationWarnings) {
            Write-Host "  ⚠ $warning" -ForegroundColor Yellow
        }
        Write-Host ""
        Write-Host "You can proceed with deployment, but review warnings above." -ForegroundColor Yellow
    }
    
    Write-Host ""
    Write-Host "System is ready for deployment." -ForegroundColor Green
    Write-Host ""
    
    exit 0
} else {
    Write-Host @"
╔════════════════════════════════════════════════════════════════╗
║              ✗ Pre-Deployment Validation Failed                ║
╚════════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Red
    
    Write-Host ""
    Write-Host "Errors ($($script:ValidationErrors.Count)):" -ForegroundColor Red
    foreach ($error in $script:ValidationErrors) {
        Write-Host "  ✗ $error" -ForegroundColor Red
    }
    
    if ($script:ValidationWarnings.Count -gt 0) {
        Write-Host ""
        Write-Host "Warnings ($($script:ValidationWarnings.Count)):" -ForegroundColor Yellow
        foreach ($warning in $script:ValidationWarnings) {
            Write-Host "  ⚠ $warning" -ForegroundColor Yellow
        }
    }
    
    Write-Host ""
    Write-Host "Please fix the errors above before proceeding with deployment." -ForegroundColor Red
    Write-Host ""
    
    exit 1
}
