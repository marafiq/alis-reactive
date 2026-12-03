#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-label.</summary>
public sealed partial class NativeWebLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the label entry.</summary>
public static class NativeWebLabelElements
{
    /// <summary>Builds a ui-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebLabelMarkup> configure)
    {
        var element = new NativeWebLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebLabel, TModel> NativeWebLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebLabelMarkup> configure)
    {
        var element = new NativeWebLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
