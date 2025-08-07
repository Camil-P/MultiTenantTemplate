using System.Text.RegularExpressions;

namespace Tenderr.Domain.Common;

public static partial class RegexExpressions
{
    [GeneratedRegex(@"^\+?[1-9]\d{1,14}$")]
    public static partial Regex PhoneNumberRegex();
}
