using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>A two-position tuple, such as the two ISO dates in a calendar range.</summary>
[JsonConverter(typeof(NativeWebPairConverterFactory))]
public sealed record NativeWebPair<TFirst, TSecond>(TFirst First, TSecond Second);

internal sealed class NativeWebPairConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) => typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(NativeWebPair<,>);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        => (JsonConverter)Activator.CreateInstance(typeof(NativeWebPairConverter<,>).MakeGenericType(typeToConvert.GetGenericArguments()))!;
}

internal sealed class NativeWebPairConverter<TFirst, TSecond> : JsonConverter<NativeWebPair<TFirst, TSecond>>
{
    public override NativeWebPair<TFirst, TSecond> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray || !reader.Read()) throw new JsonException();
        var first = JsonSerializer.Deserialize<TFirst>(ref reader, options);
        if (!reader.Read()) throw new JsonException();
        var second = JsonSerializer.Deserialize<TSecond>(ref reader, options);
        if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray) throw new JsonException();
        return new(first!, second!);
    }

    public override void Write(Utf8JsonWriter writer, NativeWebPair<TFirst, TSecond> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        JsonSerializer.Serialize(writer, value.First, options);
        JsonSerializer.Serialize(writer, value.Second, options);
        writer.WriteEndArray();
    }
}
