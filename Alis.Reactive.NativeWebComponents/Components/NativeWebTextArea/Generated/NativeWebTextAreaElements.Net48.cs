#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-textarea.</summary>
public sealed partial class NativeWebTextAreaMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTextAreaMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the textarea entry.</summary>
public static class NativeWebTextAreaElements
{
    /// <summary>Builds a ui-textarea for composition inside another element.</summary>
    public static IHtmlString NativeWebTextArea<TModel>(this HtmlHelper<TModel> html, Action<NativeWebTextAreaMarkup> configure)
    {
        var element = new NativeWebTextAreaMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-textarea and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTextArea, TModel> NativeWebTextArea<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTextAreaMarkup> configure)
    {
        var element = new NativeWebTextAreaMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTextArea>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
