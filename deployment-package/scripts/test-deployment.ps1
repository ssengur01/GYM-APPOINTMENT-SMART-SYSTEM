# Test Deployment Script
# This script tests the deployment process in a staging/test environment

#Requires -RunAsAdministrator

param(
    [string]$TestEnvironment = "staging",
    [string]$ApiUrl = "http://localhost:5000",
    [string]$FrontendUrl = "http://localhost",
    [switch]$SkipCleanup,
    [switch]$TestRollback = $true,
    [switch]$Verbose
)

$ErrorActionPreference = "Continue"
$script:TestResults = @()
$script:TestsPassed = 0
$script:TestsFailed = 0
$script:TestsSkipped = 0

# Helper functions
function Write-TestHeader {
    param([string]$Message)
    Write-Host "`n╔════════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
    Write-Host "║ $($Message.PadRight(62)) ║" -ForegroundColor Cyan
    Write-Host "╚════════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
}

function Write-TestSection {
    param([string]$Message)
    Write-Host "`n=== $Message ===" -ForegroundColor Magenta
}

function Write-TestSuccess {
    param([string]$Message)
    Write-Host "✓ $Message" -ForegroundColor Green
    $script:TestsPassed++
}

function Write-TestFailure {
    param([string]$Message, [string]$Details = "")
    Write-Host "✗ $Message" -ForegroundColor Red
    if ($Details) {
        Write-Host "  Details: $Details" -ForegroundColor Yellow
    }
    $script:TestsFailed++
}

function Write-TestSkipped {
    param([string]$Message)
    Write-Host "⊘ $Message" -ForegroundColor Yellow
    $script:TestsSkipped++
}

function Write-TestInfo {
    param([string]$Message)
    Write-Host "ℹ $Message" -ForegroundColor Cyan
}

function Add-TestResult {
    param(
        [string]$TestName,
        [string]$Status,
        [string]$Details = "",
        [double]$Duration = 0
    )
    
    $script:TestResults += [PSCustomObject]@{
        TestName = $TestName
        Status = $Status
        Details = $Details
        Duration = $Duration
        Timestamp = Get-Date
    }
}

function Test-ScriptExists {
    param([string]$ScriptPath, [string]$ScriptName)
    
    if (Test-Path $ScriptPath) {
        Write-TestSuccess "$ScriptName exists"
        Add-TestResult -TestName "Script Exists: $ScriptName" -Status "Passed"
        return $true
    } else {
        Write-TestFailure "$ScriptName not found" -Details $ScriptPath
        Add-TestResult -TestName "Script Exists: $ScriptName" -Status "Failed" -Details "Path: $ScriptPath"
        return $false
    }
}

function Test-ScriptSyntax {
    param([string]$ScriptPath, [string]$ScriptName)
    
    try {
        $errors = $null
        $null = [System.Management.Automation.PSParser]::Tokenize((Get-Content $ScriptPath -Raw), [ref]$errors)
        
        if ($errors.Count -eq 0) {
            Write-TestSuccess "$ScriptName has valid syntax"
            Add-TestResult -TestName "Script Syntax: $ScriptName" -Status "Passed"
            return $true
        } else {
            Write-TestFailure "$ScriptName has syntax errors" -Details "$($errors.Count) errors found"
            Add-TestResult -TestName "Script Syntax: $ScriptName" -Status "Failed" -Details "$($errors.Count) syntax errors"
            return $false
        }
    } catch {
        Write-TestFailure "$ScriptName syntax check failed" -Details $_.Exception.Message
        Add-TestResult -TestName "Script Syntax: $ScriptName" -Status "Failed" -Details $_.Exception.Message
        return $false
    }
}

Write-TestHeader "Test Deployment Script - $TestEnvironment Environment"

Write-TestInfo "Test Environment: $TestEnvironment"
Write-TestInfo "API URL: $ApiUrl"
Write-TestInfo "Frontend URL: $FrontendUrl"
Write-TestInfo "Test Rollback: $TestRollback"
Write-Host ""

$overallStartTime = Get-Date

# Test 1: Verify Script Files Exist
Write-TestSection "Test 1: Verify Deployment Scripts Exist"

