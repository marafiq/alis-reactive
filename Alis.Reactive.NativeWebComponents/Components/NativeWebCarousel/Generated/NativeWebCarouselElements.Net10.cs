#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-carousel.</summary>
public sealed partial class NativeWebCarouselMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-carousel-content.</summary>
public sealed partial class NativeWebCarouselContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-carousel-indicator.</summary>
public sealed partial class NativeWebCarouselIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-carousel-indicator-group.</summary>
public sealed partial class NativeWebCarouselIndicatorGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselIndicatorGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-carousel-item.</summary>
public sealed partial class NativeWebCarouselItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-carousel-next.</summary>
public sealed partial class NativeWebCarouselNextMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselNextMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCarouselNextMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCarouselNextMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-carousel-play-toggle.</summary>
public sealed partial class NativeWebCarouselPlayToggleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselPlayToggleMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-carousel-previous.</summary>
public sealed partial class NativeWebCarouselPreviousMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselPreviousMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCarouselPreviousMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCarouselPreviousMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-carousel-viewport.</summary>
public sealed partial class NativeWebCarouselViewportMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCarouselViewportMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the carousel entry.</summary>
public static class NativeWebCarouselElements
{
    /// <summary>Builds a ui-carousel for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarousel<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselMarkup> configure)
    {
        var element = new NativeWebCarouselMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarousel, TModel> NativeWebCarousel<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselMarkup> configure)
    {
        var element = new NativeWebCarouselMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarousel>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-carousel-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarouselContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselContentMarkup> configure)
    {
        var element = new NativeWebCarouselContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarouselContent, TModel> NativeWebCarouselContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselContentMarkup> configure)
    {
        var element = new NativeWebCarouselContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarouselContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-carousel-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarouselIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselIndicatorMarkup> configure)
    {
        var element = new NativeWebCarouselIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarouselIndicator, TModel> NativeWebCarouselIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselIndicatorMarkup> configure)
    {
        var element = new NativeWebCarouselIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarouselIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-carousel-indicator-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarouselIndicatorGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselIndicatorGroupMarkup> configure)
    {
        var element = new NativeWebCarouselIndicatorGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel-indicator-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarouselIndicatorGroup, TModel> NativeWebCarouselIndicatorGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselIndicatorGroupMarkup> configure)
    {
        var element = new NativeWebCarouselIndicatorGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarouselIndicatorGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-carousel-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarouselItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselItemMarkup> configure)
    {
        var element = new NativeWebCarouselItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarouselItem, TModel> NativeWebCarouselItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselItemMarkup> configure)
    {
        var element = new NativeWebCarouselItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarouselItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-carousel-next for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarouselNext<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselNextMarkup> configure)
    {
        var element = new NativeWebCarouselNextMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel-next and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarouselNext, TModel> NativeWebCarouselNext<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselNextMarkup> configure)
    {
        var element = new NativeWebCarouselNextMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarouselNext>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-carousel-play-toggle for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarouselPlayToggle<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselPlayToggleMarkup> configure)
    {
        var element = new NativeWebCarouselPlayToggleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel-play-toggle and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarouselPlayToggle, TModel> NativeWebCarouselPlayToggle<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselPlayToggleMarkup> configure)
    {
        var element = new NativeWebCarouselPlayToggleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarouselPlayToggle>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-carousel-previous for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarouselPrevious<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselPreviousMarkup> configure)
    {
        var element = new NativeWebCarouselPreviousMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel-previous and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarouselPrevious, TModel> NativeWebCarouselPrevious<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselPreviousMarkup> configure)
    {
        var element = new NativeWebCarouselPreviousMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarouselPrevious>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-carousel-viewport for composition inside another element.</summary>
    public static IHtmlContent NativeWebCarouselViewport<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCarouselViewportMarkup> configure)
    {
        var element = new NativeWebCarouselViewportMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-carousel-viewport and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCarouselViewport, TModel> NativeWebCarouselViewport<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCarouselViewportMarkup> configure)
    {
        var element = new NativeWebCarouselViewportMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCarouselViewport>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
