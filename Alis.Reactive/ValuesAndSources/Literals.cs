using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.PathsAndWire;
using Alis.Reactive.Schema;
using Alis.Reactive.TypeKnowledge;

namespace Alis.Reactive.ValuesAndSources;

internal static partial class Literals
{
    private const long LastWholeNumberJavaScriptHolds = 9007199254740991L;
    private const int DigitsEveryDoubleCarriesBack = 15;
    private const string LastWholeNumberText = "9007199254740991";
    private const string NoJsonNumber = "NaN or an infinity, which no JSON number holds";
    private const string PastTheWholeNumbers = "a whole number past 9007199254740991";
    private const string PastTheDigits = "a decimal of more than 15 significant digits";

    private static readonly ConditionalWeakTable<JsonSerializerOptions, JsonSerializerOptions> NonFiniteNamed = new();
    private static readonly ConditionalWeakTable<JsonSerializerOptions, JsonSerializerOptions> LiveNamingNonFinite = new();

    internal static LitExpression Text(string? text) => new(JsonSerializer.SerializeToElement(text));

    internal static LitExpression Of<TValue>(TValue value, AppJson json) => new(JsonSerializer.SerializeToElement(value, json.LiveForm));

    internal static LitExpression Of(object? value, Type type, AppJson json) => new(JsonSerializer.SerializeToElement(value, type, json.LiveForm));

    internal static string Written<TValue>(TValue value, AppJson json, string member)
    {
        RefuseAtAnyDepth(value, json.LiveForm, member);
        return JsonSerializer.Serialize(value, json.LiveForm);
    }

    internal static Expression IntoLive<TValue>(TValue value, AppJson json, string member)
    {
        RefuseAtAnyDepth(value, json.LiveForm, member);
        return Live(value, json);
    }

    internal static void RefuseWhereJavaScriptReadsAnother<TValue>(TValue value, string member)
    {
        var reason = WhyJavaScriptReadsAnother(value);
        if (reason.Length == 0) return;
        throw Refused(member, Convert.ToString(value, CultureInfo.InvariantCulture), reason);
    }

    internal static void RefuseAtAnyDepth<TValue>(TValue value, JsonSerializerOptions live, string member)
    {
        RefuseWhereJavaScriptReadsAnother(value, member);
        var declared = live.GetTypeInfo(typeof(TValue));
        if (declared.Kind == JsonTypeInfoKind.None && !TakesItsTypeFromItsValue(declared)) return;
        var written = JsonSerializer.SerializeToElement(value, typeof(TValue), NonFiniteNamed.GetValue(live, NamingNonFinite));
        RefuseWithin(written, declared, false, member);
    }

    internal static void RefuseBesideASource(JsonElement written, JsonTypeInfo declared)
    {
        if (TakesItsTypeFromItsValue(declared))
        {
            RefuseByItsText(written, string.Empty, (_, value, reason) => RefusedBesideASource(value, reason));
            return;
        }

        if (declared.IsList(out var item) && written.ValueKind == JsonValueKind.Array)
        {
            foreach (var held in written.EnumerateArray()) RefuseBesideASource(held, item);
            return;
        }

        if (declared.IsDictionary(out _, out var entry) && written.ValueKind == JsonValueKind.Object)
        {
            foreach (var held in written.EnumerateObject()) RefuseBesideASource(held.Value, entry);
            return;
        }

        if (declared.Kind == JsonTypeInfoKind.Object && written.ValueKind == JsonValueKind.Object)
        {
            var contract = declared.ContractItWasWrittenBy(written);
            foreach (var member in contract.Properties)
                if (written.TryGetProperty(member.Name, out var held)) RefuseBesideASource(held, contract.Options.GetTypeInfo(member.PropertyType));
            return;
        }

        if (declared.Kind != JsonTypeInfoKind.None || written.ValueKind != JsonValueKind.Number) return;
        var reason = WhyJavaScriptReadsAnother(written, declared);
        if (reason.Length == 0) return;
        throw RefusedBesideASource(written.GetRawText(), reason);
    }

    internal static JsonElement Kept<TValue>(TValue value, JsonSerializerOptions live, string member, Func<JsonElement, JsonElement> cut)
    {
        RefuseWhereJavaScriptReadsAnother(value, member);
        var checkedForm = JsonSerializer.SerializeToElement(value, typeof(TValue), NonFiniteNamed.GetValue(live, NamingNonFinite));
        RefuseWithin(cut(checkedForm), live.GetTypeInfo(typeof(TValue)), false, member);
        return cut(JsonSerializer.SerializeToElement(value, typeof(TValue), LiveWithNamedNonFinite(live)));
    }

