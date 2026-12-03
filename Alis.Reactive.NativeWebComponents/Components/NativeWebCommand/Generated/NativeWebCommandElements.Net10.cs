#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-command.</summary>
public sealed partial class NativeWebCommandMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-empty.</summary>
public sealed partial class NativeWebCommandEmptyMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandEmptyMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-group.</summary>
public sealed partial class NativeWebCommandGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-group-label.</summary>
public sealed partial class NativeWebCommandGroupLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandGroupLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-input.</summary>
public sealed partial class NativeWebCommandInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebCommandInputMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-item.</summary>
public sealed partial class NativeWebCommandItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-item-icon.</summary>
public sealed partial class NativeWebCommandItemIconMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandItemIconMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-item-text.</summary>
public sealed partial class NativeWebCommandItemTextMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandItemTextMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-list.</summary>
public sealed partial class NativeWebCommandListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandListMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-page.</summary>
public sealed partial class NativeWebCommandPageMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandPageMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-separator.</summary>
public sealed partial class NativeWebCommandSeparatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandSeparatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-shortcut.</summary>
public sealed partial class NativeWebCommandShortcutMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandShortcutMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-command-status.</summary>
public sealed partial class NativeWebCommandStatusMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCommandStatusMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the command entry.</summary>
public static class NativeWebCommandElements
{
    /// <summary>Builds a ui-command for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommand<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandMarkup> configure)
    {
        var element = new NativeWebCommandMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommand, TModel> NativeWebCommand<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandMarkup> configure)
    {
        var element = new NativeWebCommandMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommand>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-empty for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandEmpty<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandEmptyMarkup> configure)
    {
        var element = new NativeWebCommandEmptyMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-empty and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandEmpty, TModel> NativeWebCommandEmpty<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandEmptyMarkup> configure)
    {
        var element = new NativeWebCommandEmptyMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandEmpty>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandGroupMarkup> configure)
    {
        var element = new NativeWebCommandGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandGroup, TModel> NativeWebCommandGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandGroupMarkup> configure)
    {
        var element = new NativeWebCommandGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-group-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandGroupLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandGroupLabelMarkup> configure)
    {
        var element = new NativeWebCommandGroupLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-group-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandGroupLabel, TModel> NativeWebCommandGroupLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandGroupLabelMarkup> configure)
    {
        var element = new NativeWebCommandGroupLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandGroupLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandInputMarkup> configure)
    {
        var element = new NativeWebCommandInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandInput, TModel> NativeWebCommandInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandInputMarkup> configure)
    {
        var element = new NativeWebCommandInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandItemMarkup> configure)
    {
        var element = new NativeWebCommandItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandItem, TModel> NativeWebCommandItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandItemMarkup> configure)
    {
        var element = new NativeWebCommandItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-item-icon for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandItemIcon<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandItemIconMarkup> configure)
    {
        var element = new NativeWebCommandItemIconMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-item-icon and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandItemIcon, TModel> NativeWebCommandItemIcon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandItemIconMarkup> configure)
    {
        var element = new NativeWebCommandItemIconMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandItemIcon>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-item-text for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandItemText<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandItemTextMarkup> configure)
    {
        var element = new NativeWebCommandItemTextMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-item-text and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandItemText, TModel> NativeWebCommandItemText<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandItemTextMarkup> configure)
    {
        var element = new NativeWebCommandItemTextMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandItemText>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-list for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandList<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandListMarkup> configure)
    {
        var element = new NativeWebCommandListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandList, TModel> NativeWebCommandList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandListMarkup> configure)
    {
        var element = new NativeWebCommandListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-page for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandPage<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandPageMarkup> configure)
    {
        var element = new NativeWebCommandPageMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-page and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandPage, TModel> NativeWebCommandPage<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandPageMarkup> configure)
    {
        var element = new NativeWebCommandPageMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandPage>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-separator for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandSeparator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandSeparatorMarkup> configure)
    {
        var element = new NativeWebCommandSeparatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-separator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandSeparator, TModel> NativeWebCommandSeparator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandSeparatorMarkup> configure)
    {
        var element = new NativeWebCommandSeparatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandSeparator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-shortcut for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandShortcut<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandShortcutMarkup> configure)
    {
        var element = new NativeWebCommandShortcutMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-shortcut and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandShortcut, TModel> NativeWebCommandShortcut<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandShortcutMarkup> configure)
    {
        var element = new NativeWebCommandShortcutMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandShortcut>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-command-status for composition inside another element.</summary>
    public static IHtmlContent NativeWebCommandStatus<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCommandStatusMarkup> configure)
    {
        var element = new NativeWebCommandStatusMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-command-status and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCommandStatus, TModel> NativeWebCommandStatus<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCommandStatusMarkup> configure)
    {
        var element = new NativeWebCommandStatusMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCommandStatus>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebCommand.ActionEventArgs>, TModel> NativeWebCommandActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebCommand.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));

    /// <summary>Registers a promise with select and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebCommandItem.SelectEventArgs>, TModel> NativeWebCommandItemSelectWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebCommandItem.SelectEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "select")));
}
#endif
