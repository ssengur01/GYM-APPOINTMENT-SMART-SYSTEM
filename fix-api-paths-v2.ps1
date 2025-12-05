# Fix ALL hardcoded /api/ paths in frontend code (including template strings)
# This script removes /api/ prefix from all API calls since it's already in the base URL

Write-Host "Fixing ALL hardcoded /api/ paths in frontend..." -ForegroundColor Cyan

$files = Get-ChildItem -Path "client/src" -Recurse -Include *.ts,*.tsx | Where-Object { $_.FullName -notlike "*node_modules*" }

$totalFiles = 0
$totalReplacements = 0

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content
    
    # Count occurrences before replacement
    $beforeCount = ([regex]::Matches($content, '/api/')).Count
    
    # Replace /api/ in all contexts (quotes, template strings, etc.)
    # But be careful not to replace in comments or strings that are not API paths
    $content = $content -replace '([`''"])\/api\/', '$1/'
    
    # Count occurrences after replacement
    $afterCount = ([regex]::Matches($content, '/api/')).Count
    $replacements = $beforeCount - $afterCount
    
    if ($content -ne $originalContent) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        $totalFiles++
        $totalReplacements += $replacements
        Write-Host "  Fixed: $($file.Name) ($replacements replacements)" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "Summary:" -ForegroundColor Cyan
Write-Host "  Files modified: $totalFiles" -ForegroundColor White
Write-Host "  Total replacements: $totalReplacements" -ForegroundColor White
Write-Host ""
Write-Host "Done! All /api/ prefixes have been removed." -ForegroundColor Green
