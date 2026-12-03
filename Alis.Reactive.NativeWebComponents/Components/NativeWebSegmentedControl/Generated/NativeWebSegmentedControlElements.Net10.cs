#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-segmented-control.</summary>
public sealed partial class NativeWebSegmentedControlMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSegmentedControlMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-segmented-control-indicator.</summary>
public sealed partial class NativeWebSegmentedControlIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSegmentedControlIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-segmented-control-item.</summary>
public sealed partial class NativeWebSegmentedControlItemMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebSegmentedControlItemMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the segmented-control entry.</summary>
public static class NativeWebSegmentedControlElements
{
    /// <summary>Builds a ui-segmented-control for composition inside another element.</summary>
    public static IHtmlContent NativeWebSegmentedControl<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSegmentedControlMarkup> configure)
    {
        var element = new NativeWebSegmentedControlMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-segmented-control and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSegmentedControl, TModel> NativeWebSegmentedControl<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSegmentedControlMarkup> configure)
    {
        var element = new NativeWebSegmentedControlMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSegmentedControl>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-segmented-control-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebSegmentedControlIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSegmentedControlIndicatorMarkup> configure)
    {
        var element = new NativeWebSegmentedControlIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-segmented-control-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSegmentedControlIndicator, TModel> NativeWebSegmentedControlIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSegmentedControlIndicatorMarkup> configure)
    {
        var element = new NativeWebSegmentedControlIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSegmentedControlIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-segmented-control-item for composition inside another element.</summary>
    public static IHtmlContent NativeWebSegmentedControlItem<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebSegmentedControlItemMarkup> configure)
    {
        var element = new NativeWebSegmentedControlItemMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-segmented-control-item and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebSegmentedControlItem, TModel> NativeWebSegmentedControlItem<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebSegmentedControlItemMarkup> configure)
    {
        var element = new NativeWebSegmentedControlItemMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebSegmentedControlItem>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
