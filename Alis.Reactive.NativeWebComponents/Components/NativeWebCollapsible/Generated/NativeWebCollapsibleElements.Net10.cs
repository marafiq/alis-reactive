#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-collapsible.</summary>
public sealed partial class NativeWebCollapsibleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCollapsibleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-collapsible-panel.</summary>
public sealed partial class NativeWebCollapsiblePanelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCollapsiblePanelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-collapsible-trigger.</summary>
public sealed partial class NativeWebCollapsibleTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCollapsibleTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebCollapsibleTriggerMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCollapsibleTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCollapsibleTriggerMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the collapsible entry.</summary>
public static class NativeWebCollapsibleElements
{
    /// <summary>Builds a ui-collapsible for composition inside another element.</summary>
    public static IHtmlContent NativeWebCollapsible<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCollapsibleMarkup> configure)
    {
        var element = new NativeWebCollapsibleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-collapsible and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCollapsible, TModel> NativeWebCollapsible<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCollapsibleMarkup> configure)
    {
        var element = new NativeWebCollapsibleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCollapsible>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-collapsible-panel for composition inside another element.</summary>
    public static IHtmlContent NativeWebCollapsiblePanel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCollapsiblePanelMarkup> configure)
    {
        var element = new NativeWebCollapsiblePanelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-collapsible-panel and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCollapsiblePanel, TModel> NativeWebCollapsiblePanel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCollapsiblePanelMarkup> configure)
    {
        var element = new NativeWebCollapsiblePanelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCollapsiblePanel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-collapsible-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebCollapsibleTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCollapsibleTriggerMarkup> configure)
    {
        var element = new NativeWebCollapsibleTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-collapsible-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCollapsibleTrigger, TModel> NativeWebCollapsibleTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCollapsibleTriggerMarkup> configure)
    {
        var element = new NativeWebCollapsibleTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCollapsibleTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
