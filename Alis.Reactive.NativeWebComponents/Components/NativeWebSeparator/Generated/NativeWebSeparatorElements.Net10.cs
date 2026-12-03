#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-separator.</summary>
public sealed partial class NativeWebSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the separator entry.</summary>
public static class NativeWebSeparatorElements
{
    /// <summary>Builds a ui-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSeparatorMarkup> configure)
    {
        var element = new NativeWebSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSeparator, TModel> NativeWebSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSeparatorMarkup> configure)
    {
        var element = new NativeWebSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
