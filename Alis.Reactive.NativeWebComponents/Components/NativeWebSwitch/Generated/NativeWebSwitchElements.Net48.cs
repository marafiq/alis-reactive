#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-switch.</summary>
public sealed partial class NativeWebSwitchMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSwitchMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-switch-thumb.</summary>
public sealed partial class NativeWebSwitchThumbMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSwitchThumbMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the switch entry.</summary>
public static class NativeWebSwitchElements
{
    /// <summary>Builds a ui-switch for composition inside another element.</summary>
    public static IHtmlString NativeWebSwitch<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSwitchMarkup> configure)
    {
        var element = new NativeWebSwitchMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-switch and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSwitch, TModel> NativeWebSwitch<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSwitchMarkup> configure)
    {
        var element = new NativeWebSwitchMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSwitch>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-switch-thumb for composition inside another element.</summary>
    public static IHtmlString NativeWebSwitchThumb<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSwitchThumbMarkup> configure)
    {
        var element = new NativeWebSwitchThumbMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-switch-thumb and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSwitchThumb, TModel> NativeWebSwitchThumb<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSwitchThumbMarkup> configure)
    {
        var element = new NativeWebSwitchThumbMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSwitchThumb>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
