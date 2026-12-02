#if NET48
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;
using static Alis.Reactive.NativeWebComponents.Components.TextMarkup;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The Razor helpers for a UI SDK toggle.</summary>
public static class NativeWebToggleRender
{
    /// <summary>Renders a toggle button with its visible text.</summary>
    public static Rendered<NativeWebToggle, TModel> NativeWebToggle<TModel>(this HtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, string id, string label)
        => plan.Render<NativeWebToggle>(id, FieldMarkup.Html($"<ui-toggle id=\"{Encode(id)}\"><button type=\"button\">{Encode(label)}</button></ui-toggle>"));
}
#endif
