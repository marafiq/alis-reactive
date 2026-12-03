#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-switch.</summary>
public sealed partial class NativeWebSwitchMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSwitchMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-switch-thumb.</summary>
public sealed partial class NativeWebSwitchThumbMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSwitchThumbMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the switch entry.</summary>
public static class NativeWebSwitchElements
{
    /// <summary>Builds a ui-switch for composition inside another element.</summary>
    public static IHtmlContent NativeWebSwitch<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSwitchMarkup> configure)
    {
        var element = new NativeWebSwitchMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-switch and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSwitch, TModel> NativeWebSwitch<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSwitchMarkup> configure)
    {
        var element = new NativeWebSwitchMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSwitch>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-switch-thumb for composition inside another element.</summary>
    public static IHtmlContent NativeWebSwitchThumb<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSwitchThumbMarkup> configure)
    {
        var element = new NativeWebSwitchThumbMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-switch-thumb and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSwitchThumb, TModel> NativeWebSwitchThumb<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSwitchThumbMarkup> configure)
    {
        var element = new NativeWebSwitchThumbMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSwitchThumb>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
