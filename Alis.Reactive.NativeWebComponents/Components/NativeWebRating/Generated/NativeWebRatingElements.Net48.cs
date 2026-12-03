#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-rating.</summary>
public sealed partial class NativeWebRatingMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRatingMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Template child used by this part.</summary>
    public NativeWebRatingMarkup Template(IHtmlString content)
    {
        Markup.Child($"<template>{FieldMarkup.Child(content)}</template>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-rating-item.</summary>
public sealed partial class NativeWebRatingItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRatingItemMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-rating-radio.</summary>
public sealed partial class NativeWebRatingRadioMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRatingRadioMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the rating entry.</summary>
public static class NativeWebRatingElements
{
    /// <summary>Builds a ui-rating for composition inside another element.</summary>
    public static IHtmlString NativeWebRating<TModel>(this HtmlHelper<TModel> html, Action<NativeWebRatingMarkup> configure)
    {
        var element = new NativeWebRatingMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-rating and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRating, TModel> NativeWebRating<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRatingMarkup> configure)
    {
        var element = new NativeWebRatingMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRating>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-rating-item for composition inside another element.</summary>
    public static IHtmlString NativeWebRatingItem<TModel>(this HtmlHelper<TModel> html, Action<NativeWebRatingItemMarkup> configure)
    {
        var element = new NativeWebRatingItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-rating-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRatingItem, TModel> NativeWebRatingItem<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRatingItemMarkup> configure)
    {
        var element = new NativeWebRatingItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRatingItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-rating-radio for composition inside another element.</summary>
    public static IHtmlString NativeWebRatingRadio<TModel>(this HtmlHelper<TModel> html, Action<NativeWebRatingRadioMarkup> configure)
    {
        var element = new NativeWebRatingRadioMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-rating-radio and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRatingRadio, TModel> NativeWebRatingRadio<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRatingRadioMarkup> configure)
    {
        var element = new NativeWebRatingRadioMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRatingRadio>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
