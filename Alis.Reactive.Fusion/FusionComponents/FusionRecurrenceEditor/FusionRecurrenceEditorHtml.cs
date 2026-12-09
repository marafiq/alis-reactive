using System;
using System.Collections.Generic;
using System.Text.Json;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Schedule;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The doors of a view to a recurrence editor bound to a member of its model.
/// </summary>
public static partial class FusionRecurrenceEditorHtml
{
    /// <summary>Renders a recurrence editor for the field's member, holding the member's recurrence rule.</summary>
    /// <param name="field">The input field the editor is rendered for.</param>
    /// <returns>The rendered editor, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionRecurrenceEditor, TModel> FusionRecurrenceEditor<TModel>(this InputField<TModel, string> field)
        => field.FusionRecurrenceEditor(_ => { });

    /// <summary>Renders a recurrence editor for the field's member, holding the member's recurrence rule, with what the view sets on EJ2's builder.</summary>
    /// <param name="field">The input field the editor is rendered for.</param>
    /// <param name="build">What the view sets on the editor.</param>
    /// <returns>The rendered editor, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionRecurrenceEditor, TModel> FusionRecurrenceEditor<TModel>(this InputField<TModel, string> field, Action<RecurrenceEditorBuilder> build)
    {
        var editor = RecurrenceEditorOf(field).Value(RuleOf(field.ValueJson)).HtmlAttributes(new Dictionary<string, object> { ["name"] = field.Name });
        (build ?? throw new ArgumentNullException(nameof(build)))(editor);
        return RenderedEditor(field, editor);
    }

    private static string? RuleOf(string valueJson)
    {
        using var held = JsonDocument.Parse(valueJson);
        return held.RootElement.ValueKind == JsonValueKind.String ? held.RootElement.GetString() : null;
    }

    private static partial RecurrenceEditorBuilder RecurrenceEditorOf<TModel>(InputField<TModel, string> field);

    private static partial Rendered<FusionRecurrenceEditor, TModel> RenderedEditor<TModel>(InputField<TModel, string> field, RecurrenceEditorBuilder editor);
}
