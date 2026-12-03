#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-slider.</summary>
public sealed partial class NativeWebSliderMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-control.</summary>
public sealed partial class NativeWebSliderControlMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderControlMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-indicator.</summary>
public sealed partial class NativeWebSliderIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderIndicatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-thumb.</summary>
public sealed partial class NativeWebSliderThumbMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderThumbMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-thumb-input.</summary>
public sealed partial class NativeWebSliderThumbInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderThumbInputMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-track.</summary>
public sealed partial class NativeWebSliderTrackMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderTrackMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-slider-value.</summary>
public sealed partial class NativeWebSliderValueMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSliderValueMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the slider entry.</summary>
public static class NativeWebSliderElements
{
    /// <summary>Builds a ui-slider for composition inside another element.</summary>
    public static IHtmlString NativeWebSlider<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSliderMarkup> configure)
    {
        var element = new NativeWebSliderMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSlider, TModel> NativeWebSlider<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderMarkup> configure)
    {
        var element = new NativeWebSliderMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSlider>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-control for composition inside another element.</summary>
    public static IHtmlString NativeWebSliderControl<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSliderControlMarkup> configure)
    {
        var element = new NativeWebSliderControlMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-control and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderControl, TModel> NativeWebSliderControl<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderControlMarkup> configure)
    {
        var element = new NativeWebSliderControlMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderControl>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-indicator for composition inside another element.</summary>
    public static IHtmlString NativeWebSliderIndicator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSliderIndicatorMarkup> configure)
    {
        var element = new NativeWebSliderIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderIndicator, TModel> NativeWebSliderIndicator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderIndicatorMarkup> configure)
    {
        var element = new NativeWebSliderIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-thumb for composition inside another element.</summary>
    public static IHtmlString NativeWebSliderThumb<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSliderThumbMarkup> configure)
    {
        var element = new NativeWebSliderThumbMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-thumb and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderThumb, TModel> NativeWebSliderThumb<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderThumbMarkup> configure)
    {
        var element = new NativeWebSliderThumbMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderThumb>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-thumb-input for composition inside another element.</summary>
    public static IHtmlString NativeWebSliderThumbInput<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSliderThumbInputMarkup> configure)
    {
        var element = new NativeWebSliderThumbInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-thumb-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderThumbInput, TModel> NativeWebSliderThumbInput<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderThumbInputMarkup> configure)
    {
        var element = new NativeWebSliderThumbInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderThumbInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-track for composition inside another element.</summary>
    public static IHtmlString NativeWebSliderTrack<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSliderTrackMarkup> configure)
    {
        var element = new NativeWebSliderTrackMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-track and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderTrack, TModel> NativeWebSliderTrack<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderTrackMarkup> configure)
    {
        var element = new NativeWebSliderTrackMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderTrack>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-slider-value for composition inside another element.</summary>
    public static IHtmlString NativeWebSliderValue<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSliderValueMarkup> configure)
    {
        var element = new NativeWebSliderValueMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-slider-value and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSliderValue, TModel> NativeWebSliderValue<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSliderValueMarkup> configure)
    {
        var element = new NativeWebSliderValueMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSliderValue>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
