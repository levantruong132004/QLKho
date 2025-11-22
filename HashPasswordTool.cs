using System;
using System.Security.Cryptography;
using System.Text;

class HashPasswordTool
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Password Hasher Tool ===");
        Console.WriteLine();
        
        // Hash một số password mẫu
        string[] passwords = { "123456", "admin123", "password" };
        
        foreach (var pwd in passwords)
        {
            string hashed = HashPassword(pwd);
            Console.WriteLine($"Password: {pwd}");
            Console.WriteLine($"Hashed:   {hashed}");
            Console.WriteLine();
        }
        
        // Cho phép user nhập password
        Console.WriteLine("Nhập password để hash (hoặc Enter để thoát):");
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (string.IsNullOrEmpty(input)) break;
            
            string hashed = HashPassword(input);
            Console.WriteLine($"Hashed: {hashed}");
            Console.WriteLine();
        }
    }
    
    static string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
