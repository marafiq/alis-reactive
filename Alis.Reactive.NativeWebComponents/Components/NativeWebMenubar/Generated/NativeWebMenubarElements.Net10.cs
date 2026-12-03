#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-menubar.</summary>
public sealed partial class NativeWebMenubarMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenubarMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the menubar entry.</summary>
public static class NativeWebMenubarElements
{
    /// <summary>Builds a ui-menubar for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenubar<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenubarMarkup> configure)
    {
        var element = new NativeWebMenubarMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menubar and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenubar, TModel> NativeWebMenubar<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenubarMarkup> configure)
    {
        var element = new NativeWebMenubarMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenubar>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
