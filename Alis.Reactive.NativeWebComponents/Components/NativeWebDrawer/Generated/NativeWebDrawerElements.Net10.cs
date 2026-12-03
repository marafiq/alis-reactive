#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-drawer.</summary>
public sealed partial class NativeWebDrawerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-backdrop.</summary>
public sealed partial class NativeWebDrawerBackdropMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerBackdropMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-close.</summary>
public sealed partial class NativeWebDrawerCloseMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerCloseMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebDrawerCloseMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDrawerCloseMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDrawerCloseMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-content.</summary>
public sealed partial class NativeWebDrawerContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-description.</summary>
public sealed partial class NativeWebDrawerDescriptionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerDescriptionMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-handle.</summary>
public sealed partial class NativeWebDrawerHandleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerHandleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebDrawerHandleMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDrawerHandleMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDrawerHandleMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-outlet.</summary>
public sealed partial class NativeWebDrawerOutletMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerOutletMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-shortcut.</summary>
public sealed partial class NativeWebDrawerShortcutMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerShortcutMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-title.</summary>
public sealed partial class NativeWebDrawerTitleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerTitleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-trigger.</summary>
public sealed partial class NativeWebDrawerTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebDrawerTriggerMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDrawerTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDrawerTriggerMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-drawer-viewport.</summary>
public sealed partial class NativeWebDrawerViewportMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDrawerViewportMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the drawer entry.</summary>
public static class NativeWebDrawerElements
{
    /// <summary>Builds a ui-drawer for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawer<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerMarkup> configure)
    {
        var element = new NativeWebDrawerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawer, TModel> NativeWebDrawer<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerMarkup> configure)
    {
        var element = new NativeWebDrawerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawer>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-backdrop for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerBackdrop<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerBackdropMarkup> configure)
    {
        var element = new NativeWebDrawerBackdropMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-backdrop and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerBackdrop, TModel> NativeWebDrawerBackdrop<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerBackdropMarkup> configure)
    {
        var element = new NativeWebDrawerBackdropMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerBackdrop>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-close for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerClose<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerCloseMarkup> configure)
    {
        var element = new NativeWebDrawerCloseMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-close and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerClose, TModel> NativeWebDrawerClose<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerCloseMarkup> configure)
    {
        var element = new NativeWebDrawerCloseMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerClose>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerContentMarkup> configure)
    {
        var element = new NativeWebDrawerContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerContent, TModel> NativeWebDrawerContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerContentMarkup> configure)
    {
        var element = new NativeWebDrawerContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-description for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerDescription<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerDescriptionMarkup> configure)
    {
        var element = new NativeWebDrawerDescriptionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-description and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerDescription, TModel> NativeWebDrawerDescription<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerDescriptionMarkup> configure)
    {
        var element = new NativeWebDrawerDescriptionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerDescription>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-handle for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerHandle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerHandleMarkup> configure)
    {
        var element = new NativeWebDrawerHandleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-handle and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerHandle, TModel> NativeWebDrawerHandle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerHandleMarkup> configure)
    {
        var element = new NativeWebDrawerHandleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerHandle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-outlet for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerOutlet<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerOutletMarkup> configure)
    {
        var element = new NativeWebDrawerOutletMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-outlet and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerOutlet, TModel> NativeWebDrawerOutlet<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerOutletMarkup> configure)
    {
        var element = new NativeWebDrawerOutletMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerOutlet>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-shortcut for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerShortcut<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerShortcutMarkup> configure)
    {
        var element = new NativeWebDrawerShortcutMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-shortcut and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerShortcut, TModel> NativeWebDrawerShortcut<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerShortcutMarkup> configure)
    {
        var element = new NativeWebDrawerShortcutMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerShortcut>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-title for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerTitle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerTitleMarkup> configure)
    {
        var element = new NativeWebDrawerTitleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-title and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerTitle, TModel> NativeWebDrawerTitle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerTitleMarkup> configure)
    {
        var element = new NativeWebDrawerTitleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerTitle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerTriggerMarkup> configure)
    {
        var element = new NativeWebDrawerTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerTrigger, TModel> NativeWebDrawerTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerTriggerMarkup> configure)
    {
        var element = new NativeWebDrawerTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-drawer-viewport for composition inside another element.</summary>
    public static IHtmlContent NativeWebDrawerViewport<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDrawerViewportMarkup> configure)
    {
        var element = new NativeWebDrawerViewportMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-drawer-viewport and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDrawerViewport, TModel> NativeWebDrawerViewport<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDrawerViewportMarkup> configure)
    {
        var element = new NativeWebDrawerViewportMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDrawerViewport>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebDrawerClose.ActionEventArgs>, TModel> NativeWebDrawerCloseActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebDrawerClose.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));
}
#endif
