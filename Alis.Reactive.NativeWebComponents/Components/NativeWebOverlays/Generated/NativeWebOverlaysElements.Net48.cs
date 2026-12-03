#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-overlay-host.</summary>
public sealed partial class NativeWebOverlayHostMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebOverlayHostMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the overlays entry.</summary>
public static class NativeWebOverlaysElements
{
    /// <summary>Builds a ui-overlay-host for composition inside another element.</summary>
    public static IHtmlString NativeWebOverlayHost<TModel>(this HtmlHelper<TModel> html, Action<NativeWebOverlayHostMarkup> configure)
    {
        var element = new NativeWebOverlayHostMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-overlay-host and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebOverlayHost, TModel> NativeWebOverlayHost<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebOverlayHostMarkup> configure)
    {
        var element = new NativeWebOverlayHostMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebOverlayHost>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a typed callback for ui-overlay-host.</summary>
    public static Rendered<NativeWebOverlayHost.OverlaysSubscribeListener, TModel> NativeWebOverlayHostOverlaysSubscribeListener<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebOverlayHost.OverlaysSubscribeListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));
}
#endif
