using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.Schema;
using Alis.Reactive.TypeKnowledge;

namespace Alis.Reactive.PathsAndWire;

internal static partial class ConversionShapes
{
    private const long LastWholeNumberJavaScriptHolds = 9007199254740991L;
    private static readonly string DoublesLeast = RoundTripped(double.MinValue);
    private static readonly string DoublesMost = RoundTripped(double.MaxValue);

    internal static StringShape TextOf(JsonTypeInfo source, CultureInfo culture)
    {
        if (source.IsList(out var item)) return TextOf(item, culture);
        var zero = source switch
        {
            JsonTypeInfo<double> or JsonTypeInfo<double?> => (-0d).ToString(culture),
            JsonTypeInfo<float> or JsonTypeInfo<float?> => (-0f).ToString(culture),
            JsonTypeInfo<decimal> or JsonTypeInfo<decimal?> => new decimal(0, 0, 0, true, 0).ToString(culture),
            _ => WholeZero(culture),
        };
        return new StringShape(DateOf(source), zero);
    }

    internal static StringShape TextOfAnObject(CultureInfo culture) => new(DateMeaning.None, WholeZero(culture));

    private static string WholeZero(CultureInfo culture) => 0.ToString(culture);

    private static DateMeaning DateOf(JsonTypeInfo source)
    {
        if (source.IsList(out var item)) return DateOf(item);
        return source switch
        {
            JsonTypeInfo<DateTime> or JsonTypeInfo<DateTime?> => DateMeaning.Date,
            JsonTypeInfo<DateTimeOffset> or JsonTypeInfo<DateTimeOffset?> => DateMeaning.Instant,
            _ => DateMeaning.None,
        };
    }

    internal static FieldNothing NothingOf(JsonTypeInfo member)
    {
        if (member.IsList(out _)) return FieldNothing.Omit;
        try
        {
            return JsonSerializer.Deserialize("null", member) is null ? FieldNothing.Null : FieldNothing.Omit;
        }
        catch (JsonException)
        {
            return FieldNothing.Omit;
        }
    }

    internal static NumberShape Number(NumberOf of, NumberCulture text, JsonTypeInfo member) => Number(of, text, member, NumberBinder.None);

    internal static NumberShape BoundNumber(NumberOf of, NumberCulture text, JsonTypeInfo member) => Number(of, text, member, BinderOf(member));

    internal static NumberShape Number(NumberOf of, NumberCulture text, NumberOverflow overflow) => new(of, text, overflow, DoublesLeast, DoublesMost, NumberPrecision.Double, NumberBinder.None);

    internal static bool HeldToTheWholeNumbersJavaScriptHolds(JsonTypeInfo member)
        => member is JsonTypeInfo<long> or JsonTypeInfo<long?> or JsonTypeInfo<ulong> or JsonTypeInfo<ulong?> || IsAHostsWideInteger(member) || IsAHostsWideNatural(member);

    private static NumberShape Number(NumberOf of, NumberCulture text, JsonTypeInfo member, NumberBinder binder)
    {
        var (least, most) = RangeOf(member);
        return new(of, text, OverflowOf(member), least, most, PrecisionOf(member), binder);
    }

    private static NumberBinder BinderOf(JsonTypeInfo member) => member switch
    {
        JsonTypeInfo<sbyte> or JsonTypeInfo<sbyte?> => NumberBinder.Int8,
        JsonTypeInfo<byte> or JsonTypeInfo<byte?> => NumberBinder.UInt8,
        JsonTypeInfo<short> or JsonTypeInfo<short?> => NumberBinder.Int16,
        JsonTypeInfo<ushort> or JsonTypeInfo<ushort?> => NumberBinder.UInt16,
        JsonTypeInfo<int> or JsonTypeInfo<int?> => NumberBinder.Int32,
        JsonTypeInfo<uint> or JsonTypeInfo<uint?> => NumberBinder.UInt32,
        JsonTypeInfo<long> or JsonTypeInfo<long?> => NumberBinder.Int64,
        JsonTypeInfo<ulong> or JsonTypeInfo<ulong?> => NumberBinder.UInt64,
        _ => HostsBinder(member),
    };

    private static (string Least, string Most) RangeOf(JsonTypeInfo member) => member switch
    {
        JsonTypeInfo<byte> or JsonTypeInfo<byte?> => Range(byte.MinValue, byte.MaxValue),
        JsonTypeInfo<sbyte> or JsonTypeInfo<sbyte?> => Range(sbyte.MinValue, sbyte.MaxValue),
        JsonTypeInfo<short> or JsonTypeInfo<short?> => Range(short.MinValue, short.MaxValue),
        JsonTypeInfo<ushort> or JsonTypeInfo<ushort?> => Range(ushort.MinValue, ushort.MaxValue),
        JsonTypeInfo<int> or JsonTypeInfo<int?> => Range(int.MinValue, int.MaxValue),
        JsonTypeInfo<uint> or JsonTypeInfo<uint?> => Range(uint.MinValue, uint.MaxValue),
        JsonTypeInfo<long> or JsonTypeInfo<long?> => Range(-LastWholeNumberJavaScriptHolds, LastWholeNumberJavaScriptHolds),
        JsonTypeInfo<ulong> or JsonTypeInfo<ulong?> => Range(0UL, (ulong)LastWholeNumberJavaScriptHolds),
        _ when IsAHostsWideInteger(member) => Range(-LastWholeNumberJavaScriptHolds, LastWholeNumberJavaScriptHolds),
        _ when IsAHostsWideNatural(member) => Range(0UL, (ulong)LastWholeNumberJavaScriptHolds),
        _ => (DoublesLeast, DoublesMost),
    };

    private static (string Least, string Most) Range<T>(T least, T most)
        where T : IFormattable
        => (least.ToString(null, CultureInfo.InvariantCulture), most.ToString(null, CultureInfo.InvariantCulture));

    private static string RoundTripped(double number) => number.ToString("R", CultureInfo.InvariantCulture).Replace("E+", "E");

    private static NumberOverflow OverflowOf(JsonTypeInfo member)
    {
        var accepts = member switch
        {
            JsonTypeInfo<double> or JsonTypeInfo<double?> => double.TryParse("1e400", NumberStyles.Float, CultureInfo.InvariantCulture, out _),
            JsonTypeInfo<float> or JsonTypeInfo<float?> => float.TryParse("1e400", NumberStyles.Float, CultureInfo.InvariantCulture, out _),
            _ => HostsFractionBindsPastItsRange(member),
        };
        return accepts ? NumberOverflow.Infinity : NumberOverflow.Nothing;
    }

    private static NumberPrecision PrecisionOf(JsonTypeInfo member) => member switch
    {
        JsonTypeInfo<float> or JsonTypeInfo<float?> => NumberPrecision.Single,
        _ => HostsPrecision(member),
    };

    private static partial bool HostsFractionBindsPastItsRange(JsonTypeInfo member);

    private static partial NumberPrecision HostsPrecision(JsonTypeInfo member);

    private static partial NumberBinder HostsBinder(JsonTypeInfo member);

    private static partial bool IsAHostsWideInteger(JsonTypeInfo member);

    private static partial bool IsAHostsWideNatural(JsonTypeInfo member);
}
