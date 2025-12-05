# Install SSL Certificate in IIS
# This script installs an SSL certificate and configures HTTPS bindings

param(
    [string]$CertificatePath = ".\certificate.pfx",
    [string]$CertificatePassword = "",
    [string]$FriendlyName = "SporSalonuRandevuSistemi",
    [string]$FrontendSiteName = "SporSalonuFrontend",
    [string]$BackendSiteName = "SporSalonuAPI",
    [int]$FrontendHttpsPort = 443,
    [int]$BackendHttpsPort = 5001
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Installing SSL Certificate" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if certificate file exists
if (-not (Test-Path $CertificatePath)) {
    Write-Host "ERROR: Certificate file not found: $CertificatePath" -ForegroundColor Red
    Write-Host "Please place your .pfx certificate file in this directory" -ForegroundColor Red
    exit 1
}

# Prompt for password if not provided
if (-not $CertificatePassword) {
    $securePassword = Read-Host "Enter certificate password" -AsSecureString
} else {
    $securePassword = ConvertTo-SecureString $CertificatePassword -AsPlainText -Force
}

# Import certificate to Local Machine store
Write-Host "Importing certificate to Local Machine store..." -ForegroundColor Green

try {
    $cert = Import-PfxCertificate -FilePath $CertificatePath `
                                   -CertStoreLocation Cert:\LocalMachine\My `
                                   -Password $securePassword `
                                   -Exportable
    
    Write-Host "Certificate imported successfully" -ForegroundColor Green
    Write-Host "  Thumbprint: $($cert.Thumbprint)" -ForegroundColor White
    Write-Host "  Subject: $($cert.Subject)" -ForegroundColor White
    Write-Host "  Expires: $($cert.NotAfter)" -ForegroundColor White
    Write-Host ""
    
    # Set friendly name
    $cert.FriendlyName = $FriendlyName
    
} catch {
    Write-Host "ERROR: Failed to import certificate" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

# Import IIS module
Import-Module WebAdministration -ErrorAction Stop

# Configure HTTPS binding for Frontend
if (Get-Website -Name $FrontendSiteName -ErrorAction SilentlyContinue) {
    Write-Host "Configuring HTTPS binding for $FrontendSiteName..." -ForegroundColor Green
    
    # Remove existing HTTPS binding if it exists
    $existingBinding = Get-WebBinding -Name $FrontendSiteName -Protocol "https" -Port $FrontendHttpsPort
    if ($existingBinding) {
        Write-Host "  Removing existing HTTPS binding..." -ForegroundColor Yellow
        Remove-WebBinding -Name $FrontendSiteName -Protocol "https" -Port $FrontendHttpsPort
    }
    
    # Add new HTTPS binding
    New-WebBinding -Name $FrontendSiteName -Protocol "https" -Port $FrontendHttpsPort -IPAddress "*"
    
    # Bind certificate
    $binding = Get-WebBinding -Name $FrontendSiteName -Protocol "https" -Port $FrontendHttpsPort
    $binding.AddSslCertificate($cert.Thumbprint, "My")
    
    Write-Host "  HTTPS binding configured on port $FrontendHttpsPort" -ForegroundColor Green
} else {
    Write-Host "WARNING: Frontend site '$FrontendSiteName' not found" -ForegroundColor Yellow
}

Write-Host ""

# Configure HTTPS binding for Backend
if (Get-Website -Name $BackendSiteName -ErrorAction SilentlyContinue) {
    Write-Host "Configuring HTTPS binding for $BackendSiteName..." -ForegroundColor Green
    
    # Remove existing HTTPS binding if it exists
    $existingBinding = Get-WebBinding -Name $BackendSiteName -Protocol "https" -Port $BackendHttpsPort
    if ($existingBinding) {
        Write-Host "  Removing existing HTTPS binding..." -ForegroundColor Yellow
        Remove-WebBinding -Name $BackendSiteName -Protocol "https" -Port $BackendHttpsPort
    }
    
    # Add new HTTPS binding
    New-WebBinding -Name $BackendSiteName -Protocol "https" -Port $BackendHttpsPort -IPAddress "*"
    
    # Bind certificate
    $binding = Get-WebBinding -Name $BackendSiteName -Protocol "https" -Port $BackendHttpsPort
    $binding.AddSslCertificate($cert.Thumbprint, "My")
    
    Write-Host "  HTTPS binding configured on port $BackendHttpsPort" -ForegroundColor Green
} else {
    Write-Host "WARNING: Backend site '$BackendSiteName' not found" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "SSL Certificate installed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "HTTPS URLs:" -ForegroundColor Cyan
Write-Host "  Frontend: https://localhost:$FrontendHttpsPort" -ForegroundColor White
Write-Host "  Backend:  https://localhost:$BackendHttpsPort" -ForegroundColor White
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Update frontend .env.production with HTTPS API URL" -ForegroundColor White
Write-Host "2. Update CORS settings in backend to allow HTTPS origin" -ForegroundColor White
Write-Host "3. Test HTTPS access in browser" -ForegroundColor White
Write-Host ""
