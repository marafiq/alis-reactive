#if NET48
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.Schema;

namespace Alis.Reactive.PathsAndWire;

internal static partial class ConversionShapes
{
    private static partial bool HostsFractionBindsPastItsRange(JsonTypeInfo member) => false;

    private static partial NumberPrecision HostsPrecision(JsonTypeInfo member) => NumberPrecision.Double;

    private static partial NumberBinder HostsBinder(JsonTypeInfo member) => member is JsonTypeInfo<decimal> or JsonTypeInfo<decimal?> ? NumberBinder.Decimal : NumberBinder.Double;

    private static partial bool IsAHostsWideInteger(JsonTypeInfo member) => false;

    private static partial bool IsAHostsWideNatural(JsonTypeInfo member) => false;
}
#endif
