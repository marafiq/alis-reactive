#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-color-picker.</summary>
public sealed partial class NativeWebColorPickerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-area.</summary>
public sealed partial class NativeWebColorPickerAreaMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerAreaMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-area-canvas.</summary>
public sealed partial class NativeWebColorPickerAreaCanvasMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerAreaCanvasMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-area-thumb.</summary>
public sealed partial class NativeWebColorPickerAreaThumbMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerAreaThumbMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-channel-input.</summary>
public sealed partial class NativeWebColorPickerChannelInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerChannelInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-eye-dropper.</summary>
public sealed partial class NativeWebColorPickerEyeDropperMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerEyeDropperMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-input.</summary>
public sealed partial class NativeWebColorPickerInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-slider.</summary>
public sealed partial class NativeWebColorPickerSliderMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerSliderMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-slider-thumb.</summary>
public sealed partial class NativeWebColorPickerSliderThumbMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerSliderThumbMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-swatch.</summary>
public sealed partial class NativeWebColorPickerSwatchMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerSwatchMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-swatch-item.</summary>
public sealed partial class NativeWebColorPickerSwatchItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerSwatchItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-color-picker-swatches.</summary>
public sealed partial class NativeWebColorPickerSwatchesMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebColorPickerSwatchesMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the color-picker entry.</summary>
public static class NativeWebColorPickerElements
{
    /// <summary>Builds a ui-color-picker for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPicker<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerMarkup> configure)
    {
        var element = new NativeWebColorPickerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPicker, TModel> NativeWebColorPicker<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerMarkup> configure)
    {
        var element = new NativeWebColorPickerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPicker>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-area for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerArea<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerAreaMarkup> configure)
    {
        var element = new NativeWebColorPickerAreaMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-area and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerArea, TModel> NativeWebColorPickerArea<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerAreaMarkup> configure)
    {
        var element = new NativeWebColorPickerAreaMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerArea>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-area-canvas for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerAreaCanvas<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerAreaCanvasMarkup> configure)
    {
        var element = new NativeWebColorPickerAreaCanvasMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-area-canvas and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerAreaCanvas, TModel> NativeWebColorPickerAreaCanvas<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerAreaCanvasMarkup> configure)
    {
        var element = new NativeWebColorPickerAreaCanvasMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerAreaCanvas>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-area-thumb for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerAreaThumb<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerAreaThumbMarkup> configure)
    {
        var element = new NativeWebColorPickerAreaThumbMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-area-thumb and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerAreaThumb, TModel> NativeWebColorPickerAreaThumb<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerAreaThumbMarkup> configure)
    {
        var element = new NativeWebColorPickerAreaThumbMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerAreaThumb>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-channel-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerChannelInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerChannelInputMarkup> configure)
    {
        var element = new NativeWebColorPickerChannelInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-channel-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerChannelInput, TModel> NativeWebColorPickerChannelInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerChannelInputMarkup> configure)
    {
        var element = new NativeWebColorPickerChannelInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerChannelInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-eye-dropper for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerEyeDropper<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerEyeDropperMarkup> configure)
    {
        var element = new NativeWebColorPickerEyeDropperMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-eye-dropper and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerEyeDropper, TModel> NativeWebColorPickerEyeDropper<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerEyeDropperMarkup> configure)
    {
        var element = new NativeWebColorPickerEyeDropperMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerEyeDropper>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerInputMarkup> configure)
    {
        var element = new NativeWebColorPickerInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerInput, TModel> NativeWebColorPickerInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerInputMarkup> configure)
    {
        var element = new NativeWebColorPickerInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-slider for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerSlider<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerSliderMarkup> configure)
    {
        var element = new NativeWebColorPickerSliderMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-slider and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerSlider, TModel> NativeWebColorPickerSlider<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerSliderMarkup> configure)
    {
        var element = new NativeWebColorPickerSliderMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerSlider>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-slider-thumb for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerSliderThumb<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerSliderThumbMarkup> configure)
    {
        var element = new NativeWebColorPickerSliderThumbMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-slider-thumb and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerSliderThumb, TModel> NativeWebColorPickerSliderThumb<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerSliderThumbMarkup> configure)
    {
        var element = new NativeWebColorPickerSliderThumbMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerSliderThumb>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-swatch for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerSwatch<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerSwatchMarkup> configure)
    {
        var element = new NativeWebColorPickerSwatchMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-swatch and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerSwatch, TModel> NativeWebColorPickerSwatch<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerSwatchMarkup> configure)
    {
        var element = new NativeWebColorPickerSwatchMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerSwatch>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-swatch-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerSwatchItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerSwatchItemMarkup> configure)
    {
        var element = new NativeWebColorPickerSwatchItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-swatch-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerSwatchItem, TModel> NativeWebColorPickerSwatchItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerSwatchItemMarkup> configure)
    {
        var element = new NativeWebColorPickerSwatchItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerSwatchItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-color-picker-swatches for composition inside another element.</summary>
    public static IHtmlContent NativeWebColorPickerSwatches<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebColorPickerSwatchesMarkup> configure)
    {
        var element = new NativeWebColorPickerSwatchesMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-color-picker-swatches and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebColorPickerSwatches, TModel> NativeWebColorPickerSwatches<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebColorPickerSwatchesMarkup> configure)
    {
        var element = new NativeWebColorPickerSwatchesMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebColorPickerSwatches>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
