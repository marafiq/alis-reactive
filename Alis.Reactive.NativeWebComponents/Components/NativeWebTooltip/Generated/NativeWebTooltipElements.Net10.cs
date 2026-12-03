#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-tooltip.</summary>
public sealed partial class NativeWebTooltipMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTooltipMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tooltip-arrow.</summary>
public sealed partial class NativeWebTooltipArrowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTooltipArrowMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tooltip-content.</summary>
public sealed partial class NativeWebTooltipContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTooltipContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tooltip-shortcut.</summary>
public sealed partial class NativeWebTooltipShortcutMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTooltipShortcutMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-tooltip-trigger.</summary>
public sealed partial class NativeWebTooltipTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTooltipTriggerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebTooltipTriggerMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebTooltipTriggerMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the tooltip entry.</summary>
public static class NativeWebTooltipElements
{
    /// <summary>Builds a ui-tooltip for composition inside another element.</summary>
    public static IHtmlContent NativeWebTooltip<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTooltipMarkup> configure)
    {
        var element = new NativeWebTooltipMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tooltip and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTooltip, TModel> NativeWebTooltip<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTooltipMarkup> configure)
    {
        var element = new NativeWebTooltipMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTooltip>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tooltip-arrow for composition inside another element.</summary>
    public static IHtmlContent NativeWebTooltipArrow<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTooltipArrowMarkup> configure)
    {
        var element = new NativeWebTooltipArrowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tooltip-arrow and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTooltipArrow, TModel> NativeWebTooltipArrow<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTooltipArrowMarkup> configure)
    {
        var element = new NativeWebTooltipArrowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTooltipArrow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tooltip-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebTooltipContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTooltipContentMarkup> configure)
    {
        var element = new NativeWebTooltipContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tooltip-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTooltipContent, TModel> NativeWebTooltipContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTooltipContentMarkup> configure)
    {
        var element = new NativeWebTooltipContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTooltipContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tooltip-shortcut for composition inside another element.</summary>
    public static IHtmlContent NativeWebTooltipShortcut<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTooltipShortcutMarkup> configure)
    {
        var element = new NativeWebTooltipShortcutMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tooltip-shortcut and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTooltipShortcut, TModel> NativeWebTooltipShortcut<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTooltipShortcutMarkup> configure)
    {
        var element = new NativeWebTooltipShortcutMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTooltipShortcut>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-tooltip-trigger for composition inside another element.</summary>
    public static IHtmlContent NativeWebTooltipTrigger<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTooltipTriggerMarkup> configure)
    {
        var element = new NativeWebTooltipTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-tooltip-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTooltipTrigger, TModel> NativeWebTooltipTrigger<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTooltipTriggerMarkup> configure)
    {
        var element = new NativeWebTooltipTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTooltipTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
