# Fix hardcoded /api/ paths in frontend code
# This script removes /api/ prefix from all API calls since it's already in the base URL

Write-Host "Fixing hardcoded /api/ paths in frontend..." -ForegroundColor Cyan

$files = Get-ChildItem -Path "client/src" -Recurse -Include *.ts,*.tsx | Where-Object { $_.FullName -notlike "*node_modules*" }

$totalFiles = 0
$totalReplacements = 0

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content
    
    # Replace all variations of /api/ paths
    $content = $content -replace "api\.get\(['""]\/api\/", "api.get('/"
    $content = $content -replace "api\.post\(['""]\/api\/", "api.post('/"
    $content = $content -replace "api\.put\(['""]\/api\/", "api.put('/"
    $content = $content -replace "api\.delete\(['""]\/api\/", "api.delete('/"
    $content = $content -replace "api\.patch\(['""]\/api\/", "api.patch('/"
    
    # Also handle template strings
    $content = $content -replace "api\.get\(`\/api\/", "api.get(`/"
    $content = $content -replace "api\.post\(`\/api\/", "api.post(`/"
    $content = $content -replace "api\.put\(`\/api\/", "api.put(`/"
    $content = $content -replace "api\.delete\(`\/api\/", "api.delete(`/"
    $content = $content -replace "api\.patch\(`\/api\/", "api.patch(`/"
    
    if ($content -ne $originalContent) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        $totalFiles++
        $changes = ($originalContent.Length - $content.Replace('/api/', '/').Length) / 5
        $totalReplacements += $changes
        Write-Host "  Fixed: $($file.Name)" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "Summary:" -ForegroundColor Cyan
Write-Host "  Files modified: $totalFiles" -ForegroundColor White
Write-Host "  Total replacements: $totalReplacements" -ForegroundColor White
Write-Host ""
Write-Host "Done! All /api/ prefixes have been removed." -ForegroundColor Green
