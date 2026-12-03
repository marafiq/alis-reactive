#if NET10_0_OR_GREATER
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using static Alis.Reactive.NativeWebComponents.Components.TextMarkup;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The Razor helpers for a UI SDK switch.</summary>
public static class NativeWebSwitchRender
{
    /// <summary>Renders a switch with an accessible name.</summary>
    public static Rendered<NativeWebSwitch, TModel> NativeWebSwitch<TModel>(this IHtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, string id, string label)
        => plan.Render<NativeWebSwitch>(id, FieldMarkup.Html($"<ui-switch id=\"{Encode(id)}\" aria-label=\"{Encode(label)}\"><ui-switch-thumb></ui-switch-thumb></ui-switch>"));
}
#endif
