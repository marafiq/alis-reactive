#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-image-cropper.</summary>
public sealed partial class NativeWebImageCropperMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-image-cropper-flip.</summary>
public sealed partial class NativeWebImageCropperFlipMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperFlipMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-image-cropper-grid.</summary>
public sealed partial class NativeWebImageCropperGridMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperGridMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-image-cropper-handle.</summary>
public sealed partial class NativeWebImageCropperHandleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperHandleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-image-cropper-image.</summary>
public sealed partial class NativeWebImageCropperImageMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperImageMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Image child used by this part.</summary>
    public NativeWebImageCropperImageMarkup Image(Uri source, string alternative)
    {
        Markup.Child($"<img src=\"{TextMarkup.Url(source)}\" alt=\"{TextMarkup.Encode(alternative)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-image-cropper-rotate.</summary>
public sealed partial class NativeWebImageCropperRotateMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperRotateMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-image-cropper-selection.</summary>
public sealed partial class NativeWebImageCropperSelectionMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperSelectionMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-image-cropper-viewport.</summary>
public sealed partial class NativeWebImageCropperViewportMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperViewportMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-image-cropper-zoom.</summary>
public sealed partial class NativeWebImageCropperZoomMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebImageCropperZoomMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the image-cropper entry.</summary>
public static class NativeWebImageCropperElements
{
    /// <summary>Builds a ui-image-cropper for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropper<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperMarkup> configure)
    {
        var element = new NativeWebImageCropperMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropper, TModel> NativeWebImageCropper<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperMarkup> configure)
    {
        var element = new NativeWebImageCropperMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropper>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-image-cropper-flip for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropperFlip<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperFlipMarkup> configure)
    {
        var element = new NativeWebImageCropperFlipMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper-flip and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropperFlip, TModel> NativeWebImageCropperFlip<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperFlipMarkup> configure)
    {
        var element = new NativeWebImageCropperFlipMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropperFlip>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-image-cropper-grid for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropperGrid<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperGridMarkup> configure)
    {
        var element = new NativeWebImageCropperGridMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper-grid and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropperGrid, TModel> NativeWebImageCropperGrid<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperGridMarkup> configure)
    {
        var element = new NativeWebImageCropperGridMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropperGrid>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-image-cropper-handle for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropperHandle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperHandleMarkup> configure)
    {
        var element = new NativeWebImageCropperHandleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper-handle and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropperHandle, TModel> NativeWebImageCropperHandle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperHandleMarkup> configure)
    {
        var element = new NativeWebImageCropperHandleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropperHandle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-image-cropper-image for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropperImage<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperImageMarkup> configure)
    {
        var element = new NativeWebImageCropperImageMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper-image and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropperImage, TModel> NativeWebImageCropperImage<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperImageMarkup> configure)
    {
        var element = new NativeWebImageCropperImageMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropperImage>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-image-cropper-rotate for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropperRotate<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperRotateMarkup> configure)
    {
        var element = new NativeWebImageCropperRotateMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper-rotate and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropperRotate, TModel> NativeWebImageCropperRotate<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperRotateMarkup> configure)
    {
        var element = new NativeWebImageCropperRotateMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropperRotate>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-image-cropper-selection for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropperSelection<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperSelectionMarkup> configure)
    {
        var element = new NativeWebImageCropperSelectionMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper-selection and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropperSelection, TModel> NativeWebImageCropperSelection<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperSelectionMarkup> configure)
    {
        var element = new NativeWebImageCropperSelectionMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropperSelection>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-image-cropper-viewport for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropperViewport<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperViewportMarkup> configure)
    {
        var element = new NativeWebImageCropperViewportMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper-viewport and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropperViewport, TModel> NativeWebImageCropperViewport<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperViewportMarkup> configure)
    {
        var element = new NativeWebImageCropperViewportMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropperViewport>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-image-cropper-zoom for composition inside another element.</summary>
    public static IHtmlContent NativeWebImageCropperZoom<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebImageCropperZoomMarkup> configure)
    {
        var element = new NativeWebImageCropperZoomMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-image-cropper-zoom and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebImageCropperZoom, TModel> NativeWebImageCropperZoom<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebImageCropperZoomMarkup> configure)
    {
        var element = new NativeWebImageCropperZoomMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebImageCropperZoom>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
