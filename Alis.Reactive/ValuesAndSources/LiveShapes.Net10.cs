#if NET10_0_OR_GREATER
using System;

namespace Alis.Reactive.ValuesAndSources;

internal static partial class LiveShapes
{
    private static partial Type[] HostsIntegers() => [typeof(Int128), typeof(UInt128)];

    private static partial Type[] HostsFractions() => [typeof(Half)];

    private static partial Type[] HostsNullableIntegers() => [typeof(Int128?), typeof(UInt128?)];

    private static partial Type[] HostsNullableFractions() => [typeof(Half?)];
}
#endif
