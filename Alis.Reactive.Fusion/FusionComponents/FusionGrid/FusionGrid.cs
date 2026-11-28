using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A grid: EJ2's Grid, rows in columns a person can page, sort, filter, search, group, select and edit.
/// </summary>
/// <remarks>
/// A member that takes or hands rows is typed by the view's row class, <c>TRow</c>, and one that takes a row's key
/// by the type of the rows' key member, <c>TKey</c>, text or a number. A member that takes a column takes a
/// <see cref="Field"/>, as <c>Field.Of((Resident r) =&gt; r.Name)</c>. An event's payload is read with <c>Read</c>,
/// and a handler writes true to its <c>Cancel</c> to stop the action.
/// </remarks>
[Mirrors("@syncfusion/ej2-grids", "Grid")]
public sealed class FusionGrid : FusionComponent
{
    /// <summary>Gets the live pager settings.</summary>
    public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>();

    /// <summary>Gets the live sort settings.</summary>
    public SortSettingsModel SortSettings => LiveObject<SortSettingsModel>();

    /// <summary>Gets the live search settings.</summary>
    public LiveSearchSettings SearchSettings => LiveObject<LiveSearchSettings>();

    /// <summary>Gets the rows the grid shows.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The rows.</returns>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Gets the page of rows the grid shows, with the count of every row the server holds.</summary>
    /// <remarks>Write the page the server answers, so the grid pages over rows it does not hold.</remarks>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The page.</returns>
    public Property<DataResult<TRow>> Page<TRow>() => Property<DataResult<TRow>>(name: "dataSource");

    /// <summary>Renders the grid again from its rows.</summary>
    public void Refresh() => Method();

    /// <summary>Moves the grid to a page.</summary>
    /// <param name="pageNo">The page's number, from 1.</param>
    public void GoToPage(Arg<int> pageNo) => Method([pageNo]);

    /// <summary>Moves to a page and waits for the paging action to finish.</summary>
    /// <param name="pageNo">The page's number, from 1.</param>
    public void GoToPageAsync(Arg<int> pageNo) => MethodAsync([pageNo]);

    /// <summary>Reads the rows the grid's page shows.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The rows.</returns>
    public MethodResult<IReadOnlyList<TRow>> GetCurrentViewRecords<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Sorts the grid by a column.</summary>
    /// <param name="columnName">The column's field.</param>
    /// <param name="direction">The direction of the sort.</param>
    /// <param name="isMultiSort">Whether the sort keeps the grid's other sorted columns.</param>
    public void SortColumn(Arg<Field> columnName, Arg<SortDirection> direction, Arg<bool> isMultiSort) => Method([columnName, direction, isMultiSort]);

    /// <summary>Sorts by a column and waits for the sort to finish.</summary>
    /// <param name="columnName">The column's field.</param>
    /// <param name="direction">The direction of the sort.</param>
    /// <param name="isMultiSort">Whether the sort keeps the grid's other sorted columns.</param>
    public void SortColumnAsync(Arg<Field> columnName, Arg<SortDirection> direction, Arg<bool> isMultiSort) => MethodAsync([columnName, direction, isMultiSort]);

    /// <summary>Clears every sort of the grid.</summary>
    public void ClearSorting() => Method();

    /// <summary>Clears an active sort and waits for the grid's sorting action to finish.</summary>
    public void ClearSortingAsync() => MethodAsync();

