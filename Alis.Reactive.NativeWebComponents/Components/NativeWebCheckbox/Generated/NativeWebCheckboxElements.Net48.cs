#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-checkbox.</summary>
public sealed partial class NativeWebCheckboxMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCheckboxMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-checkbox-group.</summary>
public sealed partial class NativeWebCheckboxGroupMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCheckboxGroupMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-checkbox-indicator.</summary>
public sealed partial class NativeWebCheckboxIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCheckboxIndicatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the checkbox entry.</summary>
public static class NativeWebCheckboxElements
{
    /// <summary>Builds a ui-checkbox for composition inside another element.</summary>
    public static IHtmlString NativeWebCheckbox<TModel>(this HtmlHelper<TModel> html, Action<NativeWebCheckboxMarkup> configure)
    {
        var element = new NativeWebCheckboxMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-checkbox and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCheckbox, TModel> NativeWebCheckbox<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCheckboxMarkup> configure)
    {
        var element = new NativeWebCheckboxMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCheckbox>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-checkbox-group for composition inside another element.</summary>
    public static IHtmlString NativeWebCheckboxGroup<TModel>(this HtmlHelper<TModel> html, Action<NativeWebCheckboxGroupMarkup> configure)
    {
        var element = new NativeWebCheckboxGroupMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-checkbox-group and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCheckboxGroup, TModel> NativeWebCheckboxGroup<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCheckboxGroupMarkup> configure)
    {
        var element = new NativeWebCheckboxGroupMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCheckboxGroup>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-checkbox-indicator for composition inside another element.</summary>
    public static IHtmlString NativeWebCheckboxIndicator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebCheckboxIndicatorMarkup> configure)
    {
        var element = new NativeWebCheckboxIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-checkbox-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCheckboxIndicator, TModel> NativeWebCheckboxIndicator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCheckboxIndicatorMarkup> configure)
    {
        var element = new NativeWebCheckboxIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCheckboxIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
