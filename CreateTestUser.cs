using System;

class Program
{
    static void Main()
    {
        string password = "Admin123!";
        string hash = BCrypt.Net.BCrypt.HashPassword(password);
        Console.WriteLine($"Şifre: {password}");
        Console.WriteLine($"Hash: {hash}");
    }
}
