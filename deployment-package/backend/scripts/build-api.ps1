# Build Backend API for Production Deployment
# This script builds the ASP.NET Core API in Release mode and prepares it for deployment

param(
    [string]$ProjectPath = "..\..\..\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj",
    [string]$OutputPath = "..\files",
    [string]$Configuration = "Release",
    [switch]$SelfContained = $false,
    [switch]$CleanOutput = $true
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Building Backend API" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Get script directory
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $scriptDir))

# Resolve project path
if (-not [System.IO.Path]::IsPathRooted($ProjectPath)) {
    $ProjectPath = Join-Path $scriptDir $ProjectPath
}

$ProjectPath = [System.IO.Path]::GetFullPath($ProjectPath)

# Check if project file exists
if (-not (Test-Path $ProjectPath)) {
    Write-Host "ERROR: Project file not found: $ProjectPath" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please ensure the project path is correct." -ForegroundColor Red
    Write-Host "Current path: $ProjectPath" -ForegroundColor Yellow
    exit 1
}

Write-Host "Project file: $ProjectPath" -ForegroundColor White

# Resolve output path
if (-not [System.IO.Path]::IsPathRooted($OutputPath)) {
    $OutputPath = Join-Path $scriptDir $OutputPath
}

$OutputPath = [System.IO.Path]::GetFullPath($OutputPath)
Write-Host "Output path: $OutputPath" -ForegroundColor White
Write-Host ""

# Clean output directory if requested
if ($CleanOutput -and (Test-Path $OutputPath)) {
    Write-Host "Cleaning output directory..." -ForegroundColor Yellow
    Remove-Item -Path $OutputPath -Recurse -Force -ErrorAction SilentlyContinue
    Write-Host "Output directory cleaned" -ForegroundColor Green
}

# Create output directory
if (-not (Test-Path $OutputPath)) {
    Write-Host "Creating output directory..." -ForegroundColor Green
    New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null
}

# Build parameters
$buildParams = @(
    "publish"
    $ProjectPath
    "-c", $Configuration
    "-o", $OutputPath
    "--no-self-contained"
    "-p:PublishSingleFile=false"
    "-p:PublishReadyToRun=false"
)

if ($SelfContained) {
    Write-Host "Build mode: Self-contained" -ForegroundColor Cyan
    $buildParams = $buildParams | Where-Object { $_ -ne "--no-self-contained" }
    $buildParams += "--self-contained"
    $buildParams += "-r", "win-x64"
} else {
    Write-Host "Build mode: Framework-dependent" -ForegroundColor Cyan
}

Write-Host "Configuration: $Configuration" -ForegroundColor Cyan
Write-Host ""

# Execute build
Write-Host "Building project..." -ForegroundColor Green
Write-Host "Command: dotnet $($buildParams -join ' ')" -ForegroundColor DarkGray
Write-Host ""

$buildProcess = Start-Process -FilePath "dotnet" `
                              -ArgumentList $buildParams `
                              -NoNewWindow `
                              -Wait `
                              -PassThru

# Check build result
if ($buildProcess.ExitCode -eq 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "Build completed successfully!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    
    # Verify output files
    Write-Host "Verifying build output..." -ForegroundColor Cyan
    
    $dllPath = Join-Path $OutputPath "SporSalonuRandevuSistemi.API.dll"
    $webConfigPath = Join-Path $OutputPath "web.config"
    $appsettingsPath = Join-Path $OutputPath "appsettings.json"
    
    $allFilesExist = $true
    
    if (Test-Path $dllPath) {
        Write-Host "[OK] Main DLL found: SporSalonuRandevuSistemi.API.dll" -ForegroundColor Green
    } else {
        Write-Host "[ERROR] Main DLL not found!" -ForegroundColor Red
        $allFilesExist = $false
    }
    
    if (Test-Path $webConfigPath) {
        Write-Host "[OK] web.config found" -ForegroundColor Green
    } else {
        Write-Host "[ERROR] web.config not found!" -ForegroundColor Red
        $allFilesExist = $false
    }
    
    if (Test-Path $appsettingsPath) {
        Write-Host "[OK] appsettings.json found" -ForegroundColor Green
    } else {
        Write-Host "[ERROR] appsettings.json not found!" -ForegroundColor Red
        $allFilesExist = $false
    }
    
    Write-Host ""
    
    # Copy production configuration template
    $configTemplatePath = Join-Path $scriptDir "..\config\appsettings.Production.json.template"
    $configDestPath = Join-Path $OutputPath "appsettings.Production.json.template"
    
    if (Test-Path $configTemplatePath) {
        Write-Host "Copying production configuration template..." -ForegroundColor Cyan
        Copy-Item -Path $configTemplatePath -Destination $configDestPath -Force
        Write-Host "[OK] Production configuration template copied" -ForegroundColor Green
    } else {
        Write-Host "[WARNING] Production configuration template not found" -ForegroundColor Yellow
        Write-Host "  You will need to create appsettings.Production.json manually" -ForegroundColor Yellow
    }
    
    Write-Host ""
    
    # Display file count and size
    $files = Get-ChildItem -Path $OutputPath -Recurse -File
    $totalSize = ($files | Measure-Object -Property Length -Sum).Sum / 1MB
    
    Write-Host "Build statistics:" -ForegroundColor Cyan
    Write-Host "  Total files: $($files.Count)" -ForegroundColor White
    Write-Host "  Total size: $([math]::Round($totalSize, 2)) MB" -ForegroundColor White
    Write-Host "  Output path: $OutputPath" -ForegroundColor White
    Write-Host ""
    
    if ($allFilesExist) {
        Write-Host "[OK] All required files are present" -ForegroundColor Green
        Write-Host ""
        Write-Host "Next steps:" -ForegroundColor Cyan
        Write-Host "1. Create appsettings.Production.json from the template" -ForegroundColor White
        Write-Host "2. Update configuration values (connection string, JWT key, etc.)" -ForegroundColor White
        Write-Host "3. Run deploy-api.ps1 to deploy to IIS" -ForegroundColor White
        Write-Host ""
        exit 0
    } else {
        Write-Host "[WARNING] Some required files are missing!" -ForegroundColor Yellow
        Write-Host "Build may have completed with warnings." -ForegroundColor Yellow
        Write-Host ""
        exit 1
    }
    
} else {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "Build failed!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Exit code: $($buildProcess.ExitCode)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Common issues:" -ForegroundColor Yellow
    Write-Host "1. .NET SDK not installed or not in PATH" -ForegroundColor White
    Write-Host "2. Project file path is incorrect" -ForegroundColor White
    Write-Host "3. Build errors in the code" -ForegroundColor White
    Write-Host "4. Missing dependencies or NuGet packages" -ForegroundColor White
    Write-Host ""
    Write-Host "Try running dotnet build manually to see detailed errors" -ForegroundColor Yellow
    Write-Host ""
    exit $buildProcess.ExitCode
}
