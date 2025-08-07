using Tenderr.Domain.Common;
using System.Text.RegularExpressions;

namespace Tenderr.Domain.ValueObjects;

public sealed record PhoneNumber : IStringBasedValueObject<PhoneNumber>
{
    public string Value { get; init; }

    private PhoneNumber(string value) => Value = value;

    public static PhoneNumber Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentNullException(nameof(value));
        }

        // Basic international phone number validation (E.164 format)
        var phoneRegex = RegexExpressions.PhoneNumberRegex();
        if (!phoneRegex.IsMatch(value))
        {
            throw new ArgumentException("Invalid phone number format", nameof(value));
        }

        return new PhoneNumber(value);
    }

    // Implicit conversion to string for convenience in contexts where the string value is needed.
    public static implicit operator string(PhoneNumber url) => url.Value;

    public override string ToString() => Value;
}
