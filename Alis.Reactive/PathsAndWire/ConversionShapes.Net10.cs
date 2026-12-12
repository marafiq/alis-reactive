#if NET10_0_OR_GREATER
using System;
using System.Globalization;
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.Schema;

namespace Alis.Reactive.PathsAndWire;

internal static partial class ConversionShapes
{
    private static partial bool HostsFractionBindsPastItsRange(JsonTypeInfo member)
        => IsAHalf(member) && Half.TryParse("1e400", NumberStyles.Float, CultureInfo.InvariantCulture, out _);

    private static partial NumberPrecision HostsPrecision(JsonTypeInfo member) => IsAHalf(member) ? NumberPrecision.Half : NumberPrecision.Double;

    private static partial NumberBinder HostsBinder(JsonTypeInfo member) => member switch
    {
        _ when IsAHostsWideInteger(member) => NumberBinder.Int128,
        _ when IsAHostsWideNatural(member) => NumberBinder.UInt128,
        _ when IsAHalf(member) => NumberBinder.Half,
        _ => NumberBinder.FloatingPoint,
    };

    private static partial bool IsAHostsWideInteger(JsonTypeInfo member) => member is JsonTypeInfo<Int128> or JsonTypeInfo<Int128?>;

    private static partial bool IsAHostsWideNatural(JsonTypeInfo member) => member is JsonTypeInfo<UInt128> or JsonTypeInfo<UInt128?>;

    private static bool IsAHalf(JsonTypeInfo member) => member is JsonTypeInfo<Half> or JsonTypeInfo<Half?>;
}
#endif
