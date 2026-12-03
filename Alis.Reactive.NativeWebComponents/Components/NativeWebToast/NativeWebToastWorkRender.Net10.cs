#if NET10_0_OR_GREATER
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Renders a promise-backed work helper inside a toast region.</summary>
public static class NativeWebToastWorkRender
{
    /// <summary>Registers a helper for pending work in the containing UI SDK toast region.</summary>
    public static Rendered<NativeWebToastWork, TModel> NativeWebToastWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebToastWork>(id, FieldMarkup.Html($"<alis-native-web-toast-work id=\"{TextMarkup.Encode(id)}\" hidden></alis-native-web-toast-work>"));
}
#endif
