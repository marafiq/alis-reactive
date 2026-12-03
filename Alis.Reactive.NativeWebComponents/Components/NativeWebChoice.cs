using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>A value allowed to take either of two UI SDK data shapes. Its JSON is the selected value.</summary>
[JsonConverter(typeof(NativeWebChoiceConverterFactory))]
public sealed class NativeWebChoice<TFirst, TSecond>
{
    private readonly TFirst? _first;
    private readonly TSecond? _second;
    private readonly bool _isFirst;

    private NativeWebChoice(TFirst? first, TSecond? second, bool isFirst) => (_first, _second, _isFirst) = (first, second, isFirst);

    /// <summary>Uses the first declared shape.</summary>
    public static NativeWebChoice<TFirst, TSecond> FromFirst(TFirst value) => new(value, default, true);

    /// <summary>Uses the second declared shape.</summary>
    public static NativeWebChoice<TFirst, TSecond> FromSecond(TSecond value) => new(default, value, false);

    /// <summary>Reads the selected alternative with its own type.</summary>
    public TResult Match<TResult>(Func<TFirst, TResult> first, Func<TSecond, TResult> second) => _isFirst ? first(_first!) : second(_second!);

    internal void Write(Utf8JsonWriter writer, JsonSerializerOptions options)
    {
        if (_isFirst) JsonSerializer.Serialize(writer, _first, options);
        else JsonSerializer.Serialize(writer, _second, options);
    }
}

internal sealed class NativeWebChoiceConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) => typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(NativeWebChoice<,>);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        => (JsonConverter)Activator.CreateInstance(typeof(NativeWebChoiceConverter<,>).MakeGenericType(typeToConvert.GetGenericArguments()))!;
}

internal sealed class NativeWebChoiceConverter<TFirst, TSecond> : JsonConverter<NativeWebChoice<TFirst, TSecond>>
{
    public override NativeWebChoice<TFirst, TSecond> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var first = reader;
        try
        {
            var value = JsonSerializer.Deserialize<TFirst>(ref first, options);
            reader = first;
            return NativeWebChoice<TFirst, TSecond>.FromFirst(value!);
        }
        catch (JsonException)
        {
            return NativeWebChoice<TFirst, TSecond>.FromSecond(JsonSerializer.Deserialize<TSecond>(ref reader, options)!);
        }
    }

    public override void Write(Utf8JsonWriter writer, NativeWebChoice<TFirst, TSecond> value, JsonSerializerOptions options) => value.Write(writer, options);
}
