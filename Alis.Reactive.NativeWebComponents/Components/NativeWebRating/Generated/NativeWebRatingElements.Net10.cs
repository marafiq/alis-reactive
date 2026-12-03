#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-rating.</summary>
public sealed partial class NativeWebRatingMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRatingMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Template child used by this part.</summary>
    public NativeWebRatingMarkup Template(IHtmlContent content)
    {
        Markup.Child($"<template>{FieldMarkup.Child(content)}</template>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-rating-item.</summary>
public sealed partial class NativeWebRatingItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRatingItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-rating-radio.</summary>
public sealed partial class NativeWebRatingRadioMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRatingRadioMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the rating entry.</summary>
public static class NativeWebRatingElements
{
    /// <summary>Builds a ui-rating for composition inside another element.</summary>
    public static IHtmlContent NativeWebRating<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebRatingMarkup> configure)
    {
        var element = new NativeWebRatingMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-rating and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRating, TModel> NativeWebRating<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRatingMarkup> configure)
    {
        var element = new NativeWebRatingMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRating>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-rating-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebRatingItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebRatingItemMarkup> configure)
    {
        var element = new NativeWebRatingItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-rating-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRatingItem, TModel> NativeWebRatingItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRatingItemMarkup> configure)
    {
        var element = new NativeWebRatingItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRatingItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-rating-radio for composition inside another element.</summary>
    public static IHtmlContent NativeWebRatingRadio<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebRatingRadioMarkup> configure)
    {
        var element = new NativeWebRatingRadioMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-rating-radio and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRatingRadio, TModel> NativeWebRatingRadio<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRatingRadioMarkup> configure)
    {
        var element = new NativeWebRatingRadioMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRatingRadio>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
