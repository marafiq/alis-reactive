#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Composes server-rendered children of ui-calendar.</summary>
public sealed partial class NativeWebCalendarMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-day.</summary>
public sealed partial class NativeWebCalendarDayMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarDayMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-grid.</summary>
public sealed partial class NativeWebCalendarGridMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarGridMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-heading.</summary>
public sealed partial class NativeWebCalendarHeadingMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarHeadingMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-month-select.</summary>
public sealed partial class NativeWebCalendarMonthSelectMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarMonthSelectMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-next.</summary>
public sealed partial class NativeWebCalendarNextMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarNextMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCalendarNextMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCalendarNextMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-previous.</summary>
public sealed partial class NativeWebCalendarPreviousMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarPreviousMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCalendarPreviousMarkup Button(string text)
    {
        Markup.Child($"<button type=\"button\">{TextMarkup.Encode(text)}</button>");
        return this;
    }

    /// <summary>Appends the native Button child used by this part.</summary>
    public NativeWebCalendarPreviousMarkup Button(IHtmlContent content)
    {
        Markup.Child($"<button type=\"button\">{FieldMarkup.Child(content)}</button>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-week.</summary>
public sealed partial class NativeWebCalendarWeekMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarWeekMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-weekday.</summary>
public sealed partial class NativeWebCalendarWeekdayMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarWeekdayMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-weekdays.</summary>
public sealed partial class NativeWebCalendarWeekdaysMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarWeekdaysMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Template child used by this part.</summary>
    public NativeWebCalendarWeekdaysMarkup Template(IHtmlContent content)
    {
        Markup.Child($"<template>{FieldMarkup.Child(content)}</template>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-weeks.</summary>
public sealed partial class NativeWebCalendarWeeksMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarWeeksMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }

    /// <summary>Appends the native Template child used by this part.</summary>
    public NativeWebCalendarWeeksMarkup Template(IHtmlContent content)
    {
        Markup.Child($"<template>{FieldMarkup.Child(content)}</template>");
        return this;
    }
}

/// <summary>Composes server-rendered children of ui-calendar-year-select.</summary>
public sealed partial class NativeWebCalendarYearSelectMarkup
{
    /// <summary>Appends encoded MVC content at this position.</summary>
    public NativeWebCalendarYearSelectMarkup Child(IHtmlContent child)
    {
        Markup.Child(FieldMarkup.Child(child));
        return this;
    }
}

/// <summary>The Razor helpers for the calendar entry.</summary>
public static class NativeWebCalendarElements
{
    /// <summary>Builds a ui-calendar for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendar<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarMarkup> configure)
    {
        var element = new NativeWebCalendarMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendar, TModel> NativeWebCalendar<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarMarkup> configure)
    {
        var element = new NativeWebCalendarMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendar>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-day for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarDay<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarDayMarkup> configure)
    {
        var element = new NativeWebCalendarDayMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-day and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarDay, TModel> NativeWebCalendarDay<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarDayMarkup> configure)
    {
        var element = new NativeWebCalendarDayMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarDay>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-grid for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarGrid<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarGridMarkup> configure)
    {
        var element = new NativeWebCalendarGridMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-grid and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarGrid, TModel> NativeWebCalendarGrid<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarGridMarkup> configure)
    {
        var element = new NativeWebCalendarGridMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarGrid>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-heading for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarHeading<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarHeadingMarkup> configure)
    {
        var element = new NativeWebCalendarHeadingMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-heading and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarHeading, TModel> NativeWebCalendarHeading<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarHeadingMarkup> configure)
    {
        var element = new NativeWebCalendarHeadingMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarHeading>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-month-select for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarMonthSelect<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarMonthSelectMarkup> configure)
    {
        var element = new NativeWebCalendarMonthSelectMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-month-select and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarMonthSelect, TModel> NativeWebCalendarMonthSelect<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarMonthSelectMarkup> configure)
    {
        var element = new NativeWebCalendarMonthSelectMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarMonthSelect>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-next for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarNext<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarNextMarkup> configure)
    {
        var element = new NativeWebCalendarNextMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-next and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarNext, TModel> NativeWebCalendarNext<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarNextMarkup> configure)
    {
        var element = new NativeWebCalendarNextMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarNext>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-previous for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarPrevious<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarPreviousMarkup> configure)
    {
        var element = new NativeWebCalendarPreviousMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-previous and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarPrevious, TModel> NativeWebCalendarPrevious<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarPreviousMarkup> configure)
    {
        var element = new NativeWebCalendarPreviousMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarPrevious>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-week for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarWeek<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarWeekMarkup> configure)
    {
        var element = new NativeWebCalendarWeekMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-week and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarWeek, TModel> NativeWebCalendarWeek<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarWeekMarkup> configure)
    {
        var element = new NativeWebCalendarWeekMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarWeek>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-weekday for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarWeekday<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarWeekdayMarkup> configure)
    {
        var element = new NativeWebCalendarWeekdayMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-weekday and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarWeekday, TModel> NativeWebCalendarWeekday<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarWeekdayMarkup> configure)
    {
        var element = new NativeWebCalendarWeekdayMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarWeekday>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-weekdays for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarWeekdays<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarWeekdaysMarkup> configure)
    {
        var element = new NativeWebCalendarWeekdaysMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-weekdays and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarWeekdays, TModel> NativeWebCalendarWeekdays<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarWeekdaysMarkup> configure)
    {
        var element = new NativeWebCalendarWeekdaysMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarWeekdays>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-weeks for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarWeeks<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarWeeksMarkup> configure)
    {
        var element = new NativeWebCalendarWeeksMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-weeks and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarWeeks, TModel> NativeWebCalendarWeeks<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarWeeksMarkup> configure)
    {
        var element = new NativeWebCalendarWeeksMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarWeeks>(id, FieldMarkup.Html(element.Markup.Render()));
    }

    /// <summary>Builds a ui-calendar-year-select for composition inside another element.</summary>
    public static IHtmlContent NativeWebCalendarYearSelect<TModel>(this IHtmlHelper<TModel> html, Action<NativeWebCalendarYearSelectMarkup> configure)
    {
        var element = new NativeWebCalendarYearSelectMarkup();
        configure(element);
        return FieldMarkup.Html(element.Markup.Render());
    }

    /// <summary>Renders a ui-calendar-year-select and registers its typed declaration with the reactive plan.</summary>
    public static Rendered<NativeWebCalendarYearSelect, TModel> NativeWebCalendarYearSelect<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string id, Action<NativeWebCalendarYearSelectMarkup> configure)
    {
        var element = new NativeWebCalendarYearSelectMarkup();
        configure(element);
        element.Markup.Set("id", id);
        return plan.Render<NativeWebCalendarYearSelect>(id, FieldMarkup.Html(element.Markup.Render()));
    }
}
#endif
