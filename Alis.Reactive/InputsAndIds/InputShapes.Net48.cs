#if NET48
using System;
using System.Text.Json.Serialization.Metadata;
using System.Web;

namespace Alis.Reactive.InputsAndIds;

internal static partial class InputShapes
{
    private static partial bool IsAHostsFile(JsonTypeInfo member) => member is JsonTypeInfo<HttpPostedFileBase>;

    private static partial Type[] HostsFractions() => [];

    private static partial Type[] HostsIntegers() => [];
}
#endif
