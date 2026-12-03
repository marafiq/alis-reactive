using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>A selectable key and its display text.</summary>
public sealed record NativeWebSelectOption(string Value, string Label);

/// <summary>The next page of options and whether another page is available.</summary>
public sealed record NativeWebSelectPage(NativeWebSelectOption[] Items, bool HasMore);

internal sealed class NativeWebOptionWindow : Component
{
    public override ComponentVendor Vendor => ComponentVendor.Native;
    public Event<PageDemand> PageDemand => Event<PageDemand>("pagedemand");
    public void Accept(Arg<NativeWebSelectPage> page) => Method([page]);
    public void Failed() => Method();
}

internal sealed class PageDemand : JsObject
{
    public PageLocation Detail => LiveObject<PageLocation>();
}

internal sealed class PageLocation : JsObject
{
    public ReadOnly<string> Query => ReadOnly<string>();
    public ReadOnly<int> Offset => ReadOnly<int>();
}
