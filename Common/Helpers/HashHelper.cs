using System.Security.Cryptography;
using System.Text;

namespace Helpers;

public static class HashHelper
{
    public static string ComputeSha256Hash(byte[] content)
    {
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(content);
        return Convert.ToHexString(hash);
    }
    
    public static string ComputeSha256Hash(string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        return ComputeSha256Hash(bytes);
    }
}
