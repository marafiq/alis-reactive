#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-radio.</summary>
public sealed partial class NativeWebRadioMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRadioMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-radio-group.</summary>
public sealed partial class NativeWebRadioGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRadioGroupMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-radio-indicator.</summary>
public sealed partial class NativeWebRadioIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRadioIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the radio entry.</summary>
public static class NativeWebRadioElements
{
    /// <summary>Builds a ui-radio for composition inside another element.</summary>
    public static IHtmlContent NativeWebRadio<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebRadioMarkup> configure)
    {
        var element = new NativeWebRadioMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-radio and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRadio, TModel> NativeWebRadio<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRadioMarkup> configure)
    {
        var element = new NativeWebRadioMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRadio>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-radio-group for composition inside another element.</summary>
    public static IHtmlContent NativeWebRadioGroup<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebRadioGroupMarkup> configure)
    {
        var element = new NativeWebRadioGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-radio-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRadioGroup, TModel> NativeWebRadioGroup<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRadioGroupMarkup> configure)
    {
        var element = new NativeWebRadioGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRadioGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-radio-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebRadioIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebRadioIndicatorMarkup> configure)
    {
        var element = new NativeWebRadioIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-radio-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRadioIndicator, TModel> NativeWebRadioIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRadioIndicatorMarkup> configure)
    {
        var element = new NativeWebRadioIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRadioIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
