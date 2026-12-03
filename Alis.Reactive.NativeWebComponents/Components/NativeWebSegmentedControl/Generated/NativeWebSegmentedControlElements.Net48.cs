#if NET48
using System;
using System.Web;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-segmented-control.</summary>
public sealed partial class NativeWebSegmentedControlMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSegmentedControlMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-segmented-control-indicator.</summary>
public sealed partial class NativeWebSegmentedControlIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSegmentedControlIndicatorMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-segmented-control-item.</summary>
public sealed partial class NativeWebSegmentedControlItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSegmentedControlItemMarkup Child(IHtmlString child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the segmented-control entry.</summary>
public static class NativeWebSegmentedControlElements
{
    /// <summary>Builds a ui-segmented-control for composition inside another element.</summary>
    public static IHtmlString NativeWebSegmentedControl<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSegmentedControlMarkup> configure)
    {
        var element = new NativeWebSegmentedControlMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-segmented-control and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSegmentedControl, TModel> NativeWebSegmentedControl<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSegmentedControlMarkup> configure)
    {
        var element = new NativeWebSegmentedControlMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSegmentedControl>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-segmented-control-indicator for composition inside another element.</summary>
    public static IHtmlString NativeWebSegmentedControlIndicator<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSegmentedControlIndicatorMarkup> configure)
    {
        var element = new NativeWebSegmentedControlIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-segmented-control-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSegmentedControlIndicator, TModel> NativeWebSegmentedControlIndicator<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSegmentedControlIndicatorMarkup> configure)
    {
        var element = new NativeWebSegmentedControlIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSegmentedControlIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-segmented-control-item for composition inside another element.</summary>
    public static IHtmlString NativeWebSegmentedControlItem<TModel>(this HtmlHelper<TModel> html, Action<NativeWebSegmentedControlItemMarkup> configure)
    {
        var element = new NativeWebSegmentedControlItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-segmented-control-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSegmentedControlItem, TModel> NativeWebSegmentedControlItem<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSegmentedControlItemMarkup> configure)
    {
        var element = new NativeWebSegmentedControlItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSegmentedControlItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
