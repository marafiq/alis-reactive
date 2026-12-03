#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-toggle.</summary>
public sealed partial class NativeWebToggleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToggleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebToggleMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebToggleMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebToggleMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toggle-group.</summary>
public sealed partial class NativeWebToggleGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToggleGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toggle-icon.</summary>
public sealed partial class NativeWebToggleIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToggleIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the toggle entry.</summary>
public static class NativeWebToggleElements
{
    /// <summary>Builds a ui-toggle for composition inside another element.</summary>
    public static IHtmlContent NativeWebToggle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToggleMarkup> configure)
    {
        var element = new NativeWebToggleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toggle and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToggle, TModel> NativeWebToggle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToggleMarkup> configure)
    {
        var element = new NativeWebToggleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToggle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toggle-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebToggleGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToggleGroupMarkup> configure)
    {
        var element = new NativeWebToggleGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toggle-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToggleGroup, TModel> NativeWebToggleGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToggleGroupMarkup> configure)
    {
        var element = new NativeWebToggleGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToggleGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toggle-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebToggleIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToggleIconMarkup> configure)
    {
        var element = new NativeWebToggleIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toggle-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToggleIcon, TModel> NativeWebToggleIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToggleIconMarkup> configure)
    {
        var element = new NativeWebToggleIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToggleIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
