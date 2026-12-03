#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-trigger-menu.</summary>
public sealed partial class NativeWebTriggerMenuMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-content.</summary>
public sealed partial class NativeWebTriggerMenuContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-empty.</summary>
public sealed partial class NativeWebTriggerMenuEmptyMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuEmptyMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-group.</summary>
public sealed partial class NativeWebTriggerMenuGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-group-label.</summary>
public sealed partial class NativeWebTriggerMenuGroupLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuGroupLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-hint.</summary>
public sealed partial class NativeWebTriggerMenuHintMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuHintMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-input.</summary>
public sealed partial class NativeWebTriggerMenuInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native TextArea child used by this part.</summary>
    public NativeWebTriggerMenuInputMarkup TextArea(string label, string value)
    {
        Markup.Child($"<textarea aria-label=\"{TextMarkup.Encode(label)}\">{TextMarkup.Encode(value)}</textarea>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-item.</summary>
public sealed partial class NativeWebTriggerMenuItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-item-icon.</summary>
public sealed partial class NativeWebTriggerMenuItemIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuItemIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-list.</summary>
public sealed partial class NativeWebTriggerMenuListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuListMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-separator.</summary>
public sealed partial class NativeWebTriggerMenuSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-trigger-menu-status.</summary>
public sealed partial class NativeWebTriggerMenuStatusMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTriggerMenuStatusMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the trigger-menu entry.</summary>
public static class NativeWebTriggerMenuElements
{
    /// <summary>Builds a ui-trigger-menu for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenu<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuMarkup> configure)
    {
        var element = new NativeWebTriggerMenuMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenu, TModel> NativeWebTriggerMenu<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuMarkup> configure)
    {
        var element = new NativeWebTriggerMenuMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenu>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuContentMarkup> configure)
    {
        var element = new NativeWebTriggerMenuContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuContent, TModel> NativeWebTriggerMenuContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuContentMarkup> configure)
    {
        var element = new NativeWebTriggerMenuContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-empty for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuEmpty<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuEmptyMarkup> configure)
    {
        var element = new NativeWebTriggerMenuEmptyMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-empty and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuEmpty, TModel> NativeWebTriggerMenuEmpty<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuEmptyMarkup> configure)
    {
        var element = new NativeWebTriggerMenuEmptyMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuEmpty>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuGroupMarkup> configure)
    {
        var element = new NativeWebTriggerMenuGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuGroup, TModel> NativeWebTriggerMenuGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuGroupMarkup> configure)
    {
        var element = new NativeWebTriggerMenuGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-group-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuGroupLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuGroupLabelMarkup> configure)
    {
        var element = new NativeWebTriggerMenuGroupLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-group-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuGroupLabel, TModel> NativeWebTriggerMenuGroupLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuGroupLabelMarkup> configure)
    {
        var element = new NativeWebTriggerMenuGroupLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuGroupLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-hint for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuHint<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuHintMarkup> configure)
    {
        var element = new NativeWebTriggerMenuHintMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-hint and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuHint, TModel> NativeWebTriggerMenuHint<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuHintMarkup> configure)
    {
        var element = new NativeWebTriggerMenuHintMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuHint>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuInputMarkup> configure)
    {
        var element = new NativeWebTriggerMenuInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuInput, TModel> NativeWebTriggerMenuInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuInputMarkup> configure)
    {
        var element = new NativeWebTriggerMenuInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuItemMarkup> configure)
    {
        var element = new NativeWebTriggerMenuItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuItem, TModel> NativeWebTriggerMenuItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuItemMarkup> configure)
    {
        var element = new NativeWebTriggerMenuItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-item-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuItemIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuItemIconMarkup> configure)
    {
        var element = new NativeWebTriggerMenuItemIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-item-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuItemIcon, TModel> NativeWebTriggerMenuItemIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuItemIconMarkup> configure)
    {
        var element = new NativeWebTriggerMenuItemIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuItemIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-list for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuList<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuListMarkup> configure)
    {
        var element = new NativeWebTriggerMenuListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuList, TModel> NativeWebTriggerMenuList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuListMarkup> configure)
    {
        var element = new NativeWebTriggerMenuListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuSeparatorMarkup> configure)
    {
        var element = new NativeWebTriggerMenuSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuSeparator, TModel> NativeWebTriggerMenuSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuSeparatorMarkup> configure)
    {
        var element = new NativeWebTriggerMenuSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-trigger-menu-status for composition inside another element.</summary>
    public static IHtmlContent NativeWebTriggerMenuStatus<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTriggerMenuStatusMarkup> configure)
    {
        var element = new NativeWebTriggerMenuStatusMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-trigger-menu-status and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTriggerMenuStatus, TModel> NativeWebTriggerMenuStatus<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTriggerMenuStatusMarkup> configure)
    {
        var element = new NativeWebTriggerMenuStatusMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTriggerMenuStatus>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a typed callback for ui-trigger-menu.</summary>
    public static Rendered<NativeWebTriggerMenu.EditorSubscribeListener, TModel> NativeWebTriggerMenuEditorSubscribeListener<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebTriggerMenu.EditorSubscribeListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));

    /// <summary>Registers a typed callback for ui-trigger-menu.</summary>
    public static Rendered<NativeWebTriggerMenu.EditorSubmitListener, TModel> NativeWebTriggerMenuEditorSubmitListener<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebTriggerMenu.EditorSubmitListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));

    /// <summary>Registers a promise with itemselect and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebTriggerMenu.ItemselectEventArgs>, TModel> NativeWebTriggerMenuItemselectWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebTriggerMenu.ItemselectEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "itemselect")));
}
#endif
