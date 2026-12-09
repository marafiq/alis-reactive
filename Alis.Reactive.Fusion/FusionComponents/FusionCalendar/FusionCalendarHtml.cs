using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Calendars;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The doors of a view to a calendar bound to a member of its model.
/// </summary>
public static partial class FusionCalendarHtml
{
    /// <summary>Renders a calendar for the field's member, holding the member's day.</summary>
    /// <remarks>The field binds a <see cref="DateTime"/>, a <see cref="DateTimeOffset"/> or the nullable form of either; a member of another type is refused where the view renders.</remarks>
    /// <param name="field">The input field the calendar is rendered for.</param>
    /// <returns>The rendered calendar, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionCalendar<TValue>, TModel> FusionCalendar<TModel, TValue>(this InputField<TModel, TValue> field)
        => field.FusionCalendar(_ => { });

    /// <summary>Renders a calendar for the field's member, holding the member's day, with what the view sets on EJ2's builder.</summary>
    /// <remarks>The field binds a <see cref="DateTime"/>, a <see cref="DateTimeOffset"/> or the nullable form of either; a member of another type is refused where the view renders.</remarks>
    /// <param name="field">The input field the calendar is rendered for.</param>
    /// <param name="build">What the view sets on the calendar.</param>
    /// <returns>The rendered calendar, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionCalendar<TValue>, TModel> FusionCalendar<TModel, TValue>(this InputField<TModel, TValue> field, Action<CalendarBuilder> build)
    {
        if (!HoldsADate(typeof(TValue))) throw new InvalidOperationException($"FusionCalendarHtml.FusionCalendar binds '{field.Name}', a member that holds no DateTime or DateTimeOffset, and the calendar's value is a JavaScript date, which the plan sends as one of those alone; bind a DateTime, a DateTimeOffset or the nullable form of either.");
        var calendar = CalendarOf(field).Value(FusionData.AsWritten(field.ValueJson)).HtmlAttributes(new Dictionary<string, object> { ["name"] = field.Name });
        (build ?? throw new ArgumentNullException(nameof(build)))(calendar);
        return RenderedCalendar(field, calendar);
    }

    private static bool HoldsADate(Type type) => type == typeof(DateTime) || type == typeof(DateTime?) || type == typeof(DateTimeOffset) || type == typeof(DateTimeOffset?);

    private static partial CalendarBuilder CalendarOf<TModel, TValue>(InputField<TModel, TValue> field);

    private static partial Rendered<FusionCalendar<TValue>, TModel> RenderedCalendar<TModel, TValue>(InputField<TModel, TValue> field, CalendarBuilder calendar);
}
