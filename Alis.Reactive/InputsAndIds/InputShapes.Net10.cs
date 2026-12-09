#if NET10_0_OR_GREATER
using System;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Http;

namespace Alis.Reactive.InputsAndIds;

internal static partial class InputShapes
{
    private static partial bool IsAHostsFile(JsonTypeInfo member) => member is JsonTypeInfo<IFormFile>;

    private static partial Type[] HostsFractions() => [typeof(Half), typeof(Half?)];

    private static partial Type[] HostsIntegers() => [typeof(Int128), typeof(UInt128), typeof(Int128?), typeof(UInt128?)];
}
#endif
