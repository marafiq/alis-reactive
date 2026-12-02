#if NET10_0_OR_GREATER
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using static Alis.Reactive.NativeWebComponents.Components.TextMarkup;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The Razor helpers for a UI SDK toggle.</summary>
public static class NativeWebToggleRender
{
    /// <summary>Renders a toggle button with its visible text.</summary>
    public static Rendered<NativeWebToggle, TModel> NativeWebToggle<TModel>(this IHtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, string id, string label)
        => plan.Render<NativeWebToggle>(id, FieldMarkup.Html($"<ui-toggle id=\"{Encode(id)}\"><button type=\"button\">{Encode(label)}</button></ui-toggle>"));
}
#endif
