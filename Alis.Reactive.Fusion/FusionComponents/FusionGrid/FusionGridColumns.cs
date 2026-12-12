using System;
using System.Linq.Expressions;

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
}
