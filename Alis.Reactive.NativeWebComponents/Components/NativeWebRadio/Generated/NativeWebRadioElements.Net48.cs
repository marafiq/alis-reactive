#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-radio.</summary>
public sealed partial class NativeWebRadioMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRadioMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-radio-group.</summary>
public sealed partial class NativeWebRadioGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRadioGroupMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-radio-indicator.</summary>
public sealed partial class NativeWebRadioIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebRadioIndicatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the radio entry.</summary>
public static class NativeWebRadioElements
{
    /// <summary>Builds a ui-radio for composition inside another element.</summary>
    public static IHtmlString NativeWebRadio<TModel>(this HtmlHelper<TModel> html, Action<NativeWebRadioMarkup> configure)
    {
        var element = new NativeWebRadioMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-radio and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRadio, TModel> NativeWebRadio<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRadioMarkup> configure)
    {
        var element = new NativeWebRadioMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRadio>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-radio-group for composition inside another element.</summary>
    public static IHtmlString NativeWebRadioGroup<TModel>(this HtmlHelper<TModel> html, Action<NativeWebRadioGroupMarkup> configure)
    {
        var element = new NativeWebRadioGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-radio-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRadioGroup, TModel> NativeWebRadioGroup<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRadioGroupMarkup> configure)
    {
        var element = new NativeWebRadioGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRadioGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-radio-indicator for composition inside another element.</summary>
    public static IHtmlString NativeWebRadioIndicator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebRadioIndicatorMarkup> configure)
    {
        var element = new NativeWebRadioIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-radio-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebRadioIndicator, TModel> NativeWebRadioIndicator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebRadioIndicatorMarkup> configure)
    {
        var element = new NativeWebRadioIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebRadioIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
