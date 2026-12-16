using System;
using System.Linq.Expressions;
using System.Text.Json.Serialization;
using Newtonsoft.Json.Linq;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to the fields of a grid's columns.
/// </summary>
public static class FusionGridColumns
{
    /// <summary>Starts the fields of the columns of a grid over a row class.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The fields of the row class.</returns>
    public static FusionGridColumns<TRow> Of<TRow>() => new();
}

/// <summary>
/// The fields of the columns of a grid over a row class.
/// </summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
public sealed class FusionGridColumns<TRow>
{
    internal FusionGridColumns()
    {
    }

    /// <summary>Names a column's field as the app's JSON names the member, the name the grid's rows hold.</summary>
    /// <remarks>Hand the name to EJ2's builder as a column's <c>Field</c>, a column of the group settings, a field of the search settings, or an aggregate column's <c>Field</c> or <c>ColumnName</c>; the grid's render helper names it under the view's plan, and a list of rows handed to the builder's <c>DataSource</c> reaches the grid named as the app's JSON names them.</remarks>
    /// <typeparam name="TValue">The type of the member.</typeparam>
    /// <param name="member">The member, as <c>r =&gt; r.RoomNumber</c>.</param>
    /// <returns>The field.</returns>
    public string Field<TValue>(Expression<Func<TRow, TValue>> member)
    {
        _ = member ?? throw new ArgumentNullException(nameof(member));
        return FusionGridNames.Defer(names => FusionGridNames.Path(names.Of(member)));
    }

    /// <summary>Names a column the grid opens sorted by, as the app's JSON names the member.</summary>
    /// <remarks>Hand the column, or a list of columns in the order the grid sorts by them, to the <c>Columns</c> of the sort settings on EJ2's builder; the grid's render helper names it under the view's plan.</remarks>
    /// <typeparam name="TValue">The type of the member.</typeparam>
    /// <param name="member">The member, as <c>r =&gt; r.RoomNumber</c>.</param>
    /// <param name="direction">The direction the grid sorts the column in.</param>
    /// <returns>The sorted column.</returns>
    public FusionGridSortedColumn Sorted<TValue>(Expression<Func<TRow, TValue>> member, FusionGridSortDirection direction)
    {
        _ = member ?? throw new ArgumentNullException(nameof(member));
        return new FusionGridSortedColumn(names => names.Written(new FusionGridSortedColumn.Column(FusionGridNames.Path(names.Of(member)), direction)));
    }

    /// <summary>Names a column the grid opens filtered by, as the app's JSON names the member.</summary>
    /// <remarks>Hand the column, or a list of columns, to the <c>Columns</c> of the filter settings on EJ2's builder; the grid's render helper names it under the view's plan and writes the value as it writes the rows.</remarks>
    /// <typeparam name="TValue">The type of the member.</typeparam>
    /// <param name="member">The member, as <c>r =&gt; r.RoomNumber</c>.</param>
    /// <param name="filterOperator">How the grid compares the member with the value.</param>
    /// <param name="filterValue">The value the grid compares the member with.</param>
    /// <returns>The filtered column.</returns>
    public FusionGridFilteredColumn Filtered<TValue>(Expression<Func<TRow, TValue>> member, FusionGridFilterOperator filterOperator, TValue filterValue)
    {
        _ = member ?? throw new ArgumentNullException(nameof(member));
        return new FusionGridFilteredColumn(names => names.Written(new FusionGridFilteredColumn.Column<TValue>(FusionGridNames.Path(names.Of(member)), filterOperator, filterValue)));
    }
}

/// <summary>
/// A column a grid opens sorted by, which the grid's render helper names under the view's plan.
/// </summary>
public sealed class FusionGridSortedColumn
{
    private readonly Func<RowNames, string> _written;

    internal FusionGridSortedColumn(Func<RowNames, string> written) => _written = written;

    internal JRaw Named(RowNames names) => FusionData.AsWritten(_written(names));

    internal sealed class Column(string field, FusionGridSortDirection direction)
    {
        [JsonPropertyName("field")]
        public string Field { get; } = field;

        [JsonPropertyName("direction")]
        public FusionGridSortDirection Direction { get; } = direction;
    }
}

/// <summary>
/// A column a grid opens filtered by, which the grid's render helper names under the view's plan.
/// </summary>
public sealed class FusionGridFilteredColumn
{
    private readonly Func<RowNames, string> _written;

    internal FusionGridFilteredColumn(Func<RowNames, string> written) => _written = written;

    internal JRaw Named(RowNames names) => FusionData.AsWritten(_written(names));

    internal sealed class Column<TValue>(string field, FusionGridFilterOperator filterOperator, TValue value)
    {
        [JsonPropertyName("field")]
        public string Field { get; } = field;

        [JsonPropertyName("operator")]
        public FusionGridFilterOperator Operator { get; } = filterOperator;

        [JsonPropertyName("value")]
        public TValue Value { get; } = value;
    }
}
