using System.Text.Json;
using System.Text.Json.Serialization;
using Tenderr.Domain.Common;

namespace Tenderr.Persistence.Serialization;

public class StringBasedValueObjectJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) =>
        // Check if the type has a parameterless interface IStringBasedValueObject<>
        typeToConvert.GetInterface(typeof(IStringBasedValueObject<>).Name) is not null;

    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        // Create a generic converter for the specific value object type
        var converterType = typeof(StringBasedValueObjectJsonConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter?)Activator.CreateInstance(converterType);
    }
}

// The actual generic converter logic
file class StringBasedValueObjectJsonConverter<TValueObject> : JsonConverter<TValueObject>
    where TValueObject : IStringBasedValueObject<TValueObject>
{
    public override TValueObject? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        // Use the static Create method required by our interface
        return TValueObject.Create(value);
    }

    public override void Write(Utf8JsonWriter writer, TValueObject value, JsonSerializerOptions options) =>
        // Use the Value property required by our interface
        writer.WriteStringValue(value.Value);
}