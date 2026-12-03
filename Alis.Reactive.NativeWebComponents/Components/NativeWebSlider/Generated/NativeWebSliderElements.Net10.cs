#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-slider.</summary>
public sealed partial class NativeWebSliderMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-control.</summary>
public sealed partial class NativeWebSliderControlMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderControlMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-indicator.</summary>
public sealed partial class NativeWebSliderIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-thumb.</summary>
public sealed partial class NativeWebSliderThumbMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderThumbMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-thumb-input.</summary>
public sealed partial class NativeWebSliderThumbInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderThumbInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-track.</summary>
public sealed partial class NativeWebSliderTrackMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderTrackMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-value.</summary>
public sealed partial class NativeWebSliderValueMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderValueMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the slider entry.</summary>
public static class NativeWebSliderElements
{
    /// <summary>Builds a ui-slider for composition inside another element.</summary>
    public static IHtmlContent NativeWebSlider<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSliderMarkup> configure)
    {
        var element = new NativeWebSliderMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSlider, TModel> NativeWebSlider<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderMarkup> configure)
    {
        var element = new NativeWebSliderMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSlider>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-control for composition inside another element.</summary>
    public static IHtmlContent NativeWebSliderControl<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSliderControlMarkup> configure)
    {
        var element = new NativeWebSliderControlMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-control and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderControl, TModel> NativeWebSliderControl<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderControlMarkup> configure)
    {
        var element = new NativeWebSliderControlMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderControl>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebSliderIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSliderIndicatorMarkup> configure)
    {
        var element = new NativeWebSliderIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderIndicator, TModel> NativeWebSliderIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderIndicatorMarkup> configure)
    {
        var element = new NativeWebSliderIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-thumb for composition inside another element.</summary>
    public static IHtmlContent NativeWebSliderThumb<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSliderThumbMarkup> configure)
    {
        var element = new NativeWebSliderThumbMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-thumb and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderThumb, TModel> NativeWebSliderThumb<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderThumbMarkup> configure)
    {
        var element = new NativeWebSliderThumbMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderThumb>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-thumb-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebSliderThumbInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSliderThumbInputMarkup> configure)
    {
        var element = new NativeWebSliderThumbInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-thumb-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderThumbInput, TModel> NativeWebSliderThumbInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderThumbInputMarkup> configure)
    {
        var element = new NativeWebSliderThumbInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderThumbInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-track for composition inside another element.</summary>
    public static IHtmlContent NativeWebSliderTrack<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSliderTrackMarkup> configure)
    {
        var element = new NativeWebSliderTrackMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-track and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderTrack, TModel> NativeWebSliderTrack<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderTrackMarkup> configure)
    {
        var element = new NativeWebSliderTrackMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderTrack>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-value for composition inside another element.</summary>
    public static IHtmlContent NativeWebSliderValue<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSliderValueMarkup> configure)
    {
        var element = new NativeWebSliderValueMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-value and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderValue, TModel> NativeWebSliderValue<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderValueMarkup> configure)
    {
        var element = new NativeWebSliderValueMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderValue>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
