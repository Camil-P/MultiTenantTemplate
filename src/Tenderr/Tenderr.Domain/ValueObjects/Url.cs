using Tenderr.Domain.Common;

namespace Tenderr.Domain.ValueObjects;

public sealed record Url : IStringBasedValueObject<Url>
{
    public string Value { get; init; }

    private Url(string value) => Value = value;

    /// <summary>
    /// Creates a new Url instance after validation.
    /// </summary>
    /// <param name="value">The URL string.</param>
    /// <returns>A new Url instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the value is null or empty.</exception>
    /// <exception cref="UriFormatException">Thrown if the value is not a well-formed, absolute URI.</exception>
    public static Url Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentNullException(nameof(value), "URL value cannot be null or whitespace.");
        }

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uriResult))
        {
            throw new UriFormatException($"The value '{value}' is not a valid absolute URL.");
        }

        return new Url(value);
    }

    // Implicit conversion to string for convenience in contexts where the string value is needed.
    public static implicit operator string(Url url) => url.Value;

    public override string ToString() => Value;
}