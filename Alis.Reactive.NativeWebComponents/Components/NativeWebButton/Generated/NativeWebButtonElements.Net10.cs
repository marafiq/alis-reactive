#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-button.</summary>
public sealed partial class NativeWebButtonMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebButtonMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebButtonMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebButtonMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebButtonMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the button entry.</summary>
public static class NativeWebButtonElements
{
    /// <summary>Builds a ui-button for composition inside another element.</summary>
    public static IHtmlContent NativeWebButton<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebButtonMarkup> configure)
    {
        var element = new NativeWebButtonMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-button and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebButton, TModel> NativeWebButton<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebButtonMarkup> configure)
    {
        var element = new NativeWebButtonMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebButton>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a promise with action and exposes its typed event to a reactive handler.</summary>
    public static Rendered<NativeWebEventWork<NativeWebButton.ActionEventArgs>, TModel> NativeWebButtonActionWork<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)
        => plan.Render<NativeWebEventWork<NativeWebButton.ActionEventArgs>>(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, "action")));
}
#endif
