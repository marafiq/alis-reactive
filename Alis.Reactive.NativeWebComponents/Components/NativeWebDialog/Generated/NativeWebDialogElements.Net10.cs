#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-dialog.</summary>
public sealed partial class NativeWebDialogMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDialogMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-dialog-backdrop.</summary>
public sealed partial class NativeWebDialogBackdropMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDialogBackdropMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-dialog-close.</summary>
public sealed partial class NativeWebDialogCloseMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDialogCloseMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDialogCloseMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDialogCloseMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-dialog-content.</summary>
public sealed partial class NativeWebDialogContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDialogContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-dialog-description.</summary>
public sealed partial class NativeWebDialogDescriptionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDialogDescriptionMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-dialog-shortcut.</summary>
public sealed partial class NativeWebDialogShortcutMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDialogShortcutMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-dialog-title.</summary>
public sealed partial class NativeWebDialogTitleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDialogTitleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-dialog-trigger.</summary>
public sealed partial class NativeWebDialogTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebDialogTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDialogTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebDialogTriggerMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the dialog entry.</summary>
public static class NativeWebDialogElements
{
    /// <summary>Builds a ui-dialog for composition inside another element.</summary>
    public static IHtmlContent NativeWebDialog<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDialogMarkup> configure)
    {
        var element = new NativeWebDialogMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-dialog and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDialog, TModel> NativeWebDialog<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDialogMarkup> configure)
    {
        var element = new NativeWebDialogMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDialog>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-dialog-backdrop for composition inside another element.</summary>
    public static IHtmlContent NativeWebDialogBackdrop<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDialogBackdropMarkup> configure)
    {
        var element = new NativeWebDialogBackdropMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-dialog-backdrop and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDialogBackdrop, TModel> NativeWebDialogBackdrop<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDialogBackdropMarkup> configure)
    {
        var element = new NativeWebDialogBackdropMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDialogBackdrop>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-dialog-close for composition inside another element.</summary>
    public static IHtmlContent NativeWebDialogClose<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDialogCloseMarkup> configure)
    {
        var element = new NativeWebDialogCloseMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-dialog-close and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDialogClose, TModel> NativeWebDialogClose<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDialogCloseMarkup> configure)
    {
        var element = new NativeWebDialogCloseMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDialogClose>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-dialog-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebDialogContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDialogContentMarkup> configure)
    {
        var element = new NativeWebDialogContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-dialog-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDialogContent, TModel> NativeWebDialogContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDialogContentMarkup> configure)
    {
        var element = new NativeWebDialogContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDialogContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-dialog-description for composition inside another element.</summary>
    public static IHtmlContent NativeWebDialogDescription<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDialogDescriptionMarkup> configure)
    {
        var element = new NativeWebDialogDescriptionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-dialog-description and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDialogDescription, TModel> NativeWebDialogDescription<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDialogDescriptionMarkup> configure)
    {
        var element = new NativeWebDialogDescriptionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDialogDescription>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-dialog-shortcut for composition inside another element.</summary>
    public static IHtmlContent NativeWebDialogShortcut<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDialogShortcutMarkup> configure)
    {
        var element = new NativeWebDialogShortcutMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-dialog-shortcut and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDialogShortcut, TModel> NativeWebDialogShortcut<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDialogShortcutMarkup> configure)
    {
        var element = new NativeWebDialogShortcutMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDialogShortcut>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-dialog-title for composition inside another element.</summary>
    public static IHtmlContent NativeWebDialogTitle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDialogTitleMarkup> configure)
    {
        var element = new NativeWebDialogTitleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-dialog-title and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDialogTitle, TModel> NativeWebDialogTitle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDialogTitleMarkup> configure)
    {
        var element = new NativeWebDialogTitleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDialogTitle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-dialog-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebDialogTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebDialogTriggerMarkup> configure)
    {
        var element = new NativeWebDialogTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-dialog-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebDialogTrigger, TModel> NativeWebDialogTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebDialogTriggerMarkup> configure)
    {
        var element = new NativeWebDialogTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebDialogTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebDialogClose.ActionEventArgs>, TModel> NativeWebDialogCloseActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebDialogClose.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));
}
#endif
