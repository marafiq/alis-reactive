#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-pagination.</summary>
public sealed partial class NativeWebPaginationMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-pagination-ellipsis.</summary>
public sealed partial class NativeWebPaginationEllipsisMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationEllipsisMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-pagination-first.</summary>
public sealed partial class NativeWebPaginationFirstMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationFirstMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebPaginationFirstMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationFirstMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationFirstMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-pagination-item.</summary>
public sealed partial class NativeWebPaginationItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-pagination-last.</summary>
public sealed partial class NativeWebPaginationLastMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationLastMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebPaginationLastMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationLastMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationLastMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-pagination-link.</summary>
public sealed partial class NativeWebPaginationLinkMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationLinkMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebPaginationLinkMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationLinkMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationLinkMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-pagination-list.</summary>
public sealed partial class NativeWebPaginationListMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationListMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Template child used by this part.</summary>
    public NativeWebPaginationListMarkup Template(IHtmlContent content)
    {
        Markup.Child($"<template>{FieldMarkup.Child(content)}</template>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-pagination-next.</summary>
public sealed partial class NativeWebPaginationNextMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationNextMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebPaginationNextMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationNextMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationNextMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-pagination-previous.</summary>
public sealed partial class NativeWebPaginationPreviousMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPaginationPreviousMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebPaginationPreviousMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationPreviousMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPaginationPreviousMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the pagination entry.</summary>
public static class NativeWebPaginationElements
{
    /// <summary>Builds a ui-pagination for composition inside another element.</summary>
    public static IHtmlContent NativeWebPagination<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationMarkup> configure)
    {
        var element = new NativeWebPaginationMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPagination, TModel> NativeWebPagination<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationMarkup> configure)
    {
        var element = new NativeWebPaginationMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPagination>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-pagination-ellipsis for composition inside another element.</summary>
    public static IHtmlContent NativeWebPaginationEllipsis<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationEllipsisMarkup> configure)
    {
        var element = new NativeWebPaginationEllipsisMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination-ellipsis and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPaginationEllipsis, TModel> NativeWebPaginationEllipsis<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationEllipsisMarkup> configure)
    {
        var element = new NativeWebPaginationEllipsisMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPaginationEllipsis>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-pagination-first for composition inside another element.</summary>
    public static IHtmlContent NativeWebPaginationFirst<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationFirstMarkup> configure)
    {
        var element = new NativeWebPaginationFirstMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination-first and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPaginationFirst, TModel> NativeWebPaginationFirst<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationFirstMarkup> configure)
    {
        var element = new NativeWebPaginationFirstMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPaginationFirst>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-pagination-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebPaginationItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationItemMarkup> configure)
    {
        var element = new NativeWebPaginationItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPaginationItem, TModel> NativeWebPaginationItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationItemMarkup> configure)
    {
        var element = new NativeWebPaginationItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPaginationItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-pagination-last for composition inside another element.</summary>
    public static IHtmlContent NativeWebPaginationLast<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationLastMarkup> configure)
    {
        var element = new NativeWebPaginationLastMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination-last and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPaginationLast, TModel> NativeWebPaginationLast<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationLastMarkup> configure)
    {
        var element = new NativeWebPaginationLastMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPaginationLast>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-pagination-link for composition inside another element.</summary>
    public static IHtmlContent NativeWebPaginationLink<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationLinkMarkup> configure)
    {
        var element = new NativeWebPaginationLinkMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination-link and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPaginationLink, TModel> NativeWebPaginationLink<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationLinkMarkup> configure)
    {
        var element = new NativeWebPaginationLinkMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPaginationLink>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-pagination-list for composition inside another element.</summary>
    public static IHtmlContent NativeWebPaginationList<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationListMarkup> configure)
    {
        var element = new NativeWebPaginationListMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination-list and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPaginationList, TModel> NativeWebPaginationList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationListMarkup> configure)
    {
        var element = new NativeWebPaginationListMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPaginationList>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-pagination-next for composition inside another element.</summary>
    public static IHtmlContent NativeWebPaginationNext<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationNextMarkup> configure)
    {
        var element = new NativeWebPaginationNextMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination-next and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPaginationNext, TModel> NativeWebPaginationNext<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationNextMarkup> configure)
    {
        var element = new NativeWebPaginationNextMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPaginationNext>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-pagination-previous for composition inside another element.</summary>
    public static IHtmlContent NativeWebPaginationPrevious<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebPaginationPreviousMarkup> configure)
    {
        var element = new NativeWebPaginationPreviousMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-pagination-previous and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPaginationPrevious, TModel> NativeWebPaginationPrevious<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPaginationPreviousMarkup> configure)
    {
        var element = new NativeWebPaginationPreviousMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPaginationPrevious>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
