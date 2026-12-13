using System;
using System.Collections.Generic;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Grids;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionGridHtml
{
    private static GridBuilder<TRow> Built<TModel, TRow>(ReactivePlan<TModel> plan, GridBuilder<TRow> grid, Action<GridBuilder<TRow>> build)
        where TRow : class
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(grid);
        var names = new PlanRowNames<TModel>(plan);
        if (grid.model.Columns is List<GridColumn> columns) NameEach(columns, names);
        if (grid.model.EditSettings is { Template: { } template } editing) editing.Template = FusionGridNames.Named(template, names);
        if (grid.model.GroupSettings is { Columns: { } grouped }) NameEach(grouped, names);
        if (grid.model.SearchSettings is { Fields: { } searched }) NameEach(searched, names);
        foreach (var aggregate in grid.model.Aggregates ?? []) NameEach(aggregate.Columns ?? [], names);
        if (grid.model.SortSettings is { Columns: { } sorted } sorting) sorting.Columns = FusionData.EachNamed<FusionGridSortedColumn>(sorted, column => column.Named(names));
        if (grid.model.FilterSettings is { Columns: { } filtered } filtering) filtering.Columns = FusionData.EachNamed<FusionGridFilteredColumn>(filtered, column => column.Named(names));
        if (names.NamedAny && grid.model.DataSource is { } rows) grid.model.DataSource = FusionData.AsWrittenIfAList(rows, plan.Json);
        return grid;
    }

    private static void NameEach(List<GridColumn> columns, RowNames names)
    {
        foreach (var column in columns)
        {
            if (column.Field is { } field) column.Field = FusionGridNames.Named(field, names);
            if (column.EditTemplate is { } editor) column.EditTemplate = FusionGridNames.Named(editor, names);
            if (column.Columns is List<GridColumn> stacked) NameEach(stacked, names);
        }
    }

    private static void NameEach(string[] fields, RowNames names)
    {
        for (var place = 0; place < fields.Length; place++)
        {
            if (fields[place] is { } field) fields[place] = FusionGridNames.Named(field, names);
        }
    }

    private static void NameEach(List<GridAggregateColumn> columns, RowNames names)
    {
        foreach (var column in columns)
        {
            if (column.Field is { } field) column.Field = FusionGridNames.Named(field, names);
            if (column.ColumnName is { } name) column.ColumnName = FusionGridNames.Named(name, names);
        }
    }
}
