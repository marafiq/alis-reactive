#if NET10_0_OR_GREATER
using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Alis.Reactive.ValuesAndSources;

internal static partial class Literals
{
    static partial void WhyAWideNumberReadsAnother(JsonElement written, JsonTypeInfo declared, ref string reason)
    {
        if (declared is JsonTypeInfo<Int128> or JsonTypeInfo<Int128?>)
            WhyAWideValueReadsAnother(Int128.Parse(written.GetRawText(), NumberStyles.Integer, CultureInfo.InvariantCulture), ref reason);
        if (declared is JsonTypeInfo<UInt128> or JsonTypeInfo<UInt128?>)
            WhyAWideValueReadsAnother(UInt128.Parse(written.GetRawText(), NumberStyles.Integer, CultureInfo.InvariantCulture), ref reason);
    }

    static partial void WhyAWideValueReadsAnother(object? value, ref string reason)
    {
        var past = value switch
        {
            Int128 number => number < -LastWholeNumberJavaScriptHolds || number > LastWholeNumberJavaScriptHolds,
            UInt128 number => number > (UInt128)LastWholeNumberJavaScriptHolds,
            _ => false,
        };
        if (past) reason = PastTheWholeNumbers;
    }
}
#endif
