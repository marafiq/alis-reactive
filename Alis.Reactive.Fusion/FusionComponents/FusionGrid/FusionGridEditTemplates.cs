using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using Alis.Reactive.Fusion.FusionTemplates;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The doors of a view to the editors of a grid's cells and to its edit dialog.
/// </summary>
/// <remarks>
/// Each door writes the markup EJ2's builder takes: a column's <c>EditTemplate</c>, or the edit settings'
/// <c>Template</c> in the dialog edit mode. A select edits a member the plan writes as text and opens at the value
/// the row holds: one over option texts edits a string member, and one over values of the member's type writes each
/// option's value as the plan writes it in the row's member. Each option's value is plain text, ASCII letters,
/// digits, single spaces, underscores, hyphens and dots, which Syncfusion's template engine reads back as written; a
/// select that offers any other value is refused where the view renders.
/// </remarks>
public static class FusionGridEditTemplates
{
    /// <summary>Writes a select that edits a string member of a cell, over option texts that are also the options' values.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="field">The edited string member, as <c>(Resident r) =&gt; r.Status</c>.</param>
    /// <param name="options">The option texts.</param>
    /// <returns>The editor's markup.</returns>
    public static string Select<TRow>(Expression<Func<TRow, string?>> field, IReadOnlyList<string> options)
    {
        var offered = Offered(field ?? throw new ArgumentNullException(nameof(field)), options ?? throw new ArgumentNullException(nameof(options)), option => option, option => option);
        return Edits(field, path => GridEditors.Select(path, TemplateReads.Named(field.Body), offered, ""));
    }

    /// <summary>Writes a select that edits a string member of a cell, over items whose text and value the view reads.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <typeparam name="TItem">The class of the items.</typeparam>
    /// <param name="field">The edited string member, as <c>(Resident r) =&gt; r.Status</c>.</param>
    /// <param name="items">The items the select offers.</param>
    /// <param name="text">Reads the text an item's option shows.</param>
    /// <param name="value">Reads the value an item's option holds.</param>
    /// <returns>The editor's markup.</returns>
    public static string Select<TRow, TItem>(Expression<Func<TRow, string?>> field, IReadOnlyList<TItem> items, Func<TItem, string> text, Func<TItem, string> value)
    {
        var offered = Offered(
            field ?? throw new ArgumentNullException(nameof(field)),
            items ?? throw new ArgumentNullException(nameof(items)),
            text ?? throw new ArgumentNullException(nameof(text)),
            value ?? throw new ArgumentNullException(nameof(value)));
        return Edits(field, path => GridEditors.Select(path, TemplateReads.Named(field.Body), offered, ""));
    }

    /// <summary>Writes a select that edits a member of a cell the plan writes as text, over values of the member's type.</summary>
    /// <remarks>
    /// Each option's value is the text the plan writes that value as in the row's member, as an enum whose type or member
    /// carries a string converter is written by its name. A value the plan writes as no text is refused where the view renders.
    /// </remarks>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <typeparam name="TField">The type of the edited member.</typeparam>
    /// <param name="field">The edited member, as <c>(Resident r) =&gt; r.Standing</c>.</param>
    /// <param name="options">The values the select offers.</param>
    /// <param name="text">Reads the text a value's option shows.</param>
    /// <returns>The editor's markup.</returns>
    public static string Select<TRow, TField>(Expression<Func<TRow, TField>> field, IReadOnlyList<TField> options, Func<TField, string> text)
    {
        _ = field ?? throw new ArgumentNullException(nameof(field));
        _ = options ?? throw new ArgumentNullException(nameof(options));
        _ = text ?? throw new ArgumentNullException(nameof(text));
        return FusionGridNames.Defer(names => GridEditors.Select(names.Of(field), TemplateReads.Named(field.Body), OfferedAsWritten(field, options, text, names), ""));
    }

    /// <summary>Writes a date input that edits a cell.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <typeparam name="TField">The type of the edited member.</typeparam>
    /// <param name="field">The edited member, as <c>(Resident r) =&gt; r.NextReview</c>.</param>
    /// <returns>The editor's markup.</returns>
    public static string DateInput<TRow, TField>(Expression<Func<TRow, TField>> field)
        => Edits(field, path => GridEditors.Input("date", path, TemplateReads.Named(field.Body), ""));

