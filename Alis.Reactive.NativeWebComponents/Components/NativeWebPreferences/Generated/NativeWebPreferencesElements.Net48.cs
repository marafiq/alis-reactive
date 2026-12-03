#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-preferences.</summary>
public sealed partial class NativeWebPreferencesMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPreferencesMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the preferences entry.</summary>
public static class NativeWebPreferencesElements
{
    /// <summary>Builds a ui-preferences for composition inside another element.</summary>
    public static IHtmlString NativeWebPreferences<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPreferencesMarkup> configure)
    {
        var element = new NativeWebPreferencesMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-preferences and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPreferences, TModel> NativeWebPreferences<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPreferencesMarkup> configure)
    {
        var element = new NativeWebPreferencesMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPreferences>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Registers a typed callback for ui-preferences.</summary>
    public static Rendered<NativeWebPreferences.PreferencesItemStorageSubscribeListener, TModel> NativeWebPreferencesPreferencesItemStorageSubscribeListener<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebPreferences.PreferencesItemStorageSubscribeListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));

    /// <summary>Registers a typed callback for ui-preferences.</summary>
    public static Rendered<NativeWebPreferences.PreferencesItemSubscribeListener, TModel> NativeWebPreferencesPreferencesItemSubscribeListener<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id)
        => plan.Render<NativeWebPreferences.PreferencesItemSubscribeListener>(id, FieldMarkup.Html(TextMarkup.Listener(id)));
}
#endif
