# Deploy Backend API to IIS
# This script deploys the ASP.NET Core API to IIS

param(
    [string]$SourcePath = "..\files",
    [string]$DestinationPath = "C:\inetpub\api\sporsalonu-api",
    [string]$SiteName = "SporSalonuAPI",
    [string]$AppPoolName = "SporSalonuAPIPool",
    [int]$Port = 5000,
    [string]$Protocol = "http",
    [switch]$SkipBackup
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Deploying Backend API" -ForegroundColor Cyan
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
    Write-Host "Please build the API first using the build script." -ForegroundColor Red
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
    Start-Sleep -Seconds 3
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

# Create logs directory
$logsPath = Join-Path $DestinationPath "logs"
if (-not (Test-Path $logsPath)) {
    Write-Host "Creating logs directory..." -ForegroundColor Green
    New-Item -ItemType Directory -Path $logsPath -Force | Out-Null
}

# Set permissions on logs directory
Write-Host "Setting permissions on logs directory..." -ForegroundColor Green
$acl = Get-Acl $logsPath
$identity = "IIS AppPool\$AppPoolName"
$fileSystemRights = [System.Security.AccessControl.FileSystemRights]::FullControl
$inheritanceFlags = [System.Security.AccessControl.InheritanceFlags]::ContainerInherit -bor [System.Security.AccessControl.InheritanceFlags]::ObjectInherit
$propagationFlags = [System.Security.AccessControl.PropagationFlags]::None
$accessControlType = [System.Security.AccessControl.AccessControlType]::Allow
$accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule($identity, $fileSystemRights, $inheritanceFlags, $propagationFlags, $accessControlType)
$acl.SetAccessRule($accessRule)
Set-Acl -Path $logsPath -AclObject $acl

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
Write-Host "1. Update appsettings.Production.json with your configuration" -ForegroundColor White
Write-Host "2. Test the API: ${Protocol}://localhost:${Port}/health" -ForegroundColor White
Write-Host "3. Check logs in: $logsPath" -ForegroundColor White
Write-Host ""