$scriptsToTest = @(
    @{ Path = ".\deploy-all.ps1"; Name = "Master Deployment Script" }
    @{ Path = ".\scripts\pre-deployment-validation.ps1"; Name = "Pre-Deployment Validation" }
    @{ Path = ".\scripts\post-deployment-validation.ps1"; Name = "Post-Deployment Validation" }
    @{ Path = ".\scripts\backup-application.ps1"; Name = "Application Backup" }
    @{ Path = ".\scripts\rollback.ps1"; Name = "Rollback Script" }
    @{ Path = ".\backend\scripts\build-api.ps1"; Name = "Backend Build Script" }
    @{ Path = ".\backend\scripts\deploy-api.ps1"; Name = "Backend Deploy Script" }
    @{ Path = ".\backend\scripts\create-apppool.ps1"; Name = "Backend AppPool Script" }
    @{ Path = ".\frontend\scripts\build-frontend.ps1"; Name = "Frontend Build Script" }
    @{ Path = ".\frontend\scripts\deploy-frontend.ps1"; Name = "Frontend Deploy Script" }
    @{ Path = ".\database\scripts\run-migrations.ps1"; Name = "Database Migration Script" }
    @{ Path = ".\database\scripts\backup-database.ps1"; Name = "Database Backup Script" }
)

foreach ($script in $scriptsToTest) {
    $fullPath = Join-Path $PSScriptRoot ".." $script.Path
    Test-ScriptExists -ScriptPath $fullPath -ScriptName $script.Name
}

# Test 2: Verify Script Syntax
Write-TestSection "Test 2: Verify Script Syntax"

foreach ($script in $scriptsToTest) {
    $fullPath = Join-Path $PSScriptRoot ".." $script.Path
    if (Test-Path $fullPath) {
        Test-ScriptSyntax -ScriptPath $fullPath -ScriptName $script.Name
    } else {
        Write-TestSkipped "$($script.Name) syntax check (file not found)"
    }
}

# Test 3: Verify Configuration Files
Write-TestSection "Test 3: Verify Configuration Files"

$configFiles = @(
    @{ Path = ".\backend\config\appsettings.Production.json.template"; Name = "Backend Production Config Template" }
    @{ Path = ".\backend\config\web.config.template"; Name = "Backend Web.config Template" }
    @{ Path = ".\frontend\config\web.config"; Name = "Frontend Web.config" }
    @{ Path = ".\frontend\config\.env.production.template"; Name = "Frontend Environment Template" }
)

foreach ($config in $configFiles) {
    $fullPath = Join-Path $PSScriptRoot ".." $config.Path
    if (Test-Path $fullPath) {
        Write-TestSuccess "$($config.Name) exists"
        Add-TestResult -TestName "Config Exists: $($config.Name)" -Status "Passed"
    } else {
        Write-TestFailure "$($config.Name) not found" -Details $fullPath
        Add-TestResult -TestName "Config Exists: $($config.Name)" -Status "Failed" -Details "Path: $fullPath"
    }
}

# Test 4: Run Pre-Deployment Validation
Write-TestSection "Test 4: Pre-Deployment Validation"

$preValidationScript = Join-Path $PSScriptRoot "pre-deployment-validation.ps1"
if (Test-Path $preValidationScript) {
    Write-TestInfo "Running pre-deployment validation..."
    $startTime = Get-Date
    
    try {
        & $preValidationScript -ApiPort 5000 -FrontendPort 80
        $duration = (Get-Date) - $startTime
        
        if ($LASTEXITCODE -eq 0) {
            Write-TestSuccess "Pre-deployment validation passed"
            Add-TestResult -TestName "Pre-Deployment Validation" -Status "Passed" -Duration $duration.TotalSeconds
        } else {
            Write-TestFailure "Pre-deployment validation failed" -Details "Exit code: $LASTEXITCODE"
            Add-TestResult -TestName "Pre-Deployment Validation" -Status "Failed" -Details "Exit code: $LASTEXITCODE" -Duration $duration.TotalSeconds
        }
    } catch {
        $duration = (Get-Date) - $startTime
        Write-TestFailure "Pre-deployment validation threw exception" -Details $_.Exception.Message
        Add-TestResult -TestName "Pre-Deployment Validation" -Status "Failed" -Details $_.Exception.Message -Duration $duration.TotalSeconds
    }
} else {
    Write-TestSkipped "Pre-deployment validation (script not found)"
    Add-TestResult -TestName "Pre-Deployment Validation" -Status "Skipped" -Details "Script not found"
}

# Test 5: Test Backup Scripts
Write-TestSection "Test 5: Test Backup Scripts"