    internal static JsonSerializerOptions LiveWithNamedNonFinite(JsonSerializerOptions live)
        => LiveNamingNonFinite.GetValue(live, options => new(options) { NumberHandling = options.NumberHandling | JsonNumberHandling.AllowNamedFloatingPointLiterals });

    private static void RefuseWithin(JsonElement written, JsonTypeInfo declared, bool writtenByItsOwn, string path)
    {
        if (TakesItsTypeFromItsValue(declared))
        {
            RefuseByItsText(written, path, Refused);
            return;
        }

        if (declared.Kind == JsonTypeInfoKind.None) RefuseANumber(written, declared, writtenByItsOwn, path);
        if (declared.Kind == JsonTypeInfoKind.Object && written.ValueKind == JsonValueKind.Object) RefuseWithinMembers(written, declared.ContractItWasWrittenBy(written), path);
        if (declared.IsList(out var item) && written.ValueKind == JsonValueKind.Array) RefuseWithinItems(written, item, writtenByItsOwn, path);
        if (declared.IsDictionary(out _, out var entry) && written.ValueKind == JsonValueKind.Object) RefuseWithinEntries(written, entry, writtenByItsOwn, path);
    }

    private static void RefuseWithinMembers(JsonElement written, JsonTypeInfo declared, string path)
    {
        foreach (var property in declared.Properties)
        {
            if (!written.TryGetProperty(property.Name, out var held)) continue;
            var writtenByItsOwn = property.NumberHandling is not null || declared.NumberHandling is not null || property.CustomConverter is not null;
            RefuseWithin(held, declared.Options.GetTypeInfo(property.PropertyType), writtenByItsOwn, path + "." + property.Name);
        }
    }

    private static void RefuseWithinItems(JsonElement written, JsonTypeInfo item, bool writtenByItsOwn, string path)
    {
        for (var index = 0; index < written.GetArrayLength(); index++)
            RefuseWithin(written[index], item, writtenByItsOwn, path + "[" + index.ToString(CultureInfo.InvariantCulture) + "]");
    }

    private static void RefuseWithinEntries(JsonElement written, JsonTypeInfo entry, bool writtenByItsOwn, string path)
    {
        foreach (var held in written.EnumerateObject())
            RefuseWithin(held.Value, entry, writtenByItsOwn, path + "[\"" + held.Name + "\"]");
    }

    private static void RefuseANumber(JsonElement written, JsonTypeInfo declared, bool writtenByItsOwn, string path)
    {
        var reason = written.ValueKind switch
        {
            JsonValueKind.Number => WhyJavaScriptReadsAnother(written, declared),
            JsonValueKind.String when !writtenByItsOwn && declared is JsonTypeInfo<double> or JsonTypeInfo<double?> or JsonTypeInfo<float> or JsonTypeInfo<float?> => NoJsonNumber,
            _ => string.Empty,
        };
        if (reason.Length == 0) return;
        throw Refused(path, written.ValueKind == JsonValueKind.String ? written.GetString() : written.GetRawText(), reason);
    }

    private static string WhyJavaScriptReadsAnother(JsonElement written, JsonTypeInfo declared) => declared switch
    {
        JsonTypeInfo<decimal> or JsonTypeInfo<decimal?> => WhyJavaScriptReadsAnother(written.GetDecimal()),
        JsonTypeInfo<long> or JsonTypeInfo<long?> => WhyJavaScriptReadsAnother(written.GetInt64()),
        JsonTypeInfo<ulong> or JsonTypeInfo<ulong?> => WhyJavaScriptReadsAnother(written.GetUInt64()),
        _ => WhyAWideNumber(written, declared),
    };

    private static bool TakesItsTypeFromItsValue(JsonTypeInfo declared)
        => declared is JsonTypeInfo<object> or JsonTypeInfo<JsonElement> or JsonTypeInfo<JsonElement?> or JsonTypeInfo<JsonDocument>
            or JsonTypeInfo<JsonNode> or JsonTypeInfo<JsonValue> or JsonTypeInfo<JsonObject> or JsonTypeInfo<JsonArray>;

    private static void RefuseByItsText(JsonElement written, string path, Func<string, string, string, InvalidOperationException> refused)
    {
        if (written.ValueKind == JsonValueKind.Number)
        {
            var reason = WhyItsTextReadsAnother(written.GetRawText());
            if (reason.Length != 0) throw refused(path, written.GetRawText(), reason);
        }

        if (written.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < written.GetArrayLength(); index++)
                RefuseByItsText(written[index], path + "[" + index.ToString(CultureInfo.InvariantCulture) + "]", refused);
        }

