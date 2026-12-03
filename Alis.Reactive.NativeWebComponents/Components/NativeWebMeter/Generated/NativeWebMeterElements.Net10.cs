#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-meter.</summary>
public sealed partial class NativeWebMeterMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMeterMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-meter-indicator.</summary>
public sealed partial class NativeWebMeterIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMeterIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-meter-label.</summary>
public sealed partial class NativeWebMeterLabelMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMeterLabelMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-meter-track.</summary>
public sealed partial class NativeWebMeterTrackMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMeterTrackMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-meter-value.</summary>
public sealed partial class NativeWebMeterValueMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebMeterValueMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the meter entry.</summary>
public static class NativeWebMeterElements
{
    /// <summary>Builds a ui-meter for composition inside another element.</summary>
    public static IHtmlContent NativeWebMeter<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMeterMarkup> configure)
    {
        var element = new NativeWebMeterMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-meter and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMeter, TModel> NativeWebMeter<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMeterMarkup> configure)
    {
        var element = new NativeWebMeterMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMeter>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-meter-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebMeterIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMeterIndicatorMarkup> configure)
    {
        var element = new NativeWebMeterIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-meter-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMeterIndicator, TModel> NativeWebMeterIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMeterIndicatorMarkup> configure)
    {
        var element = new NativeWebMeterIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMeterIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-meter-label for composition inside another element.</summary>
    public static IHtmlContent NativeWebMeterLabel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMeterLabelMarkup> configure)
    {
        var element = new NativeWebMeterLabelMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-meter-label and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMeterLabel, TModel> NativeWebMeterLabel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMeterLabelMarkup> configure)
    {
        var element = new NativeWebMeterLabelMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMeterLabel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-meter-track for composition inside another element.</summary>
    public static IHtmlContent NativeWebMeterTrack<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMeterTrackMarkup> configure)
    {
        var element = new NativeWebMeterTrackMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-meter-track and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMeterTrack, TModel> NativeWebMeterTrack<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMeterTrackMarkup> configure)
    {
        var element = new NativeWebMeterTrackMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMeterTrack>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-meter-value for composition inside another element.</summary>
    public static IHtmlContent NativeWebMeterValue<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebMeterValueMarkup> configure)
    {
        var element = new NativeWebMeterValueMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-meter-value and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebMeterValue, TModel> NativeWebMeterValue<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebMeterValueMarkup> configure)
    {
        var element = new NativeWebMeterValueMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebMeterValue>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
