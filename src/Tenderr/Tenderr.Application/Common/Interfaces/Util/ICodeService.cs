namespace Tenderr.Application.Common.Interfaces.Util;

public interface ICodeService
{
    string GenerateRandomCode(int length = 6);
    
    string HashCode(string code);
}
