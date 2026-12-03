#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-input.</summary>
public sealed partial class NativeWebInputMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebInputMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Input child used by this part.</summary>
    public NativeWebInputMarkup Input(string label)
    {
        Markup.Child($"<input aria-label=\"{TextMarkup.Encode(label)}\" />");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-input-clear.</summary>
public sealed partial class NativeWebInputClearMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebInputClearMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebInputClearMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebInputClearMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-input-group.</summary>
public sealed partial class NativeWebInputGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebInputGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the input entry.</summary>
public static class NativeWebInputElements
{
    /// <summary>Builds a ui-input for composition inside another element.</summary>
    public static IHtmlContent NativeWebInput<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebInputMarkup> configure)
    {
        var element = new NativeWebInputMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-input and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebInput, TModel> NativeWebInput<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebInputMarkup> configure)
    {
        var element = new NativeWebInputMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebInput>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-input-clear for composition inside another element.</summary>
    public static IHtmlContent NativeWebInputClear<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebInputClearMarkup> configure)
    {
        var element = new NativeWebInputClearMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-input-clear and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebInputClear, TModel> NativeWebInputClear<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebInputClearMarkup> configure)
    {
        var element = new NativeWebInputClearMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebInputClear>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-input-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebInputGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebInputGroupMarkup> configure)
    {
        var element = new NativeWebInputGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-input-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebInputGroup, TModel> NativeWebInputGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebInputGroupMarkup> configure)
    {
        var element = new NativeWebInputGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebInputGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
