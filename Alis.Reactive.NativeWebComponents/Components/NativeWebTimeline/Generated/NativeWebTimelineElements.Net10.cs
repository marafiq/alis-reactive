#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-timeline.</summary>
public sealed partial class NativeWebTimelineMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimelineMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-timeline-connector.</summary>
public sealed partial class NativeWebTimelineConnectorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimelineConnectorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-timeline-description.</summary>
public sealed partial class NativeWebTimelineDescriptionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimelineDescriptionMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-timeline-item.</summary>
public sealed partial class NativeWebTimelineItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimelineItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-timeline-marker.</summary>
public sealed partial class NativeWebTimelineMarkerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimelineMarkerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-timeline-time.</summary>
public sealed partial class NativeWebTimelineTimeMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimelineTimeMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Time child used by this part.</summary>
    public NativeWebTimelineTimeMarkup Time(string dateTime, string text)
    {
        Markup.Child($"<time datetime=\"{TextMarkup.Encode(dateTime)}\">{TextMarkup.Encode(text)}</time>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-timeline-title.</summary>
public sealed partial class NativeWebTimelineTitleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebTimelineTitleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the timeline entry.</summary>
public static class NativeWebTimelineElements
{
    /// <summary>Builds a ui-timeline for composition inside another element.</summary>
    public static IHtmlContent NativeWebTimeline<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTimelineMarkup> configure)
    {
        var element = new NativeWebTimelineMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-timeline and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimeline, TModel> NativeWebTimeline<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimelineMarkup> configure)
    {
        var element = new NativeWebTimelineMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimeline>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-timeline-connector for composition inside another element.</summary>
    public static IHtmlContent NativeWebTimelineConnector<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTimelineConnectorMarkup> configure)
    {
        var element = new NativeWebTimelineConnectorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-timeline-connector and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimelineConnector, TModel> NativeWebTimelineConnector<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimelineConnectorMarkup> configure)
    {
        var element = new NativeWebTimelineConnectorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimelineConnector>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-timeline-description for composition inside another element.</summary>
    public static IHtmlContent NativeWebTimelineDescription<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTimelineDescriptionMarkup> configure)
    {
        var element = new NativeWebTimelineDescriptionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-timeline-description and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimelineDescription, TModel> NativeWebTimelineDescription<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimelineDescriptionMarkup> configure)
    {
        var element = new NativeWebTimelineDescriptionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimelineDescription>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-timeline-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebTimelineItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTimelineItemMarkup> configure)
    {
        var element = new NativeWebTimelineItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-timeline-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimelineItem, TModel> NativeWebTimelineItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimelineItemMarkup> configure)
    {
        var element = new NativeWebTimelineItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimelineItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-timeline-marker for composition inside another element.</summary>
    public static IHtmlContent NativeWebTimelineMarker<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTimelineMarkerMarkup> configure)
    {
        var element = new NativeWebTimelineMarkerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-timeline-marker and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimelineMarker, TModel> NativeWebTimelineMarker<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimelineMarkerMarkup> configure)
    {
        var element = new NativeWebTimelineMarkerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimelineMarker>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-timeline-time for composition inside another element.</summary>
    public static IHtmlContent NativeWebTimelineTime<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTimelineTimeMarkup> configure)
    {
        var element = new NativeWebTimelineTimeMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-timeline-time and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimelineTime, TModel> NativeWebTimelineTime<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimelineTimeMarkup> configure)
    {
        var element = new NativeWebTimelineTimeMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimelineTime>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-timeline-title for composition inside another element.</summary>
    public static IHtmlContent NativeWebTimelineTitle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebTimelineTitleMarkup> configure)
    {
        var element = new NativeWebTimelineTitleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-timeline-title and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebTimelineTitle, TModel> NativeWebTimelineTitle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebTimelineTitleMarkup> configure)
    {
        var element = new NativeWebTimelineTitleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebTimelineTitle>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
