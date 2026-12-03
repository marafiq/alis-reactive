#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-tabs.</summary>
public sealed partial class NativeWebTabsMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTabsMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tabs-indicator.</summary>
public sealed partial class NativeWebTabsIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTabsIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tabs-list.</summary>
public sealed partial class NativeWebTabsListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTabsListMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tabs-panel.</summary>
public sealed partial class NativeWebTabsPanelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTabsPanelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tabs-tab.</summary>
public sealed partial class NativeWebTabsTabMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTabsTabMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebTabsTabMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebTabsTabMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebTabsTabMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tabs-tab-icon.</summary>
public sealed partial class NativeWebTabsTabIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTabsTabIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the tabs entry.</summary>
public static class NativeWebTabsElements
{
    /// <summary>Builds a ui-tabs for composition inside another element.</summary>
    public static IHtmlContent NativeWebTabs<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTabsMarkup> configure)
    {
        var element = new NativeWebTabsMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tabs and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTabs, TModel> NativeWebTabs<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTabsMarkup> configure)
    {
        var element = new NativeWebTabsMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTabs>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tabs-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebTabsIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTabsIndicatorMarkup> configure)
    {
        var element = new NativeWebTabsIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tabs-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTabsIndicator, TModel> NativeWebTabsIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTabsIndicatorMarkup> configure)
    {
        var element = new NativeWebTabsIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTabsIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tabs-list for composition inside another element.</summary>
    public static IHtmlContent NativeWebTabsList<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTabsListMarkup> configure)
    {
        var element = new NativeWebTabsListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tabs-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTabsList, TModel> NativeWebTabsList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTabsListMarkup> configure)
    {
        var element = new NativeWebTabsListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTabsList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tabs-panel for composition inside another element.</summary>
    public static IHtmlContent NativeWebTabsPanel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTabsPanelMarkup> configure)
    {
        var element = new NativeWebTabsPanelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tabs-panel and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTabsPanel, TModel> NativeWebTabsPanel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTabsPanelMarkup> configure)
    {
        var element = new NativeWebTabsPanelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTabsPanel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tabs-tab for composition inside another element.</summary>
    public static IHtmlContent NativeWebTabsTab<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTabsTabMarkup> configure)
    {
        var element = new NativeWebTabsTabMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tabs-tab and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTabsTab, TModel> NativeWebTabsTab<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTabsTabMarkup> configure)
    {
        var element = new NativeWebTabsTabMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTabsTab>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tabs-tab-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebTabsTabIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTabsTabIconMarkup> configure)
    {
        var element = new NativeWebTabsTabIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tabs-tab-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTabsTabIcon, TModel> NativeWebTabsTabIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTabsTabIconMarkup> configure)
    {
        var element = new NativeWebTabsTabIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTabsTabIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
