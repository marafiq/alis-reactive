#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-label.</summary>
public sealed partial class NativeWebLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebLabelMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the label entry.</summary>
public static class NativeWebLabelElements
{
    /// <summary>Builds a ui-label for composition inside another element.</summary>
    public static IHtmlString NativeWebLabel<TModel>(this HtmlHelper<TModel> html, Action<NativeWebLabelMarkup> configure)
    {
        var element = new NativeWebLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebLabel, TModel> NativeWebLabel<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebLabelMarkup> configure)
    {
        var element = new NativeWebLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