    /// <summary>Writes the form of the grid's edit dialog, one labeled field for each member the view adds.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="build">Adds the form's fields.</param>
    /// <returns>The form's markup.</returns>
    public static string DialogForm<TRow>(Action<FusionGridDialogFormBuilder<TRow>> build)
    {
        var form = new FusionGridDialogFormBuilder<TRow>();
        (build ?? throw new ArgumentNullException(nameof(build)))(form);
        return FusionGridNames.Defer(form.Written);
    }

    private static string Edits<TRow, TField>(Expression<Func<TRow, TField>> field, Func<IReadOnlyList<string>, string> editor)
    {
        _ = field ?? throw new ArgumentNullException(nameof(field));
        return FusionGridNames.Defer(names => editor(names.Of(field)));
    }

    internal static IReadOnlyList<(string Text, string Value)> Offered<TItem>(LambdaExpression field, IReadOnlyList<TItem> items, Func<TItem, string> text, Func<TItem, string> value)
        => [.. items.Select(item => (text(item), Plain(field, value(item))))];

    internal static IReadOnlyList<(string Text, string Value)> OfferedAsWritten<TRow, TField>(Expression<Func<TRow, TField>> field, IReadOnlyList<TField> options, Func<TField, string> text, RowNames names)
        => Offered(field, options, text, option => WrittenAsText(field, names.Written(field, option)));

    private static string WrittenAsText(LambdaExpression field, string written)
    {
        using var json = JsonDocument.Parse(written);
        return json.RootElement.ValueKind == JsonValueKind.String && json.RootElement.GetString() is { } text
            ? text
            : throw new InvalidOperationException($"'{field}' is edited by a select that offers a value the plan writes as {written}, which is no text, so no row's value is equal to it; " +
                "edit a member the plan writes as text, as it writes an enum whose type or member carries a JsonStringEnumConverter by its JsonConverter attribute.");
    }

    private static string Plain(LambdaExpression field, string value)
        => TemplateReads.IsPlain(value)
            ? value
            : throw new InvalidOperationException($"'{field}' is edited by a select that offers the value \"{value}\", which Syncfusion's template engine cannot read back as written; " +
                "give each option a value of plain text: ASCII letters, digits, single spaces, underscores, hyphens and dots.");
}

/// <summary>
/// The fields of a grid's edit dialog form, each bound to a member of the row.
/// </summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
public sealed class FusionGridDialogFormBuilder<TRow>
{
    private readonly List<Func<RowNames, string>> _fields = [];

    internal FusionGridDialogFormBuilder()
    {
    }

    /// <summary>Adds a labeled text field.</summary>
    /// <typeparam name="TField">The type of the edited member.</typeparam>
    /// <param name="field">The edited member, as <c>r =&gt; r.Name</c>.</param>
    /// <param name="label">The text the field's label shows.</param>
    /// <returns>The builder.</returns>
    public FusionGridDialogFormBuilder<TRow> Text<TField>(Expression<Func<TRow, TField>> field, string label)
        => Adds(field, label, (path, named) => GridEditors.Input("text", path, TemplateReads.Named(field.Body), named));

    /// <summary>Adds a labeled number field.</summary>
    /// <typeparam name="TField">The type of the edited member.</typeparam>
    /// <param name="field">The edited member, as <c>r =&gt; r.Beds</c>.</param>
    /// <param name="label">The text the field's label shows.</param>
    /// <returns>The builder.</returns>
    public FusionGridDialogFormBuilder<TRow> Number<TField>(Expression<Func<TRow, TField>> field, string label)
        => Adds(field, label, (path, named) => GridEditors.Input("number", path, TemplateReads.Named(field.Body), named));

    /// <summary>Adds a labeled date field.</summary>
    /// <typeparam name="TField">The type of the edited member.</typeparam>
    /// <param name="field">The edited member, as <c>r =&gt; r.NextReview</c>.</param>
    /// <param name="label">The text the field's label shows.</param>
    /// <returns>The builder.</returns>
    public FusionGridDialogFormBuilder<TRow> Date<TField>(Expression<Func<TRow, TField>> field, string label)
        => Adds(field, label, (path, named) => GridEditors.Input("date", path, TemplateReads.Named(field.Body), named));

