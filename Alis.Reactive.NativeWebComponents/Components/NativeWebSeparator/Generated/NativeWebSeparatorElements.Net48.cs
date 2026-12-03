#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-separator.</summary>
public sealed partial class NativeWebSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSeparatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the separator entry.</summary>
public static class NativeWebSeparatorElements
{
    /// <summary>Builds a ui-separator for composition inside another element.</summary>
    public static IHtmlString NativeWebSeparator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSeparatorMarkup> configure)
    {
        var element = new NativeWebSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSeparator, TModel> NativeWebSeparator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSeparatorMarkup> configure)
    {
        var element = new NativeWebSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
