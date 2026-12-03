#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-password-input.</summary>
public sealed partial class NativeWebPasswordInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPasswordInputMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebPasswordInputMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-password-input-toggle.</summary>
public sealed partial class NativeWebPasswordInputToggleMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebPasswordInputToggleMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Link child used by this part.</summary>
    public NativeWebPasswordInputToggleMarkup Link(Uri href, string text)
    {
        Markup.Child($"<a href=\"{TextMarkup.Url(href)}\">{TextMarkup.Encode(text)}</a>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPasswordInputToggleMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebPasswordInputToggleMarkup Button(IHtmlString content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>The Razor helpers for the password-input entry.</summary>
public static class NativeWebPasswordInputElements
{
    /// <summary>Builds a ui-password-input for composition inside another element.</summary>
    public static IHtmlString NativeWebPasswordInput<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPasswordInputMarkup> configure)
    {
        var element = new NativeWebPasswordInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-password-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPasswordInput, TModel> NativeWebPasswordInput<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPasswordInputMarkup> configure)
    {
        var element = new NativeWebPasswordInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPasswordInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-password-input-toggle for composition inside another element.</summary>
    public static IHtmlString NativeWebPasswordInputToggle<TModel>(this HtmlHelper<TModel> html, Action<NativeWebPasswordInputToggleMarkup> configure)
    {
        var element = new NativeWebPasswordInputToggleMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-password-input-toggle and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebPasswordInputToggle, TModel> NativeWebPasswordInputToggle<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebPasswordInputToggleMarkup> configure)
    {
        var element = new NativeWebPasswordInputToggleMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebPasswordInputToggle>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
