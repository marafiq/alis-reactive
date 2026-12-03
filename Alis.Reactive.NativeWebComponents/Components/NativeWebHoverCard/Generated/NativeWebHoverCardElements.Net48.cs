#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-hover-card.</summary>
public sealed partial class NativeWebHoverCardMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebHoverCardMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-hover-card-arrow.</summary>
public sealed partial class NativeWebHoverCardArrowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebHoverCardArrowMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-hover-card-content.</summary>
public sealed partial class NativeWebHoverCardContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebHoverCardContentMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-hover-card-trigger.</summary>
public sealed partial class NativeWebHoverCardTriggerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebHoverCardTriggerMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebHoverCardTriggerMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }
}

/// <summary>The Razor helpers for the hover-card entry.</summary>
public static class NativeWebHoverCardElements
{
    /// <summary>Builds a ui-hover-card for composition inside another element.</summary>
    public static IHtmlString NativeWebHoverCard<TModel>(this HtmlHelper<TModel> html, Action<NativeWebHoverCardMarkup> configure)
    {
        var element = new NativeWebHoverCardMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-hover-card and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebHoverCard, TModel> NativeWebHoverCard<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebHoverCardMarkup> configure)
    {
        var element = new NativeWebHoverCardMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebHoverCard>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-hover-card-arrow for composition inside another element.</summary>
    public static IHtmlString NativeWebHoverCardArrow<TModel>(this HtmlHelper<TModel> html, Action<NativeWebHoverCardArrowMarkup> configure)
    {
        var element = new NativeWebHoverCardArrowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-hover-card-arrow and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebHoverCardArrow, TModel> NativeWebHoverCardArrow<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebHoverCardArrowMarkup> configure)
    {
        var element = new NativeWebHoverCardArrowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebHoverCardArrow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-hover-card-content for composition inside another element.</summary>
    public static IHtmlString NativeWebHoverCardContent<TModel>(this HtmlHelper<TModel> html, Action<NativeWebHoverCardContentMarkup> configure)
    {
        var element = new NativeWebHoverCardContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-hover-card-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebHoverCardContent, TModel> NativeWebHoverCardContent<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebHoverCardContentMarkup> configure)
    {
        var element = new NativeWebHoverCardContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebHoverCardContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-hover-card-trigger for composition inside another element.</summary>
    public static IHtmlString NativeWebHoverCardTrigger<TModel>(this HtmlHelper<TModel> html, Action<NativeWebHoverCardTriggerMarkup> configure)
    {
        var element = new NativeWebHoverCardTriggerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-hover-card-trigger and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebHoverCardTrigger, TModel> NativeWebHoverCardTrigger<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebHoverCardTriggerMarkup> configure)
    {
        var element = new NativeWebHoverCardTriggerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebHoverCardTrigger>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