# Test application backup
$appBackupScript = Join-Path $PSScriptRoot "backup-application.ps1"
if (Test-Path $appBackupScript) {
    Write-TestInfo "Testing application backup script..."
    $startTime = Get-Date
    
    try {
        & $appBackupScript
        $duration = (Get-Date) - $startTime
        
        if ($LASTEXITCODE -eq 0) {
            Write-TestSuccess "Application backup script executed successfully"
            Add-TestResult -TestName "Application Backup Script" -Status "Passed" -Duration $duration.TotalSeconds
        } else {
            Write-TestFailure "Application backup script failed" -Details "Exit code: $LASTEXITCODE"
            Add-TestResult -TestName "Application Backup Script" -Status "Failed" -Details "Exit code: $LASTEXITCODE" -Duration $duration.TotalSeconds
        }
    } catch {
        $duration = (Get-Date) - $startTime
        Write-TestFailure "Application backup script threw exception" -Details $_.Exception.Message
        Add-TestResult -TestName "Application Backup Script" -Status "Failed" -Details $_.Exception.Message -Duration $duration.TotalSeconds
    }
} else {
    Write-TestSkipped "Application backup test (script not found)"
    Add-TestResult -TestName "Application Backup Script" -Status "Skipped" -Details "Script not found"
}

# Test database backup
$dbBackupScript = Join-Path $PSScriptRoot "..\database\scripts\backup-database.ps1"
if (Test-Path $dbBackupScript) {
    Write-TestInfo "Testing database backup script..."
    Write-TestInfo "Note: This requires a configured database connection"
    
    # We'll just verify the script can be invoked with -WhatIf or help
    try {
        $help = Get-Help $dbBackupScript -ErrorAction Stop
        Write-TestSuccess "Database backup script is accessible"
        Add-TestResult -TestName "Database Backup Script Accessibility" -Status "Passed"
    } catch {
        Write-TestFailure "Database backup script not accessible" -Details $_.Exception.Message
        Add-TestResult -TestName "Database Backup Script Accessibility" -Status "Failed" -Details $_.Exception.Message
    }
} else {
    Write-TestSkipped "Database backup test (script not found)"
    Add-TestResult -TestName "Database Backup Script" -Status "Skipped" -Details "Script not found"
}

# Test 6: Run Full Deployment (Dry Run)
Write-TestSection "Test 6: Full Deployment Test"

Write-TestInfo "This test will attempt a full deployment..."
Write-TestInfo "WARNING: This will deploy to the configured paths!"
Write-Host ""

$deployScript = Join-Path $PSScriptRoot "..\deploy-all.ps1"
if (Test-Path $deployScript) {
    Write-Host "Do you want to run the full deployment? (yes/no)" -ForegroundColor Yellow
    $response = Read-Host
    
    if ($response -eq "yes") {
        Write-TestInfo "Running full deployment..."
        $startTime = Get-Date
        
        try {
            & $deployScript -ApiUrl $ApiUrl
            $duration = (Get-Date) - $startTime
            
            if ($LASTEXITCODE -eq 0) {
                Write-TestSuccess "Full deployment completed successfully"
                Add-TestResult -TestName "Full Deployment" -Status "Passed" -Duration $duration.TotalSeconds
            } else {
                Write-TestFailure "Full deployment failed" -Details "Exit code: $LASTEXITCODE"
                Add-TestResult -TestName "Full Deployment" -Status "Failed" -Details "Exit code: $LASTEXITCODE" -Duration $duration.TotalSeconds
            }
        } catch {
            $duration = (Get-Date) - $startTime
            Write-TestFailure "Full deployment threw exception" -Details $_.Exception.Message
            Add-TestResult -TestName "Full Deployment" -Status "Failed" -Details $_.Exception.Message -Duration $duration.TotalSeconds
        }
    } else {
        Write-TestSkipped "Full deployment (user declined)"
        Add-TestResult -TestName "Full Deployment" -Status "Skipped" -Details "User declined"
    }
} else {
    Write-TestSkipped "Full deployment (script not found)"
    Add-TestResult -TestName "Full Deployment" -Status "Skipped" -Details "Script not found"
}

# Test 7: Run Post-Deployment Validation
Write-TestSection "Test 7: Post-Deployment Validation"

