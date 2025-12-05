# Create Deployment Package Script
# This script creates a distributable ZIP package of the deployment files

param(
    [string]$OutputPath = "..\sporsalonu-deployment-package.zip",
    [string]$Version = "1.0.0"
)

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Deployment Package Creator" -ForegroundColor Cyan
Write-Host "Version: $Version" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Get the deployment-package directory
$PackageDir = $PSScriptRoot
$PackageName = "sporsalonu-deployment-package-v$Version"
$TempDir = Join-Path $env:TEMP $PackageName

try {
    # Step 1: Clean up any existing temp directory
    Write-Host "[1/6] Cleaning up temporary directory..." -ForegroundColor Yellow
    if (Test-Path $TempDir) {
        Remove-Item -Path $TempDir -Recurse -Force
        Write-Host "  OK Cleaned up existing temp directory" -ForegroundColor Green
    }
    
    # Step 2: Create temp directory
    Write-Host "[2/6] Creating temporary directory..." -ForegroundColor Yellow
    if (-not (Test-Path $TempDir)) {
        New-Item -ItemType Directory -Path $TempDir -Force | Out-Null
    }
    Write-Host "  OK Created: $TempDir" -ForegroundColor Green
    
    # Step 3: Copy all files to temp directory
    Write-Host "[3/6] Copying deployment files..." -ForegroundColor Yellow
    
    # Define items to exclude
    $ExcludeItems = @(
        "create-package.ps1",
        "*.zip",
        ".git",
        ".gitignore",
        "node_modules",
        "bin",
        "obj",
        "test-package.zip"
    )
    
    # Copy all items except excluded ones
    Get-ChildItem -Path $PackageDir | Where-Object {
        $item = $_
        $shouldExclude = $false
        foreach ($exclude in $ExcludeItems) {
            if ($item.Name -like $exclude) {
                $shouldExclude = $true
                break
            }
        }
        -not $shouldExclude
    } | ForEach-Object {
        $destination = Join-Path $TempDir $_.Name
        if ($_.PSIsContainer) {
            Copy-Item -Path $_.FullName -Destination $destination -Recurse -Force
            Write-Host "  OK Copied directory: $($_.Name)" -ForegroundColor Green
        } else {
            Copy-Item -Path $_.FullName -Destination $destination -Force
            Write-Host "  OK Copied file: $($_.Name)" -ForegroundColor Green
        }
    }
    
    # Step 4: Create version info file
    Write-Host "[4/6] Creating version info..." -ForegroundColor Yellow
    $dateStr = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    $versionInfo = "Spor Salonu Randevu Sistemi - Deployment Package`r`n"
    $versionInfo += "Version: $Version`r`n"
    $versionInfo += "Created: $dateStr`r`n"
    $versionInfo += "Platform: Windows Server 2016+ with IIS 10.0+`r`n`r`n"
    $versionInfo += "Package Contents:`r`n"
    $versionInfo += "- Prerequisites installation scripts`r`n"
    $versionInfo += "- Database setup scripts`r`n"
    $versionInfo += "- Backend API deployment scripts`r`n"
    $versionInfo += "- Frontend deployment scripts`r`n"
    $versionInfo += "- Configuration templates`r`n"
    $versionInfo += "- Backup and recovery scripts`r`n"
    $versionInfo += "- Master deployment orchestration`r`n"
    $versionInfo += "- Comprehensive documentation`r`n`r`n"
    $versionInfo += "For deployment instructions, see README.md or QUICK_START.md`r`n"
    
    $versionInfo | Out-File -FilePath (Join-Path $TempDir "VERSION.txt") -Encoding UTF8
    Write-Host "  OK Created VERSION.txt" -ForegroundColor Green
    
    # Step 5: Create the ZIP file
    Write-Host "[5/6] Creating ZIP package..." -ForegroundColor Yellow
    
    # Resolve output path
    if (-not [System.IO.Path]::IsPathRooted($OutputPath)) {
        $OutputPath = Join-Path $PackageDir $OutputPath
    }
    
    # Ensure output directory exists
    $outputDir = Split-Path -Parent $OutputPath
    if ($outputDir -and -not (Test-Path $outputDir)) {
        New-Item -ItemType Directory -Path $outputDir -Force | Out-Null
    }
    
    # Remove existing zip if it exists
    if (Test-Path $OutputPath) {
        Remove-Item -Path $OutputPath -Force
        Write-Host "  OK Removed existing package" -ForegroundColor Green
    }
    
    # Verify temp directory has content
    $fileCount = (Get-ChildItem -Path $TempDir -Recurse -File).Count
    Write-Host "  OK Packaging $fileCount files..." -ForegroundColor Green
    
    # Create the zip file
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [System.IO.Compression.ZipFile]::CreateFromDirectory($TempDir, $OutputPath)
    
    Write-Host "  OK Created ZIP package" -ForegroundColor Green
    
    # Step 6: Display package info
    Write-Host "[6/6] Package information..." -ForegroundColor Yellow
    $zipInfo = Get-Item $OutputPath
    $sizeMB = [math]::Round($zipInfo.Length / 1MB, 2)
    Write-Host "  OK Package size: $sizeMB MB" -ForegroundColor Green
    Write-Host "  OK Package location: $($zipInfo.FullName)" -ForegroundColor Green
    
    # Step 7: Clean up temp directory
    Write-Host ""
    Write-Host "Cleaning up..." -ForegroundColor Yellow
    Remove-Item -Path $TempDir -Recurse -Force
    Write-Host "  OK Cleaned up temporary files" -ForegroundColor Green
    
    # Success message
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "Package created successfully!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Package Details:" -ForegroundColor Cyan
    Write-Host "  Name: $PackageName.zip" -ForegroundColor White
    Write-Host "  Location: $($zipInfo.FullName)" -ForegroundColor White
    Write-Host "  Size: $sizeMB MB" -ForegroundColor White
    Write-Host ""
    Write-Host "Next Steps:" -ForegroundColor Cyan
    Write-Host "  1. Extract the package on your target server" -ForegroundColor White
    Write-Host "  2. Review README.md for deployment instructions" -ForegroundColor White
    Write-Host "  3. Run .\prerequisites\verify-prerequisites.ps1" -ForegroundColor White
    Write-Host "  4. Run .\deploy-all.ps1 to deploy the application" -ForegroundColor White
    Write-Host ""
    
} catch {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "Error creating package!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    $errorMsg = $_.Exception.Message
    Write-Host "Error: $errorMsg" -ForegroundColor Red
    Write-Host ""
    
    # Clean up on error
    if (Test-Path $TempDir) {
        Remove-Item -Path $TempDir -Recurse -Force -ErrorAction SilentlyContinue
    }
    
    exit 1
}
