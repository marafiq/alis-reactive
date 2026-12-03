#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-alert-dialog.</summary>
public sealed partial class NativeWebAlertDialogMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAlertDialogMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-alert-dialog-backdrop.</summary>
public sealed partial class NativeWebAlertDialogBackdropMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAlertDialogBackdropMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-alert-dialog-close.</summary>
public sealed partial class NativeWebAlertDialogCloseMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAlertDialogCloseMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebAlertDialogCloseMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebAlertDialogCloseMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-alert-dialog-content.</summary>
public sealed partial class NativeWebAlertDialogContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAlertDialogContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-alert-dialog-description.</summary>
public sealed partial class NativeWebAlertDialogDescriptionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAlertDialogDescriptionMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-alert-dialog-shortcut.</summary>
public sealed partial class NativeWebAlertDialogShortcutMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAlertDialogShortcutMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-alert-dialog-title.</summary>
public sealed partial class NativeWebAlertDialogTitleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAlertDialogTitleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-alert-dialog-trigger.</summary>
public sealed partial class NativeWebAlertDialogTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAlertDialogTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebAlertDialogTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebAlertDialogTriggerMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the alert-dialog entry.</summary>
public static class NativeWebAlertDialogElements
{
    /// <summary>Builds a ui-alert-dialog for composition inside another element.</summary>
    public static IHtmlContent NativeWebAlertDialog<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAlertDialogMarkup> configure)
    {
        var element = new NativeWebAlertDialogMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-alert-dialog and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAlertDialog, TModel> NativeWebAlertDialog<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAlertDialogMarkup> configure)
    {
        var element = new NativeWebAlertDialogMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAlertDialog>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-alert-dialog-backdrop for composition inside another element.</summary>
    public static IHtmlContent NativeWebAlertDialogBackdrop<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAlertDialogBackdropMarkup> configure)
    {
        var element = new NativeWebAlertDialogBackdropMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-alert-dialog-backdrop and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAlertDialogBackdrop, TModel> NativeWebAlertDialogBackdrop<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAlertDialogBackdropMarkup> configure)
    {
        var element = new NativeWebAlertDialogBackdropMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAlertDialogBackdrop>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-alert-dialog-close for composition inside another element.</summary>
    public static IHtmlContent NativeWebAlertDialogClose<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAlertDialogCloseMarkup> configure)
    {
        var element = new NativeWebAlertDialogCloseMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-alert-dialog-close and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAlertDialogClose, TModel> NativeWebAlertDialogClose<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAlertDialogCloseMarkup> configure)
    {
        var element = new NativeWebAlertDialogCloseMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAlertDialogClose>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-alert-dialog-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebAlertDialogContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAlertDialogContentMarkup> configure)
    {
        var element = new NativeWebAlertDialogContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-alert-dialog-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAlertDialogContent, TModel> NativeWebAlertDialogContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAlertDialogContentMarkup> configure)
    {
        var element = new NativeWebAlertDialogContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAlertDialogContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-alert-dialog-description for composition inside another element.</summary>
    public static IHtmlContent NativeWebAlertDialogDescription<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAlertDialogDescriptionMarkup> configure)
    {
        var element = new NativeWebAlertDialogDescriptionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-alert-dialog-description and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAlertDialogDescription, TModel> NativeWebAlertDialogDescription<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAlertDialogDescriptionMarkup> configure)
    {
        var element = new NativeWebAlertDialogDescriptionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAlertDialogDescription>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-alert-dialog-shortcut for composition inside another element.</summary>
    public static IHtmlContent NativeWebAlertDialogShortcut<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAlertDialogShortcutMarkup> configure)
    {
        var element = new NativeWebAlertDialogShortcutMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-alert-dialog-shortcut and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAlertDialogShortcut, TModel> NativeWebAlertDialogShortcut<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAlertDialogShortcutMarkup> configure)
    {
        var element = new NativeWebAlertDialogShortcutMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAlertDialogShortcut>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-alert-dialog-title for composition inside another element.</summary>
    public static IHtmlContent NativeWebAlertDialogTitle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAlertDialogTitleMarkup> configure)
    {
        var element = new NativeWebAlertDialogTitleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-alert-dialog-title and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAlertDialogTitle, TModel> NativeWebAlertDialogTitle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAlertDialogTitleMarkup> configure)
    {
        var element = new NativeWebAlertDialogTitleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAlertDialogTitle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-alert-dialog-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebAlertDialogTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAlertDialogTriggerMarkup> configure)
    {
        var element = new NativeWebAlertDialogTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-alert-dialog-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAlertDialogTrigger, TModel> NativeWebAlertDialogTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAlertDialogTriggerMarkup> configure)
    {
        var element = new NativeWebAlertDialogTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAlertDialogTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebAlertDialogClose.ActionEventArgs>, TModel> NativeWebAlertDialogCloseActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebAlertDialogClose.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));
}
#endif
