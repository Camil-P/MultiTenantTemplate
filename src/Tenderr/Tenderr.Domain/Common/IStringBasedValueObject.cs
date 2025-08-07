namespace Tenderr.Domain.Common;

// TSelf is the type that implements the interface (e.g., Url)
public interface IStringBasedValueObject<TSelf> where TSelf : IStringBasedValueObject<TSelf>
{
    // The property that holds the underlying value
    string Value { get; }

    // Forces any implementing class to have a static Create factory method.
    static abstract TSelf Create(string? value);
}
