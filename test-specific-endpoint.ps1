# Basit API Test
param(
    [string]$endpoint = "/health"
)

$baseUrl = "http://sporsisapi.kodlatech.com:5269"
$fullUrl = "$baseUrl$endpoint"

Write-Host "Testing: $fullUrl" -ForegroundColor Cyan

try {
    $response = Invoke-RestMethod -Uri $fullUrl -Method Get -ErrorAction Stop
    Write-Host "✓ Success!" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 10
} catch {
    Write-Host "✗ Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Status Code: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Yellow
    
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Response Body:" -ForegroundColor Yellow
        Write-Host $responseBody -ForegroundColor Red
    }
}
