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

    private static bool IsAHalf(JsonTypeInfo member) => member is JsonTypeInfo<Half> or JsonTypeInfo<Half?>;
}
#endif
