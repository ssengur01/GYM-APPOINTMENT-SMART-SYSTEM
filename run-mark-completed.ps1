# PowerShell script to mark appointments as completed
$connectionString = "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sa;Password=#Kodla1308?;TrustServerCertificate=True"

$query = @"
UPDATE Appointments
SET Status = 1
WHERE TrainerId = 2
  AND DateTime >= '2025-11-01'
  AND DateTime < '2025-12-01'
  AND Status = 0
  AND DateTime < GETDATE();

SELECT 
    Id,
    TrainerId,
    DateTime,
    Status
FROM Appointments
WHERE TrainerId = 2
  AND DateTime >= '2025-11-01'
  AND DateTime < '2025-12-01'
ORDER BY DateTime DESC;
"@

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    $command = $connection.CreateCommand()
    $command.CommandText = $query
    
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
    $dataset = New-Object System.Data.DataSet
    $adapter.Fill($dataset)
    
    Write-Host "Appointments updated successfully!" -ForegroundColor Green
    Write-Host "`nUpdated appointments:" -ForegroundColor Yellow
    $dataset.Tables[0] | Format-Table -AutoSize
    
    $connection.Close()
}
catch {
    Write-Host "Error: $_" -ForegroundColor Red
}
