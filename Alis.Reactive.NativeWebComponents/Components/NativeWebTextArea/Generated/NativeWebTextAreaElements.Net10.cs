#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-textarea.</summary>
public sealed partial class NativeWebTextAreaMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTextAreaMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the textarea entry.</summary>
public static class NativeWebTextAreaElements
{
    /// <summary>Builds a ui-textarea for composition inside another element.</summary>
    public static IHtmlContent NativeWebTextArea<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTextAreaMarkup> configure)
    {
        var element = new NativeWebTextAreaMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-textarea and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTextArea, TModel> NativeWebTextArea<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTextAreaMarkup> configure)
    {
        var element = new NativeWebTextAreaMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTextArea>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
