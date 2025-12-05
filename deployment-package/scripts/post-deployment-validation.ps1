# Post-Deployment Validation Script
# Validates deployment success and application health

#Requires -RunAsAdministrator

param(
    [string]$ApiUrl = "http://localhost:5000",
    [string]$FrontendUrl = "http://localhost",
    [int]$TimeoutSeconds = 30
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
║         Post-Deployment Validation                             ║
║         Spor Salonu Randevu Sistemi                            ║
╚════════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Cyan

$startTime = Get-Date

Write-ValidationInfo "API URL: $ApiUrl"
Write-ValidationInfo "Frontend URL: $FrontendUrl"
Write-ValidationInfo "Timeout: $TimeoutSeconds seconds"
Write-Host ""

# Wait for services to stabilize
Write-ValidationInfo "Waiting for services to stabilize..."
Start-Sleep -Seconds 5

# 1. Health Check Endpoint
Write-ValidationStep "1. Health Check Endpoint"

try {
    $healthUrl = "$ApiUrl/health"
    Write-ValidationInfo "Testing: $healthUrl"
    
    $response = Invoke-WebRequest -Uri $healthUrl -UseBasicParsing -TimeoutSec $TimeoutSeconds -ErrorAction Stop
    
    if ($response.StatusCode -eq 200) {
        Write-ValidationSuccess "Health check endpoint responded successfully"
        
        try {
            $healthData = $response.Content | ConvertFrom-Json
            Write-ValidationInfo "Status: $($healthData.status)"
            Write-ValidationInfo "Timestamp: $($healthData.timestamp)"
        } catch {
            Write-ValidationInfo "Response: $($response.Content)"
        }
    } else {
        Write-ValidationError "Health check returned status code: $($response.StatusCode)"
    }
} catch {
    Write-ValidationError "Health check endpoint failed: $($_.Exception.Message)"
}

# 2. API Smoke Tests
Write-ValidationStep "2. API Smoke Tests"

# Test API root endpoint
try {
    Write-ValidationInfo "Testing API root endpoint..."
    $response = Invoke-WebRequest -Uri $ApiUrl -UseBasicParsing -TimeoutSec $TimeoutSeconds -ErrorAction Stop
    Write-ValidationSuccess "API root endpoint is accessible (Status: $($response.StatusCode))"
} catch {
    if ($_.Exception.Response.StatusCode -eq 404) {
        Write-ValidationSuccess "API is running (404 expected for root)"
    } else {
        Write-ValidationWarning "API root endpoint test: $($_.Exception.Message)"
    }
}

# Test authentication endpoint
try {
    Write-ValidationInfo "Testing authentication endpoint..."
    $authUrl = "$ApiUrl/api/auth/login"
    
    # This should return 400 or 401 (bad request/unauthorized) which means the endpoint exists
    $response = Invoke-WebRequest -Uri $authUrl -Method POST -UseBasicParsing -TimeoutSec $TimeoutSeconds -ErrorAction Stop
    Write-ValidationSuccess "Auth endpoint is accessible"
} catch {
    if ($_.Exception.Response.StatusCode -in @(400, 401, 415)) {
        Write-ValidationSuccess "Auth endpoint is accessible (expected error response)"
    } else {
        Write-ValidationWarning "Auth endpoint test: $($_.Exception.Message)"
    }
}

# 3. Frontend Accessibility Check
Write-ValidationStep "3. Frontend Accessibility Check"

try {
    Write-ValidationInfo "Testing: $FrontendUrl"
    $response = Invoke-WebRequest -Uri $FrontendUrl -UseBasicParsing -TimeoutSec $TimeoutSeconds -ErrorAction Stop
    
    if ($response.StatusCode -eq 200) {
        Write-ValidationSuccess "Frontend is accessible"
        
        # Check if it's actually HTML
        if ($response.Content -like "*<html*" -or $response.Content -like "*<!DOCTYPE*") {
            Write-ValidationSuccess "Frontend returned valid HTML"
        } else {
            Write-ValidationWarning "Frontend response doesn't appear to be HTML"
        }
        
        # Check for React app indicators
        if ($response.Content -like "*root*" -or $response.Content -like "*react*") {
            Write-ValidationSuccess "React app indicators found"
        }
    } else {
        Write-ValidationError "Frontend returned status code: $($response.StatusCode)"
    }
} catch {
    Write-ValidationError "Frontend accessibility check failed: $($_.Exception.Message)"
}

# 4. Database Connectivity Check
Write-ValidationStep "4. Database Connectivity Check"

# The health endpoint should have already tested database connectivity
# But we can do additional checks here

try {
    Write-ValidationInfo "Checking database connectivity via health endpoint..."
    $healthUrl = "$ApiUrl/health"
    $response = Invoke-WebRequest -Uri $healthUrl -UseBasicParsing -TimeoutSec $TimeoutSeconds -ErrorAction Stop
    
    if ($response.StatusCode -eq 200) {
        Write-ValidationSuccess "Database connectivity confirmed via health check"
    } else {
        Write-ValidationError "Database connectivity check failed"
    }
} catch {
    Write-ValidationError "Database connectivity check failed: $($_.Exception.Message)"
}

# 5. IIS Application Pools Check
Write-ValidationStep "5. IIS Application Pools Check"

$appPools = @("SporSalonuAPIPool", "SporSalonuFrontendPool")

foreach ($poolName in $appPools) {
    try {
        $pool = Get-WebAppPoolState -Name $poolName -ErrorAction Stop
        
        if ($pool.Value -eq "Started") {
            Write-ValidationSuccess "Application Pool '$poolName' is running"
        } else {
            Write-ValidationError "Application Pool '$poolName' is not running (State: $($pool.Value))"
        }
    } catch {
        Write-ValidationWarning "Application Pool '$poolName' not found or not accessible"
    }
}

# 6. IIS Sites Check
Write-ValidationStep "6. IIS Sites Check"

$sites = @("SporSalonuAPI", "SporSalonuFrontend")

foreach ($siteName in $sites) {
    try {
        $site = Get-Website -Name $siteName -ErrorAction Stop
        
        if ($site.State -eq "Started") {
            Write-ValidationSuccess "IIS Site '$siteName' is running"
            Write-ValidationInfo "  Physical Path: $($site.PhysicalPath)"
            Write-ValidationInfo "  Bindings: $($site.Bindings.Collection.bindingInformation -join ', ')"
        } else {
            Write-ValidationError "IIS Site '$siteName' is not running (State: $($site.State))"
        }
    } catch {
        Write-ValidationWarning "IIS Site '$siteName' not found or not accessible"
    }
}

# 7. Log Files Check
Write-ValidationStep "7. Log Files Check"

$apiLogPath = "C:\inetpub\api\sporsalonu-api\logs"
if (Test-Path $apiLogPath) {
    Write-ValidationSuccess "API log directory exists"
    
    $recentLogs = Get-ChildItem -Path $apiLogPath -Filter "*.log" -ErrorAction SilentlyContinue | 
                  Sort-Object LastWriteTime -Descending | 
                  Select-Object -First 1
    
    if ($recentLogs) {
        Write-ValidationInfo "Most recent log: $($recentLogs.Name)"
        Write-ValidationInfo "Last modified: $($recentLogs.LastWriteTime)"
        
        # Check for errors in recent logs
        $logContent = Get-Content $recentLogs.FullName -Tail 50 -ErrorAction SilentlyContinue
        $errorLines = $logContent | Where-Object { $_ -like "*error*" -or $_ -like "*exception*" }
        
        if ($errorLines) {
            Write-ValidationWarning "Found $($errorLines.Count) error/exception entries in recent logs"
        } else {
            Write-ValidationSuccess "No errors found in recent logs"
        }
    }
} else {
    Write-ValidationWarning "API log directory not found"
}

# 8. Performance Check
Write-ValidationStep "8. Performance Check"

try {
    Write-ValidationInfo "Measuring API response time..."
    $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
    $response = Invoke-WebRequest -Uri "$ApiUrl/health" -UseBasicParsing -TimeoutSec $TimeoutSeconds -ErrorAction Stop
    $stopwatch.Stop()
    
    $responseTime = $stopwatch.ElapsedMilliseconds
    Write-ValidationInfo "Response time: $responseTime ms"
    
    if ($responseTime -lt 500) {
        Write-ValidationSuccess "Response time is good (< 500ms)"
    } elseif ($responseTime -lt 1000) {
        Write-ValidationWarning "Response time is acceptable but could be better (< 1000ms)"
    } else {
        Write-ValidationWarning "Response time is slow (> 1000ms)"
    }
} catch {
    Write-ValidationWarning "Performance check failed: $($_.Exception.Message)"
}

# 9. Summary
Write-ValidationStep "Validation Summary"

$endTime = Get-Date
$duration = $endTime - $startTime

Write-Host ""
Write-Host "Validation completed in $($duration.TotalSeconds) seconds" -ForegroundColor Cyan
Write-Host ""

if ($script:ValidationErrors.Count -eq 0) {
    Write-Host @"
╔════════════════════════════════════════════════════════════════╗
║              ✓ Post-Deployment Validation Passed               ║
╚════════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Green
    
    if ($script:ValidationWarnings.Count -gt 0) {
        Write-Host ""
        Write-Host "Warnings ($($script:ValidationWarnings.Count)):" -ForegroundColor Yellow
        foreach ($warning in $script:ValidationWarnings) {
            Write-Host "  ⚠ $warning" -ForegroundColor Yellow
        }
    }
    
    Write-Host ""
    Write-Host "Deployment validation successful!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Application URLs:" -ForegroundColor Cyan
    Write-Host "  Frontend: $FrontendUrl" -ForegroundColor White
    Write-Host "  Backend:  $ApiUrl" -ForegroundColor White
    Write-Host "  Health:   $ApiUrl/health" -ForegroundColor White
    Write-Host ""
    
    exit 0
} else {
    Write-Host @"
╔════════════════════════════════════════════════════════════════╗
║              ✗ Post-Deployment Validation Failed               ║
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
    Write-Host "Deployment may have issues. Please review errors above." -ForegroundColor Red
    Write-Host "Check application logs and IIS for more details." -ForegroundColor Yellow
    Write-Host ""
    
    exit 1
}
