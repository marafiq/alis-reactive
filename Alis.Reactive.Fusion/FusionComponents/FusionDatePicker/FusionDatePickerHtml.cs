using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Calendars;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The doors of a view to a date picker bound to a member of its model.
/// </summary>
public static partial class FusionDatePickerHtml
{
    /// <summary>Renders a date picker for the field's member, holding the member's day.</summary>
    /// <remarks>The field binds a <see cref="DateTime"/>, a <see cref="DateTimeOffset"/> or the nullable form of either; a member of another type is refused where the view renders.</remarks>
    /// <param name="field">The input field the picker is rendered for.</param>
    /// <returns>The rendered picker, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionDatePicker<TValue>, TModel> FusionDatePicker<TModel, TValue>(this InputField<TModel, TValue> field)
        => field.FusionDatePicker(_ => { });

    /// <summary>Renders a date picker for the field's member, holding the member's day, with what the view sets on EJ2's builder.</summary>
    /// <remarks>The field binds a <see cref="DateTime"/>, a <see cref="DateTimeOffset"/> or the nullable form of either; a member of another type is refused where the view renders.</remarks>
    /// <param name="field">The input field the picker is rendered for.</param>
    /// <param name="build">What the view sets on the picker.</param>
    /// <returns>The rendered picker, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionDatePicker<TValue>, TModel> FusionDatePicker<TModel, TValue>(this InputField<TModel, TValue> field, Action<DatePickerBuilder> build)
    {
        if (!HoldsADate(typeof(TValue))) throw new InvalidOperationException($"FusionDatePickerHtml.FusionDatePicker binds '{field.Name}', a member that holds no DateTime or DateTimeOffset, and the picker's value is a JavaScript date, which the plan sends as one of those alone; bind a DateTime, a DateTimeOffset or the nullable form of either.");
        var picker = DatePickerOf(field).Value(FusionData.AsWritten(field.ValueJson)).HtmlAttributes(new Dictionary<string, object> { ["name"] = field.Name });
        (build ?? throw new ArgumentNullException(nameof(build)))(picker);
        return RenderedPicker(field, picker);
    }

    private static bool HoldsADate(Type type) => type == typeof(DateTime) || type == typeof(DateTime?) || type == typeof(DateTimeOffset) || type == typeof(DateTimeOffset?);

    private static partial DatePickerBuilder DatePickerOf<TModel, TValue>(InputField<TModel, TValue> field);

    private static partial Rendered<FusionDatePicker<TValue>, TModel> RenderedPicker<TModel, TValue>(InputField<TModel, TValue> field, DatePickerBuilder picker);
}
