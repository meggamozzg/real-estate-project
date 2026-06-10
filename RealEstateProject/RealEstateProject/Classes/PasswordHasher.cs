using System.Security.Cryptography;

namespace RealEstateProject;

public static class PasswordHasher
{
    private const int Iterations = 1024;
    private const int SaltSize = 32;
    private const int HashSize = 32;

    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(HashSize);
        byte[] hashBytes = [.. salt, .. hash];
        return Convert.ToBase64String(hashBytes);
    }

    public static bool VerifyPassword(string password, string passwordHash)
    {
        try
        {
            byte[] hashBytes = Convert.FromBase64String(passwordHash);
            byte[] salt = [.. hashBytes.Take(SaltSize)];
            byte[] hash = [.. hashBytes.Skip(SaltSize)];
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] newHash = pbkdf2.GetBytes(HashSize);
            return hash.SequenceEqual(newHash);
        }
        catch
        {
            return false;
        }
    }
}
