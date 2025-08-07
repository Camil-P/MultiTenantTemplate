using System.Security.Cryptography;
using System.Text;
using Tenderr.Application.Common.Interfaces.Util;

namespace Tenderr.Infrastructure.Util;

public class CodeService : ICodeService
{
    public string GenerateRandomCode(int length = 6)
    {
        if (length <= 0)
        {
            throw new ArgumentException("Length must be a positive integer.", nameof(length));
        }
        
        var min = (int)Math.Pow(10, length - 1);
        var max = (int)Math.Pow(10, length) - 1;
        
        return RandomNumberGenerator.GetInt32(min, max).ToString();
    }

    public string HashCode(string code)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(code));
        return BitConverter.ToString(hashedBytes).Replace("-", "").ToLowerInvariant();
    }
}
