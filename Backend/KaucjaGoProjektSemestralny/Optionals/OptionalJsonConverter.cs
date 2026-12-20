using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KaucjaGoProjektSemestralny.Optionals;

public class OptionalJsonConverter<T> : JsonConverter<Optional<T>>
{
    public override Optional<T> ReadJson(
        JsonReader reader,
        Type objectType,
        Optional<T>? existingValue,
        bool hasExistingValue,
        JsonSerializer serializer)
    {
        Console.WriteLine("Generic ReadJson called");
        if (reader.TokenType == JsonToken.Null)
        {
            return new Optional<T>
            {
                IsSpecified = true,
                Value = default
            };
        }

        JToken token = JToken.Load(reader);
        var targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

        if (token.Type == JTokenType.String &&
            string.IsNullOrWhiteSpace(token.Value<string>()) &&
            (targetType == typeof(DateTime) ||
             targetType == typeof(DateTimeOffset)))
        {
            throw new JsonSerializationException("Empty date is not allowed.");
        }
        if (token.Type == JTokenType.String &&
            string.IsNullOrWhiteSpace(token.Value<string>()) &&
            (targetType == typeof(TimeSpan) ||
             targetType == typeof(TimeSpan?)))
        {
            throw new JsonSerializationException("Empty date is not allowed.");
        }

        var result = new Optional<T>();
        result.IsSpecified = true;
        var json = token.ToObject<T>(serializer);
        result.Value = json;
        return result;
    }

    public override void WriteJson(
        JsonWriter writer,
        Optional<T>? value,
        JsonSerializer serializer)
    {
        if (value is null)
        {
            writer.WriteNull();
            return;
        }
        serializer.Serialize(writer, value.Value);

    }
}
