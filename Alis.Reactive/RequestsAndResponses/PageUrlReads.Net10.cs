#if NET10_0_OR_GREATER
using System;

namespace Alis.Reactive.RequestsAndResponses;

internal static partial class PageUrlReads
{
    private static partial (Type Type, string Name)[] HostsTypesTheBrowserDoesNotParse() => [(typeof(DateOnly), "DateOnly")];
}
#endif