    /// <summary>Filters the grid's rows by the text of a column.</summary>
    /// <param name="fieldName">The column's field, a member that holds text.</param>
    /// <param name="filterOperator">How a row's text is compared with the filter's text.</param>
    /// <param name="filterValue">The filter's text.</param>
    public void FilterByColumn(Arg<Field<string>> fieldName, Arg<FilterOperator> filterOperator, Arg<string> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters a text column and waits for the grid's filtering action to finish.</summary>
    /// <param name="fieldName">The column's text field.</param>
    /// <param name="filterOperator">How to compare the two texts.</param>
    /// <param name="filterValue">The text to compare with the field.</param>
    public void FilterByColumnAsync(Arg<Field<string>> fieldName, Arg<FilterOperator> filterOperator, Arg<string> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>Clears every filter of the grid.</summary>
    public void ClearFiltering() => Method();

    /// <summary>Clears the grid's active filters and waits for its refresh to finish.</summary>
    public void ClearFilteringAsync() => MethodAsync();

    /// <summary>Reads all matching rows from an ungrouped grid of local data, including rows on other pages.</summary>
    /// <remarks>With no active filter or search, this returns an empty list.</remarks>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The matching local rows.</returns>
    public MethodResult<IReadOnlyList<TRow>> GetFilteredLocalRecords<TRow>() => Method<IReadOnlyList<TRow>>(name: "getFilteredRecords");

    /// <summary>Shows the rows that hold a text; empty text shows every row.</summary>
    /// <param name="searchString">The text.</param>
    public void Search(Arg<string> searchString) => Method([searchString]);

    /// <summary>Searches the grid and waits for the displayed results. Empty text clears the search.</summary>
    /// <param name="searchString">The text to search for.</param>
    public void SearchAsync(Arg<string> searchString) => MethodAsync([searchString]);

    /// <summary>Groups the grid's rows by a column.</summary>
    /// <param name="columnName">The column's field.</param>
    public void GroupColumn(Arg<Field> columnName) => Method([columnName]);

    /// <summary>Groups an ungrouped column and waits for the grid's grouping action to finish.</summary>
    /// <param name="columnName">The column's field.</param>
    public void GroupColumnAsync(Arg<Field> columnName) => MethodAsync([columnName]);

    /// <summary>Stops grouping the grid's rows by a column.</summary>
    /// <param name="columnName">The column's field.</param>
    public void UngroupColumn(Arg<Field> columnName) => Method([columnName]);

    /// <summary>Ungroups a grouped column and waits for the grid's ungrouping action to finish.</summary>
    /// <param name="columnName">The grouped column's field.</param>
    public void UngroupColumnAsync(Arg<Field> columnName) => MethodAsync([columnName]);

    /// <summary>Clears every grouping of the grid.</summary>
    public void ClearGrouping() => Method();

    /// <summary>Clears the grid's active grouping and waits for its ungrouping action to finish.</summary>
    public void ClearGroupingAsync() => MethodAsync();

    /// <summary>Collapses every group and keeps its heading visible.</summary>
    public void GroupCollapseAll() => Method();

    /// <summary>Expands every group to show its rows.</summary>
    public void GroupExpandAll() => Method();

    /// <summary>Shows a hidden column, found by its field.</summary>
    /// <param name="keys">The column's field.</param>
    public void ShowColumns(Arg<Field> keys) => Method([keys, Fixed("field")]);

    /// <summary>Hides a column, found by its field.</summary>
    /// <param name="keys">The column's field.</param>
    public void HideColumns(Arg<Field> keys) => Method([keys, Fixed("field")]);

    /// <summary>Fits the width of every column to its content.</summary>
    public void AutoFitColumns() => Method();

    /// <summary>Fits the width of a column to its content.</summary>
    /// <param name="fieldNames">The column's field.</param>
    public void AutoFitColumns(Arg<Field> fieldNames) => Method([fieldNames]);

    /// <summary>Moves a column to the place of another.</summary>
    /// <param name="fromFName">The field of the column that moves.</param>
    /// <param name="toFName">The field of the column whose place it takes.</param>
    public void ReorderColumns(Arg<Field> fromFName, Arg<Field> toFName) => Method([fromFName, toFName]);

    /// <summary>Moves a column from its current position to another position.</summary>
    /// <remarks>Enable reordering on the grid. Read the field's current position again after moving a column.</remarks>
    /// <param name="fromIndex">The column's current position, from zero.</param>
    /// <param name="toIndex">The position the column takes, from zero.</param>
    public void ReorderColumnByIndex(Arg<int> fromIndex, Arg<int> toIndex) => Method([fromIndex, toIndex]);

    /// <summary>Finds the current position of a column by its field.</summary>
    /// <param name="field">The column's field.</param>
    /// <returns>The position from zero, or -1 when the field has no column.</returns>
    public MethodResult<int> GetColumnIndexByField(Arg<Field> field) => Method<int>([field]);

    /// <summary>Finds the current position of a column by its Grid-assigned identifier.</summary>
    /// <param name="uid">The column identifier.</param>
    /// <returns>The position from zero, or -1 when the identifier has no column.</returns>
    public MethodResult<int> GetColumnIndexByUid(Arg<string> uid) => Method<int>([uid]);

    /// <summary>Reads the Grid-assigned identifier of a column by its field.</summary>
    /// <param name="field">The column's field.</param>
    /// <returns>The current identifier, or no value when the field has no column.</returns>
    public MethodResult<string?> GetUidByColumnField(Arg<Field> field) => Method<string?>([field]);

    /// <summary>Reads the columns in their current order, including hidden columns.</summary>
    /// <remarks>Column virtualization can return the current virtual column block.</remarks>
    /// <returns>The Grid's current live column collection.</returns>
    public LiveObjects<Column> GetColumns() => ReturnedObjects<Column>();

    /// <summary>Reads the hidden columns.</summary>
    /// <returns>The hidden columns.</returns>
    public LiveObjects<Column> GetHiddenColumns() => ReturnedObjects<Column>();

    /// <summary>Reads the fields of the visible columns in their current order.</summary>
    /// <returns>Each visible column's field, including empty entries for columns with no field.</returns>
    public MethodResult<IReadOnlyList<string?>> GetColumnFieldNames() => Method<IReadOnlyList<string?>>();

    /// <summary>Reads a column using its Grid-assigned identifier.</summary>
    /// <param name="uid">The current column identifier.</param>
    /// <returns>The live column, which can be absent when the identifier has no column.</returns>
    public Column GetColumnByUid(Arg<string> uid) => ReturnedObject<Column>([uid], nullable: true);

    /// <summary>Reads the visible columns in their current order.</summary>
    /// <returns>The visible columns.</returns>
    public LiveObjects<Column> GetVisibleColumns() => ReturnedObjects<Column>();

    /// <summary>Reads a column of the grid, found by its field.</summary>
    /// <param name="field">The column's field.</param>
    /// <returns>The column.</returns>
    public Column GetColumnByField(Arg<Field> field) => ReturnedObject<Column>([field]);

    /// <summary>Applies changes to the live column definitions and renders the column layout.</summary>
    public void RefreshColumns() => Method();

    /// <summary>Renders the grid's header again, so it shows a column's written text.</summary>
    public void RefreshHeader() => Method();

    /// <summary>Opens the grid's column chooser.</summary>
    public void OpenColumnChooser() => Method();

    /// <summary>Selects a row.</summary>
    /// <param name="index">The row's position, from 0.</param>
    public void SelectRow(Arg<int> index) => Method([index]);

    /// <summary>Selects a row and optionally removes it when it is already selected.</summary>
    /// <param name="index">The row's position, from 0.</param>
    /// <param name="isToggle">Whether repeating a single selection removes that row.</param>
    public void SelectRow(Arg<int> index, Arg<bool> isToggle) => Method([index, isToggle]);

    /// <summary>Selects the rows at the given positions in a grid configured for multiple selection.</summary>
    /// <param name="rowIndexes">The positions of the rows, from 0.</param>
    public void SelectRows(Arg<IReadOnlyList<int>> rowIndexes) => Method([rowIndexes]);

    /// <summary>Selects the rows from one position to another.</summary>
    /// <param name="startIndex">The first row's position, from 0.</param>
    /// <param name="endIndex">The last row's position.</param>
    public void SelectRowsByRange(Arg<int> startIndex, Arg<int> endIndex) => Method([startIndex, endIndex]);

    /// <summary>Selects one cell in a grid configured for cell selection.</summary>
    /// <param name="cellIndex">The row and column of the cell.</param>
    public void SelectCell(Arg<IIndex> cellIndex) => Method([cellIndex]);

    /// <summary>Selects one cell or removes its selection when it is already selected.</summary>
    /// <param name="cellIndex">The row and column of the cell.</param>
    /// <param name="isToggle">Whether repeating the selection removes it.</param>
    public void SelectCell(Arg<IIndex> cellIndex, Arg<bool> isToggle) => Method([cellIndex, isToggle]);

    /// <summary>Selects the specified cells of a grid configured for multiple cell selection.</summary>
    /// <param name="rowCellIndexes">A nonempty list of rows and the column positions to mark in each.</param>
    public void SelectCells(Arg<IReadOnlyList<ISelectedCell>> rowCellIndexes) => Method([rowCellIndexes]);

    /// <summary>Selects one cell as a range with its end omitted.</summary>
    /// <remarks>Use multiple selection with cell or combined selection mode.</remarks>
    /// <param name="startIndex">The cell to select.</param>
    public void SelectCellsByRange(Arg<IIndex> startIndex) => Method([startIndex]);

    /// <summary>Selects the range between two cells, including both endpoints.</summary>
    /// <remarks>Use multiple selection with cell or combined selection mode. Box selection marks a rectangle.</remarks>
    /// <param name="startIndex">The first cell.</param>
    /// <param name="endIndex">The last cell.</param>
    public void SelectCellsByRange(Arg<IIndex> startIndex, Arg<IIndex> endIndex) => Method([startIndex, endIndex]);

    /// <summary>Reads the selected column positions in each row that contains selected cells.</summary>
    /// <returns>The selected cells, grouped by row.</returns>
    public MethodResult<IReadOnlyList<ISelectedCell>> GetSelectedRowCellIndexes() => Method<IReadOnlyList<ISelectedCell>>();

    /// <summary>Clears the selected rows and keeps any selected cells.</summary>
    public void ClearRowSelection() => Method();

    /// <summary>Clears the selected cells and keeps any selected rows.</summary>
    public void ClearCellSelection() => Method();

    /// <summary>Clears the grid's selection.</summary>
    public void ClearSelection() => Method();

    /// <summary>Reads the positions of the selected rows.</summary>
    /// <returns>The positions, from 0.</returns>
    public MethodResult<IReadOnlyList<int>> GetSelectedRowIndexes() => Method<IReadOnlyList<int>>();

    /// <summary>Reads the selected rows.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The rows.</returns>
    public MethodResult<IReadOnlyList<TRow>> GetSelectedRecords<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Reads the position of a row, found by its key.</summary>
    /// <typeparam name="TKey">The type of the rows' key member, text or a number.</typeparam>
    /// <param name="value">The row's key.</param>
    /// <returns>The row's position, from 0.</returns>
    public MethodResult<int> GetRowIndexByPrimaryKey<TKey>(Arg<TKey> value) => Method<int>([value]);

    /// <summary>Opens the selected row for editing.</summary>
    public void StartEdit() => Method();

    /// <summary>Saves the row or the batch being edited.</summary>
    public void EndEdit() => Method();

    /// <summary>Closes the row being edited without saving it.</summary>
    public void CloseEdit() => Method();

    /// <summary>Adds a row to the grid.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="data">The row.</param>
    public void AddRecord<TRow>(Arg<TRow> data) where TRow : class => Method([data]);

    /// <summary>Adds a row to the grid at a position.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="data">The row.</param>
    /// <param name="index">The position the row takes, from 0.</param>
    public void AddRecord<TRow>(Arg<TRow> data, Arg<int> index) where TRow : class => Method([data, index]);

    /// <summary>Deletes the selected row.</summary>
    public void DeleteRecord() => Method();

    /// <summary>Replaces the row at a position.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="index">The row's position, from 0.</param>
    /// <param name="data">The row that replaces it.</param>
    public void UpdateRow<TRow>(Arg<int> index, Arg<TRow> data) where TRow : class => Method([index, data]);

    /// <summary>Replaces the data of a row, found by its key, without saving it.</summary>
    /// <remarks>Write both type arguments, the key's type and the row class.</remarks>
    /// <typeparam name="TKey">The type of the rows' key member, text or a number.</typeparam>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="key">The row's key.</param>
    /// <param name="rowData">The row's data.</param>
    public void SetRowData<TKey, TRow>(Arg<TKey> key, Arg<TRow> rowData) where TRow : class => Method([key, rowData]);

    /// <summary>Writes a value to a cell of a row, found by its key, without saving it.</summary>
    /// <remarks>Write both type arguments, the key's type and the cell's.</remarks>
    /// <typeparam name="TKey">The type of the rows' key member, text or a number.</typeparam>
    /// <typeparam name="TValue">The type of the column's member.</typeparam>
    /// <param name="key">The row's key.</param>
    /// <param name="field">The cell's column.</param>
    /// <param name="value">The value.</param>
    public void SetCellValue<TKey, TValue>(Arg<TKey> key, Arg<Field<TValue>> field, Arg<TValue> value) => Method([key, field, value]);

    /// <summary>Opens a cell for editing, in the grid's batch edit mode.</summary>
    /// <param name="index">The row's position, from 0.</param>
    /// <param name="field">The cell's column.</param>
    public void EditCell(Arg<int> index, Arg<Field> field) => Method([index, field]);

    /// <summary>Writes a value to a cell, in the grid's batch edit mode.</summary>
    /// <typeparam name="TValue">The type of the column's member.</typeparam>
    /// <param name="rowIndex">The row's position, from 0.</param>
    /// <param name="field">The cell's column.</param>
    /// <param name="value">The value.</param>
    public void UpdateCell<TValue>(Arg<int> rowIndex, Arg<Field<TValue>> field, Arg<TValue> value) => Method([rowIndex, field, value]);

    /// <summary>Saves the cell being edited, in the grid's batch edit mode.</summary>
    public void SaveCell() => Method();

    /// <summary>Reads the rows the grid's batch edit adds, changes and deletes, before they are saved.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The changes.</returns>
    public BatchChanges<TRow> GetBatchChanges<TRow>() => ReturnedObject<BatchChanges<TRow>>();

    /// <summary>Saves the active inline edit and waits for the save action to finish.</summary>
    public void EndEditAsync() => MethodAsync();

    /// <summary>Adds a record and waits for the add action to finish.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="data">The record.</param>
    public void AddRecordAsync<TRow>(Arg<TRow> data) where TRow : class => MethodAsync([data]);

    /// <summary>Inserts a record at a position and waits for the add action to finish.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="data">The record.</param>
    /// <param name="index">The row's position, from zero.</param>
    public void AddRecordAsync<TRow>(Arg<TRow> data, Arg<int> index) where TRow : class => MethodAsync([data, index]);

    /// <summary>Deletes the selected records and waits for the delete action to finish.</summary>
    public void DeleteRecordAsync() => MethodAsync();

    /// <summary>Deletes a record identified by its field and waits for the delete action to finish.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="field">The field of the column.</param>
    /// <param name="data">The record.</param>
    public void DeleteRecordAsync<TRow>(Arg<Field> field, Arg<TRow> data) where TRow : class => MethodAsync([field, data]);

    /// <summary>Updates a row at its position and waits for the edit action to finish.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="index">The row's position, from zero.</param>
    /// <param name="data">The record.</param>
    public void UpdateRowAsync<TRow>(Arg<int> index, Arg<TRow> data) where TRow : class => MethodAsync([index, data]);

    /// <summary>Updates a text cell by its text key and waits for the specified delay.</summary>
    /// <param name="key">The primary key of the row.</param>
    /// <param name="field">The field of the column.</param>
    /// <param name="value">The new text.</param>
    /// <param name="delay">Milliseconds to wait after updating the cell.</param>
    public void SetCellValueAsync(Arg<string> key, Arg<Field<string>> field, Arg<string> value, Arg<int> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Updates the displayed row by its text key.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="key">The primary key of the row.</param>
    /// <param name="rowData">The replacement row.</param>
    public void SetRowDataAsync<TRow>(Arg<string> key, Arg<TRow> rowData) where TRow : class => MethodAsync([key, rowData]);

    /// <summary>Applies added, changed and deleted records to the grid.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="changes">The records to add, change and delete.</param>
    public void BatchUpdate<TRow>(Arg<RowChanges<TRow>> changes) where TRow : class => Method([changes]);

    /// <summary>Queues changes to apply together when the grid processes its pending updates.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <param name="changes">The records to add, change and delete.</param>
    public void BatchAsyncUpdate<TRow>(Arg<RowChanges<TRow>> changes) where TRow : class => Method([changes]);

    /// <summary>Exports the grid's rows to an Excel file and awaits EJ2's export operation.</summary>
    public void ExcelExport() => MethodAsync();

    /// <summary>Exports the grid's rows to a CSV file and awaits EJ2's export operation.</summary>
    public void CsvExport() => MethodAsync();

    /// <summary>Exports the grid's rows to a PDF file and awaits EJ2's export operation.</summary>
    public void PdfExport() => MethodAsync();

    /// <summary>Marks the specified records as pinned in a grid with a primary key.</summary>
    /// <typeparam name="TRow">The grid's record type.</typeparam>
    /// <param name="data">The records to pin.</param>
    public void PinRows<TRow>(Arg<IReadOnlyList<TRow>> data) where TRow : class => Method([data]);

    /// <summary>Removes the pins from the given records in a grid with a primary key.</summary>
    /// <typeparam name="TRow">The grid's record type.</typeparam>
    /// <param name="data">The records to unpin.</param>
    public void UnpinRows<TRow>(Arg<IReadOnlyList<TRow>> data) where TRow : class => Method([data]);

    /// <summary>Prints the grid.</summary>
    public void Print() => Method();

    /// <summary>Gets the event raised when the grid pages, sorts, filters, searches or groups rows the server holds.</summary>
    public Event<DataStateChangeEventArgs> DataStateChange => Event<DataStateChangeEventArgs>();

    /// <summary>Gets the event raised when a person clicks an item of the grid's toolbar.</summary>
    public Event<ClickEventArgs> ToolbarClick => Event<ClickEventArgs>();

    /// <summary>Gets the event raised when a person clicks a row.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The event.</returns>
    public Event<RecordClickEventArgs<TRow>> RecordClick<TRow>() => Event<RecordClickEventArgs<TRow>>();

    /// <summary>Gets the event raised once a row is selected.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The event.</returns>
    public Event<RowSelectEventArgs<TRow>> RowSelected<TRow>() => Event<RowSelectEventArgs<TRow>>();

    /// <summary>Gets the event raised as each action of the grid begins, such as a sort or a save.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The event.</returns>
    public Event<ActionEventArgs<TRow>> ActionBegin<TRow>() => Event<ActionEventArgs<TRow>>();

    /// <summary>Gets the event raised as each action of the grid completes.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The event.</returns>
    public Event<ActionEventArgs<TRow>> ActionComplete<TRow>() => Event<ActionEventArgs<TRow>>();

    /// <summary>Gets the event raised before a row opens for editing.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The event.</returns>
    public Event<BeginEditArgs<TRow>> BeginEdit<TRow>() => Event<BeginEditArgs<TRow>>();

    /// <summary>Gets the event raised before an edited cell is saved, in the grid's batch edit mode.</summary>
    /// <remarks>Write both type arguments, the row class and the type of the cell's member.</remarks>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <typeparam name="TValue">The type of the cell's member.</typeparam>
    /// <returns>The event.</returns>
    public Event<CellSaveArgs<TRow, TValue>> CellSave<TRow, TValue>() => Event<CellSaveArgs<TRow, TValue>>();

    /// <summary>Gets the event raised once an edited cell is saved, in the grid's batch edit mode.</summary>
    /// <remarks>Write both type arguments, the row class and the type of the cell's member.</remarks>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <typeparam name="TValue">The type of the cell's member.</typeparam>
    /// <returns>The event.</returns>
    public Event<CellSaveArgs<TRow, TValue>> CellSaved<TRow, TValue>() => Event<CellSaveArgs<TRow, TValue>>();

    /// <summary>Gets the event raised before the grid's batch edit is saved.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <returns>The event.</returns>
    public Event<BeforeBatchSaveArgs<TRow>> BeforeBatchSave<TRow>() => Event<BeforeBatchSaveArgs<TRow>>();

    /// <summary>
    /// The direction of a sort, written by its name.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SortDirection>))]
    public enum SortDirection
    {
        /// <summary>Sorts from the lowest value to the highest.</summary>
        [JsonStringEnumMemberName("Ascending")]
        Ascending,

        /// <summary>Sorts from the highest value to the lowest.</summary>
        [JsonStringEnumMemberName("Descending")]
        Descending,
    }

    /// <summary>
    /// How <see cref="FilterByColumn"/> compares a row's text with the filter's text, written by its name.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FilterOperator>))]
    public enum FilterOperator
    {
        /// <summary>Keeps a row whose text holds the filter's text.</summary>
        [JsonStringEnumMemberName("contains")]
        Contains,

        /// <summary>Keeps a row whose text is the filter's text.</summary>
        [JsonStringEnumMemberName("equal")]
        Equal,

        /// <summary>Keeps a row whose text is not the filter's text.</summary>
        [JsonStringEnumMemberName("notequal")]
        NotEqual,

        /// <summary>Keeps a row whose text starts with the filter's text.</summary>
        [JsonStringEnumMemberName("startswith")]
        StartsWith,

        /// <summary>Keeps a row whose text ends with the filter's text.</summary>
        [JsonStringEnumMemberName("endswith")]
        EndsWith,
    }

    /// <summary>
    /// A page of rows the server answers, each member named as EJ2 names it.
    /// </summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "DataResult")]
    public sealed class DataResult<TRow>
    {
        /// <summary>Gets or sets the rows of the page.</summary>
        [JsonPropertyName("result")]
        public required IReadOnlyList<TRow> Result { get; set; }

        /// <summary>Gets or sets the count of every row the server holds.</summary>
        [JsonPropertyName("count")]
        public int Count { get; set; }
    }

    /// <summary>The settings of the Grid's current page.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PageSettingsModel")]
    public sealed class PageSettingsModel : JsObject
    {
        /// <summary>Gets the one-based page number.</summary>
        public ReadOnly<int> CurrentPage => ReadOnly<int>(optional: true);

        /// <summary>Gets the number of records shown on a full page.</summary>
        public ReadOnly<int> PageSize => ReadOnly<int>(optional: true);
    }

    /// <summary>The current ordering of the Grid.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SortSettingsModel")]
    public sealed class SortSettingsModel : JsObject
    {
        /// <summary>Gets the sorted columns in priority order.</summary>
        public LiveObjects<SortDescriptorModel> Columns => LiveObjects<SortDescriptorModel>(optional: true);
    }

    /// <summary>A column in the Grid's current sort order.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SortDescriptorModel")]
    public sealed class SortDescriptorModel : JsObject
    {
        /// <summary>Gets the field by which the rows are ordered.</summary>
        public ReadOnly<string> Field => ReadOnly<string>(optional: true);

        /// <summary>Gets the direction of the current sort on that column.</summary>
        public ReadOnly<SortDirection> Direction => ReadOnly<SortDirection>(optional: true);
    }

    /// <summary>The search currently applied to the Grid.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SearchSettings")]
    public sealed class LiveSearchSettings : JsObject
    {
        /// <summary>Gets the search text, which is empty when the Grid is not searched.</summary>
        public ReadOnly<string> Key => ReadOnly<string>();
    }

    /// <summary>A cell identified by its zero-based row and column positions.</summary>
    /// <param name="rowIndex">The row position.</param>
    /// <param name="cellIndex">The column position.</param>
    [Mirrors("@syncfusion/ej2-grids", "IIndex")]
    public sealed class IIndex(int rowIndex, int cellIndex)
    {
        /// <summary>Gets the row position, from zero.</summary>
        [JsonPropertyName("rowIndex")]
        public int RowIndex { get; } = rowIndex;

        /// <summary>Gets the column position, from zero.</summary>
        [JsonPropertyName("cellIndex")]
        public int CellIndex { get; } = cellIndex;
    }

    /// <summary>The selected cells in one row of the grid.</summary>
    /// <param name="rowIndex">The row position.</param>
    /// <param name="cellIndexes">The positions of the selected columns.</param>
    [Mirrors("@syncfusion/ej2-grids", "ISelectedCell")]
    public sealed class ISelectedCell(int rowIndex, IReadOnlyList<int> cellIndexes)
    {
        /// <summary>Gets the row position, from zero.</summary>
        [JsonPropertyName("rowIndex")]
        public int RowIndex { get; } = rowIndex;

        /// <summary>Gets the selected column positions, from zero.</summary>
        [JsonPropertyName("cellIndexes")]
        public IReadOnlyList<int> CellIndexes { get; } = cellIndexes;
    }

    /// <summary>
    /// A column of the grid, read through its field or the visible columns.
    /// </summary>
    [Mirrors("@syncfusion/ej2-grids", "Column")]
    public sealed class Column : JsObject
    {
        /// <summary>Gets the field bound to this column.</summary>
        public ReadOnly<string> Field => ReadOnly<string>();

        /// <summary>Gets the text the column's header shows.</summary>
        /// <remarks>Call <see cref="RefreshHeader"/> after a write, so the header shows the text.</remarks>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Gets whether the column shows.</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>Records to apply to a grid in one batch.</summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "BatchChanges")]
    public sealed class RowChanges<TRow> where TRow : class
    {
        /// <summary>Gets or sets the records to add.</summary>
        [JsonPropertyName("addedRecords")]
        public IReadOnlyList<TRow> AddedRecords { get; set; } = [];

        /// <summary>Gets or sets the records to replace by primary key.</summary>
        [JsonPropertyName("changedRecords")]
        public IReadOnlyList<TRow> ChangedRecords { get; set; } = [];

        /// <summary>Gets or sets the records to delete by primary key.</summary>
        [JsonPropertyName("deletedRecords")]
        public IReadOnlyList<TRow> DeletedRecords { get; set; } = [];
    }

    /// <summary>
    /// The rows the grid's batch edit adds, changes and deletes, which <see cref="GetBatchChanges{TRow}"/> reads and
    /// <see cref="BeforeBatchSaveArgs{TRow}"/> holds.
    /// </summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "BatchChanges")]
    public sealed class BatchChanges<TRow> : JsObject
    {
        /// <summary>Gets the rows the batch adds.</summary>
        public ReadOnly<IReadOnlyList<TRow>> AddedRecords => ReadOnly<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets the rows the batch changes.</summary>
        public ReadOnly<IReadOnlyList<TRow>> ChangedRecords => ReadOnly<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets the rows the batch deletes.</summary>
        public ReadOnly<IReadOnlyList<TRow>> DeletedRecords => ReadOnly<IReadOnlyList<TRow>>(optional: true);
    }

    /// <summary>
    /// What a listener of <see cref="DataStateChange"/> receives: the state of the grid the server answers with a page.
    /// </summary>
    [Mirrors("@syncfusion/ej2-grids", "DataStateChangeEventArgs")]
    public sealed class DataStateChangeEventArgs : JsObject
    {
        /// <summary>Gets the event's name, <c>dataStateChange</c>.</summary>
        public ReadOnly<string> Name => ReadOnly<string>();

        /// <summary>Gets the count of rows the page skips.</summary>
        public ReadOnly<int> Skip => ReadOnly<int>(optional: true);

        /// <summary>Gets the count of rows the page takes.</summary>
        public ReadOnly<int> Take => ReadOnly<int>(optional: true);

        /// <summary>Gets whether the grid asks for the count of every row.</summary>
        public ReadOnly<bool> RequiresCounts => ReadOnly<bool>(optional: true);

        /// <summary>Gets the columns the rows are sorted by.</summary>
        public ReadOnly<IReadOnlyList<Sorts>> Sorted => ReadOnly<IReadOnlyList<Sorts>>(optional: true);

        /// <summary>Gets the fields the rows are grouped by.</summary>
        public ReadOnly<IReadOnlyList<string>> Group => ReadOnly<IReadOnlyList<string>>(optional: true);

        /// <summary>Gets the filters the rows meet.</summary>
        public ReadOnly<IReadOnlyList<Predicate>> Where => ReadOnly<IReadOnlyList<Predicate>>(optional: true);

        /// <summary>Gets the searches the rows meet.</summary>
        public ReadOnly<IReadOnlyList<SearchSettingsModel>> Search => ReadOnly<IReadOnlyList<SearchSettingsModel>>(optional: true);

        /// <summary>Gets the action that changes the state, such as a sort.</summary>
        public GridActionEventArgs Action => LiveObject<GridActionEventArgs>(optional: true);
    }

    /// <summary>
    /// The action <see cref="DataStateChangeEventArgs"/> holds: a page, sort, filter, search or grouping.
    /// </summary>
    [Mirrors("@syncfusion/ej2-grids", "GridActionEventArgs")]
    public sealed class GridActionEventArgs : JsObject
    {
        /// <summary>Gets the name of the event EJ2 last raised with the action.</summary>
        public ReadOnly<string> Name => ReadOnly<string>();

        /// <summary>Gets the name of the action, such as sorting or paging.</summary>
        public ReadOnly<string> RequestType => ReadOnly<string>(optional: true);

        /// <summary>Gets the kind of the action's event.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(optional: true);

        /// <summary>Gets the field of the column a sort or a grouping is for.</summary>
        public ReadOnly<string> ColumnName => ReadOnly<string>(optional: true);

        /// <summary>Gets the direction of a sort.</summary>
        public ReadOnly<SortDirection> Direction => ReadOnly<SortDirection>(optional: true);
    }

    /// <summary>
    /// A column the rows are sorted by, which <see cref="DataStateChangeEventArgs"/> hands, each member named as EJ2 names it.
    /// </summary>
    [Mirrors("@syncfusion/ej2-grids", "Sorts")]
    public sealed class Sorts
    {
        /// <summary>Gets or sets the column's field.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Gets or sets the direction of the sort.</summary>
        [JsonPropertyName("direction")]
        public string? Direction { get; set; }
    }

    /// <summary>
    /// A filter the rows meet, which <see cref="DataStateChangeEventArgs"/> hands, each member named as EJ2 names it.
    /// </summary>
    [Mirrors("@syncfusion/ej2-data", "Predicate")]
    public sealed class Predicate
    {
        /// <summary>Gets or sets the field of the column the filter is for.</summary>
        [JsonPropertyName("field")]
        public string Field { get; set; } = "";

        /// <summary>Gets or sets how a row's value is compared with the filter's.</summary>
        [JsonPropertyName("operator")]
        public string Operator { get; set; } = "";

        /// <summary>Gets or sets how the filter joins the filters it holds, "and" or "or".</summary>
        [JsonPropertyName("condition")]
        public string Condition { get; set; } = "";

        /// <summary>Gets or sets the filters this filter joins.</summary>
        [JsonPropertyName("predicates")]
        public IReadOnlyList<Predicate> Predicates { get; set; } = [];
    }

    /// <summary>
    /// A search the rows meet, which <see cref="DataStateChangeEventArgs"/> hands, each member named as EJ2 names it.
    /// </summary>
    [Mirrors("@syncfusion/ej2-grids", "SearchSettingsModel")]
    public sealed class SearchSettingsModel
    {
        /// <summary>Gets or sets the fields of the columns the search reads.</summary>
        [JsonPropertyName("fields")]
        public IReadOnlyList<string>? Fields { get; set; }

        /// <summary>Gets or sets the text the search looks for.</summary>
        [JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>Gets or sets how a row's value is compared with the text.</summary>
        [JsonPropertyName("operator")]
        public string? Operator { get; set; }
    }

    /// <summary>
    /// What a listener of <see cref="ToolbarClick"/> receives.
    /// </summary>
    [Mirrors("@syncfusion/ej2-navigations", "ClickEventArgs")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>Gets the event's name, <c>toolbarClick</c>.</summary>
        public ReadOnly<string> Name => ReadOnly<string>(optional: true);

        /// <summary>Gets the item the person clicked, read with <c>Read</c>.</summary>
        public ReadOnly<ItemModel> Item => ReadOnly<ItemModel>();

        /// <summary>Gets whether the grid's own action for the item stops; write true to stop it.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);
    }

    /// <summary>
    /// An item of the grid's toolbar, as EJ2 holds it.
    /// </summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel
    {
        /// <summary>Gets or sets the item's id.</summary>
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>Gets or sets the item's text.</summary>
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    /// <summary>
    /// What a listener of <see cref="RecordClick{TRow}"/> receives.
    /// </summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "RecordClickEventArgs")]
    public sealed class RecordClickEventArgs<TRow> : JsObject
    {
        /// <summary>Gets the event's name, <c>recordClick</c>.</summary>
        public ReadOnly<string> Name => ReadOnly<string>(optional: true);

        /// <summary>Gets the row the person clicked.</summary>
        public ReadOnly<TRow> RowData => ReadOnly<TRow>(optional: true);

        /// <summary>Gets the position of the row, from 0.</summary>
        public ReadOnly<int> RowIndex => ReadOnly<int>(optional: true);

        /// <summary>Gets the position of the cell the person clicked in its row, from 0.</summary>
        public ReadOnly<int> CellIndex => ReadOnly<int>(optional: true);
    }

    /// <summary>
    /// What a listener of <see cref="RowSelected{TRow}"/> receives.
    /// </summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "RowSelectEventArgs")]
    public sealed class RowSelectEventArgs<TRow> : JsObject
    {
        /// <summary>Gets the event's name, <c>rowSelected</c>.</summary>
        public ReadOnly<string> Name => ReadOnly<string>();

        /// <summary>Gets the selected row.</summary>
        public ReadOnly<TRow> Data => ReadOnly<TRow>(optional: true);

        /// <summary>Gets the position of the selected row, from 0.</summary>
        public ReadOnly<int> RowIndex => ReadOnly<int>(optional: true);

        /// <summary>Gets the position of the row selected before it, which reads nothing on the first selection.</summary>
        public ReadOnly<int> PreviousRowIndex => ReadOnly<int>(optional: true);

        /// <summary>Gets whether a person selected the row, rather than a call.</summary>
        public ReadOnly<bool> IsInteracted => ReadOnly<bool>(optional: true);
    }

    /// <summary>
    /// What a listener of <see cref="ActionBegin{TRow}"/> or <see cref="ActionComplete{TRow}"/> receives.
    /// </summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "ActionEventArgs")]
    public sealed class ActionEventArgs<TRow> : JsObject
    {
        /// <summary>Gets the event's name, <c>actionBegin</c> or <c>actionComplete</c>.</summary>
        public ReadOnly<string> Name => ReadOnly<string>();

        /// <summary>Gets the name of the action, such as sorting or save.</summary>
        public ReadOnly<string> RequestType => ReadOnly<string>(optional: true);

        /// <summary>Gets the kind of the action's event.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(optional: true);

        /// <summary>Gets what an edit action does to its row, such as add or edit.</summary>
        public ReadOnly<string> Action => ReadOnly<string>(optional: true);

        /// <summary>Gets whether the action stops; write true to stop it.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets the row the action saves.</summary>
        public ReadOnly<TRow> Data => ReadOnly<TRow>(optional: true);

        /// <summary>Gets the row as it was before the action.</summary>
        public ReadOnly<TRow> PreviousData => ReadOnly<TRow>(optional: true);

        /// <summary>Gets the position of the action's row, from 0.</summary>
        public ReadOnly<int> RowIndex => ReadOnly<int>(optional: true);

        /// <summary>Gets the position of the selected row, from 0.</summary>
        public ReadOnly<int> SelectedRow => ReadOnly<int>(optional: true);
    }

    /// <summary>
    /// What a listener of <see cref="BeginEdit{TRow}"/> receives.
    /// </summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "BeginEditArgs")]
    public sealed class BeginEditArgs<TRow> : JsObject
    {
        /// <summary>Gets the event's name, <c>beginEdit</c>.</summary>
        public ReadOnly<string> Name => ReadOnly<string>();

        /// <summary>Gets the row that opens for editing.</summary>
        public ReadOnly<TRow> RowData => ReadOnly<TRow>(optional: true);

        /// <summary>Gets the position of the row, from 0.</summary>
        public ReadOnly<int> RowIndex => ReadOnly<int>(optional: true);

        /// <summary>Gets the kind of the event.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(optional: true);

        /// <summary>Gets whether the row stays closed; write true to keep it closed.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);
    }

    /// <summary>
    /// What a listener of <see cref="CellSave{TRow, TValue}"/> or <see cref="CellSaved{TRow, TValue}"/> receives.
    /// </summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    /// <typeparam name="TValue">The type of the cell's member.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "CellSaveArgs")]
    public sealed class CellSaveArgs<TRow, TValue> : JsObject
    {
        /// <summary>Gets the event's name, <c>cellSave</c> or <c>cellSaved</c>.</summary>
        public ReadOnly<string> Name => ReadOnly<string>();

        /// <summary>Gets the row the cell belongs to.</summary>
        public ReadOnly<TRow> RowData => ReadOnly<TRow>(optional: true);

        /// <summary>Gets the field of the cell's column.</summary>
        public ReadOnly<string> ColumnName => ReadOnly<string>(optional: true);

        /// <summary>Gets the value the cell saves.</summary>
        public ReadOnly<TValue> Value => ReadOnly<TValue>(optional: true);

        /// <summary>Gets the value the cell held before the edit.</summary>
        public ReadOnly<TValue> PreviousValue => ReadOnly<TValue>(optional: true);

        /// <summary>Gets whether the save stops; write true to stop it.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);
    }

    /// <summary>
    /// What a listener of <see cref="BeforeBatchSave{TRow}"/> receives.
    /// </summary>
    /// <typeparam name="TRow">The class of the rows.</typeparam>
    [Mirrors("@syncfusion/ej2-grids", "BeforeBatchSaveArgs")]
    public sealed class BeforeBatchSaveArgs<TRow> : JsObject
    {
        /// <summary>Gets the event's name, <c>beforeBatchSave</c>.</summary>
        public ReadOnly<string> Name => ReadOnly<string>();

        /// <summary>Gets the rows the batch adds, changes and deletes.</summary>
        public BatchChanges<TRow> BatchChanges => LiveObject<BatchChanges<TRow>>(optional: true);

        /// <summary>Gets whether the save stops; write true to stop it.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);
    }
}
