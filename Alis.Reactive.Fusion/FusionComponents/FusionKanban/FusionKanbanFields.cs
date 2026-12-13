using System;
using System.Linq.Expressions;
using System.Text.Json.Serialization;
using Newtonsoft.Json.Linq;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to the fields a Kanban board reads of its cards.
/// </summary>
public static class FusionKanbanFields
{
    /// <summary>Starts the fields of a Kanban board over a card class.</summary>
    /// <typeparam name="TCard">The class of the cards.</typeparam>
    /// <returns>The fields of the card class.</returns>
    public static FusionKanbanFields<TCard> Of<TCard>() => new();
}

/// <summary>
/// The fields a Kanban board reads of a card class.
/// </summary>
/// <typeparam name="TCard">The class of the cards.</typeparam>
public sealed class FusionKanbanFields<TCard>
{
    internal FusionKanbanFields()
    {
    }

    /// <summary>Names a field of the board as the app's JSON names the member, the name the board's cards hold.</summary>
    /// <remarks>Hand the name to the board's <c>KeyField</c>, or to a field of its card, swimlane or sort settings, on EJ2's builder; the board's render helper names it under the view's plan. The board reads each field as one member of a card, so a path past one member is refused where the view renders.</remarks>
    /// <typeparam name="TValue">The type of the member.</typeparam>
    /// <param name="member">The member, as <c>c =&gt; c.Status</c>.</param>
    /// <returns>The field.</returns>
    public string Field<TValue>(Expression<Func<TCard, TValue>> member)
    {
        _ = member ?? throw new ArgumentNullException(nameof(member));
        return FusionKanbanNames.Defer(names => names.Of(member));
    }

    /// <summary>Names a field of the board's dialog by the member of a card it shows, labelled with the name the board's cards hold.</summary>
    /// <remarks>Hand the field, or a list of fields in the order the dialog shows them, to the <c>Fields</c> of the dialog settings on EJ2's builder; the board's render helper names it under the view's plan. The dialog reads each field as one member of a card, so a path past one member is refused where the view renders.</remarks>
    /// <typeparam name="TValue">The type of the member.</typeparam>
    /// <param name="member">The member, as <c>c =&gt; c.Status</c>.</param>
    /// <param name="type">The editor the dialog shows the member in.</param>
    /// <returns>The dialog field.</returns>
    public FusionKanbanDialogField DialogField<TValue>(Expression<Func<TCard, TValue>> member, FusionKanbanDialogFieldType type)
    {
        _ = member ?? throw new ArgumentNullException(nameof(member));
        return new FusionKanbanDialogField(names => names.Written(new FusionKanbanDialogField.Field(names.Of(member), type, null)));
    }

    /// <summary>Names a field of the board's dialog by the member of a card it shows, labelled with the text the view gives.</summary>
    /// <remarks>Hand the field, or a list of fields in the order the dialog shows them, to the <c>Fields</c> of the dialog settings on EJ2's builder; the board's render helper names it under the view's plan. The dialog reads each field as one member of a card, so a path past one member is refused where the view renders.</remarks>
    /// <typeparam name="TValue">The type of the member.</typeparam>
    /// <param name="member">The member, as <c>c =&gt; c.Status</c>.</param>
    /// <param name="type">The editor the dialog shows the member in.</param>
    /// <param name="text">The text the field's label shows.</param>
    /// <returns>The dialog field.</returns>
    public FusionKanbanDialogField DialogField<TValue>(Expression<Func<TCard, TValue>> member, FusionKanbanDialogFieldType type, string text)
    {
        _ = member ?? throw new ArgumentNullException(nameof(member));
        _ = text ?? throw new ArgumentNullException(nameof(text));
        return new FusionKanbanDialogField(names => names.Written(new FusionKanbanDialogField.Field(names.Of(member), type, text)));
    }
}

/// <summary>
/// A field of a Kanban board's dialog, which the board's render helper names under the view's plan.
/// </summary>
public sealed class FusionKanbanDialogField
{
    private readonly Func<CardNames, string> _written;

    internal FusionKanbanDialogField(Func<CardNames, string> written) => _written = written;

    internal JRaw Named(CardNames names) => FusionData.AsWritten(_written(names));

    internal sealed class Field(string key, FusionKanbanDialogFieldType type, string? text)
    {
        [JsonPropertyName("key")]
        public string Key { get; } = key;

        [JsonPropertyName("type")]
        public FusionKanbanDialogFieldType Type { get; } = type;

        [JsonPropertyName("text")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Text { get; } = text;
    }
}
