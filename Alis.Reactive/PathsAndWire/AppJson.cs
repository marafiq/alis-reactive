using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alis.Reactive.TypeKnowledge;

namespace Alis.Reactive.PathsAndWire;

internal sealed class AppJson
{
    private static readonly ConditionalWeakTable<JsonSerializerOptions, JsonSerializerOptions> LiveForms = new();
    private static readonly ConditionalWeakTable<JsonSerializerOptions, JsonSerializerOptions> BodyForms = new();
    private static readonly ConditionalWeakTable<JsonSerializerOptions, JsonSerializerOptions> NameForms = new();
    private readonly Lazy<JsonSerializerOptions> _options;

    internal AppJson(Func<JsonSerializerOptions> read)
    {
        _options = new Lazy<JsonSerializerOptions>(read);
    }

    internal JsonSerializerOptions App => _options.Value;

    internal JsonSerializerOptions LiveForm => LiveForms.GetValue(_options.Value, LiveFormOf);

    internal JsonSerializerOptions BodyForm => BodyForms.GetValue(_options.Value, BodyFormOf);

    internal JsonSerializerOptions NameForm => NameForms.GetValue(_options.Value, NameFormOf);

    internal bool NamesFlags(Type enumeration) => EnumNames.NamesFlags(enumeration);

    private static JsonSerializerOptions LiveFormOf(JsonSerializerOptions app) => new()
    {
        PropertyNamingPolicy = app.PropertyNamingPolicy,
        DictionaryKeyPolicy = app.DictionaryKeyPolicy,
        RespectRequiredConstructorParameters = app.RespectRequiredConstructorParameters,
        TypeInfoResolver = app.TypeInfoResolver,
        Converters = { new WallTimeConverter() },
    };

    private static JsonSerializerOptions NameFormOf(JsonSerializerOptions app)
    {
        var named = LiveFormOf(app);
        named.Converters.Add(new JsonStringEnumConverter());
        return named;
    }

    private static JsonSerializerOptions BodyFormOf(JsonSerializerOptions app)
    {
        var body = new JsonSerializerOptions(app) { NumberHandling = app.NumberHandling & ~JsonNumberHandling.WriteAsString };
        body.Converters.Add(new WallTimeConverter());
        return body;
    }
}
