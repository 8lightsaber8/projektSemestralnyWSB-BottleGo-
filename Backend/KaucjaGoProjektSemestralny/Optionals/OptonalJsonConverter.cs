using Newtonsoft.Json;

namespace KaucjaGoProjektSemestralny.Optionals;

public class OptionalJsonConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType.IsGenericType &&
               objectType.GetGenericTypeDefinition() == typeof(Optional<>);
    }
    public override object? ReadJson(

        JsonReader reader,
        Type objectType,
        object? existingValue,
        JsonSerializer serializer)
    {
        Console.WriteLine("Factory ReadJson called");
        Type valueType = objectType.GetGenericArguments()[0];

        Type converterType = typeof(OptionalJsonConverter<>)
            .MakeGenericType(valueType);

        var converter = (JsonConverter)Activator.CreateInstance(converterType)!;

        return converter.ReadJson(reader, objectType, existingValue, serializer);

    }
    public override bool CanRead => true;

    public override void WriteJson(
        JsonWriter writer,
        object? value,
        JsonSerializer serializer)
    {
        if (value is null)
        {
            writer.WriteNull();
            return;
        }

        Type valueType = value.GetType().GetGenericArguments()[0];

        Type converterType = typeof(OptionalJsonConverter<>)
            .MakeGenericType(valueType);

        var converter = (JsonConverter)Activator.CreateInstance(converterType)!;

        converter.WriteJson(writer, value, serializer);
    }
}

