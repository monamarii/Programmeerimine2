using System.Security.Cryptography;
namespace Projektijuhtimine.Application.Authentication;
public static class PasswordHelper
{
    public static string Hash(string password) { var salt = RandomNumberGenerator.GetBytes(16); var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120000, HashAlgorithmName.SHA256, 32); return $"PBKDF2${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}"; }
    public static bool Verify(string password, string stored) { try { var p = stored.Split('$'); if (p.Length != 3 || p[0] != "PBKDF2") return false; var salt = Convert.FromBase64String(p[1]); var expected = Convert.FromBase64String(p[2]); var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120000, HashAlgorithmName.SHA256, 32); return CryptographicOperations.FixedTimeEquals(expected, actual); } catch { return false; } }
}
