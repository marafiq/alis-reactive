#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-waterfall.</summary>
public sealed partial class NativeWebWaterfallMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-axis.</summary>
public sealed partial class NativeWebWaterfallAxisMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallAxisMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-bar.</summary>
public sealed partial class NativeWebWaterfallBarMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallBarMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-cell.</summary>
public sealed partial class NativeWebWaterfallCellMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallCellMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-column-header.</summary>
public sealed partial class NativeWebWaterfallColumnHeaderMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallColumnHeaderMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-header-row.</summary>
public sealed partial class NativeWebWaterfallHeaderRowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallHeaderRowMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-indicator.</summary>
public sealed partial class NativeWebWaterfallIndicatorMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallIndicatorMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-mark.</summary>
public sealed partial class NativeWebWaterfallMarkMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallMarkMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-row.</summary>
public sealed partial class NativeWebWaterfallRowMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallRowMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-row-header.</summary>
public sealed partial class NativeWebWaterfallRowHeaderMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallRowHeaderMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-waterfall-tick.</summary>
public sealed partial class NativeWebWaterfallTickMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebWaterfallTickMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the waterfall entry.</summary>
public static class NativeWebWaterfallElements
{
    /// <summary>Builds a ui-waterfall for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfall<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallMarkup> configure)
    {
        var element = new NativeWebWaterfallMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfall, TModel> NativeWebWaterfall<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallMarkup> configure)
    {
        var element = new NativeWebWaterfallMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfall>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-axis for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallAxis<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallAxisMarkup> configure)
    {
        var element = new NativeWebWaterfallAxisMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-axis and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallAxis, TModel> NativeWebWaterfallAxis<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallAxisMarkup> configure)
    {
        var element = new NativeWebWaterfallAxisMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallAxis>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-bar for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallBar<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallBarMarkup> configure)
    {
        var element = new NativeWebWaterfallBarMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-bar and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallBar, TModel> NativeWebWaterfallBar<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallBarMarkup> configure)
    {
        var element = new NativeWebWaterfallBarMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallBar>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-cell for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallCell<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallCellMarkup> configure)
    {
        var element = new NativeWebWaterfallCellMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-cell and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallCell, TModel> NativeWebWaterfallCell<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallCellMarkup> configure)
    {
        var element = new NativeWebWaterfallCellMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallCell>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-column-header for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallColumnHeader<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallColumnHeaderMarkup> configure)
    {
        var element = new NativeWebWaterfallColumnHeaderMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-column-header and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallColumnHeader, TModel> NativeWebWaterfallColumnHeader<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallColumnHeaderMarkup> configure)
    {
        var element = new NativeWebWaterfallColumnHeaderMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallColumnHeader>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-header-row for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallHeaderRow<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallHeaderRowMarkup> configure)
    {
        var element = new NativeWebWaterfallHeaderRowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-header-row and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallHeaderRow, TModel> NativeWebWaterfallHeaderRow<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallHeaderRowMarkup> configure)
    {
        var element = new NativeWebWaterfallHeaderRowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallHeaderRow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-indicator for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallIndicator<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallIndicatorMarkup> configure)
    {
        var element = new NativeWebWaterfallIndicatorMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-indicator and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallIndicator, TModel> NativeWebWaterfallIndicator<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallIndicatorMarkup> configure)
    {
        var element = new NativeWebWaterfallIndicatorMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallIndicator>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-mark for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallMark<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallMarkMarkup> configure)
    {
        var element = new NativeWebWaterfallMarkMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-mark and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallMark, TModel> NativeWebWaterfallMark<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallMarkMarkup> configure)
    {
        var element = new NativeWebWaterfallMarkMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallMark>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-row for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallRow<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallRowMarkup> configure)
    {
        var element = new NativeWebWaterfallRowMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-row and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallRow, TModel> NativeWebWaterfallRow<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallRowMarkup> configure)
    {
        var element = new NativeWebWaterfallRowMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallRow>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-row-header for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallRowHeader<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallRowHeaderMarkup> configure)
    {
        var element = new NativeWebWaterfallRowHeaderMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-row-header and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallRowHeader, TModel> NativeWebWaterfallRowHeader<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallRowHeaderMarkup> configure)
    {
        var element = new NativeWebWaterfallRowHeaderMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallRowHeader>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-waterfall-tick for composition inside another element.</summary>
    public static IHtmlContent NativeWebWaterfallTick<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebWaterfallTickMarkup> configure)
    {
        var element = new NativeWebWaterfallTickMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-waterfall-tick and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebWaterfallTick, TModel> NativeWebWaterfallTick<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebWaterfallTickMarkup> configure)
    {
        var element = new NativeWebWaterfallTickMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebWaterfallTick>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
