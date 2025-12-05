# Generate-SecureKeys.ps1
# Utility script to generate secure cryptographic keys for production use

param(
    [Parameter(Mandatory=$false)]
    [int]$Count = 3,
    
    [Parameter(Mandatory=$false)]
    [int]$KeyLength = 32
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Secure Key Generator" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

function Generate-SecureKey {
    param([int]$Length = 32)
    
    $bytes = New-Object byte[] $Length
    [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    return [Convert]::ToBase64String($bytes)
}

Write-Host "Generating $Count secure keys ($KeyLength bytes each)..." -ForegroundColor Green
Write-Host ""

for ($i = 1; $i -le $Count; $i++) {
    $key = Generate-SecureKey -Length $KeyLength
    Write-Host "Key $i : $key" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Usage Examples" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "1. JWT Key (Jwt__Key):" -ForegroundColor Green
$jwtKey = Generate-SecureKey -Length 32
Write-Host "   $jwtKey" -ForegroundColor White
Write-Host ""

Write-Host "2. Encryption Key (Encryption__Key):" -ForegroundColor Green
$encKey = Generate-SecureKey -Length 32
Write-Host "   $encKey" -ForegroundColor White
Write-Host ""

Write-Host "3. Example Connection String:" -ForegroundColor Green
Write-Host "   Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YOUR_PASSWORD;TrustServerCertificate=True" -ForegroundColor White
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Security Recommendations" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "✓ Use different keys for each environment (dev, staging, production)" -ForegroundColor Green
Write-Host "✓ Store keys securely (never commit to source control)" -ForegroundColor Green
Write-Host "✓ Rotate keys regularly (every 90-180 days)" -ForegroundColor Green
Write-Host "✓ Use environment variables instead of config files" -ForegroundColor Green
Write-Host "✓ Backup keys in a secure location" -ForegroundColor Green
Write-Host ""

Write-Host "To set these keys in IIS, run:" -ForegroundColor Yellow
Write-Host "  .\set-environment-variables.ps1 -Interactive" -ForegroundColor White
Write-Host ""

