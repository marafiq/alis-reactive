#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-toast.</summary>
public sealed partial class NativeWebToastMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToastMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toast-action.</summary>
public sealed partial class NativeWebToastActionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToastActionMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebToastActionMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebToastActionMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebToastActionMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toast-close.</summary>
public sealed partial class NativeWebToastCloseMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToastCloseMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebToastCloseMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebToastCloseMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebToastCloseMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toast-description.</summary>
public sealed partial class NativeWebToastDescriptionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToastDescriptionMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toast-region.</summary>
public sealed partial class NativeWebToastRegionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToastRegionMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-toast-title.</summary>
public sealed partial class NativeWebToastTitleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebToastTitleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the toast entry.</summary>
public static class NativeWebToastElements
{
    /// <summary>Builds a ui-toast for composition inside another element.</summary>
    public static IHtmlContent NativeWebToast<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToastMarkup> configure)
    {
        var element = new NativeWebToastMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toast and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToast, TModel> NativeWebToast<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToastMarkup> configure)
    {
        var element = new NativeWebToastMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToast>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toast-action for composition inside another element.</summary>
    public static IHtmlContent NativeWebToastAction<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToastActionMarkup> configure)
    {
        var element = new NativeWebToastActionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toast-action and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToastAction, TModel> NativeWebToastAction<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToastActionMarkup> configure)
    {
        var element = new NativeWebToastActionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToastAction>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toast-close for composition inside another element.</summary>
    public static IHtmlContent NativeWebToastClose<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToastCloseMarkup> configure)
    {
        var element = new NativeWebToastCloseMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toast-close and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToastClose, TModel> NativeWebToastClose<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToastCloseMarkup> configure)
    {
        var element = new NativeWebToastCloseMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToastClose>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toast-description for composition inside another element.</summary>
    public static IHtmlContent NativeWebToastDescription<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToastDescriptionMarkup> configure)
    {
        var element = new NativeWebToastDescriptionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toast-description and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToastDescription, TModel> NativeWebToastDescription<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToastDescriptionMarkup> configure)
    {
        var element = new NativeWebToastDescriptionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToastDescription>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toast-region for composition inside another element.</summary>
    public static IHtmlContent NativeWebToastRegion<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToastRegionMarkup> configure)
    {
        var element = new NativeWebToastRegionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toast-region and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToastRegion, TModel> NativeWebToastRegion<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToastRegionMarkup> configure)
    {
        var element = new NativeWebToastRegionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToastRegion>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-toast-title for composition inside another element.</summary>
    public static IHtmlContent NativeWebToastTitle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebToastTitleMarkup> configure)
    {
        var element = new NativeWebToastTitleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-toast-title and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebToastTitle, TModel> NativeWebToastTitle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebToastTitleMarkup> configure)
    {
        var element = new NativeWebToastTitleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebToastTitle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a typed callback for ui-toast-region.</summary>
    public static Rendered<NativeWebToastRegion.RenderToastToastCancelOnCancelListener, TModel> NativeWebToastRegionRenderToastToastCancelOnCancelListener<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebToastRegion.RenderToastToastCancelOnCancelListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));

    /// <summary>Registers a typed callback for ui-toast-region.</summary>
    public static Rendered<NativeWebToastRegion.RenderToastToastOnDismissDetailsCancelListener, TModel> NativeWebToastRegionRenderToastToastOnDismissDetailsCancelListener<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebToastRegion.RenderToastToastOnDismissDetailsCancelListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));

    /// <summary>Registers a typed callback for ui-toast-region.</summary>
    public static Rendered<NativeWebToastRegion.RenderToastToastOnDismissListener, TModel> NativeWebToastRegionRenderToastToastOnDismissListener<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebToastRegion.RenderToastToastOnDismissListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));

    /// <summary>Registers a typed callback for ui-toast-region.</summary>
    public static Rendered<NativeWebToastRegion.ToasterSubscribeListener, TModel> NativeWebToastRegionToasterSubscribeListener<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebToastRegion.ToasterSubscribeListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebToastAction.ActionEventArgs>, TModel> NativeWebToastActionActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebToastAction.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebToastClose.ActionEventArgs>, TModel> NativeWebToastCloseActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebToastClose.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));
}
#endif
