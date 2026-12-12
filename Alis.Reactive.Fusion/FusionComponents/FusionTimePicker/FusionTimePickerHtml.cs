using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Calendars;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The doors of a view to a time picker bound to a member of its model.
/// </summary>
public static partial class FusionTimePickerHtml
{
    /// <summary>Renders a time picker for the field's member, holding the member's time.</summary>
    /// <remarks>The field binds a <see cref="DateTime"/>, a <see cref="DateTimeOffset"/> or the nullable form of either; a member of another type is refused where the view renders.</remarks>
    /// <param name="field">The input field the picker is rendered for.</param>
    /// <returns>The rendered picker, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionTimePicker<TValue>, TModel> FusionTimePicker<TModel, TValue>(this InputField<TModel, TValue> field)
        => field.FusionTimePicker(_ => { });

    /// <summary>Renders a time picker for the field's member, holding the member's time, with what the view sets on EJ2's builder.</summary>
    /// <remarks>The field binds a <see cref="DateTime"/>, a <see cref="DateTimeOffset"/> or the nullable form of either; a member of another type is refused where the view renders.</remarks>
    /// <param name="field">The input field the picker is rendered for.</param>
    /// <param name="build">What the view sets on the picker.</param>
    /// <returns>The rendered picker, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionTimePicker<TValue>, TModel> FusionTimePicker<TModel, TValue>(this InputField<TModel, TValue> field, Action<TimePickerBuilder> build)
    {
        if (!HoldsADate(typeof(TValue))) throw new InvalidOperationException($"FusionTimePickerHtml.FusionTimePicker binds '{field.Name}', a member that holds no DateTime or DateTimeOffset, and the picker's value is a JavaScript date, which the plan sends as one of those alone; bind a DateTime, a DateTimeOffset or the nullable form of either.");
        var picker = TimePickerOf(field).Value(FusionData.AsWritten(field.ValueJson)).HtmlAttributes(new Dictionary<string, object> { ["name"] = field.Name });
        (build ?? throw new ArgumentNullException(nameof(build)))(picker);
        return RenderedPicker(field, picker);
    }

    private static bool HoldsADate(Type type) => type == typeof(DateTime) || type == typeof(DateTime?) || type == typeof(DateTimeOffset) || type == typeof(DateTimeOffset?);

    private static partial TimePickerBuilder TimePickerOf<TModel, TValue>(InputField<TModel, TValue> field);

    private static partial Rendered<FusionTimePicker<TValue>, TModel> RenderedPicker<TModel, TValue>(InputField<TModel, TValue> field, TimePickerBuilder picker);
}