    /// <summary>Adds a labeled select that edits a string member, over option texts that are also the options' values.</summary>
    /// <param name="field">The edited string member, as <c>r =&gt; r.Status</c>.</param>
    /// <param name="label">The text the field's label shows.</param>
    /// <param name="options">The option texts.</param>
    /// <returns>The builder.</returns>
    public FusionGridDialogFormBuilder<TRow> Select(Expression<Func<TRow, string?>> field, string label, IReadOnlyList<string> options)
    {
        var offered = FusionGridEditTemplates.Offered(
            field ?? throw new ArgumentNullException(nameof(field)),
            options ?? throw new ArgumentNullException(nameof(options)),
            option => option,
            option => option);
        return Adds(field, label, (path, named) => GridEditors.Select(path, TemplateReads.Named(field.Body), offered, named));
    }

    /// <summary>Adds a labeled select that edits a member the plan writes as text, over values of the member's type.</summary>
    /// <remarks>
    /// Each option's value is the text the plan writes that value as in the row's member, as an enum whose type or member
    /// carries a string converter is written by its name. A value the plan writes as no text is refused where the view renders.
    /// </remarks>
    /// <typeparam name="TField">The type of the edited member.</typeparam>
    /// <param name="field">The edited member, as <c>r =&gt; r.Standing</c>.</param>
    /// <param name="label">The text the field's label shows.</param>
    /// <param name="options">The values the select offers.</param>
    /// <param name="text">Reads the text a value's option shows.</param>
    /// <returns>The builder.</returns>
    public FusionGridDialogFormBuilder<TRow> Select<TField>(Expression<Func<TRow, TField>> field, string label, IReadOnlyList<TField> options, Func<TField, string> text)
    {
        _ = field ?? throw new ArgumentNullException(nameof(field));
        _ = options ?? throw new ArgumentNullException(nameof(options));
        _ = text ?? throw new ArgumentNullException(nameof(text));
        return Adds(field, label, (names, path, named) => GridEditors.Select(path, TemplateReads.Named(field.Body), FusionGridEditTemplates.OfferedAsWritten(field, options, text, names), named));
    }

    internal string Written(RowNames names)
    {
        var form = new StringBuilder("<div class=\"e-gridform\">");
        foreach (var field in _fields) form.Append(field(names));
        return form.Append("</div>").ToString();
    }

    private FusionGridDialogFormBuilder<TRow> Adds<TField>(Expression<Func<TRow, TField>> field, string label, Func<IReadOnlyList<string>, string, string> editor)
        => Adds(field, label, (_, path, named) => editor(path, named));

    private FusionGridDialogFormBuilder<TRow> Adds<TField>(Expression<Func<TRow, TField>> field, string label, Func<RowNames, IReadOnlyList<string>, string, string> editor)
    {
        _ = field ?? throw new ArgumentNullException(nameof(field));
        var named = GridEditors.Named(label ?? throw new ArgumentNullException(nameof(label)));
        _fields.Add(names => "<label class=\"e-form-group\"><span>" + TemplateLiterals.Text(label) + "</span>" + editor(names, names.Of(field), named) + "</label>");
        return this;
    }
}

internal static class GridEditors
{
    internal static string Named(string label) => " aria-label=\"" + TemplateLiterals.Text(label) + "\"";

    internal static string Input(string type, IReadOnlyList<string> path, string member, string named)
        => "<input type=\"" + type + "\" name=\"" + Name(path) + "\" value=\"" + TemplateReads.Text(path, member) + "\" class=\"e-field e-input\"" + named + ">";

    internal static string Select(IReadOnlyList<string> path, string member, IReadOnlyList<(string Text, string Value)> offered, string named)
    {
        var select = new StringBuilder("<select name=\"" + Name(path) + "\" class=\"e-field e-input\"" + named + ">");
        foreach (var (text, value) in offered)
        {
            select.Append("<option value=\"").Append(TemplateLiterals.Text(value)).Append('"')
                .Append(TemplateReads.Guarded(path, member, "${if(" + TemplateReads.Path(path, member) + "==='" + value + "')} selected${/if}"))
                .Append('>').Append(TemplateLiterals.Text(text)).Append("</option>");
        }

        return select.Append("</select>").ToString();
    }

    private static string Name(IReadOnlyList<string> path) => TemplateLiterals.Text(string.Join(".", path));
}
