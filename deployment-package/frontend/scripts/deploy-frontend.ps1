# Deploy Frontend to IIS
# This script deploys the React frontend to IIS

param(
    [string]$SourcePath = "..\files",
    [string]$DestinationPath = "C:\inetpub\wwwroot\sporsalonu-frontend",
    [string]$SiteName = "SporSalonuFrontend",
    [string]$AppPoolName = "SporSalonuFrontendPool",
    [int]$Port = 80,
    [string]$Protocol = "http",
    [switch]$SkipBackup
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Deploying Frontend Application" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Import IIS module
Import-Module WebAdministration -ErrorAction Stop

# Resolve full paths
$SourcePath = Resolve-Path $SourcePath -ErrorAction Stop
Write-Host "Source path: $SourcePath" -ForegroundColor White

# Check if source files exist
if (-not (Test-Path $SourcePath)) {
    Write-Host "ERROR: Source path does not exist: $SourcePath" -ForegroundColor Red
    Write-Host "Please build the frontend first using build-frontend.ps1" -ForegroundColor Red
    exit 1
}

# Check if index.html exists in source
if (-not (Test-Path (Join-Path $SourcePath "index.html"))) {
    Write-Host "ERROR: index.html not found in source path" -ForegroundColor Red
    Write-Host "Please ensure the build completed successfully" -ForegroundColor Red
    exit 1
}

# Create destination directory if it doesn't exist
if (-not (Test-Path $DestinationPath)) {
    Write-Host "Creating destination directory: $DestinationPath" -ForegroundColor Green
    New-Item -ItemType Directory -Path $DestinationPath -Force | Out-Null
}

# Backup existing deployment
if ((Test-Path $DestinationPath) -and -not $SkipBackup) {
    $backupPath = "$DestinationPath-backup-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
    Write-Host "Creating backup: $backupPath" -ForegroundColor Yellow
    Copy-Item -Path $DestinationPath -Destination $backupPath -Recurse -Force
    Write-Host "Backup created successfully" -ForegroundColor Green
}

# Stop application pool if it exists
if (Test-Path "IIS:\AppPools\$AppPoolName") {
    Write-Host "Stopping application pool '$AppPoolName'..." -ForegroundColor Yellow
    Stop-WebAppPool -Name $AppPoolName -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2
}

# Stop website if it exists
if (Get-Website -Name $SiteName -ErrorAction SilentlyContinue) {
    Write-Host "Stopping website '$SiteName'..." -ForegroundColor Yellow
    Stop-Website -Name $SiteName -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2
}

# Copy files
Write-Host "Copying files from $SourcePath to $DestinationPath..." -ForegroundColor Green
Copy-Item -Path "$SourcePath\*" -Destination $DestinationPath -Recurse -Force

Write-Host "Files copied successfully" -ForegroundColor Green

# Ensure web.config exists
$webConfigPath = Join-Path $DestinationPath "web.config"
if (-not (Test-Path $webConfigPath)) {
    Write-Host "WARNING: web.config not found. Copying from template..." -ForegroundColor Yellow
    $webConfigTemplate = Join-Path $PSScriptRoot "..\config\web.config"
    if (Test-Path $webConfigTemplate) {
        Copy-Item -Path $webConfigTemplate -Destination $webConfigPath -Force
        Write-Host "web.config copied from template" -ForegroundColor Green
    } else {
        Write-Host "ERROR: web.config template not found" -ForegroundColor Red
        Write-Host "Please ensure web.config exists in the config folder" -ForegroundColor Red
        exit 1
    }
}

# Check if application pool exists, create if not
if (-not (Test-Path "IIS:\AppPools\$AppPoolName")) {
    Write-Host "Application pool does not exist. Creating..." -ForegroundColor Yellow
    & "$PSScriptRoot\create-apppool.ps1" -AppPoolName $AppPoolName
}

# Check if website exists
if (Get-Website -Name $SiteName -ErrorAction SilentlyContinue) {
    Write-Host "Website '$SiteName' already exists. Updating configuration..." -ForegroundColor Yellow
    
    # Update physical path
    Set-ItemProperty "IIS:\Sites\$SiteName" -Name "physicalPath" -Value $DestinationPath
    
    # Update application pool
    Set-ItemProperty "IIS:\Sites\$SiteName" -Name "applicationPool" -Value $AppPoolName
} else {
    Write-Host "Creating new website '$SiteName'..." -ForegroundColor Green
    
    # Create website
    New-Website -Name $SiteName `
                -PhysicalPath $DestinationPath `
                -ApplicationPool $AppPoolName `
                -Port $Port `
                -Force
}

# Ensure binding is correct
$binding = Get-WebBinding -Name $SiteName -Protocol $Protocol -Port $Port
if (-not $binding) {
    Write-Host "Adding binding: ${Protocol}://*:${Port}" -ForegroundColor Green
    New-WebBinding -Name $SiteName -Protocol $Protocol -Port $Port -IPAddress "*"
}

# Configure default document
Write-Host "Configuring default document..." -ForegroundColor Green
Add-WebConfiguration -Filter "//defaultDocument/files" -PSPath "IIS:\Sites\$SiteName" -Value @{value="index.html"} -ErrorAction SilentlyContinue

# Start application pool
Write-Host "Starting application pool '$AppPoolName'..." -ForegroundColor Green
Start-WebAppPool -Name $AppPoolName

# Start website
Write-Host "Starting website '$SiteName'..." -ForegroundColor Green
Start-Website -Name $SiteName

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Deployment completed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Website: $SiteName" -ForegroundColor White
Write-Host "URL: ${Protocol}://localhost:${Port}" -ForegroundColor White
Write-Host "Physical Path: $DestinationPath" -ForegroundColor White
Write-Host "Application Pool: $AppPoolName" -ForegroundColor White
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Open browser and navigate to: ${Protocol}://localhost:${Port}" -ForegroundColor White
Write-Host "2. Verify the application loads correctly" -ForegroundColor White
Write-Host "3. Test API connectivity" -ForegroundColor White
Write-Host ""
