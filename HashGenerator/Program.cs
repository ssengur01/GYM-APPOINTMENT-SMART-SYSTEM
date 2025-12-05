using System;

string password = "Admin123!";
string hash = BCrypt.Net.BCrypt.HashPassword(password);
Console.WriteLine($"Password: {password}");
Console.WriteLine($"Hash: {hash}");
Console.WriteLine();
Console.WriteLine("SQL için:");
Console.WriteLine($"DECLARE @PasswordHash NVARCHAR(MAX) = '{hash}';");