        if (written.ValueKind == JsonValueKind.Object)
        {
            foreach (var held in written.EnumerateObject()) RefuseByItsText(held.Value, path + "[\"" + held.Name + "\"]", refused);
        }
    }

    private static string WhyItsTextReadsAnother(string text)
    {
        var exponentAt = text.IndexOfAny(['e', 'E']);
        var mantissa = exponentAt < 0 ? text : text.Substring(0, exponentAt);
        var pointAt = mantissa.IndexOf('.');
        var significant = mantissa.TrimStart('-').Replace(".", string.Empty).TrimStart('0');
        var digits = significant.TrimEnd('0');
        if (digits.Length == 0) return string.Empty;
        var exponent = exponentAt < 0 ? 0L : PowerOf(text.Substring(exponentAt + 1));
        var scale = exponent - (pointAt < 0 ? 0 : mantissa.Length - pointAt - 1) + (significant.Length - digits.Length);
        if (scale < 0) return digits.Length > DigitsEveryDoubleCarriesBack ? PastTheDigits : string.Empty;
        var wholeDigits = digits.Length + scale;
        if (wholeDigits != LastWholeNumberText.Length) return wholeDigits > LastWholeNumberText.Length ? PastTheWholeNumbers : string.Empty;
        return string.CompareOrdinal(digits.PadRight(LastWholeNumberText.Length, '0'), LastWholeNumberText) > 0 ? PastTheWholeNumbers : string.Empty;
    }

    private static long PowerOf(string written)
    {
        if (long.TryParse(written, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var power)) return power;
        return written.StartsWith("-", StringComparison.Ordinal) ? long.MinValue / 2 : long.MaxValue / 2;
    }

    private static InvalidOperationException RefusedBesideASource(string value, string reason)
        => new($"A value the view writes beside one read from the page holds a JavaScript number, and {value} is {reason}, which JavaScript reads as another value; write a finite number of at most 15 significant digits.");

    private static InvalidOperationException Refused(string member, string? value, string reason)
        => new($"'{member}' holds a JavaScript number, and {value} is {reason}, which JavaScript reads as another value; write a finite number of at most 15 significant digits.");

    private static JsonSerializerOptions NamingNonFinite(JsonSerializerOptions live) => new(live) { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };

    private static string WhyJavaScriptReadsAnother<TValue>(TValue value)
        => value switch
        {
            double number when double.IsNaN(number) || double.IsInfinity(number) => NoJsonNumber,
            float number when float.IsNaN(number) || float.IsInfinity(number) => NoJsonNumber,
            decimal number when IsWhole(number) => number is < -LastWholeNumberJavaScriptHolds or > LastWholeNumberJavaScriptHolds ? PastTheWholeNumbers : string.Empty,
            decimal number when SignificantDigits(number) > DigitsEveryDoubleCarriesBack => PastTheDigits,
            long number when number is < -LastWholeNumberJavaScriptHolds or > LastWholeNumberJavaScriptHolds => PastTheWholeNumbers,
            ulong number when number > LastWholeNumberJavaScriptHolds => PastTheWholeNumbers,
            _ => WhyAWideValue(value),
        };

    private static Expression Live<TValue>(TValue value, AppJson json)
    {
        var literal = Of(value, json);
        return LiveShapes.Converts(json.LiveForm.GetTypeInfo(typeof(TValue)), out var shape) ? new AsExpression(literal, shape) : literal;
    }

    private static string WhyAWideNumber(JsonElement written, JsonTypeInfo declared)
    {
        var reason = string.Empty;
        WhyAWideNumberReadsAnother(written, declared, ref reason);
        return reason;
    }

    private static string WhyAWideValue(object? value)
    {
        var reason = string.Empty;
        WhyAWideValueReadsAnother(value, ref reason);
        return reason;
    }

    static partial void WhyAWideNumberReadsAnother(JsonElement written, JsonTypeInfo declared, ref string reason);

    static partial void WhyAWideValueReadsAnother(object? value, ref string reason);

    private static bool IsWhole(decimal number) => decimal.Truncate(number) == number;

    private static int SignificantDigits(decimal number)
        => number.ToString(CultureInfo.InvariantCulture).Replace(".", "").TrimStart('-', '0').TrimEnd('0').Length;
}
