using System.Security.Cryptography;

namespace LocalExpenses.App.Services;

public class PasswordService
{
    public (byte[] salt, byte[] hash, int iterations) HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        const int iterations = 100_000;
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
        return (salt, hash, iterations);
    }

    public bool Verify(string password, byte[] salt, byte[] hash, int iterations)
    {
        var compare = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(compare, hash);
    }
}
