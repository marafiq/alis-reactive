#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-menubar.</summary>
public sealed partial class NativeWebMenubarMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenubarMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the menubar entry.</summary>
public static class NativeWebMenubarElements
{
    /// <summary>Builds a ui-menubar for composition inside another element.</summary>
    public static IHtmlString NativeWebMenubar<TModel>(this HtmlHelper<TModel> html, Action<NativeWebMenubarMarkup> configure)
    {
        var element = new NativeWebMenubarMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menubar and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenubar, TModel> NativeWebMenubar<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenubarMarkup> configure)
    {
        var element = new NativeWebMenubarMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenubar>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
