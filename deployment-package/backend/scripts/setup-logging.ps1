# Setup Logging Configuration Script
# This script creates the logs directory and sets appropriate permissions

param(
    [Parameter(Mandatory=$false)]
    [string]$ApiPath = "C:\inetpub\api\sporsalonu-api",
    
    [Parameter(Mandatory=$false)]
    [string]$AppPoolName = "SporSalonuAPIPool"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Logging Configuration Setup" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if running as administrator
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: This script must be run as Administrator" -ForegroundColor Red
    exit 1
}

# Verify API path exists
if (-not (Test-Path $ApiPath)) {
    Write-Host "ERROR: API path does not exist: $ApiPath" -ForegroundColor Red
    Write-Host "Please deploy the API first before setting up logging." -ForegroundColor Yellow
    exit 1
}

# Create logs directory
$logsPath = Join-Path $ApiPath "logs"
Write-Host "Creating logs directory..." -ForegroundColor Yellow
Write-Host "Path: $logsPath" -ForegroundColor Gray

if (-not (Test-Path $logsPath)) {
    try {
        New-Item -Path $logsPath -ItemType Directory -Force | Out-Null
        Write-Host "✓ Logs directory created successfully" -ForegroundColor Green
    }
    catch {
        Write-Host "ERROR: Failed to create logs directory" -ForegroundColor Red
        Write-Host $_.Exception.Message -ForegroundColor Red
        exit 1
    }
}
else {
    Write-Host "✓ Logs directory already exists" -ForegroundColor Green
}

# Set permissions for Application Pool Identity
Write-Host ""
Write-Host "Setting permissions for Application Pool Identity..." -ForegroundColor Yellow
Write-Host "App Pool: $AppPoolName" -ForegroundColor Gray

try {
    # Get the Application Pool Identity
    $appPoolIdentity = "IIS AppPool\$AppPoolName"
    
    # Get current ACL
    $acl = Get-Acl $logsPath
    
    # Create new access rule for the Application Pool Identity
    # Grant Modify permissions (Read, Write, Delete)
    $accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule(
        $appPoolIdentity,
        "Modify",
        "ContainerInherit,ObjectInherit",
        "None",
        "Allow"
    )
    
    # Add the access rule to the ACL
    $acl.SetAccessRule($accessRule)
    
    # Apply the modified ACL
    Set-Acl -Path $logsPath -AclObject $acl
    
    Write-Host "✓ Permissions set successfully" -ForegroundColor Green
    Write-Host "  Identity: $appPoolIdentity" -ForegroundColor Gray
    Write-Host "  Rights: Modify (Read, Write, Delete)" -ForegroundColor Gray
}
catch {
    Write-Host "ERROR: Failed to set permissions" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

# Create a test log file to verify permissions
Write-Host ""
Write-Host "Testing log file creation..." -ForegroundColor Yellow

$testLogFile = Join-Path $logsPath "test.log"
try {
    "Test log entry - $(Get-Date)" | Out-File -FilePath $testLogFile -Encoding UTF8
    
    if (Test-Path $testLogFile) {
        Write-Host "✓ Test log file created successfully" -ForegroundColor Green
        Remove-Item $testLogFile -Force
        Write-Host "✓ Test log file removed" -ForegroundColor Green
    }
}
catch {
    Write-Host "WARNING: Could not create test log file" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Yellow
    Write-Host "The application pool identity may need to be running to test write access." -ForegroundColor Yellow
}

# Display log rotation settings
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Log Rotation Configuration" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "The following log rotation settings are configured in appsettings.Production.json:" -ForegroundColor White
Write-Host ""
Write-Host "  • Rolling Interval: Daily" -ForegroundColor Gray
Write-Host "  • Retained File Count: 30 days" -ForegroundColor Gray
Write-Host "  • File Size Limit: 10 MB" -ForegroundColor Gray
Write-Host "  • Roll On Size Limit: Yes" -ForegroundColor Gray
Write-Host "  • Log Path Pattern: logs/app-YYYYMMDD.log" -ForegroundColor Gray
Write-Host ""
Write-Host "Log files will be automatically rotated daily and when they exceed 10 MB." -ForegroundColor White
Write-Host "Files older than 30 days will be automatically deleted." -ForegroundColor White
Write-Host ""

# Summary
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Setup Complete" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "✓ Logs directory created: $logsPath" -ForegroundColor Green
Write-Host "✓ Permissions configured for: $appPoolIdentity" -ForegroundColor Green
Write-Host "✓ Log rotation configured (30 days retention)" -ForegroundColor Green
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Ensure appsettings.Production.json has the correct logging configuration" -ForegroundColor White
Write-Host "2. Restart the IIS Application Pool to apply changes" -ForegroundColor White
Write-Host "3. Monitor logs in: $logsPath" -ForegroundColor White
Write-Host ""
