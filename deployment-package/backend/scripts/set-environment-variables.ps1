# Set-EnvironmentVariables.ps1
# Script to configure environment variables for SporSalonuAPIPool in IIS
# Run as Administrator

param(
    [Parameter(Mandatory=$false)]
    [string]$AppPoolName = "SporSalonuAPIPool",
    
    [Parameter(Mandatory=$false)]
    [switch]$Interactive = $false
)

# Check if running as administrator
$currentPrincipal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
$isAdmin = $currentPrincipal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

if (-not $isAdmin) {
    Write-Error "This script must be run as Administrator!"
    exit 1
}

# Import WebAdministration module
Import-Module WebAdministration -ErrorAction Stop

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Environment Variables Configuration" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if application pool exists
$appPoolPath = "IIS:\AppPools\$AppPoolName"
if (-not (Test-Path $appPoolPath)) {
    Write-Error "Application pool '$AppPoolName' not found!"
    Write-Host "Available application pools:" -ForegroundColor Yellow
    Get-ChildItem IIS:\AppPools | Select-Object Name | Format-Table -AutoSize
    exit 1
}

Write-Host "Configuring environment variables for: $AppPoolName" -ForegroundColor Green
Write-Host ""

# Function to generate secure key
function Generate-SecureKey {
    $bytes = New-Object byte[] 32
    [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    return [Convert]::ToBase64String($bytes)
}

# Function to prompt for value
function Get-ConfigValue {
    param(
        [string]$VariableName,
        [string]$Description,
        [string]$DefaultValue = "",
        [switch]$IsSecret = $false,
        [switch]$GenerateKey = $false
    )
    
    if ($Interactive) {
        Write-Host "[$VariableName]" -ForegroundColor Yellow
        Write-Host "  Description: $Description"
        
        if ($GenerateKey) {
            $generate = Read-Host "  Generate secure key? (Y/n)"
            if ($generate -eq "" -or $generate -eq "Y" -or $generate -eq "y") {
                $generatedKey = Generate-SecureKey
                Write-Host "  Generated: $generatedKey" -ForegroundColor Green
                return $generatedKey
            }
        }
        
        if ($DefaultValue) {
            Write-Host "  Default: $DefaultValue"
        }
        
        if ($IsSecret) {
            $secureValue = Read-Host "  Enter value" -AsSecureString
            $BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureValue)
            $value = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)
        } else {
            $value = Read-Host "  Enter value"
        }
        
        if ([string]::IsNullOrWhiteSpace($value)) {
            return $DefaultValue
        }
        return $value
    } else {
        return $DefaultValue
    }
}

# Define environment variables with descriptions
$envVarsConfig = @(
    @{
        Name = "ConnectionStrings__DefaultConnection"
        Description = "SQL Server connection string"
        DefaultValue = "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=CHANGE_THIS_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30"
        IsSecret = $true
        GenerateKey = $false
    },
    @{
        Name = "Jwt__Key"
        Description = "JWT signing key (minimum 32 characters)"
        DefaultValue = "GENERATE_SECURE_KEY_HERE"
        IsSecret = $true
        GenerateKey = $true
    },
    @{
        Name = "Encryption__Key"
        Description = "Encryption key for sensitive data (minimum 32 characters)"
        DefaultValue = "GENERATE_SECURE_KEY_HERE"
        IsSecret = $true
        GenerateKey = $true
    },
    @{
        Name = "Cors__AllowedOrigins__0"
        Description = "First allowed CORS origin (frontend URL)"
        DefaultValue = "http://45.13.190.241"
        IsSecret = $false
        GenerateKey = $false
    },
    @{
        Name = "Cors__AllowedOrigins__1"
        Description = "Second allowed CORS origin (optional)"
        DefaultValue = "http://localhost"
        IsSecret = $false
        GenerateKey = $false
    },
    @{
        Name = "ASPNETCORE_ENVIRONMENT"
        Description = "Application environment"
        DefaultValue = "Production"
        IsSecret = $false
        GenerateKey = $false
    }
)

