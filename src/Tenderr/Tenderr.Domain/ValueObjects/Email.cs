using Tenderr.Domain.Common;

namespace Tenderr.Domain.ValueObjects;

public sealed record Email : IStringBasedValueObject<Email>
{
    public string Value { get; init; }

    private Email(string value) => Value = value;

    public static Email Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentNullException(nameof(value));
        }


        if (!value.Contains('@'))
        {
            throw new ArgumentException("Email must contain @", nameof(value));
        }

        return new Email(value);
    }

    // Implicit conversion to string for convenience in contexts where the string value is needed.
    public static implicit operator string(Email url) => url.Value;

    public override string ToString() => Value;
}