using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A tree grid: EJ2's TreeGrid, rows of data in a hierarchy a person expands, sorts, selects and edits.
/// </summary>
[Mirrors("@syncfusion/ej2-treegrid", "TreeGrid")]
public sealed class FusionTreeGrid : FusionComponent
{
    /// <summary>Triggers when TreeGrid actions like sorting, filtering, paging, etc., start.</summary>
    public Event<ActionBeginEventArgs> ActionBegin => Event<ActionBeginEventArgs>();

    /// <summary>Triggers when TreeGrid actions like sorting, filtering, paging, etc., are completed.</summary>
    public Event<ActionCompleteEventArgs> ActionComplete => Event<ActionCompleteEventArgs>();

    /// <summary>Triggers when any TreeGrid action fails to achieve the desired results.</summary>
    public Event<FailureEventArgs> ActionFailure => Event<FailureEventArgs>();

    /// <summary>Adds a new record to the TreeGrid at the specified position or default location.</summary>
    public void AddRecord<TRow>(Arg<TRow> data, Arg<int> index, Arg<FusionTreeGridRowPosition> position) => Method([data, index, position]);

    /// <summary>Adds a new record to the TreeGrid at the specified position or default location.</summary>
    public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<int> index, Arg<FusionTreeGridRowPosition> position) => Method([data, index, position]);

    /// <summary>Adds a new record to the TreeGrid at the specified position or default location.</summary>
    public void AddRecord<TRow>(Arg<TRow> data, Arg<int> index) => Method([data, index]);

    /// <summary>Adds a new record to the TreeGrid at the specified position or default location.</summary>
    public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<int> index) => Method([data, index]);

    /// <summary>Adds a new record to the TreeGrid at the specified position or default location.</summary>
    public void AddRecord<TRow>(Arg<TRow> data) => Method([data]);

    /// <summary>Adds a new record to the TreeGrid at the specified position or default location.</summary>
    public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

    /// <summary>Adds a new record to the TreeGrid at the specified position or default location.</summary>
    public void AddRecord() => Method();

    /// <summary>Configures the TreeGrid aggregate rows.</summary>
    public LiveObjects<AggregateRowModel> Aggregates => LiveObjects<AggregateRowModel>();

    /// <summary>Enables exporting the TreeGrid to an Excel file if set to true.</summary>
    public Property<bool> AllowExcelExport => Property<bool>();

    /// <summary>If allowFiltering is set to true the filter bar will be displayed.</summary>
    public Property<bool> AllowFiltering => Property<bool>();

    /// <summary>If allowMultiSorting set to true, then it will allow the user to sort multiple column in the treegrid.</summary>
    public Property<bool> AllowMultiSorting => Property<bool>();

    /// <summary>If allowPaging is set to true, pager renders.</summary>
    public Property<bool> AllowPaging => Property<bool>();

    /// <summary>Enables exporting the TreeGrid to a PDF file if set to true.</summary>
    public Property<bool> AllowPdfExport => Property<bool>();

    /// <summary>If allowReordering is set to true, TreeGrid columns can be reordered.</summary>
    public Property<bool> AllowReordering => Property<bool>();

    /// <summary>If allowResizing is set to true, TreeGrid columns can be resized.</summary>
    public Property<bool> AllowResizing => Property<bool>();

    /// <summary>If allowRowDragAndDrop is set to true, row reordering functionality is enabled, allowing rows to be dragged and dropped within the TreeGrid or across TreeGrids.</summary>
    public Property<bool> AllowRowDragAndDrop => Property<bool>();

    /// <summary>If allowSelection is set to true, selection of (highlight row) TreeGrid records by clicking is allowed.</summary>
    public Property<bool> AllowSelection => Property<bool>();

    /// <summary>If allowSorting is set to true, it allows sorting of treegrid records when column header is clicked.</summary>
    public Property<bool> AllowSorting => Property<bool>();

    /// <summary>If allowTextWrap set to true, then text content will wrap to the next line when its text content exceeds the width of the Column Cells.</summary>
    public Property<bool> AllowTextWrap => Property<bool>();

    /// <summary>If autoCheckHierarchy is set to true, hierarchy checkbox selection is enabled in TreeGrid.</summary>
    public Property<bool> AutoCheckHierarchy => Property<bool>();

    /// <summary>Adjusts column widths to fit their content, ensuring content is displayed without wrapping or truncation.</summary>
    public void AutoFitColumns(Arg<Field> fieldNames) => Method([fieldNames]);

    /// <summary>Adjusts column widths to fit their content, ensuring content is displayed without wrapping or truncation.</summary>
    public void AutoFitColumns() => Method();

    /// <summary>Triggers when records are added in batch mode.</summary>
    public Event<BatchAddArgs> BatchAdd => Event<BatchAddArgs>();

    /// <summary>Triggers before records are cancelled in batch mode.</summary>
    public Event<BatchCancelArgs> BatchCancel => Event<BatchCancelArgs>();

    /// <summary>Triggers when records are deleted in batch mode.</summary>
    public Event<BatchDeleteArgs> BatchDelete => Event<BatchDeleteArgs>();

    /// <summary>Triggers before records are added in batch mode.</summary>
    public Event<BeforeBatchAddArgs> BeforeBatchAdd => Event<BeforeBatchAddArgs>();

    /// <summary>Triggers before records are deleted in batch mode.</summary>
    public Event<BeforeBatchDeleteArgs> BeforeBatchDelete => Event<BeforeBatchDeleteArgs>();

    /// <summary>Triggers before records are saved in batch mode.</summary>
    public Event<BeforeBatchSaveArgs> BeforeBatchSave => Event<BeforeBatchSaveArgs>();

    /// <summary>Triggers before the TreeGrid copy action is initiated.</summary>
    public Event<BeforeCopyEventArgs> BeforeCopy => Event<BeforeCopyEventArgs>();

    /// <summary>Triggers before data is bound to the TreeGrid.</summary>
    public Event<BeforeDataBoundArgs> BeforeDataBound => Event<BeforeDataBoundArgs>();

    /// <summary>Triggers before TreeGrid data is exported to an Excel file.</summary>
    public Event<BeforeExcelExportEventArgs> BeforeExcelExport => Event<BeforeExcelExportEventArgs>();

    /// <summary>Triggers before the TreeGrid paste action is initiated.</summary>
    public Event<BeforePasteEventArgs> BeforePaste => Event<BeforePasteEventArgs>();

    /// <summary>Triggers before TreeGrid data is exported to a PDF document.</summary>
    public Event<BeforePdfExportEventArgs> BeforePdfExport => Event<BeforePdfExportEventArgs>();

    /// <summary>Triggers before the print action begins.</summary>
    public Event<PrintEventArgs> BeforePrint => Event<PrintEventArgs>();

    /// <summary>Triggers before a record is edited.</summary>
    public Event<BeginEditArgs> BeginEdit => Event<BeginEditArgs>();

    /// <summary>Triggers when a selected cell is deselected.</summary>
    public Event<CellDeselectEventArgs> CellDeselected => Event<CellDeselectEventArgs>();

    /// <summary>Triggers before a selected cell is deselected.</summary>
    public Event<CellDeselectEventArgs> CellDeselecting => Event<CellDeselectEventArgs>();

    /// <summary>Triggers when a cell is being edited.</summary>
    public Event<CellEditArgs> CellEdit => Event<CellEditArgs>();

    /// <summary>Triggers when a cell is being saved.</summary>
    public Event<CellSaveArgs> CellSave => Event<CellSaveArgs>();

    /// <summary>Triggers after a cell is saved.</summary>
    public Event<CellSaveArgs> CellSaved => Event<CellSaveArgs>();

    /// <summary>Triggers after a cell is selected.</summary>
    public Event<CellSelectEventArgs> CellSelected => Event<CellSelectEventArgs>();

    /// <summary>Triggers before any cell selection occurs.</summary>
    public Event<CellSelectingEventArgs> CellSelecting => Event<CellSelectingEventArgs>();

    /// <summary>Triggers when the state of a checkbox changes in a checkbox column.</summary>
    public Event<CheckBoxChangeEventArgs> CheckboxChange => Event<CheckBoxChangeEventArgs>();

    /// <summary>Specifies the mapping property path for child records in data source {% codeBlock src='treegrid/childMapping/index.md' %}{% endcodeBlock %}.</summary>
    public Property<string?> ChildMapping => Property<string?>();

    /// <summary>Clears all filters applied to the TreeGrid, restoring the view to show all records.</summary>
    public void ClearFiltering() => Method();

    /// <summary>Deselects all selected rows and cells within the TreeGrid.</summary>
    public void ClearSelection() => Method();

    /// <summary>Clears all the sorted columns in the TreeGrid.</summary>
    public void ClearSorting() => Method();

    /// <summary>Defines the options for printing the TreeGrid.</summary>
    public Property<FusionTreeGridClipMode> ClipMode => Property<FusionTreeGridClipMode>();

    /// <summary>Cancels the current edit operation on the TreeGrid.</summary>
    public void CloseEdit() => Method();

    /// <summary>Collapses all rows in the TreeGrid, hiding all child rows and leaving only parent nodes visible.</summary>
    public void CollapseAll() => Method();

    /// <summary>Collapses all the records at the specified hierarchical level within the TreeGrid.</summary>
    public void CollapseAtLevel(Arg<double> level) => Method([level]);

    /// <summary>Collapses the specified parent row in the TreeGrid.</summary>
    public void CollapseRow<TRow>(TypedSource<HTMLTableRowElement> row, Arg<TRow> record) => Method([(Arg<HTMLTableRowElement>)row, record]);

    /// <summary>Collapses the specified parent row in the TreeGrid.</summary>
    public void CollapseRow(TypedSource<HTMLTableRowElement> row) => Method([(Arg<HTMLTableRowElement>)row]);

    /// <summary>Triggers after a TreeGrid record is collapsed.</summary>
    public Event<RowCollapsedEventArgs> Collapsed => Event<RowCollapsedEventArgs>();

    /// <summary>Triggers while a TreeGrid record is collapsing.</summary>
    public Event<RowCollapsingEventArgs> Collapsing => Event<RowCollapsingEventArgs>();

    /// <summary>Configures the column chooser in the Grid.</summary>
    public ColumnChooserSettingsModel ColumnChooserSettings => LiveObject<ColumnChooserSettingsModel>();

    /// <summary>Triggers continuously while the column header is being dragged.</summary>
    public Event<ColumnDragEventArgs> ColumnDrag => Event<ColumnDragEventArgs>();

    /// <summary>Triggers when column header dragging begins.</summary>
    public Event<ColumnDragEventArgs> ColumnDragStart => Event<ColumnDragEventArgs>();

    /// <summary>Triggers when a column header is dropped onto the target column.</summary>
    public Event<ColumnDragEventArgs> ColumnDrop => Event<ColumnDragEventArgs>();

    /// <summary>Triggers when there is a click on the column menu.</summary>
    public Event<MenuEventArgs> ColumnMenuClick => Event<MenuEventArgs>();

    /// <summary>columnMenuItems defines both built-in and custom column menu items.</summary>
    public Property<IReadOnlyList<FusionTreeGridColumnMenuItems>?> ColumnMenuItems => Property<IReadOnlyList<FusionTreeGridColumnMenuItems>?>();

    /// <summary>columnMenuItems defines both built-in and custom column menu items.</summary>
    public WriteOnly<IReadOnlyList<FusionTreeGridColumnMenuItemModel>?> ColumnMenuItemsObjects => WriteOnly<IReadOnlyList<FusionTreeGridColumnMenuItemModel>?>(name: "columnMenuItems");

    /// <summary>Triggers before the column menu opens.</summary>
    public Event<ColumnMenuOpenEventArgs> ColumnMenuOpen => Event<ColumnMenuOpenEventArgs>();

    /// <summary>Specifies how data is retrieved from the data source for the TreeGrid.</summary>
    public Property<FusionTreeGridColumnQueryModeType> ColumnQueryMode => Property<FusionTreeGridColumnQueryModeType>();

    /// <summary>Triggers when an item in the context menu is clicked.</summary>
    public Event<MenuEventArgs> ContextMenuClick => Event<MenuEventArgs>();

    /// <summary>contextMenuItems defines both built-in and custom context menu items.</summary>
    public Property<IReadOnlyList<FusionTreeGridContextMenuItems>?> ContextMenuItems => Property<IReadOnlyList<FusionTreeGridContextMenuItems>?>();

    /// <summary>contextMenuItems defines both built-in and custom context menu items.</summary>
    public WriteOnly<IReadOnlyList<FusionTreeGridContextMenuItemModel>?> ContextMenuItemsObjects => WriteOnly<IReadOnlyList<FusionTreeGridContextMenuItemModel>?>(name: "contextMenuItems");

    /// <summary>Triggers before the context menu opens.</summary>
    public Event<BeforeOpenCloseMenuEventArgs> ContextMenuOpen => Event<BeforeOpenCloseMenuEventArgs>();

    /// <summary>Copies the data of selected rows or cells to the clipboard.</summary>
    public void Copy(Arg<bool> withHeader) => Method([withHeader]);

    /// <summary>Copies the data of selected rows or cells to the clipboard.</summary>
    public void Copy() => Method();

    /// <summary>copyHierarchyMode Defines the copy clipboard types.</summary>
    public Property<FusionTreeGridCopyHierarchyType> CopyHierarchyMode => Property<FusionTreeGridCopyHierarchyType>();

    /// <summary>Exports the TreeGrid data to a CSV file.</summary>
    public void CsvExport<TRow>(Arg<FusionTreeGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

    /// <summary>Exports the TreeGrid data to a CSV file.</summary>
    public void CsvExport<TRow>(Arg<FusionTreeGridExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

    /// <summary>Exports the TreeGrid data to a CSV file.</summary>
    public void CsvExport() => MethodAsync();

    /// <summary>Triggers when the data source is populated in the TreeGrid.</summary>
    public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

    /// <summary>Mirrors EJ2's dataModule.</summary>
    public DataManipulation DataModule => LiveObject<DataManipulation>();

    /// <summary>It is used to render TreeGrid table rows.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Triggers when data in the TreeGrid is added, deleted, or updated.</summary>
    public Event<DataSourceChangedEventArgs> DataSourceChanged => Event<DataSourceChangedEventArgs>();

    /// <summary>Triggers when TreeGrid actions such as sorting, paging, etc., are completed.</summary>
    public Event<DataStateChangeEventArgs> DataStateChange => Event<DataStateChangeEventArgs>();

    /// <summary>Deletes a record based on specified criteria or the selected record if none specified.</summary>
    public void DeleteRecord<TRow>(Arg<Field> fieldName, Arg<TRow> data) => Method([fieldName, data]);

    /// <summary>Deletes a record based on specified criteria or the selected record if none specified.</summary>
    public void DeleteRecord(Arg<Field> fieldName) => Method([fieldName]);

    /// <summary>Deletes a record based on specified criteria or the selected record if none specified.</summary>
    public void DeleteRecord() => Method();

    /// <summary>Deletes a visible row from the TreeGrid using its HTML element.</summary>
    public void DeleteRow(TypedSource<HTMLTableRowElement> tr) => Method([(Arg<HTMLTableRowElement>)tr]);

    /// <summary>Destroys the TreeGrid component by detaching event handlers, removing attributes and classes, and clearing the component's DOM elements.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers after a detail row expands.</summary>
    public Event<DetailDataBoundEventArgs> DetailDataBound => Event<DetailDataBoundEventArgs>();

    /// <summary>The detail template allows you to show or hide additional information about a particular row.</summary>
    public WriteOnly<string> DetailTemplate => WriteOnly<string>();

    /// <summary>The detail template allows you to show or hide additional information about a particular row. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<DetailTemplateArgs, string> DetailTemplateCallback => Callback<DetailTemplateArgs, string>(name: "detailTemplate");

    /// <summary>Begins editing of a specific cell using row and field indices.</summary>
    public void EditCell(Arg<int> rowIndex, Arg<Field> field) => Method([rowIndex, field]);

    /// <summary>Begins editing of a specific cell using row and field indices.</summary>
    public void EditCell(Arg<int> rowIndex) => Method([rowIndex]);

    /// <summary>Begins editing of a specific cell using row and field indices.</summary>
    public void EditCell() => Method();

    /// <summary>The editModule is used to handle TreeGrid content manipulation.</summary>
    public Edit EditModule => LiveObject<Edit>();

    /// <summary>Configures the edit settings.</summary>
    public EditSettingsModel EditSettings => LiveObject<EditSettingsModel>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>The empty record template that renders customized element or text or image instead of displaying the empty record message in the TreeGrid.</summary>
    public WriteOnly<string> EmptyRecordTemplate => WriteOnly<string>();

    /// <summary>The empty record template that renders customized element or text or image instead of displaying the empty record message in the TreeGrid. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<EmptyRecordTemplateArgs, string> EmptyRecordTemplateCallback => Callback<EmptyRecordTemplateArgs, string>(name: "emptyRecordTemplate");

    /// <summary>If enableAdaptiveUI is set to true, the pop-up UI will become adaptive to small screens, and be used for filtering and other features.</summary>
    public Property<bool> EnableAdaptiveUI => Property<bool>();

    /// <summary>If enableAltRow is set to true, the TreeGrid will render with e-altrow CSS class to the alternative tr elements.</summary>
    public Property<bool> EnableAltRow => Property<bool>();

    /// <summary>If enableAutoFill is set to true, then the auto fill icon will displayed on cell selection for copy cells.</summary>
    public Property<bool> EnableAutoFill => Property<bool>();

    /// <summary>Specifies whether to load all rows in a collapsed state when the TreeGrid is initially rendered.</summary>
    public Property<bool> EnableCollapseAll => Property<bool>();

    /// <summary>Enables or disables column spanning for adjacent cells with similar data.</summary>
    public Property<bool> EnableColumnSpan => Property<bool>();

    /// <summary>Enables column virtualization in the TreeGrid.</summary>
    public Property<bool> EnableColumnVirtualization => Property<bool>();

    /// <summary>If enableHover is set to true, the row hover is enabled in the TreeGrid.</summary>
    public Property<bool> EnableHover => Property<bool>();

    /// <summary>Determines whether to sanitize untrusted HTML content in the TreeGrid.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>If enableImmutableMode is set to true, the TreeGrid will reuse old rows if it exists in the new result instead of full refresh while performing the TreeGrid actions.</summary>
    public Property<bool> EnableImmutableMode => Property<bool>();

    /// <summary>Enables infinite scrolling in the TreeGrid.</summary>
    public Property<bool> EnableInfiniteScrolling => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enables or disables row spanning for adjacent cells with similar data.</summary>
    public Property<bool> EnableRowSpan => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables the sticky header feature, which keeps the column headers visible while scrolling the Tree Grid content or the entire document.</summary>
    public Property<bool> EnableStickyHeader => Property<bool>();

    /// <summary>Enables or disables specified ToolBar items within the TreeGrid.</summary>
    public void EnableToolbarItems(Arg<IReadOnlyList<string>> items, Arg<bool> isEnable) => Method([items, isEnable]);

    /// <summary>Specifies whether to display shimmer effect during scrolling action in virtual scrolling feature.</summary>
    public Property<bool> EnableVirtualMaskRow => Property<bool>();

    /// <summary>If enableVirtualization set to true, then the TreeGrid will render only the rows visible within the view-port and load subsequent rows on vertical scrolling.</summary>
    public Property<bool> EnableVirtualization => Property<bool>();

    /// <summary>Commits the edits made to a record in edit mode, updating the data source.</summary>
    public void EndEdit() => Method();

    /// <summary>Triggers before exporting aggregate cell to Excel document.</summary>
    public Event<AggregateQueryCellInfoEventArgs> ExcelAggregateQueryCellInfo => Event<AggregateQueryCellInfoEventArgs>();

    /// <summary>Exports the TreeGrid data to an Excel file (.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionTreeGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

    /// <summary>Exports the TreeGrid data to an Excel file (.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionTreeGridTreeGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

    /// <summary>Exports the TreeGrid data to an Excel file (.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionTreeGridExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

    /// <summary>Exports the TreeGrid data to an Excel file (.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionTreeGridTreeGridExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

    /// <summary>Exports the TreeGrid data to an Excel file (.xlsx).</summary>
    public void ExcelExport() => MethodAsync();

    /// <summary>Triggers after TreeGrid data is exported to an Excel file.</summary>
    public Event<ExcelExportCompleteArgs> ExcelExportComplete => Event<ExcelExportCompleteArgs>();

    /// <summary>Triggers before each header cell is exported to an Excel file, allowing customization of cells.</summary>
    public Event<ExcelHeaderQueryCellInfoEventArgs> ExcelHeaderQueryCellInfo => Event<ExcelHeaderQueryCellInfoEventArgs>();

    /// <summary>Triggers before each cell is exported to an Excel file, allowing customization of cells.</summary>
    public Event<ExcelQueryCellInfoEventArgs> ExcelQueryCellInfo => Event<ExcelQueryCellInfoEventArgs>();

    /// <summary>Expands all rows in the TreeGrid, making the full hierarchy visible.</summary>
    public void ExpandAll() => Method();

    /// <summary>Expands all the records at the specified hierarchical level within the TreeGrid.</summary>
    public void ExpandAtLevel(Arg<double> level) => Method([level]);

    /// <summary>Expands the specified parent row within the TreeGrid to reveal its nested data.</summary>
    public void ExpandRow<TRow>(TypedSource<HTMLTableRowElement> row, Arg<TRow> record) => Method([(Arg<HTMLTableRowElement>)row, record]);

    /// <summary>Expands the specified parent row within the TreeGrid to reveal its nested data.</summary>
    public void ExpandRow(TypedSource<HTMLTableRowElement> row) => Method([(Arg<HTMLTableRowElement>)row]);

    /// <summary>Specifies the mapping property path for the expand status of a record in data source.</summary>
    public Property<string?> ExpandStateMapping => Property<string?>();

    /// <summary>Triggers after a TreeGrid record is expanded.</summary>
    public Event<RowExpandedEventArgs> Expanded => Event<RowExpandedEventArgs>();

    /// <summary>Triggers while a TreeGrid record is expanding.</summary>
    public Event<RowExpandingEventArgs> Expanding => Event<RowExpandingEventArgs>();

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters the TreeGrid rows based on a specified column and filter criteria.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Configures the filter settings of the TreeGrid.</summary>
    public FilterSettingsModel FilterSettings => LiveObject<FilterSettingsModel>();

    /// <summary>Specifies the number of columns that should remain visible and fixed on the left side of the TreeGrid during horizontal scrolling.</summary>
    public Property<double> FrozenColumns => Property<double>();

    /// <summary>Specifies the number of rows that should remain visible and fixed at the top of the TreeGrid during scrolling.</summary>
    public Property<double> FrozenRows => Property<double>();

    /// <summary>Collects data changes (added, edited, and deleted) that have not been saved in batch mode.</summary>
    public MethodResult<TRow?> GetBatchChanges<TRow>() => Method<TRow?>();

    /// <summary>Retrieves a cell element based on its row and column indices in the TreeGrid.</summary>
    public ElementObject GetCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex]);

    /// <summary>Retrieves the records associated with rows that have their checkboxes checked.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetCheckedRecords<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Retrieves the indices of rows that have their checkboxes checked.</summary>
    public MethodResult<IReadOnlyList<int>> GetCheckedRowIndexes() => Method<IReadOnlyList<int>>();

    /// <summary>Retrieves a column object by the column's field name.</summary>
    public Column GetColumnByField(Arg<Field> field) => ReturnedObject<Column>([field]);

    /// <summary>Fetches a column object using the column's unique identifier (UID).</summary>
    public Column GetColumnByUid(Arg<string> uid) => ReturnedObject<Column>([uid]);

    /// <summary>Retrieves the names of all column fields in the TreeGrid.</summary>
    public MethodResult<IReadOnlyList<string>> GetColumnFieldNames() => Method<IReadOnlyList<string>>();

    /// <summary>Retrieves a column header element based on the field name of the column.</summary>
    public ElementObject GetColumnHeaderByField(Arg<Field> field) => ReturnedObject<ElementObject>([field]);

    /// <summary>Acquires the column header element using the column's index.</summary>
    public ElementObject GetColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Retrieves a column header element utilizing the column's UID.</summary>
    public ElementObject GetColumnHeaderByUid(Arg<string> uid) => ReturnedObject<ElementObject>([uid]);

    /// <summary>Determines the column index by the specified field name.</summary>
    public MethodResult<int> GetColumnIndexByField(Arg<Field> field) => Method<int>([field]);

    /// <summary>Determines the column index based on the unique identifier (UID).</summary>
    public MethodResult<int> GetColumnIndexByUid(Arg<string> uid) => Method<int>([uid]);

    /// <summary>Fetches a collection of columns from the TreeGrid optionally refreshing the column model.</summary>
    public LiveObjects<Column> GetColumns(Arg<bool> isRefresh) => ReturnedObjects<Column>([isRefresh]);

    /// <summary>Fetches a collection of columns from the TreeGrid optionally refreshing the column model.</summary>
    public LiveObjects<Column> GetColumns() => ReturnedObjects<Column>();

    /// <summary>Retrieves the main content area of the TreeGrid.</summary>
    public ElementObject GetContent() => ReturnedObject<ElementObject>();

    /// <summary>Retrieves the content table element of the TreeGrid.</summary>
    public ElementObject GetContentTable() => ReturnedObject<ElementObject>();

    /// <summary>Retrieves the current set of records that are visible in the TreeGrid view.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetCurrentViewRecords<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Obtains the data handling modules used by the TreeGrid.</summary>
    public void GetDataModule() => Method();

    /// <summary>Obtains all data row elements from the TreeGrid, excluding summary rows.</summary>
    public LiveObjects<ElementObject> GetDataRows() => ReturnedObjects<ElementObject>();

    /// <summary>Retrieves the footer content element of the TreeGrid, usually for styling or custom manipulation.</summary>
    public ElementObject GetFooterContent() => ReturnedObject<ElementObject>();

    /// <summary>Acquires the footer table element of the TreeGrid for layout management.</summary>
    public ElementObject GetFooterContentTable() => ReturnedObject<ElementObject>();

    /// <summary>Gets a frozen left column header by column index.</summary>
    public ElementObject GetFrozenLeftColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets a frozen right table cell by row and column index.</summary>
    public ElementObject GetFrozenRightCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex]);

    /// <summary>Gets a frozen right column header by column index.</summary>
    public ElementObject GetFrozenRightColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets all the Tree Grid's frozen right table data rows.</summary>
    public LiveObjects<ElementObject> GetFrozenRightDataRows() => ReturnedObjects<ElementObject>();

    /// <summary>Gets a frozen right tables row element by index.</summary>
    public ElementObject GetFrozenRightRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets the Tree Grid's frozen right content rows from frozen Tree Grid.</summary>
    public LiveObjects<ElementObject> GetFrozenRightRows() => ReturnedObjects<ElementObject>();

    /// <summary>Retrieves the header content element of the TreeGrid.</summary>
    public ElementObject GetHeaderContent() => ReturnedObject<ElementObject>();

    /// <summary>Retrieves the header table element of the TreeGrid.</summary>
    public ElementObject GetHeaderTable() => ReturnedObject<ElementObject>();

    /// <summary>Gets a movable table cell by row and column index.</summary>
    public ElementObject GetMovableCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex]);

    /// <summary>Gets a movable column header by column index.</summary>
    public ElementObject GetMovableColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets all the TreeGrid's movable table data rows.</summary>
    public LiveObjects<ElementObject> GetMovableDataRows() => ReturnedObjects<ElementObject>();

    /// <summary>Gets a movable tables row by index.</summary>
    public ElementObject GetMovableRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets the TreeGrid's movable content rows from frozen treegrid.</summary>
    public LiveObjects<ElementObject> GetMovableRows() => ReturnedObjects<ElementObject>();

    /// <summary>Calculates and returns the optimal page size that fits the current height of the TreeGrid's container.</summary>
    public MethodResult<double> GetPageSizeByHeight(Arg<double> containerHeight) => Method<double>([containerHeight]);

    /// <summary>Calculates and returns the optimal page size that fits the current height of the TreeGrid's container.</summary>
    public MethodResult<double> GetPageSizeByHeight(Arg<string> containerHeight) => Method<double>([containerHeight]);

    /// <summary>Calculates and returns the optimal page size that fits the current height of the TreeGrid's container.</summary>
    public MethodResult<double> GetPageSizeByHeight() => Method<double>();

    /// <summary>Obtains the pager element of the TreeGrid.</summary>
    public ElementObject GetPager() => ReturnedObject<ElementObject>();

    /// <summary>Retrieves the primary key field names used in the TreeGrid.</summary>
    public MethodResult<IReadOnlyList<string>> GetPrimaryKeyFieldNames() => Method<IReadOnlyList<string>>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Fetches a specific row element based on its index in the TreeGrid.</summary>
    public ElementObject GetRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Provides detailed information about a row based on a specified target element.</summary>
    public MethodResult<FusionTreeGridRowInfo<TRow>> GetRowInfo<TRow>(TypedSource<ElementObject> target) => Method<FusionTreeGridRowInfo<TRow>>([(Arg<ElementObject>)target]);

    /// <summary>Provides detailed information about a row based on a specified target element.</summary>
    public MethodResult<FusionTreeGridRowInfo<TRow>> GetRowInfo<TRow>(TypedSource<EventTarget> target) => Method<FusionTreeGridRowInfo<TRow>>([(Arg<EventTarget>)target]);

    /// <summary>Retrieves all the TreeGrid row elements.</summary>
    public LiveObjects<HTMLTableRowElement> GetRows() => ReturnedObjects<HTMLTableRowElement>();

    /// <summary>Retrieves the data records corresponding to the currently selected rows.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetSelectedRecords<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Retrieves the indexes of the selected cells within the selected rows.</summary>
    public MethodResult<IReadOnlyList<FusionTreeGridSelectedCell>> GetSelectedRowCellIndexes() => Method<IReadOnlyList<FusionTreeGridSelectedCell>>();

    /// <summary>Retrieves the indexes of the currently selected rows in the TreeGrid.</summary>
    public MethodResult<IReadOnlyList<int>> GetSelectedRowIndexes() => Method<IReadOnlyList<int>>();

    /// <summary>Retrieves the currently selected rows.</summary>
    public LiveObjects<ElementObject> GetSelectedRows() => ReturnedObjects<ElementObject>();

    /// <summary>Finds the unique identifier (UID) for a column based on its field name.</summary>
    public MethodResult<string> GetUidByColumnField(Arg<Field> field) => Method<string>([field]);

    /// <summary>Retrieves all the columns that are currently set to be visible within the TreeGrid.</summary>
    public LiveObjects<Column> GetVisibleColumns() => ReturnedObjects<Column>();

    /// <summary>Retrieves currently visible records according to the TreeGrid's visual state.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetVisibleRecords<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Navigates to a specified page number within the TreeGrid pagination.</summary>
    public void GoToPage(Arg<int> pageNo) => Method([pageNo]);

    /// <summary>Defines how TreeGrid content lines are displayed, determining the visibility of vertical and horizontal lines.</summary>
    public Property<FusionTreeGridGridLine> GridLines => Property<FusionTreeGridGridLine>();

    /// <summary>Specifies whether record is parent or not for the remote data binding.</summary>
    public Property<string?> HasChildMapping => Property<string?>();

    /// <summary>Triggered for accessing header information.</summary>
    public Event<HeaderCellInfoEventArgs> HeaderCellInfo => Event<HeaderCellInfoEventArgs>();

    /// <summary>Defines the scrollable height of the TreeGrid content.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the scrollable height of the TreeGrid content.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Hides one or more columns based on the specified column names.</summary>
    public void HideColumns(Arg<Field> keys, Arg<string> hideBy) => Method([keys, hideBy]);

    /// <summary>Hides one or more columns based on the specified column names.</summary>
    public void HideColumns(Arg<Field> keys) => Method([keys]);

    /// <summary>Hides a manually shown loading spinner overlay from the TreeGrid.</summary>
    public void HideSpinner() => Method();

    /// <summary>Specifies the name of the field in the dataSource, which contains the id of that row.</summary>
    public Property<string?> IdMapping => Property<string?>();

    /// <summary>Indents a specified record, promoting it to one level deeper in the hierarchy.</summary>
    public void Indent<TRow>(Arg<TRow> record) => Method([record]);

    /// <summary>Indents a specified record, promoting it to one level deeper in the hierarchy.</summary>
    public void Indent() => Method();

    /// <summary>Configures settings for infinite scrolling.</summary>
    public InfiniteScrollSettingsModel InfiniteScrollSettings => LiveObject<InfiniteScrollSettingsModel>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Determines whether a row can be selected.</summary>
    public Callback<IsRowSelectableEventArgs, bool> IsRowSelectable => Callback<IsRowSelectableEventArgs, bool>();

    /// <summary>The keyboardModule is used to manipulate keyboard interactions in TreeGrid.</summary>
    public KeyboardEvents KeyboardModule => LiveObject<KeyboardEvents>();

    /// <summary>When enabled, only parent records would be rendered during the initial render and child records will be loaded only when expanding a parent record.</summary>
    public Property<bool> LoadChildOnDemand => Property<bool>();

    /// <summary>Configures the loading indicator of the Tree Grid.</summary>
    public LoadingIndicatorModel LoadingIndicator => LiveObject<LoadingIndicatorModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Displays the column chooser at a specified screen position.</summary>
    public void OpenColumnChooser(Arg<double> x, Arg<double> y) => Method([x, y]);

    /// <summary>Displays the column chooser at a specified screen position.</summary>
    public void OpenColumnChooser(Arg<double> x) => Method([x]);

    /// <summary>Displays the column chooser at a specified screen position.</summary>
    public void OpenColumnChooser() => Method();

    /// <summary>Outdents a specified record, moving it one level up in the hierarchy.</summary>
    public void Outdent<TRow>(Arg<TRow> record) => Method([record]);

    /// <summary>Outdents a specified record, moving it one level up in the hierarchy.</summary>
    public void Outdent() => Method();

    /// <summary>Configures the pager in the TreeGrid.</summary>
    public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>();

    /// <summary>It used to render pager template.</summary>
    public WriteOnly<string> PagerTemplate => WriteOnly<string>();

    /// <summary>It used to render pager template. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<PagerTemplateArgs, string> PagerTemplateCallback => Callback<PagerTemplateArgs, string>(name: "pagerTemplate");

    /// <summary>Specifies the name of the field in the dataSource, which contains the parent’s id {% codeBlock src='treegrid/parentIdMapping/index.md' %}{% endcodeBlock %}.</summary>
    public Property<string?> ParentIdMapping => Property<string?>();

    /// <summary>Pastes data into the selected cells from the clipboard.</summary>
    public void Paste(Arg<string> data, Arg<int> rowIndex, Arg<int> colIndex) => Method([data, rowIndex, colIndex]);

    /// <summary>Triggers before exporting aggregate cell to PDF document.</summary>
    public Event<AggregateQueryCellInfoEventArgs> PdfAggregateQueryCellInfo => Event<AggregateQueryCellInfoEventArgs>();

    /// <summary>Exports the TreeGrid data to a PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionTreeGridPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([pdfExportProperties, isMultipleExport]);

    /// <summary>Exports the TreeGrid data to a PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionTreeGridTreeGridPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([pdfExportProperties, isMultipleExport]);

    /// <summary>Exports the TreeGrid data to a PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionTreeGridPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([pdfExportProperties]);

    /// <summary>Exports the TreeGrid data to a PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionTreeGridTreeGridPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([pdfExportProperties]);

    /// <summary>Exports the TreeGrid data to a PDF document.</summary>
    public void PdfExport() => MethodAsync();

    /// <summary>Triggers after TreeGrid data is exported to a PDF document.</summary>
    public Event<PdfExportCompleteArgs> PdfExportComplete => Event<PdfExportCompleteArgs>();

    /// <summary>Triggers before each header cell is exported to a PDF document, allowing customization of cells.</summary>
    public Event<PdfHeaderQueryCellInfoEventArgs> PdfHeaderQueryCellInfo => Event<PdfHeaderQueryCellInfoEventArgs>();

    /// <summary>Triggers before each cell is exported to a PDF document, allowing customization of cells.</summary>
    public Event<PdfQueryCellInfoEventArgs> PdfQueryCellInfo => Event<PdfQueryCellInfoEventArgs>();

    /// <summary>Prints all the pages of the TreeGrid and hides the pager by default.</summary>
    public void Print() => Method();

    /// <summary>Triggers after the print action has been completed.</summary>
    public Event<PrintEventArgs> PrintComplete => Event<PrintEventArgs>();

    /// <summary>Defines the options for printing the TreeGrid.</summary>
    public Property<FusionTreeGridExportType> PrintMode => Property<FusionTreeGridExportType>();

    /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/api/data/query) that will be executed along with data processing.</summary>
    public QueryObject Query => LiveObject<QueryObject>(nullable: true);

    /// <summary>Triggered every time a request is made to access cell information, element, or data.</summary>
    public Event<QueryCellInfoEventArgs> QueryCellInfo => Event<QueryCellInfoEventArgs>();

    /// <summary>Triggers when a record is double-clicked.</summary>
    public Event<RecordDoubleClickEventArgs> RecordDoubleClick => Event<RecordDoubleClickEventArgs>();

    /// <summary>Refreshes the visual appearance and data of the TreeGrid, updating header and content.</summary>
    public void Refresh() => Method();

    /// <summary>Updates and refreshes the TreeGrid's column definitions and layout.</summary>
    public void RefreshColumns(Arg<bool> refreshUI) => Method([refreshUI]);

    /// <summary>Updates and refreshes the TreeGrid's column definitions and layout.</summary>
    public void RefreshColumns() => Method();

    /// <summary>Refreshes the header section of the TreeGrid to reflect any structural or data changes.</summary>
    public void RefreshHeader() => Method();

    /// <summary>Initiates a complete refresh of the TreeGrid's column and layout.</summary>
    public void RefreshLayout() => Method();

    /// <summary>Reorders TreeGrid columns by specifying their field names.</summary>
    public void ReorderColumns(Arg<Field> fromFName, Arg<Field> toFName) => Method([fromFName, toFName]);

    /// <summary>Reorders rows in the TreeGrid based on specified source indexes and a target position.</summary>
    public void ReorderRows(Arg<IReadOnlyList<int>> fromIndexes, Arg<int> toIndex, Arg<string> position) => Method([fromIndexes, toIndex, position]);

    /// <summary>Triggers when column resizing starts.</summary>
    public Event<ResizeArgs> ResizeStart => Event<ResizeArgs>();

    /// <summary>Triggers when column resizing ends.</summary>
    public Event<ResizeArgs> ResizeStop => Event<ResizeArgs>();

    /// <summary>Triggers during column resizing.</summary>
    public Event<ResizeArgs> Resizing => Event<ResizeArgs>();

    /// <summary>Triggered every time a request is made to access row information, element, or data.</summary>
    public Event<RowDataBoundEventArgs> RowDataBound => Event<RowDataBoundEventArgs>();

    /// <summary>Triggers when a selected row is deselected.</summary>
    public Event<RowDeselectEventArgs> RowDeselected => Event<RowDeselectEventArgs>();

    /// <summary>Triggers before the selected row is deselected.</summary>
    public Event<RowDeselectEventArgs> RowDeselecting => Event<RowDeselectEventArgs>();

    /// <summary>Triggers continuously while row elements are being dragged.</summary>
    public Event<RowDragEventArgs> RowDrag => Event<RowDragEventArgs>();

    /// <summary>Triggers when row element dragging starts.</summary>
    public Event<RowDragEventArgs> RowDragStart => Event<RowDragEventArgs>();

    /// <summary>Triggers just before the row element dragging begins.</summary>
    public Event<RowDragEventArgs> RowDragStartHelper => Event<RowDragEventArgs>();

    /// <summary>Triggers when a row element is dropped onto the target row.</summary>
    public Event<RowDragEventArgs> RowDrop => Event<RowDragEventArgs>();

    /// <summary>Configures the row drop settings of the TreeGrid.</summary>
    public RowDropSettingsModel RowDropSettings => LiveObject<RowDropSettingsModel>();

    /// <summary>Defines the height of TreeGrid rows.</summary>
    public Property<double?> RowHeight => Property<double?>();

    /// <summary>Triggers after a row is selected.</summary>
    public Event<RowSelectEventArgs> RowSelected => Event<RowSelectEventArgs>();

    /// <summary>Triggers before row selection occurs.</summary>
    public Event<RowSelectingEventArgs> RowSelecting => Event<RowSelectingEventArgs>();

    /// <summary>The row template that renders customized rows from the given template.</summary>
    public WriteOnly<string> RowTemplate => WriteOnly<string>();

    /// <summary>The row template that renders customized rows from the given template. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<RowTemplateArgs, string> RowTemplateCallback => Callback<RowTemplateArgs, string>(name: "rowTemplate");

    /// <summary>Saves the current cell value changes without committing to the data source.</summary>
    public void SaveCell() => Method();

    /// <summary>Searches for TreeGrid records using a specified search string.</summary>
    public void Search(Arg<string> searchString) => Method([searchString]);

    /// <summary>Configures the search settings of the TreeGrid.</summary>
    public SearchSettingsModel SearchSettings => LiveObject<SearchSettingsModel>();

    /// <summary>Selects a cell by its index position in the TreeGrid.</summary>
    public void SelectCell(Arg<FusionTreeGridIndex> cellIndex, Arg<bool> isToggle) => Method([cellIndex, isToggle]);

    /// <summary>Selects a cell by its index position in the TreeGrid.</summary>
    public void SelectCell(Arg<FusionTreeGridIndex> cellIndex) => Method([cellIndex]);

    /// <summary>Selects rows in the TreeGrid using row indices, checking their associated checkboxes.</summary>
    public void SelectCheckboxes(Arg<IReadOnlyList<double>> indexes) => Method([indexes]);

    /// <summary>Selects a row in the TreeGrid by its index.</summary>
    public void SelectRow(Arg<int> index, Arg<bool> isToggle) => Method([index, isToggle]);

    /// <summary>Selects a row in the TreeGrid by its index.</summary>
    public void SelectRow(Arg<int> index) => Method([index]);

    /// <summary>Selects multiple rows in the TreeGrid given an array of row indexes.</summary>
    public void SelectRows(Arg<IReadOnlyList<int>> rowIndexes) => Method([rowIndexes]);

    /// <summary>Specifies the index of the row to be selected upon initial rendering.</summary>
    public Property<int> SelectedRowIndex => Property<int>();

    /// <summary>Configures the selection behavior.</summary>
    public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>();

    /// <summary>Sends a POST request to export the TreeGrid to a CSV file on the server side.</summary>
    public void ServerCsvExport(Arg<string> url) => Method([url]);

    /// <summary>Sends a POST request to export the TreeGrid to an Excel file on the server side.</summary>
    public void ServerExcelExport(Arg<string> url) => Method([url]);

    /// <summary>Sends a POST request to export the TreeGrid to a PDF document on the server side.</summary>
    public void ServerPdfExport(Arg<string> url) => Method([url]);

    /// <summary>Updates the value of a specific cell using its primary key for identification.</summary>
    public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<DateTime> value) => Method([key, field, value]);

    /// <summary>Updates the value of a specific cell using its primary key for identification.</summary>
    public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<bool> value) => Method([key, field, value]);

    /// <summary>Updates the value of a specific cell using its primary key for identification.</summary>
    public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<double> value) => Method([key, field, value]);

    /// <summary>Updates the value of a specific cell using its primary key for identification.</summary>
    public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<string> value) => Method([key, field, value]);

    /// <summary>Updates the value of a specific cell using its primary key for identification.</summary>
    public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<DateTime> value) => Method([key, field, value]);

    /// <summary>Updates the value of a specific cell using its primary key for identification.</summary>
    public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<bool> value) => Method([key, field, value]);

    /// <summary>Updates the value of a specific cell using its primary key for identification.</summary>
    public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<double> value) => Method([key, field, value]);

    /// <summary>Updates the value of a specific cell using its primary key for identification.</summary>
    public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<string> value) => Method([key, field, value]);

    /// <summary>Updates the data for a specific row identified by its primary key and refreshes the display.</summary>
    public void SetRowData(Arg<double> key, Arg<FusionTreeGridTreeData> rowData) => Method([key, rowData]);

    /// <summary>Updates the data for a specific row identified by its primary key and refreshes the display.</summary>
    public void SetRowData(Arg<string> key, Arg<FusionTreeGridTreeData> rowData) => Method([key, rowData]);

    /// <summary>Updates the data for a specific row identified by its primary key and refreshes the display.</summary>
    public void SetRowData(Arg<double> key) => Method([key]);

    /// <summary>Updates the data for a specific row identified by its primary key and refreshes the display.</summary>
    public void SetRowData(Arg<string> key) => Method([key]);

    /// <summary>If showColumnChooser is set to true, it allows you to dynamically show or hide columns.</summary>
    public Property<bool> ShowColumnChooser => Property<bool>();

    /// <summary>If showColumnMenu set to true, then it will enable the column menu options in each columns.</summary>
    public Property<bool> ShowColumnMenu => Property<bool>();

    /// <summary>Shows one or more columns based on the specified column names.</summary>
    public void ShowColumns(Arg<Field> keys, Arg<string> showBy) => Method([keys, showBy]);

    /// <summary>Shows one or more columns based on the specified column names.</summary>
    public void ShowColumns(Arg<Field> keys) => Method([keys]);

    /// <summary>Displays a loading spinner overlay across the TreeGrid for any data action or long-running process.</summary>
    public void ShowSpinner() => Method();

    /// <summary>Sorts a column with the specified options.</summary>
    public void SortByColumn(Arg<Field> columnName, Arg<FusionTreeGridSortDirection> direction, Arg<bool> isMultiSort) => Method([columnName, direction, isMultiSort]);

    /// <summary>Sorts a column with the specified options.</summary>
    public void SortByColumn(Arg<Field> columnName, Arg<FusionTreeGridSortDirection> direction) => Method([columnName, direction]);

    /// <summary>Configures the sort settings of the TreeGrid.</summary>
    public SortSettingsModel SortSettings => LiveObject<SortSettingsModel>();

    /// <summary>Initiates editing for a specific row using its HTML element.</summary>
    public void StartEdit(TypedSource<HTMLTableRowElement?> row) => Method([(Arg<HTMLTableRowElement?>)row]);

    /// <summary>Initiates editing for a specific row using its HTML element.</summary>
    public void StartEdit() => Method();

    /// <summary>Configures the text wrap in the TreeGrid.</summary>
    public TextWrapSettingsModel TextWrapSettings => LiveObject<TextWrapSettingsModel>();

    /// <summary>Triggers when a toolbar item is clicked.</summary>
    public Event<ClickEventArgs> ToolbarClick => Event<ClickEventArgs>();

    /// <summary>Specifies the index of the column that needs to have the expander button.</summary>
    public Property<int> TreeColumnIndex => Property<int>();

    /// <summary>Updates the value of a specific cell directly, bypassing the edit mode.</summary>
    public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<DateTime> value) => Method([rowIndex, field, value]);

    /// <summary>Updates the value of a specific cell directly, bypassing the edit mode.</summary>
    public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<bool> value) => Method([rowIndex, field, value]);

    /// <summary>Updates the value of a specific cell directly, bypassing the edit mode.</summary>
    public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<double> value) => Method([rowIndex, field, value]);

    /// <summary>Updates the value of a specific cell directly, bypassing the edit mode.</summary>
    public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<string> value) => Method([rowIndex, field, value]);

    /// <summary>Updates the external message displayed within the pager component.</summary>
    public void UpdateExternalMessage(Arg<string> message) => Method([message]);

    /// <summary>Updates a specific row with given values directly, skipping the edit state.</summary>
    public void UpdateRow<TRow>(Arg<int> index, Arg<TRow> data) => Method([index, data]);

    /// <summary>Defines the TreeGrid width.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the TreeGrid width.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>What EJ2 passes or holds as TreeGrid.actionBegin.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.actionBegin")]
    public sealed class ActionBeginEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets columnName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets form, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Form => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets fromIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets isScroll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsScroll => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets pageSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageSize => Property<int>(optional: true);

        /// <summary>Gets previousData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> PreviousData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets previousPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PreviousPage => Property<double>(optional: true);

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Gets selectedRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SelectedRow => Property<double>(optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true, nullable: true);

        /// <summary>Gets toColumnUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ToColumnUid => Property<string>(optional: true);

        /// <summary>Gets toIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ToIndex => Property<int>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.actionComplete.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.actionComplete")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets columnName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsData Data => LiveObject<ActionCompleteEventArgsData>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets form, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Form => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets fromIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets isScroll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsScroll => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Gets selectedRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SelectedRow => Property<double>(optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true, nullable: true);

        /// <summary>Gets toColumnUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ToColumnUid => Property<string>(optional: true);

        /// <summary>Gets toIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ToIndex => Property<int>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as FailureEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "FailureEventArgs")]
    public sealed class FailureEventArgs : JsObject
    {
    }

    /// <summary>Interface for a class AggregateRow.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "AggregateRowModel")]
    public sealed class AggregateRowModel : JsObject
    {
        /// <summary>Configures the collection of aggregate columns.</summary>
        public LiveObjects<AggregateColumnModel> Columns => LiveObjects<AggregateColumnModel>(optional: true);

        /// <summary>Determines whether to display child summaries for each parent row.</summary>
        public Property<bool> ShowChildSummary => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BatchAddArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BatchAddArgs")]
    public sealed class BatchAddArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Cell => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the column index.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Defines the column object.</summary>
        public ColumnObject ColumnObject => LiveObject<ColumnObject>(optional: true);

        /// <summary>Gets defaultData, which EJ2 passes here at run time (seen by the probe).</summary>
        public BatchAddArgsDefaultData DefaultData => LiveObject<BatchAddArgsDefaultData>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the row element.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as BatchCancelArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BatchCancelArgs")]
    public sealed class BatchCancelArgs : JsObject
    {
        /// <summary>Defines the request type.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BatchDeleteArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BatchDeleteArgs")]
    public sealed class BatchDeleteArgs : JsObject
    {
        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforeBatchAddArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeBatchAddArgs")]
    public sealed class BeforeBatchAddArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets defaultData, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeBatchAddArgsDefaultData DefaultData => LiveObject<BeforeBatchAddArgsDefaultData>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforeBatchDeleteArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeBatchDeleteArgs")]
    public sealed class BeforeBatchDeleteArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the row element.</summary>
        public LiveObjects<ElementObject> RowElements => LiveObjects<ElementObject>(name: "row", optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforeBatchSaveArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeBatchSaveArgs")]
    public sealed class BeforeBatchSaveArgs : JsObject
    {
        /// <summary>Gets batchChanges, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeBatchSaveArgsBatchChanges BatchChanges => LiveObject<BeforeBatchSaveArgsBatchChanges>(optional: true);

        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforeCopyEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCopyEventArgs")]
    public sealed class BeforeCopyEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the grid copied data.</summary>
        public Property<string> Data => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforeDataBoundArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeDataBoundArgs")]
    public sealed class BeforeDataBoundArgs : JsObject
    {
        /// <summary>Gets actionArgs, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeDataBoundArgsActionArgs ActionArgs => LiveObject<BeforeDataBoundArgsActionArgs>(optional: true);

        /// <summary>Gets aggregates, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeDataBoundArgsAggregates Aggregates => LiveObject<BeforeDataBoundArgsAggregates>(optional: true);

        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the data count.</summary>
        public Property<int> Count => Property<int>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the query for data.</summary>
        public QueryObject Query => LiveObject<QueryObject>(optional: true, nullable: true);

        /// <summary>Defines the request type.</summary>
        public Property<string> Request => Property<string>(optional: true);

        /// <summary>Defines the selected records.</summary>
        public VirtualInfo VirtualSelectRecords => LiveObject<VirtualInfo>(optional: true);

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.beforeExcelExport.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.beforeExcelExport")]
    public sealed class BeforeExcelExportEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets isCsv, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCsv => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforePasteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforePasteEventArgs")]
    public sealed class BeforePasteEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the grid pasted data.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Data => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's rowIndex.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.beforePdfExport.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.beforePdfExport")]
    public sealed class BeforePdfExportEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PrintEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PrintEventArgs")]
    public sealed class PrintEventArgs : JsObject
    {
        /// <summary>Cancel the print action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the Grid element.</summary>
        public ElementObject Element => LiveObject<ElementObject>(optional: true);

        /// <summary>Hierarchy Grid print mode.</summary>
        public Property<FusionTreeGridHierarchyGridPrintMode> HierarchyPrintMode => Property<FusionTreeGridHierarchyGridPrintMode>(optional: true);

        /// <summary>Defines the current action.</summary>
        public Property<FusionTreeGridAction> RequestType => Property<FusionTreeGridAction>(optional: true);

        /// <summary>Defines the type of event.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the Grid element.</summary>
        public ReadOnly<ElementObject?> ElementSource => ReadOnly<ElementObject?>(name: "element", optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeginEditArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeginEditArgs")]
    public sealed class BeginEditArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the primary key value.</summary>
        public Property<IReadOnlyList<string>> PrimaryKeyValue => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the current edited row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the edited data.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the edited row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeginEditArgsForeignKeyData ForeignKeyData => LiveObject<BeginEditArgsForeignKeyData>();

        /// <summary>Gets isScroll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsScroll => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Defines the current edited row.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CellDeselectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellDeselectEventArgs")]
    public sealed class CellDeselectEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the indexes of the current selected/deselected cells.</summary>
        public LiveObjects<ISelectedCell> CellIndexes => LiveObjects<ISelectedCell>(optional: true);

        /// <summary>Defines the currently selected/deselected cells.</summary>
        public LiveObjects<ElementObject> Cells => LiveObjects<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as CellEditArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellEditArgs")]
    public sealed class CellEditArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the cell object.</summary>
        public ElementObject Cell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the Column Object.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Defines the column name.</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Defines the column object.</summary>
        public ColumnObject ColumnObject => LiveObject<ColumnObject>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellEditArgsForeignKeyData ForeignKeyData => LiveObject<CellEditArgsForeignKeyData>(optional: true);

        /// <summary>Defines isForeignKey option value.</summary>
        public Property<bool> IsForeignKey => Property<bool>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the current row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellEditArgsRowData RowData => LiveObject<CellEditArgsRowData>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets validationRules, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellEditArgsValidationRules ValidationRules => LiveObject<CellEditArgsValidationRules>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the cell object.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Defines the current row.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CellSaveArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellSaveArgs")]
    public sealed class CellSaveArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the cell object.</summary>
        public ElementObject Cell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the Column Object.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Defines the column name.</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Defines the column object.</summary>
        public ColumnObject ColumnObject => LiveObject<ColumnObject>(optional: true);

        /// <summary>Defines isForeignKey option value.</summary>
        public Property<bool> IsForeignKey => Property<bool>(optional: true);

        /// <summary>Defines the previous value of the cell.</summary>
        public Property<string> PreviousValue => Property<string>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSaveArgsRowData RowData => LiveObject<CellSaveArgsRowData>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the cell object.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CellSelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellSelectEventArgs")]
    public sealed class CellSelectEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the index of the current selected cell.</summary>
        public IIndex CellIndex => LiveObject<IIndex>(optional: true);

        /// <summary>Defines the indexes of the current selected/deselected cells.</summary>
        public LiveObjects<ISelectedCell> CellIndexes => LiveObjects<ISelectedCell>(optional: true);

        /// <summary>Defines the currently selected/deselected cells.</summary>
        public LiveObjects<ElementObject> Cells => LiveObjects<ElementObject>(optional: true);

        /// <summary>Defines the element.</summary>
        public ElementObject CurrentCell => LiveObject<ElementObject>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectEventArgsData Data => LiveObject<CellSelectEventArgsData>(optional: true);

        /// <summary>Defines the previously selected cell element.</summary>
        public ElementObject PreviousRowCell => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Gets previousRowCellIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectEventArgsPreviousRowCellIndex PreviousRowCellIndex => LiveObject<CellSelectEventArgsPreviousRowCellIndex>(optional: true, nullable: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectEventArgsForeignKeyData ForeignKeyData => LiveObject<CellSelectEventArgsForeignKeyData>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the element.</summary>
        public ReadOnly<ElementObject> CurrentCellSource => ReadOnly<ElementObject>(name: "currentCell");

        /// <summary>Defines the previously selected cell element.</summary>
        public ReadOnly<ElementObject?> PreviousRowCellSource => ReadOnly<ElementObject?>(name: "previousRowCell", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CellSelectingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellSelectingEventArgs")]
    public sealed class CellSelectingEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the index of the current selected cell.</summary>
        public IIndex CellIndex => LiveObject<IIndex>(optional: true);

        /// <summary>Defines the indexes of the current selected/deselected cells.</summary>
        public LiveObjects<ISelectedCell> CellIndexes => LiveObjects<ISelectedCell>(optional: true);

        /// <summary>Defines the currently selected/deselected cells.</summary>
        public LiveObjects<ElementObject> Cells => LiveObjects<ElementObject>(optional: true);

        /// <summary>Defines the element.</summary>
        public ElementObject CurrentCell => LiveObject<ElementObject>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectingEventArgsData Data => LiveObject<CellSelectingEventArgsData>(optional: true);

        /// <summary>Defines whether the CTRL key is pressed or not.</summary>
        public Property<bool> IsCtrlPressed => Property<bool>(optional: true);

        /// <summary>Defines whether the SHIFT key is pressed or not.</summary>
        public Property<bool> IsShiftPressed => Property<bool>(optional: true);

        /// <summary>Defines the previously selected cell element.</summary>
        public ElementObject PreviousRowCell => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Gets previousRowCellIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectingEventArgsPreviousRowCellIndex PreviousRowCellIndex => LiveObject<CellSelectingEventArgsPreviousRowCellIndex>(optional: true, nullable: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectingEventArgsForeignKeyData ForeignKeyData => LiveObject<CellSelectingEventArgsForeignKeyData>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the element.</summary>
        public ReadOnly<ElementObject> CurrentCellSource => ReadOnly<ElementObject>(name: "currentCell");

        /// <summary>Defines the previously selected cell element.</summary>
        public ReadOnly<ElementObject?> PreviousRowCellSource => ReadOnly<ElementObject?>(name: "previousRowCell", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CheckBoxChangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CheckBoxChangeEventArgs")]
    public sealed class CheckBoxChangeEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the checked state.</summary>
        public Property<bool> Checked => Property<bool>(optional: true);

        /// <summary>Defines the selected row indexes.</summary>
        public Property<IReadOnlyList<int>> SelectedRowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>();

        /// <summary>Gets rowElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement RowElement => LiveObject<HTMLElement>();

        /// <summary>Defines the target element for selection.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>The HTMLTableRowElement interface provides special properties and methods (beyond the HTMLElement interface it also has available to it by inheritance) for manipulating the layout and presentation of rows in an HTML table.</summary>
    [Mirrors("lib.dom", "HTMLTableRowElement")]
    public sealed class HTMLTableRowElement : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/blur).</summary>
        public void Blur() => Method();

        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The HTMLElement.click() method simulates a mouse click on an element.</summary>
        public void Click() => Method();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus).</summary>
        public void Focus() => Method();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The innerText property of the HTMLElement interface represents the rendered text content of a node and its descendants.</summary>
        public Property<string> InnerText => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The offsetHeight read-only property of the HTMLElement interface returns the height of an element, including vertical padding and borders, as an integer.</summary>
        public ReadOnly<double> OffsetHeight => ReadOnly<double>();

        /// <summary>The offsetLeft read-only property of the HTMLElement interface returns the number of pixels that the upper left corner of the current element is offset to the left within the HTMLElement.offsetParent node.</summary>
        public ReadOnly<double> OffsetLeft => ReadOnly<double>();

        /// <summary>The offsetTop read-only property of the HTMLElement interface returns the distance from the outer border of the current element (including its margin) to the top padding edge of the offsetParent, the closest positioned ancestor element.</summary>
        public ReadOnly<double> OffsetTop => ReadOnly<double>();

        /// <summary>The offsetWidth read-only property of the HTMLElement interface returns the layout width of an element as an integer.</summary>
        public ReadOnly<double> OffsetWidth => ReadOnly<double>();

        /// <summary>The scrollHeight read-only property of the Element interface is a measurement of the height of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollHeight => ReadOnly<double>();

        /// <summary>The scrollLeft property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its left edge.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>The scrollTop property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its top edge.</summary>
        public Property<double> ScrollTop => Property<double>();

        /// <summary>The scrollWidth read-only property of the Element interface is a measurement of the width of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollWidth => ReadOnly<double>();

        /// <summary>The tagName read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent).</summary>
        public Property<string> TextContent => Property<string>();

        /// <summary>The HTMLElement.title property represents the title of the element: the text usually displayed in a 'tooltip' popup when the mouse is over the node.</summary>
        public Property<string> Title => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RowCollapsedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "RowCollapsedEventArgs")]
    public sealed class RowCollapsedEventArgs : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the parent row element.</summary>
        public HTMLTableRowElement Row => LiveObject<HTMLTableRowElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the parent row element.</summary>
        public ReadOnly<HTMLTableRowElement?> RowSource => ReadOnly<HTMLTableRowElement?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowCollapsingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "RowCollapsingEventArgs")]
    public sealed class RowCollapsingEventArgs : JsObject
    {
        /// <summary>Cancel the row collapsing action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Provides an option to CollapseAll the nested parent rows of the current row.</summary>
        public Property<bool> CollapseAll => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the parent row element.</summary>
        public HTMLTableRowElement Row => LiveObject<HTMLTableRowElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the parent row element.</summary>
        public ReadOnly<HTMLTableRowElement?> RowSource => ReadOnly<HTMLTableRowElement?>(name: "row", optional: true);
    }

    /// <summary>Interface for a class ColumnChooserSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "ColumnChooserSettingsModel")]
    public sealed class ColumnChooserSettingsModel : JsObject
    {
        /// <summary>Enables or disables the search option in the column chooser.</summary>
        public Property<bool> EnableSearching => Property<bool>(optional: true);

        /// <summary>Defines the custom footer elements for the column chooser footer template.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the custom header elements for the column chooser header template.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>If ignoreAccent set to true, then ignores the diacritic characters or accents while searching in column chooser dialog.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>Defines the search operator for column chooser.</summary>
        public Property<string> Operator => Property<string>(optional: true);

        /// <summary>Renders a custom component to replace or extend the default column chooser UI.</summary>
        public WriteOnly<string> RenderCustomColumnChooser => WriteOnly<string>(optional: true);

        /// <summary>Defines the custom content elements for the column chooser content template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ColumnDragEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnDragEventArgs")]
    public sealed class ColumnDragEventArgs : JsObject
    {
        /// <summary>Defines the column object that is dragged.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Defines the type of the element dragged.</summary>
        public Property<string> DraggableType => Property<string>(optional: true);

        /// <summary>Defines the target element from which the drag starts.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the target element from which the drag starts.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>Interface for before item render/select event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs")]
    public sealed class MenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Mirrors EJ2's item.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsColumn Column => LiveObject<MenuEventArgsColumn>();

        /// <summary>Gets rowInfo, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsRowInfo RowInfo => LiveObject<MenuEventArgsRowInfo>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ColumnMenuOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnMenuOpenEventArgs")]
    public sealed class ColumnMenuOpenEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's column.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Mirrors EJ2's isFocused.</summary>
        public Property<bool> IsFocused => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's items.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Mirrors EJ2's left.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>(nullable: true);

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionTreeGridMenuOpenType> ShowSubMenuOn => Property<FusionTreeGridMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for before open/close event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "BeforeOpenCloseMenuEventArgs")]
    public sealed class BeforeOpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Mirrors EJ2's isFocused.</summary>
        public Property<bool> IsFocused => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's items.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Mirrors EJ2's left.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>(nullable: true);

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionTreeGridMenuOpenType> ShowSubMenuOn => Property<FusionTreeGridMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenCloseMenuEventArgsColumn Column => LiveObject<BeforeOpenCloseMenuEventArgsColumn>();

        /// <summary>Gets rowInfo, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenCloseMenuEventArgsRowInfo RowInfo => LiveObject<BeforeOpenCloseMenuEventArgsRowInfo>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.dataBound.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.dataBound")]
    public sealed class DataBoundEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Internal dataoperations for tree grid.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "DataManipulation")]
    public sealed class DataManipulation : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DataSourceChangedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataSourceChangedEventArgs")]
    public sealed class DataSourceChangedEventArgs : JsObject
    {
        /// <summary>Defines the current action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Defines the selected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the selected row data.</summary>
        public Property<IReadOnlyList<TRow>> DataRows<TRow>() => Property<IReadOnlyList<TRow>>(name: "data", optional: true);

        /// <summary>Defines the index value.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Defines the primary column field.</summary>
        public Property<string> Key => Property<string>(optional: true);

        /// <summary>Defines the primary column field.</summary>
        public WriteOnly<IReadOnlyList<string>> KeyList => WriteOnly<IReadOnlyList<string>>(name: "key", optional: true);

        /// <summary>Defines the query.</summary>
        public QueryObject Query => LiveObject<QueryObject>(optional: true);

        /// <summary>Defines the current action type.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Defines the state of the performed action.</summary>
        public DataStateChangeEventArgsObject State => LiveObject<DataStateChangeEventArgsObject>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public DataSourceChangedEventArgsForeignKeyData ForeignKeyData => LiveObject<DataSourceChangedEventArgsForeignKeyData>();

        /// <summary>Gets form, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Form => LiveObject<HTMLElement>();

        /// <summary>Gets isScroll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsScroll => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets previousData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> PreviousData<TRow>() => Property<TRow>();

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>();

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>();

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Gets selectedRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> SelectedRow => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DataStateChangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "DataStateChangeEventArgs")]
    public sealed class DataStateChangeEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public DataStateChangeEventArgsAction Action => LiveObject<DataStateChangeEventArgsAction>(optional: true);

        /// <summary>Cancel the row expanding action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the child records for the respective parent row.</summary>
        public LiveObjects<ITreeData> ChildData => LiveObjects<ITreeData>(optional: true, nullable: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the grouped field names.</summary>
        public Property<IReadOnlyList<string>> Group => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>defines the lazy load group.</summary>
        public Property<bool> IsLazyLoad => Property<bool>(optional: true);

        /// <summary>defines the lazy load group expand action.</summary>
        public Property<bool> OnDemandGroupInfo => Property<bool>(optional: true);

        /// <summary>Defines the expand or collapse request for the parent record.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>If count is set true, then the remote service needs to return records and count.</summary>
        public Property<bool> RequiresCounts => Property<bool>(optional: true);

        /// <summary>Defines the parent row element.</summary>
        public HTMLTableRowElement Row => LiveObject<HTMLTableRowElement>(optional: true, nullable: true);

        /// <summary>Defines the search criteria.</summary>
        public LiveObjects<SearchSettingsModelObject> Search => LiveObjects<SearchSettingsModelObject>(optional: true);

        /// <summary>Defines the selected field names.</summary>
        public Property<IReadOnlyList<string>> Select => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the skip count in datasource record.</summary>
        public Property<int> Skip => Property<int>(optional: true);

        /// <summary>Defines the sorted field and direction.</summary>
        public LiveObjects<Sorts> Sorted => LiveObjects<Sorts>(optional: true);

        /// <summary>Defines the remote table name.</summary>
        public Property<string> Table => Property<string>(optional: true);

        /// <summary>Defines the page size.</summary>
        public Property<int> Take => Property<int>(optional: true);

        /// <summary>Defines the filter criteria.</summary>
        public LiveObjects<Predicate> Where => LiveObjects<Predicate>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the parent row element.</summary>
        public ReadOnly<HTMLTableRowElement?> RowSource => ReadOnly<HTMLTableRowElement?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as DetailDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailDataBoundEventArgs")]
    public sealed class DetailDataBoundEventArgs : JsObject
    {
        /// <summary>Defines the selected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the details row element.</summary>
        public ElementObject DetailElement => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the details row element.</summary>
        public ReadOnly<ElementObject?> DetailElementSource => ReadOnly<ElementObject?>(name: "detailElement", optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.detailTemplate.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.detailTemplate")]
    public sealed class DetailTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public DetailTemplateArgsParentItem ParentItem => LiveObject<DetailTemplateArgsParentItem>();

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public DetailTemplateArgsTaskData TaskData => LiveObject<DetailTemplateArgsTaskData>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>TreeGrid Edit Module The Edit module is used to handle editing actions.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "Edit")]
    public sealed class Edit : JsObject
    {
        /// <summary>If the data,index and position given, Adds the record to treegrid rows otherwise it will create edit form.</summary>
        public void AddRecord<TRow>(Arg<TRow> data, Arg<int> index, Arg<FusionTreeGridRowPosition> position) => Method([data, index, position]);

        /// <summary>If the data,index and position given, Adds the record to treegrid rows otherwise it will create edit form.</summary>
        public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<int> index, Arg<FusionTreeGridRowPosition> position) => Method([data, index, position]);

        /// <summary>If the data,index and position given, Adds the record to treegrid rows otherwise it will create edit form.</summary>
        public void AddRecord<TRow>(Arg<TRow> data, Arg<int> index) => Method([data, index]);

        /// <summary>If the data,index and position given, Adds the record to treegrid rows otherwise it will create edit form.</summary>
        public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<int> index) => Method([data, index]);

        /// <summary>If the data,index and position given, Adds the record to treegrid rows otherwise it will create edit form.</summary>
        public void AddRecord<TRow>(Arg<TRow> data) => Method([data]);

        /// <summary>If the data,index and position given, Adds the record to treegrid rows otherwise it will create edit form.</summary>
        public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

        /// <summary>If the data,index and position given, Adds the record to treegrid rows otherwise it will create edit form.</summary>
        public void AddRecord() => Method();

        /// <summary>If the row index and field is given, edits the particular cell in a row.</summary>
        public void EditCell(Arg<int> rowIndex, Arg<Field> field) => Method([rowIndex, field]);

        /// <summary>If the row index and field is given, edits the particular cell in a row.</summary>
        public void EditCell(Arg<int> rowIndex) => Method([rowIndex]);

        /// <summary>If the row index and field is given, edits the particular cell in a row.</summary>
        public void EditCell() => Method();

        /// <summary>Checks the status of validation at the time of editing.</summary>
        public MethodResult<bool> EditFormValidate() => Method<bool>();

        /// <summary>Mirrors EJ2's isAddedMultipleRowsByMethod.</summary>
        public Property<bool> IsAddedMultipleRowsByMethod => Property<bool>();
    }

    /// <summary>Interface for a class EditSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "EditSettingsModel")]
    public sealed class EditSettingsModel : JsObject
    {
        /// <summary>Enables the ability to add new records to the TreeGrid when set to true.</summary>
        public Property<bool> AllowAdding => Property<bool>(optional: true);

        /// <summary>Allows removal of records from the TreeGrid when set to true.</summary>
        public Property<bool> AllowDeleting => Property<bool>(optional: true);

        /// <summary>If set to false, prevents editing on a row double-click, allowing edits through other triggers only.</summary>
        public Property<bool> AllowEditOnDblClick => Property<bool>(optional: true);

        /// <summary>Permits updating values in existing records if set to true.</summary>
        public Property<bool> AllowEditing => Property<bool>(optional: true);

        /// <summary>Enables continued editing in subsequent rows when navigating with keyboard shortcuts if set to true.</summary>
        public Property<bool> AllowNextRowEdit => Property<bool>(optional: true);

        /// <summary>Specifies the parameters for customizing the edit dialog, allowing the configuration of elements and behavior.</summary>
        public IDialogUI Dialog => LiveObject<IDialogUI>(optional: true);

        /// <summary>Specifies the editing mode for the TreeGrid.</summary>
        public Property<FusionTreeGridEditMode> Mode => Property<FusionTreeGridEditMode>(optional: true);

        /// <summary>Determines the position where new rows are added within the TreeGrid.</summary>
        public Property<FusionTreeGridRowPosition> NewRowPosition => Property<FusionTreeGridRowPosition>(optional: true);

        /// <summary>Controls the display of a confirmation dialog when batch changes are either applied or discarded.</summary>
        public Property<bool> ShowConfirmDialog => Property<bool>(optional: true);

        /// <summary>If set to true, a confirmation dialog appears before record deletion, allowing users to confirm or cancel the operation.</summary>
        public Property<bool> ShowDeleteConfirmDialog => Property<bool>(optional: true);

        /// <summary>Provides a template for custom editing elements within the dialog, supporting both HTML strings and functions.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>The HTMLElement interface represents any HTML element.</summary>
    [Mirrors("lib.dom", "HTMLElement")]
    public sealed class HTMLElement : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/blur).</summary>
        public void Blur() => Method();

        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The HTMLElement.click() method simulates a mouse click on an element.</summary>
        public void Click() => Method();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus).</summary>
        public void Focus() => Method();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The innerText property of the HTMLElement interface represents the rendered text content of a node and its descendants.</summary>
        public Property<string> InnerText => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The offsetHeight read-only property of the HTMLElement interface returns the height of an element, including vertical padding and borders, as an integer.</summary>
        public ReadOnly<double> OffsetHeight => ReadOnly<double>();

        /// <summary>The offsetLeft read-only property of the HTMLElement interface returns the number of pixels that the upper left corner of the current element is offset to the left within the HTMLElement.offsetParent node.</summary>
        public ReadOnly<double> OffsetLeft => ReadOnly<double>();

        /// <summary>The offsetTop read-only property of the HTMLElement interface returns the distance from the outer border of the current element (including its margin) to the top padding edge of the offsetParent, the closest positioned ancestor element.</summary>
        public ReadOnly<double> OffsetTop => ReadOnly<double>();

        /// <summary>The offsetWidth read-only property of the HTMLElement interface returns the layout width of an element as an integer.</summary>
        public ReadOnly<double> OffsetWidth => ReadOnly<double>();

        /// <summary>The scrollHeight read-only property of the Element interface is a measurement of the height of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollHeight => ReadOnly<double>();

        /// <summary>The scrollLeft property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its left edge.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>The scrollTop property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its top edge.</summary>
        public Property<double> ScrollTop => Property<double>();

        /// <summary>The scrollWidth read-only property of the Element interface is a measurement of the width of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollWidth => ReadOnly<double>();

        /// <summary>The tagName read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent).</summary>
        public Property<string> TextContent => Property<string>();

        /// <summary>The HTMLElement.title property represents the title of the element: the text usually displayed in a 'tooltip' popup when the mouse is over the node.</summary>
        public Property<string> Title => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.emptyRecordTemplate.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.emptyRecordTemplate")]
    public sealed class EmptyRecordTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs")]
    public sealed class AggregateQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsCell Cell => LiveObject<AggregateQueryCellInfoEventArgsCell>(optional: true);

        /// <summary>Defines the data of the current cell.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsRow Row => LiveObject<AggregateQueryCellInfoEventArgsRow>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsStyle Style => LiveObject<AggregateQueryCellInfoEventArgsStyle>(optional: true);

        /// <summary>Defines the type of the cell.</summary>
        public Property<FusionTreeGridAggregateTemplateType> Type => Property<FusionTreeGridAggregateTemplateType>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs")]
    public sealed class ExcelExportCompleteArgs : JsObject
    {
        /// <summary>Gets gridInstance, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstance GridInstance => LiveObject<ExcelExportCompleteArgsGridInstance>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ExcelHeaderQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelHeaderQueryCellInfoEventArgs")]
    public sealed class ExcelHeaderQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelHeaderQueryCellInfoEventArgsCell Cell => LiveObject<ExcelHeaderQueryCellInfoEventArgsCell>(optional: true);

        /// <summary>Gets gridCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelHeaderQueryCellInfoEventArgsGridCell GridCell => LiveObject<ExcelHeaderQueryCellInfoEventArgsGridCell>(optional: true);

        /// <summary>Defines the hyperlink.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the image details.</summary>
        public Image Image => LiveObject<Image>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public ExcelStyle Style => LiveObject<ExcelStyle>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ExcelQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelQueryCellInfoEventArgs")]
    public sealed class ExcelQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelQueryCellInfoEventArgsCell Cell => LiveObject<ExcelQueryCellInfoEventArgsCell>(optional: true);

        /// <summary>Defines the number of columns to be spanned.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Defines the column of the current cell.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>();

        /// <summary>Defines the row data associated with this cell.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the hyperlink.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the image details.</summary>
        public Image Image => LiveObject<Image>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public ExcelStyle Style => LiveObject<ExcelStyle>(optional: true, nullable: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<DateTime> ValueDate => WriteOnly<DateTime>(name: "value", optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value", optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RowExpandedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "RowExpandedEventArgs")]
    public sealed class RowExpandedEventArgs : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the parent row element.</summary>
        public HTMLTableRowElement Row => LiveObject<HTMLTableRowElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the parent row element.</summary>
        public ReadOnly<HTMLTableRowElement?> RowSource => ReadOnly<HTMLTableRowElement?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowExpandingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "RowExpandingEventArgs")]
    public sealed class RowExpandingEventArgs : JsObject
    {
        /// <summary>Cancel the row expanding action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Provides an option to ExpandAll the nested parent rows of the current row.</summary>
        public Property<bool> ExpandAll => Property<bool>(optional: true);

        /// <summary>Defines the parent row element.</summary>
        public HTMLTableRowElement Row => LiveObject<HTMLTableRowElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the parent row element.</summary>
        public ReadOnly<HTMLTableRowElement?> RowSource => ReadOnly<HTMLTableRowElement?>(name: "row", optional: true);
    }

    /// <summary>Interface for a class FilterSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "FilterSettingsModel")]
    public sealed class FilterSettingsModel : JsObject
    {
        /// <summary>Specifies the initial filter configuration for TreeGrid columns or retrieves the current filter state.</summary>
        public LiveObjects<PredicateModel> Columns => LiveObjects<PredicateModel>(optional: true);

        /// <summary>Specifies how the hierarchy should be maintained during filtering: Parent: Displays the filtered records along with their parent records.</summary>
        public Property<FusionTreeGridCopyHierarchyType> HierarchyMode => Property<FusionTreeGridCopyHierarchyType>(optional: true);

        /// <summary>If set to true, filtering ignores accent characters, making diacritic characters identical to their unaccented versions.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>Determines the delay in milliseconds before filtering is triggered in Immediate mode.</summary>
        public Property<double> ImmediateModeDelay => Property<double>(optional: true);

        /// <summary>Determines the mode of the filter bar operation.</summary>
        public Property<FusionTreeGridFilterBarMode> Mode => Property<FusionTreeGridFilterBarMode>(optional: true);

        /// <summary>Allows customization of the default operators offered in the filter menu by defining custom operators for string, number, date, and boolean types.</summary>
        public ICustomOptr Operators => LiveObject<ICustomOptr>(optional: true, nullable: true);

        /// <summary>Shows or hides the status message related to filtering actions on the pager.</summary>
        public Property<bool> ShowFilterBarStatus => Property<bool>(optional: true);

        /// <summary>Sets the filtering interface type.</summary>
        public Property<FusionTreeGridFilterType> Type => Property<FusionTreeGridFilterType>(optional: true);
    }

    /// <summary>Element is the most general base class from which all element objects (i.e., objects that represent elements) in a Document inherit.</summary>
    [Mirrors("lib.dom", "Element")]
    public sealed class ElementObject : JsObject
    {
        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The scrollHeight read-only property of the Element interface is a measurement of the height of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollHeight => ReadOnly<double>();

        /// <summary>The scrollLeft property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its left edge.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>The scrollTop property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its top edge.</summary>
        public Property<double> ScrollTop => Property<double>();

        /// <summary>The scrollWidth read-only property of the Element interface is a measurement of the width of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollWidth => ReadOnly<double>();

        /// <summary>The tagName read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent).</summary>
        public Property<string> TextContent => Property<string>();
    }

    /// <summary>Represents the "Column" model class for TreeGrid, defining essential properties and functionalities of a column.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "Column")]
    public sealed class Column : JsObject
    {
        /// <summary>Allows or disallows editing of the column.</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>Disables filtering for the column if set to false.</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>Disables column reordering if set to false.</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>Disables resizing for the column if set to false.</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>Disables sorting for the column if set to false.</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>Sets how cell content should overflow: Clip - Truncates overflow content.</summary>
        public Property<FusionTreeGridClipMode> ClipMode => Property<FusionTreeGridClipMode>();

        /// <summary>Options for displaying command buttons in each column cell.</summary>
        public LiveObjects<CommandModel> Commands => LiveObjects<CommandModel>(nullable: true);

        /// <summary>Default value to use when adding a new record to the TreeGrid.</summary>
        public Property<string?> DefaultValue => Property<string?>();

        /// <summary>When set to true, encodes HTML content in headers and cells to prevent HTML injection.</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Displays column values as checkboxes if set to true, instead of Boolean values.</summary>
        public Property<bool> DisplayAsCheckBox => Property<bool>();

        /// <summary>Template for the cell editor of this column, either as a string or an HTML element ID.</summary>
        public WriteOnly<string> EditTemplate => WriteOnly<string>();

        /// <summary>Defines the editor type for the column.</summary>
        public Property<string> EditType => Property<string>();

        /// <summary>Allows treegrid to perform column spanning on the specified column.</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Allows treegrid to perform row spanning on the specified column.</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Maps the column to a specific field name in the data source.</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Filter template/UI for the column, either as a string or an HTML element ID.</summary>
        public WriteOnly<string> FilterTemplate => WriteOnly<string>();

        /// <summary>Dictates the column freeze position.</summary>
        public Property<FusionTreeGridFreeze?> Freeze => Property<FusionTreeGridFreeze?>();

        /// <summary>Template for a customized header element, either as a string or an HTML element ID.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

        /// <summary>Specifies the text displayed in the column header.</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Text alignment specifically for the column header.</summary>
        public Property<FusionTreeGridPdfHAlign?> HeaderTextAlign => Property<FusionTreeGridPdfHAlign?>();

        /// <summary>Adjusts column visibility based on [Media Queries](http://cssmediaqueries.com/what-are-css-media-queries.html).</summary>
        public Property<string> HideAtMedia => Property<string>();

        /// <summary>Freezes the column if set to true.</summary>
        public Property<bool> IsFrozen => Property<bool>();

        /// <summary>Marks the column as an identity column if set to true.</summary>
        public Property<bool> IsIdentity => Property<bool>();

        /// <summary>Designates this column as a primary key if set to true.</summary>
        public Property<bool> IsPrimaryKey => Property<bool>();

        /// <summary>Locks the column to its position, preventing reordering, if set to true.</summary>
        public Property<bool> LockColumn => Property<bool>();

        /// <summary>Maximum width of the column in pixels or percentage, preventing resizing beyond this value.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth");

        /// <summary>Maximum width of the column in pixels or percentage, preventing resizing beyond this value.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>();

        /// <summary>Minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth");

        /// <summary>Minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>();

        /// <summary>When set to true, checkboxes are displayed within the column.</summary>
        public Property<bool> ShowCheckbox => Property<bool>();

        /// <summary>Disables column menu for the column if set to false.</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Excludes the column from the column chooser if set to false.</summary>
        public Property<bool> ShowInColumnChooser => Property<bool>(optional: true);

        /// <summary>Custom element rendering in each column cell.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Alignment for the text in both header and content cells.</summary>
        public Property<FusionTreeGridPdfHAlign> TextAlign => Property<FusionTreeGridPdfHAlign>();

        /// <summary>Specifies the data type of the column.</summary>
        public Property<string?> Type => Property<string?>();

        /// <summary>Unique identifier for the column, used to reference the column object.</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>Determines column visibility.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Specifies the column width in pixels or percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the column width in pixels or percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as HeaderCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "HeaderCellInfoEventArgs")]
    public sealed class HeaderCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the cell element.</summary>
        public ElementObject Node => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the cell element.</summary>
        public ReadOnly<ElementObject?> NodeSource => ReadOnly<ElementObject?>(name: "node", optional: true);
    }

    /// <summary>Interface for a class InfiniteScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "InfiniteScrollSettingsModel")]
    public sealed class InfiniteScrollSettingsModel : JsObject
    {
        /// <summary>If enableCache is set to true, the Tree Grid will cache the loaded data for reuse in future requests, improving performance.</summary>
        public Property<bool> EnableCache => Property<bool>(optional: true);

        /// <summary>Specifies the number of data blocks to render initially when the Tree Grid loads, if caching is enabled.</summary>
        public Property<double> InitialBlocks => Property<double>(optional: true);

        /// <summary>Specifies the number of data blocks to maintain in the Tree Grid's cache when enableCache is true.</summary>
        public Property<double> MaxBlocks => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.isRowSelectable.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.isRowSelectable")]
    public sealed class IsRowSelectableEventArgs : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>(optional: true);

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Name => Property<string?>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public IsRowSelectableEventArgsParentItem ParentItem => LiveObject<IsRowSelectableEventArgsParentItem>(optional: true);

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>(optional: true);

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public IsRowSelectableEventArgsTaskData TaskData => LiveObject<IsRowSelectableEventArgsTaskData>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>KeyboardEvents class enables you to bind key action desired key combinations for ex., Ctrl+A, Delete, Alt+Space etc.</summary>
    [Mirrors("@syncfusion/ej2-base", "KeyboardEvents")]
    public sealed class KeyboardEvents : JsObject
    {
        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Bind property changes immediately to components.</summary>
        public void DataBind() => Method();

        /// <summary>Unwire bound events and destroy the instance.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies on which event keyboardEvents class should listen for key press.</summary>
        public Property<string> EventName => Property<string>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Specifies key combination and it respective action name.</summary>
        public Property<IReadOnlyDictionary<string, string>?> KeyConfigs => Property<IReadOnlyDictionary<string, string>?>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();
    }

    /// <summary>Interface for a class LoadingIndicator.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "LoadingIndicatorModel")]
    public sealed class LoadingIndicatorModel : JsObject
    {
        /// <summary>Specifies the type of loading indicator to be displayed.</summary>
        public Property<FusionTreeGridIndicatorType> IndicatorType => Property<FusionTreeGridIndicatorType>(optional: true);
    }

    /// <summary>Interface for a class PageSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "PageSettingsModel")]
    public sealed class PageSettingsModel : JsObject
    {
        /// <summary>Sets the current page number in the TreeGrid, defining which page of data is initially displayed to users.</summary>
        public Property<int> CurrentPage => Property<int>(optional: true);

        /// <summary>When set to true, appends the current page information as a query string to the remote service URL during page navigation within the TreeGrid.</summary>
        public Property<bool> EnableQueryString => Property<bool>(optional: true);

        /// <summary>Determines the number of page numbers displayed in the TreeGrid pager container.</summary>
        public Property<int> PageCount => Property<int>(optional: true);

        /// <summary>Specifies the number of records to display per page in the TreeGrid.</summary>
        public Property<int> PageSize => Property<int>(optional: true);

        /// <summary>Specifies the mode for counting records on a page, determining whether all records are counted or only zeroth level parent records.</summary>
        public Property<FusionTreeGridPageSizeMode> PageSizeMode => Property<FusionTreeGridPageSizeMode>(optional: true);

        /// <summary>Provides a custom template for rendering pager elements in the TreeGrid, offering enhanced flexibility and control over the pager's appearance and functionality.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.pagerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.pagerTemplate")]
    public sealed class PagerTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>();

        /// <summary>Gets pageCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageCount => Property<int>();

        /// <summary>Gets pageSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageSize => Property<int>();

        /// <summary>Gets totalPages, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double?> TotalPages => Property<double?>();

        /// <summary>Gets totalRecordsCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int?> TotalRecordsCount => Property<int?>();
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs")]
    public sealed class PdfExportCompleteArgs : JsObject
    {
        /// <summary>Gets gridInstance, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstance GridInstance => LiveObject<PdfExportCompleteArgsGridInstance>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PdfHeaderQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeaderQueryCellInfoEventArgs")]
    public sealed class PdfHeaderQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfHeaderQueryCellInfoEventArgsCell Cell => LiveObject<PdfHeaderQueryCellInfoEventArgsCell>(optional: true);

        /// <summary>Gets gridCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfHeaderQueryCellInfoEventArgsGridCell GridCell => LiveObject<PdfHeaderQueryCellInfoEventArgsGridCell>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public PdfStyle Style => LiveObject<PdfStyle>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PdfQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfQueryCellInfoEventArgs")]
    public sealed class PdfQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the current PDF cell.</summary>
        public PdfGridCell Cell => LiveObject<PdfGridCell>(optional: true);

        /// <summary>Defines the no.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Defines the column of the current cell.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Defines the data of the cell.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public PdfStyle Style => LiveObject<PdfStyle>(optional: true, nullable: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Query class is used to build query which is used by the DataManager to communicate with datasource.</summary>
    [Mirrors("@syncfusion/ej2-data", "Query")]
    public sealed class QueryObject : JsObject
    {
        /// <summary>Adds additional parameter which will be sent along with the request which will be generated while DataManager execute.</summary>
        public MethodResult<QueryObject> AddParams(Arg<string> key, Arg<string?> value) => Method<QueryObject>([key, value]);

        /// <summary>Aggregate the data with given type and field name.</summary>
        public MethodResult<QueryObject> Aggregate(Arg<string> type, Arg<Field> field) => Method<QueryObject>([type, field]);

        /// <summary>Creates deep copy of the Query object.</summary>
        public QueryObject Clone() => ReturnedObject<QueryObject>();

        /// <summary>Expands the related table.</summary>
        public MethodResult<QueryObject> Expand(Arg<string> tables) => Method<QueryObject>([tables]);

        /// <summary>Sets the foreign key which is used to get data from the related table.</summary>
        public MethodResult<QueryObject> ForeignKey(Arg<string> key) => Method<QueryObject>([key]);

        /// <summary>Specifies the name of table to retrieve data in query execution.</summary>
        public MethodResult<QueryObject> From(Arg<string> tableName) => Method<QueryObject>([tableName]);

        /// <summary>Groups data with the given field name.</summary>
        public MethodResult<QueryObject> Group(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Gets data based on the given page index and size.</summary>
        public MethodResult<QueryObject> Page(Arg<int> pageIndex, Arg<int> pageSize) => Method<QueryObject>([pageIndex, pageSize]);

        /// <summary>Gets data based on the given start and end index.</summary>
        public MethodResult<QueryObject> Range(Arg<double> start, Arg<double> end) => Method<QueryObject>([start, end]);

        /// <summary>It is used to get total number of records in the DataManager execution result.</summary>
        public MethodResult<QueryObject> RequiresCount() => Method<QueryObject>();

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Selects specified columns from the data source.</summary>
        public MethodResult<QueryObject> Select(Arg<Field> fieldNames) => Method<QueryObject>([fieldNames]);

        /// <summary>Sets the primary key.</summary>
        public MethodResult<QueryObject> SetKey(Arg<Field> field) => Method<QueryObject>([field]);

        /// <summary>Skips data with given number of records count from the top of the data source.</summary>
        public MethodResult<QueryObject> Skip(Arg<double> nos) => Method<QueryObject>([nos]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<QueryObject>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName, Arg<string> comparer) => Method<QueryObject>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Sorts data in descending order.</summary>
        public MethodResult<QueryObject> SortByDesc(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction, Arg<string> foreignKeyValue) => Method<QueryObject>([fieldName, comparer, isFromGroup, direction, foreignKeyValue]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction) => Method<QueryObject>([fieldName, comparer, isFromGroup, direction]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<QueryObject>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer) => Method<QueryObject>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Gets data from the top of the data source based on given number of records count.</summary>
        public MethodResult<QueryObject> Take(Arg<double> nos) => Method<QueryObject>([nos]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator) => Method<QueryObject>([fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName) => Method<QueryObject>([(Arg<Predicate>)fieldName]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);
    }

    /// <summary>What EJ2 passes or holds as QueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "QueryCellInfoEventArgs")]
    public sealed class QueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the cell element.</summary>
        public ElementObject Cell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the no.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Defines the column object associated with this cell.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Defines the row data associated with this cell.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ForeignKeyData => Property<bool>(optional: true);

        /// <summary>Defines the current action.</summary>
        public ReadOnly<string?> RequestType => ReadOnly<string?>(optional: true);

        /// <summary>Defines the no.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the cell element.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RecordDoubleClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RecordDoubleClickEventArgs")]
    public sealed class RecordDoubleClickEventArgs : JsObject
    {
        /// <summary>Defines the cell element.</summary>
        public ElementObject Cell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the cell index.</summary>
        public Property<int> CellIndex => Property<int>(optional: true);

        /// <summary>Defines the column object.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Specifies mouse or touch event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public RecordDoubleClickEventArgsRowData RowData => LiveObject<RecordDoubleClickEventArgsRowData>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the target element.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the cell element.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Defines the row element.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);

        /// <summary>Defines the target element.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as ResizeArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ResizeArgs")]
    public sealed class ResizeArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the resizing column details.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RowDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDataBoundEventArgs")]
    public sealed class RowDataBoundEventArgs : JsObject
    {
        /// <summary>Defines the current row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines whether the row should be select or not.</summary>
        public Property<bool> IsSelectable => Property<bool>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the row height.</summary>
        public ReadOnly<double?> RowHeight => ReadOnly<double?>(optional: true);

        /// <summary>Gets isPrinting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPrinting => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the row element.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowDeselectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDeselectEventArgs")]
    public sealed class RowDeselectEventArgs : JsObject
    {
        /// <summary>Defines the current selected/deselected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the current selected/deselected row data.</summary>
        public Property<IReadOnlyList<TRow>> DataRows<TRow>() => Property<IReadOnlyList<TRow>>(name: "data", optional: true);

        /// <summary>Defines whether header checkbox is clicked or not.</summary>
        public Property<bool> IsHeaderCheckboxClicked => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public LiveObjects<ElementObject> RowElements => LiveObjects<ElementObject>(name: "row", optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for row deselect.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the selected/deselected row.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);

        /// <summary>Defines the target element for row deselect.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowDragEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDragEventArgs")]
    public sealed class RowDragEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the target element from index.</summary>
        public Property<int> DropIndex => Property<int>(optional: true);

        /// <summary>Defines the drag element from index.</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Gets originalEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public RowDragEventArgsOriginalEvent OriginalEvent => LiveObject<RowDragEventArgsOriginalEvent>(optional: true);

        /// <summary>Defines the selected row's element.</summary>
        public LiveObjects<ElementObject> Rows => LiveObjects<ElementObject>(optional: true, nullable: true);

        /// <summary>Defines the target element from which drag starts.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Gets cloneElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement CloneElement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets dragelement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Dragelement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets dropPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DropPosition => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets selectedRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public LiveObjects<HTMLElement> SelectedRow => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Defines the target element from which drag starts.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class RowDropSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDropSettingsModel")]
    public sealed class RowDropSettingsModel : JsObject
    {
        /// <summary>Defines the ID of droppable component on which row drop should occur.</summary>
        public Property<string?> TargetID => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowSelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowSelectEventArgs")]
    public sealed class RowSelectEventArgs : JsObject
    {
        /// <summary>Defines the current selected/deselected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the current selected/deselected row data.</summary>
        public Property<IReadOnlyList<TRow>> DataRows<TRow>() => Property<IReadOnlyList<TRow>>(name: "data", optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public RowSelectEventArgsForeignKeyData ForeignKeyData => LiveObject<RowSelectEventArgsForeignKeyData>(optional: true);

        /// <summary>Defines whether header checkbox is clicked or not.</summary>
        public Property<bool> IsHeaderCheckboxClicked => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the previously selected row.</summary>
        public ElementObject PreviousRow => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Defines the previously selected row index.</summary>
        public ReadOnly<int?> PreviousRowIndex => ReadOnly<int?>(optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Gets isHeaderCheckBoxClicked, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsHeaderCheckBoxClicked => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the previously selected row.</summary>
        public ReadOnly<ElementObject?> PreviousRowSource => ReadOnly<ElementObject?>(name: "previousRow", optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowSelectingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowSelectingEventArgs")]
    public sealed class RowSelectingEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current selected/deselected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the current selected/deselected row data.</summary>
        public Property<IReadOnlyList<TRow>> DataRows<TRow>() => Property<IReadOnlyList<TRow>>(name: "data", optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public RowSelectingEventArgsForeignKeyData ForeignKeyData => LiveObject<RowSelectingEventArgsForeignKeyData>(optional: true);

        /// <summary>Defines whether CTRL key is pressed.</summary>
        public Property<bool> IsCtrlPressed => Property<bool>(optional: true);

        /// <summary>Defines whether header checkbox is clicked or not.</summary>
        public Property<bool> IsHeaderCheckboxClicked => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines whether SHIFT key is pressed.</summary>
        public Property<bool> IsShiftPressed => Property<bool>(optional: true);

        /// <summary>Defines the previously selected row.</summary>
        public ElementObject PreviousRow => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Defines the previously selected row index.</summary>
        public ReadOnly<int?> PreviousRowIndex => ReadOnly<int?>(optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the previously selected row.</summary>
        public ReadOnly<ElementObject?> PreviousRowSource => ReadOnly<ElementObject?>(name: "previousRow", optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.rowTemplate.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.rowTemplate")]
    public sealed class RowTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public RowTemplateArgsParentItem ParentItem => LiveObject<RowTemplateArgsParentItem>();

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public RowTemplateArgsTaskData TaskData => LiveObject<RowTemplateArgsTaskData>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>Interface for a class SearchSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "SearchSettingsModel")]
    public sealed class SearchSettingsModel : JsObject
    {
        /// <summary>Specifies the columns to be searched upon the initial rendering of the TreeGrid.</summary>
        public Property<IReadOnlyList<string>> Fields => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the search hierarchy modes dictating which parts of the tree should be included in search results.</summary>
        public Property<FusionTreeGridCopyHierarchyType> HierarchyMode => Property<FusionTreeGridCopyHierarchyType>(optional: true);

        /// <summary>When set to true, the search operation ignores case sensitivity, including diacritic characters or accents while filtering.</summary>
        public Property<bool> IgnoreCase => Property<bool>(optional: true);

        /// <summary>A keyword used for searching within the TreeGrid content.</summary>
        public Property<string> Key => Property<string>(optional: true);

        /// <summary>Defines the operator to search records.</summary>
        public Property<string> Operator => Property<string>(optional: true);
    }

    /// <summary>Interface for a class SelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "SelectionSettingsModel")]
    public sealed class SelectionSettingsModel : JsObject
    {
        /// <summary>Determines the mode for cell selection, available options are flow and box.</summary>
        public Property<FusionTreeGridCellSelectionMode> CellSelectionMode => Property<FusionTreeGridCellSelectionMode>(optional: true);

        /// <summary>Specifies the mode for checkbox selection: Default: Allows selection of multiple rows by clicking on each row individually.</summary>
        public Property<FusionTreeGridCheckboxSelectionType> CheckboxMode => Property<FusionTreeGridCheckboxSelectionType>(optional: true);

        /// <summary>If set to true, TreeGrid selection is allowed only through checkboxes.</summary>
        public Property<bool> CheckboxOnly => Property<bool>(optional: true);

        /// <summary>Enables toggling of the selected row.</summary>
        public Property<bool> EnableToggle => Property<bool>(optional: true);

        /// <summary>Specifies the selection mode for the TreeGrid, which supports row, cell, and both (row and cell) selection modes.</summary>
        public Property<FusionTreeGridSelectionMode> Mode => Property<FusionTreeGridSelectionMode>(optional: true);

        /// <summary>When set to true, the TreeGrid selection persists even during various grid operations such as sorting or paging.</summary>
        public Property<bool> PersistSelection => Property<bool>(optional: true);

        /// <summary>Defines the selection type, specifying whether single or multiple selections are allowed.</summary>
        public Property<FusionTreeGridSelectionType> Type => Property<FusionTreeGridSelectionType>(optional: true);
    }

    /// <summary>Interface for a class SortSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "SortSettingsModel")]
    public sealed class SortSettingsModel : JsObject
    {
        /// <summary>If set to false, the user cannot reset the TreeGrid to an unsorted state by clicking on the sorted column header.</summary>
        public Property<bool> AllowUnsort => Property<bool>(optional: true);

        /// <summary>Specifies the columns to be sorted at initial rendering of the TreeGrid.</summary>
        public LiveObjects<SortDescriptorModel> Columns => LiveObjects<SortDescriptorModel>(optional: true);
    }

    /// <summary>Interface for a class TextWrapSettings.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TextWrapSettingsModel")]
    public sealed class TextWrapSettingsModel : JsObject
    {
        /// <summary>Defines the wrapMode of the TreeGrid, controlling how text wrapping is applied to header and content.</summary>
        public Property<FusionTreeGridWrapMode> WrapMode => Property<FusionTreeGridWrapMode>(optional: true);
    }

    /// <summary>An interface that holds options to control the toolbar clicked action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ClickEventArgs")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current Toolbar Item Object.</summary>
        public ItemModel Item => LiveObject<ItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current Event arguments.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.actionComplete.data.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.actionComplete.data")]
    public sealed class ActionCompleteEventArgsData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double?> Age => Property<double?>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>(optional: true);

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double?> Id => Property<double?>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Name => Property<string?>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsDataParentItem ParentItem => LiveObject<ActionCompleteEventArgsDataParentItem>(optional: true);

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>(optional: true);

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsDataTaskData TaskData => LiveObject<ActionCompleteEventArgsDataTaskData>(optional: true);

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>(optional: true);
    }

    /// <summary>Interface for a class AggregateColumn.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "AggregateColumnModel")]
    public sealed class AggregateColumnModel : JsObject
    {
        /// <summary>Specifies the column name to display the aggregate value.</summary>
        public Property<string?> ColumnName => Property<string?>(optional: true);

        /// <summary>Specifies the column name on which to perform the aggregation.</summary>
        public Property<string?> Field => Property<string?>(optional: true);

        /// <summary>Defines a template for the footer cell of the aggregate column.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the aggregate type(s) for a particular column.</summary>
        public Property<string?> Type => Property<string?>(optional: true);

        /// <summary>Defines the aggregate type(s) for a particular column.</summary>
        public Property<IReadOnlyList<FusionTreeGridType>?> TypeList => Property<IReadOnlyList<FusionTreeGridType>?>(name: "type", optional: true);
    }

    /// <summary>Represents Grid Column model class.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Column")]
    public sealed class ColumnObject : JsObject
    {
        /// <summary>If allowEditing set to false, then it disables editing of a particular column.</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>If allowFiltering set to false, then it disables filtering option and filter bar element of a particular column.</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>If allowGrouping set to false, then it disables grouping of a particular column.</summary>
        public Property<bool> AllowGrouping => Property<bool>();

        /// <summary>If allowReordering set to false, then it disables reorder of a particular column.</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>If allowResizing is set to false, it disables resize option of a particular column.</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>If allowSearching set to false, then it disables Searching of a particular column.</summary>
        public Property<bool> AllowSearching => Property<bool>();

        /// <summary>If allowSorting set to false, then it disables sorting option of a particular column.</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>If autoFit set to true, then the particular column content width will be adjusted based on its content in the initial rendering itself.</summary>
        public Property<bool> AutoFit => Property<bool>();

        /// <summary>Defines the cell content's overflow mode.</summary>
        public Property<FusionTreeGridClipMode> ClipMode => Property<FusionTreeGridClipMode>();

        /// <summary>commands provides an option to display command buttons in every cell.</summary>
        public LiveObjects<CommandModel> Commands => LiveObjects<CommandModel>(nullable: true);

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public WriteOnly<FusionTreeGridDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionTreeGridDataResult<TRow>>(name: "dataSource");

        /// <summary>Defines default values for the component when adding a new record to the Grid.</summary>
        public WriteOnly<DateTime> DefaultValueDate => WriteOnly<DateTime>(name: "defaultValue");

        /// <summary>Defines default values for the component when adding a new record to the Grid.</summary>
        public WriteOnly<bool> DefaultValueBoolean => WriteOnly<bool>(name: "defaultValue");

        /// <summary>Defines default values for the component when adding a new record to the Grid.</summary>
        public WriteOnly<double> DefaultValueNumber => WriteOnly<double>(name: "defaultValue");

        /// <summary>Defines default values for the component when adding a new record to the Grid.</summary>
        public WriteOnly<string> DefaultValue => WriteOnly<string>();

        /// <summary>If disableHtmlEncode is set to true, it encodes the HTML of the header and content cells.</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>If displayAsCheckBox is set to true, it displays the column value as a check box instead of Boolean value.</summary>
        public Property<bool> DisplayAsCheckBox => Property<bool>();

        /// <summary>Defines the cell edit template that used as editor for a particular column.</summary>
        public WriteOnly<string> EditTemplate => WriteOnly<string>();

        /// <summary>Defines the type of component for editable.</summary>
        public Property<string> EditType => Property<string>();

        /// <summary>Allows grid to perform column spanning on the specified column.</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>If enableGroupByFormat set to true, then it groups the particular column by formatted values.</summary>
        public Property<bool> EnableGroupByFormat => Property<bool>();

        /// <summary>Allows grid to perform row spanning on the specified column.</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Defines the field name of column which is mapped with mapping name of DataSource.</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Defines the filter template/UI that used as filter for a particular column.</summary>
        public WriteOnly<string> FilterTemplate => WriteOnly<string>();

        /// <summary>Defines the mapping column name of the foreign data source.</summary>
        public Property<string?> ForeignKeyField => Property<string?>();

        /// <summary>Defines the display column name from the foreign data source which will be obtained from comparing local and foreign data.</summary>
        public Property<string?> ForeignKeyValue => Property<string?>();

        /// <summary>defines which side the column need to freeze The available built-in freeze directions are Left - Freeze the column at left side.</summary>
        public Property<FusionTreeGridFreeze> Freeze => Property<FusionTreeGridFreeze>();

        /// <summary>Defines the header template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string?> HeaderText => Property<string?>();

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionTreeGridPdfHAlign?> HeaderTextAlign => Property<FusionTreeGridPdfHAlign?>();

        /// <summary>Column visibility can change based on [Media Queries](http://cssmediaqueries.com/what-are-css-media-queries.html).</summary>
        public Property<string> HideAtMedia => Property<string>(optional: true);

        /// <summary>Gets the unique identifier value of the column.</summary>
        public Property<int?> Index => Property<int?>();

        /// <summary>You can use this property to freeze selected columns in grid.</summary>
        public Property<bool> IsFrozen => Property<bool>();

        /// <summary>If isIdentity is set to true, then this column is considered as identity column.</summary>
        public Property<bool> IsIdentity => Property<bool>();

        /// <summary>If isPrimaryKey is set to true, considers this column as the primary key constraint.</summary>
        public Property<bool> IsPrimaryKey => Property<bool>();

        /// <summary>Defines the mapping column name of the foreign data source.</summary>
        public Property<bool> LockColumn => Property<bool>();

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth");

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>();

        /// <summary>Defines the minimum Width of the column in pixels or percentage.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth");

        /// <summary>Defines the minimum Width of the column in pixels or percentage.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>();

        /// <summary>If showColumnMenu set to false, then it disable the column menu of a particular column.</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>If showInColumnChooser set to false, then hide the particular column in column chooser.</summary>
        public Property<bool> ShowInColumnChooser => Property<bool>(optional: true);

        /// <summary>Defines the column template that renders customized element in each cell of the column.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Determines the behavior of the aria-label attribute for cells in template columns.</summary>
        public TemplateProps TemplateOptions => LiveObject<TemplateProps>();

        /// <summary>Defines the alignment of the column in both header and content cells.</summary>
        public Property<FusionTreeGridPdfHAlign> TextAlign => Property<FusionTreeGridPdfHAlign>();

        /// <summary>Defines the data type of the column.</summary>
        public Property<string?> Type => Property<string?>();

        /// <summary>Gets the unique identifier value of the column.</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>If visible is set to false, hides the particular column.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BatchAddArgs.defaultData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.BatchAddArgs.defaultData")]
    public sealed class BatchAddArgsDefaultData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeBatchAddArgs.defaultData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.BeforeBatchAddArgs.defaultData")]
    public sealed class BeforeBatchAddArgsDefaultData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeBatchSaveArgs.batchChanges.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.BeforeBatchSaveArgs.batchChanges")]
    public sealed class BeforeBatchSaveArgsBatchChanges : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeDataBoundArgs.actionArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.BeforeDataBoundArgs.actionArgs")]
    public sealed class BeforeDataBoundArgsActionArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets columnName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets fromIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets toColumnUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ToColumnUid => Property<string>(optional: true);

        /// <summary>Gets toIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ToIndex => Property<int>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeDataBoundArgs.aggregates.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.BeforeDataBoundArgs.aggregates")]
    public sealed class BeforeDataBoundArgsAggregates : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as VirtualInfo.</summary>
    [Mirrors("@syncfusion/ej2-grids", "VirtualInfo")]
    public sealed class VirtualInfo : JsObject
    {
        /// <summary>Mirrors EJ2's block.</summary>
        public Property<double> Block => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's blockIndexes.</summary>
        public Property<IReadOnlyList<int>> BlockIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Mirrors EJ2's columnBlocks.</summary>
        public Property<IReadOnlyList<double>> ColumnBlocks => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Mirrors EJ2's columnIndexes.</summary>
        public Property<IReadOnlyList<int>> ColumnIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Mirrors EJ2's currentPage.</summary>
        public Property<int> CurrentPage => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's data.</summary>
        public Property<bool> Data => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's direction.</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's endIndex.</summary>
        public Property<int> EndIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's event.</summary>
        public Property<string> EventValue => Property<string>(name: "event", optional: true);

        /// <summary>Mirrors EJ2's loadNext.</summary>
        public Property<bool> LoadNext => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's loadSelf.</summary>
        public Property<bool> LoadSelf => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's offsets.</summary>
        public Offsets Offsets => LiveObject<Offsets>(optional: true);

        /// <summary>Mirrors EJ2's page.</summary>
        public Property<int> Page => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's sentinelInfo.</summary>
        public SentinelType SentinelInfo => LiveObject<SentinelType>(optional: true);

        /// <summary>Mirrors EJ2's startIndex.</summary>
        public Property<int> StartIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeginEditArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.BeginEditArgs.foreignKeyData")]
    public sealed class BeginEditArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ISelectedCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ISelectedCell")]
    public sealed class ISelectedCell : JsObject
    {
        /// <summary>Mirrors EJ2's cellIndexes.</summary>
        public Property<IReadOnlyList<int>> CellIndexes => Property<IReadOnlyList<int>>();

        /// <summary>Mirrors EJ2's rowIndex.</summary>
        public Property<int> RowIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellEditArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellEditArgs.foreignKeyData")]
    public sealed class CellEditArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellEditArgs.rowData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellEditArgs.rowData")]
    public sealed class CellEditArgsRowData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>(optional: true);

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Name => Property<string?>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellEditArgsRowDataParentItem ParentItem => LiveObject<CellEditArgsRowDataParentItem>(optional: true);

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>(optional: true);

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellEditArgsRowDataTaskData TaskData => LiveObject<CellEditArgsRowDataTaskData>(optional: true);

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellEditArgs.validationRules.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellEditArgs.validationRules")]
    public sealed class CellEditArgsValidationRules : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSaveArgs.rowData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSaveArgs.rowData")]
    public sealed class CellSaveArgsRowData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>(optional: true);

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Name => Property<string?>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSaveArgsRowDataParentItem ParentItem => LiveObject<CellSaveArgsRowDataParentItem>(optional: true);

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>(optional: true);

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSaveArgsRowDataTaskData TaskData => LiveObject<CellSaveArgsRowDataTaskData>(optional: true);

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IIndex.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IIndex")]
    public sealed class IIndex : JsObject
    {
        /// <summary>Mirrors EJ2's cellIndex.</summary>
        public Property<int> CellIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's rowIndex.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectEventArgs.data")]
    public sealed class CellSelectEventArgsData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectEventArgsDataParentItem ParentItem => LiveObject<CellSelectEventArgsDataParentItem>();

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectEventArgsDataTaskData TaskData => LiveObject<CellSelectEventArgsDataTaskData>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectEventArgs.previousRowCellIndex.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectEventArgs.previousRowCellIndex")]
    public sealed class CellSelectEventArgsPreviousRowCellIndex : JsObject
    {
        /// <summary>Gets cellIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CellIndex => Property<int>();

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectEventArgs.foreignKeyData")]
    public sealed class CellSelectEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectingEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectingEventArgs.data")]
    public sealed class CellSelectingEventArgsData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectingEventArgsDataParentItem ParentItem => LiveObject<CellSelectingEventArgsDataParentItem>();

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectingEventArgsDataTaskData TaskData => LiveObject<CellSelectingEventArgsDataTaskData>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectingEventArgs.previousRowCellIndex.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectingEventArgs.previousRowCellIndex")]
    public sealed class CellSelectingEventArgsPreviousRowCellIndex : JsObject
    {
        /// <summary>Gets cellIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CellIndex => Property<int>();

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectingEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectingEventArgs.foreignKeyData")]
    public sealed class CellSelectingEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>Interface for a class MenuItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
    public sealed class MenuItemModel : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.MenuEventArgs.column.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.MenuEventArgs.column")]
    public sealed class MenuEventArgsColumn : JsObject
    {
        /// <summary>Gets allowEditing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>Gets allowFiltering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>Gets allowGrouping, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowGrouping => Property<bool>();

        /// <summary>Gets allowReordering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>Gets allowResizing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>Gets allowSearching, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSearching => Property<bool>();

        /// <summary>Gets allowSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>Gets autoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoFit => Property<bool>();

        /// <summary>Gets disableHtmlEncode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Gets edit, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsColumnEdit Edit => LiveObject<MenuEventArgsColumnEdit>();

        /// <summary>Gets enableColumnSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Gets enableGroupByFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableGroupByFormat => Property<bool>();

        /// <summary>Gets enableRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Gets field, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Gets filter, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsColumnFilter Filter => LiveObject<MenuEventArgsColumnFilter>();

        /// <summary>Gets foreignKeyField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ForeignKeyField => Property<string>();

        /// <summary>Gets headerText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets showColumnMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Gets showInColumnChooser, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowInColumnChooser => Property<bool>();

        /// <summary>Gets templateOptions, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsColumnTemplateOptions TemplateOptions => LiveObject<MenuEventArgsColumnTemplateOptions>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets uid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>Gets valueAccessor, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ValueAccessor() => Method();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.MenuEventArgs.rowInfo.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.MenuEventArgs.rowInfo")]
    public sealed class MenuEventArgsRowInfo : JsObject
    {
        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Cell => LiveObject<HTMLElement>();

        /// <summary>Gets cellIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CellIndex => Property<int>();

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsRowInfoColumn Column => LiveObject<MenuEventArgsRowInfoColumn>();

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>();

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsRowInfoRowData RowData => LiveObject<MenuEventArgsRowInfoRowData>();

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeOpenCloseMenuEventArgs.column.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.BeforeOpenCloseMenuEventArgs.column")]
    public sealed class BeforeOpenCloseMenuEventArgsColumn : JsObject
    {
        /// <summary>Gets allowEditing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>Gets allowFiltering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>Gets allowGrouping, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowGrouping => Property<bool>();

        /// <summary>Gets allowReordering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>Gets allowResizing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>Gets allowSearching, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSearching => Property<bool>();

        /// <summary>Gets allowSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>Gets autoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoFit => Property<bool>();

        /// <summary>Gets disableHtmlEncode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Gets edit, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenCloseMenuEventArgsColumnEdit Edit => LiveObject<BeforeOpenCloseMenuEventArgsColumnEdit>();

        /// <summary>Gets enableColumnSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Gets enableGroupByFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableGroupByFormat => Property<bool>();

        /// <summary>Gets enableRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Gets field, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Gets filter, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenCloseMenuEventArgsColumnFilter Filter => LiveObject<BeforeOpenCloseMenuEventArgsColumnFilter>();

        /// <summary>Gets foreignKeyField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ForeignKeyField => Property<string>();

        /// <summary>Gets headerText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets showColumnMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Gets showInColumnChooser, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowInColumnChooser => Property<bool>();

        /// <summary>Gets templateOptions, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenCloseMenuEventArgsColumnTemplateOptions TemplateOptions => LiveObject<BeforeOpenCloseMenuEventArgsColumnTemplateOptions>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets uid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>Gets valueAccessor, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ValueAccessor() => Method();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeOpenCloseMenuEventArgs.rowInfo.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.BeforeOpenCloseMenuEventArgs.rowInfo")]
    public sealed class BeforeOpenCloseMenuEventArgsRowInfo : JsObject
    {
        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Cell => LiveObject<HTMLElement>();

        /// <summary>Gets cellIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CellIndex => Property<int>();

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenCloseMenuEventArgsRowInfoColumn Column => LiveObject<BeforeOpenCloseMenuEventArgsRowInfoColumn>();

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>();

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeOpenCloseMenuEventArgsRowInfoRowData RowData => LiveObject<BeforeOpenCloseMenuEventArgsRowInfoRowData>();

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();
    }

    /// <summary>Custom data service event types.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataStateChangeEventArgs")]
    public sealed class DataStateChangeEventArgsObject : JsObject
    {
        /// <summary>Defines the grouped field names.</summary>
        public Property<IReadOnlyList<string>> Group => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>defines the lazy load group.</summary>
        public Property<bool> IsLazyLoad => Property<bool>(optional: true);

        /// <summary>defines the lazy load group expand action.</summary>
        public Property<bool> OnDemandGroupInfo => Property<bool>(optional: true);

        /// <summary>If count is set true, then the remote service needs to return records and count.</summary>
        public Property<bool> RequiresCounts => Property<bool>(optional: true);

        /// <summary>Defines the search criteria.</summary>
        public LiveObjects<SearchSettingsModelObject> Search => LiveObjects<SearchSettingsModelObject>(optional: true);

        /// <summary>Defines the selected field names.</summary>
        public Property<IReadOnlyList<string>> Select => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the skip count in datasource record.</summary>
        public Property<int> Skip => Property<int>(optional: true);

        /// <summary>Defines the sorted field and direction.</summary>
        public LiveObjects<Sorts> Sorted => LiveObjects<Sorts>(optional: true);

        /// <summary>Defines the remote table name.</summary>
        public Property<string> Table => Property<string>(optional: true);

        /// <summary>Defines the page size.</summary>
        public Property<int> Take => Property<int>(optional: true);

        /// <summary>Defines the filter criteria.</summary>
        public LiveObjects<Predicate> Where => LiveObjects<Predicate>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.DataSourceChangedEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.DataSourceChangedEventArgs.foreignKeyData")]
    public sealed class DataSourceChangedEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.DataStateChangeEventArgs.action.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.DataStateChangeEventArgs.action")]
    public sealed class DataStateChangeEventArgsAction : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets pageSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageSize => Property<int>();

        /// <summary>Gets previousPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PreviousPage => Property<double>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Specifies FlatData interfaces.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "ITreeData")]
    public sealed class ITreeData : JsObject
    {
        /// <summary>Specifies the checkbox state of a record.</summary>
        public Property<string> CheckboxState => Property<string>(optional: true);

        /// <summary>Specifies the childRecords of a parentData.</summary>
        public LiveObjects<ITreeData> ChildRecords => LiveObjects<ITreeData>(optional: true);

        /// <summary>Specifies whether the child records are expanded.</summary>
        public Property<bool> Expanded => Property<bool>(optional: true);

        /// <summary>Specifies the hierarchy level of filtered record.</summary>
        public Property<double> FilterLevel => Property<double>(optional: true);

        /// <summary>Specifies whether the record contains child records.</summary>
        public Property<bool> HasChildRecords => Property<bool>(optional: true);

        /// <summary>Specifies whether the record contains filtered child records.</summary>
        public Property<bool> HasFilteredChildRecords => Property<bool>(optional: true);

        /// <summary>Specifies the index of current record.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Specifies the child record collapsed state.</summary>
        public ITreeData IsCollapsedChild => LiveObject<ITreeData>(optional: true);

        /// <summary>Specifies the summary of a record.</summary>
        public Property<bool> IsSummaryRow => Property<bool>(optional: true);

        /// <summary>Specifies the hierarchy level of record.</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Specifies the parentItem of childRecords.</summary>
        public ITreeData ParentItem => LiveObject<ITreeData>(optional: true);

        /// <summary>Specifies the parent Unique ID of a record.</summary>
        public Property<string> ParentUniqueID => Property<string>(optional: true);

        /// <summary>Specifies the Primary data.</summary>
        public ITreeData PrimaryParent => LiveObject<ITreeData>(optional: true);

        /// <summary>Specifies the main data.</summary>
        public ITreeData TaskData => LiveObject<ITreeData>(optional: true);

        /// <summary>Specifies the unique ID of a record.</summary>
        public Property<string> UniqueID => Property<string>(optional: true);
    }

    /// <summary>Interface for a class SearchSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SearchSettingsModel")]
    public sealed class SearchSettingsModelObject : JsObject
    {
        /// <summary>Specifies the collection of fields included in search operation.</summary>
        public Property<IReadOnlyList<string>> Fields => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>If ignoreAccent set to true, then filter ignores the diacritic characters or accents while filtering.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>If ignoreCase is set to false, searches records that match exactly, else searches records that are case insensitive(uppercase and lowercase letters treated the same).</summary>
        public Property<bool> IgnoreCase => Property<bool>(optional: true);

        /// <summary>Specifies the key value to search Grid records at initial rendering.</summary>
        public Property<string> Key => Property<string>(optional: true);

        /// <summary>Defines the operator to search records.</summary>
        public Property<string> Operator => Property<string>(optional: true);
    }

    /// <summary>Sorting property for Custom data Service.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Sorts")]
    public sealed class Sorts : JsObject
    {
        /// <summary>Defines the direction of sorting.</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Defines the field to be sorted.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Predicate class is used to generate complex filter criteria.</summary>
    [Mirrors("@syncfusion/ej2-data", "Predicate")]
    public sealed class Predicate : JsObject
    {
        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Converts predicates to plain JavaScript.</summary>
        public MethodResult<TRow?> ToJson<TRow>() => Method<TRow?>();

        /// <summary>Validate the record based on the predicates.</summary>
        public MethodResult<bool> Validate<TRow>(Arg<TRow> record) => Method<bool>([record]);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.detailTemplate.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.detailTemplate.parentItem")]
    public sealed class DetailTemplateArgsParentItem : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>();

        /// <summary>Gets expanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Expanded => Property<bool>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> TaskData<TRow>() => Property<TRow>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.detailTemplate.taskData.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.detailTemplate.taskData")]
    public sealed class DetailTemplateArgsTaskData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as IDialogUI.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IDialogUI")]
    public sealed class IDialogUI : JsObject
    {
        /// <summary>Mirrors EJ2's params.</summary>
        public DialogModel Params => LiveObject<DialogModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.AggregateQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.AggregateQueryCellInfoEventArgs.cell")]
    public sealed class AggregateQueryCellInfoEventArgsCell : JsObject
    {
        /// <summary>Gets attributes, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsCellAttributes Attributes => LiveObject<AggregateQueryCellInfoEventArgsCellAttributes>();

        /// <summary>Gets cellType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CellType => Property<double>();

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsCellColumn Column => LiveObject<AggregateQueryCellInfoEventArgsCellColumn>();

        /// <summary>Gets isDataCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDataCell => Property<bool>();

        /// <summary>Gets isRowSpanned, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRowSpanned => Property<bool>();

        /// <summary>Gets isSpanned, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSpanned => Property<bool>();

        /// <summary>Gets isTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool?> IsTemplate => Property<bool?>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.AggregateQueryCellInfoEventArgs.row.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.AggregateQueryCellInfoEventArgs.row")]
    public sealed class AggregateQueryCellInfoEventArgsRow : JsObject
    {
        /// <summary>Gets attributes, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsRowAttributes Attributes => LiveObject<AggregateQueryCellInfoEventArgsRowAttributes>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsRowData Data => LiveObject<AggregateQueryCellInfoEventArgsRowData>();

        /// <summary>Gets isAggregateRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAggregateRow => Property<bool>();

        /// <summary>Gets uid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.AggregateQueryCellInfoEventArgs.style.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.AggregateQueryCellInfoEventArgs.style")]
    public sealed class AggregateQueryCellInfoEventArgsStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance")]
    public sealed class ExcelExportCompleteArgsGridInstance : JsObject
    {
        /// <summary>Gets adaptiveUIMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AdaptiveUIMode => Property<string>();

        /// <summary>Gets allowExcelExport, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowExcelExport => Property<bool>();

        /// <summary>Gets allowFiltering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>Gets allowGrouping, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowGrouping => Property<bool>();

        /// <summary>Gets allowKeyboard, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowKeyboard => Property<bool>();

        /// <summary>Gets allowMultiSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowMultiSorting => Property<bool>();

        /// <summary>Gets allowPaging, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowPaging => Property<bool>();

        /// <summary>Gets allowPdfExport, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowPdfExport => Property<bool>();

        /// <summary>Gets allowReordering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>Gets allowResizing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>Gets allowRowDragAndDrop, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowRowDragAndDrop => Property<bool>();

        /// <summary>Gets allowSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSelection => Property<bool>();

        /// <summary>Gets allowSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>Gets allowTextWrap, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowTextWrap => Property<bool>();

        /// <summary>Gets autoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoFit => Property<bool>();

        /// <summary>Gets clipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ClipMode => Property<string>();

        /// <summary>Gets columnChooserSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceColumnChooserSettings ColumnChooserSettings => LiveObject<ExcelExportCompleteArgsGridInstanceColumnChooserSettings>();

        /// <summary>Gets columnQueryMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnQueryMode => Property<string>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets editSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceEditSettings EditSettings => LiveObject<ExcelExportCompleteArgsGridInstanceEditSettings>();

        /// <summary>Gets enableAdaptiveUI, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableAdaptiveUI => Property<bool>();

        /// <summary>Gets enableAltRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableAltRow => Property<bool>();

        /// <summary>Gets enableAutoFill, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableAutoFill => Property<bool>();

        /// <summary>Gets enableColumnSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Gets enableColumnVirtualization, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnVirtualization => Property<bool>();

        /// <summary>Gets enableHover, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableHover => Property<bool>();

        /// <summary>Gets enableHtmlSanitizer, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Gets enableImmutableMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableImmutableMode => Property<bool>();

        /// <summary>Gets enableInfiniteScrolling, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableInfiniteScrolling => Property<bool>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets enableStickyHeader, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableStickyHeader => Property<bool>();

        /// <summary>Gets enableVirtualMaskRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableVirtualMaskRow => Property<bool>();

        /// <summary>Gets enableVirtualization, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableVirtualization => Property<bool>();

        /// <summary>Gets filterSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceFilterSettings FilterSettings => LiveObject<ExcelExportCompleteArgsGridInstanceFilterSettings>();

        /// <summary>Gets frozenColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FrozenColumns => Property<double>();

        /// <summary>Gets frozenRows, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FrozenRows => Property<double>();

        /// <summary>Gets gridLines, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GridLines => Property<string>();

        /// <summary>Gets groupSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceGroupSettings GroupSettings => LiveObject<ExcelExportCompleteArgsGridInstanceGroupSettings>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets infiniteScrollSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceInfiniteScrollSettings InfiniteScrollSettings => LiveObject<ExcelExportCompleteArgsGridInstanceInfiniteScrollSettings>();

        /// <summary>Gets loadingIndicator, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceLoadingIndicator LoadingIndicator => LiveObject<ExcelExportCompleteArgsGridInstanceLoadingIndicator>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets pageSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstancePageSettings PageSettings => LiveObject<ExcelExportCompleteArgsGridInstancePageSettings>();

        /// <summary>Gets printMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PrintMode => Property<string>();

        /// <summary>Gets query, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceQuery Query => LiveObject<ExcelExportCompleteArgsGridInstanceQuery>();

        /// <summary>Gets rowDropSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceRowDropSettings RowDropSettings => LiveObject<ExcelExportCompleteArgsGridInstanceRowDropSettings>();

        /// <summary>Gets rowRenderingMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RowRenderingMode => Property<string>();

        /// <summary>Gets searchSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceSearchSettings SearchSettings => LiveObject<ExcelExportCompleteArgsGridInstanceSearchSettings>();

        /// <summary>Gets selectedRowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> SelectedRowIndex => Property<int>();

        /// <summary>Gets selectionSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceSelectionSettings SelectionSettings => LiveObject<ExcelExportCompleteArgsGridInstanceSelectionSettings>();

        /// <summary>Gets showColumnChooser, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnChooser => Property<bool>();

        /// <summary>Gets showColumnMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Gets showHider, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceShowHider ShowHider => LiveObject<ExcelExportCompleteArgsGridInstanceShowHider>();

        /// <summary>Gets sortSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceSortSettings SortSettings => LiveObject<ExcelExportCompleteArgsGridInstanceSortSettings>();

        /// <summary>Gets textWrapSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceTextWrapSettings TextWrapSettings => LiveObject<ExcelExportCompleteArgsGridInstanceTextWrapSettings>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelHeaderQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelHeaderQueryCellInfoEventArgs.cell")]
    public sealed class ExcelHeaderQueryCellInfoEventArgsCell : JsObject
    {
        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelHeaderQueryCellInfoEventArgs.gridCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelHeaderQueryCellInfoEventArgs.gridCell")]
    public sealed class ExcelHeaderQueryCellInfoEventArgsGridCell : JsObject
    {
        /// <summary>Gets cellType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CellType => Property<double>();

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelHeaderQueryCellInfoEventArgsGridCellColumn Column => LiveObject<ExcelHeaderQueryCellInfoEventArgsGridCellColumn>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets isDataCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDataCell => Property<bool>();

        /// <summary>Gets isRowSpanned, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRowSpanned => Property<bool>();

        /// <summary>Gets isSpanned, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSpanned => Property<bool>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as Hyperlink.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Hyperlink")]
    public sealed class Hyperlink : JsObject
    {
        /// <summary>Defines the display text for hyperlink.</summary>
        public Property<string> DisplayText => Property<string>(optional: true);

        /// <summary>Defines the Url for hyperlink.</summary>
        public Property<string> Target => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Image.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Image")]
    public sealed class Image : JsObject
    {
        /// <summary>Defines the base 64 string for image.</summary>
        public Property<string> Base64 => Property<string>();

        /// <summary>Defines the height for the image.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Defines the height for the image.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as ExcelStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelStyle")]
    public sealed class ExcelStyle : JsObject
    {
        /// <summary>Defines the background color for cell style.</summary>
        public Property<string> BackColor => Property<string>(optional: true);

        /// <summary>Defines the bold style for fonts.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Defines the borders for cell style.</summary>
        public ExcelBorder Borders => LiveObject<ExcelBorder>(optional: true);

        /// <summary>Defines the color of font.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Defines the name of font.</summary>
        public Property<string> FontName => Property<string>(optional: true);

        /// <summary>Defines the size of font.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the horizontal alignment for cell style.</summary>
        public Property<FusionTreeGridExcelHAlign> HAlign => Property<FusionTreeGridExcelHAlign>(optional: true);

        /// <summary>Defines the indent for cell style.</summary>
        public Property<double> Indent => Property<double>(optional: true);

        /// <summary>Defines the italic style for fonts.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Defines the format of the cell.</summary>
        public Property<string> NumberFormat => Property<string>(optional: true);

        /// <summary>Defines the rotation degree for cell style.</summary>
        public Property<double> Rotation => Property<double>(optional: true);

        /// <summary>Defines the strike through of the cell.</summary>
        public Property<bool> StrikeThrough => Property<bool>(optional: true);

        /// <summary>Defines the type of the cell.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Defines the underline style for fonts.</summary>
        public Property<bool> Underline => Property<bool>(optional: true);

        /// <summary>Defines the vertical alignment for cell style.</summary>
        public Property<FusionTreeGridExcelVAlign> VAlign => Property<FusionTreeGridExcelVAlign>(optional: true);

        /// <summary>Defines the wrapText for cell style.</summary>
        public Property<bool> WrapText => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelQueryCellInfoEventArgs.cell")]
    public sealed class ExcelQueryCellInfoEventArgsCell : JsObject
    {
    }

    /// <summary>Interface for a class Predicate.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "PredicateModel")]
    public sealed class PredicateModel : JsObject
    {
        /// <summary>Specifies the field name of the column to apply the filter on.</summary>
        public Property<string> Field => Property<string>(optional: true);

        /// <summary>Ignores diacritic characters during filtering if set to true.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>Applies case-sensitive filtering if set to true.</summary>
        public Property<bool?> MatchCase => Property<bool?>(optional: true);

        /// <summary>Specifies the operator used for filtering TreeGrid records.</summary>
        public Property<string?> Operator => Property<string?>(optional: true);

        /// <summary>Defines the logical relationship between multiple filter conditions ('AND' / 'OR').</summary>
        public Property<string?> Predicate => Property<string?>(optional: true);

        /// <summary>Specifies the value to filter the column's data by.</summary>
        public WriteOnly<DateTime> ValueDate => WriteOnly<DateTime>(name: "value", optional: true);

        /// <summary>Specifies the value to filter the column's data by.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value", optional: true);

        /// <summary>Specifies the value to filter the column's data by.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Specifies the value to filter the column's data by.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ICustomOptr.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ICustomOptr")]
    public sealed class ICustomOptr : JsObject
    {
    }

    /// <summary>Define options for custom command buttons.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CommandModel")]
    public sealed class CommandModel : JsObject
    {
        /// <summary>Define the button model.</summary>
        public CommandButtonOptions ButtonOption => LiveObject<CommandButtonOptions>(optional: true);

        /// <summary>Define the command Button tooltip.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Define the command Button type.</summary>
        public Property<FusionTreeGridCommandButtonType> Type => Property<FusionTreeGridCommandButtonType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.isRowSelectable.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.isRowSelectable.parentItem")]
    public sealed class IsRowSelectableEventArgsParentItem : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>();

        /// <summary>Gets expanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Expanded => Property<bool>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> TaskData<TRow>() => Property<TRow>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.isRowSelectable.taskData.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.isRowSelectable.taskData")]
    public sealed class IsRowSelectableEventArgsTaskData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Name => Property<string?>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance")]
    public sealed class PdfExportCompleteArgsGridInstance : JsObject
    {
        /// <summary>Gets adaptiveUIMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AdaptiveUIMode => Property<string>();

        /// <summary>Gets allowExcelExport, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowExcelExport => Property<bool>();

        /// <summary>Gets allowFiltering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>Gets allowGrouping, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowGrouping => Property<bool>();

        /// <summary>Gets allowKeyboard, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowKeyboard => Property<bool>();

        /// <summary>Gets allowMultiSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowMultiSorting => Property<bool>();

        /// <summary>Gets allowPaging, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowPaging => Property<bool>();

        /// <summary>Gets allowPdfExport, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowPdfExport => Property<bool>();

        /// <summary>Gets allowReordering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>Gets allowResizing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>Gets allowRowDragAndDrop, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowRowDragAndDrop => Property<bool>();

        /// <summary>Gets allowSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSelection => Property<bool>();

        /// <summary>Gets allowSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>Gets allowTextWrap, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowTextWrap => Property<bool>();

        /// <summary>Gets autoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoFit => Property<bool>();

        /// <summary>Gets clipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ClipMode => Property<string>();

        /// <summary>Gets columnChooserSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceColumnChooserSettings ColumnChooserSettings => LiveObject<PdfExportCompleteArgsGridInstanceColumnChooserSettings>();

        /// <summary>Gets columnQueryMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnQueryMode => Property<string>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets editSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceEditSettings EditSettings => LiveObject<PdfExportCompleteArgsGridInstanceEditSettings>();

        /// <summary>Gets enableAdaptiveUI, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableAdaptiveUI => Property<bool>();

        /// <summary>Gets enableAltRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableAltRow => Property<bool>();

        /// <summary>Gets enableAutoFill, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableAutoFill => Property<bool>();

        /// <summary>Gets enableColumnSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Gets enableColumnVirtualization, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnVirtualization => Property<bool>();

        /// <summary>Gets enableHover, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableHover => Property<bool>();

        /// <summary>Gets enableHtmlSanitizer, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Gets enableImmutableMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableImmutableMode => Property<bool>();

        /// <summary>Gets enableInfiniteScrolling, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableInfiniteScrolling => Property<bool>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets enableStickyHeader, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableStickyHeader => Property<bool>();

        /// <summary>Gets enableVirtualMaskRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableVirtualMaskRow => Property<bool>();

        /// <summary>Gets enableVirtualization, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableVirtualization => Property<bool>();

        /// <summary>Gets filterSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceFilterSettings FilterSettings => LiveObject<PdfExportCompleteArgsGridInstanceFilterSettings>();

        /// <summary>Gets frozenColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FrozenColumns => Property<double>();

        /// <summary>Gets frozenRows, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FrozenRows => Property<double>();

        /// <summary>Gets gridLines, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GridLines => Property<string>();

        /// <summary>Gets groupSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceGroupSettings GroupSettings => LiveObject<PdfExportCompleteArgsGridInstanceGroupSettings>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets infiniteScrollSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceInfiniteScrollSettings InfiniteScrollSettings => LiveObject<PdfExportCompleteArgsGridInstanceInfiniteScrollSettings>();

        /// <summary>Gets loadingIndicator, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceLoadingIndicator LoadingIndicator => LiveObject<PdfExportCompleteArgsGridInstanceLoadingIndicator>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets pageSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstancePageSettings PageSettings => LiveObject<PdfExportCompleteArgsGridInstancePageSettings>();

        /// <summary>Gets printMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PrintMode => Property<string>();

        /// <summary>Gets query, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceQuery Query => LiveObject<PdfExportCompleteArgsGridInstanceQuery>();

        /// <summary>Gets rowDropSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceRowDropSettings RowDropSettings => LiveObject<PdfExportCompleteArgsGridInstanceRowDropSettings>();

        /// <summary>Gets rowRenderingMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RowRenderingMode => Property<string>();

        /// <summary>Gets searchSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceSearchSettings SearchSettings => LiveObject<PdfExportCompleteArgsGridInstanceSearchSettings>();

        /// <summary>Gets selectedRowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> SelectedRowIndex => Property<int>();

        /// <summary>Gets selectionSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceSelectionSettings SelectionSettings => LiveObject<PdfExportCompleteArgsGridInstanceSelectionSettings>();

        /// <summary>Gets showColumnChooser, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnChooser => Property<bool>();

        /// <summary>Gets showColumnMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Gets showHider, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceShowHider ShowHider => LiveObject<PdfExportCompleteArgsGridInstanceShowHider>();

        /// <summary>Gets sortSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceSortSettings SortSettings => LiveObject<PdfExportCompleteArgsGridInstanceSortSettings>();

        /// <summary>Gets textWrapSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceTextWrapSettings TextWrapSettings => LiveObject<PdfExportCompleteArgsGridInstanceTextWrapSettings>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfHeaderQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfHeaderQueryCellInfoEventArgs.cell")]
    public sealed class PdfHeaderQueryCellInfoEventArgsCell : JsObject
    {
        /// <summary>Gets hasColSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasColSpan => Property<bool>();

        /// <summary>Gets hasRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasRowSpan => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfHeaderQueryCellInfoEventArgs.gridCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfHeaderQueryCellInfoEventArgs.gridCell")]
    public sealed class PdfHeaderQueryCellInfoEventArgsGridCell : JsObject
    {
        /// <summary>Gets cellType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CellType => Property<double>();

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfHeaderQueryCellInfoEventArgsGridCellColumn Column => LiveObject<PdfHeaderQueryCellInfoEventArgsGridCellColumn>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets isDataCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDataCell => Property<bool>();

        /// <summary>Gets isRowSpanned, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRowSpanned => Property<bool>();

        /// <summary>Gets isSpanned, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSpanned => Property<bool>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as PdfStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfStyle")]
    public sealed class PdfStyle : JsObject
    {
        /// <summary>Defines the background color.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Defines the font bold.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Defines the grid border.</summary>
        public PdfBorder Border => LiveObject<PdfBorder>(optional: true);

        /// <summary>Mirrors EJ2's cellPadding.</summary>
        public PdfPaddings CellPadding => LiveObject<PdfPaddings>(optional: true);

        /// <summary>Defines the font family.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Defines the font size.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the indent alignment.</summary>
        public Property<FusionTreeGridPdfHAlign> Indent => Property<FusionTreeGridPdfHAlign>(optional: true);

        /// <summary>Defines the italic font.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Defines the cell indent.</summary>
        public Property<double> ParagraphIndent => Property<double>(optional: true);

        /// <summary>Defines the strike-out font.</summary>
        public Property<bool> Strikeout => Property<bool>(optional: true);

        /// <summary>Defines the horizontal alignment.</summary>
        public Property<FusionTreeGridPdfHAlign> TextAlignment => Property<FusionTreeGridPdfHAlign>(optional: true);

        /// <summary>Defines the brush color of font.</summary>
        public Property<string> TextBrushColor => Property<string>(optional: true);

        /// <summary>Defines the pen color of font.</summary>
        public Property<string> TextPenColor => Property<string>(optional: true);

        /// <summary>Defines the underlined font.</summary>
        public Property<bool> Underline => Property<bool>(optional: true);

        /// <summary>Defines the horizontal alignment.</summary>
        public Property<FusionTreeGridPdfVAlign> VerticalAlignment => Property<FusionTreeGridPdfVAlign>(optional: true);
    }

    /// <summary>PdfGridCell class represents the schema of a cell in a 'PdfGrid'.</summary>
    [Mirrors("@syncfusion/ej2-pdf-export", "PdfGridCell")]
    public sealed class PdfGridCell : JsObject
    {
        /// <summary>Mirrors EJ2's hasColSpan.</summary>
        public Property<bool> HasColSpan => Property<bool>();

        /// <summary>Mirrors EJ2's hasRowSpan.</summary>
        public Property<bool> HasRowSpan => Property<bool>();

        /// <summary>Mirrors EJ2's isCellMergeContinue.</summary>
        public Property<bool> IsCellMergeContinue => Property<bool>();

        /// <summary>Mirrors EJ2's isCellMergeStart.</summary>
        public Property<bool> IsCellMergeStart => Property<bool>();

        /// <summary>Mirrors EJ2's isRowMergeContinue.</summary>
        public Property<bool> IsRowMergeContinue => Property<bool>();

        /// <summary>Mirrors EJ2's isRowMergeStart.</summary>
        public Property<bool> IsRowMergeStart => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.RecordDoubleClickEventArgs.rowData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.RecordDoubleClickEventArgs.rowData")]
    public sealed class RecordDoubleClickEventArgsRowData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentItem, which EJ2 passes here at run time (seen by the probe).</summary>
        public RecordDoubleClickEventArgsRowDataParentItem ParentItem => LiveObject<RecordDoubleClickEventArgsRowDataParentItem>();

        /// <summary>Gets parentUniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentUniqueID => Property<string>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public RecordDoubleClickEventArgsRowDataTaskData TaskData => LiveObject<RecordDoubleClickEventArgsRowDataTaskData>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.RowDragEventArgs.originalEvent.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.RowDragEventArgs.originalEvent")]
    public sealed class RowDragEventArgsOriginalEvent : JsObject
    {
        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.RowSelectEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.RowSelectEventArgs.foreignKeyData")]
    public sealed class RowSelectEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.RowSelectingEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.RowSelectingEventArgs.foreignKeyData")]
    public sealed class RowSelectingEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.rowTemplate.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.rowTemplate.parentItem")]
    public sealed class RowTemplateArgsParentItem : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets checkboxState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckboxState => Property<string>();

        /// <summary>Gets expanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Expanded => Property<bool>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> TaskData<TRow>() => Property<TRow>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.rowTemplate.taskData.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.rowTemplate.taskData")]
    public sealed class RowTemplateArgsTaskData : JsObject
    {
        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SortDescriptor.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "SortDescriptorModel")]
    public sealed class SortDescriptorModel : JsObject
    {
        /// <summary>Specifies the direction of sorting for the column.</summary>
        public Property<FusionTreeGridSortDirection> Direction => Property<FusionTreeGridSortDirection>(optional: true);

        /// <summary>Specifies the field name of the column to be sorted.</summary>
        public Property<string> Field => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionTreeGridItemAlign> Align => Property<FusionTreeGridItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionTreeGridOverflowOption> Overflow => Property<FusionTreeGridOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionTreeGridDisplayMode> ShowTextOn => Property<FusionTreeGridDisplayMode>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> SuffixIcon => Property<string>(optional: true);

        /// <summary>Specifies the tab order of the Toolbar items.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the HTML element/element ID as a string that can be added as a Toolbar command.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the text to be displayed on hovering the Toolbar button.</summary>
        public Property<string> TooltipText => Property<string>(optional: true);

        /// <summary>Specifies the types of command to be rendered in the Toolbar.</summary>
        public Property<FusionTreeGridItemType> Type => Property<FusionTreeGridItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.actionComplete.data.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.actionComplete.data.parentItem")]
    public sealed class ActionCompleteEventArgsDataParentItem : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.actionComplete.data.taskData.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "TreeGrid.actionComplete.data.taskData")]
    public sealed class ActionCompleteEventArgsDataTaskData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TemplateProps.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TemplateProps")]
    public sealed class TemplateProps : JsObject
    {
        /// <summary>Specifies whether the aria-label attribute is enabled for template column cells.</summary>
        public Property<bool> EnableAriaLabel => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Offsets.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Offsets")]
    public sealed class Offsets : JsObject
    {
        /// <summary>Mirrors EJ2's left.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SentinelType.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SentinelType")]
    public sealed class SentinelType : JsObject
    {
        /// <summary>Mirrors EJ2's axis.</summary>
        public Property<string> Axis => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's entered.</summary>
        public Property<bool> Entered => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellEditArgs.rowData.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellEditArgs.rowData.parentItem")]
    public sealed class CellEditArgsRowDataParentItem : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellEditArgs.rowData.taskData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellEditArgs.rowData.taskData")]
    public sealed class CellEditArgsRowDataTaskData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSaveArgs.rowData.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSaveArgs.rowData.parentItem")]
    public sealed class CellSaveArgsRowDataParentItem : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSaveArgs.rowData.taskData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSaveArgs.rowData.taskData")]
    public sealed class CellSaveArgsRowDataTaskData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectEventArgs.data.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectEventArgs.data.parentItem")]
    public sealed class CellSelectEventArgsDataParentItem : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectEventArgs.data.taskData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectEventArgs.data.taskData")]
    public sealed class CellSelectEventArgsDataTaskData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectingEventArgs.data.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectingEventArgs.data.parentItem")]
    public sealed class CellSelectingEventArgsDataParentItem : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.CellSelectingEventArgs.data.taskData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.CellSelectingEventArgs.data.taskData")]
    public sealed class CellSelectingEventArgsDataTaskData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.MenuEventArgs.column.edit.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.MenuEventArgs.column.edit")]
    public sealed class MenuEventArgsColumnEdit : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.MenuEventArgs.column.filter.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.MenuEventArgs.column.filter")]
    public sealed class MenuEventArgsColumnFilter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.MenuEventArgs.column.templateOptions.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.MenuEventArgs.column.templateOptions")]
    public sealed class MenuEventArgsColumnTemplateOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.MenuEventArgs.rowInfo.column.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.MenuEventArgs.rowInfo.column")]
    public sealed class MenuEventArgsRowInfoColumn : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.MenuEventArgs.rowInfo.rowData.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.MenuEventArgs.rowInfo.rowData")]
    public sealed class MenuEventArgsRowInfoRowData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeOpenCloseMenuEventArgs.column.edit.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.BeforeOpenCloseMenuEventArgs.column.edit")]
    public sealed class BeforeOpenCloseMenuEventArgsColumnEdit : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeOpenCloseMenuEventArgs.column.filter.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.BeforeOpenCloseMenuEventArgs.column.filter")]
    public sealed class BeforeOpenCloseMenuEventArgsColumnFilter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeOpenCloseMenuEventArgs.column.templateOptions.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.BeforeOpenCloseMenuEventArgs.column.templateOptions")]
    public sealed class BeforeOpenCloseMenuEventArgsColumnTemplateOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeOpenCloseMenuEventArgs.rowInfo.column.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.BeforeOpenCloseMenuEventArgs.rowInfo.column")]
    public sealed class BeforeOpenCloseMenuEventArgsRowInfoColumn : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.BeforeOpenCloseMenuEventArgs.rowInfo.rowData.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeGrid.BeforeOpenCloseMenuEventArgs.rowInfo.rowData")]
    public sealed class BeforeOpenCloseMenuEventArgsRowInfoRowData : JsObject
    {
    }

    /// <summary>Interface for a class Dialog.</summary>
    [Mirrors("@syncfusion/ej2-popups", "DialogModel")]
    public sealed class DialogModel : JsObject
    {
        /// <summary>Specifies the value whether the dialog component can be dragged by the end-user.</summary>
        public Property<bool> AllowDragging => Property<bool>(optional: true);

        /// <summary>Specifies the animation settings of the dialog component.</summary>
        public AnimationSettingsModel AnimationSettings => LiveObject<AnimationSettingsModel>(optional: true);

        /// <summary>Configures the action buttons that contains button properties with primary attributes and click events.</summary>
        public LiveObjects<ButtonPropsModel> Buttons => LiveObjects<ButtonPropsModel>(optional: true);

        /// <summary>Specifies the boolean value whether the dialog can be closed with the escape key that is used to control the dialog's closing behavior.</summary>
        public Property<bool> CloseOnEscape => Property<bool>(optional: true);

        /// <summary>Specifies the value that can be displayed in dialog's content area.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Specifies the CSS class name that can be appended with root element of the dialog.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enables or disables the persistence of the dialog's dimensions and position state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Specifies the value whether the dialog component can be resized by the end-user.</summary>
        public Property<bool> EnableResize => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Specifies the template value that can be displayed with dialog's footer area.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the value that can be displayed in the dialog's title area that can be configured with plain text or HTML elements.</summary>
        public WriteOnly<string> Header => WriteOnly<string>(optional: true);

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Specifies the Boolean value whether the dialog can be displayed as modal or non-modal.</summary>
        public Property<bool> IsModal => Property<bool>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Specify the min-height of the dialog component.</summary>
        public WriteOnly<double> MinHeightNumber => WriteOnly<double>(name: "minHeight", optional: true);

        /// <summary>Specify the min-height of the dialog component.</summary>
        public WriteOnly<string> MinHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the value where the dialog can be positioned within the document or target.</summary>
        public PositionDataModel Position => LiveObject<PositionDataModel>(optional: true);

        /// <summary>Specifies the resize handles direction in the dialog component that can be resized by the end-user.</summary>
        public Property<IReadOnlyList<FusionTreeGridResizeHandles>> ResizeHandles => Property<IReadOnlyList<FusionTreeGridResizeHandles>>(optional: true);

        /// <summary>Specifies the value that represents whether the close icon is shown in the dialog component.</summary>
        public Property<bool> ShowCloseIcon => Property<bool>(optional: true);

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public Property<string?> Target => Property<string?>(optional: true);

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true, nullable: true);

        /// <summary>Specifies the value that represents whether the dialog component is visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another component.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.AggregateQueryCellInfoEventArgs.cell.attributes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.AggregateQueryCellInfoEventArgs.cell.attributes")]
    public sealed class AggregateQueryCellInfoEventArgsCellAttributes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.AggregateQueryCellInfoEventArgs.cell.column.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.AggregateQueryCellInfoEventArgs.cell.column")]
    public sealed class AggregateQueryCellInfoEventArgsCellColumn : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.AggregateQueryCellInfoEventArgs.row.attributes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.AggregateQueryCellInfoEventArgs.row.attributes")]
    public sealed class AggregateQueryCellInfoEventArgsRowAttributes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.AggregateQueryCellInfoEventArgs.row.data.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.AggregateQueryCellInfoEventArgs.row.data")]
    public sealed class AggregateQueryCellInfoEventArgsRowData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.columnChooserSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.columnChooserSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceColumnChooserSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.editSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.editSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceEditSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.filterSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.filterSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceFilterSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.groupSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.groupSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceGroupSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.infiniteScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.infiniteScrollSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceInfiniteScrollSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.loadingIndicator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.loadingIndicator")]
    public sealed class ExcelExportCompleteArgsGridInstanceLoadingIndicator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.pageSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.pageSettings")]
    public sealed class ExcelExportCompleteArgsGridInstancePageSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.query.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.query")]
    public sealed class ExcelExportCompleteArgsGridInstanceQuery : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.rowDropSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.rowDropSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceRowDropSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.searchSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.searchSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceSearchSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.selectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.selectionSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceSelectionSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.showHider.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.showHider")]
    public sealed class ExcelExportCompleteArgsGridInstanceShowHider : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.sortSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.sortSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceSortSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelExportCompleteArgs.gridInstance.textWrapSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelExportCompleteArgs.gridInstance.textWrapSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceTextWrapSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.ExcelHeaderQueryCellInfoEventArgs.gridCell.column.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.ExcelHeaderQueryCellInfoEventArgs.gridCell.column")]
    public sealed class ExcelHeaderQueryCellInfoEventArgsGridCellColumn : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelBorder.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelBorder")]
    public sealed class ExcelBorder : JsObject
    {
        /// <summary>Defines the color of border.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the line style of border.</summary>
        public Property<FusionTreeGridExcelBorderLineStyle> LineStyle => Property<FusionTreeGridExcelBorderLineStyle>(optional: true);
    }

    /// <summary>Defines options for custom command buttons.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CommandButtonOptions")]
    public sealed class CommandButtonOptions : JsObject
    {
        /// <summary>Defines the text content of the Button element.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space in the Button element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the Button is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Button component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the Button that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Positions the icon before/after the text content in the Button.</summary>
        public Property<FusionTreeGridIconPosition> IconPosition => Property<FusionTreeGridIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.columnChooserSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.columnChooserSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceColumnChooserSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.editSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.editSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceEditSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.filterSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.filterSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceFilterSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.groupSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.groupSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceGroupSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.infiniteScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.infiniteScrollSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceInfiniteScrollSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.loadingIndicator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.loadingIndicator")]
    public sealed class PdfExportCompleteArgsGridInstanceLoadingIndicator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.pageSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.pageSettings")]
    public sealed class PdfExportCompleteArgsGridInstancePageSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.query.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.query")]
    public sealed class PdfExportCompleteArgsGridInstanceQuery : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.rowDropSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.rowDropSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceRowDropSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.searchSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.searchSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceSearchSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.selectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.selectionSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceSelectionSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.showHider.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.showHider")]
    public sealed class PdfExportCompleteArgsGridInstanceShowHider : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.sortSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.sortSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceSortSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfExportCompleteArgs.gridInstance.textWrapSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfExportCompleteArgs.gridInstance.textWrapSettings")]
    public sealed class PdfExportCompleteArgsGridInstanceTextWrapSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.PdfHeaderQueryCellInfoEventArgs.gridCell.column.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.PdfHeaderQueryCellInfoEventArgs.gridCell.column")]
    public sealed class PdfHeaderQueryCellInfoEventArgsGridCellColumn : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfBorder.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfBorder")]
    public sealed class PdfBorder : JsObject
    {
        /// <summary>Defines the border color.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the border dash style.</summary>
        public Property<FusionTreeGridPdfDashStyle> DashStyle => Property<FusionTreeGridPdfDashStyle>(optional: true);

        /// <summary>Defines the line style of border.</summary>
        public Property<FusionTreeGridBorderLineStyle> LineStyle => Property<FusionTreeGridBorderLineStyle>(optional: true);

        /// <summary>Defines the border width.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfPaddings.</summary>
    [Mirrors("@syncfusion/ej2-pdf-export", "PdfPaddings")]
    public sealed class PdfPaddings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.RecordDoubleClickEventArgs.rowData.parentItem.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.RecordDoubleClickEventArgs.rowData.parentItem")]
    public sealed class RecordDoubleClickEventArgsRowDataParentItem : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TreeGrid.RecordDoubleClickEventArgs.rowData.taskData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TreeGrid.RecordDoubleClickEventArgs.rowData.taskData")]
    public sealed class RecordDoubleClickEventArgsRowDataTaskData : JsObject
    {
    }

    /// <summary>The MouseEvent interface represents events that occur due to the user interacting with a pointing device (such as a mouse).</summary>
    [Mirrors("lib.dom", "MouseEvent")]
    public sealed class MouseEvent : JsObject
    {
        /// <summary>The MouseEvent.altKey read-only property is a boolean value that indicates whether the alt key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The MouseEvent.button read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>();

        /// <summary>The clientX read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>();

        /// <summary>The clientY read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>();

        /// <summary>The MouseEvent.ctrlKey read-only property is a boolean value that indicates whether the ctrl key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The MouseEvent.metaKey read-only property is a boolean value that indicates whether the meta key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The pageX read-only property of the MouseEvent interface returns the X (horizontal) coordinate (in pixels) at which the mouse was clicked, relative to the left edge of the entire document.</summary>
        public ReadOnly<double> PageX => ReadOnly<double>();

        /// <summary>The pageY read-only property of the MouseEvent interface returns the Y (vertical) coordinate (in pixels) at which the mouse was clicked, relative to the top edge of the entire document.</summary>
        public ReadOnly<double> PageY => ReadOnly<double>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The MouseEvent.shiftKey read-only property is a boolean value that indicates whether the shift key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>Interface for a class AnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-popups", "AnimationSettingsModel")]
    public sealed class AnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the delay in milliseconds to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specifies the duration in milliseconds that the animation takes to open or close the dialog.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the animation name that should be applied on open and close the dialog.</summary>
        public Property<FusionTreeGridDialogEffect> Effect => Property<FusionTreeGridDialogEffect>(optional: true);
    }

    /// <summary>Interface for a class ButtonProps.</summary>
    [Mirrors("@syncfusion/ej2-popups", "ButtonPropsModel")]
    public sealed class ButtonPropsModel : JsObject
    {
        /// <summary>Specifies the button component properties to render the dialog buttons.</summary>
        public ButtonModel ButtonModel => LiveObject<ButtonModel>(optional: true);

        /// <summary>Specifies the flat appearance of the dialog buttons.</summary>
        public Property<bool> IsFlat => Property<bool>(optional: true);

        /// <summary>Specify the type of the button.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PositionData.</summary>
    [Mirrors("@syncfusion/ej2-popups", "PositionDataModel")]
    public sealed class PositionDataModel : JsObject
    {
        /// <summary>specify the offset left value.</summary>
        public WriteOnly<double> XNumber => WriteOnly<double>(name: "X", optional: true);

        /// <summary>specify the offset left value.</summary>
        public WriteOnly<string> X => WriteOnly<string>(name: "X", optional: true);

        /// <summary>specify the offset top value.</summary>
        public WriteOnly<double> YNumber => WriteOnly<double>(name: "Y", optional: true);

        /// <summary>specify the offset top value.</summary>
        public WriteOnly<string> Y => WriteOnly<string>(name: "Y", optional: true);
    }

    /// <summary>Interface for a class Button.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ButtonModel")]
    public sealed class ButtonModel : JsObject
    {
        /// <summary>Defines the text content of the Button element.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space in the Button element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the Button is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Button component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the Button that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Positions the icon before/after the text content in the Button.</summary>
        public Property<FusionTreeGridIconPosition> IconPosition => Property<FusionTreeGridIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }
}

/// <summary>A value EJ2 takes or answers as ColumnMenuItemModel, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ColumnMenuItemModel")]
public sealed class FusionTreeGridColumnMenuItemModel
{
    /// <summary>EJ2's hide.</summary>
    [JsonPropertyName("hide")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Hide { get; init; }

    /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for menu item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
    [JsonPropertyName("items")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionTreeGridMenuItemModel>? Items { get; init; }

    /// <summary>Specifies separator between the menu items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Specifies text for menu item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Defines the context menu item model.</summary>
[Mirrors("@syncfusion/ej2-grids", "ContextMenuItemModel")]
public sealed class FusionTreeGridContextMenuItemModel
{
    /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for menu item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
    [JsonPropertyName("items")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionTreeGridMenuItemModel>? Items { get; init; }

    /// <summary>Specifies separator between the menu items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Define the target to show the menu item.</summary>
    [JsonPropertyName("target")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Target { get; init; }

    /// <summary>Specifies text for menu item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>A value EJ2 takes or answers as DataResult, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "DataResult")]
public sealed class FusionTreeGridDataResult<TRow>
{
    /// <summary>EJ2's count.</summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>EJ2's result.</summary>
    [JsonPropertyName("result")]
    public required IReadOnlyList<TRow> Result { get; init; }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionTreeGridDateFormatOptions
{
    /// <summary>Specifies the calendar mode other than gregorian.</summary>
    [JsonPropertyName("calendar")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Calendar { get; init; }

    /// <summary>Specifies custom date formatting to be used.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Enable server side date formating.</summary>
    [JsonPropertyName("isServerRendered")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsServerRendered { get; init; }

    /// <summary>Specifies the skeleton for date formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies the type of date formatting either date, dateTime or time.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelBorder, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelBorder")]
public sealed class FusionTreeGridExcelBorder
{
    /// <summary>Defines the color of border.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the line style of border.</summary>
    [JsonPropertyName("lineStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelBorderLineStyle? LineStyle { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelCell, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelCell")]
public sealed class FusionTreeGridExcelCell
{
    /// <summary>Defines the column span for the cell.</summary>
    [JsonPropertyName("colSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColSpan { get; init; }

    /// <summary>Defines the hyperlink of the cell.</summary>
    [JsonPropertyName("hyperlink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridHyperlink? Hyperlink { get; init; }

    /// <summary>Defines the index for the cell.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>Defines the row span for the cell.</summary>
    [JsonPropertyName("rowSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RowSpan { get; init; }

    /// <summary>Defines the style of the cell.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelStyle? Style { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelExportProperties, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "ExcelExportProperties")]
public sealed class FusionTreeGridExcelExportProperties<TRow>
{
    /// <summary>Defines the data source dynamically before exporting.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>Defines filter icons while exporting.</summary>
    [JsonPropertyName("enableFilter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableFilter { get; init; }

    /// <summary>Indicates to export current page or all page.</summary>
    [JsonPropertyName("exportType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the footer content for exported document.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelFooter? Footer { get; init; }

    /// <summary>Defines the header content for exported document.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported excel.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the excel document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridMultipleExport? MultipleExport { get; init; }

    /// <summary>Defines the delimiter for CSV file export.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Separator { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelFooter")]
public sealed class FusionTreeGridExcelFooter
{
    /// <summary>Defines the number of rows between the grid data and footer.</summary>
    [JsonPropertyName("footerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FooterRows { get; init; }

    /// <summary>Defines the rows in footer content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionTreeGridExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelHeader, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelHeader")]
public sealed class FusionTreeGridExcelHeader
{
    /// <summary>Defines the number of rows between the header and grid data.</summary>
    [JsonPropertyName("headerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HeaderRows { get; init; }

    /// <summary>Defines the rows in header content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionTreeGridExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelRow, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelRow")]
public sealed class FusionTreeGridExcelRow
{
    /// <summary>Defines the cells in a row.</summary>
    [JsonPropertyName("cells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionTreeGridExcelCell>? Cells { get; init; }

    /// <summary>Defines the index for cells.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelStyle")]
public sealed class FusionTreeGridExcelStyle
{
    /// <summary>Defines the background color for cell style.</summary>
    [JsonPropertyName("backColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackColor { get; init; }

    /// <summary>Defines the bold style for fonts.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

    /// <summary>Defines the borders for cell style.</summary>
    [JsonPropertyName("borders")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelBorder? Borders { get; init; }

    /// <summary>Defines the color of font.</summary>
    [JsonPropertyName("fontColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontColor { get; init; }

    /// <summary>Defines the name of font.</summary>
    [JsonPropertyName("fontName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontName { get; init; }

    /// <summary>Defines the size of font.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Defines the horizontal alignment for cell style.</summary>
    [JsonPropertyName("hAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelHAlign? HAlign { get; init; }

    /// <summary>Defines the indent for cell style.</summary>
    [JsonPropertyName("indent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Indent { get; init; }

    /// <summary>Defines the italic style for fonts.</summary>
    [JsonPropertyName("italic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Italic { get; init; }

    /// <summary>Defines the format of the cell.</summary>
    [JsonPropertyName("numberFormat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NumberFormat { get; init; }

    /// <summary>Defines the rotation degree for cell style.</summary>
    [JsonPropertyName("rotation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Rotation { get; init; }

    /// <summary>Defines the strike through of the cell.</summary>
    [JsonPropertyName("strikeThrough")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StrikeThrough { get; init; }

    /// <summary>Defines the type of the cell.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }

    /// <summary>Defines the underline style for fonts.</summary>
    [JsonPropertyName("underline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Underline { get; init; }

    /// <summary>Defines the vertical alignment for cell style.</summary>
    [JsonPropertyName("vAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelVAlign? VAlign { get; init; }

    /// <summary>Defines the wrapText for cell style.</summary>
    [JsonPropertyName("wrapText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WrapText { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelTheme, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelTheme")]
public sealed class FusionTreeGridExcelTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as Hyperlink, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "Hyperlink")]
public sealed class FusionTreeGridHyperlink
{
    /// <summary>Defines the display text for hyperlink.</summary>
    [JsonPropertyName("displayText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DisplayText { get; init; }

    /// <summary>Defines the Url for hyperlink.</summary>
    [JsonPropertyName("target")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Target { get; init; }
}

/// <summary>A value EJ2 takes or answers as IIndex, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "IIndex")]
public sealed class FusionTreeGridIndex
{
    /// <summary>EJ2's cellIndex.</summary>
    [JsonPropertyName("cellIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CellIndex { get; init; }

    /// <summary>EJ2's rowIndex.</summary>
    [JsonPropertyName("rowIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RowIndex { get; init; }
}

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionTreeGridMenuItemModel
{
    /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for menu item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies separator between the menu items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Specifies text for menu item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>A value EJ2 takes or answers as MultipleExport, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "MultipleExport")]
public sealed class FusionTreeGridMultipleExport
{
    /// <summary>Defines the number of blank rows between the multiple grid data.</summary>
    [JsonPropertyName("blankRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankRows { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridMultipleExportType? Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as MultiplePdfExport, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "MultiplePdfExport")]
public sealed class FusionTreeGridMultiplePdfExport
{
    /// <summary>Defines the blank space between the multiple grid data.</summary>
    [JsonPropertyName("blankSpace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankSpace { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridMultiplePdfExportType? Type { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionTreeGridNumberFormatOptions
{
    /// <summary>Species which currency symbol to consider.</summary>
    [JsonPropertyName("altSymbol")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AltSymbol { get; init; }

    /// <summary>Specifies the currency code to be used for formatting.</summary>
    [JsonPropertyName("currency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Currency { get; init; }

    /// <summary>Specifies custom number format for formatting.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Specifies whether to ignore currency symbol in formatted value,.</summary>
    [JsonPropertyName("ignoreCurrency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreCurrency { get; init; }

    /// <summary>Specifies maximum fraction digits in formatted value.</summary>
    [JsonPropertyName("maximumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumFractionDigits { get; init; }

    /// <summary>Specifies maximum significant digits in formatted value.</summary>
    [JsonPropertyName("maximumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumSignificantDigits { get; init; }

    /// <summary>Specifies minimum fraction digits in formatted value.</summary>
    [JsonPropertyName("minimumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumFractionDigits { get; init; }

    /// <summary>Specifies minimum integer digits in formatted value.</summary>
    [JsonPropertyName("minimumIntegerDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumIntegerDigits { get; init; }

    /// <summary>Specifies minimum significant digits in formatted value.</summary>
    [JsonPropertyName("minimumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumSignificantDigits { get; init; }

    /// <summary>Specifies the skeleton for perform formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies whether to use grouping or not in formatted value,.</summary>
    [JsonPropertyName("useGrouping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UseGrouping { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfBorder, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfBorder")]
public sealed class FusionTreeGridPdfBorder
{
    /// <summary>Defines the border color.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the border dash style.</summary>
    [JsonPropertyName("dashStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfDashStyle? DashStyle { get; init; }

    /// <summary>Defines the line style of border.</summary>
    [JsonPropertyName("lineStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridBorderLineStyle? LineStyle { get; init; }

    /// <summary>Defines the border width.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfContentStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfContentStyle")]
public sealed class FusionTreeGridPdfContentStyle
{
    /// <summary>Defines the dash style.</summary>
    [JsonPropertyName("dashStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfDashStyle? DashStyle { get; init; }

    /// <summary>Defines the font size.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Defines the horizontal alignment.</summary>
    [JsonPropertyName("hAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfHAlign? HAlign { get; init; }

    /// <summary>Defines the pen color.</summary>
    [JsonPropertyName("penColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PenColor { get; init; }

    /// <summary>Defines the pen size.</summary>
    [JsonPropertyName("penSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PenSize { get; init; }

    /// <summary>Defines the text brush color.</summary>
    [JsonPropertyName("textBrushColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TextBrushColor { get; init; }

    /// <summary>Defines the text pen color.</summary>
    [JsonPropertyName("textPenColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TextPenColor { get; init; }

    /// <summary>Defines the vertical alignment.</summary>
    [JsonPropertyName("vAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfVAlign? VAlign { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfExportProperties, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "PdfExportProperties")]
public sealed class FusionTreeGridPdfExportProperties<TRow>
{
    /// <summary>Defines the overflow of columns for the pdf grid.</summary>
    [JsonPropertyName("allowHorizontalOverflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowHorizontalOverflow { get; init; }

    /// <summary>Defines the data source dynamically before exporting.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>Indicates to export current page or all page.</summary>
    [JsonPropertyName("exportType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the Pdf footer.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfFooter? Footer { get; init; }

    /// <summary>Defines the Pdf header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported Pdf.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the pdf document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridMultiplePdfExport? MultipleExport { get; init; }

    /// <summary>Defines the Pdf orientation.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPageOrientation? PageOrientation { get; init; }

    /// <summary>Defines the Pdf page size.</summary>
    [JsonPropertyName("pageSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfPageSize? PageSize { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfFooter")]
public sealed class FusionTreeGridPdfFooter
{
    /// <summary>Defines the footer contents.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionTreeGridPdfHeaderFooterContent>? Contents { get; init; }

    /// <summary>Defines the footer content distance from bottom.</summary>
    [JsonPropertyName("fromBottom")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FromBottom { get; init; }

    /// <summary>Defines the height of footer content.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfHeader, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfHeader")]
public sealed class FusionTreeGridPdfHeader
{
    /// <summary>Defines the header contents.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionTreeGridPdfHeaderFooterContent>? Contents { get; init; }

    /// <summary>Defines the header content distance from top.</summary>
    [JsonPropertyName("fromTop")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FromTop { get; init; }

    /// <summary>Defines the height of header content.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfHeaderFooterContent, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfHeaderFooterContent")]
public sealed class FusionTreeGridPdfHeaderFooterContent
{
    /// <summary>Defines the format for customizing page number.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Defines the page number type.</summary>
    [JsonPropertyName("pageNumberType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfPageNumberType? PageNumberType { get; init; }

    /// <summary>Defines the pdf points for drawing line.</summary>
    [JsonPropertyName("points")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfPoints? Points { get; init; }

    /// <summary>Defines the position of the content.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfPosition? Position { get; init; }

    /// <summary>Defines the size of content.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfSize? Size { get; init; }

    /// <summary>Defines the base64 string for image content type.</summary>
    [JsonPropertyName("src")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Src { get; init; }

    /// <summary>Defines the style of content.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfContentStyle? Style { get; init; }

    /// <summary>Defines the content type.</summary>
    [JsonPropertyName("type")]
    public required FusionTreeGridContentType Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfPoints, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfPoints")]
public sealed class FusionTreeGridPdfPoints
{
    /// <summary>Defines the x1 position.</summary>
    [JsonPropertyName("x1")]
    public required double X1 { get; init; }

    /// <summary>Defines the x2 position.</summary>
    [JsonPropertyName("x2")]
    public required double X2 { get; init; }

    /// <summary>Defines the y1 position.</summary>
    [JsonPropertyName("y1")]
    public required double Y1 { get; init; }

    /// <summary>Defines the y2 position.</summary>
    [JsonPropertyName("y2")]
    public required double Y2 { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfPosition, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfPosition")]
public sealed class FusionTreeGridPdfPosition
{
    /// <summary>Defines the x position.</summary>
    [JsonPropertyName("x")]
    public required double X { get; init; }

    /// <summary>Defines the y position.</summary>
    [JsonPropertyName("y")]
    public required double Y { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfSize, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfSize")]
public sealed class FusionTreeGridPdfSize
{
    /// <summary>Defines the height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Defines the width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfTheme, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfTheme")]
public sealed class FusionTreeGridPdfTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfThemeStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfThemeStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfThemeStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfThemeStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfThemeStyle")]
public sealed class FusionTreeGridPdfThemeStyle
{
    /// <summary>Defines the bold of theme style.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

    /// <summary>Defines the borders of theme style.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfBorder? Border { get; init; }

    /// <summary>Defines the font color of theme style.</summary>
    [JsonPropertyName("fontColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontColor { get; init; }

    /// <summary>Defines the font name of theme style.</summary>
    [JsonPropertyName("fontName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontName { get; init; }

    /// <summary>Defines the font size of theme style.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Defines the italic of theme style.</summary>
    [JsonPropertyName("italic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Italic { get; init; }

    /// <summary>Defines the strikeout of theme style.</summary>
    [JsonPropertyName("strikeout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Strikeout { get; init; }

    /// <summary>Defines the underline of theme style.</summary>
    [JsonPropertyName("underline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Underline { get; init; }
}

/// <summary>A value EJ2 takes or answers as RowInfo, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "RowInfo")]
public sealed class FusionTreeGridRowInfo<TRow>
{
    /// <summary>returns particular cell index.</summary>
    [JsonPropertyName("cellIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CellIndex { get; init; }

    /// <summary>returns particular row data.</summary>
    [JsonPropertyName("rowData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TRow? RowData { get; init; }

    /// <summary>returns particular rowIndex.</summary>
    [JsonPropertyName("rowIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RowIndex { get; init; }
}

/// <summary>A value EJ2 takes or answers as ISelectedCell, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ISelectedCell")]
public sealed class FusionTreeGridSelectedCell
{
    /// <summary>EJ2's cellIndexes.</summary>
    [JsonPropertyName("cellIndexes")]
    public required IReadOnlyList<int> CellIndexes { get; init; }

    /// <summary>EJ2's rowIndex.</summary>
    [JsonPropertyName("rowIndex")]
    public required int RowIndex { get; init; }
}

/// <summary>Specifies FlatData interfaces.</summary>
[Mirrors("@syncfusion/ej2-treegrid", "ITreeData")]
public sealed class FusionTreeGridTreeData
{
    /// <summary>Specifies the checkbox state of a record.</summary>
    [JsonPropertyName("checkboxState")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CheckboxState { get; init; }

    /// <summary>Specifies whether the child records are expanded.</summary>
    [JsonPropertyName("expanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Expanded { get; init; }

    /// <summary>Specifies the hierarchy level of filtered record.</summary>
    [JsonPropertyName("filterLevel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FilterLevel { get; init; }

    /// <summary>Specifies whether the record contains child records.</summary>
    [JsonPropertyName("hasChildRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HasChildRecords { get; init; }

    /// <summary>Specifies whether the record contains filtered child records.</summary>
    [JsonPropertyName("hasFilteredChildRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HasFilteredChildRecords { get; init; }

    /// <summary>Specifies the index of current record.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>Specifies the summary of a record.</summary>
    [JsonPropertyName("isSummaryRow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSummaryRow { get; init; }

    /// <summary>Specifies the hierarchy level of record.</summary>
    [JsonPropertyName("level")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Level { get; init; }

    /// <summary>Specifies the parent Unique ID of a record.</summary>
    [JsonPropertyName("parentUniqueID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ParentUniqueID { get; init; }

    /// <summary>Specifies the unique ID of a record.</summary>
    [JsonPropertyName("uniqueID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? UniqueID { get; init; }
}

/// <summary>Specifies the Tree Grid ExcelExport properties.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-treegrid", "TreeGridExcelExportProperties")]
public sealed class FusionTreeGridTreeGridExcelExportProperties<TRow>
{
    /// <summary>Defines the data source dynamically before exporting.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>Defines filter icons while exporting.</summary>
    [JsonPropertyName("enableFilter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableFilter { get; init; }

    /// <summary>Indicates to export current page or all page.</summary>
    [JsonPropertyName("exportType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the footer content for exported document.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelFooter? Footer { get; init; }

    /// <summary>Defines the header content for exported document.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported excel.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Specifies the collapsed state persistence in exported file.</summary>
    [JsonPropertyName("isCollapsedStatePersist")]
    public required bool IsCollapsedStatePersist { get; init; }

    /// <summary>Exports multiple grid into the excel document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridMultipleExport? MultipleExport { get; init; }

    /// <summary>Defines the delimiter for CSV file export.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Separator { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExcelTheme? Theme { get; init; }
}

/// <summary>Specifies the Tree Grid PdfExport properties.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-treegrid", "TreeGridPdfExportProperties")]
public sealed class FusionTreeGridTreeGridPdfExportProperties<TRow>
{
    /// <summary>Defines the overflow of columns for the pdf grid.</summary>
    [JsonPropertyName("allowHorizontalOverflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowHorizontalOverflow { get; init; }

    /// <summary>Defines the data source dynamically before exporting.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>Indicates to export current page or all page.</summary>
    [JsonPropertyName("exportType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the Pdf footer.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfFooter? Footer { get; init; }

    /// <summary>Defines the Pdf header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported Pdf.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Specifies the collapsed state persistence in exported file.</summary>
    [JsonPropertyName("isCollapsedStatePersist")]
    public required bool IsCollapsedStatePersist { get; init; }

    /// <summary>Exports multiple grid into the pdf document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridMultiplePdfExport? MultipleExport { get; init; }

    /// <summary>Defines the Pdf orientation.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPageOrientation? PageOrientation { get; init; }

    /// <summary>Defines the Pdf page size.</summary>
    [JsonPropertyName("pageSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfPageSize? PageSize { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTreeGridPdfTheme? Theme { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridAction>))]
public enum FusionTreeGridAction
{
    /// <summary>EJ2's add.</summary>
    [JsonStringEnumMemberName("add")]
    Add,

    /// <summary>EJ2's batchCancel.</summary>
    [JsonStringEnumMemberName("batchCancel")]
    BatchCancel,

    /// <summary>EJ2's batchDelete.</summary>
    [JsonStringEnumMemberName("batchDelete")]
    BatchDelete,

    /// <summary>EJ2's batchsave.</summary>
    [JsonStringEnumMemberName("batchsave")]
    Batchsave,

    /// <summary>EJ2's beginEdit.</summary>
    [JsonStringEnumMemberName("beginEdit")]
    BeginEdit,

    /// <summary>EJ2's booleanfilterrequest.</summary>
    [JsonStringEnumMemberName("booleanfilterrequest")]
    Booleanfilterrequest,

    /// <summary>EJ2's cancel.</summary>
    [JsonStringEnumMemberName("cancel")]
    Cancel,

    /// <summary>EJ2's columnstate.</summary>
    [JsonStringEnumMemberName("columnstate")]
    Columnstate,

    /// <summary>EJ2's delete.</summary>
    [JsonStringEnumMemberName("delete")]
    Delete,

    /// <summary>EJ2's filterAfterOpen.</summary>
    [JsonStringEnumMemberName("filterAfterOpen")]
    FilterAfterOpen,

    /// <summary>EJ2's filterBeforeOpen.</summary>
    [JsonStringEnumMemberName("filterBeforeOpen")]
    FilterBeforeOpen,

    /// <summary>EJ2's filterSearchBegin.</summary>
    [JsonStringEnumMemberName("filterSearchBegin")]
    FilterSearchBegin,

    /// <summary>EJ2's filterchoicerequest.</summary>
    [JsonStringEnumMemberName("filterchoicerequest")]
    Filterchoicerequest,

    /// <summary>EJ2's filtering.</summary>
    [JsonStringEnumMemberName("filtering")]
    Filtering,

    /// <summary>EJ2's grouping.</summary>
    [JsonStringEnumMemberName("grouping")]
    Grouping,

    /// <summary>EJ2's infiniteScroll.</summary>
    [JsonStringEnumMemberName("infiniteScroll")]
    InfiniteScroll,

    /// <summary>EJ2's paging.</summary>
    [JsonStringEnumMemberName("paging")]
    Paging,

    /// <summary>EJ2's pin-row.</summary>
    [JsonStringEnumMemberName("pin-row")]
    PinRow,

    /// <summary>EJ2's print.</summary>
    [JsonStringEnumMemberName("print")]
    Print,

    /// <summary>EJ2's refresh.</summary>
    [JsonStringEnumMemberName("refresh")]
    Refresh,

    /// <summary>EJ2's refresh-aggregate-on-save.</summary>
    [JsonStringEnumMemberName("refresh-aggregate-on-save")]
    RefreshAggregateOnSave,

    /// <summary>EJ2's reorder.</summary>
    [JsonStringEnumMemberName("reorder")]
    Reorder,

    /// <summary>EJ2's rowdraganddrop.</summary>
    [JsonStringEnumMemberName("rowdraganddrop")]
    Rowdraganddrop,

    /// <summary>EJ2's save.</summary>
    [JsonStringEnumMemberName("save")]
    Save,

    /// <summary>EJ2's searching.</summary>
    [JsonStringEnumMemberName("searching")]
    Searching,

    /// <summary>EJ2's selection.</summary>
    [JsonStringEnumMemberName("selection")]
    Selection,

    /// <summary>EJ2's sorting.</summary>
    [JsonStringEnumMemberName("sorting")]
    Sorting,

    /// <summary>EJ2's stringfilterrequest.</summary>
    [JsonStringEnumMemberName("stringfilterrequest")]
    Stringfilterrequest,

    /// <summary>EJ2's ungrouping.</summary>
    [JsonStringEnumMemberName("ungrouping")]
    Ungrouping,

    /// <summary>EJ2's unpin-row.</summary>
    [JsonStringEnumMemberName("unpin-row")]
    UnpinRow,

    /// <summary>EJ2's virtualscroll.</summary>
    [JsonStringEnumMemberName("virtualscroll")]
    Virtualscroll,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridAggregateTemplateType>))]
public enum FusionTreeGridAggregateTemplateType
{
    /// <summary>EJ2's Footer.</summary>
    [JsonStringEnumMemberName("Footer")]
    Footer,

    /// <summary>EJ2's GroupCaption.</summary>
    [JsonStringEnumMemberName("GroupCaption")]
    GroupCaption,

    /// <summary>EJ2's GroupFooter.</summary>
    [JsonStringEnumMemberName("GroupFooter")]
    GroupFooter,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridBorderLineStyle>))]
public enum FusionTreeGridBorderLineStyle
{
    /// <summary>EJ2's Thick.</summary>
    [JsonStringEnumMemberName("Thick")]
    Thick,

    /// <summary>EJ2's Thin.</summary>
    [JsonStringEnumMemberName("Thin")]
    Thin,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridCellSelectionMode>))]
public enum FusionTreeGridCellSelectionMode
{
    /// <summary>EJ2's Box.</summary>
    [JsonStringEnumMemberName("Box")]
    Box,

    /// <summary>EJ2's BoxWithBorder.</summary>
    [JsonStringEnumMemberName("BoxWithBorder")]
    BoxWithBorder,

    /// <summary>EJ2's Flow.</summary>
    [JsonStringEnumMemberName("Flow")]
    Flow,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridCheckboxSelectionType>))]
public enum FusionTreeGridCheckboxSelectionType
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's ResetOnRowClick.</summary>
    [JsonStringEnumMemberName("ResetOnRowClick")]
    ResetOnRowClick,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridClipMode>))]
public enum FusionTreeGridClipMode
{
    /// <summary>EJ2's Clip.</summary>
    [JsonStringEnumMemberName("Clip")]
    Clip,

    /// <summary>EJ2's Ellipsis.</summary>
    [JsonStringEnumMemberName("Ellipsis")]
    Ellipsis,

    /// <summary>EJ2's EllipsisWithTooltip.</summary>
    [JsonStringEnumMemberName("EllipsisWithTooltip")]
    EllipsisWithTooltip,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridColumnMenuItems>))]
public enum FusionTreeGridColumnMenuItems
{
    /// <summary>EJ2's AutoFit.</summary>
    [JsonStringEnumMemberName("AutoFit")]
    AutoFit,

    /// <summary>EJ2's AutoFitAll.</summary>
    [JsonStringEnumMemberName("AutoFitAll")]
    AutoFitAll,

    /// <summary>EJ2's ColumnChooser.</summary>
    [JsonStringEnumMemberName("ColumnChooser")]
    ColumnChooser,

    /// <summary>EJ2's Filter.</summary>
    [JsonStringEnumMemberName("Filter")]
    Filter,

    /// <summary>EJ2's Group.</summary>
    [JsonStringEnumMemberName("Group")]
    Group,

    /// <summary>EJ2's SortAscending.</summary>
    [JsonStringEnumMemberName("SortAscending")]
    SortAscending,

    /// <summary>EJ2's SortDescending.</summary>
    [JsonStringEnumMemberName("SortDescending")]
    SortDescending,

    /// <summary>EJ2's Ungroup.</summary>
    [JsonStringEnumMemberName("Ungroup")]
    Ungroup,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridColumnQueryModeType>))]
public enum FusionTreeGridColumnQueryModeType
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's ExcludeHidden.</summary>
    [JsonStringEnumMemberName("ExcludeHidden")]
    ExcludeHidden,

    /// <summary>EJ2's Schema.</summary>
    [JsonStringEnumMemberName("Schema")]
    Schema,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridCommandButtonType>))]
public enum FusionTreeGridCommandButtonType
{
    /// <summary>EJ2's Cancel.</summary>
    [JsonStringEnumMemberName("Cancel")]
    Cancel,

    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's Edit.</summary>
    [JsonStringEnumMemberName("Edit")]
    Edit,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Save.</summary>
    [JsonStringEnumMemberName("Save")]
    Save,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridContentType>))]
public enum FusionTreeGridContentType
{
    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's PageNumber.</summary>
    [JsonStringEnumMemberName("PageNumber")]
    PageNumber,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridContextMenuItems>))]
public enum FusionTreeGridContextMenuItems
{
    /// <summary>EJ2's AddRow.</summary>
    [JsonStringEnumMemberName("AddRow")]
    AddRow,

    /// <summary>EJ2's AutoFit.</summary>
    [JsonStringEnumMemberName("AutoFit")]
    AutoFit,

    /// <summary>EJ2's AutoFitAll.</summary>
    [JsonStringEnumMemberName("AutoFitAll")]
    AutoFitAll,

    /// <summary>EJ2's Cancel.</summary>
    [JsonStringEnumMemberName("Cancel")]
    Cancel,

    /// <summary>EJ2's CsvExport.</summary>
    [JsonStringEnumMemberName("CsvExport")]
    CsvExport,

    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's Edit.</summary>
    [JsonStringEnumMemberName("Edit")]
    Edit,

    /// <summary>EJ2's ExcelExport.</summary>
    [JsonStringEnumMemberName("ExcelExport")]
    ExcelExport,

    /// <summary>EJ2's FirstPage.</summary>
    [JsonStringEnumMemberName("FirstPage")]
    FirstPage,

    /// <summary>EJ2's Indent.</summary>
    [JsonStringEnumMemberName("Indent")]
    Indent,

    /// <summary>EJ2's LastPage.</summary>
    [JsonStringEnumMemberName("LastPage")]
    LastPage,

    /// <summary>EJ2's NextPage.</summary>
    [JsonStringEnumMemberName("NextPage")]
    NextPage,

    /// <summary>EJ2's Outdent.</summary>
    [JsonStringEnumMemberName("Outdent")]
    Outdent,

    /// <summary>EJ2's PdfExport.</summary>
    [JsonStringEnumMemberName("PdfExport")]
    PdfExport,

    /// <summary>EJ2's PrevPage.</summary>
    [JsonStringEnumMemberName("PrevPage")]
    PrevPage,

    /// <summary>EJ2's Save.</summary>
    [JsonStringEnumMemberName("Save")]
    Save,

    /// <summary>EJ2's SortAscending.</summary>
    [JsonStringEnumMemberName("SortAscending")]
    SortAscending,

    /// <summary>EJ2's SortDescending.</summary>
    [JsonStringEnumMemberName("SortDescending")]
    SortDescending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridCopyHierarchyType>))]
public enum FusionTreeGridCopyHierarchyType
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Child.</summary>
    [JsonStringEnumMemberName("Child")]
    Child,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Parent.</summary>
    [JsonStringEnumMemberName("Parent")]
    Parent,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridDialogEffect>))]
public enum FusionTreeGridDialogEffect
{
    /// <summary>EJ2's Fade.</summary>
    [JsonStringEnumMemberName("Fade")]
    Fade,

    /// <summary>EJ2's FadeZoom.</summary>
    [JsonStringEnumMemberName("FadeZoom")]
    FadeZoom,

    /// <summary>EJ2's FlipLeftDown.</summary>
    [JsonStringEnumMemberName("FlipLeftDown")]
    FlipLeftDown,

    /// <summary>EJ2's FlipLeftUp.</summary>
    [JsonStringEnumMemberName("FlipLeftUp")]
    FlipLeftUp,

    /// <summary>EJ2's FlipRightDown.</summary>
    [JsonStringEnumMemberName("FlipRightDown")]
    FlipRightDown,

    /// <summary>EJ2's FlipRightUp.</summary>
    [JsonStringEnumMemberName("FlipRightUp")]
    FlipRightUp,

    /// <summary>EJ2's FlipXDown.</summary>
    [JsonStringEnumMemberName("FlipXDown")]
    FlipXDown,

    /// <summary>EJ2's FlipXUp.</summary>
    [JsonStringEnumMemberName("FlipXUp")]
    FlipXUp,

    /// <summary>EJ2's FlipYLeft.</summary>
    [JsonStringEnumMemberName("FlipYLeft")]
    FlipYLeft,

    /// <summary>EJ2's FlipYRight.</summary>
    [JsonStringEnumMemberName("FlipYRight")]
    FlipYRight,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideBottom.</summary>
    [JsonStringEnumMemberName("SlideBottom")]
    SlideBottom,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideTop.</summary>
    [JsonStringEnumMemberName("SlideTop")]
    SlideTop,

    /// <summary>EJ2's Zoom.</summary>
    [JsonStringEnumMemberName("Zoom")]
    Zoom,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridDisplayMode>))]
public enum FusionTreeGridDisplayMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Overflow.</summary>
    [JsonStringEnumMemberName("Overflow")]
    Overflow,

    /// <summary>EJ2's Toolbar.</summary>
    [JsonStringEnumMemberName("Toolbar")]
    Toolbar,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridEditMode>))]
public enum FusionTreeGridEditMode
{
    /// <summary>EJ2's Batch.</summary>
    [JsonStringEnumMemberName("Batch")]
    Batch,

    /// <summary>EJ2's Cell.</summary>
    [JsonStringEnumMemberName("Cell")]
    Cell,

    /// <summary>EJ2's Dialog.</summary>
    [JsonStringEnumMemberName("Dialog")]
    Dialog,

    /// <summary>EJ2's Row.</summary>
    [JsonStringEnumMemberName("Row")]
    Row,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridExcelBorderLineStyle>))]
public enum FusionTreeGridExcelBorderLineStyle
{
    /// <summary>EJ2's thick.</summary>
    [JsonStringEnumMemberName("thick")]
    Thick,

    /// <summary>EJ2's thin.</summary>
    [JsonStringEnumMemberName("thin")]
    Thin,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridExcelHAlign>))]
public enum FusionTreeGridExcelHAlign
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Fill.</summary>
    [JsonStringEnumMemberName("Fill")]
    Fill,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridExcelVAlign>))]
public enum FusionTreeGridExcelVAlign
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Justify.</summary>
    [JsonStringEnumMemberName("Justify")]
    Justify,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridExportType>))]
public enum FusionTreeGridExportType
{
    /// <summary>EJ2's AllPages.</summary>
    [JsonStringEnumMemberName("AllPages")]
    AllPages,

    /// <summary>EJ2's CurrentPage.</summary>
    [JsonStringEnumMemberName("CurrentPage")]
    CurrentPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridFilterBarMode>))]
public enum FusionTreeGridFilterBarMode
{
    /// <summary>EJ2's Immediate.</summary>
    [JsonStringEnumMemberName("Immediate")]
    Immediate,

    /// <summary>EJ2's OnEnter.</summary>
    [JsonStringEnumMemberName("OnEnter")]
    OnEnter,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridFilterType>))]
public enum FusionTreeGridFilterType
{
    /// <summary>EJ2's CheckBox.</summary>
    [JsonStringEnumMemberName("CheckBox")]
    CheckBox,

    /// <summary>EJ2's Excel.</summary>
    [JsonStringEnumMemberName("Excel")]
    Excel,

    /// <summary>EJ2's FilterBar.</summary>
    [JsonStringEnumMemberName("FilterBar")]
    FilterBar,

    /// <summary>EJ2's Menu.</summary>
    [JsonStringEnumMemberName("Menu")]
    Menu,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridFreeze>))]
public enum FusionTreeGridFreeze
{
    /// <summary>EJ2's Fixed.</summary>
    [JsonStringEnumMemberName("Fixed")]
    Fixed,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridGridLine>))]
public enum FusionTreeGridGridLine
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridHierarchyGridPrintMode>))]
public enum FusionTreeGridHierarchyGridPrintMode
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's Expanded.</summary>
    [JsonStringEnumMemberName("Expanded")]
    Expanded,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridIconPosition>))]
public enum FusionTreeGridIconPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridIndicatorType>))]
public enum FusionTreeGridIndicatorType
{
    /// <summary>EJ2's Shimmer.</summary>
    [JsonStringEnumMemberName("Shimmer")]
    Shimmer,

    /// <summary>EJ2's Spinner.</summary>
    [JsonStringEnumMemberName("Spinner")]
    Spinner,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridItemAlign>))]
public enum FusionTreeGridItemAlign
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridItemType>))]
public enum FusionTreeGridItemType
{
    /// <summary>EJ2's Button.</summary>
    [JsonStringEnumMemberName("Button")]
    Button,

    /// <summary>EJ2's Input.</summary>
    [JsonStringEnumMemberName("Input")]
    Input,

    /// <summary>EJ2's Separator.</summary>
    [JsonStringEnumMemberName("Separator")]
    Separator,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridMenuOpenType>))]
public enum FusionTreeGridMenuOpenType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's Hover.</summary>
    [JsonStringEnumMemberName("Hover")]
    Hover,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridMultipleExportType>))]
public enum FusionTreeGridMultipleExportType
{
    /// <summary>EJ2's AppendToSheet.</summary>
    [JsonStringEnumMemberName("AppendToSheet")]
    AppendToSheet,

    /// <summary>EJ2's NewSheet.</summary>
    [JsonStringEnumMemberName("NewSheet")]
    NewSheet,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridMultiplePdfExportType>))]
public enum FusionTreeGridMultiplePdfExportType
{
    /// <summary>EJ2's AppendToPage.</summary>
    [JsonStringEnumMemberName("AppendToPage")]
    AppendToPage,

    /// <summary>EJ2's NewPage.</summary>
    [JsonStringEnumMemberName("NewPage")]
    NewPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridOverflowOption>))]
public enum FusionTreeGridOverflowOption
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Show.</summary>
    [JsonStringEnumMemberName("Show")]
    Show,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridPageOrientation>))]
public enum FusionTreeGridPageOrientation
{
    /// <summary>EJ2's Landscape.</summary>
    [JsonStringEnumMemberName("Landscape")]
    Landscape,

    /// <summary>EJ2's Portrait.</summary>
    [JsonStringEnumMemberName("Portrait")]
    Portrait,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridPageSizeMode>))]
public enum FusionTreeGridPageSizeMode
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's Root.</summary>
    [JsonStringEnumMemberName("Root")]
    Root,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridPdfDashStyle>))]
public enum FusionTreeGridPdfDashStyle
{
    /// <summary>EJ2's Dash.</summary>
    [JsonStringEnumMemberName("Dash")]
    Dash,

    /// <summary>EJ2's DashDot.</summary>
    [JsonStringEnumMemberName("DashDot")]
    DashDot,

    /// <summary>EJ2's DashDotDot.</summary>
    [JsonStringEnumMemberName("DashDotDot")]
    DashDotDot,

    /// <summary>EJ2's Dot.</summary>
    [JsonStringEnumMemberName("Dot")]
    Dot,

    /// <summary>EJ2's Solid.</summary>
    [JsonStringEnumMemberName("Solid")]
    Solid,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridPdfHAlign>))]
public enum FusionTreeGridPdfHAlign
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Justify.</summary>
    [JsonStringEnumMemberName("Justify")]
    Justify,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridPdfPageNumberType>))]
public enum FusionTreeGridPdfPageNumberType
{
    /// <summary>EJ2's Arabic.</summary>
    [JsonStringEnumMemberName("Arabic")]
    Arabic,

    /// <summary>EJ2's LowerLatin.</summary>
    [JsonStringEnumMemberName("LowerLatin")]
    LowerLatin,

    /// <summary>EJ2's LowerRoman.</summary>
    [JsonStringEnumMemberName("LowerRoman")]
    LowerRoman,

    /// <summary>EJ2's Numeric.</summary>
    [JsonStringEnumMemberName("Numeric")]
    Numeric,

    /// <summary>EJ2's UpperLatin.</summary>
    [JsonStringEnumMemberName("UpperLatin")]
    UpperLatin,

    /// <summary>EJ2's UpperRoman.</summary>
    [JsonStringEnumMemberName("UpperRoman")]
    UpperRoman,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridPdfPageSize>))]
public enum FusionTreeGridPdfPageSize
{
    /// <summary>EJ2's A0.</summary>
    [JsonStringEnumMemberName("A0")]
    A0,

    /// <summary>EJ2's A1.</summary>
    [JsonStringEnumMemberName("A1")]
    A1,

    /// <summary>EJ2's A2.</summary>
    [JsonStringEnumMemberName("A2")]
    A2,

    /// <summary>EJ2's A3.</summary>
    [JsonStringEnumMemberName("A3")]
    A3,

    /// <summary>EJ2's A4.</summary>
    [JsonStringEnumMemberName("A4")]
    A4,

    /// <summary>EJ2's A5.</summary>
    [JsonStringEnumMemberName("A5")]
    A5,

    /// <summary>EJ2's A6.</summary>
    [JsonStringEnumMemberName("A6")]
    A6,

    /// <summary>EJ2's A7.</summary>
    [JsonStringEnumMemberName("A7")]
    A7,

    /// <summary>EJ2's A8.</summary>
    [JsonStringEnumMemberName("A8")]
    A8,

    /// <summary>EJ2's A9.</summary>
    [JsonStringEnumMemberName("A9")]
    A9,

    /// <summary>EJ2's Archa.</summary>
    [JsonStringEnumMemberName("Archa")]
    Archa,

    /// <summary>EJ2's Archb.</summary>
    [JsonStringEnumMemberName("Archb")]
    Archb,

    /// <summary>EJ2's Archc.</summary>
    [JsonStringEnumMemberName("Archc")]
    Archc,

    /// <summary>EJ2's Archd.</summary>
    [JsonStringEnumMemberName("Archd")]
    Archd,

    /// <summary>EJ2's Arche.</summary>
    [JsonStringEnumMemberName("Arche")]
    Arche,

    /// <summary>EJ2's B0.</summary>
    [JsonStringEnumMemberName("B0")]
    B0,

    /// <summary>EJ2's B1.</summary>
    [JsonStringEnumMemberName("B1")]
    B1,

    /// <summary>EJ2's B2.</summary>
    [JsonStringEnumMemberName("B2")]
    B2,

    /// <summary>EJ2's B3.</summary>
    [JsonStringEnumMemberName("B3")]
    B3,

    /// <summary>EJ2's B4.</summary>
    [JsonStringEnumMemberName("B4")]
    B4,

    /// <summary>EJ2's B5.</summary>
    [JsonStringEnumMemberName("B5")]
    B5,

    /// <summary>EJ2's Flsa.</summary>
    [JsonStringEnumMemberName("Flsa")]
    Flsa,

    /// <summary>EJ2's HalfLetter.</summary>
    [JsonStringEnumMemberName("HalfLetter")]
    HalfLetter,

    /// <summary>EJ2's Ledger.</summary>
    [JsonStringEnumMemberName("Ledger")]
    Ledger,

    /// <summary>EJ2's Legal.</summary>
    [JsonStringEnumMemberName("Legal")]
    Legal,

    /// <summary>EJ2's Letter.</summary>
    [JsonStringEnumMemberName("Letter")]
    Letter,

    /// <summary>EJ2's Letter11x17.</summary>
    [JsonStringEnumMemberName("Letter11x17")]
    Letter11x17,

    /// <summary>EJ2's Note.</summary>
    [JsonStringEnumMemberName("Note")]
    Note,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridPdfVAlign>))]
public enum FusionTreeGridPdfVAlign
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Middle.</summary>
    [JsonStringEnumMemberName("Middle")]
    Middle,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridResizeHandles>))]
public enum FusionTreeGridResizeHandles
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's East.</summary>
    [JsonStringEnumMemberName("East")]
    East,

    /// <summary>EJ2's North.</summary>
    [JsonStringEnumMemberName("North")]
    North,

    /// <summary>EJ2's NorthEast.</summary>
    [JsonStringEnumMemberName("NorthEast")]
    NorthEast,

    /// <summary>EJ2's NorthWest.</summary>
    [JsonStringEnumMemberName("NorthWest")]
    NorthWest,

    /// <summary>EJ2's South.</summary>
    [JsonStringEnumMemberName("South")]
    South,

    /// <summary>EJ2's SouthEast.</summary>
    [JsonStringEnumMemberName("SouthEast")]
    SouthEast,

    /// <summary>EJ2's SouthWest.</summary>
    [JsonStringEnumMemberName("SouthWest")]
    SouthWest,

    /// <summary>EJ2's West.</summary>
    [JsonStringEnumMemberName("West")]
    West,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridRowPosition>))]
public enum FusionTreeGridRowPosition
{
    /// <summary>EJ2's Above.</summary>
    [JsonStringEnumMemberName("Above")]
    Above,

    /// <summary>EJ2's Below.</summary>
    [JsonStringEnumMemberName("Below")]
    Below,

    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Child.</summary>
    [JsonStringEnumMemberName("Child")]
    Child,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridSelectionMode>))]
public enum FusionTreeGridSelectionMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Cell.</summary>
    [JsonStringEnumMemberName("Cell")]
    Cell,

    /// <summary>EJ2's Row.</summary>
    [JsonStringEnumMemberName("Row")]
    Row,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridSelectionType>))]
public enum FusionTreeGridSelectionType
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridSortDirection>))]
public enum FusionTreeGridSortDirection
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,
}

/// <summary>Defines enumerable toolbar items for programmatic access.</summary>
public enum FusionTreeGridToolbarItem
{
    /// <summary>EJ2's 0.</summary>
    Add = 0,

    /// <summary>EJ2's 4.</summary>
    Cancel = 4,

    /// <summary>EJ2's 7.</summary>
    CollapseAll = 7,

    /// <summary>EJ2's 10.</summary>
    CsvExport = 10,

    /// <summary>EJ2's 3.</summary>
    Delete = 3,

    /// <summary>EJ2's 1.</summary>
    Edit = 1,

    /// <summary>EJ2's 8.</summary>
    ExcelExport = 8,

    /// <summary>EJ2's 6.</summary>
    ExpandAll = 6,

    /// <summary>EJ2's 9.</summary>
    PdfExport = 9,

    /// <summary>EJ2's 11.</summary>
    Print = 11,

    /// <summary>EJ2's 12.</summary>
    RowIndent = 12,

    /// <summary>EJ2's 13.</summary>
    RowOutdent = 13,

    /// <summary>EJ2's 5.</summary>
    Search = 5,

    /// <summary>EJ2's 2.</summary>
    Update = 2,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridType>))]
public enum FusionTreeGridType
{
    /// <summary>EJ2's Average.</summary>
    [JsonStringEnumMemberName("Average")]
    Average,

    /// <summary>EJ2's Count.</summary>
    [JsonStringEnumMemberName("Count")]
    Count,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's FalseCount.</summary>
    [JsonStringEnumMemberName("FalseCount")]
    FalseCount,

    /// <summary>EJ2's Max.</summary>
    [JsonStringEnumMemberName("Max")]
    Max,

    /// <summary>EJ2's Min.</summary>
    [JsonStringEnumMemberName("Min")]
    Min,

    /// <summary>EJ2's Sum.</summary>
    [JsonStringEnumMemberName("Sum")]
    Sum,

    /// <summary>EJ2's TrueCount.</summary>
    [JsonStringEnumMemberName("TrueCount")]
    TrueCount,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTreeGridWrapMode>))]
public enum FusionTreeGridWrapMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Content.</summary>
    [JsonStringEnumMemberName("Content")]
    Content,

    /// <summary>EJ2's Header.</summary>
    [JsonStringEnumMemberName("Header")]
    Header,
}