# Collect values
$envVars = @{}

if ($Interactive) {
    Write-Host "Interactive mode: You will be prompted for each value" -ForegroundColor Cyan
    Write-Host "Press Enter to use default value" -ForegroundColor Cyan
    Write-Host ""
    
    foreach ($config in $envVarsConfig) {
        $value = Get-ConfigValue `
            -VariableName $config.Name `
            -Description $config.Description `
            -DefaultValue $config.DefaultValue `
            -IsSecret:$config.IsSecret `
            -GenerateKey:$config.GenerateKey
        
        $envVars[$config.Name] = $value
        Write-Host ""
    }
} else {
    Write-Host "Non-interactive mode: Using default/placeholder values" -ForegroundColor Yellow
    Write-Host "IMPORTANT: You must edit this script or run with -Interactive flag to set real values!" -ForegroundColor Red
    Write-Host ""
    
    # Generate secure keys automatically in non-interactive mode
    foreach ($config in $envVarsConfig) {
        if ($config.GenerateKey) {
            $envVars[$config.Name] = Generate-SecureKey
            Write-Host "Generated secure key for: $($config.Name)" -ForegroundColor Green
        } else {
            $envVars[$config.Name] = $config.DefaultValue
        }
    }
}

# Confirm before applying
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Configuration Summary" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

foreach ($key in $envVars.Keys) {
    $value = $envVars[$key]
    $displayValue = $value
    
    # Mask sensitive values
    if ($key -like "*Key*" -or $key -like "*Password*" -or $key -like "*Connection*") {
        if ($value.Length -gt 10) {
            $displayValue = $value.Substring(0, 10) + "..." + $value.Substring($value.Length - 10)
        } else {
            $displayValue = "***HIDDEN***"
        }
    }
    
    Write-Host "$key = $displayValue"
}

Write-Host ""
$confirm = Read-Host "Apply these environment variables? (Y/n)"
if ($confirm -ne "" -and $confirm -ne "Y" -and $confirm -ne "y") {
    Write-Host "Operation cancelled." -ForegroundColor Yellow
    exit 0
}

# Get the application pool
Write-Host ""
Write-Host "Applying environment variables..." -ForegroundColor Cyan

try {
    $appPool = Get-Item $appPoolPath
    
    # Add or update each environment variable
    foreach ($key in $envVars.Keys) {
        $value = $envVars[$key]
        
        # Check if variable already exists
        $existing = $appPool.environmentVariables | Where-Object { $_.name -eq $key }
        
        if ($existing) {
            Write-Host "  Updating: $key" -ForegroundColor Yellow
            $existing.value = $value
        } else {
            Write-Host "  Adding: $key" -ForegroundColor Green
            $envVar = $appPool.environmentVariables.Add($key, $value)
        }
    }
    
    # Save changes
    $appPool | Set-Item
    
    Write-Host ""
    Write-Host "Environment variables configured successfully!" -ForegroundColor Green
    
    # Recycle the application pool
    Write-Host ""
    $recycle = Read-Host "Recycle application pool '$AppPoolName' to apply changes? (Y/n)"
    if ($recycle -eq "" -or $recycle -eq "Y" -or $recycle -eq "y") {
        Write-Host "Recycling application pool..." -ForegroundColor Cyan
        Restart-WebAppPool -Name $AppPoolName
        Write-Host "Application pool recycled successfully!" -ForegroundColor Green
    } else {
        Write-Host "Remember to recycle the application pool manually for changes to take effect!" -ForegroundColor Yellow
    }
    
} catch {
    Write-Error "Failed to configure environment variables: $_"
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Configuration Complete" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Verify the application starts successfully"
Write-Host "2. Test the API endpoints"
Write-Host "3. Check application logs for any errors"
Write-Host ""
Write-Host "To view configured variables, run:" -ForegroundColor Cyan
Write-Host "  Import-Module WebAdministration"
Write-Host "  (Get-Item 'IIS:\AppPools\$AppPoolName').environmentVariables | Format-Table"
Write-Host ""

