#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-menu.</summary>
public sealed partial class NativeWebMenuMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-checkbox-item.</summary>
public sealed partial class NativeWebMenuCheckboxItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuCheckboxItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-content.</summary>
public sealed partial class NativeWebMenuContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-context-trigger.</summary>
public sealed partial class NativeWebMenuContextTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuContextTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-group.</summary>
public sealed partial class NativeWebMenuGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-group-label.</summary>
public sealed partial class NativeWebMenuGroupLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuGroupLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-item.</summary>
public sealed partial class NativeWebMenuItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-item-icon.</summary>
public sealed partial class NativeWebMenuItemIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuItemIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-item-indicator.</summary>
public sealed partial class NativeWebMenuItemIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuItemIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-radio-group.</summary>
public sealed partial class NativeWebMenuRadioGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuRadioGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-radio-item.</summary>
public sealed partial class NativeWebMenuRadioItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuRadioItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-separator.</summary>
public sealed partial class NativeWebMenuSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-shortcut.</summary>
public sealed partial class NativeWebMenuShortcutMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuShortcutMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-sub.</summary>
public sealed partial class NativeWebMenuSubMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuSubMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-sub-content.</summary>
public sealed partial class NativeWebMenuSubContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuSubContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-sub-trigger.</summary>
public sealed partial class NativeWebMenuSubTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuSubTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-menu-trigger.</summary>
public sealed partial class NativeWebMenuTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMenuTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebMenuTriggerMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebMenuTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebMenuTriggerMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the menu entry.</summary>
public static class NativeWebMenuElements
{
    /// <summary>Builds a ui-menu for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenu<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuMarkup> configure)
    {
        var element = new NativeWebMenuMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenu, TModel> NativeWebMenu<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuMarkup> configure)
    {
        var element = new NativeWebMenuMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenu>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-checkbox-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuCheckboxItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuCheckboxItemMarkup> configure)
    {
        var element = new NativeWebMenuCheckboxItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-checkbox-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuCheckboxItem, TModel> NativeWebMenuCheckboxItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuCheckboxItemMarkup> configure)
    {
        var element = new NativeWebMenuCheckboxItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuCheckboxItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuContentMarkup> configure)
    {
        var element = new NativeWebMenuContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuContent, TModel> NativeWebMenuContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuContentMarkup> configure)
    {
        var element = new NativeWebMenuContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-context-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuContextTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuContextTriggerMarkup> configure)
    {
        var element = new NativeWebMenuContextTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-context-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuContextTrigger, TModel> NativeWebMenuContextTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuContextTriggerMarkup> configure)
    {
        var element = new NativeWebMenuContextTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuContextTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuGroupMarkup> configure)
    {
        var element = new NativeWebMenuGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuGroup, TModel> NativeWebMenuGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuGroupMarkup> configure)
    {
        var element = new NativeWebMenuGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-group-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuGroupLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuGroupLabelMarkup> configure)
    {
        var element = new NativeWebMenuGroupLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-group-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuGroupLabel, TModel> NativeWebMenuGroupLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuGroupLabelMarkup> configure)
    {
        var element = new NativeWebMenuGroupLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuGroupLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuItemMarkup> configure)
    {
        var element = new NativeWebMenuItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuItem, TModel> NativeWebMenuItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuItemMarkup> configure)
    {
        var element = new NativeWebMenuItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-item-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuItemIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuItemIconMarkup> configure)
    {
        var element = new NativeWebMenuItemIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-item-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuItemIcon, TModel> NativeWebMenuItemIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuItemIconMarkup> configure)
    {
        var element = new NativeWebMenuItemIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuItemIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-item-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuItemIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuItemIndicatorMarkup> configure)
    {
        var element = new NativeWebMenuItemIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-item-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuItemIndicator, TModel> NativeWebMenuItemIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuItemIndicatorMarkup> configure)
    {
        var element = new NativeWebMenuItemIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuItemIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-radio-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuRadioGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuRadioGroupMarkup> configure)
    {
        var element = new NativeWebMenuRadioGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-radio-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuRadioGroup, TModel> NativeWebMenuRadioGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuRadioGroupMarkup> configure)
    {
        var element = new NativeWebMenuRadioGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuRadioGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-radio-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuRadioItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuRadioItemMarkup> configure)
    {
        var element = new NativeWebMenuRadioItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-radio-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuRadioItem, TModel> NativeWebMenuRadioItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuRadioItemMarkup> configure)
    {
        var element = new NativeWebMenuRadioItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuRadioItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuSeparatorMarkup> configure)
    {
        var element = new NativeWebMenuSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuSeparator, TModel> NativeWebMenuSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuSeparatorMarkup> configure)
    {
        var element = new NativeWebMenuSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-shortcut for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuShortcut<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuShortcutMarkup> configure)
    {
        var element = new NativeWebMenuShortcutMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-shortcut and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuShortcut, TModel> NativeWebMenuShortcut<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuShortcutMarkup> configure)
    {
        var element = new NativeWebMenuShortcutMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuShortcut>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-sub for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuSub<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuSubMarkup> configure)
    {
        var element = new NativeWebMenuSubMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-sub and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuSub, TModel> NativeWebMenuSub<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuSubMarkup> configure)
    {
        var element = new NativeWebMenuSubMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuSub>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-sub-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuSubContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuSubContentMarkup> configure)
    {
        var element = new NativeWebMenuSubContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-sub-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuSubContent, TModel> NativeWebMenuSubContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuSubContentMarkup> configure)
    {
        var element = new NativeWebMenuSubContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuSubContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-sub-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuSubTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuSubTriggerMarkup> configure)
    {
        var element = new NativeWebMenuSubTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-sub-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuSubTrigger, TModel> NativeWebMenuSubTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuSubTriggerMarkup> configure)
    {
        var element = new NativeWebMenuSubTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuSubTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-menu-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebMenuTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMenuTriggerMarkup> configure)
    {
        var element = new NativeWebMenuTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-menu-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMenuTrigger, TModel> NativeWebMenuTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMenuTriggerMarkup> configure)
    {
        var element = new NativeWebMenuTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMenuTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebMenu.ActionEventArgs>, TModel> NativeWebMenuActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebMenu.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));

    /// <summary>Registers a promise with select and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebMenuItem.SelectEventArgs>, TModel> NativeWebMenuItemSelectWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebMenuItem.SelectEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "select")));

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebMenuSub.ActionEventArgs>, TModel> NativeWebMenuSubActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebMenuSub.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));
}
#endif
