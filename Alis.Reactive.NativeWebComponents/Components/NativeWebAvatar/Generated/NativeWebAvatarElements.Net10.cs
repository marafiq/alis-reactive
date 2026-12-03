#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-avatar.</summary>
public sealed partial class NativeWebAvatarMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAvatarMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Image child used by this part.</summary>
    public NativeWebAvatarMarkup Image(Uri source, string alternative)
    {
        Markup.Child($"<img src=\"{TextMarkup.Url(source)}\" alt=\"{TextMarkup.Encode(alternative)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-avatar-fallback.</summary>
public sealed partial class NativeWebAvatarFallbackMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebAvatarFallbackMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the avatar entry.</summary>
public static class NativeWebAvatarElements
{
    /// <summary>Builds a ui-avatar for composition inside another element.</summary>
    public static IHtmlContent NativeWebAvatar<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAvatarMarkup> configure)
    {
        var element = new NativeWebAvatarMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-avatar and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAvatar, TModel> NativeWebAvatar<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAvatarMarkup> configure)
    {
        var element = new NativeWebAvatarMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAvatar>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-avatar-fallback for composition inside another element.</summary>
    public static IHtmlContent NativeWebAvatarFallback<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebAvatarFallbackMarkup> configure)
    {
        var element = new NativeWebAvatarFallbackMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-avatar-fallback and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebAvatarFallback, TModel> NativeWebAvatarFallback<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebAvatarFallbackMarkup> configure)
    {
        var element = new NativeWebAvatarFallbackMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebAvatarFallback>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
