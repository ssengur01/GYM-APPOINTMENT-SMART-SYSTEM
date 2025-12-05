# Build Frontend for Production
# This script builds the React application for production deployment

param(
    [string]$ClientPath = "..\..\..\client",
    [string]$OutputPath = "..\files",
    [string]$ApiUrl = "http://localhost:5000"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Building Frontend Application" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if client directory exists
if (-not (Test-Path $ClientPath)) {
    Write-Host "ERROR: Client directory not found: $ClientPath" -ForegroundColor Red
    Write-Host "Please ensure you are running this script from the correct location." -ForegroundColor Red
    exit 1
}

# Resolve full paths
$ClientPath = Resolve-Path $ClientPath
$OutputPath = Join-Path $PSScriptRoot $OutputPath

Write-Host "Client path: $ClientPath" -ForegroundColor White
Write-Host "Output path: $OutputPath" -ForegroundColor White
Write-Host "API URL: $ApiUrl" -ForegroundColor White
Write-Host ""

# Check if Node.js is installed
Write-Host "Checking Node.js installation..." -ForegroundColor Yellow
$nodeVersion = & node --version 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Node.js is not installed or not in PATH" -ForegroundColor Red
    Write-Host "Please install Node.js from https://nodejs.org/" -ForegroundColor Red
    exit 1
}
Write-Host "Node.js version: $nodeVersion" -ForegroundColor Green

# Check if npm is installed
$npmVersion = & npm --version 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: npm is not installed or not in PATH" -ForegroundColor Red
    exit 1
}
Write-Host "npm version: $npmVersion" -ForegroundColor Green
Write-Host ""

# Navigate to client directory
Push-Location $ClientPath

try {
    # Create .env.production file
    Write-Host "Creating .env.production file..." -ForegroundColor Green
    $envContent = "VITE_API_URL=$ApiUrl"
    Set-Content -Path ".env.production" -Value $envContent
    Write-Host "API URL configured: $ApiUrl" -ForegroundColor White
    Write-Host ""

    # Install dependencies
    Write-Host "Installing dependencies..." -ForegroundColor Green
    Write-Host "This may take a few minutes..." -ForegroundColor Yellow
    & npm install
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "ERROR: npm install failed" -ForegroundColor Red
        exit $LASTEXITCODE
    }
    
    Write-Host "Dependencies installed successfully" -ForegroundColor Green
    Write-Host ""

    # Build for production
    Write-Host "Building for production..." -ForegroundColor Green
    Write-Host "This may take a few minutes..." -ForegroundColor Yellow
    & npm run build
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "ERROR: Build failed" -ForegroundColor Red
        exit $LASTEXITCODE
    }
    
    Write-Host "Build completed successfully" -ForegroundColor Green
    Write-Host ""

    # Clean output directory
    if (Test-Path $OutputPath) {
        Write-Host "Cleaning output directory..." -ForegroundColor Yellow
        Remove-Item -Path $OutputPath -Recurse -Force
    }

    # Create output directory
    New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null

    # Copy build files
    Write-Host "Copying build files to output directory..." -ForegroundColor Green
    $distPath = Join-Path $ClientPath "dist"
    
    if (-not (Test-Path $distPath)) {
        Write-Host "ERROR: Build output directory not found: $distPath" -ForegroundColor Red
        exit 1
    }

    Copy-Item -Path "$distPath\*" -Destination $OutputPath -Recurse -Force
    Write-Host "Files copied successfully" -ForegroundColor Green
    Write-Host ""

    # Copy web.config
    $webConfigSource = Join-Path $PSScriptRoot "..\config\web.config"
    if (Test-Path $webConfigSource) {
        Write-Host "Copying web.config..." -ForegroundColor Green
        Copy-Item -Path $webConfigSource -Destination $OutputPath -Force
    }

    Write-Host "========================================" -ForegroundColor Green
    Write-Host "Build completed successfully!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Output location: $OutputPath" -ForegroundColor White
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "1. Review the files in the output directory" -ForegroundColor White
    Write-Host "2. Run deploy-frontend.ps1 to deploy to IIS" -ForegroundColor White
    Write-Host ""

    # Show output size
    $outputSize = (Get-ChildItem -Path $OutputPath -Recurse | Measure-Object -Property Length -Sum).Sum / 1MB
    Write-Host "Total output size: $([math]::Round($outputSize, 2)) MB" -ForegroundColor White
    Write-Host ""

} finally {
    # Return to original directory
    Pop-Location
}
