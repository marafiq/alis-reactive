using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Inputs;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The doors of a view to a masked text box bound to a member of its model.
/// </summary>
public static partial class FusionMaskedTextBoxHtml
{
    private static readonly Type[] Fractions = [typeof(float), typeof(double), typeof(decimal), typeof(float?), typeof(double?), typeof(decimal?)];

    /// <summary>Renders a masked text box for the field's member, holding the member's value.</summary>
    /// <param name="field">The input field the box is rendered for.</param>
    /// <returns>The rendered box, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionMaskedTextBox, TModel> FusionMaskedTextBox<TModel, TValue>(this InputField<TModel, TValue> field)
        => field.FusionMaskedTextBox(_ => { });

    /// <summary>Renders a masked text box for the field's member, holding the member's value, with what the view sets on EJ2's builder.</summary>
    /// <param name="field">The input field the box is rendered for.</param>
    /// <param name="build">What the view sets on the box, its mask among them.</param>
    /// <returns>The rendered box, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionMaskedTextBox, TModel> FusionMaskedTextBox<TModel, TValue>(this InputField<TModel, TValue> field, Action<MaskedTextBoxBuilder> build)
    {
        var box = MaskedTextBoxOf(field).Value(TextOf<TValue>(field.ValueJson)).HtmlAttributes(new Dictionary<string, object> { ["name"] = field.Name });
        (build ?? throw new ArgumentNullException(nameof(build)))(box);
        return RenderedBox(field, box);
    }

    private static string? TextOf<TValue>(string valueJson)
    {
        using var held = JsonDocument.Parse(valueJson);
        var value = held.RootElement;
        return value.ValueKind switch
        {
            JsonValueKind.String => InTheViewsCulture<TValue>(value.GetString()!),
            JsonValueKind.Null => null,
            _ => InTheViewsCulture<TValue>(value.GetRawText()),
        };
    }

    private static string InTheViewsCulture<TValue>(string written)
        => Fractions.Contains(typeof(TValue)) ? written.Replace(".", CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator) : written;

    private static partial MaskedTextBoxBuilder MaskedTextBoxOf<TModel, TValue>(InputField<TModel, TValue> field);

    private static partial Rendered<FusionMaskedTextBox, TModel> RenderedBox<TModel, TValue>(InputField<TModel, TValue> field, MaskedTextBoxBuilder box);
}