$postValidationScript = Join-Path $PSScriptRoot "post-deployment-validation.ps1"
if (Test-Path $postValidationScript) {
    Write-TestInfo "Running post-deployment validation..."
    $startTime = Get-Date
    
    try {
        & $postValidationScript -ApiUrl $ApiUrl -FrontendUrl $FrontendUrl -TimeoutSeconds 30
        $duration = (Get-Date) - $startTime
        
        if ($LASTEXITCODE -eq 0) {
            Write-TestSuccess "Post-deployment validation passed"
            Add-TestResult -TestName "Post-Deployment Validation" -Status "Passed" -Duration $duration.TotalSeconds
        } else {
            Write-TestFailure "Post-deployment validation failed" -Details "Exit code: $LASTEXITCODE"
            Add-TestResult -TestName "Post-Deployment Validation" -Status "Failed" -Details "Exit code: $LASTEXITCODE" -Duration $duration.TotalSeconds
        }
    } catch {
        $duration = (Get-Date) - $startTime
        Write-TestFailure "Post-deployment validation threw exception" -Details $_.Exception.Message
        Add-TestResult -TestName "Post-Deployment Validation" -Status "Failed" -Details $_.Exception.Message -Duration $duration.TotalSeconds
    }
} else {
    Write-TestSkipped "Post-deployment validation (script not found)"
    Add-TestResult -TestName "Post-Deployment Validation" -Status "Skipped" -Details "Script not found"
}

# Test 8: Smoke Tests
Write-TestSection "Test 8: Smoke Tests"

# Test API Health Endpoint
Write-TestInfo "Testing API health endpoint..."
try {
    $response = Invoke-WebRequest -Uri "$ApiUrl/health" -UseBasicParsing -TimeoutSec 10 -ErrorAction Stop
    if ($response.StatusCode -eq 200) {
        Write-TestSuccess "API health endpoint is accessible"
        Add-TestResult -TestName "API Health Endpoint" -Status "Passed"
    } else {
        Write-TestFailure "API health endpoint returned unexpected status" -Details "Status: $($response.StatusCode)"
        Add-TestResult -TestName "API Health Endpoint" -Status "Failed" -Details "Status: $($response.StatusCode)"
    }
} catch {
    Write-TestFailure "API health endpoint is not accessible" -Details $_.Exception.Message
    Add-TestResult -TestName "API Health Endpoint" -Status "Failed" -Details $_.Exception.Message
}

# Test Frontend
Write-TestInfo "Testing frontend accessibility..."
try {
    $response = Invoke-WebRequest -Uri $FrontendUrl -UseBasicParsing -TimeoutSec 10 -ErrorAction Stop
    if ($response.StatusCode -eq 200) {
        Write-TestSuccess "Frontend is accessible"
        Add-TestResult -TestName "Frontend Accessibility" -Status "Passed"
    } else {
        Write-TestFailure "Frontend returned unexpected status" -Details "Status: $($response.StatusCode)"
        Add-TestResult -TestName "Frontend Accessibility" -Status "Failed" -Details "Status: $($response.StatusCode)"
    }
} catch {
    Write-TestFailure "Frontend is not accessible" -Details $_.Exception.Message
    Add-TestResult -TestName "Frontend Accessibility" -Status "Failed" -Details $_.Exception.Message
}

