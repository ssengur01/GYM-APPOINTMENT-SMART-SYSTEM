# Create IIS Application Pool for Backend API
# This script creates and configures the application pool for the ASP.NET Core API

param(
    [string]$AppPoolName = "SporSalonuAPIPool",
    [string]$RuntimeVersion = "No Managed Code",
    [string]$PipelineMode = "Integrated",
    [string]$Identity = "ApplicationPoolIdentity"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Creating Backend API Application Pool" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Import IIS module
Import-Module WebAdministration -ErrorAction Stop

# Check if application pool already exists
if (Test-Path "IIS:\AppPools\$AppPoolName") {
    Write-Host "Application pool '$AppPoolName' already exists." -ForegroundColor Yellow
    Write-Host "Updating configuration..." -ForegroundColor Yellow
    
    # Stop the app pool if it's running
    $appPool = Get-Item "IIS:\AppPools\$AppPoolName"
    if ($appPool.State -eq "Started") {
        Write-Host "Stopping application pool..." -ForegroundColor Yellow
        Stop-WebAppPool -Name $AppPoolName
        Start-Sleep -Seconds 2
    }
} else {
    Write-Host "Creating new application pool '$AppPoolName'..." -ForegroundColor Green
    New-WebAppPool -Name $AppPoolName
}

# Configure application pool settings
Write-Host "Configuring application pool settings..." -ForegroundColor Green

# Set .NET CLR version to "No Managed Code" for .NET Core
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "managedRuntimeVersion" -Value ""

# Set pipeline mode
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "managedPipelineMode" -Value $PipelineMode

# Set identity
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "processModel.identityType" -Value $Identity

# Set start mode to AlwaysRunning for better performance
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "startMode" -Value "AlwaysRunning"

# Set idle timeout to 0 (never timeout)
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "processModel.idleTimeout" -Value "00:00:00"

# Enable 32-bit applications (set to False for 64-bit)
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "enable32BitAppOnWin64" -Value $false

# Set recycling settings
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "recycling.periodicRestart.time" -Value "1.05:00:00"

Write-Host ""
Write-Host "Application pool configuration:" -ForegroundColor Cyan
Write-Host "  Name: $AppPoolName" -ForegroundColor White
Write-Host "  .NET CLR Version: No Managed Code" -ForegroundColor White
Write-Host "  Pipeline Mode: $PipelineMode" -ForegroundColor White
Write-Host "  Identity: $Identity" -ForegroundColor White
Write-Host "  Start Mode: AlwaysRunning" -ForegroundColor White
Write-Host "  Idle Timeout: Never" -ForegroundColor White
Write-Host ""

# Start the application pool
Write-Host "Starting application pool..." -ForegroundColor Green
Start-WebAppPool -Name $AppPoolName

Write-Host ""
Write-Host "Application pool created and started successfully!" -ForegroundColor Green
Write-Host ""
