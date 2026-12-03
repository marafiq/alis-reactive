#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-scroll-area.</summary>
public sealed partial class NativeWebScrollAreaMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebScrollAreaMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-scroll-area-content.</summary>
public sealed partial class NativeWebScrollAreaContentMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebScrollAreaContentMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-scroll-area-corner.</summary>
public sealed partial class NativeWebScrollAreaCornerMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebScrollAreaCornerMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-scroll-area-scroll-to-end.</summary>
public sealed partial class NativeWebScrollAreaScrollToEndMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebScrollAreaScrollToEndMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebScrollAreaScrollToEndMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebScrollAreaScrollToEndMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebScrollAreaScrollToEndMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-scroll-area-scrollbar.</summary>
public sealed partial class NativeWebScrollAreaScrollbarMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebScrollAreaScrollbarMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-scroll-area-thumb.</summary>
public sealed partial class NativeWebScrollAreaThumbMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebScrollAreaThumbMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-scroll-area-viewport.</summary>
public sealed partial class NativeWebScrollAreaViewportMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebScrollAreaViewportMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the scroll-area entry.</summary>
public static class NativeWebScrollAreaElements
{
    /// <summary>Builds a ui-scroll-area for composition inside another element.</summary>
    public static IHtmlContent NativeWebScrollArea<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebScrollAreaMarkup> configure)
    {
        var element = new NativeWebScrollAreaMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-scroll-area and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebScrollArea, TModel> NativeWebScrollArea<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebScrollAreaMarkup> configure)
    {
        var element = new NativeWebScrollAreaMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebScrollArea>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-scroll-area-content for composition inside another element.</summary>
    public static IHtmlContent NativeWebScrollAreaContent<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebScrollAreaContentMarkup> configure)
    {
        var element = new NativeWebScrollAreaContentMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-scroll-area-content and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebScrollAreaContent, TModel> NativeWebScrollAreaContent<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebScrollAreaContentMarkup> configure)
    {
        var element = new NativeWebScrollAreaContentMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebScrollAreaContent>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-scroll-area-corner for composition inside another element.</summary>
    public static IHtmlContent NativeWebScrollAreaCorner<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebScrollAreaCornerMarkup> configure)
    {
        var element = new NativeWebScrollAreaCornerMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-scroll-area-corner and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebScrollAreaCorner, TModel> NativeWebScrollAreaCorner<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebScrollAreaCornerMarkup> configure)
    {
        var element = new NativeWebScrollAreaCornerMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebScrollAreaCorner>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-scroll-area-scroll-to-end for composition inside another element.</summary>
    public static IHtmlContent NativeWebScrollAreaScrollToEnd<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebScrollAreaScrollToEndMarkup> configure)
    {
        var element = new NativeWebScrollAreaScrollToEndMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-scroll-area-scroll-to-end and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebScrollAreaScrollToEnd, TModel> NativeWebScrollAreaScrollToEnd<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebScrollAreaScrollToEndMarkup> configure)
    {
        var element = new NativeWebScrollAreaScrollToEndMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebScrollAreaScrollToEnd>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-scroll-area-scrollbar for composition inside another element.</summary>
    public static IHtmlContent NativeWebScrollAreaScrollbar<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebScrollAreaScrollbarMarkup> configure)
    {
        var element = new NativeWebScrollAreaScrollbarMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-scroll-area-scrollbar and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebScrollAreaScrollbar, TModel> NativeWebScrollAreaScrollbar<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebScrollAreaScrollbarMarkup> configure)
    {
        var element = new NativeWebScrollAreaScrollbarMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebScrollAreaScrollbar>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-scroll-area-thumb for composition inside another element.</summary>
    public static IHtmlContent NativeWebScrollAreaThumb<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebScrollAreaThumbMarkup> configure)
    {
        var element = new NativeWebScrollAreaThumbMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-scroll-area-thumb and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebScrollAreaThumb, TModel> NativeWebScrollAreaThumb<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebScrollAreaThumbMarkup> configure)
    {
        var element = new NativeWebScrollAreaThumbMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebScrollAreaThumb>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-scroll-area-viewport for composition inside another element.</summary>
    public static IHtmlContent NativeWebScrollAreaViewport<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebScrollAreaViewportMarkup> configure)
    {
        var element = new NativeWebScrollAreaViewportMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-scroll-area-viewport and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebScrollAreaViewport, TModel> NativeWebScrollAreaViewport<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebScrollAreaViewportMarkup> configure)
    {
        var element = new NativeWebScrollAreaViewportMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebScrollAreaViewport>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