# Test 9: Rollback Script Test
if ($TestRollback) {
    Write-TestSection "Test 9: Rollback Script Test"
    
    $rollbackScript = Join-Path $PSScriptRoot "rollback.ps1"
    if (Test-Path $rollbackScript) {
        Write-TestInfo "Testing rollback script..."
        Write-Host ""
        Write-Host "Do you want to test the rollback script? (yes/no)" -ForegroundColor Yellow
        Write-Host "WARNING: This will restore from the most recent backup!" -ForegroundColor Red
        $response = Read-Host
        
        if ($response -eq "yes") {
            $startTime = Get-Date
            
            try {
                & $rollbackScript -RollbackBackend -RollbackFrontend -Force
                $duration = (Get-Date) - $startTime
                
                if ($LASTEXITCODE -eq 0) {
                    Write-TestSuccess "Rollback script executed successfully"
                    Add-TestResult -TestName "Rollback Script" -Status "Passed" -Duration $duration.TotalSeconds
                    
                    # Re-run post-deployment validation after rollback
                    Write-TestInfo "Re-running post-deployment validation after rollback..."
                    Start-Sleep -Seconds 5
                    
                    if (Test-Path $postValidationScript) {
                        & $postValidationScript -ApiUrl $ApiUrl -FrontendUrl $FrontendUrl -TimeoutSeconds 30
                        
                        if ($LASTEXITCODE -eq 0) {
                            Write-TestSuccess "Application is functional after rollback"
                            Add-TestResult -TestName "Post-Rollback Validation" -Status "Passed"
                        } else {
                            Write-TestFailure "Application validation failed after rollback"
                            Add-TestResult -TestName "Post-Rollback Validation" -Status "Failed"
                        }
                    }
                } else {
                    Write-TestFailure "Rollback script failed" -Details "Exit code: $LASTEXITCODE"
                    Add-TestResult -TestName "Rollback Script" -Status "Failed" -Details "Exit code: $LASTEXITCODE" -Duration $duration.TotalSeconds
                }
            } catch {
                $duration = (Get-Date) - $startTime
                Write-TestFailure "Rollback script threw exception" -Details $_.Exception.Message
                Add-TestResult -TestName "Rollback Script" -Status "Failed" -Details $_.Exception.Message -Duration $duration.TotalSeconds
            }
        } else {
            Write-TestSkipped "Rollback script test (user declined)"
            Add-TestResult -TestName "Rollback Script" -Status "Skipped" -Details "User declined"
        }
    } else {
        Write-TestSkipped "Rollback script test (script not found)"
        Add-TestResult -TestName "Rollback Script" -Status "Skipped" -Details "Script not found"
    }
} else {
    Write-TestSkipped "Rollback script test (disabled)"
    Add-TestResult -TestName "Rollback Script" -Status "Skipped" -Details "Test disabled"
}

# Test Summary
$overallEndTime = Get-Date
$overallDuration = $overallEndTime - $overallStartTime

Write-TestHeader "Test Summary"

Write-Host ""
Write-Host "Total Tests: $($script:TestsPassed + $script:TestsFailed + $script:TestsSkipped)" -ForegroundColor Cyan
Write-Host "Passed: $script:TestsPassed" -ForegroundColor Green
Write-Host "Failed: $script:TestsFailed" -ForegroundColor Red
Write-Host "Skipped: $script:TestsSkipped" -ForegroundColor Yellow
Write-Host "Duration: $($overallDuration.ToString('mm\:ss'))" -ForegroundColor Cyan
Write-Host ""

# Display detailed results
if ($Verbose -or $script:TestsFailed -gt 0) {
    Write-Host "Detailed Results:" -ForegroundColor Cyan
    Write-Host ""
    
    foreach ($result in $script:TestResults) {
        $statusColor = switch ($result.Status) {
            "Passed" { "Green" }
            "Failed" { "Red" }
            "Skipped" { "Yellow" }
            default { "White" }
        }
        
        $statusSymbol = switch ($result.Status) {
            "Passed" { "✓" }
            "Failed" { "✗" }
            "Skipped" { "⊘" }
            default { "?" }
        }
        
        Write-Host "$statusSymbol $($result.TestName)" -ForegroundColor $statusColor
        
        if ($result.Details) {
            Write-Host "  Details: $($result.Details)" -ForegroundColor Gray
        }
        
        if ($result.Duration -gt 0) {
            Write-Host "  Duration: $([math]::Round($result.Duration, 2))s" -ForegroundColor Gray
        }
        
        Write-Host ""
    }
}

# Export results to file
$resultsFile = "test-deployment-results-$(Get-Date -Format 'yyyyMMdd-HHmmss').json"
$script:TestResults | ConvertTo-Json -Depth 10 | Out-File $resultsFile
Write-TestInfo "Detailed results exported to: $resultsFile"

# Final verdict
Write-Host ""
if ($script:TestsFailed -eq 0) {
    Write-Host "╔════════════════════════════════════════════════════════════════╗" -ForegroundColor Green
    Write-Host "║              ✓ All Tests Passed!                               ║" -ForegroundColor Green
    Write-Host "╚════════════════════════════════════════════════════════════════╝" -ForegroundColor Green
    Write-Host ""
    Write-Host "The deployment package is ready for production use." -ForegroundColor Green
    Write-Host ""
    exit 0
} else {
    Write-Host "╔════════════════════════════════════════════════════════════════╗" -ForegroundColor Red
    Write-Host "║              ✗ Some Tests Failed                               ║" -ForegroundColor Red
    Write-Host "╚════════════════════════════════════════════════════════════════╝" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please review the failed tests above and fix the issues." -ForegroundColor Yellow
    Write-Host "Check the detailed results in: $resultsFile" -ForegroundColor Yellow
    Write-Host ""
    exit 1
}
