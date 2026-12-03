#if NET48
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Renders a promise-backed work helper inside a toast region.</summary>
public static class NativeWebToastWorkRender
{
    /// <summary>Registers a helper for pending work in the containing UI SDK toast region.</summary>
    public static Rendered<NativeWebToastWork, TModel> NativeWebToastWork<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebToastWork>(id, FieldMarkup.Html($"<alis-native-web-toast-work id=\"{TextMarkup.Encode(id)}\" hidden></alis-native-web-toast-work>"));
}
#endif
