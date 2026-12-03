#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-navigation-menu.</summary>
public sealed partial class NativeWebNavigationMenuMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-navigation-menu-content.</summary>
public sealed partial class NativeWebNavigationMenuContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-navigation-menu-indicator.</summary>
public sealed partial class NativeWebNavigationMenuIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-navigation-menu-item.</summary>
public sealed partial class NativeWebNavigationMenuItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-navigation-menu-link.</summary>
public sealed partial class NativeWebNavigationMenuLinkMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuLinkMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebNavigationMenuLinkMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-navigation-menu-link-icon.</summary>
public sealed partial class NativeWebNavigationMenuLinkIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuLinkIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-navigation-menu-list.</summary>
public sealed partial class NativeWebNavigationMenuListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuListMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-navigation-menu-trigger.</summary>
public sealed partial class NativeWebNavigationMenuTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebNavigationMenuTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebNavigationMenuTriggerMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-navigation-menu-viewport.</summary>
public sealed partial class NativeWebNavigationMenuViewportMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebNavigationMenuViewportMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the navigation-menu entry.</summary>
public static class NativeWebNavigationMenuElements
{
    /// <summary>Builds a ui-navigation-menu for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenu<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuMarkup> configure)
    {
        var element = new NativeWebNavigationMenuMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenu, TModel> NativeWebNavigationMenu<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuMarkup> configure)
    {
        var element = new NativeWebNavigationMenuMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenu>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-navigation-menu-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenuContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuContentMarkup> configure)
    {
        var element = new NativeWebNavigationMenuContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenuContent, TModel> NativeWebNavigationMenuContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuContentMarkup> configure)
    {
        var element = new NativeWebNavigationMenuContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenuContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-navigation-menu-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenuIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuIndicatorMarkup> configure)
    {
        var element = new NativeWebNavigationMenuIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenuIndicator, TModel> NativeWebNavigationMenuIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuIndicatorMarkup> configure)
    {
        var element = new NativeWebNavigationMenuIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenuIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-navigation-menu-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenuItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuItemMarkup> configure)
    {
        var element = new NativeWebNavigationMenuItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenuItem, TModel> NativeWebNavigationMenuItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuItemMarkup> configure)
    {
        var element = new NativeWebNavigationMenuItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenuItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-navigation-menu-link for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenuLink<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuLinkMarkup> configure)
    {
        var element = new NativeWebNavigationMenuLinkMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu-link and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenuLink, TModel> NativeWebNavigationMenuLink<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuLinkMarkup> configure)
    {
        var element = new NativeWebNavigationMenuLinkMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenuLink>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-navigation-menu-link-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenuLinkIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuLinkIconMarkup> configure)
    {
        var element = new NativeWebNavigationMenuLinkIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu-link-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenuLinkIcon, TModel> NativeWebNavigationMenuLinkIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuLinkIconMarkup> configure)
    {
        var element = new NativeWebNavigationMenuLinkIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenuLinkIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-navigation-menu-list for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenuList<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuListMarkup> configure)
    {
        var element = new NativeWebNavigationMenuListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenuList, TModel> NativeWebNavigationMenuList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuListMarkup> configure)
    {
        var element = new NativeWebNavigationMenuListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenuList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-navigation-menu-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenuTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuTriggerMarkup> configure)
    {
        var element = new NativeWebNavigationMenuTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenuTrigger, TModel> NativeWebNavigationMenuTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuTriggerMarkup> configure)
    {
        var element = new NativeWebNavigationMenuTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenuTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-navigation-menu-viewport for composition inside another element.</summary>
    public static IHtmlContent NativeWebNavigationMenuViewport<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebNavigationMenuViewportMarkup> configure)
    {
        var element = new NativeWebNavigationMenuViewportMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-navigation-menu-viewport and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebNavigationMenuViewport, TModel> NativeWebNavigationMenuViewport<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebNavigationMenuViewportMarkup> configure)
    {
        var element = new NativeWebNavigationMenuViewportMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebNavigationMenuViewport>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
