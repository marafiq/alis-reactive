#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-popover.</summary>
public sealed partial class NativeWebPopoverMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPopoverMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-popover-arrow.</summary>
public sealed partial class NativeWebPopoverArrowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPopoverArrowMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-popover-close.</summary>
public sealed partial class NativeWebPopoverCloseMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPopoverCloseMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebPopoverCloseMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPopoverCloseMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPopoverCloseMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-popover-content.</summary>
public sealed partial class NativeWebPopoverContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPopoverContentMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-popover-description.</summary>
public sealed partial class NativeWebPopoverDescriptionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPopoverDescriptionMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-popover-shortcut.</summary>
public sealed partial class NativeWebPopoverShortcutMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPopoverShortcutMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-popover-title.</summary>
public sealed partial class NativeWebPopoverTitleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPopoverTitleMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-popover-trigger.</summary>
public sealed partial class NativeWebPopoverTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPopoverTriggerMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebPopoverTriggerMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPopoverTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPopoverTriggerMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the popover entry.</summary>
public static class NativeWebPopoverElements
{
    /// <summary>Builds a ui-popover for composition inside another element.</summary>
    public static IHtmlString NativeWebPopover<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPopoverMarkup> configure)
    {
        var element = new NativeWebPopoverMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-popover and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPopover, TModel> NativeWebPopover<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPopoverMarkup> configure)
    {
        var element = new NativeWebPopoverMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPopover>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-popover-arrow for composition inside another element.</summary>
    public static IHtmlString NativeWebPopoverArrow<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPopoverArrowMarkup> configure)
    {
        var element = new NativeWebPopoverArrowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-popover-arrow and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPopoverArrow, TModel> NativeWebPopoverArrow<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPopoverArrowMarkup> configure)
    {
        var element = new NativeWebPopoverArrowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPopoverArrow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-popover-close for composition inside another element.</summary>
    public static IHtmlString NativeWebPopoverClose<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPopoverCloseMarkup> configure)
    {
        var element = new NativeWebPopoverCloseMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-popover-close and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPopoverClose, TModel> NativeWebPopoverClose<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPopoverCloseMarkup> configure)
    {
        var element = new NativeWebPopoverCloseMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPopoverClose>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-popover-content for composition inside another element.</summary>
    public static IHtmlString NativeWebPopoverContent<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPopoverContentMarkup> configure)
    {
        var element = new NativeWebPopoverContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-popover-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPopoverContent, TModel> NativeWebPopoverContent<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPopoverContentMarkup> configure)
    {
        var element = new NativeWebPopoverContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPopoverContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-popover-description for composition inside another element.</summary>
    public static IHtmlString NativeWebPopoverDescription<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPopoverDescriptionMarkup> configure)
    {
        var element = new NativeWebPopoverDescriptionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-popover-description and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPopoverDescription, TModel> NativeWebPopoverDescription<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPopoverDescriptionMarkup> configure)
    {
        var element = new NativeWebPopoverDescriptionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPopoverDescription>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-popover-shortcut for composition inside another element.</summary>
    public static IHtmlString NativeWebPopoverShortcut<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPopoverShortcutMarkup> configure)
    {
        var element = new NativeWebPopoverShortcutMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-popover-shortcut and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPopoverShortcut, TModel> NativeWebPopoverShortcut<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPopoverShortcutMarkup> configure)
    {
        var element = new NativeWebPopoverShortcutMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPopoverShortcut>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-popover-title for composition inside another element.</summary>
    public static IHtmlString NativeWebPopoverTitle<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPopoverTitleMarkup> configure)
    {
        var element = new NativeWebPopoverTitleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-popover-title and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPopoverTitle, TModel> NativeWebPopoverTitle<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPopoverTitleMarkup> configure)
    {
        var element = new NativeWebPopoverTitleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPopoverTitle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-popover-trigger for composition inside another element.</summary>
    public static IHtmlString NativeWebPopoverTrigger<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPopoverTriggerMarkup> configure)
    {
        var element = new NativeWebPopoverTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-popover-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPopoverTrigger, TModel> NativeWebPopoverTrigger<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPopoverTriggerMarkup> configure)
    {
        var element = new NativeWebPopoverTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPopoverTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
