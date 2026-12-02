using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A grid: EJ2's Grid, rows of data a person sorts, filters, pages, selects and edits.
/// </summary>
[Mirrors("@syncfusion/ej2-grids", "Grid")]
public sealed class FusionGrid : FusionComponent
{
    /// <summary>Triggers when Grid actions such as sorting, filtering, paging, grouping etc., starts.</summary>
    public Event<ActionBeginEventArgs> ActionBegin => Event<ActionBeginEventArgs>();

    /// <summary>Triggers when Grid actions such as sorting, filtering, paging, grouping etc.</summary>
    public Event<ActionCompleteEventArgs> ActionComplete => Event<ActionCompleteEventArgs>();

    /// <summary>Triggers when any Grid action failed to achieve the desired results.</summary>
    public Event<FailureEventArgs> ActionFailure => Event<FailureEventArgs>();

    /// <summary>Mirrors EJ2's adaptiveDlgTarget.</summary>
    public HTEle AdaptiveDlgTarget => LiveObject<HTEle>();

    /// <summary>One of the adaptiveUIMode enumeration that specifies the Adaptive Mode.</summary>
    public Property<FusionGridAdaptiveMode> AdaptiveUIMode => Property<FusionGridAdaptiveMode>();

    /// <summary>Adds a new record to the Grid.</summary>
    public void AddRecord<TRow>(Arg<TRow> data, Arg<int> index) => Method([data, index]);

    /// <summary>Adds a new record to the Grid.</summary>
    public void AddRecord<TRow>(Arg<TRow> data) => Method([data]);

    /// <summary>Adds a new record to the Grid.</summary>
    public void AddRecord() => Method();

    /// <summary>Adds a new record (and saves it) and resolves when done.</summary>
    public void AddRecordAsync<TRow>(Arg<TRow> data, Arg<int> index) => MethodAsync([data, index]);

    /// <summary>Adds a new record (and saves it) and resolves when done.</summary>
    public void AddRecordAsync<TRow>(Arg<TRow> data) => MethodAsync([data]);

    /// <summary>Adds a new record (and saves it) and resolves when done.</summary>
    public void AddRecordAsync() => MethodAsync();

    /// <summary>Mirrors EJ2's addShimmerEffect.</summary>
    public void AddShimmerEffect() => Method();

    /// <summary>Configures the Grid aggregate rows.</summary>
    public LiveObjects<AggregateRowModel> Aggregates => LiveObjects<AggregateRowModel>();

    /// <summary>If allowExcelExport set to true, then it will allow the user to export grid to Excel file.</summary>
    public Property<bool> AllowExcelExport => Property<bool>();

    /// <summary>If allowFiltering set to true the filter bar will be displayed.</summary>
    public Property<bool> AllowFiltering => Property<bool>();

    /// <summary>If allowGrouping set to true, then it will allow the user to dynamically group or ungroup columns.</summary>
    public Property<bool> AllowGrouping => Property<bool>();

    /// <summary>Enables or disables the key board interaction of Grid.</summary>
    public Property<bool> AllowKeyboard => Property<bool>();

    /// <summary>If allowMultiSorting set to true, then it will allow the user to sort multiple column in the grid.</summary>
    public Property<bool> AllowMultiSorting => Property<bool>();

    /// <summary>If allowPaging is set to true, the pager renders at the footer of the Grid.</summary>
    public Property<bool> AllowPaging => Property<bool>();

    /// <summary>If allowPdfExport set to true, then it will allow the user to export grid to Pdf file.</summary>
    public Property<bool> AllowPdfExport => Property<bool>();

    /// <summary>If allowReordering is set to true, Grid columns can be reordered.</summary>
    public Property<bool> AllowReordering => Property<bool>();

    /// <summary>If allowResizing is set to true, Grid columns can be resized.</summary>
    public Property<bool> AllowResizing => Property<bool>();

    /// <summary>If allowRowDragAndDrop is set to true, you can drag and drop grid rows at another grid.</summary>
    public Property<bool> AllowRowDragAndDrop => Property<bool>();

    /// <summary>If allowSelection is set to true, it allows selection of (highlight row) Grid records by clicking it.</summary>
    public Property<bool> AllowSelection => Property<bool>();

    /// <summary>If allowSorting is set to true, it allows sorting of grid records when column header is clicked.</summary>
    public Property<bool> AllowSorting => Property<bool>();

    /// <summary>If allowTextWrap set to true, then text content will wrap to the next line when its text content exceeds the width of the Column Cells.</summary>
    public Property<bool> AllowTextWrap => Property<bool>();

    /// <summary>If autoFit set to true, then it will auto fit the columns based on given width.</summary>
    public Property<bool> AutoFit => Property<bool>();

    /// <summary>Changes the column width to automatically fit its content to ensure that the width shows the content without wrapping/hiding.</summary>
    public void AutoFitColumns(Arg<Field> fieldNames, Arg<int> startRowIndex, Arg<int> endRowIndex) => Method([fieldNames, startRowIndex, endRowIndex]);

    /// <summary>Changes the column width to automatically fit its content to ensure that the width shows the content without wrapping/hiding.</summary>
    public void AutoFitColumns(Arg<Field> fieldNames, Arg<int> startRowIndex) => Method([fieldNames, startRowIndex]);

    /// <summary>Changes the column width to automatically fit its content to ensure that the width shows the content without wrapping/hiding.</summary>
    public void AutoFitColumns(Arg<Field> fieldNames) => Method([fieldNames]);

    /// <summary>Changes the column width to automatically fit its content to ensure that the width shows the content without wrapping/hiding.</summary>
    public void AutoFitColumns() => Method();

    /// <summary>Triggers when records are added in batch mode.</summary>
    public Event<BatchAddArgs> BatchAdd => Event<BatchAddArgs>();

    /// <summary>Apply the changes to the Grid in one batch after 50ms without refreshing the rows.</summary>
    public void BatchAsyncUpdate<TRow>(Arg<FusionGridBatchChanges<TRow>> changes) => Method([changes]);

    /// <summary>Triggers when cancel the batch edit changes batch mode.</summary>
    public Event<BatchCancelArgs> BatchCancel => Event<BatchCancelArgs>();

    /// <summary>Triggers when records are deleted in batch mode.</summary>
    public Event<BatchDeleteArgs> BatchDelete => Event<BatchDeleteArgs>();

    /// <summary>Apply the changes to the Grid without refreshing the rows.</summary>
    public void BatchUpdate<TRow>(Arg<FusionGridBatchChanges<TRow>> changes) => Method([changes]);

    /// <summary>Triggers before Grid autoFill action.</summary>
    public Event<BeforeAutoFillEventArgs> BeforeAutoFill => Event<BeforeAutoFillEventArgs>();

    /// <summary>Triggers before records are added in batch mode.</summary>
    public Event<BeforeBatchAddArgs> BeforeBatchAdd => Event<BeforeBatchAddArgs>();

    /// <summary>Triggers before records are deleted in batch mode.</summary>
    public Event<BeforeBatchDeleteArgs> BeforeBatchDelete => Event<BeforeBatchDeleteArgs>();

    /// <summary>Triggers before records are saved in batch mode.</summary>
    public Event<BeforeBatchSaveArgs> BeforeBatchSave => Event<BeforeBatchSaveArgs>();

    /// <summary>Triggers before Grid copy action.</summary>
    public Event<BeforeCopyEventArgs> BeforeCopy => Event<BeforeCopyEventArgs>();

    /// <summary>Event triggered before the custom filter dialog is opened.</summary>
    public Event<BeforeCustomFilterOpenEventArgs> BeforeCustomFilterOpen => Event<BeforeCustomFilterOpenEventArgs>();

    /// <summary>Triggers before data is bound to Grid.</summary>
    public Event<BeforeDataBoundArgs> BeforeDataBound => Event<BeforeDataBoundArgs>();

    /// <summary>Event triggered before a detail template row is removed from the DOM.</summary>
    public Event<BeforeDetailTemplateDetachEventArgs> BeforeDetailTemplateDetach => Event<BeforeDetailTemplateDetachEventArgs>();

    /// <summary>Triggers before Grid data is exported to Excel file.</summary>
    public Event<BeforeExcelExportEventArgs> BeforeExcelExport => Event<BeforeExcelExportEventArgs>();

    /// <summary>Triggers before adaptive filter and sort dialogs open.</summary>
    public Event<AdaptiveDialogEventArgs> BeforeOpenAdaptiveDialog => Event<AdaptiveDialogEventArgs>();

    /// <summary>Triggers before the columnChooser open.</summary>
    public Event<ColumnChooserEventArgs> BeforeOpenColumnChooser => Event<ColumnChooserEventArgs>();

    /// <summary>Triggers before Grid paste action.</summary>
    public Event<BeforePasteEventArgs> BeforePaste => Event<BeforePasteEventArgs>();

    /// <summary>Triggers before Grid data is exported to PDF document.</summary>
    public Event<BeforePdfExportEventArgs> BeforePdfExport => Event<BeforePdfExportEventArgs>();

    /// <summary>Triggers before the print action starts.</summary>
    public Event<PrintEventArgs> BeforePrint => Event<PrintEventArgs>();

    /// <summary>Triggers before the record is to be edit.</summary>
    public Event<BeginEditArgs> BeginEdit => Event<BeginEditArgs>();

    /// <summary>Calculates the page size by parent element height.</summary>
    public MethodResult<double> CalculatePageSizeByParentHeight(Arg<double> containerHeight) => Method<double>([containerHeight]);

    /// <summary>Calculates the page size by parent element height.</summary>
    public MethodResult<double> CalculatePageSizeByParentHeight(Arg<string> containerHeight) => Method<double>([containerHeight]);

    /// <summary>Triggers when a particular selected cell is deselected.</summary>
    public Event<CellDeselectEventArgs> CellDeselected => Event<CellDeselectEventArgs>();

    /// <summary>Triggers before the selected cell is deselecting.</summary>
    public Event<CellDeselectEventArgs> CellDeselecting => Event<CellDeselectEventArgs>();

    /// <summary>Triggers when the cell is being edited.</summary>
    public Event<CellEditArgs> CellEdit => Event<CellEditArgs>();

    /// <summary>Triggers when the cell is being saved.</summary>
    public Event<CellSaveArgs> CellSave => Event<CellSaveArgs>();

    /// <summary>Triggers after the cell is saved.</summary>
    public Event<CellSaveArgs> CellSaved => Event<CellSaveArgs>();

    /// <summary>Triggers after a cell is selected.</summary>
    public Event<CellSelectEventArgs> CellSelected => Event<CellSelectEventArgs>();

    /// <summary>Triggers before any cell selection occurs.</summary>
    public Event<CellSelectingEventArgs> CellSelecting => Event<CellSelectingEventArgs>();

    /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
    public void ChangeDataSource<TRow>(Arg<FusionGridDataResult<TRow>> dataSource, Arg<IReadOnlyList<string>> columns, Arg<TRow> properties) => Method([dataSource, columns, properties]);

    /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
    public void ChangeDataSource<TRow>(Arg<IReadOnlyList<TRow>> dataSource, Arg<IReadOnlyList<string>> columns, Arg<TRow> properties) => Method([dataSource, columns, properties]);

    /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
    public void ChangeDataSource<TRow>(Arg<FusionGridDataResult<TRow>> dataSource, Arg<IReadOnlyList<string>> columns) => Method([dataSource, columns]);

    /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
    public void ChangeDataSource<TRow>(Arg<IReadOnlyList<TRow>> dataSource, Arg<IReadOnlyList<string>> columns) => Method([dataSource, columns]);

    /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
    public void ChangeDataSource<TRow>(Arg<FusionGridDataResult<TRow>> dataSource) => Method([dataSource]);

    /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
    public void ChangeDataSource<TRow>(Arg<IReadOnlyList<TRow>> dataSource) => Method([dataSource]);

    /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
    public void ChangeDataSource() => Method();

    /// <summary>Triggers when the check box state change in checkbox column.</summary>
    public Event<CheckBoxChangeEventArgs> CheckBoxChange => Event<CheckBoxChangeEventArgs>();

    /// <summary>Defines Grid options to render child Grid.</summary>
    public GridModel ChildGrid => LiveObject<GridModel>();

    /// <summary>Deselects the currently selected cells.</summary>
    public void ClearCellSelection() => Method();

    /// <summary>Clears all the filtered rows of the Grid.</summary>
    public void ClearFiltering(Arg<IReadOnlyList<string>> fields) => Method([fields]);

    /// <summary>Clears all the filtered rows of the Grid.</summary>
    public void ClearFiltering() => Method();

    /// <summary>Clears filters (optionally for specific fields) and resolves when done.</summary>
    public void ClearFilteringAsync(Arg<IReadOnlyList<string>> fields) => MethodAsync([fields]);

    /// <summary>Clears filters (optionally for specific fields) and resolves when done.</summary>
    public void ClearFilteringAsync() => MethodAsync();

    /// <summary>Clears all the grouped columns of the Grid.</summary>
    public void ClearGrouping() => Method();

    /// <summary>Clears all grouped columns and resolves when done.</summary>
    public void ClearGroupingAsync() => MethodAsync();

    /// <summary>Deselects the currently selected rows.</summary>
    public void ClearRowSelection() => Method();

    /// <summary>Deselects the current selected rows and cells.</summary>
    public void ClearSelection() => Method();

    /// <summary>Clears all the sorted columns of the Grid.</summary>
    public void ClearSorting() => Method();

    /// <summary>Clears all sorted columns and resolves when done.</summary>
    public void ClearSortingAsync() => MethodAsync();

    /// <summary>Defines the mode of clip.</summary>
    public Property<FusionGridClipMode> ClipMode => Property<FusionGridClipMode>();

    /// <summary>clipboardModule is used to handle Grid copy action.</summary>
    public Clipboard ClipboardModule => LiveObject<Clipboard>();

    /// <summary>Cancels edited state.</summary>
    public void CloseEdit() => Method();

    /// <summary>Configures the column chooser in the Grid.</summary>
    public ColumnChooserSettingsModel ColumnChooserSettings => LiveObject<ColumnChooserSettingsModel>();

    /// <summary>Triggers when the grid actions such as Sorting, Paging, Grouping etc., are done to get column dataSource.</summary>
    public Event<ColumnDataStateChangeEventArgs> ColumnDataStateChange => Event<ColumnDataStateChangeEventArgs>();

    /// <summary>Triggers when a selected column is deselected.</summary>
    public Event<ColumnDeselectEventArgs> ColumnDeselected => Event<ColumnDeselectEventArgs>();

    /// <summary>Triggers before deselecting the selected column.</summary>
    public Event<ColumnDeselectEventArgs> ColumnDeselecting => Event<ColumnDeselectEventArgs>();

    /// <summary>Triggers when column header element is dragged (moved) continuously.</summary>
    public Event<ColumnDragEventArgs> ColumnDrag => Event<ColumnDragEventArgs>();

    /// <summary>Triggers when column header element drag (move) starts.</summary>
    public Event<ColumnDragEventArgs> ColumnDragStart => Event<ColumnDragEventArgs>();

    /// <summary>Triggers when a column header element is dropped on the target column.</summary>
    public Event<ColumnDragEventArgs> ColumnDrop => Event<ColumnDragEventArgs>();

    /// <summary>Triggers when click on column menu.</summary>
    public Event<MenuEventArgs> ColumnMenuClick => Event<MenuEventArgs>();

    /// <summary>Triggers before the column menu closes.</summary>
    public Event<ColumnMenuOpenEventArgs> ColumnMenuClose => Event<ColumnMenuOpenEventArgs>();

    /// <summary>columnMenuItems defines both built-in and custom column menu items.</summary>
    public LiveObjects<ColumnMenuItemModel> ColumnMenuItems => LiveObjects<ColumnMenuItemModel>(nullable: true);

    /// <summary>The columnMenuModule is used to manipulate column menu items and its action in the Grid.</summary>
    public ColumnMenu ColumnMenuModule => LiveObject<ColumnMenu>();

    /// <summary>Triggers before column menu opens.</summary>
    public Event<ColumnMenuOpenEventArgs> ColumnMenuOpen => Event<ColumnMenuOpenEventArgs>();

    /// <summary>columnQueryModeprovides options to retrive data from the datasource.Their types are All: It Retrives whole datasource.</summary>
    public Property<FusionGridColumnQueryModeType> ColumnQueryMode => Property<FusionGridColumnQueryModeType>();

    /// <summary>Triggers after a column is selected.</summary>
    public Event<ColumnSelectEventArgs> ColumnSelected => Event<ColumnSelectEventArgs>();

    /// <summary>Triggers before column selection occurs.</summary>
    public Event<ColumnSelectingEventArgs> ColumnSelecting => Event<ColumnSelectingEventArgs>();

    /// <summary>Triggers when command button is clicked.</summary>
    public Event<CommandClickEventArgs> CommandClick => Event<CommandClickEventArgs>();

    /// <summary>Triggers when click on context menu.</summary>
    public Event<ContextMenuClickEventArgs> ContextMenuClick => Event<ContextMenuClickEventArgs>();

    /// <summary>Triggers before the context menu closes.</summary>
    public Event<ContextMenuOpenEventArgs> ContextMenuClose => Event<ContextMenuOpenEventArgs>();

    /// <summary>contextMenuItems defines both built-in and custom context menu items.</summary>
    public LiveObjects<ContextMenuItemModel> ContextMenuItems => LiveObjects<ContextMenuItemModel>(nullable: true);

    /// <summary>The contextMenuModule is used to handle context menu items and its action in the Grid.</summary>
    public ContextMenu ContextMenuModule => LiveObject<ContextMenu>();

    /// <summary>Triggers before context menu opens.</summary>
    public Event<ContextMenuOpenEventArgs> ContextMenuOpen => Event<ContextMenuOpenEventArgs>();

    /// <summary>Copy the selected rows or cells data into clipboard.</summary>
    public void Copy(Arg<bool> withHeader) => Method([withHeader]);

    /// <summary>Copy the selected rows or cells data into clipboard.</summary>
    public void Copy() => Method();

    /// <summary>Defines the own class for the grid element.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>Export Grid data to CSV file.</summary>
    public void CsvExport<TRow>(Arg<FusionGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook> workbook, Arg<bool> isBlob) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook>)workbook, isBlob]);

    /// <summary>Export Grid data to CSV file.</summary>
    public void CsvExport<TRow>(Arg<FusionGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook> workbook) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook>)workbook]);

    /// <summary>Export Grid data to CSV file.</summary>
    public void CsvExport<TRow>(Arg<FusionGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

    /// <summary>Export Grid data to CSV file.</summary>
    public void CsvExport<TRow>(Arg<FusionGridExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

    /// <summary>Export Grid data to CSV file.</summary>
    public void CsvExport() => MethodAsync();

    /// <summary>Gets or sets the current action details.</summary>
    public ActionArgs CurrentAction => LiveObject<ActionArgs>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers when data source is populated in the Grid.</summary>
    public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

    /// <summary>Mirrors EJ2's dataReady.</summary>
    public void DataReady() => Method();

    /// <summary>It is used to render grid table rows.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>It is used to render grid table rows.</summary>
    public WriteOnly<FusionGridDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionGridDataResult<TRow>>(name: "dataSource");

    /// <summary>Triggers when the grid data is added, deleted and updated.</summary>
    public Event<DataSourceChangedEventArgs> DataSourceChanged => Event<DataSourceChangedEventArgs>();

    /// <summary>Triggers when the grid actions such as Sorting, Paging, Grouping etc., are done.</summary>
    public Event<DataStateChangeEventArgs> DataStateChange => Event<DataStateChangeEventArgs>();

    /// <summary>Delete a record with Given options.</summary>
    public void DeleteRecord<TRow>(Arg<Field> fieldname, Arg<TRow> data) => Method([fieldname, data]);

    /// <summary>Delete a record with Given options.</summary>
    public void DeleteRecord(Arg<Field> fieldname) => Method([fieldname]);

    /// <summary>Delete a record with Given options.</summary>
    public void DeleteRecord() => Method();

    /// <summary>Deletes a record and resolves when the delete action completes.</summary>
    public void DeleteRecordAsync<TRow>(Arg<Field> fieldname, Arg<TRow> data) => MethodAsync([fieldname, data]);

    /// <summary>Deletes a record and resolves when the delete action completes.</summary>
    public void DeleteRecordAsync(Arg<Field> fieldname) => MethodAsync([fieldname]);

    /// <summary>Deletes a record and resolves when the delete action completes.</summary>
    public void DeleteRecordAsync() => MethodAsync();

    /// <summary>Delete any visible row by TR element.</summary>
    public void DeleteRow(TypedSource<HTMLTableRowElement> tr) => Method([(Arg<HTMLTableRowElement>)tr]);

    /// <summary>Deletes a row using its HTML table row element and resolves when done.</summary>
    public void DeleteRowAsync(TypedSource<HTMLTableRowElement> tr) => MethodAsync([(Arg<HTMLTableRowElement>)tr]);

    /// <summary>Destroys the component (detaches/removes all event handlers, attributes, classes, and empties the component element).</summary>
    public void Destroy() => Method();

    /// <summary>Destroys the given template reference.</summary>
    public void DestroyTemplate<TRow>(Arg<IReadOnlyList<string>> propertyNames, Arg<TRow> index) => Method([propertyNames, index]);

    /// <summary>Destroys the given template reference.</summary>
    public void DestroyTemplate(Arg<IReadOnlyList<string>> propertyNames) => Method([propertyNames]);

    /// <summary>Destroys the given template reference.</summary>
    public void DestroyTemplate() => Method();

    /// <summary>Triggers when the component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Triggers before collapsing the detail row.</summary>
    public Event<DetailExpandCollapseArgs> DetailCollapse => Event<DetailExpandCollapseArgs>();

    /// <summary>Collapses all the detail rows of the Grid.</summary>
    public void DetailCollapseAll() => Method();

    /// <summary>Triggers after detail row expands.</summary>
    public Event<DetailDataBoundEventArgs> DetailDataBound => Event<DetailDataBoundEventArgs>();

    /// <summary>Triggers before expanding the detail row.</summary>
    public Event<DetailExpandCollapseArgs> DetailExpand => Event<DetailExpandCollapseArgs>();

    /// <summary>Expands all the detail rows of the Grid.</summary>
    public void DetailExpandAll() => Method();

    /// <summary>The detail template allows you to show or hide additional information about a particular row.</summary>
    public WriteOnly<string> DetailTemplate => WriteOnly<string>();

    /// <summary>The detail template allows you to show or hide additional information about a particular row.</summary>
    public Callback<DetailTemplateArgs, string> DetailTemplateCallback => Callback<DetailTemplateArgs, string>(name: "detailTemplate");

    /// <summary>Changes a particular cell into edited state based on the row index and field name provided in the batch mode.</summary>
    public void EditCell(Arg<int> index, Arg<Field> field) => Method([index, field]);

    /// <summary>The editModule is used to handle Grid content manipulation.</summary>
    public Edit EditModule => LiveObject<Edit>();

    /// <summary>Configures the edit settings.</summary>
    public EditSettingsModel EditSettings => LiveObject<EditSettingsModel>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTEle Element => LiveObject<HTEle>();

    /// <summary>The empty record template that renders customized element or text or image instead of displaying the empty record message in the grid.</summary>
    public WriteOnly<string> EmptyRecordTemplate => WriteOnly<string>();

    /// <summary>The empty record template that renders customized element or text or image instead of displaying the empty record message in the grid.</summary>
    public Callback<EmptyRecordTemplateArgs, string> EmptyRecordTemplateCallback => Callback<EmptyRecordTemplateArgs, string>(name: "emptyRecordTemplate");

    /// <summary>If enableAdaptiveUI set to true the grid filter, sort, and edit dialogs render adaptively.</summary>
    public Property<bool> EnableAdaptiveUI => Property<bool>();

    /// <summary>If enableAltRow is set to true, the grid will render with e-altrow CSS class to the alternative tr elements.</summary>
    public Property<bool> EnableAltRow => Property<bool>();

    /// <summary>If enableAutoFill is set to true, then the auto fill icon will displayed on cell selection for copy cells.</summary>
    public Property<bool> EnableAutoFill => Property<bool>();

    /// <summary>Enables or disables column spanning for adjacent cells with similar data.</summary>
    public Property<bool> EnableColumnSpan => Property<bool>();

    /// <summary>If enableColumnVirtualization set to true, then the Grid will render only the columns visible within the view-port and load subsequent columns on horizontal scrolling.</summary>
    public Property<bool> EnableColumnVirtualization => Property<bool>();

    /// <summary>If enableHeaderFocus set to true, then header element will be focused when focus moves to grid.</summary>
    public Property<bool> EnableHeaderFocus => Property<bool>();

    /// <summary>If enableHover is set to true, the row hover is enabled in the Grid.</summary>
    public Property<bool> EnableHover => Property<bool>();

    /// <summary>Specifies whether to display or remove the untrusted HTML values in the Grid component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>If enableImmutableMode is set to true, the grid will reuse old rows if it exists in the new result instead of full refresh while performing the grid actions.</summary>
    public Property<bool> EnableImmutableMode => Property<bool>();

    /// <summary>If enableInfiniteScrolling set to true, then the data will be loaded in Grid when the scrollbar reaches the end.</summary>
    public Property<bool> EnableInfiniteScrolling => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enables or disables row spanning for adjacent cells with similar data.</summary>
    public Property<bool> EnableRowSpan => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>If 'enableStickyHeader' set to true, then the user can able to make the column headers visible when the document is scrolled.</summary>
    public Property<bool> EnableStickyHeader => Property<bool>();

    /// <summary>Enables or disables ToolBar items.</summary>
    public void EnableToolbarItems(Arg<IReadOnlyList<string>> items, Arg<bool> isEnable) => Method([items, isEnable]);

    /// <summary>Specifies the shimmer effect for Grid virtual and infinite scrolling.</summary>
    public Property<bool> EnableVirtualMaskRow => Property<bool>();

    /// <summary>If enableVirtualization set to true, then the Grid will render only the rows visible within the view-port and load subsequent rows on vertical scrolling.</summary>
    public Property<bool> EnableVirtualization => Property<bool>();

    /// <summary>If Grid is in editable state, you can save a record by invoking endEdit.</summary>
    public void EndEdit() => Method();

    /// <summary>Saves the current edit (add or update) and resolves when saved.</summary>
    public void EndEditAsync() => MethodAsync();

    /// <summary>Triggers before exporting aggregate cell to Excel document.</summary>
    public Event<AggregateQueryCellInfoEventArgs> ExcelAggregateQueryCellInfo => Event<AggregateQueryCellInfoEventArgs>();

    /// <summary>Export Grid data to Excel file(.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook> workbook, Arg<bool> isBlob) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook>)workbook, isBlob]);

    /// <summary>Export Grid data to Excel file(.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook> workbook) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook>)workbook]);

    /// <summary>Export Grid data to Excel file(.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionGridExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

    /// <summary>Export Grid data to Excel file(.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionGridExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

    /// <summary>Export Grid data to Excel file(.xlsx).</summary>
    public void ExcelExport() => MethodAsync();

    /// <summary>Triggers after Grid data is exported to Excel file.</summary>
    public Event<ExcelExportCompleteArgs> ExcelExportComplete => Event<ExcelExportCompleteArgs>();

    /// <summary>The excelExportModule is used to handle Excel exporting feature in the Grid.</summary>
    public ExcelExportObject ExcelExportModule => LiveObject<ExcelExportObject>();

    /// <summary>Triggers before exporting each header cell to Excel file.</summary>
    public Event<ExcelHeaderQueryCellInfoEventArgs> ExcelHeaderQueryCellInfo => Event<ExcelHeaderQueryCellInfoEventArgs>();

    /// <summary>Triggers before exporting each cell to Excel file.</summary>
    public Event<ExcelQueryCellInfoEventArgs> ExcelQueryCellInfo => Event<ExcelQueryCellInfoEventArgs>();

    /// <summary>Triggers before exporting each detail Grid to PDF document.</summary>
    public Event<ExportDetailDataBoundEventArgs> ExportDetailDataBound => Event<ExportDetailDataBoundEventArgs>();

    /// <summary>Triggers before exporting each detail template.</summary>
    public Event<ExportDetailTemplateEventArgs> ExportDetailTemplate => Event<ExportDetailTemplateEventArgs>();

    /// <summary>Defines the id of the grids that needs to be exported.</summary>
    public Property<IReadOnlyList<string>?> ExportGrids => Property<IReadOnlyList<string>?>();

    /// <summary>Triggers before exporting each caption row to PDF/Excel/CSV document.</summary>
    public Event<ExportGroupCaptionEventArgs> ExportGroupCaption => Event<ExportGroupCaptionEventArgs>();

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters grid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
    public void FilterByColumnAsync(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

    /// <summary>The filterModule is used to manipulate filtering in the Grid.</summary>
    public Filter FilterModule => LiveObject<Filter>();

    /// <summary>Configures the filter settings of the Grid.</summary>
    public FilterSettingsModel FilterSettings => LiveObject<FilterSettingsModel>();

    /// <summary>Initiates a complete refresh of the Grid's column and layout.</summary>
    public void FreezeRefresh() => Method();

    /// <summary>Gets or sets the number of frozen columns.</summary>
    public Property<double> FrozenColumns => Property<double>();

    /// <summary>Gets or sets the number of frozen rows.</summary>
    public Property<double> FrozenRows => Property<double>();

    /// <summary>Gets the added, edited,and deleted data before bulk save to the DataSource in batch mode.</summary>
    public MethodResult<FusionGridBatchChanges<TRow>> GetBatchChanges<TRow>() => Method<FusionGridBatchChanges<TRow>>();

    /// <summary>Gets a cell by row and column index.</summary>
    public ElementObject GetCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex]);

    /// <summary>Gets a Column by column name.</summary>
    public Column GetColumnByField(Arg<Field> field) => ReturnedObject<Column>([field]);

    /// <summary>Gets a column by UID.</summary>
    public Column GetColumnByUid(Arg<string> uid, Arg<bool> isColumns) => ReturnedObject<Column>([uid, isColumns]);

    /// <summary>Gets a column by UID.</summary>
    public Column GetColumnByUid(Arg<string> uid) => ReturnedObject<Column>([uid]);

    /// <summary>Gets the collection of column fields.</summary>
    public MethodResult<IReadOnlyList<string>> GetColumnFieldNames() => Method<IReadOnlyList<string>>();

    /// <summary>Gets a column header by column name.</summary>
    public ElementObject GetColumnHeaderByField(Arg<Field> field) => ReturnedObject<ElementObject>([field]);

    /// <summary>Gets a column header by column index.</summary>
    public ElementObject GetColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets a column header by UID.</summary>
    public ElementObject GetColumnHeaderByUid(Arg<string> uid) => ReturnedObject<ElementObject>([uid]);

    /// <summary>Gets a column index by column name.</summary>
    public MethodResult<int> GetColumnIndexByField(Arg<Field> field) => Method<int>([field]);

    /// <summary>Gets a column index by UID.</summary>
    public MethodResult<int> GetColumnIndexByUid(Arg<string> uid) => Method<int>([uid]);

    /// <summary>Gets the columns from the Grid.</summary>
    public LiveObjects<Column> GetColumns(Arg<bool> isRefresh) => ReturnedObjects<Column>([isRefresh]);

    /// <summary>Gets the columns from the Grid.</summary>
    public LiveObjects<Column> GetColumns() => ReturnedObjects<Column>();

    /// <summary>Gets the content div of the Grid.</summary>
    public ElementObject GetContent() => ReturnedObject<ElementObject>();

    /// <summary>Gets the content table of the Grid.</summary>
    public ElementObject GetContentTable() => ReturnedObject<ElementObject>();

    /// <summary>Get current visible data of grid.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetCurrentViewRecords<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Returns the data module used by the grid.</summary>
    public Data GetDataModule() => ReturnedObject<Data>();

    /// <summary>Gets all the Grid's data rows.</summary>
    public LiveObjects<ElementObject> GetDataRows() => ReturnedObjects<ElementObject>();

    /// <summary>Get the current Filter operator and field.</summary>
    public MethodResult<FusionGridFilterUI> GetFilterUIInfo() => Method<FusionGridFilterUI>();

    /// <summary>Get all filtered records from the Grid and it returns array of objects for the local dataSource, returns a promise object if the Grid has remote data.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetFilteredRecords<TRow>() => MethodAsync<IReadOnlyList<TRow>>();

    /// <summary>Gets the footer div of the Grid.</summary>
    public ElementObject GetFooterContent() => ReturnedObject<ElementObject>();

    /// <summary>Gets the footer table element of the Grid.</summary>
    public ElementObject GetFooterContentTable() => ReturnedObject<ElementObject>();

    /// <summary>Gets the foreign columns from Grid.</summary>
    public LiveObjects<Column> GetForeignKeyColumns() => ReturnedObjects<Column>();

    /// <summary>Gets all the Grid's frozen table data rows.</summary>
    public LiveObjects<ElementObject> GetFrozenDataRows() => ReturnedObjects<ElementObject>();

    /// <summary>Gets a frozen left column header by column index.</summary>
    public ElementObject GetFrozenLeftColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Mirrors EJ2's getFrozenLeftCount.</summary>
    public MethodResult<int> GetFrozenLeftCount() => Method<int>();

    /// <summary>Mirrors EJ2's getFrozenMode.</summary>
    public MethodResult<FusionGridGetFrozenMode> GetFrozenMode() => Method<FusionGridGetFrozenMode>();

    /// <summary>Gets a frozen right table cell by row and column index.</summary>
    public ElementObject GetFrozenRightCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex]);

    /// <summary>Gets a frozen right column header by column index.</summary>
    public ElementObject GetFrozenRightColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets all the Grid's frozen right table data rows.</summary>
    public LiveObjects<ElementObject> GetFrozenRightDataRows() => ReturnedObjects<ElementObject>();

    /// <summary>Gets a frozen right tables row element by index.</summary>
    public ElementObject GetFrozenRightRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets the Grid's frozen right content rows from frozen grid.</summary>
    public LiveObjects<ElementObject> GetFrozenRightRows() => ReturnedObjects<ElementObject>();

    /// <summary>Gets a frozen tables row by index.</summary>
    public ElementObject GetFrozenRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets the header div of the Grid.</summary>
    public ElementObject GetHeaderContent() => ReturnedObject<ElementObject>();

    /// <summary>Gets the header table element of the Grid.</summary>
    public ElementObject GetHeaderTable() => ReturnedObject<ElementObject>();

    /// <summary>Gets the hidden columns from the Grid.</summary>
    public LiveObjects<Column> GetHiddenColumns() => ReturnedObjects<Column>();

    /// <summary>Mirrors EJ2's getMediaColumns.</summary>
    public void GetMediaColumns() => Method();

    /// <summary>Gets a movable table cell by row and column index.</summary>
    public ElementObject GetMovableCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex]);

    /// <summary>Gets a movable column header by column index.</summary>
    public ElementObject GetMovableColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets all the Grid's movable table data rows.</summary>
    public LiveObjects<ElementObject> GetMovableDataRows() => ReturnedObjects<ElementObject>();

    /// <summary>Gets a movable tables row by index.</summary>
    public ElementObject GetMovableRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Gets the Grid's movable content rows from frozen grid.</summary>
    public LiveObjects<ElementObject> GetMovableRows() => ReturnedObjects<ElementObject>();

    /// <summary>Gets the pager of the Grid.</summary>
    public ElementObject GetPager() => ReturnedObject<ElementObject>();

    /// <summary>Gets the persisted column configurations from the Grid's state as a JSON string.</summary>
    public MethodResult<string> GetPersistColumns() => Method<string>();

    /// <summary>Get the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Get the names of the primary key columns of the Grid.</summary>
    public MethodResult<IReadOnlyList<string>> GetPrimaryKeyFieldNames() => Method<IReadOnlyList<string>>();

    /// <summary>Returns the route element of the component.</summary>
    public HTEle GetRootElement() => ReturnedObject<HTEle>();

    /// <summary>Gets a row by index.</summary>
    public ElementObject GetRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

    /// <summary>Get row index by primary key or row data.</summary>
    public MethodResult<int> GetRowIndexByPrimaryKey<TRow>(Arg<TRow> value) => Method<int>([value]);

    /// <summary>Get row index by primary key or row data.</summary>
    public MethodResult<int> GetRowIndexByPrimaryKey(Arg<double> value) => Method<int>([value]);

    /// <summary>Get row index by primary key or row data.</summary>
    public MethodResult<int> GetRowIndexByPrimaryKey(Arg<string> value) => Method<int>([value]);

    /// <summary>Get a row information based on cell.</summary>
    public MethodResult<FusionGridRowInfo<TRow>> GetRowInfo<TRow>(TypedSource<ElementObject> target) => Method<FusionGridRowInfo<TRow>>([(Arg<ElementObject>)target]);

    /// <summary>Get a row information based on cell.</summary>
    public MethodResult<FusionGridRowInfo<TRow>> GetRowInfo<TRow>(TypedSource<EventTarget> target) => Method<FusionGridRowInfo<TRow>>([(Arg<EventTarget>)target]);

    /// <summary>Gets all the data rows of the Grid.</summary>
    public LiveObjects<ElementObject> GetRows() => ReturnedObjects<ElementObject>();

    /// <summary>Get an array of row objects.</summary>
    public void GetRowsObject() => Method();

    /// <summary>Gets the collection of selected columns uid.</summary>
    public MethodResult<IReadOnlyList<string>> GetSelectedColumnsUid() => Method<IReadOnlyList<string>>();

    /// <summary>Gets the collection of selected records.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetSelectedRecords<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Gets the collection of selected row and cell indexes.</summary>
    public MethodResult<IReadOnlyList<FusionGridSelectedCell>> GetSelectedRowCellIndexes() => Method<IReadOnlyList<FusionGridSelectedCell>>();

    /// <summary>Gets the collection of selected row indexes.</summary>
    public MethodResult<IReadOnlyList<int>> GetSelectedRowIndexes() => Method<IReadOnlyList<int>>();

    /// <summary>Gets the collection of selected rows.</summary>
    public LiveObjects<ElementObject> GetSelectedRows() => ReturnedObjects<ElementObject>();

    /// <summary>To perform aggregate operation on a column.</summary>
    public MethodResult<double> GetSummaryValues<TRow>(TypedSource<AggregateColumnModel> summaryCol, Arg<TRow> summaryData) => Method<double>([(Arg<AggregateColumnModel>)summaryCol, summaryData]);

    /// <summary>Gets UID by column name.</summary>
    public MethodResult<string> GetUidByColumnField(Arg<Field> field) => Method<string>([field]);

    /// <summary>Gets the visible columns from the Grid.</summary>
    public LiveObjects<Column> GetVisibleColumns() => ReturnedObjects<Column>();

    /// <summary>Navigates to the specified target page.</summary>
    public void GoToPage(Arg<int> pageNo) => Method([pageNo]);

    /// <summary>Navigates to the given page number and resolves when paging completes.</summary>
    public void GoToPageAsync(Arg<int> pageNo) => MethodAsync([pageNo]);

    /// <summary>Defines the mode of grid lines.</summary>
    public Property<FusionGridGridLine> GridLines => Property<FusionGridGridLine>();

    /// <summary>Collapses all the grouped rows of the Grid.</summary>
    public void GroupCollapseAll() => Method();

    /// <summary>Groups a column by column name.</summary>
    public void GroupColumn(Arg<Field> columnName) => Method([columnName]);

    /// <summary>Groups a column and resolves when grouping completes.</summary>
    public void GroupColumnAsync(Arg<Field> columnName) => MethodAsync([columnName]);

    /// <summary>Expands all the grouped rows of the Grid.</summary>
    public void GroupExpandAll() => Method();

    /// <summary>The groupModule is used to manipulate grouping behavior in the Grid.</summary>
    public Group GroupModule => LiveObject<Group>();

    /// <summary>Configures the group settings.</summary>
    public GroupSettingsModel GroupSettings => LiveObject<GroupSettingsModel>();

    /// <summary>Triggered for stacked header.</summary>
    public Event<HeaderCellInfoEventArgs> HeaderCellInfo => Event<HeaderCellInfoEventArgs>();

    /// <summary>Defines the scrollable height of the grid content.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the scrollable height of the grid content.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Hides a column by column name.</summary>
    public void HideColumns(Arg<Field> keys) => Method([keys, Fixed("field")]);

    /// <summary>Hides the scrollbar placeholder of Grid content when grid content is not overflown.</summary>
    public void HideScroll() => Method();

    /// <summary>By default, grid shows the spinner for all its actions.</summary>
    public void HideSpinner() => Method();

    /// <summary>Defines the hierarchy grid print modes.</summary>
    public Property<FusionGridHierarchyGridPrintMode> HierarchyPrintMode => Property<FusionGridHierarchyGridPrintMode>();

    /// <summary>The infiniteScrollModule is used to manipulate infinite scrolling in the Grid.</summary>
    public InfiniteScroll InfiniteScrollModule => LiveObject<InfiniteScroll>();

    /// <summary>Configures the infinite scroll settings.</summary>
    public InfiniteScrollSettingsModel InfiniteScrollSettings => LiveObject<InfiniteScrollSettingsModel>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Mirrors EJ2's isFrozenGrid.</summary>
    public MethodResult<bool> IsFrozenGrid() => Method<bool>();

    /// <summary>Mirrors EJ2's isPreventScrollEvent.</summary>
    public Property<bool> IsPreventScrollEvent => Property<bool>();

    /// <summary>Determines if a row should be pinned at the top.</summary>
    public Callback<IsRowPinnedEventArgs, bool> IsRowPinned => Callback<IsRowPinnedEventArgs, bool>();

    /// <summary>Determines whether a row can be selected.</summary>
    public Callback<IsRowSelectableEventArgs, bool> IsRowSelectable => Callback<IsRowSelectableEventArgs, bool>();

    /// <summary>Mirrors EJ2's isSelectedRowIndexUpdating.</summary>
    public Property<bool> IsSelectedRowIndexUpdating => Property<bool>();

    /// <summary>Triggers when any keyboard keys are pressed inside the grid.</summary>
    public Event<KeyboardEvent> KeyPressed => Event<KeyboardEvent>();

    /// <summary>The keyboardModule is used to manipulate keyboard interactions in the Grid.</summary>
    public KeyboardEvents KeyboardModule => LiveObject<KeyboardEvents>();

    /// <summary>Triggers when collapse the caption row in lazy load grouping.</summary>
    public Event<LazyLoadArgs> LazyLoadGroupCollapse => Event<LazyLoadArgs>();

    /// <summary>Triggers when expand the caption row in lazy load grouping.</summary>
    public Event<LazyLoadArgs> LazyLoadGroupExpand => Event<LazyLoadArgs>();

    /// <summary>This event allows customization of Grid properties before rendering.</summary>
    public Event<LoadEventArgs> Load => Event<LoadEventArgs>();

    /// <summary>Configures the Loading Indicator of the Grid.</summary>
    public LoadingIndicatorModel LoadingIndicator => LiveObject<LoadingIndicatorModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Column chooser can be displayed on screen by given position(X and Y axis).</summary>
    public void OpenColumnChooser(Arg<double> x, Arg<double> y) => Method([x, y]);

    /// <summary>Column chooser can be displayed on screen by given position(X and Y axis).</summary>
    public void OpenColumnChooser(Arg<double> x) => Method([x]);

    /// <summary>Column chooser can be displayed on screen by given position(X and Y axis).</summary>
    public void OpenColumnChooser() => Method();

    /// <summary>Configures the pager in the Grid.</summary>
    public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>();

    /// <summary>The pagerModule is used to manipulate paging in the Grid.</summary>
    public Page PagerModule => LiveObject<Page>();

    /// <summary>It used to render pager template.</summary>
    public WriteOnly<string> PagerTemplate => WriteOnly<string>();

    /// <summary>It used to render pager template.</summary>
    public Callback<PagerTemplateArgs, string> PagerTemplateCallback => Callback<PagerTemplateArgs, string>(name: "pagerTemplate");

    /// <summary>Gets the parent Grid details.</summary>
    public ParentDetailsObject ParentDetails => LiveObject<ParentDetailsObject>();

    /// <summary>Triggers before exporting aggregate cell to PDF document.</summary>
    public Event<AggregateQueryCellInfoEventArgs> PdfAggregateQueryCellInfo => Event<AggregateQueryCellInfoEventArgs>();

    /// <summary>Export Grid data to PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionGridPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport, Arg<TRow> pdfDoc, Arg<bool> isBlob) => MethodAsync([pdfExportProperties, isMultipleExport, pdfDoc, isBlob]);

    /// <summary>Export Grid data to PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionGridPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport, Arg<TRow> pdfDoc) => MethodAsync([pdfExportProperties, isMultipleExport, pdfDoc]);

    /// <summary>Export Grid data to PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionGridPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([pdfExportProperties, isMultipleExport]);

    /// <summary>Export Grid data to PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionGridPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([pdfExportProperties]);

    /// <summary>Export Grid data to PDF document.</summary>
    public void PdfExport() => MethodAsync();

    /// <summary>Triggers after Grid data is exported to PDF document.</summary>
    public Event<PdfExportCompleteArgs> PdfExportComplete => Event<PdfExportCompleteArgs>();

    /// <summary>The pdfExportModule is used to handle PDF exporting feature in the Grid.</summary>
    public PdfExportObject PdfExportModule => LiveObject<PdfExportObject>();

    /// <summary>Triggers before exporting each header cell to PDF document.</summary>
    public Event<PdfHeaderQueryCellInfoEventArgs> PdfHeaderQueryCellInfo => Event<PdfHeaderQueryCellInfoEventArgs>();

    /// <summary>Triggers before exporting each cell to PDF document.</summary>
    public Event<PdfQueryCellInfoEventArgs> PdfQueryCellInfo => Event<PdfQueryCellInfoEventArgs>();

    /// <summary>Pin the rows using the data.</summary>
    public void PinRows<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

    /// <summary>By default, prints all the pages of the Grid and hides the pager.</summary>
    public void Print() => Method();

    /// <summary>Triggers after print action is completed.</summary>
    public Event<PrintEventArgs> PrintComplete => Event<PrintEventArgs>();

    /// <summary>Defines the print modes.</summary>
    public Property<FusionGridExportType> PrintMode => Property<FusionGridExportType>();

    /// <summary>The printModule is used to handle the printing feature of the Grid.</summary>
    public PrintObject PrintModule => LiveObject<PrintObject>();

    /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/api/data/query) that will be executed along with data processing.</summary>
    public QueryObject Query => LiveObject<QueryObject>(nullable: true);

    /// <summary>Triggered every time a request is made to access cell information, element, or data.</summary>
    public Event<QueryCellInfoEventArgs> QueryCellInfo => Event<QueryCellInfoEventArgs>();

    /// <summary>Defines the relationship between parent and child datasource.</summary>
    public Property<string> QueryString => Property<string>();

    /// <summary>Triggers when record is clicked.</summary>
    public Event<RecordClickEventArgs> RecordClick => Event<RecordClickEventArgs>();

    /// <summary>Triggers when record is double clicked.</summary>
    public Event<RecordDoubleClickEventArgs> RecordDoubleClick => Event<RecordDoubleClickEventArgs>();

    /// <summary>Refreshes the Grid header and content.</summary>
    public void Refresh() => Method();

    /// <summary>Refreshes the Grid column changes.</summary>
    public void RefreshColumns() => Method();

    /// <summary>Refreshes the Grid header.</summary>
    public void RefreshHeader() => Method();

    /// <summary>Mirrors EJ2's removeMaskRow.</summary>
    public void RemoveMaskRow() => Method();

    /// <summary>Changes the Grid column positions by field index.</summary>
    public void ReorderColumnByIndex(Arg<int> fromIndex, Arg<int> toIndex) => Method([fromIndex, toIndex]);

    /// <summary>Reorders a column in the Grid using column models.</summary>
    public void ReorderColumnByModel(TypedSource<Column> fromColumn, TypedSource<Column> toColumn) => Method([(Arg<Column>)fromColumn, (Arg<Column>)toColumn]);

    /// <summary>Changes the Grid column positions by field index.</summary>
    public void ReorderColumnByTargetIndex(Arg<Field> fieldName, Arg<int> toIndex) => Method([fieldName, toIndex]);

    /// <summary>Changes the Grid column positions by field names.</summary>
    public void ReorderColumns(Arg<Field> fromFName, Arg<Field> toFName) => Method([fromFName, toFName]);

    /// <summary>The reorderModule is used to manipulate reordering in the Grid.</summary>
    public Reorder ReorderModule => LiveObject<Reorder>();

    /// <summary>Changes the Grid Row position with given indexes.</summary>
    public void ReorderRows(Arg<IReadOnlyList<int>> fromIndexes, Arg<int> toIndex) => Method([fromIndexes, toIndex]);

    /// <summary>If requireTemplateRef is set to false in the load event, then the template element can't be accessed in grid queryCellInfo, and rowDataBound events.</summary>
    public Property<bool> RequireTemplateRef => Property<bool>();

    /// <summary>Defines the resizing behavior of the Grid.</summary>
    public ResizeSettingsModel ResizeSettings => LiveObject<ResizeSettingsModel>();

    /// <summary>Triggers when column resize starts.</summary>
    public Event<ResizeArgs> ResizeStart => Event<ResizeArgs>();

    /// <summary>Triggers when column resize ends.</summary>
    public Event<ResizeArgs> ResizeStop => Event<ResizeArgs>();

    /// <summary>Triggers on column resizing.</summary>
    public Event<ResizeArgs> Resizing => Event<ResizeArgs>();

    /// <summary>Triggered every time a request is made to access row information, element, or data.</summary>
    public Event<RowDataBoundEventArgs> RowDataBound => Event<RowDataBoundEventArgs>();

    /// <summary>Triggers when a selected row is deselected.</summary>
    public Event<RowDeselectEventArgs> RowDeselected => Event<RowDeselectEventArgs>();

    /// <summary>Triggers before deselecting the selected row.</summary>
    public Event<RowDeselectingEventArgs> RowDeselecting => Event<RowDeselectingEventArgs>();

    /// <summary>Triggers when row elements are dragged (moved) continuously.</summary>
    public Event<RowDragEventArgs> RowDrag => Event<RowDragEventArgs>();

    /// <summary>The rowDragAndDropModule is used to manipulate row reordering in the Grid.</summary>
    public RowDD RowDragAndDropModule => LiveObject<RowDD>();

    /// <summary>Triggers when row element's drag(move) starts.</summary>
    public Event<RowDragEventArgs> RowDragStart => Event<RowDragEventArgs>();

    /// <summary>Triggers when row element's before drag(move).</summary>
    public Event<RowDragEventArgs> RowDragStartHelper => Event<RowDragEventArgs>();

    /// <summary>Triggers when row elements are dropped on the target row.</summary>
    public Event<RowDragEventArgs> RowDrop => Event<RowDragEventArgs>();

    /// <summary>Configures the row drop settings.</summary>
    public RowDropSettingsModel RowDropSettings => LiveObject<RowDropSettingsModel>();

    /// <summary>Defines the height of Grid rows.</summary>
    public Property<double?> RowHeight => Property<double?>();

    /// <summary>Defines the grid row elements rendering direction.</summary>
    public Property<FusionGridRowRenderingDirection> RowRenderingMode => Property<FusionGridRowRenderingDirection>();

    /// <summary>Triggers after a row is selected.</summary>
    public Event<RowSelectEventArgs> RowSelected => Event<RowSelectEventArgs>();

    /// <summary>Triggers before row selection occurs.</summary>
    public Event<RowSelectingEventArgs> RowSelecting => Event<RowSelectingEventArgs>();

    /// <summary>The row template that renders customized rows from the given template.</summary>
    public WriteOnly<string> RowTemplate => WriteOnly<string>();

    /// <summary>The row template that renders customized rows from the given template.</summary>
    public Callback<RowTemplateArgs, string> RowTemplateCallback => Callback<RowTemplateArgs, string>(name: "rowTemplate");

    /// <summary>Saves the cell that is currently edited.</summary>
    public void SaveCell() => Method();

    /// <summary>The scrollModule is used to manipulate scrolling in the Grid.</summary>
    public Scroll ScrollModule => LiveObject<Scroll>();

    /// <summary>Searches Grid records using the given key.</summary>
    public void Search(Arg<string> searchString) => Method([searchString]);

    /// <summary>Searches the Grid using the given text and resolves when complete.</summary>
    public void SearchAsync(Arg<string> searchString) => MethodAsync([searchString]);

    /// <summary>The searchModule is used to manipulate searching in the Grid.</summary>
    public SearchObject SearchModule => LiveObject<SearchObject>();

    /// <summary>Configures the search behavior in the Grid.</summary>
    public SearchSettingsModel SearchSettings => LiveObject<SearchSettingsModel>();

    /// <summary>Selects a cell by the given index.</summary>
    public void SelectCell(Arg<FusionGridIndex> cellIndex, Arg<bool> isToggle) => Method([cellIndex, isToggle]);

    /// <summary>Selects a cell by the given index.</summary>
    public void SelectCell(Arg<FusionGridIndex> cellIndex) => Method([cellIndex]);

    /// <summary>Selects a collection of cells by row and column indexes.</summary>
    public void SelectCells(Arg<IReadOnlyList<FusionGridSelectedCell>> rowCellIndexes) => Method([rowCellIndexes]);

    /// <summary>Selects a range of cells from start and end indexes.</summary>
    public void SelectCellsByRange(Arg<FusionGridIndex> startIndex, Arg<FusionGridIndex> endIndex) => Method([startIndex, endIndex]);

    /// <summary>Selects a range of cells from start and end indexes.</summary>
    public void SelectCellsByRange(Arg<FusionGridIndex> startIndex) => Method([startIndex]);

    /// <summary>Selects a row by given index.</summary>
    public void SelectRow(Arg<int> index, Arg<bool> isToggle) => Method([index, isToggle]);

    /// <summary>Selects a row by given index.</summary>
    public void SelectRow(Arg<int> index) => Method([index]);

    /// <summary>Selects a collection of rows by indexes.</summary>
    public void SelectRows(Arg<IReadOnlyList<int>> rowIndexes) => Method([rowIndexes]);

    /// <summary>Selects a range of rows from start and end row indexes.</summary>
    public void SelectRowsByRange(Arg<int> startIndex, Arg<int> endIndex) => Method([startIndex, endIndex]);

    /// <summary>Selects a range of rows from start and end row indexes.</summary>
    public void SelectRowsByRange(Arg<int> startIndex) => Method([startIndex]);

    /// <summary>The selectedRowIndex allows you to select a row at initial rendering.</summary>
    public Property<int> SelectedRowIndex => Property<int>();

    /// <summary>The selectionModule is used to manipulate selection behavior in the Grid.</summary>
    public Selection SelectionModule => LiveObject<Selection>();

    /// <summary>Configures the selection settings.</summary>
    public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>();

    /// <summary>Sends a Post request to export Grid to CSV file in server side.</summary>
    public void ServerCsvExport(Arg<string> url, TypedSource<ExportHeaders> headers) => Method([url, (Arg<ExportHeaders>)headers]);

    /// <summary>Sends a Post request to export Grid to CSV file in server side.</summary>
    public void ServerCsvExport(Arg<string> url) => Method([url]);

    /// <summary>Sends a Post request to export Grid to Excel file in server side.</summary>
    public void ServerExcelExport(Arg<string> url, TypedSource<ExportHeaders> headers) => Method([url, (Arg<ExportHeaders>)headers]);

    /// <summary>Sends a Post request to export Grid to Excel file in server side.</summary>
    public void ServerExcelExport(Arg<string> url) => Method([url]);

    /// <summary>Sends a Post request to export Grid to Pdf file in server side.</summary>
    public void ServerPdfExport(Arg<string> url, TypedSource<ExportHeaders> headers) => Method([url, (Arg<ExportHeaders>)headers]);

    /// <summary>Sends a Post request to export Grid to Pdf file in server side.</summary>
    public void ServerPdfExport(Arg<string> url) => Method([url]);

    /// <summary>Updates particular cell value based on the given primary key value.</summary>
    public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<DateTime> value) => Method([key, field, value]);

    /// <summary>Updates particular cell value based on the given primary key value.</summary>
    public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<bool> value) => Method([key, field, value]);

    /// <summary>Updates particular cell value based on the given primary key value.</summary>
    public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<double> value) => Method([key, field, value]);

    /// <summary>Updates particular cell value based on the given primary key value.</summary>
    public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<string> value) => Method([key, field, value]);

    /// <summary>Updates particular cell value based on the given primary key value.</summary>
    public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<DateTime> value) => Method([key, field, value]);

    /// <summary>Updates particular cell value based on the given primary key value.</summary>
    public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<bool> value) => Method([key, field, value]);

    /// <summary>Updates particular cell value based on the given primary key value.</summary>
    public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<double> value) => Method([key, field, value]);

    /// <summary>Updates particular cell value based on the given primary key value.</summary>
    public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<string> value) => Method([key, field, value]);

    /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
    public void SetCellValueAsync(Arg<double> key, Arg<Field> field, Arg<DateTime> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
    public void SetCellValueAsync(Arg<double> key, Arg<Field> field, Arg<bool> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
    public void SetCellValueAsync(Arg<double> key, Arg<Field> field, Arg<double> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
    public void SetCellValueAsync(Arg<double> key, Arg<Field> field, Arg<string> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
    public void SetCellValueAsync(Arg<string> key, Arg<Field> field, Arg<DateTime> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
    public void SetCellValueAsync(Arg<string> key, Arg<Field> field, Arg<bool> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
    public void SetCellValueAsync(Arg<string> key, Arg<Field> field, Arg<double> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
    public void SetCellValueAsync(Arg<string> key, Arg<Field> field, Arg<string> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

    /// <summary>Sets the content div of the Grid to replace the old Grid content.</summary>
    public void SetGridContent(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

    /// <summary>Sets the content table of the Grid to replace the old content table.</summary>
    public void SetGridContentTable(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

    /// <summary>Sets the header div of the Grid to replace the old header.</summary>
    public void SetGridHeaderContent(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

    /// <summary>Sets the header table of the Grid to replace the old one.</summary>
    public void SetGridHeaderTable(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

    /// <summary>Sets the pager of the Grid to replace the old pager.</summary>
    public void SetGridPager(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

    /// <summary>Updates and refresh the particular row values based on the given primary key value.</summary>
    public void SetRowData<TRow>(Arg<double> key, Arg<TRow> rowData) => Method([key, rowData]);

    /// <summary>Updates and refresh the particular row values based on the given primary key value.</summary>
    public void SetRowData<TRow>(Arg<string> key, Arg<TRow> rowData) => Method([key, rowData]);

    /// <summary>Updates and refresh the particular row values based on the given primary key value.</summary>
    public void SetRowData(Arg<double> key) => Method([key]);

    /// <summary>Updates and refresh the particular row values based on the given primary key value.</summary>
    public void SetRowData(Arg<string> key) => Method([key]);

    /// <summary>Updates a full row (by primary key) and resolves after an optional delay.</summary>
    public void SetRowDataAsync<TRow>(Arg<double> key, Arg<TRow> rowData, Arg<double> delay) => MethodAsync([key, rowData, delay]);

    /// <summary>Updates a full row (by primary key) and resolves after an optional delay.</summary>
    public void SetRowDataAsync<TRow>(Arg<string> key, Arg<TRow> rowData, Arg<double> delay) => MethodAsync([key, rowData, delay]);

    /// <summary>Updates a full row (by primary key) and resolves after an optional delay.</summary>
    public void SetRowDataAsync<TRow>(Arg<double> key, Arg<TRow> rowData) => MethodAsync([key, rowData]);

    /// <summary>Updates a full row (by primary key) and resolves after an optional delay.</summary>
    public void SetRowDataAsync<TRow>(Arg<string> key, Arg<TRow> rowData) => MethodAsync([key, rowData]);

    /// <summary>Updates a full row (by primary key) and resolves after an optional delay.</summary>
    public void SetRowDataAsync(Arg<double> key) => MethodAsync([key]);

    /// <summary>Updates a full row (by primary key) and resolves after an optional delay.</summary>
    public void SetRowDataAsync(Arg<string> key) => MethodAsync([key]);

    /// <summary>To manually show the vertical row mode filter dialog.</summary>
    public void ShowAdaptiveFilterDialog() => Method();

    /// <summary>To manually show the vertical row sort filter dialog.</summary>
    public void ShowAdaptiveSortDialog() => Method();

    /// <summary>If showColumnChooser is set to true, it allows you to dynamically show or hide columns.</summary>
    public Property<bool> ShowColumnChooser => Property<bool>();

    /// <summary>If showColumnMenu set to true, then it will enable the column menu options in each columns.</summary>
    public Property<bool> ShowColumnMenu => Property<bool>();

    /// <summary>Shows a column by its column name.</summary>
    public void ShowColumns(Arg<Field> keys) => Method([keys, Fixed("field")]);

    /// <summary>The showHider is used to manipulate column's show/hide operation in the Grid.</summary>
    public ShowHide ShowHider => LiveObject<ShowHide>();

    /// <summary>Mirrors EJ2's showMaskRow.</summary>
    public void ShowMaskRow(Arg<string> axisDirection, TypedSource<ElementObject> dialogElement) => Method([axisDirection, (Arg<ElementObject>)dialogElement]);

    /// <summary>Mirrors EJ2's showMaskRow.</summary>
    public void ShowMaskRow(Arg<string> axisDirection) => Method([axisDirection]);

    /// <summary>Mirrors EJ2's showMaskRow.</summary>
    public void ShowMaskRow() => Method();

    /// <summary>By default, grid shows the spinner for all its actions.</summary>
    public void ShowSpinner() => Method();

    /// <summary>Sorts a column with the given options.</summary>
    public void SortColumn(Arg<Field> columnName, Arg<FusionGridSortDirection> direction, Arg<bool> isMultiSort) => Method([columnName, direction, isMultiSort]);

    /// <summary>Sorts a column with the given options.</summary>
    public void SortColumn(Arg<Field> columnName, Arg<FusionGridSortDirection> direction) => Method([columnName, direction]);

    /// <summary>Sorts a column and resolves when sorting finishes.</summary>
    public void SortColumnAsync(Arg<Field> columnName, Arg<FusionGridSortDirection> direction, Arg<bool> isMultiSort) => MethodAsync([columnName, direction, isMultiSort]);

    /// <summary>Sorts a column and resolves when sorting finishes.</summary>
    public void SortColumnAsync(Arg<Field> columnName, Arg<FusionGridSortDirection> direction) => MethodAsync([columnName, direction]);

    /// <summary>The sortModule is used to manipulate sorting in the Grid.</summary>
    public Sort SortModule => LiveObject<Sort>();

    /// <summary>Configures the sort settings.</summary>
    public SortSettingsModel SortSettings => LiveObject<SortSettingsModel>();

    /// <summary>Starts edit the selected row.</summary>
    public void StartEdit() => Method();

    /// <summary>Configures the text wrap in the Grid.</summary>
    public TextWrapSettingsModel TextWrapSettings => LiveObject<TextWrapSettingsModel>();

    /// <summary>Triggers when toolbar item is clicked.</summary>
    public Event<ClickEventArgs> ToolbarClick => Event<ClickEventArgs>();

    /// <summary>The toolbarModule is used to manipulate ToolBar items and its action in the Grid.</summary>
    public ToolbarObject ToolbarModule => LiveObject<ToolbarObject>();

    /// <summary>It used to render toolbar template.</summary>
    public WriteOnly<string> ToolbarTemplate => WriteOnly<string>();

    /// <summary>It used to render toolbar template.</summary>
    public Callback<ToolbarTemplateArgs, string> ToolbarTemplateCallback => Callback<ToolbarTemplateArgs, string>(name: "toolbarTemplate");

    /// <summary>Ungroups a column by column name.</summary>
    public void UngroupColumn(Arg<Field> columnName) => Method([columnName]);

    /// <summary>Ungroups a column and resolves when ungrouping completes.</summary>
    public void UngroupColumnAsync(Arg<Field> columnName) => MethodAsync([columnName]);

    /// <summary>Unpin the rows using data.</summary>
    public void UnpinRows<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

    /// <summary>To update the specified cell by given value without changing into edited state.</summary>
    public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<DateTime> value) => Method([rowIndex, field, value]);

    /// <summary>To update the specified cell by given value without changing into edited state.</summary>
    public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<bool> value) => Method([rowIndex, field, value]);

    /// <summary>To update the specified cell by given value without changing into edited state.</summary>
    public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<double> value) => Method([rowIndex, field, value]);

    /// <summary>To update the specified cell by given value without changing into edited state.</summary>
    public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<string> value) => Method([rowIndex, field, value]);

    /// <summary>Defines the text of external message.</summary>
    public void UpdateExternalMessage(Arg<string> message) => Method([message]);

    /// <summary>To update the specified row by given values without changing into edited state.</summary>
    public void UpdateRow<TRow>(Arg<int> index, Arg<TRow> data) => Method([index, data]);

    /// <summary>Updates a row by index (without entering edit mode) and resolves when saved.</summary>
    public void UpdateRowAsync<TRow>(Arg<int> index, Arg<TRow> data) => MethodAsync([index, data]);

    /// <summary>Mirrors EJ2's updateRowValue.</summary>
    public void UpdateRowValue<TRow>(Arg<double> key, Arg<TRow> rowData) => Method([key, rowData]);

    /// <summary>Defines the Grid width.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the Grid width.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin")]
    public sealed class ActionBeginEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets columnName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Gets columnType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnType => Property<string>(optional: true);

        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets filterModel, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModel FilterModel => LiveObject<ActionBeginEventArgsFilterModel>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsForeignKeyData ForeignKeyData => LiveObject<ActionBeginEventArgsForeignKeyData>(optional: true);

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

        /// <summary>Gets query, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsQuery Query => LiveObject<ActionBeginEventArgsQuery>(optional: true);

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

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

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets columnName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Gets columnType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnType => Property<string>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets filterModel, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModel FilterModel => LiveObject<ActionCompleteEventArgsFilterModel>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsForeignKeyData ForeignKeyData => LiveObject<ActionCompleteEventArgsForeignKeyData>(optional: true);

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

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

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

    /// <summary>What EJ2 passes or holds as HTEle.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "HTEle")]
    public sealed class HTEle : JsObject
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

    /// <summary>Interface for a class AggregateRow.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateRowModel")]
    public sealed class AggregateRowModel : JsObject
    {
        /// <summary>Configures the aggregate columns.</summary>
        public LiveObjects<AggregateColumnModel> Columns => LiveObjects<AggregateColumnModel>(optional: true);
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
        public Column ColumnObject => LiveObject<Column>(optional: true);

        /// <summary>Gets defaultData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> DefaultData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> RowData<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforeAutoFillEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeAutoFillEventArgs")]
    public sealed class BeforeAutoFillEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the grid autofill data.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<string> Value => Property<string>(optional: true);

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
        public Property<TRow> DefaultData<TRow>() => Property<TRow>(optional: true);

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

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public LiveObjects<HTMLElement> Row => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> RowData<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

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

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs")]
    public sealed class BeforeCustomFilterOpenEventArgs : JsObject
    {
        /// <summary>If cancel is set to true, the custom filter dialog will not be opened.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the field name of the column for which the custom filter is being opened.</summary>
        public Property<string> Column => Property<string>(optional: true);

        /// <summary>Gets dialogInstance, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstance DialogInstance => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstance>(optional: true);

        /// <summary>Specifies the target element for the custom filter menu items.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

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
        public QueryObject Query => LiveObject<QueryObject>(optional: true);

        /// <summary>Defines the request type.</summary>
        public Property<string> Request => Property<string>(optional: true);

        /// <summary>Defines the selected records.</summary>
        public VirtualInfo VirtualSelectRecords => LiveObject<VirtualInfo>(optional: true);

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeDetailTemplateDetach.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeDetailTemplateDetach")]
    public sealed class BeforeDetailTemplateDetachEventArgs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport")]
    public sealed class BeforeExcelExportEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets gridObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObject GridObject => LiveObject<BeforeExcelExportEventArgsGridObject>();

        /// <summary>Gets isChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChild => Property<bool>();

        /// <summary>Gets isCsv, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCsv => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as AdaptiveDialogEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AdaptiveDialogEventArgs")]
    public sealed class AdaptiveDialogEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the instance of adaptive dialog.</summary>
        public Dialog DialogObj => LiveObject<Dialog>(optional: true);

        /// <summary>Defines the current action.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ColumnChooserEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnChooserEventArgs")]
    public sealed class ColumnChooserEventArgs : JsObject
    {
        /// <summary>Defines the display columns of column chooser.</summary>
        public LiveObjects<Column> Columns => LiveObjects<Column>(optional: true);

        /// <summary>Defines the parent element.</summary>
        public ElementObject Element => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the operator for column chooser search request.</summary>
        public Property<string> SearchOperator => Property<string>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets sortDirection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SortDirection => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforePasteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforePasteEventArgs")]
    public sealed class BeforePasteEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the grid pasted data.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Mirrors EJ2's data.</summary>
        public WriteOnly<bool> DataBoolean => WriteOnly<bool>(name: "data", optional: true);

        /// <summary>Mirrors EJ2's data.</summary>
        public WriteOnly<double> DataNumber => WriteOnly<double>(name: "data", optional: true);

        /// <summary>Mirrors EJ2's data.</summary>
        public WriteOnly<string> Data => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's rowIndex.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport")]
    public sealed class BeforePdfExportEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets generateQuery, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> GenerateQuery => Property<bool>();

        /// <summary>Gets gridDrawPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridDrawPosition GridDrawPosition => LiveObject<BeforePdfExportEventArgsGridDrawPosition>();

        /// <summary>Gets gridObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObject GridObject => LiveObject<BeforePdfExportEventArgsGridObject>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();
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
        public Property<FusionGridHierarchyGridPrintMode> HierarchyPrintMode => Property<FusionGridHierarchyGridPrintMode>(optional: true);

        /// <summary>Defines the current action.</summary>
        public Property<FusionGridAction> RequestType => Property<FusionGridAction>(optional: true);

        /// <summary>Defines the type of event.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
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

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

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
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Defines the column name.</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Defines the column object.</summary>
        public Column ColumnObject => LiveObject<Column>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellEditArgsForeignKeyData ForeignKeyData => LiveObject<CellEditArgsForeignKeyData>(optional: true);

        /// <summary>Defines isForeignKey option value.</summary>
        public Property<bool> IsForeignKey => Property<bool>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the current row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets validationRules, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellEditArgsValidationRules ValidationRules => LiveObject<CellEditArgsValidationRules>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Defines the column name.</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Defines the column object.</summary>
        public Column ColumnObject => LiveObject<Column>(optional: true);

        /// <summary>Defines isForeignKey option value.</summary>
        public Property<bool> IsForeignKey => Property<bool>(optional: true);

        /// <summary>Defines the previous value of the cell.</summary>
        public Property<string> PreviousValue => Property<string>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the previously selected cell element.</summary>
        public ElementObject PreviousRowCell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected cell index.</summary>
        public Property<int> PreviousRowCellIndex => Property<int>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectEventArgsForeignKeyData ForeignKeyData => LiveObject<CellSelectEventArgsForeignKeyData>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines whether the CTRL key is pressed or not.</summary>
        public Property<bool> IsCtrlPressed => Property<bool>(optional: true);

        /// <summary>Defines whether the SHIFT key is pressed or not.</summary>
        public Property<bool> IsShiftPressed => Property<bool>(optional: true);

        /// <summary>Defines the previously selected cell element.</summary>
        public ElementObject PreviousRowCell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected cell index.</summary>
        public Property<int> PreviousRowCellIndex => Property<int>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSelectingEventArgsForeignKeyData ForeignKeyData => LiveObject<CellSelectingEventArgsForeignKeyData>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
    }

    /// <summary>Interface for a class Grid.</summary>
    [Mirrors("@syncfusion/ej2-grids", "GridModel")]
    public sealed class GridModel : JsObject
    {
        /// <summary>Triggers when Grid actions such as sorting, filtering, paging, grouping etc., starts.</summary>
        public Event<ActionBeginEventArgs> ActionBegin => Event<ActionBeginEventArgs>();

        /// <summary>Triggers when Grid actions such as sorting, filtering, paging, grouping etc.</summary>
        public Event<ActionCompleteEventArgs> ActionComplete => Event<ActionCompleteEventArgs>();

        /// <summary>Triggers when any Grid action failed to achieve the desired results.</summary>
        public Event<FailureEventArgs> ActionFailure => Event<FailureEventArgs>();

        /// <summary>One of the adaptiveUIMode enumeration that specifies the Adaptive Mode.</summary>
        public Property<FusionGridAdaptiveMode> AdaptiveUIMode => Property<FusionGridAdaptiveMode>(optional: true);

        /// <summary>Configures the Grid aggregate rows.</summary>
        public LiveObjects<AggregateRowModel> Aggregates => LiveObjects<AggregateRowModel>(optional: true);

        /// <summary>If allowExcelExport set to true, then it will allow the user to export grid to Excel file.</summary>
        public Property<bool> AllowExcelExport => Property<bool>(optional: true);

        /// <summary>If allowFiltering set to true the filter bar will be displayed.</summary>
        public Property<bool> AllowFiltering => Property<bool>(optional: true);

        /// <summary>If allowGrouping set to true, then it will allow the user to dynamically group or ungroup columns.</summary>
        public Property<bool> AllowGrouping => Property<bool>(optional: true);

        /// <summary>Enables or disables the key board interaction of Grid.</summary>
        public Property<bool> AllowKeyboard => Property<bool>(optional: true);

        /// <summary>If allowMultiSorting set to true, then it will allow the user to sort multiple column in the grid.</summary>
        public Property<bool> AllowMultiSorting => Property<bool>(optional: true);

        /// <summary>If allowPaging is set to true, the pager renders at the footer of the Grid.</summary>
        public Property<bool> AllowPaging => Property<bool>(optional: true);

        /// <summary>If allowPdfExport set to true, then it will allow the user to export grid to Pdf file.</summary>
        public Property<bool> AllowPdfExport => Property<bool>(optional: true);

        /// <summary>If allowReordering is set to true, Grid columns can be reordered.</summary>
        public Property<bool> AllowReordering => Property<bool>(optional: true);

        /// <summary>If allowResizing is set to true, Grid columns can be resized.</summary>
        public Property<bool> AllowResizing => Property<bool>(optional: true);

        /// <summary>If allowRowDragAndDrop is set to true, you can drag and drop grid rows at another grid.</summary>
        public Property<bool> AllowRowDragAndDrop => Property<bool>(optional: true);

        /// <summary>If allowSelection is set to true, it allows selection of (highlight row) Grid records by clicking it.</summary>
        public Property<bool> AllowSelection => Property<bool>(optional: true);

        /// <summary>If allowSorting is set to true, it allows sorting of grid records when column header is clicked.</summary>
        public Property<bool> AllowSorting => Property<bool>(optional: true);

        /// <summary>If allowTextWrap set to true, then text content will wrap to the next line when its text content exceeds the width of the Column Cells.</summary>
        public Property<bool> AllowTextWrap => Property<bool>(optional: true);

        /// <summary>If autoFit set to true, then it will auto fit the columns based on given width.</summary>
        public Property<bool> AutoFit => Property<bool>(optional: true);

        /// <summary>Triggers when records are added in batch mode.</summary>
        public Event<BatchAddArgs> BatchAdd => Event<BatchAddArgs>();

        /// <summary>Triggers when cancel the batch edit changes batch mode.</summary>
        public Event<BatchCancelArgs> BatchCancel => Event<BatchCancelArgs>();

        /// <summary>Triggers when records are deleted in batch mode.</summary>
        public Event<BatchDeleteArgs> BatchDelete => Event<BatchDeleteArgs>();

        /// <summary>Triggers before Grid autoFill action.</summary>
        public Event<BeforeAutoFillEventArgs> BeforeAutoFill => Event<BeforeAutoFillEventArgs>();

        /// <summary>Triggers before records are added in batch mode.</summary>
        public Event<BeforeBatchAddArgs> BeforeBatchAdd => Event<BeforeBatchAddArgs>();

        /// <summary>Triggers before records are deleted in batch mode.</summary>
        public Event<BeforeBatchDeleteArgs> BeforeBatchDelete => Event<BeforeBatchDeleteArgs>();

        /// <summary>Triggers before records are saved in batch mode.</summary>
        public Event<BeforeBatchSaveArgs> BeforeBatchSave => Event<BeforeBatchSaveArgs>();

        /// <summary>Triggers before Grid copy action.</summary>
        public Event<BeforeCopyEventArgs> BeforeCopy => Event<BeforeCopyEventArgs>();

        /// <summary>Event triggered before the custom filter dialog is opened.</summary>
        public Event<BeforeCustomFilterOpenEventArgs> BeforeCustomFilterOpen => Event<BeforeCustomFilterOpenEventArgs>();

        /// <summary>Triggers before data is bound to Grid.</summary>
        public Event<BeforeDataBoundArgs> BeforeDataBound => Event<BeforeDataBoundArgs>();

        /// <summary>Event triggered before a detail template row is removed from the DOM.</summary>
        public Event<BeforeDetailTemplateDetachEventArgs> BeforeDetailTemplateDetach => Event<BeforeDetailTemplateDetachEventArgs>();

        /// <summary>Triggers before Grid data is exported to Excel file.</summary>
        public Event<BeforeExcelExportEventArgs> BeforeExcelExport => Event<BeforeExcelExportEventArgs>();

        /// <summary>Triggers before adaptive filter and sort dialogs open.</summary>
        public Event<AdaptiveDialogEventArgs> BeforeOpenAdaptiveDialog => Event<AdaptiveDialogEventArgs>();

        /// <summary>Triggers before the columnChooser open.</summary>
        public Event<ColumnChooserEventArgs> BeforeOpenColumnChooser => Event<ColumnChooserEventArgs>();

        /// <summary>Triggers before Grid paste action.</summary>
        public Event<BeforePasteEventArgs> BeforePaste => Event<BeforePasteEventArgs>();

        /// <summary>Triggers before Grid data is exported to PDF document.</summary>
        public Event<BeforePdfExportEventArgs> BeforePdfExport => Event<BeforePdfExportEventArgs>();

        /// <summary>Triggers before the print action starts.</summary>
        public Event<PrintEventArgs> BeforePrint => Event<PrintEventArgs>();

        /// <summary>Triggers before the record is to be edit.</summary>
        public Event<BeginEditArgs> BeginEdit => Event<BeginEditArgs>();

        /// <summary>Triggers when a particular selected cell is deselected.</summary>
        public Event<CellDeselectEventArgs> CellDeselected => Event<CellDeselectEventArgs>();

        /// <summary>Triggers before the selected cell is deselecting.</summary>
        public Event<CellDeselectEventArgs> CellDeselecting => Event<CellDeselectEventArgs>();

        /// <summary>Triggers when the cell is being edited.</summary>
        public Event<CellEditArgs> CellEdit => Event<CellEditArgs>();

        /// <summary>Triggers when the cell is being saved.</summary>
        public Event<CellSaveArgs> CellSave => Event<CellSaveArgs>();

        /// <summary>Triggers after the cell is saved.</summary>
        public Event<CellSaveArgs> CellSaved => Event<CellSaveArgs>();

        /// <summary>Triggers after a cell is selected.</summary>
        public Event<CellSelectEventArgs> CellSelected => Event<CellSelectEventArgs>();

        /// <summary>Triggers before any cell selection occurs.</summary>
        public Event<CellSelectingEventArgs> CellSelecting => Event<CellSelectingEventArgs>();

        /// <summary>Triggers when the check box state change in checkbox column.</summary>
        public Event<CheckBoxChangeEventArgs> CheckBoxChange => Event<CheckBoxChangeEventArgs>();

        /// <summary>Defines Grid options to render child Grid.</summary>
        public GridModel ChildGrid => LiveObject<GridModel>(optional: true);

        /// <summary>Defines the mode of clip.</summary>
        public Property<FusionGridClipMode> ClipMode => Property<FusionGridClipMode>(optional: true);

        /// <summary>Configures the column chooser in the Grid.</summary>
        public ColumnChooserSettingsModel ColumnChooserSettings => LiveObject<ColumnChooserSettingsModel>(optional: true);

        /// <summary>Triggers when the grid actions such as Sorting, Paging, Grouping etc., are done to get column dataSource.</summary>
        public Event<ColumnDataStateChangeEventArgs> ColumnDataStateChange => Event<ColumnDataStateChangeEventArgs>();

        /// <summary>Triggers when a selected column is deselected.</summary>
        public Event<ColumnDeselectEventArgs> ColumnDeselected => Event<ColumnDeselectEventArgs>();

        /// <summary>Triggers before deselecting the selected column.</summary>
        public Event<ColumnDeselectEventArgs> ColumnDeselecting => Event<ColumnDeselectEventArgs>();

        /// <summary>Triggers when column header element is dragged (moved) continuously.</summary>
        public Event<ColumnDragEventArgs> ColumnDrag => Event<ColumnDragEventArgs>();

        /// <summary>Triggers when column header element drag (move) starts.</summary>
        public Event<ColumnDragEventArgs> ColumnDragStart => Event<ColumnDragEventArgs>();

        /// <summary>Triggers when a column header element is dropped on the target column.</summary>
        public Event<ColumnDragEventArgs> ColumnDrop => Event<ColumnDragEventArgs>();

        /// <summary>Triggers when click on column menu.</summary>
        public Event<MenuEventArgs> ColumnMenuClick => Event<MenuEventArgs>();

        /// <summary>Triggers before the column menu closes.</summary>
        public Event<ColumnMenuOpenEventArgs> ColumnMenuClose => Event<ColumnMenuOpenEventArgs>();

        /// <summary>columnMenuItems defines both built-in and custom column menu items.</summary>
        public LiveObjects<ColumnMenuItemModel> ColumnMenuItems => LiveObjects<ColumnMenuItemModel>(optional: true, nullable: true);

        /// <summary>Triggers before column menu opens.</summary>
        public Event<ColumnMenuOpenEventArgs> ColumnMenuOpen => Event<ColumnMenuOpenEventArgs>();

        /// <summary>columnQueryModeprovides options to retrive data from the datasource.Their types are All: It Retrives whole datasource.</summary>
        public Property<FusionGridColumnQueryModeType> ColumnQueryMode => Property<FusionGridColumnQueryModeType>(optional: true);

        /// <summary>Triggers after a column is selected.</summary>
        public Event<ColumnSelectEventArgs> ColumnSelected => Event<ColumnSelectEventArgs>();

        /// <summary>Triggers before column selection occurs.</summary>
        public Event<ColumnSelectingEventArgs> ColumnSelecting => Event<ColumnSelectingEventArgs>();

        /// <summary>Triggers when command button is clicked.</summary>
        public Event<CommandClickEventArgs> CommandClick => Event<CommandClickEventArgs>();

        /// <summary>Triggers when click on context menu.</summary>
        public Event<ContextMenuClickEventArgs> ContextMenuClick => Event<ContextMenuClickEventArgs>();

        /// <summary>Triggers before the context menu closes.</summary>
        public Event<ContextMenuOpenEventArgs> ContextMenuClose => Event<ContextMenuOpenEventArgs>();

        /// <summary>contextMenuItems defines both built-in and custom context menu items.</summary>
        public LiveObjects<ContextMenuItemModel> ContextMenuItems => LiveObjects<ContextMenuItemModel>(optional: true, nullable: true);

        /// <summary>Triggers before context menu opens.</summary>
        public Event<ContextMenuOpenEventArgs> ContextMenuOpen => Event<ContextMenuOpenEventArgs>();

        /// <summary>Defines the own class for the grid element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Gets or sets the current action details.</summary>
        public ActionArgs CurrentAction => LiveObject<ActionArgs>(optional: true);

        /// <summary>Triggers when data source is populated in the Grid.</summary>
        public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

        /// <summary>It is used to render grid table rows.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>It is used to render grid table rows.</summary>
        public WriteOnly<FusionGridDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionGridDataResult<TRow>>(name: "dataSource", optional: true);

        /// <summary>Triggers when the grid data is added, deleted and updated.</summary>
        public Event<DataSourceChangedEventArgs> DataSourceChanged => Event<DataSourceChangedEventArgs>();

        /// <summary>Triggers when the grid actions such as Sorting, Paging, Grouping etc., are done.</summary>
        public Event<DataStateChangeEventArgs> DataStateChange => Event<DataStateChangeEventArgs>();

        /// <summary>Triggers when the component is destroyed.</summary>
        public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

        /// <summary>Triggers before collapsing the detail row.</summary>
        public Event<DetailExpandCollapseArgs> DetailCollapse => Event<DetailExpandCollapseArgs>();

        /// <summary>Triggers after detail row expands.</summary>
        public Event<DetailDataBoundEventArgs> DetailDataBound => Event<DetailDataBoundEventArgs>();

        /// <summary>Triggers before expanding the detail row.</summary>
        public Event<DetailExpandCollapseArgs> DetailExpand => Event<DetailExpandCollapseArgs>();

        /// <summary>The detail template allows you to show or hide additional information about a particular row.</summary>
        public WriteOnly<string> DetailTemplate => WriteOnly<string>(optional: true);

        /// <summary>The detail template allows you to show or hide additional information about a particular row.</summary>
        public Callback<DetailTemplateArgs, string> DetailTemplateCallback => Callback<DetailTemplateArgs, string>(name: "detailTemplate", optional: true);

        /// <summary>Configures the edit settings.</summary>
        public EditSettingsModel EditSettings => LiveObject<EditSettingsModel>(optional: true);

        /// <summary>Defines the version for Grid persistence.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>(optional: true);

        /// <summary>The empty record template that renders customized element or text or image instead of displaying the empty record message in the grid.</summary>
        public WriteOnly<string> EmptyRecordTemplate => WriteOnly<string>(optional: true);

        /// <summary>The empty record template that renders customized element or text or image instead of displaying the empty record message in the grid.</summary>
        public Callback<EmptyRecordTemplateArgs, string> EmptyRecordTemplateCallback => Callback<EmptyRecordTemplateArgs, string>(name: "emptyRecordTemplate", optional: true);

        /// <summary>If enableAdaptiveUI set to true the grid filter, sort, and edit dialogs render adaptively.</summary>
        public Property<bool> EnableAdaptiveUI => Property<bool>(optional: true);

        /// <summary>If enableAltRow is set to true, the grid will render with e-altrow CSS class to the alternative tr elements.</summary>
        public Property<bool> EnableAltRow => Property<bool>(optional: true);

        /// <summary>If enableAutoFill is set to true, then the auto fill icon will displayed on cell selection for copy cells.</summary>
        public Property<bool> EnableAutoFill => Property<bool>(optional: true);

        /// <summary>Enables or disables column spanning for adjacent cells with similar data.</summary>
        public Property<bool> EnableColumnSpan => Property<bool>(optional: true);

        /// <summary>If enableColumnVirtualization set to true, then the Grid will render only the columns visible within the view-port and load subsequent columns on horizontal scrolling.</summary>
        public Property<bool> EnableColumnVirtualization => Property<bool>(optional: true);

        /// <summary>If enableHeaderFocus set to true, then header element will be focused when focus moves to grid.</summary>
        public Property<bool> EnableHeaderFocus => Property<bool>(optional: true);

        /// <summary>If enableHover is set to true, the row hover is enabled in the Grid.</summary>
        public Property<bool> EnableHover => Property<bool>(optional: true);

        /// <summary>Specifies whether to display or remove the untrusted HTML values in the Grid component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>If enableImmutableMode is set to true, the grid will reuse old rows if it exists in the new result instead of full refresh while performing the grid actions.</summary>
        public Property<bool> EnableImmutableMode => Property<bool>(optional: true);

        /// <summary>If enableInfiniteScrolling set to true, then the data will be loaded in Grid when the scrollbar reaches the end.</summary>
        public Property<bool> EnableInfiniteScrolling => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enables or disables row spanning for adjacent cells with similar data.</summary>
        public Property<bool> EnableRowSpan => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>If 'enableStickyHeader' set to true, then the user can able to make the column headers visible when the document is scrolled.</summary>
        public Property<bool> EnableStickyHeader => Property<bool>(optional: true);

        /// <summary>Specifies the shimmer effect for Grid virtual and infinite scrolling.</summary>
        public Property<bool> EnableVirtualMaskRow => Property<bool>(optional: true);

        /// <summary>If enableVirtualization set to true, then the Grid will render only the rows visible within the view-port and load subsequent rows on vertical scrolling.</summary>
        public Property<bool> EnableVirtualization => Property<bool>(optional: true);

        /// <summary>Triggers before exporting aggregate cell to Excel document.</summary>
        public Event<AggregateQueryCellInfoEventArgs> ExcelAggregateQueryCellInfo => Event<AggregateQueryCellInfoEventArgs>();

        /// <summary>Triggers after Grid data is exported to Excel file.</summary>
        public Event<ExcelExportCompleteArgs> ExcelExportComplete => Event<ExcelExportCompleteArgs>();

        /// <summary>Triggers before exporting each header cell to Excel file.</summary>
        public Event<ExcelHeaderQueryCellInfoEventArgs> ExcelHeaderQueryCellInfo => Event<ExcelHeaderQueryCellInfoEventArgs>();

        /// <summary>Triggers before exporting each cell to Excel file.</summary>
        public Event<ExcelQueryCellInfoEventArgs> ExcelQueryCellInfo => Event<ExcelQueryCellInfoEventArgs>();

        /// <summary>Triggers before exporting each detail Grid to PDF document.</summary>
        public Event<ExportDetailDataBoundEventArgs> ExportDetailDataBound => Event<ExportDetailDataBoundEventArgs>();

        /// <summary>Triggers before exporting each detail template.</summary>
        public Event<ExportDetailTemplateEventArgs> ExportDetailTemplate => Event<ExportDetailTemplateEventArgs>();

        /// <summary>Defines the id of the grids that needs to be exported.</summary>
        public Property<IReadOnlyList<string>?> ExportGrids => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Triggers before exporting each caption row to PDF/Excel/CSV document.</summary>
        public Event<ExportGroupCaptionEventArgs> ExportGroupCaption => Event<ExportGroupCaptionEventArgs>();

        /// <summary>Configures the filter settings of the Grid.</summary>
        public FilterSettingsModel FilterSettings => LiveObject<FilterSettingsModel>(optional: true);

        /// <summary>Gets or sets the number of frozen columns.</summary>
        public Property<double> FrozenColumns => Property<double>(optional: true);

        /// <summary>Gets or sets the number of frozen rows.</summary>
        public Property<double> FrozenRows => Property<double>(optional: true);

        /// <summary>Defines the mode of grid lines.</summary>
        public Property<FusionGridGridLine> GridLines => Property<FusionGridGridLine>(optional: true);

        /// <summary>Configures the group settings.</summary>
        public GroupSettingsModel GroupSettings => LiveObject<GroupSettingsModel>(optional: true);

        /// <summary>Triggered for stacked header.</summary>
        public Event<HeaderCellInfoEventArgs> HeaderCellInfo => Event<HeaderCellInfoEventArgs>();

        /// <summary>Defines the scrollable height of the grid content.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Defines the scrollable height of the grid content.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Defines the hierarchy grid print modes.</summary>
        public Property<FusionGridHierarchyGridPrintMode> HierarchyPrintMode => Property<FusionGridHierarchyGridPrintMode>(optional: true);

        /// <summary>Configures the infinite scroll settings.</summary>
        public InfiniteScrollSettingsModel InfiniteScrollSettings => LiveObject<InfiniteScrollSettingsModel>(optional: true);

        /// <summary>Determines if a row should be pinned at the top.</summary>
        public Callback<IsRowPinnedEventArgs, bool> IsRowPinned => Callback<IsRowPinnedEventArgs, bool>(optional: true);

        /// <summary>Determines whether a row can be selected.</summary>
        public Callback<IsRowSelectableEventArgs, bool> IsRowSelectable => Callback<IsRowSelectableEventArgs, bool>(optional: true);

        /// <summary>Triggers when any keyboard keys are pressed inside the grid.</summary>
        public Event<KeyboardEvent> KeyPressed => Event<KeyboardEvent>();

        /// <summary>Triggers when collapse the caption row in lazy load grouping.</summary>
        public Event<LazyLoadArgs> LazyLoadGroupCollapse => Event<LazyLoadArgs>();

        /// <summary>Triggers when expand the caption row in lazy load grouping.</summary>
        public Event<LazyLoadArgs> LazyLoadGroupExpand => Event<LazyLoadArgs>();

        /// <summary>This event allows customization of Grid properties before rendering.</summary>
        public Event<LoadEventArgs> Load => Event<LoadEventArgs>();

        /// <summary>Configures the Loading Indicator of the Grid.</summary>
        public LoadingIndicatorModel LoadingIndicator => LiveObject<LoadingIndicatorModel>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Configures the pager in the Grid.</summary>
        public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>(optional: true);

        /// <summary>It used to render pager template.</summary>
        public WriteOnly<string> PagerTemplate => WriteOnly<string>(optional: true);

        /// <summary>It used to render pager template.</summary>
        public Callback<PagerTemplateArgs, string> PagerTemplateCallback => Callback<PagerTemplateArgs, string>(name: "pagerTemplate", optional: true);

        /// <summary>Gets the parent Grid details.</summary>
        public ParentDetailsObject ParentDetails => LiveObject<ParentDetailsObject>(optional: true);

        /// <summary>Triggers before exporting aggregate cell to PDF document.</summary>
        public Event<AggregateQueryCellInfoEventArgs> PdfAggregateQueryCellInfo => Event<AggregateQueryCellInfoEventArgs>();

        /// <summary>Triggers after Grid data is exported to PDF document.</summary>
        public Event<PdfExportCompleteArgs> PdfExportComplete => Event<PdfExportCompleteArgs>();

        /// <summary>Triggers before exporting each header cell to PDF document.</summary>
        public Event<PdfHeaderQueryCellInfoEventArgs> PdfHeaderQueryCellInfo => Event<PdfHeaderQueryCellInfoEventArgs>();

        /// <summary>Triggers before exporting each cell to PDF document.</summary>
        public Event<PdfQueryCellInfoEventArgs> PdfQueryCellInfo => Event<PdfQueryCellInfoEventArgs>();

        /// <summary>Triggers after print action is completed.</summary>
        public Event<PrintEventArgs> PrintComplete => Event<PrintEventArgs>();

        /// <summary>Defines the print modes.</summary>
        public Property<FusionGridExportType> PrintMode => Property<FusionGridExportType>(optional: true);

        /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/api/data/query) that will be executed along with data processing.</summary>
        public QueryObject Query => LiveObject<QueryObject>(optional: true, nullable: true);

        /// <summary>Triggered every time a request is made to access cell information, element, or data.</summary>
        public Event<QueryCellInfoEventArgs> QueryCellInfo => Event<QueryCellInfoEventArgs>();

        /// <summary>Defines the relationship between parent and child datasource.</summary>
        public Property<string> QueryString => Property<string>(optional: true);

        /// <summary>Triggers when record is clicked.</summary>
        public Event<RecordClickEventArgs> RecordClick => Event<RecordClickEventArgs>();

        /// <summary>Triggers when record is double clicked.</summary>
        public Event<RecordDoubleClickEventArgs> RecordDoubleClick => Event<RecordDoubleClickEventArgs>();

        /// <summary>Defines the resizing behavior of the Grid.</summary>
        public ResizeSettingsModel ResizeSettings => LiveObject<ResizeSettingsModel>(optional: true);

        /// <summary>Triggers when column resize starts.</summary>
        public Event<ResizeArgs> ResizeStart => Event<ResizeArgs>();

        /// <summary>Triggers when column resize ends.</summary>
        public Event<ResizeArgs> ResizeStop => Event<ResizeArgs>();

        /// <summary>Triggers on column resizing.</summary>
        public Event<ResizeArgs> Resizing => Event<ResizeArgs>();

        /// <summary>Triggered every time a request is made to access row information, element, or data.</summary>
        public Event<RowDataBoundEventArgs> RowDataBound => Event<RowDataBoundEventArgs>();

        /// <summary>Triggers when a selected row is deselected.</summary>
        public Event<RowDeselectEventArgs> RowDeselected => Event<RowDeselectEventArgs>();

        /// <summary>Triggers before deselecting the selected row.</summary>
        public Event<RowDeselectingEventArgs> RowDeselecting => Event<RowDeselectingEventArgs>();

        /// <summary>Triggers when row elements are dragged (moved) continuously.</summary>
        public Event<RowDragEventArgs> RowDrag => Event<RowDragEventArgs>();

        /// <summary>Triggers when row element's drag(move) starts.</summary>
        public Event<RowDragEventArgs> RowDragStart => Event<RowDragEventArgs>();

        /// <summary>Triggers when row element's before drag(move).</summary>
        public Event<RowDragEventArgs> RowDragStartHelper => Event<RowDragEventArgs>();

        /// <summary>Triggers when row elements are dropped on the target row.</summary>
        public Event<RowDragEventArgs> RowDrop => Event<RowDragEventArgs>();

        /// <summary>Configures the row drop settings.</summary>
        public RowDropSettingsModel RowDropSettings => LiveObject<RowDropSettingsModel>(optional: true);

        /// <summary>Defines the height of Grid rows.</summary>
        public Property<double?> RowHeight => Property<double?>(optional: true);

        /// <summary>Defines the grid row elements rendering direction.</summary>
        public Property<FusionGridRowRenderingDirection> RowRenderingMode => Property<FusionGridRowRenderingDirection>(optional: true);

        /// <summary>Triggers after a row is selected.</summary>
        public Event<RowSelectEventArgs> RowSelected => Event<RowSelectEventArgs>();

        /// <summary>Triggers before row selection occurs.</summary>
        public Event<RowSelectingEventArgs> RowSelecting => Event<RowSelectingEventArgs>();

        /// <summary>The row template that renders customized rows from the given template.</summary>
        public WriteOnly<string> RowTemplate => WriteOnly<string>(optional: true);

        /// <summary>The row template that renders customized rows from the given template.</summary>
        public Callback<RowTemplateArgs, string> RowTemplateCallback => Callback<RowTemplateArgs, string>(name: "rowTemplate", optional: true);

        /// <summary>Configures the search behavior in the Grid.</summary>
        public SearchSettingsModel SearchSettings => LiveObject<SearchSettingsModel>(optional: true);

        /// <summary>The selectedRowIndex allows you to select a row at initial rendering.</summary>
        public Property<int> SelectedRowIndex => Property<int>(optional: true);

        /// <summary>Configures the selection settings.</summary>
        public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>(optional: true);

        /// <summary>If showColumnChooser is set to true, it allows you to dynamically show or hide columns.</summary>
        public Property<bool> ShowColumnChooser => Property<bool>(optional: true);

        /// <summary>If showColumnMenu set to true, then it will enable the column menu options in each columns.</summary>
        public Property<bool> ShowColumnMenu => Property<bool>(optional: true);

        /// <summary>The showHider is used to manipulate column's show/hide operation in the Grid.</summary>
        public ShowHide ShowHider => LiveObject<ShowHide>(optional: true);

        /// <summary>Configures the sort settings.</summary>
        public SortSettingsModel SortSettings => LiveObject<SortSettingsModel>(optional: true);

        /// <summary>Configures the text wrap in the Grid.</summary>
        public TextWrapSettingsModel TextWrapSettings => LiveObject<TextWrapSettingsModel>(optional: true);

        /// <summary>Triggers when toolbar item is clicked.</summary>
        public Event<ClickEventArgs> ToolbarClick => Event<ClickEventArgs>();

        /// <summary>It used to render toolbar template.</summary>
        public WriteOnly<string> ToolbarTemplate => WriteOnly<string>(optional: true);

        /// <summary>It used to render toolbar template.</summary>
        public Callback<ToolbarTemplateArgs, string> ToolbarTemplateCallback => Callback<ToolbarTemplateArgs, string>(name: "toolbarTemplate", optional: true);

        /// <summary>Defines the Grid width.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the Grid width.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>The Clipboard module is used to handle clipboard copy action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Clipboard")]
    public sealed class Clipboard : JsObject
    {
        /// <summary>Copy selected rows or cells data into clipboard.</summary>
        public void Copy(Arg<bool> withHeader) => Method([withHeader]);

        /// <summary>Copy selected rows or cells data into clipboard.</summary>
        public void Copy() => Method();

        /// <summary>Paste data from clipboard to selected cells.</summary>
        public void Paste(Arg<string> data, Arg<int> rowIndex, Arg<int> colIndex) => Method([data, rowIndex, colIndex]);
    }

    /// <summary>Interface for a class ColumnChooserSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnChooserSettingsModel")]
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

    /// <summary>What EJ2 passes or holds as ColumnDataStateChangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnDataStateChangeEventArgs")]
    public sealed class ColumnDataStateChangeEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public ColumnDataStateChangeEventArgsAction Action => LiveObject<ColumnDataStateChangeEventArgsAction>(optional: true);

        /// <summary>Defines the search query.</summary>
        public LiveObjects<PredicateModel> Search => LiveObjects<PredicateModel>(optional: true);

        /// <summary>Defines the filter query.</summary>
        public LiveObjects<PredicateModel> Where => LiveObjects<PredicateModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ColumnDeselectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnDeselectEventArgs")]
    public sealed class ColumnDeselectEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Defines the selected/deselected column index.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected column indexes.</summary>
        public Property<IReadOnlyList<int>> ColumnIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Gets headerCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement HeaderCell => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the target element for column deselect.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ColumnDragEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnDragEventArgs")]
    public sealed class ColumnDragEventArgs : JsObject
    {
        /// <summary>Defines the column object that is dragged.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Defines the type of the element dragged.</summary>
        public Property<string> DraggableType => Property<string>(optional: true);

        /// <summary>Defines the target element from which the drag starts.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for before item render/select event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs")]
    public sealed class MenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Mirrors EJ2's item.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsColumn Column => LiveObject<MenuEventArgsColumn>();
    }

    /// <summary>What EJ2 passes or holds as ColumnMenuOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnMenuOpenEventArgs")]
    public sealed class ColumnMenuOpenEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's column.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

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
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionGridMenuOpenType> ShowSubMenuOn => Property<FusionGridMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ColumnMenuItemModel.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnMenuItemModel")]
    public sealed class ColumnMenuItemModel : JsObject
    {
        /// <summary>Mirrors EJ2's hide.</summary>
        public Property<bool> Hide => Property<bool>(optional: true);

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

    /// <summary>'column menu module used to handle column menu actions'.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnMenu")]
    public sealed class ColumnMenu : JsObject
    {
        /// <summary>Mirrors EJ2's columnMenuHandlerClick.</summary>
        public void ColumnMenuHandlerClick(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);
    }

    /// <summary>What EJ2 passes or holds as ColumnSelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnSelectEventArgs")]
    public sealed class ColumnSelectEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Defines the selected/deselected column index.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected column indexes.</summary>
        public Property<IReadOnlyList<int>> ColumnIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Gets headerCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement HeaderCell => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the previously selected column index.</summary>
        public Property<int> PreviousColumnIndex => Property<int>(optional: true);

        /// <summary>Defines the target element for column selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ColumnSelectingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnSelectingEventArgs")]
    public sealed class ColumnSelectingEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Defines the selected/deselected column index.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected column indexes.</summary>
        public Property<IReadOnlyList<int>> ColumnIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Gets headerCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement HeaderCell => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines whether CTRL key is pressed.</summary>
        public Property<bool> IsCtrlPressed => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines whether SHIFT key is pressed.</summary>
        public Property<bool> IsShiftPressed => Property<bool>(optional: true);

        /// <summary>Defines the previously selected column index.</summary>
        public Property<int> PreviousColumnIndex => Property<int>(optional: true);

        /// <summary>Defines the target element for column selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as CommandClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CommandClickEventArgs")]
    public sealed class CommandClickEventArgs : JsObject
    {
        /// <summary>cancel the CRUD action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current command column .</summary>
        public CommandModel CommandColumn => LiveObject<CommandModel>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the current target element.</summary>
        public HTEle Target => LiveObject<HTEle>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ContextMenuClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ContextMenuClickEventArgs")]
    public sealed class ContextMenuClickEventArgs : JsObject
    {
        /// <summary>Defines the selected chart type from the context menu.</summary>
        public Property<FusionGridChartType> ChartType => Property<FusionGridChartType>(optional: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Defines the Grid instance.</summary>
        public IGrid GridInstance => LiveObject<IGrid>(optional: true);

        /// <summary>Defines the Menu Items.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the selected records from the Grid.</summary>
        public Property<IReadOnlyList<TRow>> Records<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Mirrors EJ2's rowInfo.</summary>
        public RowInfo RowInfo => LiveObject<RowInfo>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ContextMenuOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ContextMenuOpenEventArgs")]
    public sealed class ContextMenuOpenEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's column.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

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
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's rowInfo.</summary>
        public RowInfo RowInfo => LiveObject<RowInfo>(optional: true);

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionGridMenuOpenType> ShowSubMenuOn => Property<FusionGridMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Defines the context menu item model.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ContextMenuItemModel")]
    public sealed class ContextMenuItemModel : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Define the target to show the menu item.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>The ContextMenu module is used to handle context menu actions.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ContextMenu")]
    public sealed class ContextMenu : JsObject
    {
        /// <summary>Mirrors EJ2's cell.</summary>
        public HTMLTableCellElement Cell => LiveObject<HTMLTableCellElement>();

        /// <summary>Mirrors EJ2's chartList.</summary>
        public Property<IReadOnlyList<string>> ChartList => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's contextMenu.</summary>
        public ContextMenuObject ContextMenuValue => LiveObject<ContextMenuObject>(name: "contextMenu");

        /// <summary>Gets the context menu element from the Grid.</summary>
        public ElementObject GetContextMenu() => ReturnedObject<ElementObject>();

        /// <summary>Mirrors EJ2's isOpen.</summary>
        public Property<bool> IsOpen => Property<bool>();

        /// <summary>Mirrors EJ2's row.</summary>
        public HTMLTableRowElement Row => LiveObject<HTMLTableRowElement>();
    }

    /// <summary>Workbook class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Workbook")]
    public sealed class Workbook : JsObject
    {
        /// <summary>Mirrors EJ2's csvLineSeparator.</summary>
        public Property<string> CsvLineSeparator => Property<string>();

        /// <summary>Mirrors EJ2's csvQualifier.</summary>
        public Property<string> CsvQualifier => Property<string>();

        /// <summary>Checks if given year is a leap year.</summary>
        public MethodResult<bool> IsLeapYear(Arg<int> year) => Method<bool>([year]);

        /// <summary>Mirrors EJ2's save.</summary>
        public void Save(Arg<string> fileName, Arg<string> proxyUrl) => Method([fileName, proxyUrl]);

        /// <summary>Mirrors EJ2's save.</summary>
        public void Save(Arg<string> fileName) => Method([fileName]);

        /// <summary>Returns a Promise with a Blob based on the specified BlobSaveType and optional encoding.</summary>
        public void SaveAsBlob(Arg<FusionGridBlobSaveType> blobSaveType, Arg<string> encodingType) => MethodAsync([blobSaveType, encodingType]);

        /// <summary>Returns a Promise with a Blob based on the specified BlobSaveType and optional encoding.</summary>
        public void SaveAsBlob(Arg<FusionGridBlobSaveType> blobSaveType) => MethodAsync([blobSaveType]);
    }

    /// <summary>What EJ2 passes or holds as ActionArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ActionArgs")]
    public sealed class ActionArgs : JsObject
    {
        /// <summary>Mirrors EJ2's axis.</summary>
        public Property<string> Axis => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's endColumnIndex.</summary>
        public Property<int> EndColumnIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's fromColumnUid.</summary>
        public Property<IReadOnlyList<string>> FromColumnUid => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's fromIndex.</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's isMultipleReorder.</summary>
        public Property<bool> IsMultipleReorder => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's rHeight.</summary>
        public Property<double> RHeight => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's requestType.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's startColumnIndex.</summary>
        public Property<int> StartColumnIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's toColumnUid.</summary>
        public Property<string> ToColumnUid => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's toIndex.</summary>
        public Property<int> ToIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's translateX.</summary>
        public Property<double> TranslateX => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's vTableWidth.</summary>
        public Property<double> VTableWidth => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's virtualEndIndex.</summary>
        public Property<int> VirtualEndIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's virtualStartIndex.</summary>
        public Property<int> VirtualStartIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Grid.dataBound.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.dataBound")]
    public sealed class DataBoundEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DataSourceChangedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataSourceChangedEventArgs")]
    public sealed class DataSourceChangedEventArgs : JsObject
    {
        /// <summary>Defines the current action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the index value.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets key, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Key => Property<string>(optional: true);

        /// <summary>Defines the query.</summary>
        public QueryObject Query => LiveObject<QueryObject>(optional: true);

        /// <summary>Defines the current action type.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Defines the state of the performed action.</summary>
        public DataStateChangeEventArgs State => LiveObject<DataStateChangeEventArgs>(optional: true);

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

    /// <summary>Custom data service event types.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataStateChangeEventArgs")]
    public sealed class DataStateChangeEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public DataStateChangeEventArgsAction Action => LiveObject<DataStateChangeEventArgsAction>(optional: true);

        /// <summary>Defines the grouped field names.</summary>
        public Property<IReadOnlyList<string>> Group => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>defines the lazy load group.</summary>
        public Property<bool> IsLazyLoad => Property<bool>(optional: true);

        /// <summary>defines the lazy load group expand action.</summary>
        public Property<bool> OnDemandGroupInfo => Property<bool>(optional: true);

        /// <summary>If count is set true, then the remote service needs to return records and count.</summary>
        public Property<bool> RequiresCounts => Property<bool>(optional: true);

        /// <summary>Defines the search criteria.</summary>
        public LiveObjects<SearchSettingsModel> Search => LiveObjects<SearchSettingsModel>(optional: true);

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

    /// <summary>What EJ2 passes or holds as Grid.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DetailExpandCollapseArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailExpandCollapseArgs")]
    public sealed class DetailExpandCollapseArgs : JsObject
    {
        /// <summary>Cancel the expand/collapse action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the child grid of the current row.</summary>
        public GridModel ChildGrid => LiveObject<GridModel>(optional: true);

        /// <summary>Defines the child grid of the current row.</summary>
        public IGrid ChildGridInstance => LiveObject<IGrid>(optional: true);

        /// <summary>Defines the detail row element.</summary>
        public ElementObject DetailRow => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event", optional: true);

        /// <summary>Defines the parent row element.</summary>
        public ElementObject ParentRow => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DetailDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailDataBoundEventArgs")]
    public sealed class DetailDataBoundEventArgs : JsObject
    {
        /// <summary>Defines the child grid of the current row.</summary>
        public IGrid ChildGrid => LiveObject<IGrid>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the details row element.</summary>
        public ElementObject DetailElement => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Grid.detailTemplate.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.detailTemplate")]
    public sealed class DetailTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>The Edit module is used to handle editing actions.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Edit")]
    public sealed class Edit : JsObject
    {
        /// <summary>To adds a new row at the top with the given data.</summary>
        public void AddRecord<TRow>(Arg<TRow> data, Arg<int> index) => Method([data, index]);

        /// <summary>To adds a new row at the top with the given data.</summary>
        public void AddRecord<TRow>(Arg<TRow> data) => Method([data]);

        /// <summary>To adds a new row at the top with the given data.</summary>
        public void AddRecord() => Method();

        /// <summary>Mirrors EJ2's alertDObj.</summary>
        public Dialog AlertDObj => LiveObject<Dialog>();

        /// <summary>Resets added, edited, and deleted records in the batch mode.</summary>
        public void BatchCancel() => Method();

        /// <summary>Bulk saves added, edited, and deleted records in the batch mode.</summary>
        public void BatchSave() => Method();

        /// <summary>Cancels edited state.</summary>
        public void CloseEdit() => Method();

        /// <summary>Deletes a record with the given options.</summary>
        public void DeleteRecord<TRow>(Arg<Field> fieldname, Arg<TRow> data) => Method([fieldname, data]);

        /// <summary>Deletes a record with the given options.</summary>
        public void DeleteRecord(Arg<Field> fieldname) => Method([fieldname]);

        /// <summary>Deletes a record with the given options.</summary>
        public void DeleteRecord() => Method();

        /// <summary>Deletes a visible row by TR element.</summary>
        public void DeleteRow(TypedSource<HTMLTableRowElement> tr) => Method([(Arg<HTMLTableRowElement>)tr]);

        /// <summary>Mirrors EJ2's deleteRowUid.</summary>
        public Property<string> DeleteRowUid => Property<string>();

        /// <summary>Mirrors EJ2's dialogObj.</summary>
        public Dialog DialogObj => LiveObject<Dialog>();

        /// <summary>Changes a particular cell into edited state based on the row index and field name provided in the batch mode.</summary>
        public void EditCell(Arg<int> index, Arg<Field> field) => Method([index, field]);

        /// <summary>Mirrors EJ2's editCellDialogClose.</summary>
        public Property<bool> EditCellDialogClose => Property<bool>();

        /// <summary>Checks the status of validation at the time of editing.</summary>
        public MethodResult<bool> EditFormValidate() => Method<bool>();

        /// <summary>If Grid is in editable state, you can save a record by invoking endEdit.</summary>
        public void EndEdit() => Method();

        /// <summary>Gets the added, edited,and deleted data before bulk save to the DataSource in batch mode.</summary>
        public MethodResult<FusionGridBatchChanges<TRow>> GetBatchChanges<TRow>() => Method<FusionGridBatchChanges<TRow>>();

        /// <summary>Gets the current value of the edited component.</summary>
        public MethodResult<TRow?> GetCurrentEditCellData<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's isLastRow.</summary>
        public Property<bool> IsLastRow => Property<bool>(optional: true);

        /// <summary>Saves the cell that is currently edited.</summary>
        public void SaveCell() => Method();

        /// <summary>Edits any bound record in the Grid by TR element.</summary>
        public void StartEdit(TypedSource<HTMLTableRowElement> tr) => Method([(Arg<HTMLTableRowElement>)tr]);

        /// <summary>Edits any bound record in the Grid by TR element.</summary>
        public void StartEdit() => Method();

        /// <summary>To update the specified cell by given value without changing into edited state.</summary>
        public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<DateTime> value) => Method([rowIndex, field, value]);

        /// <summary>To update the specified cell by given value without changing into edited state.</summary>
        public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<bool> value) => Method([rowIndex, field, value]);

        /// <summary>To update the specified cell by given value without changing into edited state.</summary>
        public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<double> value) => Method([rowIndex, field, value]);

        /// <summary>To update the specified cell by given value without changing into edited state.</summary>
        public void UpdateCell(Arg<int> rowIndex, Arg<Field> field, Arg<string> value) => Method([rowIndex, field, value]);

        /// <summary>To update the specified row by given values without changing into edited state.</summary>
        public void UpdateRow<TRow>(Arg<int> index, Arg<TRow> data) => Method([index, data]);
    }

    /// <summary>Interface for a class EditSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "EditSettingsModel")]
    public sealed class EditSettingsModel : JsObject
    {
        /// <summary>If allowAdding is set to true, new records can be added to the Grid.</summary>
        public Property<bool> AllowAdding => Property<bool>(optional: true);

        /// <summary>If allowDeleting is set to true, existing record can be deleted from the Grid.</summary>
        public Property<bool> AllowDeleting => Property<bool>(optional: true);

        /// <summary>If allowEditOnDblClick is set to false, Grid will not allow editing of a record on double click.</summary>
        public Property<bool> AllowEditOnDblClick => Property<bool>(optional: true);

        /// <summary>If allowEditing is set to true, values can be updated in the existing record.</summary>
        public Property<bool> AllowEditing => Property<bool>(optional: true);

        /// <summary>If allowNextRowEdit is set to true, editing is done to next row.</summary>
        public Property<bool> AllowNextRowEdit => Property<bool>(optional: true);

        /// <summary>Defines the dialog params to edit.</summary>
        public IDialogUI Dialog => LiveObject<IDialogUI>(optional: true);

        /// <summary>Defines the custom edit elements for the dialog footer template.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the custom edit elements for the dialog header template.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the mode to edit.</summary>
        public Property<FusionGridEditMode> Mode => Property<FusionGridEditMode>(optional: true);

        /// <summary>Defines the position of adding a new row.</summary>
        public Property<FusionGridNewRowPosition> NewRowPosition => Property<FusionGridNewRowPosition>(optional: true);

        /// <summary>If showAddNewRow is set to true, it indicates whether to display the add new form by default in the grid.</summary>
        public Property<bool> ShowAddNewRow => Property<bool>(optional: true);

        /// <summary>if showConfirmDialog is set to false, confirm dialog does not show when batch changes are saved or discarded.</summary>
        public Property<bool> ShowConfirmDialog => Property<bool>(optional: true);

        /// <summary>If showDeleteConfirmDialog is set to true, confirm dialog will show delete action.</summary>
        public Property<bool> ShowDeleteConfirmDialog => Property<bool>(optional: true);

        /// <summary>Defines the custom edit elements for the dialog template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Grid.emptyRecordTemplate.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.emptyRecordTemplate")]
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
        public Property<FusionGridAggregateTemplateType> Type => Property<FusionGridAggregateTemplateType>(optional: true);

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

    /// <summary>What EJ2 passes or holds as ExcelExport.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExport")]
    public sealed class ExcelExportObject : JsObject
    {
        /// <summary>Export Grid to Excel file.</summary>
        public void Map<TRow>(TypedSource<IGrid> grid, Arg<FusionGridExcelExportProperties<TRow>> exportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook> workbook, Arg<bool> isCsv, Arg<bool> isBlob) => MethodAsync([(Arg<IGrid>)grid, exportProperties, isMultipleExport, (Arg<Workbook>)workbook, isCsv, isBlob], name: "Map");

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();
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
        public Column Column => LiveObject<Column>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the hyperlink.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the image details.</summary>
        public Image Image => LiveObject<Image>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public ExcelStyle Style => LiveObject<ExcelStyle>(optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value", optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ExportDetailDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailDataBoundEventArgs")]
    public sealed class ExportDetailDataBoundEventArgs : JsObject
    {
        /// <summary>Defines the PDF grid current cell.</summary>
        public PdfGridCell Cell => LiveObject<PdfGridCell>(optional: true);

        /// <summary>Defines the child grid of the current row.</summary>
        public IGrid ChildGrid => LiveObject<IGrid>(optional: true);

        /// <summary>Gets exportProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportDetailDataBoundEventArgsExportProperties ExportProperties => LiveObject<ExportDetailDataBoundEventArgsExportProperties>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ExportDetailTemplateEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailTemplateEventArgs")]
    public sealed class ExportDetailTemplateEventArgs : JsObject
    {
        /// <summary>Defines the action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Defines the grid object.</summary>
        public IGrid GridInstance => LiveObject<IGrid>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportDetailTemplateEventArgsRow Row => LiveObject<ExportDetailTemplateEventArgsRow>(optional: true);

        /// <summary>Define the detail template values.</summary>
        public DetailTemplateProperties Value => LiveObject<DetailTemplateProperties>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ExportGroupCaptionEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportGroupCaptionEventArgs")]
    public sealed class ExportGroupCaptionEventArgs : JsObject
    {
        /// <summary>Defines the group caption text.</summary>
        public Property<string> CaptionText => Property<string>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportGroupCaptionEventArgsData Data => LiveObject<ExportGroupCaptionEventArgsData>(optional: true);

        /// <summary>Defines the style of the grouped cell.</summary>
        public PdfStyle Style => LiveObject<PdfStyle>(optional: true);

        /// <summary>Defines the export type.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Filter module is used to handle filtering action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Filter")]
    public sealed class Filter : JsObject
    {
        /// <summary>Mirrors EJ2's actualData.</summary>
        public Property<IReadOnlyList<string>> ActualData => Property<IReadOnlyList<string>>();

        /// <summary>Clears all the filtered rows of the Grid.</summary>
        public void ClearFiltering(Arg<IReadOnlyList<string>> fields) => Method([fields]);

        /// <summary>Clears all the filtered rows of the Grid.</summary>
        public void ClearFiltering() => Method();

        /// <summary>Mirrors EJ2's customOperators.</summary>
        public CustomOperators CustomOperators => LiveObject<CustomOperators>();

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator, Arg<bool> isForeignColumn) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator, isForeignColumn]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator, Arg<bool> isForeignColumn) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator, isForeignColumn]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator, Arg<bool> isForeignColumn) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator, isForeignColumn]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator, Arg<bool> isForeignColumn) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator, isForeignColumn]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator, Arg<bool> isForeignColumn) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator, isForeignColumn]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator, Arg<bool> isForeignColumn) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator, isForeignColumn]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator, Arg<bool> isForeignColumn) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator, isForeignColumn]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator, Arg<bool> isForeignColumn) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator, isForeignColumn]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue, Arg<TRow> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn<TRow>(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<TRow> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<DateTime> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<bool>> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<bool> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<double> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<double>> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<string> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<FusionGridFilterOperator> filterOperator, Arg<IReadOnlyList<string>> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Mirrors EJ2's filterObjIndex.</summary>
        public Property<int> FilterObjIndex => Property<int>();

        /// <summary>Mirrors EJ2's prevFilterObject.</summary>
        public PredicateModel PrevFilterObject => LiveObject<PredicateModel>();

        /// <summary>Renders checkbox items in Menu filter dialog.</summary>
        public HTEle RenderCheckboxOnFilterMenu() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's skipStringInput.</summary>
        public Property<IReadOnlyList<string>> SkipStringInput => Property<IReadOnlyList<string>>();
    }

    /// <summary>Interface for a class FilterSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "FilterSettingsModel")]
    public sealed class FilterSettingsModel : JsObject
    {
        /// <summary>Specifies the columns to be filtered at initial rendering of the Grid.</summary>
        public LiveObjects<PredicateModel> Columns => LiveObjects<PredicateModel>(optional: true);

        /// <summary>If enableCaseSensitivity is set to true then searches grid records with exact match based on the filter operator.</summary>
        public Property<bool> EnableCaseSensitivity => Property<bool>(optional: true);

        /// <summary>If enableInfiniteScrolling set to true, then the data will be loaded in Checkbox filter Popup content, when the scrollbar reaches the end.</summary>
        public Property<bool> EnableInfiniteScrolling => Property<bool>(optional: true);

        /// <summary>If ignoreAccent set to true, then filter ignores the diacritic characters or accents while filtering.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>Defines the time delay (in milliseconds) in filtering records when the Immediate mode of filter bar is set.</summary>
        public Property<double> ImmediateModeDelay => Property<double>(optional: true);

        /// <summary>If enableInfiniteScrolling set to true, For on demand request, Gets data from the parent data source based on given number of records count.</summary>
        public Property<int> ItemsCount => Property<int>(optional: true);

        /// <summary>Defines the loading indicator.</summary>
        public Property<FusionGridIndicatorType> LoadingIndicator => Property<FusionGridIndicatorType>(optional: true);

        /// <summary>Defines the filter bar modes.</summary>
        public Property<FusionGridFilterBarMode> Mode => Property<FusionGridFilterBarMode>(optional: true);

        /// <summary>The operators is used to override the default operators in filter menu.</summary>
        public ICustomOptr Operators => LiveObject<ICustomOptr>(optional: true, nullable: true);

        /// <summary>If 'showFilterBarOperator' is set to true, then it renders the dropdownlist component to select the operator in filterbar input.</summary>
        public Property<bool> ShowFilterBarOperator => Property<bool>(optional: true);

        /// <summary>Shows or hides the filtered status message on the pager.</summary>
        public Property<bool> ShowFilterBarStatus => Property<bool>(optional: true);

        /// <summary>Defines options for filtering type.</summary>
        public Property<FusionGridFilterType> Type => Property<FusionGridFilterType>(optional: true);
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

    /// <summary>Represents Grid Column model class.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Column")]
    public sealed class Column : JsObject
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
        public Property<FusionGridClipMode> ClipMode => Property<FusionGridClipMode>();

        /// <summary>commands provides an option to display command buttons in every cell.</summary>
        public LiveObjects<CommandModel> Commands => LiveObjects<CommandModel>(nullable: true);

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public WriteOnly<FusionGridDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionGridDataResult<TRow>>(name: "dataSource");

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

        /// <summary>Defines the IEditCell object to customize default edit cell.</summary>
        public IEditCell Edit => LiveObject<IEditCell>();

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

        /// <summary>It is used to customize the default filter options for a specific columns.</summary>
        public IFilter Filter => LiveObject<IFilter>();

        /// <summary>The filterBarTemplate is used to add a custom component instead of default input component for filter bar.</summary>
        public IFilterUI FilterBarTemplate => LiveObject<IFilterUI>(nullable: true);

        /// <summary>Defines the filter template/UI that used as filter for a particular column.</summary>
        public WriteOnly<string> FilterTemplate => WriteOnly<string>();

        /// <summary>Defines the mapping column name of the foreign data source.</summary>
        public Property<string?> ForeignKeyField => Property<string?>();

        /// <summary>Defines the display column name from the foreign data source which will be obtained from comparing local and foreign data.</summary>
        public Property<string?> ForeignKeyValue => Property<string?>();

        /// <summary>defines which side the column need to freeze The available built-in freeze directions are Left - Freeze the column at left side.</summary>
        public Property<FusionGridFreeze> Freeze => Property<FusionGridFreeze>();

        /// <summary>Defines the header template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string?> HeaderText => Property<string?>();

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionGridPdfHAlign?> HeaderTextAlign => Property<FusionGridPdfHAlign?>();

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
        public Property<FusionGridPdfHAlign> TextAlign => Property<FusionGridPdfHAlign>();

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

    /// <summary>Grid data module is used to generate query and data source.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Data")]
    public sealed class Data : JsObject
    {
        /// <summary>Mirrors EJ2's foreignKeyDataState.</summary>
        public PendingState ForeignKeyDataState => LiveObject<PendingState>();

        /// <summary>Generates a query based on the current grid configuration.</summary>
        public QueryObject GenerateQuery(Arg<bool> skipPage, Arg<bool> skipGroup) => ReturnedObject<QueryObject>([skipPage, skipGroup]);

        /// <summary>Generates a query based on the current grid configuration.</summary>
        public QueryObject GenerateQuery(Arg<bool> skipPage) => ReturnedObject<QueryObject>([skipPage]);

        /// <summary>Generates a query based on the current grid configuration.</summary>
        public QueryObject GenerateQuery() => ReturnedObject<QueryObject>();

        /// <summary>Mirrors EJ2's getForeignKeyDataState.</summary>
        public PendingState GetForeignKeyDataState() => ReturnedObject<PendingState>();

        /// <summary>Mirrors EJ2's getState.</summary>
        public PendingState GetState() => ReturnedObject<PendingState>();

        /// <summary>Mirrors EJ2's getStateEventArgument.</summary>
        public PendingState GetStateEventArgument(TypedSource<QueryObject> query) => ReturnedObject<PendingState>([(Arg<QueryObject>)query]);

        /// <summary>Mirrors EJ2's setForeignKeyDataState.</summary>
        public void SetForeignKeyDataState(TypedSource<PendingState> state) => Method([(Arg<PendingState>)state]);

        /// <summary>Mirrors EJ2's setState.</summary>
        public MethodResult<TRow?> SetState<TRow>(TypedSource<PendingState> state) => Method<TRow?>([(Arg<PendingState>)state]);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>Interface for a class AggregateColumn.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateColumnModel")]
    public sealed class AggregateColumnModel : JsObject
    {
        /// <summary>Defines the column name to display the aggregate value.</summary>
        public Property<string?> ColumnName => Property<string?>(optional: true);

        /// <summary>Defines the column name to perform aggregation.</summary>
        public Property<string?> Field => Property<string?>(optional: true);

        /// <summary>Defines the footer cell template as a string for the aggregate column.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the group caption cell template as a string for the aggregate column.</summary>
        public WriteOnly<string> GroupCaptionTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the group footer cell template as a string for the aggregate column.</summary>
        public WriteOnly<string> GroupFooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the aggregate type of a particular column.</summary>
        public Property<string?> Type => Property<string?>(optional: true);
    }

    /// <summary>The Group module is used to handle group action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Group")]
    public sealed class Group : JsObject
    {
        /// <summary>Clears all the grouped columns of the Grid.</summary>
        public void ClearGrouping() => Method();

        /// <summary>Collapses all the grouped rows of the Grid.</summary>
        public void CollapseAll() => Method();

        /// <summary>Expands all the grouped rows of the Grid.</summary>
        public void ExpandAll() => Method();

        /// <summary>Expands or collapses grouped rows by target element.</summary>
        public void ExpandCollapseRows(TypedSource<ElementObject> target) => Method([(Arg<ElementObject>)target]);

        /// <summary>Groups a column by column name.</summary>
        public void GroupColumn(Arg<Field> columnName) => Method([columnName]);

        /// <summary>Ungroups a column by column name.</summary>
        public void UngroupColumn(Arg<Field> columnName) => Method([columnName]);
    }

    /// <summary>Interface for a class GroupSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "GroupSettingsModel")]
    public sealed class GroupSettingsModel : JsObject
    {
        /// <summary>If allowReordering is set to true, Grid allows the grouped elements to be reordered.</summary>
        public Property<bool> AllowReordering => Property<bool>(optional: true);

        /// <summary>The Caption Template allows user to display the string or HTML element in group caption.</summary>
        public WriteOnly<string> CaptionTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the column names to group at initial rendering of the Grid.</summary>
        public Property<IReadOnlyList<string>> Columns => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>If disablePageWiseAggregates set to true, then the group aggregate value will be calculated from the whole data instead of paged data and two requests will be made for each page when Grid bound with remote service.</summary>
        public Property<bool> DisablePageWiseAggregates => Property<bool>(optional: true);

        /// <summary>The Lazy load grouping, allows the Grid to render only the initial level caption rows in collapsed state while grouping.</summary>
        public Property<bool> EnableLazyLoading => Property<bool>(optional: true);

        /// <summary>If showDropArea is set to true, the group drop area element will be visible at the top of the Grid.</summary>
        public Property<bool> ShowDropArea => Property<bool>(optional: true);

        /// <summary>If showGroupedColumn is set to false, it hides the grouped column after grouping.</summary>
        public Property<bool> ShowGroupedColumn => Property<bool>(optional: true);

        /// <summary>If showToggleButton set to true, then the toggle button will be showed in the column headers which can be used to group or ungroup columns by clicking them.</summary>
        public Property<bool> ShowToggleButton => Property<bool>(optional: true);

        /// <summary>If showUngroupButton set to false, then ungroup button is hidden in dropped element.</summary>
        public Property<bool> ShowUngroupButton => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as HeaderCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "HeaderCellInfoEventArgs")]
    public sealed class HeaderCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the cell element.</summary>
        public ElementObject Node => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Infinite Scrolling class.</summary>
    [Mirrors("@syncfusion/ej2-grids", "InfiniteScroll")]
    public sealed class InfiniteScroll : JsObject
    {
        /// <summary>Mirrors EJ2's getModuleName.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();
    }

    /// <summary>Interface for a class InfiniteScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "InfiniteScrollSettingsModel")]
    public sealed class InfiniteScrollSettingsModel : JsObject
    {
        /// <summary>If enableCache is set to true, the Grid will cache the loaded data to be reused next time it is needed.</summary>
        public Property<bool> EnableCache => Property<bool>(optional: true);

        /// <summary>Defines the number of blocks that will render at the initial Grid rendering.</summary>
        public Property<double> InitialBlocks => Property<double>(optional: true);

        /// <summary>Defines the number of blocks to be maintained in Grid while settings enableCache as true.</summary>
        public Property<double> MaxBlocks => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Grid.isRowPinned.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.isRowPinned")]
    public sealed class IsRowPinnedEventArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Argument0<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as Grid.isRowSelectable.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.isRowSelectable")]
    public sealed class IsRowSelectableEventArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Argument0<TRow>() => Argument<TRow>(0);
    }

    /// <summary>KeyboardEvent objects describe a user interaction with the keyboard; each event describes a single interaction between the user and a key (or combination of a key with modifier keys) on the keyboard.</summary>
    [Mirrors("lib.dom", "KeyboardEvent")]
    public sealed class KeyboardEvent : JsObject
    {
        /// <summary>The KeyboardEvent.altKey read-only property is a boolean value that indicates if the alt key (Option or ⌥ on macOS) was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.code property represents a physical key on the keyboard (as opposed to the character generated by pressing the key).</summary>
        public ReadOnly<string> Code => ReadOnly<string>();

        /// <summary>The KeyboardEvent.ctrlKey read-only property returns a boolean value that indicates if the control key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The KeyboardEvent interface's key read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>();

        /// <summary>The KeyboardEvent.metaKey read-only property returning a boolean value that indicates if the Meta key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The KeyboardEvent.shiftKey read-only property is a boolean value that indicates if the shift key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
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
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Specifies on which event keyboardEvents class should listen for key press.</summary>
        public Property<string> EventName => Property<string>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Specifies the listener when keyboard actions is performed.</summary>
        public Event<KeyboardEventArgs> KeyAction => Event<KeyboardEventArgs>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind<TRow>(Arg<TRow> newChanges) => Method([newChanges]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();
    }

    /// <summary>What EJ2 passes or holds as LazyLoadArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "LazyLoadArgs")]
    public sealed class LazyLoadArgs : JsObject
    {
        /// <summary>Cancel the expand/collapse action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the caption row element.</summary>
        public HTMLTableRowElement CaptionRowElement => LiveObject<HTMLTableRowElement>(optional: true);

        /// <summary>Defines whether get rows from group cache or make a request.</summary>
        public Property<bool> EnableCaching => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Grid.load.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.load")]
    public sealed class LoadEventArgs : JsObject
    {
    }

    /// <summary>Interface for a class LoadingIndicator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "LoadingIndicatorModel")]
    public sealed class LoadingIndicatorModel : JsObject
    {
        /// <summary>Defines the loading indicator.</summary>
        public Property<FusionGridIndicatorType> IndicatorType => Property<FusionGridIndicatorType>(optional: true);
    }

    /// <summary>Interface for a class PageSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PageSettingsModel")]
    public sealed class PageSettingsModel : JsObject
    {
        /// <summary>Defines the current page number of the pager.</summary>
        public Property<int> CurrentPage => Property<int>(optional: true);

        /// <summary>If enableQueryString set to true, then it pass current page information as a query string along with the URL while navigating to other page.</summary>
        public Property<bool> EnableQueryString => Property<bool>(optional: true);

        /// <summary>Defines the number of pages to be displayed in the pager container.</summary>
        public Property<int> PageCount => Property<int>(optional: true);

        /// <summary>Defines the number of records to be displayed per page.</summary>
        public Property<int> PageSize => Property<int>(optional: true);

        /// <summary>Defines the template which renders customized elements in pager instead of default elements.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>The Page module is used to render pager and handle paging action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Page")]
    public sealed class Page : JsObject
    {
        /// <summary>Navigates to the target page according to the given number.</summary>
        public void GoToPage(Arg<int> pageNo) => Method([pageNo]);

        /// <summary>Refreshes the page count, pager information, and external message.</summary>
        public void Refresh() => Method();

        /// <summary>Defines the text of the external message.</summary>
        public void UpdateExternalMessage(Arg<string> message) => Method([message]);
    }

    /// <summary>What EJ2 passes or holds as Grid.pagerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.pagerTemplate")]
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

    /// <summary>What EJ2 passes or holds as ParentDetails.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ParentDetails")]
    public sealed class ParentDetailsObject : JsObject
    {
        /// <summary>Mirrors EJ2's parentID.</summary>
        public Property<string> ParentID => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentInstObj.</summary>
        public IGrid ParentInstObj => LiveObject<IGrid>(optional: true);

        /// <summary>Mirrors EJ2's parentKeyField.</summary>
        public Property<string> ParentKeyField => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentKeyFieldValue.</summary>
        public Property<string> ParentKeyFieldValue => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentPrimaryKeys.</summary>
        public Property<IReadOnlyList<string>> ParentPrimaryKeys => Property<IReadOnlyList<string>>(optional: true);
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

    /// <summary>PDF Export module is used to handle the exportToPDF action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExport")]
    public sealed class PdfExportObject : JsObject
    {
        /// <summary>Used to map the input data.</summary>
        public void Map<TRow>(TypedSource<IGrid> parent, Arg<FusionGridPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport, Arg<TRow> pdfDoc, Arg<bool> isBlob) => MethodAsync([(Arg<IGrid>)parent, pdfExportProperties, isMultipleExport, pdfDoc, isBlob], name: "Map");

        /// <summary>Used to map the input data.</summary>
        public void Map<TRow>(TypedSource<IGrid> parent, Arg<FusionGridPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport, Arg<TRow> pdfDoc) => MethodAsync([(Arg<IGrid>)parent, pdfExportProperties, isMultipleExport, pdfDoc], name: "Map");

        /// <summary>Used to map the input data.</summary>
        public void Map<TRow>(TypedSource<IGrid> parent, Arg<FusionGridPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([(Arg<IGrid>)parent, pdfExportProperties, isMultipleExport], name: "Map");

        /// <summary>Used to map the input data.</summary>
        public void Map<TRow>(TypedSource<IGrid> parent, Arg<FusionGridPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([(Arg<IGrid>)parent, pdfExportProperties], name: "Map");

        /// <summary>Used to map the input data.</summary>
        public void Map(TypedSource<IGrid> parent) => MethodAsync([(Arg<IGrid>)parent], name: "Map");

        /// <summary>Used to map the input data.</summary>
        public void Map() => MethodAsync(name: "Map");

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();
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
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public PdfStyle Style => LiveObject<PdfStyle>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Print module is used to handle print action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Print")]
    public sealed class PrintObject : JsObject
    {
        /// <summary>By default, prints all the Grid pages and hides the pager.</summary>
        public void Print() => Method();
    }

    /// <summary>Query class is used to build query which is used by the DataManager to communicate with datasource.</summary>
    [Mirrors("@syncfusion/ej2-data", "Query")]
    public sealed class QueryObject : JsObject
    {
        /// <summary>Adds additional parameter which will be sent along with the request which will be generated while DataManager execute.</summary>
        public QueryObject AddParams(Arg<string> key, Arg<string> value) => ReturnedObject<QueryObject>([key, value]);

        /// <summary>Aggregate the data with given type and field name.</summary>
        public QueryObject Aggregate(Arg<string> type, Arg<Field> field) => ReturnedObject<QueryObject>([type, field]);

        /// <summary>Creates deep copy of the Query object.</summary>
        public QueryObject Clone() => ReturnedObject<QueryObject>();

        /// <summary>Executes query with the given DataManager.</summary>
        public void Execute() => MethodAsync();

        /// <summary>Executes query with the local datasource.</summary>
        public MethodResult<IReadOnlyList<TRow>> ExecuteLocal<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Expands the related table.</summary>
        public QueryObject Expand<TRow>(Arg<IReadOnlyList<TRow>> tables) => ReturnedObject<QueryObject>([tables]);

        /// <summary>Expands the related table.</summary>
        public QueryObject Expand(Arg<string> tables) => ReturnedObject<QueryObject>([tables]);

        /// <summary>Sets the foreign key which is used to get data from the related table.</summary>
        public QueryObject ForeignKey(Arg<string> key) => ReturnedObject<QueryObject>([key]);

        /// <summary>Specifies the name of table to retrieve data in query execution.</summary>
        public QueryObject From(Arg<string> tableName) => ReturnedObject<QueryObject>([tableName]);

        /// <summary>Groups data with the given field name.</summary>
        public QueryObject Group(Arg<Field> fieldName) => ReturnedObject<QueryObject>([fieldName]);

        /// <summary>Gets data based on the given page index and size.</summary>
        public QueryObject Page(Arg<int> pageIndex, Arg<int> pageSize) => ReturnedObject<QueryObject>([pageIndex, pageSize]);

        /// <summary>Gets data based on the given start and end index.</summary>
        public QueryObject Range(Arg<double> start, Arg<double> end) => ReturnedObject<QueryObject>([start, end]);

        /// <summary>It is used to get total number of records in the DataManager execution result.</summary>
        public QueryObject RequiresCount() => ReturnedObject<QueryObject>();

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => ReturnedObject<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<bool> searchKey, Arg<Field> fieldNames) => ReturnedObject<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<double> searchKey, Arg<Field> fieldNames) => ReturnedObject<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<string> searchKey, Arg<Field> fieldNames) => ReturnedObject<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<bool> searchKey) => ReturnedObject<QueryObject>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<double> searchKey) => ReturnedObject<QueryObject>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public QueryObject Search(Arg<string> searchKey) => ReturnedObject<QueryObject>([searchKey]);

        /// <summary>Selects specified columns from the data source.</summary>
        public QueryObject Select(Arg<Field> fieldNames) => ReturnedObject<QueryObject>([fieldNames]);

        /// <summary>Sets the primary key.</summary>
        public QueryObject SetKey(Arg<Field> field) => ReturnedObject<QueryObject>([field]);

        /// <summary>Skips data with given number of records count from the top of the data source.</summary>
        public QueryObject Skip(Arg<double> nos) => ReturnedObject<QueryObject>([nos]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public QueryObject SortBy(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => ReturnedObject<QueryObject>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public QueryObject SortBy(Arg<Field> fieldName, Arg<string> comparer) => ReturnedObject<QueryObject>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public QueryObject SortBy(Arg<Field> fieldName) => ReturnedObject<QueryObject>([fieldName]);

        /// <summary>Sorts data in descending order.</summary>
        public QueryObject SortByDesc(Arg<Field> fieldName) => ReturnedObject<QueryObject>([fieldName]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public QueryObject SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction, Arg<string> foreignKeyValue) => ReturnedObject<QueryObject>([fieldName, comparer, isFromGroup, direction, foreignKeyValue]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public QueryObject SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction) => ReturnedObject<QueryObject>([fieldName, comparer, isFromGroup, direction]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public QueryObject SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => ReturnedObject<QueryObject>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public QueryObject SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer) => ReturnedObject<QueryObject>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public QueryObject SortByForeignKey(Arg<Field> fieldName) => ReturnedObject<QueryObject>([fieldName]);

        /// <summary>Gets data from the top of the data source based on given number of records count.</summary>
        public QueryObject Take(Arg<double> nos) => ReturnedObject<QueryObject>([nos]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool> value) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double> value) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string> value) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool> value) => ReturnedObject<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double> value) => ReturnedObject<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string> value) => ReturnedObject<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName, Arg<string> @operator) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName, Arg<string> @operator) => ReturnedObject<QueryObject>([fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(TypedSource<Predicate> fieldName) => ReturnedObject<QueryObject>([(Arg<Predicate>)fieldName]);

        /// <summary>Filter data with given filter criteria.</summary>
        public QueryObject Where(Arg<Field> fieldName) => ReturnedObject<QueryObject>([fieldName]);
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
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the current action.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Defines the no.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RecordClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RecordClickEventArgs")]
    public sealed class RecordClickEventArgs : JsObject
    {
        /// <summary>Defines the cell element.</summary>
        public ElementObject Cell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the cell index.</summary>
        public Property<int> CellIndex => Property<int>(optional: true);

        /// <summary>Defines the column object.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event", optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the target element.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();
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
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event", optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the target element.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);
    }

    /// <summary>The Reorder module is used for reordering columns.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Reorder")]
    public sealed class Reorder : JsObject
    {
        /// <summary>Changes the position of the Grid columns by field index.</summary>
        public void ReorderColumnByIndex(Arg<int> fromIndex, Arg<int> toIndex) => Method([fromIndex, toIndex]);

        /// <summary>Reorders a column in the Grid using column models.</summary>
        public void ReorderColumnByModel(TypedSource<Column> fromColumn, TypedSource<Column> toColumn) => Method([(Arg<Column>)fromColumn, (Arg<Column>)toColumn]);

        /// <summary>Changes the position of the Grid columns by field index.</summary>
        public void ReorderColumnByTargetIndex(Arg<Field> fieldName, Arg<int> toIndex) => Method([fieldName, toIndex]);

        /// <summary>Changes the position of the Grid columns by field names.</summary>
        public void ReorderColumns(Arg<Field> fromFName, Arg<Field> toFName) => Method([fromFName, toFName]);
    }

    /// <summary>Interface for a class ResizeSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ResizeSettingsModel")]
    public sealed class ResizeSettingsModel : JsObject
    {
        /// <summary>Defines the mode of Grid column resizing.</summary>
        public Property<FusionGridResizeMode> Mode => Property<FusionGridResizeMode>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ResizeArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ResizeArgs")]
    public sealed class ResizeArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the resizing column details.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RowDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDataBoundEventArgs")]
    public sealed class RowDataBoundEventArgs : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines whether the row should be select or not.</summary>
        public Property<bool> IsSelectable => Property<bool>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the row height.</summary>
        public Property<double> RowHeight => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RowDeselectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDeselectEventArgs")]
    public sealed class RowDeselectEventArgs : JsObject
    {
        /// <summary>Defines whether header checkbox is clicked or not.</summary>
        public Property<bool> IsHeaderCheckboxClicked => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for row deselect.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RowDeselectingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDeselectingEventArgs")]
    public sealed class RowDeselectingEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines whether header checkbox is clicked or not.</summary>
        public Property<bool> IsHeaderCheckboxClicked => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for row deselect.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RowDragEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDragEventArgs")]
    public sealed class RowDragEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Defines the target element from index.</summary>
        public Property<int> DropIndex => Property<int>(optional: true);

        /// <summary>Defines the drag element from index.</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Gets originalEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public RowDragEventArgsOriginalEvent OriginalEvent => LiveObject<RowDragEventArgsOriginalEvent>(optional: true);

        /// <summary>Defines the selected row's element.</summary>
        public LiveObjects<ElementObject> Rows => LiveObjects<ElementObject>(optional: true);

        /// <summary>Defines the target element from which drag starts.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets cloneElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement CloneElement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets dragelement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Dragelement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets selectedRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public LiveObjects<HTMLElement> SelectedRow => LiveObjects<HTMLElement>(optional: true);
    }

    /// <summary>Reorder module is used to handle row reordering.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDD")]
    public sealed class RowDD : JsObject
    {
        /// <summary>Mirrors EJ2's reorderRows.</summary>
        public void ReorderRows(Arg<IReadOnlyList<int>> fromIndexes, Arg<int> toIndex) => Method([fromIndexes, toIndex]);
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
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public RowSelectEventArgsForeignKeyData ForeignKeyData => LiveObject<RowSelectEventArgsForeignKeyData>(optional: true);

        /// <summary>Defines whether header checkbox is clicked or not.</summary>
        public Property<bool> IsHeaderCheckboxClicked => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the previously selected row.</summary>
        public ElementObject PreviousRow => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected row index.</summary>
        public Property<int> PreviousRowIndex => Property<int>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets isHeaderCheckBoxClicked, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsHeaderCheckBoxClicked => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RowSelectingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowSelectingEventArgs")]
    public sealed class RowSelectingEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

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
        public ElementObject PreviousRow => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected row index.</summary>
        public Property<int> PreviousRowIndex => Property<int>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Grid.rowTemplate.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.rowTemplate")]
    public sealed class RowTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets age, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Age => Property<double>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Id => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets ward, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Ward => Property<string>();
    }

    /// <summary>The Scroll module is used to handle scrolling behaviour.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Scroll")]
    public sealed class Scroll : JsObject
    {
        /// <summary>Refresh makes the Grid adoptable with the height of parent container.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's updateFrozenShadow.</summary>
        public void UpdateFrozenShadow(TypedSource<HTEle> content) => Method([(Arg<HTEle>)content]);

        /// <summary>Mirrors EJ2's updateFrozenShadow.</summary>
        public void UpdateFrozenShadow() => Method();
    }

    /// <summary>The Search module is used to handle search action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Search")]
    public sealed class SearchObject : JsObject
    {
        /// <summary>Searches Grid records by given key.</summary>
        public void Search(Arg<string> searchString) => Method([searchString]);
    }

    /// <summary>Interface for a class SearchSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SearchSettingsModel")]
    public sealed class SearchSettingsModel : JsObject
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

    /// <summary>The Selection module is used to handle cell and row selection.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Selection")]
    public sealed class Selection : JsObject
    {
        /// <summary>Mirrors EJ2's checkBoxState.</summary>
        public Property<bool> CheckBoxState => Property<bool>();

        /// <summary>Deselects the currently selected cells.</summary>
        public void ClearCellSelection() => Method();

        /// <summary>Clear the column selection.</summary>
        public void ClearColumnSelection(Arg<int> clearIndex) => Method([clearIndex]);

        /// <summary>Clear the column selection.</summary>
        public void ClearColumnSelection() => Method();

        /// <summary>Deselects the currently selected rows.</summary>
        public void ClearRowSelection() => Method();

        /// <summary>Deselects the currently selected rows and cells.</summary>
        public void ClearSelection() => Method();

        /// <summary>Mirrors EJ2's destroyAutoFillElements.</summary>
        public void DestroyAutoFillElements() => Method();

        /// <summary>Mirrors EJ2's getCurrentBatchRecordChanges.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetCurrentBatchRecordChanges<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Gets the collection of selected records.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetSelectedRecords<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's isColumnSelected.</summary>
        public Property<bool> IsColumnSelected => Property<bool>();

        /// <summary>Mirrors EJ2's isPartialSelection.</summary>
        public Property<bool> IsPartialSelection => Property<bool>();

        /// <summary>Selects a cell by the given index.</summary>
        public void SelectCell(Arg<FusionGridIndex> cellIndex, Arg<bool> isToggle) => Method([cellIndex, isToggle]);

        /// <summary>Selects a cell by the given index.</summary>
        public void SelectCell(Arg<FusionGridIndex> cellIndex) => Method([cellIndex]);

        /// <summary>Selects a collection of cells by row and column indexes.</summary>
        public void SelectCells(Arg<IReadOnlyList<FusionGridSelectedCell>> rowCellIndexes) => Method([rowCellIndexes]);

        /// <summary>Selects a range of cells from start and end indexes.</summary>
        public void SelectCellsByRange(Arg<FusionGridIndex> startIndex, Arg<FusionGridIndex> endIndex) => Method([startIndex, endIndex]);

        /// <summary>Selects a range of cells from start and end indexes.</summary>
        public void SelectCellsByRange(Arg<FusionGridIndex> startIndex) => Method([startIndex]);

        /// <summary>Select the column by passing start column index.</summary>
        public void SelectColumn(Arg<int> index) => Method([index]);

        /// <summary>Select the column with existing column by passing column index.</summary>
        public void SelectColumnWithExisting(Arg<int> startIndex) => Method([startIndex]);

        /// <summary>Select the columns by passing column indexes.</summary>
        public void SelectColumns(Arg<IReadOnlyList<int>> columnIndexes) => Method([columnIndexes]);

        /// <summary>Select the columns by passing start and end column index.</summary>
        public void SelectColumnsByRange(Arg<int> startIndex, Arg<int> endIndex) => Method([startIndex, endIndex]);

        /// <summary>Select the columns by passing start and end column index.</summary>
        public void SelectColumnsByRange(Arg<int> startIndex) => Method([startIndex]);

        /// <summary>Selects a row by the given index.</summary>
        public void SelectRow(Arg<int> index, Arg<bool> isToggle) => Method([index, isToggle]);

        /// <summary>Selects a row by the given index.</summary>
        public void SelectRow(Arg<int> index) => Method([index]);

        /// <summary>Selects a collection of rows by index.</summary>
        public void SelectRows(Arg<IReadOnlyList<int>> rowIndexes) => Method([rowIndexes]);

        /// <summary>Selects a range of rows from start and end row indexes.</summary>
        public void SelectRowsByRange(Arg<int> startIndex, Arg<int> endIndex) => Method([startIndex, endIndex]);

        /// <summary>Selects a range of rows from start and end row indexes.</summary>
        public void SelectRowsByRange(Arg<int> startIndex) => Method([startIndex]);
    }

    /// <summary>Interface for a class SelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SelectionSettingsModel")]
    public sealed class SelectionSettingsModel : JsObject
    {
        /// <summary>If 'allowColumnSelection' set to true, then the user can able to select the columns.</summary>
        public Property<bool> AllowColumnSelection => Property<bool>(optional: true);

        /// <summary>The cell selection modes are flow and box.</summary>
        public Property<FusionGridCellSelectionMode> CellSelectionMode => Property<FusionGridCellSelectionMode>(optional: true);

        /// <summary>Defines options for checkbox selection Mode.</summary>
        public Property<FusionGridCheckboxSelectionType> CheckboxMode => Property<FusionGridCheckboxSelectionType>(optional: true);

        /// <summary>If 'checkboxOnly' set to true, then the Grid selection is allowed only through checkbox.</summary>
        public Property<bool> CheckboxOnly => Property<bool>(optional: true);

        /// <summary>If 'enableSimpleMultiRowSelection' set to true, then the user can able to perform multiple row selection with single clicks.</summary>
        public Property<bool> EnableSimpleMultiRowSelection => Property<bool>(optional: true);

        /// <summary>If 'enableToggle' set to true, then the user can able to perform toggle for the selected row.</summary>
        public Property<bool> EnableToggle => Property<bool>(optional: true);

        /// <summary>Grid supports row, cell, and both (row and cell) selection mode.</summary>
        public Property<FusionGridSelectionMode> Mode => Property<FusionGridSelectionMode>(optional: true);

        /// <summary>If 'persistSelection' set to true, then the Grid selection is persisted on all operations.</summary>
        public Property<bool> PersistSelection => Property<bool>(optional: true);

        /// <summary>Defines options for selection type.</summary>
        public Property<FusionGridSelectionType> Type => Property<FusionGridSelectionType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExportHeaders.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportHeaders")]
    public sealed class ExportHeaders : JsObject
    {
    }

    /// <summary>The ShowHide module is used to control column visibility.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ShowHide")]
    public sealed class ShowHide : JsObject
    {
        /// <summary>Mirrors EJ2's addEventListener.</summary>
        public void AddEventListener() => Method();

        /// <summary>Hides a column by column name.</summary>
        public void Hide(Arg<Field> columnName, Arg<string> hideBy) => Method([columnName, hideBy]);

        /// <summary>Hides a column by column name.</summary>
        public void Hide(Arg<Field> columnName) => Method([columnName]);

        /// <summary>Mirrors EJ2's resetColumnState.</summary>
        public void ResetColumnState() => Method();

        /// <summary>Shows a column by column name.</summary>
        public void Show(Arg<Field> columnName, Arg<string> showBy) => Method([columnName, showBy]);

        /// <summary>Shows a column by column name.</summary>
        public void Show(Arg<Field> columnName) => Method([columnName]);
    }

    /// <summary>The Sort module is used to handle sorting action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Sort")]
    public sealed class Sort : JsObject
    {
        /// <summary>Clears all the sorted columns of the Grid.</summary>
        public void ClearSorting() => Method();

        /// <summary>Sorts a column with the given options.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionGridSortDirection> direction, Arg<bool> isMultiSort) => Method([columnName, direction, isMultiSort]);

        /// <summary>Sorts a column with the given options.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionGridSortDirection> direction) => Method([columnName, direction]);
    }

    /// <summary>Interface for a class SortSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SortSettingsModel")]
    public sealed class SortSettingsModel : JsObject
    {
        /// <summary>If allowUnsort set to false the user can not get the grid in unsorted state by clicking the sorted column header.</summary>
        public Property<bool> AllowUnsort => Property<bool>(optional: true);

        /// <summary>Specifies the columns to sort at initial rendering of Grid.</summary>
        public LiveObjects<SortDescriptorModel> Columns => LiveObjects<SortDescriptorModel>(optional: true);
    }

    /// <summary>Interface for a class TextWrapSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TextWrapSettingsModel")]
    public sealed class TextWrapSettingsModel : JsObject
    {
        /// <summary>The wrapMode property defines how the text in the grid cells should be wrapped.</summary>
        public Property<FusionGridWrapMode> WrapMode => Property<FusionGridWrapMode>(optional: true);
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

    /// <summary>The Toolbar module is used to handle ToolBar actions.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Toolbar")]
    public sealed class ToolbarObject : JsObject
    {
        /// <summary>Destroys the ToolBar.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getFocusableToolbarItems.</summary>
        public LiveObjects<ElementObject> GetFocusableToolbarItems() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's toolbar.</summary>
        public NavigationsToolbar Toolbar => LiveObject<NavigationsToolbar>();
    }

    /// <summary>What EJ2 passes or holds as Grid.toolbarTemplate.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.toolbarTemplate")]
    public sealed class ToolbarTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel")]
    public sealed class ActionBeginEventArgsFilterModel : JsObject
    {
        /// <summary>Gets cBox, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement CBox => LiveObject<HTMLElement>();

        /// <summary>Gets cBoxFalse, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement CBoxFalse => LiveObject<HTMLElement>();

        /// <summary>Gets cBoxTrue, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement CBoxTrue => LiveObject<HTMLElement>();

        /// <summary>Gets customFilterOperators, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelCustomFilterOperators CustomFilterOperators => LiveObject<ActionBeginEventArgsFilterModelCustomFilterOperators>();

        /// <summary>Gets customQuery, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> CustomQuery => Property<bool>(optional: true);

        /// <summary>Gets dialogObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelDialogObj DialogObj => LiveObject<ActionBeginEventArgsFilterModelDialogObj>(optional: true);

        /// <summary>Gets dlg, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Dlg => LiveObject<HTMLElement>();

        /// <summary>Gets eventHandlers, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelEventHandlers EventHandlers => LiveObject<ActionBeginEventArgsFilterModelEventHandlers>();

        /// <summary>Gets existingPredicate, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelExistingPredicate ExistingPredicate => LiveObject<ActionBeginEventArgsFilterModelExistingPredicate>();

        /// <summary>Gets filterState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FilterState => Property<bool>();

        /// <summary>Gets foreignKeyQuery, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelForeignKeyQuery ForeignKeyQuery => LiveObject<ActionBeginEventArgsFilterModelForeignKeyQuery>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets infiniteDataCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> InfiniteDataCount => Property<int>();

        /// <summary>Gets infiniteInitialLoad, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteInitialLoad => Property<bool>();

        /// <summary>Gets infiniteLocalSelectAll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteLocalSelectAll => Property<bool>();

        /// <summary>Gets infiniteQueryExecutionPending, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteQueryExecutionPending => Property<bool>();

        /// <summary>Gets infiniteRenderMod, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteRenderMod => Property<bool>();

        /// <summary>Gets infiniteScrollAppendDiff, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> InfiniteScrollAppendDiff => Property<double>();

        /// <summary>Gets infiniteSearchValChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteSearchValChange => Property<bool>();

        /// <summary>Gets infiniteSkipCnt, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> InfiniteSkipCnt => Property<double>();

        /// <summary>Gets isCheckboxFilterTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCheckboxFilterTemplate => Property<bool>();

        /// <summary>Gets isDevice, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDevice => Property<bool>();

        /// <summary>Gets isExcel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExcel => Property<bool>();

        /// <summary>Gets isFiltered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> IsFiltered => Property<double>();

        /// <summary>Gets localInfiniteSelectAllClicked, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> LocalInfiniteSelectAllClicked => Property<bool>();

        /// <summary>Gets localInfiniteSelectionInteracted, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> LocalInfiniteSelectionInteracted => Property<bool>();

        /// <summary>Gets localeObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelLocaleObj LocaleObj => LiveObject<ActionBeginEventArgsFilterModelLocaleObj>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelOptions Options => LiveObject<ActionBeginEventArgsFilterModelOptions>();

        /// <summary>Gets parent, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelParent Parent => LiveObject<ActionBeginEventArgsFilterModelParent>();

        /// <summary>Gets prevInfiniteScrollDirection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PrevInfiniteScrollDirection => Property<string>();

        /// <summary>Gets renderEmpty, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RenderEmpty => Property<bool>();

        /// <summary>Gets sBox, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement SBox => LiveObject<HTMLElement>();

        /// <summary>Gets sIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement SIcon => LiveObject<HTMLElement>();

        /// <summary>Gets sInput, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement SInput => LiveObject<HTMLElement>();

        /// <summary>Gets searchBox, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement SearchBox => LiveObject<HTMLElement>();

        /// <summary>Gets searchHandler, which EJ2 passes here at run time (seen by the probe).</summary>
        public void SearchHandler() => Method(optional: true);

        /// <summary>Gets searchInputArgs, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelSearchInputArgs SearchInputArgs => LiveObject<ActionBeginEventArgsFilterModelSearchInputArgs>();

        /// <summary>Gets spinner, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Spinner => LiveObject<HTMLElement>();

        /// <summary>Gets valueFormatter, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelValueFormatter ValueFormatter => LiveObject<ActionBeginEventArgsFilterModelValueFormatter>();

        /// <summary>Gets values, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsFilterModelValues Values => LiveObject<ActionBeginEventArgsFilterModelValues>();
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.foreignKeyData")]
    public sealed class ActionBeginEventArgsForeignKeyData : JsObject
    {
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

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.query.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.query")]
    public sealed class ActionBeginEventArgsQuery : JsObject
    {
        /// <summary>Gets fKey, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FKey => Property<string>();

        /// <summary>Gets isChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChild => Property<bool>();

        /// <summary>Gets isCountRequired, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCountRequired => Property<bool>();

        /// <summary>Gets key, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Key => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel")]
    public sealed class ActionCompleteEventArgsFilterModel : JsObject
    {
        /// <summary>Gets cBox, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement CBox => LiveObject<HTMLElement>();

        /// <summary>Gets cBoxFalse, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement CBoxFalse => LiveObject<HTMLElement>();

        /// <summary>Gets cBoxTrue, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement CBoxTrue => LiveObject<HTMLElement>();

        /// <summary>Gets cmenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Cmenu => LiveObject<HTMLElement>();

        /// <summary>Gets customFilterOperators, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelCustomFilterOperators CustomFilterOperators => LiveObject<ActionCompleteEventArgsFilterModelCustomFilterOperators>();

        /// <summary>Gets customQuery, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> CustomQuery => Property<bool>();

        /// <summary>Gets dialogObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelDialogObj DialogObj => LiveObject<ActionCompleteEventArgsFilterModelDialogObj>();

        /// <summary>Gets dlg, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Dlg => LiveObject<HTMLElement>();

        /// <summary>Gets eventHandlers, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelEventHandlers EventHandlers => LiveObject<ActionCompleteEventArgsFilterModelEventHandlers>();

        /// <summary>Gets existingPredicate, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelExistingPredicate ExistingPredicate => LiveObject<ActionCompleteEventArgsFilterModelExistingPredicate>();

        /// <summary>Gets filterState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FilterState => Property<bool>();

        /// <summary>Gets foreignKeyQuery, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelForeignKeyQuery ForeignKeyQuery => LiveObject<ActionCompleteEventArgsFilterModelForeignKeyQuery>();

        /// <summary>Gets fullData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> FullData<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets infiniteDataCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> InfiniteDataCount => Property<int>();

        /// <summary>Gets infiniteInitialLoad, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteInitialLoad => Property<bool>();

        /// <summary>Gets infiniteLocalSelectAll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteLocalSelectAll => Property<bool>();

        /// <summary>Gets infiniteQueryExecutionPending, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteQueryExecutionPending => Property<bool>();

        /// <summary>Gets infiniteRenderMod, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteRenderMod => Property<bool>();

        /// <summary>Gets infiniteScrollAppendDiff, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> InfiniteScrollAppendDiff => Property<double>();

        /// <summary>Gets infiniteSearchValChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InfiniteSearchValChange => Property<bool>();

        /// <summary>Gets infiniteSkipCnt, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> InfiniteSkipCnt => Property<double>();

        /// <summary>Gets isCMenuOpen, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCMenuOpen => Property<bool>();

        /// <summary>Gets isCheckboxFilterTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCheckboxFilterTemplate => Property<bool>();

        /// <summary>Gets isDevice, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDevice => Property<bool>();

        /// <summary>Gets isExcel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExcel => Property<bool>();

        /// <summary>Gets isFiltered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> IsFiltered => Property<double>();

        /// <summary>Gets itemsCnt, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ItemsCnt => Property<double>();

        /// <summary>Gets localInfiniteSelectAllClicked, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> LocalInfiniteSelectAllClicked => Property<bool>();

        /// <summary>Gets localInfiniteSelectionInteracted, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> LocalInfiniteSelectionInteracted => Property<bool>();

        /// <summary>Gets localeObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelLocaleObj LocaleObj => LiveObject<ActionCompleteEventArgsFilterModelLocaleObj>();

        /// <summary>Gets menu, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Menu => LiveObject<HTMLElement>();

        /// <summary>Gets options, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelOptions Options => LiveObject<ActionCompleteEventArgsFilterModelOptions>();

        /// <summary>Gets parent, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelParent Parent => LiveObject<ActionCompleteEventArgsFilterModelParent>();

        /// <summary>Gets prevInfiniteScrollDirection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PrevInfiniteScrollDirection => Property<string>();

        /// <summary>Gets renderEmpty, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RenderEmpty => Property<bool>();

        /// <summary>Gets result, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelResult Result => LiveObject<ActionCompleteEventArgsFilterModelResult>();

        /// <summary>Gets sBox, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement SBox => LiveObject<HTMLElement>();

        /// <summary>Gets sIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement SIcon => LiveObject<HTMLElement>();

        /// <summary>Gets sInput, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement SInput => LiveObject<HTMLElement>();

        /// <summary>Gets searchBox, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement SearchBox => LiveObject<HTMLElement>();

        /// <summary>Gets searchHandler, which EJ2 passes here at run time (seen by the probe).</summary>
        public void SearchHandler() => Method();

        /// <summary>Gets searchInputArgs, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelSearchInputArgs SearchInputArgs => LiveObject<ActionCompleteEventArgsFilterModelSearchInputArgs>();

        /// <summary>Gets spinner, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Spinner => LiveObject<HTMLElement>();

        /// <summary>Gets valueFormatter, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelValueFormatter ValueFormatter => LiveObject<ActionCompleteEventArgsFilterModelValueFormatter>();

        /// <summary>Gets values, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsFilterModelValues Values => LiveObject<ActionCompleteEventArgsFilterModelValues>();
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.foreignKeyData")]
    public sealed class ActionCompleteEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeBatchSaveArgs.batchChanges.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeBatchSaveArgs.batchChanges")]
    public sealed class BeforeBatchSaveArgsBatchChanges : JsObject
    {
        /// <summary>Gets addedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> AddedRecords<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets changedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ChangedRecords<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets deletedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> DeletedRecords<TRow>() => Property<IReadOnlyList<TRow>>();
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstance : JsObject
    {
        /// <summary>Gets allowMaxHeight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowMaxHeight => Property<bool>();

        /// <summary>Gets allowServerDataBinding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Gets bulkChanges, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceBulkChanges BulkChanges => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceBulkChanges>();

        /// <summary>Gets calculatezIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> CalculatezIndex => Property<bool>();

        /// <summary>Gets changedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceChangedProperties ChangedProperties => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceChangedProperties>();

        /// <summary>Gets childChangedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceChildChangedProperties ChildChangedProperties => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceChildChangedProperties>();

        /// <summary>Gets clonedEle, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement ClonedEle => LiveObject<HTMLElement>();

        /// <summary>Gets closeIconClickEventHandler, which EJ2 passes here at run time (seen by the probe).</summary>
        public void CloseIconClickEventHandler() => Method();

        /// <summary>Gets dialogOpen, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DialogOpen => Property<bool>();

        /// <summary>Gets dlgClosedBy, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DlgClosedBy => Property<string>();

        /// <summary>Gets dlgOverlayClickEventHandler, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DlgOverlayClickEventHandler() => Method();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets finalUpdate, which EJ2 passes here at run time (seen by the probe).</summary>
        public void FinalUpdate() => Method();

        /// <summary>Gets ignoreCollectionWatch, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Gets initialRender, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> InitialRender => Property<bool>();

        /// <summary>Gets isAngular, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Gets isComplexArraySetter, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsComplexArraySetter => Property<bool>();

        /// <summary>Gets isDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Gets isProtectedOnChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsProtectedOnChange => Property<bool>();

        /// <summary>Gets isReact, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Gets isReactHybrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReactHybrid => Property<bool>();

        /// <summary>Gets isRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRendered => Property<bool>();

        /// <summary>Gets isServerRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Gets isStringTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsStringTemplate => Property<bool>();

        /// <summary>Gets isVue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Gets keyDownHandler, which EJ2 passes here at run time (seen by the probe).</summary>
        public void KeyDownHandler() => Method();

        /// <summary>Gets l10n, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceL10n L10n => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceL10n>();

        /// <summary>Gets localObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceLocalObserver LocalObserver => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceLocalObserver>();

        /// <summary>Gets modelObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceModelObserver ModelObserver => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceModelObserver>();

        /// <summary>Gets moduleLoader, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceModuleLoader ModuleLoader => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceModuleLoader>();

        /// <summary>Gets needsID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> NeedsID => Property<bool>();

        /// <summary>Gets oldProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceOldProperties OldProperties => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceOldProperties>();

        /// <summary>Gets popupObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstancePopupObj PopupObj => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstancePopupObj>();

        /// <summary>Gets preventVisibility, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PreventVisibility => Property<bool>();

        /// <summary>Gets primaryButtonEle, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement PrimaryButtonEle => LiveObject<HTMLElement>();

        /// <summary>Gets properties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceProperties Properties => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceProperties>();

        /// <summary>Gets randomId, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceRandomId RandomId => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceRandomId>();

        /// <summary>Gets refreshing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Refreshing => Property<bool>();

        /// <summary>Gets storeActiveElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement StoreActiveElement => LiveObject<HTMLElement>();

        /// <summary>Gets targetEle, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement TargetEle => LiveObject<HTMLElement>();

        /// <summary>Gets tooltipIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TooltipIndex => Property<int>();

        /// <summary>Gets tooltipInstance, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeCustomFilterOpenEventArgsDialogInstanceTooltipInstance TooltipInstance => LiveObject<BeforeCustomFilterOpenEventArgsDialogInstanceTooltipInstance>();
    }

    /// <summary>What EJ2 passes or holds as BeforeDataBoundArgs.actionArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeDataBoundArgs.actionArgs")]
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

    /// <summary>What EJ2 passes or holds as BeforeDataBoundArgs.aggregates.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeDataBoundArgs.aggregates")]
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

        /// <summary>Mirrors EJ2's page.</summary>
        public Property<int> Page => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's startIndex.</summary>
        public Property<int> StartIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject")]
    public sealed class BeforeExcelExportEventArgsGridObject : JsObject
    {
        /// <summary>Gets addNewRowFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AddNewRowFocus => Property<bool>();

        /// <summary>Gets aggregateModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectAggregateModule AggregateModule => LiveObject<BeforeExcelExportEventArgsGridObjectAggregateModule>(optional: true);

        /// <summary>Gets allowServerDataBinding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Gets ariaService, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectAriaService AriaService => LiveObject<BeforeExcelExportEventArgsGridObjectAriaService>();

        /// <summary>Gets asyncTimeOut, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> AsyncTimeOut => Property<double>();

        /// <summary>Gets autoFitColumnsResize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoFitColumnsResize => Property<bool>();

        /// <summary>Gets bulkChanges, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectBulkChanges BulkChanges => LiveObject<BeforeExcelExportEventArgsGridObjectBulkChanges>();

        /// <summary>Gets changedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectChangedProperties ChangedProperties => LiveObject<BeforeExcelExportEventArgsGridObjectChangedProperties>();

        /// <summary>Gets checkAllRows, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckAllRows => Property<string>();

        /// <summary>Gets childChangedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectChildChangedProperties ChildChangedProperties => LiveObject<BeforeExcelExportEventArgsGridObjectChildChangedProperties>();

        /// <summary>Gets clipboardModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectClipboardModule ClipboardModule => LiveObject<BeforeExcelExportEventArgsGridObjectClipboardModule>();

        /// <summary>Gets componentRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ComponentRefresh() => Method();

        /// <summary>Gets contentModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectContentModule ContentModule => LiveObject<BeforeExcelExportEventArgsGridObjectContentModule>();

        /// <summary>Gets contentRowIndexes, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectContentRowIndexes ContentRowIndexes => LiveObject<BeforeExcelExportEventArgsGridObjectContentRowIndexes>();

        /// <summary>Gets dataBoundFunction, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DataBoundFunction() => Method();

        /// <summary>Gets defaultChartLocale, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectDefaultChartLocale DefaultChartLocale => LiveObject<BeforeExcelExportEventArgsGridObjectDefaultChartLocale>();

        /// <summary>Gets defaultLocale, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectDefaultLocale DefaultLocale => LiveObject<BeforeExcelExportEventArgsGridObjectDefaultLocale>();

        /// <summary>Gets detailRowModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectDetailRowModule DetailRowModule => LiveObject<BeforeExcelExportEventArgsGridObjectDetailRowModule>();

        /// <summary>Gets detailTemplateFn, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DetailTemplateFn() => Method();

        /// <summary>Gets editModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectEditModule EditModule => LiveObject<BeforeExcelExportEventArgsGridObjectEditModule>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets enableDeepCompare, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableDeepCompare => Property<bool>();

        /// <summary>Gets enableLogger, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableLogger => Property<bool>();

        /// <summary>Gets enableSeamlessScrolling, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableSeamlessScrolling => Property<bool>();

        /// <summary>Gets excelExportModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectExcelExportModule ExcelExportModule => LiveObject<BeforeExcelExportEventArgsGridObjectExcelExportModule>();

        /// <summary>Gets expandedRows, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectExpandedRows ExpandedRows => LiveObject<BeforeExcelExportEventArgsGridObjectExpandedRows>();

        /// <summary>Gets filterModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectFilterModule FilterModule => LiveObject<BeforeExcelExportEventArgsGridObjectFilterModule>();

        /// <summary>Gets filterOperators, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectFilterOperators FilterOperators => LiveObject<BeforeExcelExportEventArgsGridObjectFilterOperators>();

        /// <summary>Gets finalUpdate, which EJ2 passes here at run time (seen by the probe).</summary>
        public void FinalUpdate() => Method();

        /// <summary>Gets fixedCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FixedCount => Property<int>();

        /// <summary>Gets fixedcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Fixedcount => Property<double>();

        /// <summary>Gets focusModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectFocusModule FocusModule => LiveObject<BeforeExcelExportEventArgsGridObjectFocusModule>();

        /// <summary>Gets footerElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement FooterElement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets freezeColumnRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FreezeColumnRefresh => Property<bool>();

        /// <summary>Gets frozenLeftCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FrozenLeftCount => Property<int>();

        /// <summary>Gets frozenRightCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FrozenRightCount => Property<int>();

        /// <summary>Gets getShowHideService, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectGetShowHideService GetShowHideService => LiveObject<BeforeExcelExportEventArgsGridObjectGetShowHideService>();

        /// <summary>Gets gridPager, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement GridPager => LiveObject<HTMLElement>();

        /// <summary>Gets groupModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectGroupModule GroupModule => LiveObject<BeforeExcelExportEventArgsGridObjectGroupModule>();

        /// <summary>Gets headerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectHeaderModule HeaderModule => LiveObject<BeforeExcelExportEventArgsGridObjectHeaderModule>();

        /// <summary>Gets ignoreCollectionWatch, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Gets isAddNewRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAddNewRow => Property<bool>();

        /// <summary>Gets isAngular, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Gets isAutoFitColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoFitColumns => Property<bool>();

        /// <summary>Gets isAutoGen, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoGen => Property<bool>();

        /// <summary>Gets isAutoGenerateColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoGenerateColumns => Property<bool>();

        /// <summary>Gets isChangeDataSourceCall, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChangeDataSourceCall => Property<bool>();

        /// <summary>Gets isCheckBoxSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCheckBoxSelection => Property<bool>();

        /// <summary>Gets isComplexArraySetter, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsComplexArraySetter => Property<bool>();

        /// <summary>Gets isDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Gets isEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsEdit => Property<bool>();

        /// <summary>Gets isExportGrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExportGrid => Property<bool>();

        /// <summary>Gets isInitial, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInitial => Property<bool>();

        /// <summary>Gets isInitialLoad, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInitialLoad => Property<bool>();

        /// <summary>Gets isManualRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsManualRefresh => Property<bool>();

        /// <summary>Gets isPersistSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPersistSelection => Property<bool>();

        /// <summary>Gets isPreparedFrozenColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPreparedFrozenColumns => Property<bool>();

        /// <summary>Gets isPreventScrollEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPreventScrollEvent => Property<bool>();

        /// <summary>Gets isProtectedOnChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsProtectedOnChange => Property<bool>();

        /// <summary>Gets isReact, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Gets isReactHybrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReactHybrid => Property<bool>();

        /// <summary>Gets isRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRendered => Property<bool>();

        /// <summary>Gets isServerRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Gets isSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSpan => Property<bool>();

        /// <summary>Gets isStringTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsStringTemplate => Property<bool>();

        /// <summary>Gets isVirtualAdaptive, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVirtualAdaptive => Property<bool>();

        /// <summary>Gets isVue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Gets isWidgetsDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsWidgetsDestroyed => Property<bool>();

        /// <summary>Gets islazyloadRequest, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IslazyloadRequest => Property<bool>();

        /// <summary>Gets keyA, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> KeyA => Property<bool>();

        /// <summary>Gets keyConfigs, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectKeyConfigs KeyConfigs => LiveObject<BeforeExcelExportEventArgsGridObjectKeyConfigs>();

        /// <summary>Gets keyboardModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectKeyboardModule KeyboardModule => LiveObject<BeforeExcelExportEventArgsGridObjectKeyboardModule>();

        /// <summary>Gets leftcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Leftcount => Property<double>();

        /// <summary>Gets localObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectLocalObserver LocalObserver => LiveObject<BeforeExcelExportEventArgsGridObjectLocalObserver>();

        /// <summary>Gets localeObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectLocaleObj LocaleObj => LiveObject<BeforeExcelExportEventArgsGridObjectLocaleObj>();

        /// <summary>Gets lockcolPositionCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> LockcolPositionCount => Property<int>();

        /// <summary>Gets loggerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectLoggerModule LoggerModule => LiveObject<BeforeExcelExportEventArgsGridObjectLoggerModule>();

        /// <summary>Gets media, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectMedia Media => LiveObject<BeforeExcelExportEventArgsGridObjectMedia>();

        /// <summary>Gets mediaBindInstance, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectMediaBindInstance MediaBindInstance => LiveObject<BeforeExcelExportEventArgsGridObjectMediaBindInstance>();

        /// <summary>Gets mergeCells, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectMergeCells MergeCells => LiveObject<BeforeExcelExportEventArgsGridObjectMergeCells>();

        /// <summary>Gets mergePersistData, which EJ2 passes here at run time (seen by the probe).</summary>
        public void MergePersistData() => Method();

        /// <summary>Gets mergedColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> MergedColumns => Property<bool>();

        /// <summary>Gets modelObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectModelObserver ModelObserver => LiveObject<BeforeExcelExportEventArgsGridObjectModelObserver>();

        /// <summary>Gets moduleLoader, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectModuleLoader ModuleLoader => LiveObject<BeforeExcelExportEventArgsGridObjectModuleLoader>();

        /// <summary>Gets movableCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> MovableCount => Property<int>();

        /// <summary>Gets movablecount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Movablecount => Property<double>();

        /// <summary>Gets needsID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> NeedsID => Property<bool>();

        /// <summary>Gets oldProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectOldProperties OldProperties => LiveObject<BeforeExcelExportEventArgsGridObjectOldProperties>();

        /// <summary>Gets pageRequireRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PageRequireRefresh => Property<bool>();

        /// <summary>Gets pageTemplateChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PageTemplateChange => Property<bool>();

        /// <summary>Gets pagerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectPagerModule PagerModule => LiveObject<BeforeExcelExportEventArgsGridObjectPagerModule>();

        /// <summary>Gets pdfExportModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectPdfExportModule PdfExportModule => LiveObject<BeforeExcelExportEventArgsGridObjectPdfExportModule>(optional: true);

        /// <summary>Gets pinnedRowIndexes, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectPinnedRowIndexes PinnedRowIndexes => LiveObject<BeforeExcelExportEventArgsGridObjectPinnedRowIndexes>();

        /// <summary>Gets pinnedTopRowKeys, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectPinnedTopRowKeys PinnedTopRowKeys => LiveObject<BeforeExcelExportEventArgsGridObjectPinnedTopRowKeys>();

        /// <summary>Gets prevPageMoving, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PrevPageMoving => Property<bool>();

        /// <summary>Gets preventAutoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PreventAutoFit => Property<bool>();

        /// <summary>Gets printModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectPrintModule PrintModule => LiveObject<BeforeExcelExportEventArgsGridObjectPrintModule>();

        /// <summary>Gets properties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectProperties Properties => LiveObject<BeforeExcelExportEventArgsGridObjectProperties>();

        /// <summary>Gets randomId, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectRandomId RandomId => LiveObject<BeforeExcelExportEventArgsGridObjectRandomId>();

        /// <summary>Gets refreshing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Refreshing => Property<bool>();

        /// <summary>Gets renderModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectRenderModule RenderModule => LiveObject<BeforeExcelExportEventArgsGridObjectRenderModule>();

        /// <summary>Gets reorderModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectReorderModule ReorderModule => LiveObject<BeforeExcelExportEventArgsGridObjectReorderModule>();

        /// <summary>Gets requireTemplateRef, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RequireTemplateRef => Property<bool>();

        /// <summary>Gets resizeModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectResizeModule ResizeModule => LiveObject<BeforeExcelExportEventArgsGridObjectResizeModule>();

        /// <summary>Gets rightcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Rightcount => Property<double>();

        /// <summary>Gets rowUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowUid => Property<double>();

        /// <summary>Gets scrollModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectScrollModule ScrollModule => LiveObject<BeforeExcelExportEventArgsGridObjectScrollModule>();

        /// <summary>Gets searchModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectSearchModule SearchModule => LiveObject<BeforeExcelExportEventArgsGridObjectSearchModule>();

        /// <summary>Gets selectVirtualRowOnAdd, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> SelectVirtualRowOnAdd => Property<bool>();

        /// <summary>Gets selectionModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectSelectionModule SelectionModule => LiveObject<BeforeExcelExportEventArgsGridObjectSelectionModule>();

        /// <summary>Gets serviceLocator, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectServiceLocator ServiceLocator => LiveObject<BeforeExcelExportEventArgsGridObjectServiceLocator>();

        /// <summary>Gets sortModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectSortModule SortModule => LiveObject<BeforeExcelExportEventArgsGridObjectSortModule>();

        /// <summary>Gets tableIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TableIndex => Property<int>();

        /// <summary>Gets tablesCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TablesCount => Property<int>();

        /// <summary>Gets toolTipObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectToolTipObj ToolTipObj => LiveObject<BeforeExcelExportEventArgsGridObjectToolTipObj>();

        /// <summary>Gets toolbarModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectToolbarModule ToolbarModule => LiveObject<BeforeExcelExportEventArgsGridObjectToolbarModule>();

        /// <summary>Gets totalDataRecordsCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TotalDataRecordsCount => Property<int>();

        /// <summary>Gets translateX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TranslateX => Property<double>();

        /// <summary>Gets vGroupOffsets, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectVGroupOffsets VGroupOffsets => LiveObject<BeforeExcelExportEventArgsGridObjectVGroupOffsets>();

        /// <summary>Gets valueFormatterService, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectValueFormatterService ValueFormatterService => LiveObject<BeforeExcelExportEventArgsGridObjectValueFormatterService>();

        /// <summary>Gets visibleFrozenFixed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenFixed => Property<double>();

        /// <summary>Gets visibleFrozenLeft, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenLeft => Property<double>();

        /// <summary>Gets visibleFrozenRight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenRight => Property<double>();

        /// <summary>Gets visibleMovable, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleMovable => Property<double>();

        /// <summary>Gets widthService, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeExcelExportEventArgsGridObjectWidthService WidthService => LiveObject<BeforeExcelExportEventArgsGridObjectWidthService>();
    }

    /// <summary>Represents the dialog component that displays the information and get input from the user.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Dialog")]
    public sealed class Dialog : JsObject
    {
        /// <summary>Specifies the value whether the dialog component can be dragged by the end-user.</summary>
        public Property<bool> AllowDragging => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle> selector) => Method([(Arg<HTEle>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Specifies the boolean value whether the dialog can be closed with the escape key that is used to control the dialog's closing behavior.</summary>
        public Property<bool> CloseOnEscape => Property<bool>();

        /// <summary>Specifies the value that can be displayed in dialog's content area.</summary>
        public WriteOnly<string> Content => WriteOnly<string>();

        /// <summary>Specifies the CSS class name that can be appended with root element of the dialog.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>To destroy the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Event triggers when the dialog is destroyed.</summary>
        public Event<EventObject> Destroyed => Event<EventObject>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enables or disables the persistence of the dialog's dimensions and position state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Specifies the value whether the dialog component can be resized by the end-user.</summary>
        public Property<bool> EnableResize => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Specifies the template value that can be displayed with dialog's footer area.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>();

        /// <summary>Returns the current width and height of the Dialog.</summary>
        public MethodResult<FusionGridDialogDimension> GetDimension() => Method<FusionGridDialogDimension>();

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>Specifies the value that can be displayed in the dialog's title area that can be configured with plain text or HTML elements.</summary>
        public WriteOnly<string> Header => WriteOnly<string>();

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Closes the dialog if it is in visible state.</summary>
        public void Hide(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Closes the dialog if it is in visible state.</summary>
        public void Hide() => Method();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Specifies the Boolean value whether the dialog can be displayed as modal or non-modal.</summary>
        public Property<bool> IsModal => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Specify the min-height of the dialog component.</summary>
        public WriteOnly<double> MinHeightNumber => WriteOnly<double>(name: "minHeight");

        /// <summary>Specify the min-height of the dialog component.</summary>
        public WriteOnly<string> MinHeight => WriteOnly<string>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Refreshes the dialog's position when the user changes its header and footer height/width dynamically.</summary>
        public void RefreshPosition() => Method();

        /// <summary>Mirrors EJ2's sanitizeHelper.</summary>
        public MethodResult<string> SanitizeHelper(Arg<string> value) => Method<string>([value]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind<TRow>(Arg<TRow> newChanges) => Method([newChanges]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Opens the dialog if it is in hidden state.</summary>
        public void Show(Arg<bool> isFullScreen) => Method([isFullScreen]);

        /// <summary>Opens the dialog if it is in hidden state.</summary>
        public void Show() => Method();

        /// <summary>Specifies the value that represents whether the close icon is shown in the dialog component.</summary>
        public Property<bool> ShowCloseIcon => Property<bool>();

        /// <summary>Specifies the value that represents whether the dialog component is visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another component.</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridDrawPosition.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridDrawPosition")]
    public sealed class BeforePdfExportEventArgsGridDrawPosition : JsObject
    {
        /// <summary>Gets xPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> XPosition => Property<double>();

        /// <summary>Gets yPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> YPosition => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject")]
    public sealed class BeforePdfExportEventArgsGridObject : JsObject
    {
        /// <summary>Gets addNewRowFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AddNewRowFocus => Property<bool>();

        /// <summary>Gets aggregateModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectAggregateModule AggregateModule => LiveObject<BeforePdfExportEventArgsGridObjectAggregateModule>();

        /// <summary>Gets allowServerDataBinding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Gets ariaService, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectAriaService AriaService => LiveObject<BeforePdfExportEventArgsGridObjectAriaService>();

        /// <summary>Gets asyncTimeOut, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> AsyncTimeOut => Property<double>();

        /// <summary>Gets autoFitColumnsResize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoFitColumnsResize => Property<bool>();

        /// <summary>Gets bulkChanges, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectBulkChanges BulkChanges => LiveObject<BeforePdfExportEventArgsGridObjectBulkChanges>();

        /// <summary>Gets changedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectChangedProperties ChangedProperties => LiveObject<BeforePdfExportEventArgsGridObjectChangedProperties>();

        /// <summary>Gets checkAllRows, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckAllRows => Property<string>();

        /// <summary>Gets childChangedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectChildChangedProperties ChildChangedProperties => LiveObject<BeforePdfExportEventArgsGridObjectChildChangedProperties>();

        /// <summary>Gets childGridLevel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ChildGridLevel => Property<double>();

        /// <summary>Gets clipboardModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectClipboardModule ClipboardModule => LiveObject<BeforePdfExportEventArgsGridObjectClipboardModule>();

        /// <summary>Gets componentRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ComponentRefresh() => Method();

        /// <summary>Gets contentModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectContentModule ContentModule => LiveObject<BeforePdfExportEventArgsGridObjectContentModule>();

        /// <summary>Gets contentRowIndexes, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectContentRowIndexes ContentRowIndexes => LiveObject<BeforePdfExportEventArgsGridObjectContentRowIndexes>();

        /// <summary>Gets dataBoundFunction, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DataBoundFunction() => Method();

        /// <summary>Gets defaultChartLocale, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectDefaultChartLocale DefaultChartLocale => LiveObject<BeforePdfExportEventArgsGridObjectDefaultChartLocale>();

        /// <summary>Gets defaultLocale, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectDefaultLocale DefaultLocale => LiveObject<BeforePdfExportEventArgsGridObjectDefaultLocale>();

        /// <summary>Gets detailRowModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectDetailRowModule DetailRowModule => LiveObject<BeforePdfExportEventArgsGridObjectDetailRowModule>();

        /// <summary>Gets detailTemplateFn, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DetailTemplateFn() => Method();

        /// <summary>Gets editModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectEditModule EditModule => LiveObject<BeforePdfExportEventArgsGridObjectEditModule>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets enableDeepCompare, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableDeepCompare => Property<bool>();

        /// <summary>Gets enableLogger, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableLogger => Property<bool>();

        /// <summary>Gets enableSeamlessScrolling, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableSeamlessScrolling => Property<bool>();

        /// <summary>Gets excelExportModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectExcelExportModule ExcelExportModule => LiveObject<BeforePdfExportEventArgsGridObjectExcelExportModule>();

        /// <summary>Gets expandedRows, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectExpandedRows ExpandedRows => LiveObject<BeforePdfExportEventArgsGridObjectExpandedRows>();

        /// <summary>Gets filterModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectFilterModule FilterModule => LiveObject<BeforePdfExportEventArgsGridObjectFilterModule>();

        /// <summary>Gets filterOperators, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectFilterOperators FilterOperators => LiveObject<BeforePdfExportEventArgsGridObjectFilterOperators>();

        /// <summary>Gets finalUpdate, which EJ2 passes here at run time (seen by the probe).</summary>
        public void FinalUpdate() => Method();

        /// <summary>Gets fixedCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FixedCount => Property<int>();

        /// <summary>Gets fixedcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Fixedcount => Property<double>();

        /// <summary>Gets focusModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectFocusModule FocusModule => LiveObject<BeforePdfExportEventArgsGridObjectFocusModule>();

        /// <summary>Gets footerElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement FooterElement => LiveObject<HTMLElement>();

        /// <summary>Gets freezeColumnRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FreezeColumnRefresh => Property<bool>();

        /// <summary>Gets frozenLeftCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FrozenLeftCount => Property<int>();

        /// <summary>Gets frozenRightCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FrozenRightCount => Property<int>();

        /// <summary>Gets getShowHideService, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectGetShowHideService GetShowHideService => LiveObject<BeforePdfExportEventArgsGridObjectGetShowHideService>();

        /// <summary>Gets gridPager, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement GridPager => LiveObject<HTMLElement>();

        /// <summary>Gets groupModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectGroupModule GroupModule => LiveObject<BeforePdfExportEventArgsGridObjectGroupModule>();

        /// <summary>Gets headerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectHeaderModule HeaderModule => LiveObject<BeforePdfExportEventArgsGridObjectHeaderModule>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets ignoreCollectionWatch, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Gets isAddNewRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAddNewRow => Property<bool>();

        /// <summary>Gets isAngular, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Gets isAutoFitColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoFitColumns => Property<bool>();

        /// <summary>Gets isAutoGen, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoGen => Property<bool>();

        /// <summary>Gets isAutoGenerateColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoGenerateColumns => Property<bool>();

        /// <summary>Gets isChangeDataSourceCall, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChangeDataSourceCall => Property<bool>();

        /// <summary>Gets isCheckBoxSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCheckBoxSelection => Property<bool>();

        /// <summary>Gets isComplexArraySetter, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsComplexArraySetter => Property<bool>();

        /// <summary>Gets isDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Gets isEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsEdit => Property<bool>();

        /// <summary>Gets isExportGrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExportGrid => Property<bool>();

        /// <summary>Gets isInitial, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInitial => Property<bool>();

        /// <summary>Gets isInitialLoad, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInitialLoad => Property<bool>();

        /// <summary>Gets isManualRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsManualRefresh => Property<bool>();

        /// <summary>Gets isPersistSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPersistSelection => Property<bool>();

        /// <summary>Gets isPreparedFrozenColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPreparedFrozenColumns => Property<bool>();

        /// <summary>Gets isPreventScrollEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPreventScrollEvent => Property<bool>();

        /// <summary>Gets isProtectedOnChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsProtectedOnChange => Property<bool>();

        /// <summary>Gets isReact, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Gets isReactHybrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReactHybrid => Property<bool>();

        /// <summary>Gets isRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRendered => Property<bool>();

        /// <summary>Gets isServerRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Gets isSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSpan => Property<bool>();

        /// <summary>Gets isStringTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsStringTemplate => Property<bool>();

        /// <summary>Gets isVirtualAdaptive, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVirtualAdaptive => Property<bool>();

        /// <summary>Gets isVue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Gets isWidgetsDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsWidgetsDestroyed => Property<bool>();

        /// <summary>Gets islazyloadRequest, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IslazyloadRequest => Property<bool>();

        /// <summary>Gets keyA, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> KeyA => Property<bool>();

        /// <summary>Gets keyConfigs, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectKeyConfigs KeyConfigs => LiveObject<BeforePdfExportEventArgsGridObjectKeyConfigs>();

        /// <summary>Gets keyboardModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectKeyboardModule KeyboardModule => LiveObject<BeforePdfExportEventArgsGridObjectKeyboardModule>();

        /// <summary>Gets leftcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Leftcount => Property<double>();

        /// <summary>Gets localObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectLocalObserver LocalObserver => LiveObject<BeforePdfExportEventArgsGridObjectLocalObserver>();

        /// <summary>Gets localeObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectLocaleObj LocaleObj => LiveObject<BeforePdfExportEventArgsGridObjectLocaleObj>();

        /// <summary>Gets lockcolPositionCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> LockcolPositionCount => Property<int>();

        /// <summary>Gets loggerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectLoggerModule LoggerModule => LiveObject<BeforePdfExportEventArgsGridObjectLoggerModule>();

        /// <summary>Gets media, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectMedia Media => LiveObject<BeforePdfExportEventArgsGridObjectMedia>();

        /// <summary>Gets mediaBindInstance, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectMediaBindInstance MediaBindInstance => LiveObject<BeforePdfExportEventArgsGridObjectMediaBindInstance>();

        /// <summary>Gets mergeCells, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectMergeCells MergeCells => LiveObject<BeforePdfExportEventArgsGridObjectMergeCells>();

        /// <summary>Gets mergePersistData, which EJ2 passes here at run time (seen by the probe).</summary>
        public void MergePersistData() => Method();

        /// <summary>Gets mergedColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> MergedColumns => Property<bool>();

        /// <summary>Gets modelObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectModelObserver ModelObserver => LiveObject<BeforePdfExportEventArgsGridObjectModelObserver>();

        /// <summary>Gets moduleLoader, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectModuleLoader ModuleLoader => LiveObject<BeforePdfExportEventArgsGridObjectModuleLoader>();

        /// <summary>Gets movableCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> MovableCount => Property<int>();

        /// <summary>Gets movablecount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Movablecount => Property<double>();

        /// <summary>Gets needsID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> NeedsID => Property<bool>();

        /// <summary>Gets oldProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectOldProperties OldProperties => LiveObject<BeforePdfExportEventArgsGridObjectOldProperties>();

        /// <summary>Gets pageRequireRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PageRequireRefresh => Property<bool>();

        /// <summary>Gets pageTemplateChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PageTemplateChange => Property<bool>();

        /// <summary>Gets pagerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectPagerModule PagerModule => LiveObject<BeforePdfExportEventArgsGridObjectPagerModule>();

        /// <summary>Gets pdfExportModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectPdfExportModule PdfExportModule => LiveObject<BeforePdfExportEventArgsGridObjectPdfExportModule>();

        /// <summary>Gets pinnedRowIndexes, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectPinnedRowIndexes PinnedRowIndexes => LiveObject<BeforePdfExportEventArgsGridObjectPinnedRowIndexes>();

        /// <summary>Gets pinnedTopRowKeys, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectPinnedTopRowKeys PinnedTopRowKeys => LiveObject<BeforePdfExportEventArgsGridObjectPinnedTopRowKeys>();

        /// <summary>Gets prevPageMoving, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PrevPageMoving => Property<bool>();

        /// <summary>Gets preventAutoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PreventAutoFit => Property<bool>();

        /// <summary>Gets printModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectPrintModule PrintModule => LiveObject<BeforePdfExportEventArgsGridObjectPrintModule>();

        /// <summary>Gets properties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectProperties Properties => LiveObject<BeforePdfExportEventArgsGridObjectProperties>();

        /// <summary>Gets randomId, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectRandomId RandomId => LiveObject<BeforePdfExportEventArgsGridObjectRandomId>();

        /// <summary>Gets refreshing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Refreshing => Property<bool>();

        /// <summary>Gets renderModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectRenderModule RenderModule => LiveObject<BeforePdfExportEventArgsGridObjectRenderModule>();

        /// <summary>Gets reorderModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectReorderModule ReorderModule => LiveObject<BeforePdfExportEventArgsGridObjectReorderModule>();

        /// <summary>Gets requireTemplateRef, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RequireTemplateRef => Property<bool>();

        /// <summary>Gets resizeModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectResizeModule ResizeModule => LiveObject<BeforePdfExportEventArgsGridObjectResizeModule>();

        /// <summary>Gets rightcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Rightcount => Property<double>();

        /// <summary>Gets rowUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowUid => Property<double>();

        /// <summary>Gets scrollModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectScrollModule ScrollModule => LiveObject<BeforePdfExportEventArgsGridObjectScrollModule>();

        /// <summary>Gets searchModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectSearchModule SearchModule => LiveObject<BeforePdfExportEventArgsGridObjectSearchModule>();

        /// <summary>Gets selectVirtualRowOnAdd, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> SelectVirtualRowOnAdd => Property<bool>();

        /// <summary>Gets selectionModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectSelectionModule SelectionModule => LiveObject<BeforePdfExportEventArgsGridObjectSelectionModule>();

        /// <summary>Gets serviceLocator, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectServiceLocator ServiceLocator => LiveObject<BeforePdfExportEventArgsGridObjectServiceLocator>();

        /// <summary>Gets sortModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectSortModule SortModule => LiveObject<BeforePdfExportEventArgsGridObjectSortModule>();

        /// <summary>Gets tableIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TableIndex => Property<int>();

        /// <summary>Gets tablesCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TablesCount => Property<int>();

        /// <summary>Gets toolTipObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectToolTipObj ToolTipObj => LiveObject<BeforePdfExportEventArgsGridObjectToolTipObj>();

        /// <summary>Gets toolbarModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectToolbarModule ToolbarModule => LiveObject<BeforePdfExportEventArgsGridObjectToolbarModule>();

        /// <summary>Gets totalDataRecordsCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TotalDataRecordsCount => Property<int>();

        /// <summary>Gets translateX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TranslateX => Property<double>();

        /// <summary>Gets vGroupOffsets, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectVGroupOffsets VGroupOffsets => LiveObject<BeforePdfExportEventArgsGridObjectVGroupOffsets>();

        /// <summary>Gets valueFormatterService, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectValueFormatterService ValueFormatterService => LiveObject<BeforePdfExportEventArgsGridObjectValueFormatterService>();

        /// <summary>Gets visibleFrozenFixed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenFixed => Property<double>();

        /// <summary>Gets visibleFrozenLeft, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenLeft => Property<double>();

        /// <summary>Gets visibleFrozenRight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenRight => Property<double>();

        /// <summary>Gets visibleMovable, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleMovable => Property<double>();

        /// <summary>Gets widthService, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGridObjectWidthService WidthService => LiveObject<BeforePdfExportEventArgsGridObjectWidthService>();
    }

    /// <summary>What EJ2 passes or holds as BeginEditArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeginEditArgs.foreignKeyData")]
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

    /// <summary>What EJ2 passes or holds as CellEditArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellEditArgs.foreignKeyData")]
    public sealed class CellEditArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as CellEditArgs.validationRules.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellEditArgs.validationRules")]
    public sealed class CellEditArgsValidationRules : JsObject
    {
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

    /// <summary>What EJ2 passes or holds as CellSelectEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellSelectEventArgs.foreignKeyData")]
    public sealed class CellSelectEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as CellSelectingEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CellSelectingEventArgs.foreignKeyData")]
    public sealed class CellSelectingEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ColumnDataStateChangeEventArgs.action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnDataStateChangeEventArgs.action")]
    public sealed class ColumnDataStateChangeEventArgsAction : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets columnName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnName => Property<string>();

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Interface for a class Predicate.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PredicateModel")]
    public sealed class PredicateModel : JsObject
    {
        /// <summary>Defines the condition to add the new predicates on existing predicate with "and"/"or" operator.</summary>
        public Property<string> Condition => Property<string>(optional: true);

        /// <summary>Defines the field name of the filter column.</summary>
        public Property<string> Field => Property<string>(optional: true);

        /// <summary>If ignoreAccent is set to true, then filter ignores the diacritic characters or accents while filtering.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>If match case set to true, then filter records with exact match or else filter records with case insensitive(uppercase and lowercase letters treated as same).</summary>
        public Property<bool?> MatchCase => Property<bool?>(optional: true);

        /// <summary>Defines the operator to filter records.</summary>
        public Property<string?> Operator => Property<string?>(optional: true);

        /// <summary>Defines the relationship between one filter query and another by using AND or OR predicate.</summary>
        public Property<string?> Predicate => Property<string?>(optional: true);

        /// <summary>Defines the UID of filter column.</summary>
        public Property<string> Uid => Property<string>(optional: true);
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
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

    /// <summary>What EJ2 passes or holds as MenuEventArgs.column.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs.column")]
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

        /// <summary>Gets getEditTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public void GetEditTemplate() => Method();

        /// <summary>Gets getFilterTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public void GetFilterTemplate() => Method();

        /// <summary>Gets headerText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets parent, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsColumnParent Parent => LiveObject<MenuEventArgsColumnParent>();

        /// <summary>Gets showColumnMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Gets showInColumnChooser, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowInColumnChooser => Property<bool>();

        /// <summary>Gets sortDirection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SortDirection => Property<string>();

        /// <summary>Gets templateOptions, which EJ2 passes here at run time (seen by the probe).</summary>
        public MenuEventArgsColumnTemplateOptions TemplateOptions => LiveObject<MenuEventArgsColumnTemplateOptions>();

        /// <summary>Gets toJSON, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ToJSON() => Method();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets uid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>Gets valueAccessor, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ValueAccessor() => Method();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();
    }

    /// <summary>Define options for custom command buttons.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CommandModel")]
    public sealed class CommandModel : JsObject
    {
        /// <summary>Define the command Button tooltip.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Define the command Button type.</summary>
        public Property<FusionGridCommandButtonType> Type => Property<FusionGridCommandButtonType>(optional: true);
    }

    /// <summary>Specifies grid interfaces.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IGrid")]
    public sealed class IGrid : JsObject
    {
        /// <summary>Mirrors EJ2's adaptiveDlgTarget.</summary>
        public HTEle AdaptiveDlgTarget => LiveObject<HTEle>(optional: true);

        /// <summary>One of the adaptiveUIMode enumeration that specifies the Adaptive Mode.</summary>
        public Property<string> AdaptiveUIMode => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's addNewRowFocus.</summary>
        public Property<bool> AddNewRowFocus => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's addRecord.</summary>
        public void AddRecord<TRow>(Arg<TRow> data) => Method([data], optional: true);

        /// <summary>Mirrors EJ2's addRecord.</summary>
        public void AddRecord() => Method(optional: true);

        /// <summary>Mirrors EJ2's addShimmerEffect.</summary>
        public void AddShimmerEffect() => Method(optional: true);

        /// <summary>Specifies the summaryRows for Grid.</summary>
        public LiveObjects<AggregateRowModel> Aggregates => LiveObjects<AggregateRowModel>(optional: true);

        /// <summary>Specifies whether the Excel exporting is enable or not.</summary>
        public Property<bool?> AllowExcelExport => Property<bool?>(optional: true);

        /// <summary>Specifies whether the filtering is enable or not.</summary>
        public Property<bool?> AllowFiltering => Property<bool?>(optional: true);

        /// <summary>Specifies whether the grouping is enable or not.</summary>
        public Property<bool?> AllowGrouping => Property<bool?>(optional: true);

        /// <summary>Specifies the allowKeyboard Navigation for the Grid.</summary>
        public Property<bool?> AllowKeyboard => Property<bool?>(optional: true);

        /// <summary>Specifies whether the multi-sorting is enable or not.</summary>
        public Property<bool?> AllowMultiSorting => Property<bool?>(optional: true);

        /// <summary>Specifies whether the paging is enable or not.</summary>
        public Property<bool?> AllowPaging => Property<bool?>(optional: true);

        /// <summary>Specifies whether the Pdf exporting is enable or not.</summary>
        public Property<bool?> AllowPdfExport => Property<bool?>(optional: true);

        /// <summary>Specifies whether the reordering is enable or not.</summary>
        public Property<bool?> AllowReordering => Property<bool?>(optional: true);

        /// <summary>If allowResizing set to true, then the Grid columns can be resized.</summary>
        public Property<bool> AllowResizing => Property<bool>(optional: true);

        /// <summary>Specifies whether the allowRowDragAndDrop is enable or not.</summary>
        public Property<bool> AllowRowDragAndDrop => Property<bool>(optional: true);

        /// <summary>Specifies whether the Searching for columns is enable or not.</summary>
        public Property<bool> AllowSearching => Property<bool>(optional: true);

        /// <summary>Specifies whether the selection is enable or not.</summary>
        public Property<bool?> AllowSelection => Property<bool?>(optional: true);

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Specifies whether the sorting is enable or not.</summary>
        public Property<bool?> AllowSorting => Property<bool?>(optional: true);

        /// <summary>Specifies whether the allowTextWrap is enabled or not.</summary>
        public Property<bool?> AllowTextWrap => Property<bool?>(optional: true);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle> selector) => Method([(Arg<HTEle>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Mirrors EJ2's applyBiggerTheme.</summary>
        public void ApplyBiggerTheme(TypedSource<ElementObject> args) => Method([(Arg<ElementObject>)args]);

        /// <summary>Specifies whether to auto fit the columns based on given width.</summary>
        public Property<bool?> AutoFit => Property<bool?>(optional: true);

        /// <summary>Mirrors EJ2's autoFitColumns.</summary>
        public void AutoFitColumns(Arg<Field> fieldNames) => Method([fieldNames]);

        /// <summary>Mirrors EJ2's autoFitColumns.</summary>
        public void AutoFitColumns() => Method();

        /// <summary>Mirrors EJ2's changeDataSource.</summary>
        public void ChangeDataSource<TRow>(Arg<IReadOnlyList<string>> columns, Arg<FusionGridDataResult<TRow>> data) => Method([columns, data], optional: true);

        /// <summary>Mirrors EJ2's changeDataSource.</summary>
        public void ChangeDataSource<TRow>(Arg<IReadOnlyList<string>> columns, Arg<TRow> data) => Method([columns, data], optional: true);

        /// <summary>Mirrors EJ2's changeDataSource.</summary>
        public void ChangeDataSource(Arg<IReadOnlyList<string>> columns) => Method([columns], optional: true);

        /// <summary>Mirrors EJ2's changeDataSource.</summary>
        public void ChangeDataSource() => Method(optional: true);

        /// <summary>Mirrors EJ2's checkAllRows.</summary>
        public Property<FusionGridCheckState> CheckAllRows => Property<FusionGridCheckState>(optional: true);

        /// <summary>Defines the child Grid to add inside the data rows of the parent Grid with expand/collapse options.</summary>
        public GridModel ChildGrid => LiveObject<GridModel>(optional: true);

        /// <summary>Mirrors EJ2's clearGridActions.</summary>
        public void ClearGridActions() => Method(optional: true);

        /// <summary>Mirrors EJ2's clearRowSelection.</summary>
        public void ClearRowSelection() => Method(optional: true);

        /// <summary>Mirrors EJ2's clearSelection.</summary>
        public void ClearSelection() => Method(optional: true);

        /// <summary>Mirrors EJ2's clearSorting.</summary>
        public void ClearSorting() => Method(optional: true);

        /// <summary>Defines the mode of clip.</summary>
        public Property<FusionGridClipMode> ClipMode => Property<FusionGridClipMode>(optional: true);

        /// <summary>Mirrors EJ2's clipboardModule.</summary>
        public Clipboard ClipboardModule => LiveObject<Clipboard>(optional: true);

        /// <summary>Mirrors EJ2's closeEdit.</summary>
        public void CloseEdit() => Method(optional: true);

        /// <summary>Specifies the 'columnChooserSettings' for Grid.</summary>
        public ColumnChooserSettingsModel ColumnChooserSettings => LiveObject<ColumnChooserSettingsModel>(optional: true);

        /// <summary>Mirrors EJ2's columnDataStateChange.</summary>
        public Event<ColumnDataStateChangeEventArgs> ColumnDataStateChange => Event<ColumnDataStateChangeEventArgs>();

        /// <summary>Mirrors EJ2's commandDelIndex.</summary>
        public Property<int> CommandDelIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's commonQuery.</summary>
        public QueryObject CommonQuery => LiveObject<QueryObject>(optional: true);

        /// <summary>Specifies the context menu items for Grid.</summary>
        public LiveObjects<ContextMenuItemModel> ContextMenuItems => LiveObjects<ContextMenuItemModel>(optional: true, nullable: true);

        /// <summary>Mirrors EJ2's copy.</summary>
        public void Copy(Arg<bool> withHeader) => Method([withHeader], optional: true);

        /// <summary>Mirrors EJ2's copy.</summary>
        public void Copy() => Method(optional: true);

        /// <summary>Mirrors EJ2's createColumnchooser.</summary>
        public void CreateColumnchooser(Arg<double> x, Arg<double> y, TypedSource<ElementObject> target) => Method([x, y, (Arg<ElementObject>)target]);

        /// <summary>Defines the own class for the grid element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's csvExport.</summary>
        public void CsvExport<TRow>(Arg<TRow> exportProperties, Arg<bool> isMultipleExport, Arg<TRow> workbook) => MethodAsync([exportProperties, isMultipleExport, workbook]);

        /// <summary>Mirrors EJ2's csvExport.</summary>
        public void CsvExport<TRow>(Arg<TRow> exportProperties, Arg<bool> isMultipleExport) => MethodAsync([exportProperties, isMultipleExport]);

        /// <summary>Mirrors EJ2's csvExport.</summary>
        public void CsvExport<TRow>(Arg<TRow> exportProperties) => MethodAsync([exportProperties]);

        /// <summary>Mirrors EJ2's csvExport.</summary>
        public void CsvExport() => MethodAsync();

        /// <summary>Mirrors EJ2's currentAction.</summary>
        public ActionArgs CurrentAction => LiveObject<ActionArgs>(optional: true);

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Specifies the dataSource for Grid.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Mirrors EJ2's dataStateChange.</summary>
        public Event<DataStateChangeEventArgs> DataStateChange => Event<DataStateChangeEventArgs>();

        /// <summary>Mirrors EJ2's deleteRecord.</summary>
        public void DeleteRecord<TRow>(Arg<Field> fieldname, Arg<TRow> data) => Method([fieldname, data], optional: true);

        /// <summary>Mirrors EJ2's deleteRecord.</summary>
        public void DeleteRecord(Arg<Field> fieldname) => Method([fieldname], optional: true);

        /// <summary>Mirrors EJ2's deleteRecord.</summary>
        public void DeleteRecord() => Method(optional: true);

        /// <summary>Mirrors EJ2's deleteRow.</summary>
        public void DeleteRow(TypedSource<HTMLTableRowElement> tr) => Method([(Arg<HTMLTableRowElement>)tr], optional: true);

        /// <summary>Mirrors EJ2's destroyTemplate.</summary>
        public void DestroyTemplate<TRow>(Arg<IReadOnlyList<string>> templateName, Arg<TRow> index) => Method([templateName, index], optional: true);

        /// <summary>Mirrors EJ2's destroyTemplate.</summary>
        public void DestroyTemplate(Arg<IReadOnlyList<string>> templateName) => Method([templateName], optional: true);

        /// <summary>Specifies detailTemplate.</summary>
        public WriteOnly<string> DetailTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies detailTemplate.</summary>
        public Callback<DetailTemplateArgs, string> DetailTemplateCallback => Callback<DetailTemplateArgs, string>(name: "detailTemplate", optional: true);

        /// <summary>Mirrors EJ2's editModule.</summary>
        public Edit EditModule => LiveObject<Edit>(optional: true);

        /// <summary>Specifies the editSettings for Grid.</summary>
        public EditSettingsModel EditSettings => LiveObject<EditSettingsModel>(optional: true);

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Specifies the template for rendering a customized element or text instead of displaying the empty record message.</summary>
        public WriteOnly<string> EmptyRecordTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the template for rendering a customized element or text instead of displaying the empty record message.</summary>
        public Callback<EmptyRecordTemplateArgs, string> EmptyRecordTemplateCallback => Callback<EmptyRecordTemplateArgs, string>(name: "emptyRecordTemplate", optional: true);

        /// <summary>If enableAdaptiveUI set to true the grid dialogs will be displayed at fullscreen.</summary>
        public Property<bool> EnableAdaptiveUI => Property<bool>(optional: true);

        /// <summary>Specifies whether the enableAltRow is enable or not.</summary>
        public Property<bool?> EnableAltRow => Property<bool?>(optional: true);

        /// <summary>Specifies the 'enableAutoFill' for Grid.</summary>
        public Property<bool> EnableAutoFill => Property<bool>(optional: true);

        /// <summary>Enables or disables column spanning for adjacent cells with similar data.</summary>
        public Property<bool> EnableColumnSpan => Property<bool>(optional: true);

        /// <summary>Specifies whether the ColumnVirtualization is enable or not.</summary>
        public Property<bool> EnableColumnVirtualization => Property<bool>();

        /// <summary>Mirrors EJ2's enableDeepCompare.</summary>
        public Property<bool> EnableDeepCompare => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's enableHeaderFocus.</summary>
        public Property<bool> EnableHeaderFocus => Property<bool>(optional: true);

        /// <summary>Specifies whether the enable row hover is enable or not.</summary>
        public Property<bool?> EnableHover => Property<bool?>(optional: true);

        /// <summary>If 'enableHtmlSanitizer' set to true, then it will sanitize any suspected untrusted strings and scripts before rendering them.</summary>
        public Property<bool?> EnableHtmlSanitizer => Property<bool?>(optional: true);

        /// <summary>Specifies whether the immutable mode is enable or not.</summary>
        public Property<bool?> EnableImmutableMode => Property<bool?>(optional: true);

        /// <summary>Specifies whether the InfiniteScrolling is enable or not.</summary>
        public Property<bool> EnableInfiniteScrolling => Property<bool>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enables or disables row spanning for adjacent cells with similar data.</summary>
        public Property<bool> EnableRowSpan => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Mirrors EJ2's enableSeamlessScrolling.</summary>
        public Property<bool> EnableSeamlessScrolling => Property<bool>(optional: true);

        /// <summary>If 'enableStickyHeader' set to true, then the user can able to make the column headers visible when the document is scrolled.</summary>
        public Property<bool?> EnableStickyHeader => Property<bool?>(optional: true);

        /// <summary>Specifies the shimmer effect for Grid virtual and infinite scrolling.</summary>
        public Property<bool> EnableVirtualMaskRow => Property<bool>(optional: true);

        /// <summary>Specifies whether the Virtualization is enable or not.</summary>
        public Property<bool> EnableVirtualization => Property<bool>();

        /// <summary>Mirrors EJ2's endEdit.</summary>
        public void EndEdit() => Method(optional: true);

        /// <summary>Mirrors EJ2's excelExport.</summary>
        public void ExcelExport<TRow>(Arg<TRow> exportProperties, Arg<bool> isMultipleExport, Arg<TRow> workbook) => MethodAsync([exportProperties, isMultipleExport, workbook]);

        /// <summary>Mirrors EJ2's excelExport.</summary>
        public void ExcelExport<TRow>(Arg<TRow> exportProperties, Arg<bool> isMultipleExport) => MethodAsync([exportProperties, isMultipleExport]);

        /// <summary>Mirrors EJ2's excelExport.</summary>
        public void ExcelExport<TRow>(Arg<TRow> exportProperties) => MethodAsync([exportProperties]);

        /// <summary>Mirrors EJ2's excelExport.</summary>
        public void ExcelExport() => MethodAsync();

        /// <summary>Mirrors EJ2's exportGroupCaption.</summary>
        public Event<ExportGroupCaptionEventArgs> ExportGroupCaption => Event<ExportGroupCaptionEventArgs>();

        /// <summary>Mirrors EJ2's filterModule.</summary>
        public Filter FilterModule => LiveObject<Filter>(optional: true);

        /// <summary>Specifies the filterSettings for Grid.</summary>
        public FilterSettingsModel FilterSettings => LiveObject<FilterSettingsModel>(optional: true);

        /// <summary>Defines the frozen columns for the grid content.</summary>
        public Property<double> FrozenColumns => Property<double>(optional: true);

        /// <summary>Defines the frozen rows for the grid content.</summary>
        public Property<double> FrozenRows => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's getAllDataRows.</summary>
        public LiveObjects<ElementObject> GetAllDataRows(Arg<bool> includeBatch) => ReturnedObjects<ElementObject>([includeBatch], optional: true);

        /// <summary>Mirrors EJ2's getAllFrozenDataRows.</summary>
        public LiveObjects<ElementObject> GetAllFrozenDataRows(Arg<bool> includeBatch) => ReturnedObjects<ElementObject>([includeBatch], optional: true);

        /// <summary>Mirrors EJ2's getAllFrozenRightDataRows.</summary>
        public LiveObjects<ElementObject> GetAllFrozenRightDataRows(Arg<bool> includeBatch) => ReturnedObjects<ElementObject>([includeBatch], optional: true);

        /// <summary>Mirrors EJ2's getAllMovableDataRows.</summary>
        public LiveObjects<ElementObject> GetAllMovableDataRows(Arg<bool> includeBatch) => ReturnedObjects<ElementObject>([includeBatch], optional: true);

        /// <summary>Mirrors EJ2's getCellFromIndex.</summary>
        public ElementObject GetCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex], optional: true);

        /// <summary>Mirrors EJ2's getColumnByField.</summary>
        public Column GetColumnByField(Arg<Field> field) => ReturnedObject<Column>([field], optional: true);

        /// <summary>Mirrors EJ2's getColumnByIndex.</summary>
        public Column GetColumnByIndex(Arg<int> index) => ReturnedObject<Column>([index], optional: true);

        /// <summary>Mirrors EJ2's getColumnByUid.</summary>
        public Column GetColumnByUid(Arg<string> uid, Arg<bool> isColumn) => ReturnedObject<Column>([uid, isColumn], optional: true);

        /// <summary>Mirrors EJ2's getColumnByUid.</summary>
        public Column GetColumnByUid(Arg<string> uid) => ReturnedObject<Column>([uid], optional: true);

        /// <summary>Mirrors EJ2's getColumnChooserFooterTemplate.</summary>
        public void GetColumnChooserFooterTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getColumnChooserHeaderTemplate.</summary>
        public void GetColumnChooserHeaderTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getColumnChooserTemplate.</summary>
        public void GetColumnChooserTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getColumnFieldNames.</summary>
        public MethodResult<IReadOnlyList<string>> GetColumnFieldNames() => Method<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's getColumnHeaderByField.</summary>
        public ElementObject GetColumnHeaderByField(Arg<Field> field) => ReturnedObject<ElementObject>([field], optional: true);

        /// <summary>Mirrors EJ2's getColumnHeaderByIndex.</summary>
        public ElementObject GetColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index], optional: true);

        /// <summary>Mirrors EJ2's getColumnHeaderByUid.</summary>
        public ElementObject GetColumnHeaderByUid(Arg<string> uid) => ReturnedObject<ElementObject>([uid], optional: true);

        /// <summary>Mirrors EJ2's getColumnIndexByField.</summary>
        public MethodResult<int> GetColumnIndexByField(Arg<Field> field) => Method<int>([field], optional: true);

        /// <summary>Mirrors EJ2's getColumnIndexByUid.</summary>
        public MethodResult<int> GetColumnIndexByUid(Arg<string> uid) => Method<int>([uid], optional: true);

        /// <summary>Mirrors EJ2's getColumnIndexesInView.</summary>
        public MethodResult<IReadOnlyList<int>> GetColumnIndexesInView() => Method<IReadOnlyList<int>>();

        /// <summary>Mirrors EJ2's getColumns.</summary>
        public LiveObjects<Column> GetColumns(Arg<bool> isRefresh) => ReturnedObjects<Column>([isRefresh], optional: true);

        /// <summary>Mirrors EJ2's getColumns.</summary>
        public LiveObjects<Column> GetColumns() => ReturnedObjects<Column>(optional: true);

        /// <summary>Mirrors EJ2's getContent.</summary>
        public ElementObject GetContent() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getContentTable.</summary>
        public ElementObject GetContentTable() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getCurrentViewRecords.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetCurrentViewRecords<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's getCurrentVisibleColumns.</summary>
        public LiveObjects<Column> GetCurrentVisibleColumns(Arg<bool> isColVirtualization) => ReturnedObjects<Column>([isColVirtualization], optional: true);

        /// <summary>Mirrors EJ2's getCurrentVisibleColumns.</summary>
        public LiveObjects<Column> GetCurrentVisibleColumns() => ReturnedObjects<Column>(optional: true);

        /// <summary>Mirrors EJ2's getDataModule.</summary>
        public Data GetDataModule() => ReturnedObject<Data>(optional: true);

        /// <summary>Mirrors EJ2's getDataRows.</summary>
        public LiveObjects<ElementObject> GetDataRows() => ReturnedObjects<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getDetailTemplate.</summary>
        public void GetDetailTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getEditFooterTemplate.</summary>
        public void GetEditFooterTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getEditHeaderTemplate.</summary>
        public void GetEditHeaderTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getEditTemplate.</summary>
        public void GetEditTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getEmptyRecordTemplate.</summary>
        public void GetEmptyRecordTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getFilterTemplate.</summary>
        public void GetFilterTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getFilteredRecords.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetFilteredRecords<TRow>() => MethodAsync<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's getFooterContent.</summary>
        public ElementObject GetFooterContent() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFooterContentTable.</summary>
        public ElementObject GetFooterContentTable() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getForeignKeyColumns.</summary>
        public LiveObjects<Column> GetForeignKeyColumns() => ReturnedObjects<Column>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenColumns.</summary>
        public MethodResult<double> GetFrozenColumns() => Method<double>();

        /// <summary>Mirrors EJ2's getFrozenDataRows.</summary>
        public LiveObjects<ElementObject> GetFrozenDataRows() => ReturnedObjects<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenHeaderTbody.</summary>
        public ElementObject GetFrozenHeaderTbody() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenLeftColumnHeaderByIndex.</summary>
        public ElementObject GetFrozenLeftColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index], optional: true);

        /// <summary>Mirrors EJ2's getFrozenLeftColumns.</summary>
        public LiveObjects<Column> GetFrozenLeftColumns() => ReturnedObjects<Column>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenLeftColumnsCount.</summary>
        public MethodResult<int> GetFrozenLeftColumnsCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenLeftContentTbody.</summary>
        public ElementObject GetFrozenLeftContentTbody() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenLeftCount.</summary>
        public MethodResult<int> GetFrozenLeftCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenMode.</summary>
        public MethodResult<FusionGridGetFrozenMode> GetFrozenMode() => Method<FusionGridGetFrozenMode>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightCellFromIndex.</summary>
        public ElementObject GetFrozenRightCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex], optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightColumnHeaderByIndex.</summary>
        public ElementObject GetFrozenRightColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index], optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightColumns.</summary>
        public LiveObjects<Column> GetFrozenRightColumns() => ReturnedObjects<Column>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightColumnsCount.</summary>
        public MethodResult<int> GetFrozenRightColumnsCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightContent.</summary>
        public ElementObject GetFrozenRightContent() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightContentTbody.</summary>
        public ElementObject GetFrozenRightContentTbody() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightDataRows.</summary>
        public LiveObjects<ElementObject> GetFrozenRightDataRows() => ReturnedObjects<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightHeader.</summary>
        public ElementObject GetFrozenRightHeader() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightHeaderTbody.</summary>
        public ElementObject GetFrozenRightHeaderTbody() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightRowByIndex.</summary>
        public ElementObject GetFrozenRightRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index], optional: true);

        /// <summary>Mirrors EJ2's getFrozenRightRowsObject.</summary>
        public void GetFrozenRightRowsObject() => Method(optional: true);

        /// <summary>Mirrors EJ2's getFrozenRowByIndex.</summary>
        public ElementObject GetFrozenRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index], optional: true);

        /// <summary>Mirrors EJ2's getHeaderContent.</summary>
        public ElementObject GetHeaderContent() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getHeaderTable.</summary>
        public ElementObject GetHeaderTable() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getIndentCount.</summary>
        public MethodResult<int> GetIndentCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's getLocaleConstants.</summary>
        public MethodResult<TRow?> GetLocaleConstants<TRow>() => Method<TRow?>(optional: true);

        /// <summary>Mirrors EJ2's getMediaColumns.</summary>
        public void GetMediaColumns() => Method(optional: true);

        /// <summary>Mirrors EJ2's getMovableCellFromIndex.</summary>
        public ElementObject GetMovableCellFromIndex(Arg<int> rowIndex, Arg<int> columnIndex) => ReturnedObject<ElementObject>([rowIndex, columnIndex], optional: true);

        /// <summary>Mirrors EJ2's getMovableColumnHeaderByIndex.</summary>
        public ElementObject GetMovableColumnHeaderByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index], optional: true);

        /// <summary>Mirrors EJ2's getMovableColumns.</summary>
        public LiveObjects<Column> GetMovableColumns() => ReturnedObjects<Column>(optional: true);

        /// <summary>Mirrors EJ2's getMovableColumnsCount.</summary>
        public MethodResult<int> GetMovableColumnsCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's getMovableContentTbody.</summary>
        public ElementObject GetMovableContentTbody() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getMovableDataRows.</summary>
        public LiveObjects<ElementObject> GetMovableDataRows() => ReturnedObjects<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getMovableHeaderTbody.</summary>
        public ElementObject GetMovableHeaderTbody() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getMovableRowByIndex.</summary>
        public ElementObject GetMovableRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index], optional: true);

        /// <summary>Mirrors EJ2's getMovableRowsObject.</summary>
        public void GetMovableRowsObject() => Method(optional: true);

        /// <summary>Mirrors EJ2's getNormalizedColumnIndex.</summary>
        public MethodResult<int> GetNormalizedColumnIndex(Arg<string> uid) => Method<int>([uid], optional: true);

        /// <summary>Mirrors EJ2's getPager.</summary>
        public ElementObject GetPager() => ReturnedObject<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getPinnedRowObjectByKey.</summary>
        public void GetPinnedRowObjectByKey<TRow>(Arg<TRow> value) => Method([value], optional: true);

        /// <summary>Mirrors EJ2's getPinnedRowObjectByKey.</summary>
        public void GetPinnedRowObjectByKey(Arg<double> value) => Method([value], optional: true);

        /// <summary>Mirrors EJ2's getPinnedRowObjectByKey.</summary>
        public void GetPinnedRowObjectByKey(Arg<string> value) => Method([value], optional: true);

        /// <summary>Mirrors EJ2's getPrimaryKeyFieldNames.</summary>
        public MethodResult<IReadOnlyList<string>> GetPrimaryKeyFieldNames() => Method<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's getQuery.</summary>
        public QueryObject GetQuery() => ReturnedObject<QueryObject>(optional: true);

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>Mirrors EJ2's getRowByIndex.</summary>
        public ElementObject GetRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index], optional: true);

        /// <summary>Mirrors EJ2's getRowElementByUID.</summary>
        public ElementObject GetRowElementByUID(Arg<string> uid) => ReturnedObject<ElementObject>([uid], optional: true);

        /// <summary>Mirrors EJ2's getRowHeight.</summary>
        public MethodResult<double> GetRowHeight() => Method<double>(optional: true);

        /// <summary>Mirrors EJ2's getRowIndexByPrimaryKey.</summary>
        public MethodResult<int> GetRowIndexByPrimaryKey<TRow>(Arg<TRow> value) => Method<int>([value]);

        /// <summary>Mirrors EJ2's getRowIndexByPrimaryKey.</summary>
        public MethodResult<int> GetRowIndexByPrimaryKey(Arg<string> value) => Method<int>([value]);

        /// <summary>Mirrors EJ2's getRowInfo.</summary>
        public MethodResult<FusionGridRowInfo<TRow>> GetRowInfo<TRow>(TypedSource<ElementObject> target) => Method<FusionGridRowInfo<TRow>>([(Arg<ElementObject>)target], optional: true);

        /// <summary>Mirrors EJ2's getRowObjectFromUID.</summary>
        public void GetRowObjectFromUID(Arg<string> uid, Arg<bool> isMovable, Arg<bool> isFrozenRight) => Method([uid, isMovable, isFrozenRight], optional: true);

        /// <summary>Mirrors EJ2's getRowObjectFromUID.</summary>
        public void GetRowObjectFromUID(Arg<string> uid, Arg<bool> isMovable) => Method([uid, isMovable], optional: true);

        /// <summary>Mirrors EJ2's getRowObjectFromUID.</summary>
        public void GetRowObjectFromUID(Arg<string> uid) => Method([uid], optional: true);

        /// <summary>Mirrors EJ2's getRowTemplate.</summary>
        public void GetRowTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's getRowUid.</summary>
        public MethodResult<string> GetRowUid(Arg<string> prefix) => Method<string>([prefix]);

        /// <summary>Mirrors EJ2's getRows.</summary>
        public LiveObjects<ElementObject> GetRows() => ReturnedObjects<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getRowsObject.</summary>
        public void GetRowsObject() => Method(optional: true);

        /// <summary>Mirrors EJ2's getSelectedColumnsUid.</summary>
        public MethodResult<IReadOnlyList<string>> GetSelectedColumnsUid() => Method<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's getSelectedRecords.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetSelectedRecords<TRow>() => Method<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Mirrors EJ2's getSelectedRowCellIndexes.</summary>
        public MethodResult<IReadOnlyList<FusionGridSelectedCell>> GetSelectedRowCellIndexes() => Method<IReadOnlyList<FusionGridSelectedCell>>();

        /// <summary>Mirrors EJ2's getSelectedRowIndexes.</summary>
        public MethodResult<IReadOnlyList<int>> GetSelectedRowIndexes() => Method<IReadOnlyList<int>>(optional: true);

        /// <summary>Mirrors EJ2's getSelectedRows.</summary>
        public LiveObjects<ElementObject> GetSelectedRows() => ReturnedObjects<ElementObject>(optional: true);

        /// <summary>Mirrors EJ2's getState.</summary>
        public MethodResult<TRow?> GetState<TRow>() => Method<TRow?>(optional: true);

        /// <summary>Mirrors EJ2's getTablesCount.</summary>
        public MethodResult<int> GetTablesCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's getUidByColumnField.</summary>
        public MethodResult<string> GetUidByColumnField(Arg<Field> field) => Method<string>([field], optional: true);

        /// <summary>Mirrors EJ2's getVisibleColumns.</summary>
        public LiveObjects<Column> GetVisibleColumns() => ReturnedObjects<Column>(optional: true);

        /// <summary>Mirrors EJ2's getVisibleFrozenColumns.</summary>
        public MethodResult<double> GetVisibleFrozenColumns() => Method<double>();

        /// <summary>Mirrors EJ2's getVisibleFrozenLeftCount.</summary>
        public MethodResult<int> GetVisibleFrozenLeftCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's getVisibleFrozenRightCount.</summary>
        public MethodResult<int> GetVisibleFrozenRightCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's getVisibleMovableCount.</summary>
        public MethodResult<int> GetVisibleMovableCount() => Method<int>(optional: true);

        /// <summary>Mirrors EJ2's goToPage.</summary>
        public void GoToPage(Arg<int> pageNo) => Method([pageNo]);

        /// <summary>Mirrors EJ2's grabColumnByFieldFromAllCols.</summary>
        public Column GrabColumnByFieldFromAllCols(Arg<Field> field, Arg<bool> isForeignKey) => ReturnedObject<Column>([field, isForeignKey]);

        /// <summary>Mirrors EJ2's grabColumnByFieldFromAllCols.</summary>
        public Column GrabColumnByFieldFromAllCols(Arg<Field> field) => ReturnedObject<Column>([field]);

        /// <summary>Mirrors EJ2's grabColumnByUidFromAllCols.</summary>
        public Column GrabColumnByUidFromAllCols(Arg<string> uid) => ReturnedObject<Column>([uid]);

        /// <summary>Specifies whether the gridLines mode.</summary>
        public Property<FusionGridGridLine?> GridLines => Property<FusionGridGridLine?>(optional: true);

        /// <summary>Mirrors EJ2's groupColumn.</summary>
        public void GroupColumn(Arg<Field> columnName) => Method([columnName]);

        /// <summary>Specifies the groupSettings for Grid.</summary>
        public GroupSettingsModel GroupSettings => LiveObject<GroupSettingsModel>(optional: true);

        /// <summary>Specifies scrollable height of the grid content.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Specifies scrollable height of the grid content.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's hideColumns.</summary>
        public void HideColumns(Arg<Field> keys) => Method([keys, Fixed("field")], optional: true);

        /// <summary>Mirrors EJ2's hideScroll.</summary>
        public void HideScroll() => Method(optional: true);

        /// <summary>Mirrors EJ2's hideSpinner.</summary>
        public void HideSpinner() => Method(optional: true);

        /// <summary>Mirrors EJ2's hierarchyPrintMode.</summary>
        public Property<FusionGridHierarchyGridPrintMode> HierarchyPrintMode => Property<FusionGridHierarchyGridPrintMode>(optional: true);

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's infiniteScrollModule.</summary>
        public InfiniteScroll InfiniteScrollModule => LiveObject<InfiniteScroll>(optional: true);

        /// <summary>Specifies the infinite scroll settings for Grid.</summary>
        public InfiniteScrollSettingsModel InfiniteScrollSettings => LiveObject<InfiniteScrollSettingsModel>(optional: true);

        /// <summary>Mirrors EJ2's invokedFromMedia.</summary>
        public Property<bool> InvokedFromMedia => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isAddNewRow.</summary>
        public Property<bool> IsAddNewRow => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isAutoFitColumns.</summary>
        public Property<bool> IsAutoFitColumns => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isAutoGen.</summary>
        public Property<bool> IsAutoGen => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isCheckBoxSelection.</summary>
        public Property<bool> IsCheckBoxSelection => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isCollapseStateEnabled.</summary>
        public MethodResult<bool> IsCollapseStateEnabled() => Method<bool>(optional: true);

        /// <summary>Mirrors EJ2's isContextMenuOpen.</summary>
        public MethodResult<bool> IsContextMenuOpen() => Method<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isDetail.</summary>
        public MethodResult<bool> IsDetail() => Method<bool>(optional: true);

        /// <summary>Mirrors EJ2's isEdit.</summary>
        public Property<bool> IsEdit => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isFocusFirstCell.</summary>
        public Property<bool> IsFocusFirstCell => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isFrozenGrid.</summary>
        public MethodResult<bool> IsFrozenGrid() => Method<bool>(optional: true);

        /// <summary>Mirrors EJ2's isLastCellPrimaryKey.</summary>
        public Property<bool> IsLastCellPrimaryKey => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isManualRefresh.</summary>
        public Property<bool> IsManualRefresh => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isPersistSelection.</summary>
        public Property<bool> IsPersistSelection => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isPreventScrollEvent.</summary>
        public Property<bool> IsPreventScrollEvent => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isPrinting.</summary>
        public Property<bool> IsPrinting => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isRemote.</summary>
        public MethodResult<bool> IsRemote() => Method<bool>(optional: true);

        /// <summary>Mirrors EJ2's isRowDragable.</summary>
        public MethodResult<bool> IsRowDragable() => Method<bool>();

        /// <summary>Specifies pin rows to top across all pages.</summary>
        public Callback<IsRowPinnedEventArgs, bool> IsRowPinned => Callback<IsRowPinnedEventArgs, bool>(optional: true);

        /// <summary>Specifies whether the row selectable or not.</summary>
        public Callback<IsRowSelectableEventArgs, bool> IsRowSelectable => Callback<IsRowSelectableEventArgs, bool>(optional: true);

        /// <summary>Mirrors EJ2's isSelectedRowIndexUpdating.</summary>
        public Property<bool> IsSelectedRowIndexUpdating => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isSpan.</summary>
        public Property<bool> IsSpan => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Mirrors EJ2's isVue3.</summary>
        public Property<bool> IsVue3 => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's islazyloadRequest.</summary>
        public Property<bool> IslazyloadRequest => Property<bool>(optional: true);

        /// <summary>Configures the Loading Indicator of the Grid.</summary>
        public LoadingIndicatorModel LoadingIndicator => LiveObject<LoadingIndicatorModel>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Mirrors EJ2's lockcolPositionCount.</summary>
        public Property<int> LockcolPositionCount => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's log.</summary>
        public void Log<TRow>(Arg<string> type, Arg<TRow> args) => Method([type, args], optional: true);

        /// <summary>Mirrors EJ2's log.</summary>
        public void Log<TRow>(Arg<IReadOnlyList<string>> type, Arg<TRow> args) => Method([type, args], optional: true);

        /// <summary>Mirrors EJ2's log.</summary>
        public void Log(Arg<string> type) => Method([type], optional: true);

        /// <summary>Mirrors EJ2's log.</summary>
        public void Log(Arg<IReadOnlyList<string>> type) => Method([type], optional: true);

        /// <summary>Mirrors EJ2's mergePersistGridData.</summary>
        public void MergePersistGridData<TRow>(Arg<TRow> setData) => Method([setData], optional: true);

        /// <summary>Mirrors EJ2's mergePersistGridData.</summary>
        public void MergePersistGridData() => Method(optional: true);

        /// <summary>Mirrors EJ2's pageRequireRefresh.</summary>
        public Property<bool> PageRequireRefresh => Property<bool>(optional: true);

        /// <summary>Specifies the pageSettings for Grid.</summary>
        public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>(optional: true);

        /// <summary>Mirrors EJ2's pageTemplateChange.</summary>
        public Property<bool> PageTemplateChange => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's pagerModule.</summary>
        public Page PagerModule => LiveObject<Page>(optional: true);

        /// <summary>Mirrors EJ2's parentDetails.</summary>
        public ParentDetailsObject ParentDetails => LiveObject<ParentDetailsObject>(optional: true);

        /// <summary>Mirrors EJ2's partialSelectedIndexes.</summary>
        public Property<IReadOnlyList<int>> PartialSelectedIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Mirrors EJ2's pdfExport.</summary>
        public void PdfExport<TRow>(Arg<TRow> exportProperties, Arg<bool> isMultipleExport, Arg<TRow> pdfDoc) => MethodAsync([exportProperties, isMultipleExport, pdfDoc]);

        /// <summary>Mirrors EJ2's pdfExport.</summary>
        public void PdfExport<TRow>(Arg<TRow> exportProperties, Arg<bool> isMultipleExport) => MethodAsync([exportProperties, isMultipleExport]);

        /// <summary>Mirrors EJ2's pdfExport.</summary>
        public void PdfExport<TRow>(Arg<TRow> exportProperties) => MethodAsync([exportProperties]);

        /// <summary>Mirrors EJ2's pdfExport.</summary>
        public void PdfExport() => MethodAsync();

        /// <summary>Mirrors EJ2's pinRows.</summary>
        public void PinRows<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data], optional: true);

        /// <summary>Mirrors EJ2's prevPageMoving.</summary>
        public Property<bool> PrevPageMoving => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's preventAdjustColumns.</summary>
        public void PreventAdjustColumns() => Method(optional: true);

        /// <summary>Mirrors EJ2's preventAutoFit.</summary>
        public Property<bool> PreventAutoFit => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's print.</summary>
        public void Print() => Method();

        /// <summary>Mirrors EJ2's printGridParent.</summary>
        public IGrid PrintGridParent => LiveObject<IGrid>(optional: true);

        /// <summary>Specifies the printMode.</summary>
        public Property<FusionGridExportType> PrintMode => Property<FusionGridExportType>(optional: true);

        /// <summary>Mirrors EJ2's printModule.</summary>
        public PrintObject PrintModule => LiveObject<PrintObject>(optional: true);

        /// <summary>Specifies the query for Grid.</summary>
        public QueryObject Query => LiveObject<QueryObject>(optional: true);

        /// <summary>Defines the relation between parent and child grid.</summary>
        public Property<string> QueryString => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's recalcIndentWidth.</summary>
        public void RecalcIndentWidth() => Method(optional: true);

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's refreshGroupCaptionFooterTemplate.</summary>
        public void RefreshGroupCaptionFooterTemplate() => Method(optional: true);

        /// <summary>Mirrors EJ2's refreshHeader.</summary>
        public void RefreshHeader() => Method(optional: true);

        /// <summary>Mirrors EJ2's refreshReactColumnTemplateByUid.</summary>
        public void RefreshReactColumnTemplateByUid(Arg<string> columnUid, Arg<bool> renderTemplates) => Method([columnUid, renderTemplates], optional: true);

        /// <summary>Mirrors EJ2's refreshReactColumnTemplateByUid.</summary>
        public void RefreshReactColumnTemplateByUid(Arg<string> columnUid) => Method([columnUid], optional: true);

        /// <summary>Mirrors EJ2's refreshReactHeaderTemplateByUid.</summary>
        public void RefreshReactHeaderTemplateByUid(Arg<string> columnUid) => Method([columnUid], optional: true);

        /// <summary>Mirrors EJ2's refreshTooltip.</summary>
        public void RefreshTooltip() => Method(optional: true);

        /// <summary>Mirrors EJ2's removeMaskRow.</summary>
        public void RemoveMaskRow() => Method(optional: true);

        /// <summary>Mirrors EJ2's removeSortColumn.</summary>
        public void RemoveSortColumn(Arg<Field> field) => Method([field], optional: true);

        /// <summary>Mirrors EJ2's reorderModule.</summary>
        public Reorder ReorderModule => LiveObject<Reorder>(optional: true);

        /// <summary>Mirrors EJ2's requestTypeAction.</summary>
        public Property<string> RequestTypeAction => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's requireTemplateRef.</summary>
        public Property<bool> RequireTemplateRef => Property<bool>(optional: true);

        /// <summary>Defines the resizing behavior of the Grid.</summary>
        public ResizeSettingsModel ResizeSettings => LiveObject<ResizeSettingsModel>(optional: true);

        /// <summary>Specifies the rowDropSettings for Grid.</summary>
        public RowDropSettingsModel RowDropSettings => LiveObject<RowDropSettingsModel>(optional: true);

        /// <summary>Defines the row height for Grid rows.</summary>
        public Property<double?> RowHeight => Property<double?>(optional: true);

        /// <summary>Defines the grid rows displaying direction.</summary>
        public Property<FusionGridRowRenderingDirection> RowRenderingMode => Property<FusionGridRowRenderingDirection>(optional: true);

        /// <summary>Specifies rowTemplate.</summary>
        public WriteOnly<string> RowTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies rowTemplate.</summary>
        public Callback<RowTemplateArgs, string> RowTemplateCallback => Callback<RowTemplateArgs, string>(name: "rowTemplate", optional: true);

        /// <summary>Mirrors EJ2's sanitize.</summary>
        public MethodResult<string> Sanitize(Arg<string> value) => Method<string>([value], optional: true);

        /// <summary>Mirrors EJ2's scrollModule.</summary>
        public Scroll ScrollModule => LiveObject<Scroll>(optional: true);

        /// <summary>Mirrors EJ2's search.</summary>
        public void Search(Arg<string> searchString) => Method([searchString]);

        /// <summary>Mirrors EJ2's searchModule.</summary>
        public SearchObject SearchModule => LiveObject<SearchObject>();

        /// <summary>Specifies the searchSettings for Grid.</summary>
        public SearchSettingsModel SearchSettings => LiveObject<SearchSettingsModel>(optional: true);

        /// <summary>Mirrors EJ2's selectRow.</summary>
        public void SelectRow(Arg<int> index, Arg<bool> isToggle) => Method([index, isToggle], optional: true);

        /// <summary>Mirrors EJ2's selectRow.</summary>
        public void SelectRow(Arg<int> index) => Method([index], optional: true);

        /// <summary>Mirrors EJ2's selectRows.</summary>
        public void SelectRows(Arg<IReadOnlyList<double>> indexes) => Method([indexes], optional: true);

        /// <summary>Mirrors EJ2's selectVirtualRowOnAdd.</summary>
        public Property<bool> SelectVirtualRowOnAdd => Property<bool>();

        /// <summary>It is used to select the row while initializing the grid.</summary>
        public Property<int> SelectedRowIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's selectionModule.</summary>
        public Selection SelectionModule => LiveObject<Selection>(optional: true);

        /// <summary>Specifies the selectionSettings for Grid.</summary>
        public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>(optional: true);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind<TRow>(Arg<TRow> newChanges) => Method([newChanges]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Mirrors EJ2's serverExcelExport.</summary>
        public void ServerExcelExport(Arg<string> url) => Method([url], optional: true);

        /// <summary>Mirrors EJ2's serverPdfExport.</summary>
        public void ServerPdfExport(Arg<string> url) => Method([url], optional: true);

        /// <summary>Mirrors EJ2's setCellValue.</summary>
        public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<DateTime> value) => Method([key, field, value]);

        /// <summary>Mirrors EJ2's setCellValue.</summary>
        public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<bool> value) => Method([key, field, value]);

        /// <summary>Mirrors EJ2's setCellValue.</summary>
        public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<double> value) => Method([key, field, value]);

        /// <summary>Mirrors EJ2's setCellValue.</summary>
        public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<string> value) => Method([key, field, value]);

        /// <summary>Mirrors EJ2's setCellValue.</summary>
        public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<DateTime> value) => Method([key, field, value]);

        /// <summary>Mirrors EJ2's setCellValue.</summary>
        public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<bool> value) => Method([key, field, value]);

        /// <summary>Mirrors EJ2's setCellValue.</summary>
        public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<double> value) => Method([key, field, value]);

        /// <summary>Mirrors EJ2's setCellValue.</summary>
        public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<string> value) => Method([key, field, value]);

        /// <summary>Mirrors EJ2's setColumnIndexesInView.</summary>
        public void SetColumnIndexesInView(Arg<IReadOnlyList<double>> indexes) => Method([indexes]);

        /// <summary>Mirrors EJ2's setColumnIndexesInView.</summary>
        public void SetColumnIndexesInView() => Method();

        /// <summary>Mirrors EJ2's setForeignKeyData.</summary>
        public void SetForeignKeyData<TRow>(Arg<FusionGridDataResult<TRow>> args) => Method([args], optional: true);

        /// <summary>Mirrors EJ2's setFrozenCount.</summary>
        public void SetFrozenCount() => Method(optional: true);

        /// <summary>Mirrors EJ2's setGridContent.</summary>
        public void SetGridContent(TypedSource<ElementObject> value) => Method([(Arg<ElementObject>)value], optional: true);

        /// <summary>Mirrors EJ2's setGridContentTable.</summary>
        public void SetGridContentTable(TypedSource<ElementObject> value) => Method([(Arg<ElementObject>)value], optional: true);

        /// <summary>Mirrors EJ2's setGridHeaderContent.</summary>
        public void SetGridHeaderContent(TypedSource<ElementObject> value) => Method([(Arg<ElementObject>)value], optional: true);

        /// <summary>Mirrors EJ2's setGridHeaderTable.</summary>
        public void SetGridHeaderTable(TypedSource<ElementObject> value) => Method([(Arg<ElementObject>)value], optional: true);

        /// <summary>Mirrors EJ2's setGridPager.</summary>
        public void SetGridPager(TypedSource<ElementObject> value) => Method([(Arg<ElementObject>)value], optional: true);

        /// <summary>Mirrors EJ2's setRowData.</summary>
        public void SetRowData<TRow>(Arg<double> key, Arg<TRow> rowData) => Method([key, rowData]);

        /// <summary>Mirrors EJ2's setRowData.</summary>
        public void SetRowData<TRow>(Arg<string> key, Arg<TRow> rowData) => Method([key, rowData]);

        /// <summary>Mirrors EJ2's setRowData.</summary>
        public void SetRowData(Arg<double> key) => Method([key]);

        /// <summary>Mirrors EJ2's setRowData.</summary>
        public void SetRowData(Arg<string> key) => Method([key]);

        /// <summary>if showColumnChooser is true, then column chooser will be enabled in Grid.</summary>
        public Property<bool> ShowColumnChooser => Property<bool>(optional: true);

        /// <summary>Specifies whether the column menu is show or not.</summary>
        public Property<bool?> ShowColumnMenu => Property<bool?>(optional: true);

        /// <summary>Mirrors EJ2's showColumns.</summary>
        public void ShowColumns(Arg<Field> keys) => Method([keys, Fixed("field")], optional: true);

        /// <summary>Mirrors EJ2's showMaskRow.</summary>
        public void ShowMaskRow(Arg<string> axisDirection, TypedSource<ElementObject> dialogElement) => Method([axisDirection, (Arg<ElementObject>)dialogElement], optional: true);

        /// <summary>Mirrors EJ2's showMaskRow.</summary>
        public void ShowMaskRow(Arg<string> axisDirection) => Method([axisDirection], optional: true);

        /// <summary>Mirrors EJ2's showMaskRow.</summary>
        public void ShowMaskRow() => Method(optional: true);

        /// <summary>Mirrors EJ2's showResponsiveCustomColumnChooser.</summary>
        public void ShowResponsiveCustomColumnChooser() => Method(optional: true);

        /// <summary>Mirrors EJ2's showResponsiveCustomFilter.</summary>
        public void ShowResponsiveCustomFilter() => Method(optional: true);

        /// <summary>Mirrors EJ2's showResponsiveCustomSort.</summary>
        public void ShowResponsiveCustomSort() => Method(optional: true);

        /// <summary>Mirrors EJ2's showSpinner.</summary>
        public void ShowSpinner() => Method(optional: true);

        /// <summary>Mirrors EJ2's sortColumn.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionGridSortDirection> sortDirection, Arg<bool> isMultiSort) => Method([columnName, sortDirection, isMultiSort], optional: true);

        /// <summary>Mirrors EJ2's sortColumn.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionGridSortDirection> sortDirection) => Method([columnName, sortDirection], optional: true);

        /// <summary>Specifies the sortSettings for Grid.</summary>
        public SortSettingsModel SortSettings => LiveObject<SortSettingsModel>(optional: true);

        /// <summary>Mirrors EJ2's startEdit.</summary>
        public void StartEdit() => Method(optional: true);

        /// <summary>Mirrors EJ2's tableIndex.</summary>
        public Property<int> TableIndex => Property<int>(optional: true);

        /// <summary>Specifies the 'textWrapSettings' for Grid.</summary>
        public TextWrapSettingsModel TextWrapSettings => LiveObject<TextWrapSettingsModel>(optional: true);

        /// <summary>Mirrors EJ2's totalDataRecordsCount.</summary>
        public Property<int> TotalDataRecordsCount => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's translateX.</summary>
        public Property<double> TranslateX => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's ungroupColumn.</summary>
        public void UngroupColumn(Arg<Field> columnName) => Method([columnName]);

        /// <summary>Mirrors EJ2's unpinRows.</summary>
        public void UnpinRows<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data], optional: true);

        /// <summary>Mirrors EJ2's updateDefaultCursor.</summary>
        public void UpdateDefaultCursor() => Method(optional: true);

        /// <summary>Mirrors EJ2's updateExternalMessage.</summary>
        public void UpdateExternalMessage(Arg<string> message) => Method([message], optional: true);

        /// <summary>Mirrors EJ2's updateMediaColumns.</summary>
        public void UpdateMediaColumns(TypedSource<Column> col) => Method([(Arg<Column>)col], optional: true);

        /// <summary>Mirrors EJ2's updateVisibleExpandCollapseRows.</summary>
        public void UpdateVisibleExpandCollapseRows() => Method(optional: true);

        /// <summary>Specifies scrollable width of the grid content.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies scrollable width of the grid content.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowInfo.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowInfo")]
    public sealed class RowInfo : JsObject
    {
        /// <summary>returns particular cell element.</summary>
        public ElementObject Cell => LiveObject<ElementObject>(optional: true);

        /// <summary>returns particular cell index.</summary>
        public Property<int> CellIndex => Property<int>(optional: true);

        /// <summary>returns particular row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>returns particular row data.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>returns particular rowIndex.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);
    }

    /// <summary>The HTMLTableCellElement interface provides special properties and methods (beyond the regular HTMLElement interface it also has available to it by inheritance) for manipulating the layout and presentation of table cells, either header cells ( ) or data cells ( ), in an HTML document.</summary>
    [Mirrors("lib.dom", "HTMLTableCellElement")]
    public sealed class HTMLTableCellElement : JsObject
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

    /// <summary>The ContextMenu is a graphical user interface that appears on the user right click/touch hold operation.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ContextMenu")]
    public sealed class ContextMenuObject : JsObject
    {
        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle> selector) => Method([(Arg<HTEle>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Triggers while rendering each menu item.</summary>
        public Event<MenuEventArgs> BeforeItemRender => Event<MenuEventArgs>();

        /// <summary>Closes the ContextMenu if it is opened.</summary>
        public void Close() => Method();

        /// <summary>Triggers once the component rendering is completed.</summary>
        public Event<EventObject> Created => Event<EventObject>();

        /// <summary>Defines class/multiple classes separated by a space in the Menu wrapper.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Destroys the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLUListElement Element => LiveObject<HTMLUListElement>();

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Context Menu component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
        public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable, Arg<bool> isUniqueId) => Method([items, enable, isUniqueId]);

        /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
        public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable) => Method([items, enable]);

        /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
        public void EnableItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Specifies whether to enable / disable the scrollable option in ContextMenu.</summary>
        public Property<bool> EnableScrolling => Property<bool>();

        /// <summary>Specifies the filter selector for elements inside the target in that the context menu will be opened.</summary>
        public Property<string> Filter => Property<string>();

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(Arg<string> item, Arg<bool> isUniqueId) => Method<IReadOnlyList<int>>([item, isUniqueId]);

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(Arg<string> item) => Method<IReadOnlyList<int>>([item]);

        /// <summary>Mirrors EJ2's getMenuWidth.</summary>
        public MethodResult<double> GetMenuWidth(TypedSource<ElementObject> menuElement, Arg<double> width, Arg<bool> isRtl) => Method<double>([(Arg<ElementObject>)menuElement, width, isRtl]);

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>This method is used to hide the menu items in the Menu based on the items text.</summary>
        public void HideItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>This method is used to hide the menu items in the Menu based on the items text.</summary>
        public void HideItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>If hoverDelay is set by particular number, the menu will open after that period.</summary>
        public Property<double> HoverDelay => Property<double>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>It is used to insert the menu items after the specified menu item text.</summary>
        public void InsertAfter(Arg<IReadOnlyList<FusionGridMenuItemModel>> items, Arg<string> text, Arg<bool> isUniqueId) => Method([items, text, isUniqueId]);

        /// <summary>It is used to insert the menu items after the specified menu item text.</summary>
        public void InsertAfter(Arg<IReadOnlyList<FusionGridMenuItemModel>> items, Arg<string> text) => Method([items, text]);

        /// <summary>It is used to insert the menu items before the specified menu item text.</summary>
        public void InsertBefore(Arg<IReadOnlyList<FusionGridMenuItemModel>> items, Arg<string> text, Arg<bool> isUniqueId) => Method([items, text, isUniqueId]);

        /// <summary>It is used to insert the menu items before the specified menu item text.</summary>
        public void InsertBefore(Arg<IReadOnlyList<FusionGridMenuItemModel>> items, Arg<string> text) => Method([items, text]);

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>This property allows you to define custom templates for items in the ContextMenu.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>();

        /// <summary>Specifies menu items with its properties which will be rendered as ContextMenu.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>This method is used to open the ContextMenu in specified position.</summary>
        public void Open(Arg<double> top, Arg<double> left, TypedSource<HTEle> target) => Method([top, left, (Arg<HTEle>)target]);

        /// <summary>This method is used to open the ContextMenu in specified position.</summary>
        public void Open(Arg<double> top, Arg<double> left) => Method([top, left]);

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>It is used to remove the menu items from the Menu based on the items text.</summary>
        public void RemoveItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>It is used to remove the menu items from the Menu based on the items text.</summary>
        public void RemoveItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Triggers while selecting menu item.</summary>
        public Event<MenuEventArgs> Select => Event<MenuEventArgs>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind<TRow>(Arg<TRow> newChanges) => Method([newChanges]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Specifies whether to show the sub menu or not on click.</summary>
        public Property<bool> ShowItemOnClick => Property<bool>();

        /// <summary>This method is used to show the menu items in the Menu based on the items text.</summary>
        public void ShowItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>This method is used to show the menu items in the Menu based on the items text.</summary>
        public void ShowItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Specifies target element selector in which the ContextMenu should be opened.</summary>
        public Property<string> Target => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DataSourceChangedEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataSourceChangedEventArgs.foreignKeyData")]
    public sealed class DataSourceChangedEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DataStateChangeEventArgs.action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataStateChangeEventArgs.action")]
    public sealed class DataStateChangeEventArgsAction : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets currentPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CurrentPage => Property<int>(optional: true);

        /// <summary>Gets filterChoiceCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FilterChoiceCount => Property<int>(optional: true);

        /// <summary>Gets filterModel, which EJ2 passes here at run time (seen by the probe).</summary>
        public DataStateChangeEventArgsActionFilterModel FilterModel => LiveObject<DataStateChangeEventArgsActionFilterModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets pageSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageSize => Property<int>(optional: true);

        /// <summary>Gets previousPage, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PreviousPage => Property<double>(optional: true);

        /// <summary>Gets query, which EJ2 passes here at run time (seen by the probe).</summary>
        public DataStateChangeEventArgsActionQuery Query => LiveObject<DataStateChangeEventArgsActionQuery>(optional: true);

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);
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
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string> value) => ReturnedObject<Predicate>([field, @operator, value]);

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

    /// <summary>The PointerEvent interface represents the state of a DOM event produced by a pointer such as the geometry of the contact point, the device type that generated the event, the amount of pressure that was applied on the contact surface, etc.</summary>
    [Mirrors("lib.dom", "PointerEvent")]
    public sealed class PointerEvent : JsObject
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

    /// <summary>What EJ2 passes or holds as IDialogUI.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IDialogUI")]
    public sealed class IDialogUI : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.cell")]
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

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.row.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.row")]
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

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.style.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.style")]
    public sealed class AggregateQueryCellInfoEventArgsStyle : JsObject
    {
        /// <summary>Gets gridRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsStyleGridRow GridRow => LiveObject<AggregateQueryCellInfoEventArgsStyleGridRow>(optional: true);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets style, which EJ2 passes here at run time (seen by the probe).</summary>
        public AggregateQueryCellInfoEventArgsStyleStyle Style => LiveObject<AggregateQueryCellInfoEventArgsStyleStyle>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance")]
    public sealed class ExcelExportCompleteArgsGridInstance : JsObject
    {
        /// <summary>Gets addNewRowFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AddNewRowFocus => Property<bool>();

        /// <summary>Gets aggregateModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceAggregateModule AggregateModule => LiveObject<ExcelExportCompleteArgsGridInstanceAggregateModule>(optional: true);

        /// <summary>Gets allowServerDataBinding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Gets ariaService, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceAriaService AriaService => LiveObject<ExcelExportCompleteArgsGridInstanceAriaService>();

        /// <summary>Gets asyncTimeOut, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> AsyncTimeOut => Property<double>();

        /// <summary>Gets autoFitColumnsResize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoFitColumnsResize => Property<bool>();

        /// <summary>Gets bulkChanges, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceBulkChanges BulkChanges => LiveObject<ExcelExportCompleteArgsGridInstanceBulkChanges>();

        /// <summary>Gets changedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceChangedProperties ChangedProperties => LiveObject<ExcelExportCompleteArgsGridInstanceChangedProperties>();

        /// <summary>Gets checkAllRows, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckAllRows => Property<string>();

        /// <summary>Gets childChangedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceChildChangedProperties ChildChangedProperties => LiveObject<ExcelExportCompleteArgsGridInstanceChildChangedProperties>();

        /// <summary>Gets childGridLevel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ChildGridLevel => Property<double>();

        /// <summary>Gets clipboardModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceClipboardModule ClipboardModule => LiveObject<ExcelExportCompleteArgsGridInstanceClipboardModule>();

        /// <summary>Gets componentRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ComponentRefresh() => Method();

        /// <summary>Gets contentModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceContentModule ContentModule => LiveObject<ExcelExportCompleteArgsGridInstanceContentModule>();

        /// <summary>Gets contentRowIndexes, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceContentRowIndexes ContentRowIndexes => LiveObject<ExcelExportCompleteArgsGridInstanceContentRowIndexes>();

        /// <summary>Gets dataBoundFunction, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DataBoundFunction() => Method();

        /// <summary>Gets defaultChartLocale, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceDefaultChartLocale DefaultChartLocale => LiveObject<ExcelExportCompleteArgsGridInstanceDefaultChartLocale>();

        /// <summary>Gets defaultLocale, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceDefaultLocale DefaultLocale => LiveObject<ExcelExportCompleteArgsGridInstanceDefaultLocale>();

        /// <summary>Gets detailRowModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceDetailRowModule DetailRowModule => LiveObject<ExcelExportCompleteArgsGridInstanceDetailRowModule>();

        /// <summary>Gets detailTemplateFn, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DetailTemplateFn() => Method();

        /// <summary>Gets editModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceEditModule EditModule => LiveObject<ExcelExportCompleteArgsGridInstanceEditModule>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets enableDeepCompare, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableDeepCompare => Property<bool>();

        /// <summary>Gets enableLogger, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableLogger => Property<bool>();

        /// <summary>Gets enableSeamlessScrolling, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableSeamlessScrolling => Property<bool>();

        /// <summary>Gets excelExportModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceExcelExportModule ExcelExportModule => LiveObject<ExcelExportCompleteArgsGridInstanceExcelExportModule>();

        /// <summary>Gets filterModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceFilterModule FilterModule => LiveObject<ExcelExportCompleteArgsGridInstanceFilterModule>();

        /// <summary>Gets filterOperators, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceFilterOperators FilterOperators => LiveObject<ExcelExportCompleteArgsGridInstanceFilterOperators>();

        /// <summary>Gets finalUpdate, which EJ2 passes here at run time (seen by the probe).</summary>
        public void FinalUpdate() => Method();

        /// <summary>Gets fixedCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FixedCount => Property<int>();

        /// <summary>Gets fixedcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Fixedcount => Property<double>();

        /// <summary>Gets focusModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceFocusModule FocusModule => LiveObject<ExcelExportCompleteArgsGridInstanceFocusModule>();

        /// <summary>Gets footerElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement FooterElement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets freezeColumnRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FreezeColumnRefresh => Property<bool>();

        /// <summary>Gets frozenLeftCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FrozenLeftCount => Property<int>();

        /// <summary>Gets frozenRightCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FrozenRightCount => Property<int>();

        /// <summary>Gets getShowHideService, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceGetShowHideService GetShowHideService => LiveObject<ExcelExportCompleteArgsGridInstanceGetShowHideService>();

        /// <summary>Gets gridPager, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement GridPager => LiveObject<HTMLElement>();

        /// <summary>Gets groupModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceGroupModule GroupModule => LiveObject<ExcelExportCompleteArgsGridInstanceGroupModule>();

        /// <summary>Gets headerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceHeaderModule HeaderModule => LiveObject<ExcelExportCompleteArgsGridInstanceHeaderModule>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets ignoreCollectionWatch, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Gets isAddNewRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAddNewRow => Property<bool>();

        /// <summary>Gets isAngular, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Gets isAutoFitColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoFitColumns => Property<bool>();

        /// <summary>Gets isAutoGen, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoGen => Property<bool>();

        /// <summary>Gets isAutoGenerateColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoGenerateColumns => Property<bool>();

        /// <summary>Gets isChangeDataSourceCall, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChangeDataSourceCall => Property<bool>();

        /// <summary>Gets isCheckBoxSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCheckBoxSelection => Property<bool>();

        /// <summary>Gets isComplexArraySetter, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsComplexArraySetter => Property<bool>();

        /// <summary>Gets isDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Gets isEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsEdit => Property<bool>();

        /// <summary>Gets isExportGrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExportGrid => Property<bool>();

        /// <summary>Gets isInitial, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInitial => Property<bool>();

        /// <summary>Gets isInitialLoad, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInitialLoad => Property<bool>();

        /// <summary>Gets isManualRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsManualRefresh => Property<bool>();

        /// <summary>Gets isPersistSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPersistSelection => Property<bool>();

        /// <summary>Gets isPreparedFrozenColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPreparedFrozenColumns => Property<bool>();

        /// <summary>Gets isPreventScrollEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPreventScrollEvent => Property<bool>();

        /// <summary>Gets isPrinting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPrinting => Property<bool>(optional: true);

        /// <summary>Gets isProtectedOnChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsProtectedOnChange => Property<bool>();

        /// <summary>Gets isReact, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Gets isReactHybrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReactHybrid => Property<bool>();

        /// <summary>Gets isRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRendered => Property<bool>();

        /// <summary>Gets isServerRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Gets isSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSpan => Property<bool>();

        /// <summary>Gets isStringTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsStringTemplate => Property<bool>();

        /// <summary>Gets isVirtualAdaptive, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVirtualAdaptive => Property<bool>();

        /// <summary>Gets isVue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Gets isWidgetsDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsWidgetsDestroyed => Property<bool>();

        /// <summary>Gets islazyloadRequest, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IslazyloadRequest => Property<bool>();

        /// <summary>Gets keyA, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> KeyA => Property<bool>();

        /// <summary>Gets keyConfigs, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceKeyConfigs KeyConfigs => LiveObject<ExcelExportCompleteArgsGridInstanceKeyConfigs>();

        /// <summary>Gets keyboardModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceKeyboardModule KeyboardModule => LiveObject<ExcelExportCompleteArgsGridInstanceKeyboardModule>();

        /// <summary>Gets leftcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Leftcount => Property<double>();

        /// <summary>Gets localObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceLocalObserver LocalObserver => LiveObject<ExcelExportCompleteArgsGridInstanceLocalObserver>();

        /// <summary>Gets localeObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceLocaleObj LocaleObj => LiveObject<ExcelExportCompleteArgsGridInstanceLocaleObj>();

        /// <summary>Gets lockcolPositionCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> LockcolPositionCount => Property<int>();

        /// <summary>Gets loggerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceLoggerModule LoggerModule => LiveObject<ExcelExportCompleteArgsGridInstanceLoggerModule>();

        /// <summary>Gets media, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceMedia Media => LiveObject<ExcelExportCompleteArgsGridInstanceMedia>();

        /// <summary>Gets mediaBindInstance, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceMediaBindInstance MediaBindInstance => LiveObject<ExcelExportCompleteArgsGridInstanceMediaBindInstance>();

        /// <summary>Gets mergeCells, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceMergeCells MergeCells => LiveObject<ExcelExportCompleteArgsGridInstanceMergeCells>();

        /// <summary>Gets mergePersistData, which EJ2 passes here at run time (seen by the probe).</summary>
        public void MergePersistData() => Method();

        /// <summary>Gets mergedColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> MergedColumns => Property<bool>();

        /// <summary>Gets modelObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceModelObserver ModelObserver => LiveObject<ExcelExportCompleteArgsGridInstanceModelObserver>();

        /// <summary>Gets moduleLoader, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceModuleLoader ModuleLoader => LiveObject<ExcelExportCompleteArgsGridInstanceModuleLoader>();

        /// <summary>Gets movableCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> MovableCount => Property<int>();

        /// <summary>Gets movablecount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Movablecount => Property<double>();

        /// <summary>Gets needsID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> NeedsID => Property<bool>();

        /// <summary>Gets oldProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceOldProperties OldProperties => LiveObject<ExcelExportCompleteArgsGridInstanceOldProperties>();

        /// <summary>Gets pageRequireRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PageRequireRefresh => Property<bool>();

        /// <summary>Gets pageTemplateChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PageTemplateChange => Property<bool>();

        /// <summary>Gets pagerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstancePagerModule PagerModule => LiveObject<ExcelExportCompleteArgsGridInstancePagerModule>();

        /// <summary>Gets pdfExportModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstancePdfExportModule PdfExportModule => LiveObject<ExcelExportCompleteArgsGridInstancePdfExportModule>(optional: true);

        /// <summary>Gets pinnedRowIndexes, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstancePinnedRowIndexes PinnedRowIndexes => LiveObject<ExcelExportCompleteArgsGridInstancePinnedRowIndexes>();

        /// <summary>Gets pinnedTopRowKeys, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstancePinnedTopRowKeys PinnedTopRowKeys => LiveObject<ExcelExportCompleteArgsGridInstancePinnedTopRowKeys>();

        /// <summary>Gets prevPageMoving, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PrevPageMoving => Property<bool>();

        /// <summary>Gets preventAutoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PreventAutoFit => Property<bool>();

        /// <summary>Gets printModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstancePrintModule PrintModule => LiveObject<ExcelExportCompleteArgsGridInstancePrintModule>();

        /// <summary>Gets properties, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceProperties Properties => LiveObject<ExcelExportCompleteArgsGridInstanceProperties>();

        /// <summary>Gets randomId, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceRandomId RandomId => LiveObject<ExcelExportCompleteArgsGridInstanceRandomId>();

        /// <summary>Gets refreshing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Refreshing => Property<bool>();

        /// <summary>Gets renderModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceRenderModule RenderModule => LiveObject<ExcelExportCompleteArgsGridInstanceRenderModule>();

        /// <summary>Gets reorderModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceReorderModule ReorderModule => LiveObject<ExcelExportCompleteArgsGridInstanceReorderModule>();

        /// <summary>Gets requireTemplateRef, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RequireTemplateRef => Property<bool>();

        /// <summary>Gets resizeModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceResizeModule ResizeModule => LiveObject<ExcelExportCompleteArgsGridInstanceResizeModule>();

        /// <summary>Gets rightcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Rightcount => Property<double>();

        /// <summary>Gets rowUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowUid => Property<double>();

        /// <summary>Gets scrollModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceScrollModule ScrollModule => LiveObject<ExcelExportCompleteArgsGridInstanceScrollModule>();

        /// <summary>Gets searchModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceSearchModule SearchModule => LiveObject<ExcelExportCompleteArgsGridInstanceSearchModule>();

        /// <summary>Gets selectVirtualRowOnAdd, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> SelectVirtualRowOnAdd => Property<bool>();

        /// <summary>Gets selectionModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceSelectionModule SelectionModule => LiveObject<ExcelExportCompleteArgsGridInstanceSelectionModule>();

        /// <summary>Gets serviceLocator, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceServiceLocator ServiceLocator => LiveObject<ExcelExportCompleteArgsGridInstanceServiceLocator>();

        /// <summary>Gets sortModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceSortModule SortModule => LiveObject<ExcelExportCompleteArgsGridInstanceSortModule>();

        /// <summary>Gets tableIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TableIndex => Property<int>();

        /// <summary>Gets tablesCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TablesCount => Property<int>();

        /// <summary>Gets toolTipObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceToolTipObj ToolTipObj => LiveObject<ExcelExportCompleteArgsGridInstanceToolTipObj>();

        /// <summary>Gets toolbarModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceToolbarModule ToolbarModule => LiveObject<ExcelExportCompleteArgsGridInstanceToolbarModule>();

        /// <summary>Gets totalDataRecordsCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TotalDataRecordsCount => Property<int>();

        /// <summary>Gets translateX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TranslateX => Property<double>();

        /// <summary>Gets vGroupOffsets, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceVGroupOffsets VGroupOffsets => LiveObject<ExcelExportCompleteArgsGridInstanceVGroupOffsets>();

        /// <summary>Gets valueFormatterService, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceValueFormatterService ValueFormatterService => LiveObject<ExcelExportCompleteArgsGridInstanceValueFormatterService>();

        /// <summary>Gets visibleFrozenFixed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenFixed => Property<double>();

        /// <summary>Gets visibleFrozenLeft, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenLeft => Property<double>();

        /// <summary>Gets visibleFrozenRight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenRight => Property<double>();

        /// <summary>Gets visibleMovable, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleMovable => Property<double>();

        /// <summary>Gets widthService, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExcelExportCompleteArgsGridInstanceWidthService WidthService => LiveObject<ExcelExportCompleteArgsGridInstanceWidthService>();
    }

    /// <summary>What EJ2 passes or holds as ExcelHeaderQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelHeaderQueryCellInfoEventArgs.cell")]
    public sealed class ExcelHeaderQueryCellInfoEventArgsCell : JsObject
    {
        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ExcelHeaderQueryCellInfoEventArgs.gridCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelHeaderQueryCellInfoEventArgs.gridCell")]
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

        /// <summary>Defines the color of font.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Defines the name of font.</summary>
        public Property<string> FontName => Property<string>(optional: true);

        /// <summary>Defines the size of font.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the horizontal alignment for cell style.</summary>
        public Property<FusionGridExcelHAlign> HAlign => Property<FusionGridExcelHAlign>(optional: true);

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
        public Property<FusionGridExcelVAlign> VAlign => Property<FusionGridExcelVAlign>(optional: true);

        /// <summary>Defines the wrapText for cell style.</summary>
        public Property<bool> WrapText => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExcelQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelQueryCellInfoEventArgs.cell")]
    public sealed class ExcelQueryCellInfoEventArgsCell : JsObject
    {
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

    /// <summary>What EJ2 passes or holds as ExportDetailDataBoundEventArgs.exportProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailDataBoundEventArgs.exportProperties")]
    public sealed class ExportDetailDataBoundEventArgsExportProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExportDetailTemplateEventArgs.row.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailTemplateEventArgs.row")]
    public sealed class ExportDetailTemplateEventArgsRow : JsObject
    {
        /// <summary>Gets bColumnSpanExists, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> BColumnSpanExists => Property<bool>(optional: true);

        /// <summary>Gets gridCells, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportDetailTemplateEventArgsRowGridCells GridCells => LiveObject<ExportDetailTemplateEventArgsRowGridCells>(optional: true);

        /// <summary>Gets gridRowOverflowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> GridRowOverflowIndex => Property<int>(optional: true);

        /// <summary>Gets grouping, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportDetailTemplateEventArgsRowGrouping Grouping => LiveObject<ExportDetailTemplateEventArgsRowGrouping>(optional: true);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Gets isHeaderRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsHeaderRow => Property<bool>(optional: true);

        /// <summary>Gets isPageBreakRowSpanApplied, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPageBreakRowSpanApplied => Property<bool>(optional: true);

        /// <summary>Gets isRowHeightSet, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRowHeightSet => Property<bool>(optional: true);

        /// <summary>Gets isRowMergeComplete, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRowMergeComplete => Property<bool>(optional: true);

        /// <summary>Gets isRowSpanRowHeightSet, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRowSpanRowHeightSet => Property<bool>(optional: true);

        /// <summary>Gets isrowFinish, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsrowFinish => Property<bool>(optional: true);

        /// <summary>Gets noOfPageCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> NoOfPageCount => Property<int>(optional: true);

        /// <summary>Gets pdfGrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportDetailTemplateEventArgsRowPdfGrid PdfGrid => LiveObject<ExportDetailTemplateEventArgsRowPdfGrid>(optional: true);

        /// <summary>Gets repeatFlag, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RepeatFlag => Property<bool>(optional: true);

        /// <summary>Gets rowFontSplit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RowFontSplit => Property<bool>(optional: true);

        /// <summary>Gets rowHeight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowHeight => Property<double>(optional: true);

        /// <summary>Gets rowStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportDetailTemplateEventArgsRowRowStyle RowStyle => LiveObject<ExportDetailTemplateEventArgsRowRowStyle>(optional: true);

        /// <summary>Gets rowWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowWidth => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as DetailTemplateProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailTemplateProperties")]
    public sealed class DetailTemplateProperties : JsObject
    {
        /// <summary>Defines the total columns length of the detail pdf grid.</summary>
        public Property<int> ColumnCount => Property<int>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the text for the cell.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExportGroupCaptionEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportGroupCaptionEventArgs.data")]
    public sealed class ExportGroupCaptionEventArgsData : JsObject
    {
        /// <summary>Gets aggregates, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportGroupCaptionEventArgsDataAggregates Aggregates => LiveObject<ExportGroupCaptionEventArgsDataAggregates>();

        /// <summary>Gets count, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Count => Property<int>();

        /// <summary>Gets field, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Gets items, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets key, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Key => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PdfStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfStyle")]
    public sealed class PdfStyle : JsObject
    {
        /// <summary>Defines the background color.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Defines the font bold.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Defines the font family.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Defines the font size.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the indent alignment.</summary>
        public Property<FusionGridPdfHAlign> Indent => Property<FusionGridPdfHAlign>(optional: true);

        /// <summary>Defines the italic font.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Defines the cell indent.</summary>
        public Property<double> ParagraphIndent => Property<double>(optional: true);

        /// <summary>Defines the strike-out font.</summary>
        public Property<bool> Strikeout => Property<bool>(optional: true);

        /// <summary>Defines the horizontal alignment.</summary>
        public Property<FusionGridPdfHAlign> TextAlignment => Property<FusionGridPdfHAlign>(optional: true);

        /// <summary>Defines the brush color of font.</summary>
        public Property<string> TextBrushColor => Property<string>(optional: true);

        /// <summary>Defines the pen color of font.</summary>
        public Property<string> TextPenColor => Property<string>(optional: true);

        /// <summary>Defines the underlined font.</summary>
        public Property<bool> Underline => Property<bool>(optional: true);

        /// <summary>Defines the horizontal alignment.</summary>
        public Property<FusionGridPdfVAlign> VerticalAlignment => Property<FusionGridPdfVAlign>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as CustomOperators.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CustomOperators")]
    public sealed class CustomOperators : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ICustomOptr.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ICustomOptr")]
    public sealed class ICustomOptr : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as IEditCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IEditCell")]
    public sealed class IEditCell : JsObject
    {
        /// <summary>Mirrors EJ2's create.</summary>
        public WriteOnly<string> Create => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public WriteOnly<string> Destroy => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's read.</summary>
        public WriteOnly<string> Read => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's write.</summary>
        public WriteOnly<string> Write => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IFilter.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IFilter")]
    public sealed class IFilter : JsObject
    {
        /// <summary>Mirrors EJ2's dataSource.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Mirrors EJ2's hideSearchbox.</summary>
        public Property<bool> HideSearchbox => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's itemTemplate.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's operator.</summary>
        public Property<string> Operator => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IFilterUI.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IFilterUI")]
    public sealed class IFilterUI : JsObject
    {
        /// <summary>Mirrors EJ2's create.</summary>
        public WriteOnly<string> Create => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public WriteOnly<string> Destroy => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's read.</summary>
        public WriteOnly<string> Read => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's write.</summary>
        public WriteOnly<string> Write => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TemplateProps.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TemplateProps")]
    public sealed class TemplateProps : JsObject
    {
        /// <summary>Specifies whether the aria-label attribute is enabled for template column cells.</summary>
        public Property<bool> EnableAriaLabel => Property<bool>(optional: true);
    }

    /// <summary>Defines the pending state for Custom Service Data.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PendingState")]
    public sealed class PendingState : JsObject
    {
        /// <summary>Grouping property for Custom data service.</summary>
        public Property<IReadOnlyList<string>> Group => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>DataSource changed through set model.</summary>
        public Property<bool> IsDataChanged => Property<bool>(optional: true);

        /// <summary>Defines the current state of the action.</summary>
        public Property<bool> IsPending => Property<bool>(optional: true);
    }

    /// <summary>KeyboardEvents.</summary>
    [Mirrors("@syncfusion/ej2-base", "KeyboardEventArgs")]
    public sealed class KeyboardEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>action of the KeyboardEvent.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>The KeyboardEvent.altKey read-only property is a boolean value that indicates if the alt key (Option or ⌥ on macOS) was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.code property represents a physical key on the keyboard (as opposed to the character generated by pressing the key).</summary>
        public ReadOnly<string> Code => ReadOnly<string>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The KeyboardEvent.ctrlKey read-only property returns a boolean value that indicates if the control key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The UIEvent.detail read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The KeyboardEvent.getModifierState() method returns the current state of the specified modifier key: true if the modifier is active (that is the modifier key is pressed or locked), otherwise, false.</summary>
        public MethodResult<bool> GetModifierState(Arg<string> keyArg) => Method<bool>([keyArg]);

        /// <summary>The KeyboardEvent.isComposing read-only property returns a boolean value indicating if the event is fired within a composition session, i.e., after compositionstart and before compositionend.</summary>
        public ReadOnly<bool> IsComposing => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The KeyboardEvent interface's key read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>();

        /// <summary>The KeyboardEvent.location read-only property returns an unsigned long representing the location of the key on the keyboard or other input device.</summary>
        public ReadOnly<double> Location => ReadOnly<double>();

        /// <summary>The KeyboardEvent.metaKey read-only property returning a boolean value that indicates if the Meta key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The repeat read-only property of the KeyboardEvent interface returns a boolean value that is true if the given key is being held down such that it is automatically repeating.</summary>
        public ReadOnly<bool> Repeat => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.shiftKey read-only property is a boolean value that indicates if the shift key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopImmediatePropagation() method of the Event interface prevents other listeners of the same event from being called.</summary>
        public void StopImmediatePropagation() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The read-only target property of the Event interface is a reference to the object onto which the event was dispatched.</summary>
        public EventTarget Target => LiveObject<EventTarget>(nullable: true);

        /// <summary>The timeStamp read-only property of the Event interface returns the time (in milliseconds) at which the event was created.</summary>
        public ReadOnly<double> TimeStamp => ReadOnly<double>();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance")]
    public sealed class PdfExportCompleteArgsGridInstance : JsObject
    {
        /// <summary>Gets addNewRowFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AddNewRowFocus => Property<bool>();

        /// <summary>Gets aggregateModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceAggregateModule AggregateModule => LiveObject<PdfExportCompleteArgsGridInstanceAggregateModule>();

        /// <summary>Gets allowServerDataBinding, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Gets ariaService, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceAriaService AriaService => LiveObject<PdfExportCompleteArgsGridInstanceAriaService>();

        /// <summary>Gets asyncTimeOut, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> AsyncTimeOut => Property<double>();

        /// <summary>Gets autoFitColumnsResize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoFitColumnsResize => Property<bool>();

        /// <summary>Gets bulkChanges, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceBulkChanges BulkChanges => LiveObject<PdfExportCompleteArgsGridInstanceBulkChanges>();

        /// <summary>Gets changedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceChangedProperties ChangedProperties => LiveObject<PdfExportCompleteArgsGridInstanceChangedProperties>();

        /// <summary>Gets checkAllRows, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CheckAllRows => Property<string>();

        /// <summary>Gets childChangedProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceChildChangedProperties ChildChangedProperties => LiveObject<PdfExportCompleteArgsGridInstanceChildChangedProperties>();

        /// <summary>Gets childGridLevel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ChildGridLevel => Property<double>();

        /// <summary>Gets clipboardModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceClipboardModule ClipboardModule => LiveObject<PdfExportCompleteArgsGridInstanceClipboardModule>();

        /// <summary>Gets componentRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ComponentRefresh() => Method();

        /// <summary>Gets contentModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceContentModule ContentModule => LiveObject<PdfExportCompleteArgsGridInstanceContentModule>();

        /// <summary>Gets contentRowIndexes, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceContentRowIndexes ContentRowIndexes => LiveObject<PdfExportCompleteArgsGridInstanceContentRowIndexes>();

        /// <summary>Gets dataBoundFunction, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DataBoundFunction() => Method();

        /// <summary>Gets defaultChartLocale, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceDefaultChartLocale DefaultChartLocale => LiveObject<PdfExportCompleteArgsGridInstanceDefaultChartLocale>();

        /// <summary>Gets defaultLocale, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceDefaultLocale DefaultLocale => LiveObject<PdfExportCompleteArgsGridInstanceDefaultLocale>();

        /// <summary>Gets detailRowModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceDetailRowModule DetailRowModule => LiveObject<PdfExportCompleteArgsGridInstanceDetailRowModule>();

        /// <summary>Gets detailTemplateFn, which EJ2 passes here at run time (seen by the probe).</summary>
        public void DetailTemplateFn() => Method();

        /// <summary>Gets editModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceEditModule EditModule => LiveObject<PdfExportCompleteArgsGridInstanceEditModule>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets enableDeepCompare, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableDeepCompare => Property<bool>();

        /// <summary>Gets enableLogger, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableLogger => Property<bool>();

        /// <summary>Gets enableSeamlessScrolling, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableSeamlessScrolling => Property<bool>();

        /// <summary>Gets excelExportModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceExcelExportModule ExcelExportModule => LiveObject<PdfExportCompleteArgsGridInstanceExcelExportModule>();

        /// <summary>Gets filterModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceFilterModule FilterModule => LiveObject<PdfExportCompleteArgsGridInstanceFilterModule>();

        /// <summary>Gets filterOperators, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceFilterOperators FilterOperators => LiveObject<PdfExportCompleteArgsGridInstanceFilterOperators>();

        /// <summary>Gets finalUpdate, which EJ2 passes here at run time (seen by the probe).</summary>
        public void FinalUpdate() => Method();

        /// <summary>Gets fixedCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FixedCount => Property<int>();

        /// <summary>Gets fixedcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Fixedcount => Property<double>();

        /// <summary>Gets focusModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceFocusModule FocusModule => LiveObject<PdfExportCompleteArgsGridInstanceFocusModule>();

        /// <summary>Gets footerElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement FooterElement => LiveObject<HTMLElement>();

        /// <summary>Gets freezeColumnRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FreezeColumnRefresh => Property<bool>();

        /// <summary>Gets frozenLeftCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FrozenLeftCount => Property<int>();

        /// <summary>Gets frozenRightCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FrozenRightCount => Property<int>();

        /// <summary>Gets getShowHideService, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceGetShowHideService GetShowHideService => LiveObject<PdfExportCompleteArgsGridInstanceGetShowHideService>();

        /// <summary>Gets gridPager, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement GridPager => LiveObject<HTMLElement>();

        /// <summary>Gets groupModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceGroupModule GroupModule => LiveObject<PdfExportCompleteArgsGridInstanceGroupModule>();

        /// <summary>Gets headerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceHeaderModule HeaderModule => LiveObject<PdfExportCompleteArgsGridInstanceHeaderModule>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets ignoreCollectionWatch, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Gets isAddNewRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAddNewRow => Property<bool>();

        /// <summary>Gets isAngular, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Gets isAutoFitColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoFitColumns => Property<bool>();

        /// <summary>Gets isAutoGen, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoGen => Property<bool>();

        /// <summary>Gets isAutoGenerateColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAutoGenerateColumns => Property<bool>();

        /// <summary>Gets isChangeDataSourceCall, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChangeDataSourceCall => Property<bool>();

        /// <summary>Gets isCheckBoxSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCheckBoxSelection => Property<bool>();

        /// <summary>Gets isComplexArraySetter, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsComplexArraySetter => Property<bool>();

        /// <summary>Gets isDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Gets isEdit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsEdit => Property<bool>();

        /// <summary>Gets isExportGrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsExportGrid => Property<bool>();

        /// <summary>Gets isInitial, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInitial => Property<bool>();

        /// <summary>Gets isInitialLoad, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInitialLoad => Property<bool>();

        /// <summary>Gets isManualRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsManualRefresh => Property<bool>();

        /// <summary>Gets isPersistSelection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPersistSelection => Property<bool>();

        /// <summary>Gets isPreparedFrozenColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPreparedFrozenColumns => Property<bool>();

        /// <summary>Gets isPreventScrollEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPreventScrollEvent => Property<bool>();

        /// <summary>Gets isProtectedOnChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsProtectedOnChange => Property<bool>();

        /// <summary>Gets isReact, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Gets isReactHybrid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReactHybrid => Property<bool>();

        /// <summary>Gets isRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRendered => Property<bool>();

        /// <summary>Gets isServerRendered, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Gets isSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSpan => Property<bool>();

        /// <summary>Gets isStringTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsStringTemplate => Property<bool>();

        /// <summary>Gets isVirtualAdaptive, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVirtualAdaptive => Property<bool>();

        /// <summary>Gets isVue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Gets isWidgetsDestroyed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsWidgetsDestroyed => Property<bool>();

        /// <summary>Gets islazyloadRequest, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IslazyloadRequest => Property<bool>();

        /// <summary>Gets keyA, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> KeyA => Property<bool>();

        /// <summary>Gets keyConfigs, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceKeyConfigs KeyConfigs => LiveObject<PdfExportCompleteArgsGridInstanceKeyConfigs>();

        /// <summary>Gets keyboardModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceKeyboardModule KeyboardModule => LiveObject<PdfExportCompleteArgsGridInstanceKeyboardModule>();

        /// <summary>Gets leftcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Leftcount => Property<double>();

        /// <summary>Gets localObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceLocalObserver LocalObserver => LiveObject<PdfExportCompleteArgsGridInstanceLocalObserver>();

        /// <summary>Gets localeObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceLocaleObj LocaleObj => LiveObject<PdfExportCompleteArgsGridInstanceLocaleObj>();

        /// <summary>Gets lockcolPositionCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> LockcolPositionCount => Property<int>();

        /// <summary>Gets loggerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceLoggerModule LoggerModule => LiveObject<PdfExportCompleteArgsGridInstanceLoggerModule>();

        /// <summary>Gets media, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceMedia Media => LiveObject<PdfExportCompleteArgsGridInstanceMedia>();

        /// <summary>Gets mediaBindInstance, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceMediaBindInstance MediaBindInstance => LiveObject<PdfExportCompleteArgsGridInstanceMediaBindInstance>();

        /// <summary>Gets mergeCells, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceMergeCells MergeCells => LiveObject<PdfExportCompleteArgsGridInstanceMergeCells>();

        /// <summary>Gets mergePersistData, which EJ2 passes here at run time (seen by the probe).</summary>
        public void MergePersistData() => Method();

        /// <summary>Gets mergedColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> MergedColumns => Property<bool>();

        /// <summary>Gets modelObserver, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceModelObserver ModelObserver => LiveObject<PdfExportCompleteArgsGridInstanceModelObserver>();

        /// <summary>Gets moduleLoader, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceModuleLoader ModuleLoader => LiveObject<PdfExportCompleteArgsGridInstanceModuleLoader>();

        /// <summary>Gets movableCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> MovableCount => Property<int>();

        /// <summary>Gets movablecount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Movablecount => Property<double>();

        /// <summary>Gets needsID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> NeedsID => Property<bool>();

        /// <summary>Gets oldProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceOldProperties OldProperties => LiveObject<PdfExportCompleteArgsGridInstanceOldProperties>();

        /// <summary>Gets pageRequireRefresh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PageRequireRefresh => Property<bool>();

        /// <summary>Gets pageTemplateChange, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PageTemplateChange => Property<bool>();

        /// <summary>Gets pagerModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstancePagerModule PagerModule => LiveObject<PdfExportCompleteArgsGridInstancePagerModule>();

        /// <summary>Gets pdfExportModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstancePdfExportModule PdfExportModule => LiveObject<PdfExportCompleteArgsGridInstancePdfExportModule>();

        /// <summary>Gets pinnedRowIndexes, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstancePinnedRowIndexes PinnedRowIndexes => LiveObject<PdfExportCompleteArgsGridInstancePinnedRowIndexes>();

        /// <summary>Gets pinnedTopRowKeys, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstancePinnedTopRowKeys PinnedTopRowKeys => LiveObject<PdfExportCompleteArgsGridInstancePinnedTopRowKeys>();

        /// <summary>Gets prevPageMoving, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PrevPageMoving => Property<bool>();

        /// <summary>Gets preventAutoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PreventAutoFit => Property<bool>();

        /// <summary>Gets printModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstancePrintModule PrintModule => LiveObject<PdfExportCompleteArgsGridInstancePrintModule>();

        /// <summary>Gets properties, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceProperties Properties => LiveObject<PdfExportCompleteArgsGridInstanceProperties>();

        /// <summary>Gets randomId, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceRandomId RandomId => LiveObject<PdfExportCompleteArgsGridInstanceRandomId>();

        /// <summary>Gets refreshing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Refreshing => Property<bool>();

        /// <summary>Gets renderModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceRenderModule RenderModule => LiveObject<PdfExportCompleteArgsGridInstanceRenderModule>();

        /// <summary>Gets reorderModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceReorderModule ReorderModule => LiveObject<PdfExportCompleteArgsGridInstanceReorderModule>();

        /// <summary>Gets requireTemplateRef, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RequireTemplateRef => Property<bool>();

        /// <summary>Gets resizeModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceResizeModule ResizeModule => LiveObject<PdfExportCompleteArgsGridInstanceResizeModule>();

        /// <summary>Gets rightcount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Rightcount => Property<double>();

        /// <summary>Gets rowUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowUid => Property<double>();

        /// <summary>Gets scrollModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceScrollModule ScrollModule => LiveObject<PdfExportCompleteArgsGridInstanceScrollModule>();

        /// <summary>Gets searchModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceSearchModule SearchModule => LiveObject<PdfExportCompleteArgsGridInstanceSearchModule>();

        /// <summary>Gets selectVirtualRowOnAdd, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> SelectVirtualRowOnAdd => Property<bool>();

        /// <summary>Gets selectionModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceSelectionModule SelectionModule => LiveObject<PdfExportCompleteArgsGridInstanceSelectionModule>();

        /// <summary>Gets serviceLocator, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceServiceLocator ServiceLocator => LiveObject<PdfExportCompleteArgsGridInstanceServiceLocator>();

        /// <summary>Gets sortModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceSortModule SortModule => LiveObject<PdfExportCompleteArgsGridInstanceSortModule>();

        /// <summary>Gets tableIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TableIndex => Property<int>();

        /// <summary>Gets tablesCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TablesCount => Property<int>();

        /// <summary>Gets toolTipObj, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceToolTipObj ToolTipObj => LiveObject<PdfExportCompleteArgsGridInstanceToolTipObj>();

        /// <summary>Gets toolbarModule, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceToolbarModule ToolbarModule => LiveObject<PdfExportCompleteArgsGridInstanceToolbarModule>();

        /// <summary>Gets totalDataRecordsCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TotalDataRecordsCount => Property<int>();

        /// <summary>Gets translateX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TranslateX => Property<double>();

        /// <summary>Gets vGroupOffsets, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceVGroupOffsets VGroupOffsets => LiveObject<PdfExportCompleteArgsGridInstanceVGroupOffsets>();

        /// <summary>Gets valueFormatterService, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceValueFormatterService ValueFormatterService => LiveObject<PdfExportCompleteArgsGridInstanceValueFormatterService>();

        /// <summary>Gets visibleFrozenFixed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenFixed => Property<double>();

        /// <summary>Gets visibleFrozenLeft, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenLeft => Property<double>();

        /// <summary>Gets visibleFrozenRight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleFrozenRight => Property<double>();

        /// <summary>Gets visibleMovable, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> VisibleMovable => Property<double>();

        /// <summary>Gets widthService, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfExportCompleteArgsGridInstanceWidthService WidthService => LiveObject<PdfExportCompleteArgsGridInstanceWidthService>();
    }

    /// <summary>What EJ2 passes or holds as PdfHeaderQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeaderQueryCellInfoEventArgs.cell")]
    public sealed class PdfHeaderQueryCellInfoEventArgsCell : JsObject
    {
        /// <summary>Gets cellHeight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CellHeight => Property<double>();

        /// <summary>Gets cellStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfHeaderQueryCellInfoEventArgsCellCellStyle CellStyle => LiveObject<PdfHeaderQueryCellInfoEventArgsCellCellStyle>();

        /// <summary>Gets cellWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CellWidth => Property<double>();

        /// <summary>Gets colSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ColSpan => Property<double>();

        /// <summary>Gets finsh, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Finsh => Property<bool>();

        /// <summary>Gets fontSpilt, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> FontSpilt => Property<bool>();

        /// <summary>Gets gridRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfHeaderQueryCellInfoEventArgsCellGridRow GridRow => LiveObject<PdfHeaderQueryCellInfoEventArgsCellGridRow>();

        /// <summary>Gets gridRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> GridRowSpan => Property<double>();

        /// <summary>Gets hasColSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasColSpan => Property<bool>();

        /// <summary>Gets hasRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasRowSpan => Property<bool>();

        /// <summary>Gets isFinish, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFinish => Property<bool>();

        /// <summary>Gets objectValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ObjectValue => Property<string>();

        /// <summary>Gets present, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Present => Property<bool>();

        /// <summary>Gets rowSpanRemainingHeight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowSpanRemainingHeight => Property<double>();

        /// <summary>Gets tempval, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Tempval => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfHeaderQueryCellInfoEventArgs.gridCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeaderQueryCellInfoEventArgs.gridCell")]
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

    /// <summary>What EJ2 passes or holds as RowDragEventArgs.originalEvent.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDragEventArgs.originalEvent")]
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

    /// <summary>What EJ2 passes or holds as RowSelectEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowSelectEventArgs.foreignKeyData")]
    public sealed class RowSelectEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as RowSelectingEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowSelectingEventArgs.foreignKeyData")]
    public sealed class RowSelectingEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>Interface for a class SortDescriptor.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SortDescriptorModel")]
    public sealed class SortDescriptorModel : JsObject
    {
        /// <summary>Defines the direction of sort column.</summary>
        public Property<FusionGridSortDirection> Direction => Property<FusionGridSortDirection>(optional: true);

        /// <summary>Defines the field name of sort column.</summary>
        public Property<string> Field => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionGridItemAlign> Align => Property<FusionGridItemAlign>(optional: true);

        /// <summary>Event triggers when click the toolbar item.</summary>
        public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionGridOverflowOption> Overflow => Property<FusionGridOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionGridDisplayMode> ShowTextOn => Property<FusionGridDisplayMode>(optional: true);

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
        public Property<FusionGridItemType> Type => Property<FusionGridItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>The Toolbar control contains a group of commands that are aligned horizontally.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Toolbar")]
    public sealed class NavigationsToolbar : JsObject
    {
        /// <summary>When this property is set to true, it allows the keyboard interaction in toolbar.</summary>
        public Property<bool> AllowKeyboard => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle> selector) => Method([(Arg<HTEle>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>The event will be fired on clicking the Toolbar elements.</summary>
        public Event<ClickEventArgs> Clicked => Event<ClickEventArgs>();

        /// <summary>The event will be fired when the control is rendered.</summary>
        public Event<EventObject> Created => Event<EventObject>();

        /// <summary>Sets the CSS classes to root element of the Tab that helps to customize component styles.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Removes the control from the DOM and also removes all its related events.</summary>
        public void Destroy() => Method();

        /// <summary>The event will be fired when the control gets destroyed.</summary>
        public Event<EventObject> Destroyed => Event<EventObject>();

        /// <summary>Specifies the value to disable/enable the Toolbar component.</summary>
        public void Disable(Arg<bool> value) => Method([value]);

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Enable or disable the popup collision.</summary>
        public Property<bool> EnableCollision => Property<bool>();

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(TypedSource<HTEle> items, Arg<bool> isEnable) => Method([(Arg<HTEle>)items, isEnable]);

        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(Arg<double> items, Arg<bool> isEnable) => Method([items, isEnable]);

        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(TypedSource<HTEle> items) => Method([(Arg<HTEle>)items]);

        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(Arg<double> items) => Method([items]);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>Specifies the height of the Toolbar in pixels/number/percentage.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the Toolbar in pixels/number/percentage.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(TypedSource<ElementObject> index, Arg<bool> value) => Method([(Arg<ElementObject>)index, value]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(TypedSource<HTEle> index, Arg<bool> value) => Method([(Arg<HTEle>)index, value]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(Arg<int> index, Arg<bool> value) => Method([index, value]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(TypedSource<ElementObject> index) => Method([(Arg<ElementObject>)index]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(TypedSource<HTEle> index) => Method([(Arg<HTEle>)index]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>An array of items that is used to configure Toolbar commands.</summary>
        public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Specifies the Toolbar display mode when Toolbar content exceeds the viewing area.</summary>
        public Property<FusionGridOverflowMode> OverflowMode => Property<FusionGridOverflowMode>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Refresh the whole Toolbar component without re-rendering.</summary>
        public void RefreshOverflow() => Method();

        /// <summary>Removes the items from the Toolbar.</summary>
        public void RemoveItems(TypedSource<ElementObject> args) => Method([(Arg<ElementObject>)args]);

        /// <summary>Removes the items from the Toolbar.</summary>
        public void RemoveItems(TypedSource<HTEle> args) => Method([(Arg<HTEle>)args]);

        /// <summary>Removes the items from the Toolbar.</summary>
        public void RemoveItems(Arg<double> args) => Method([args]);

        /// <summary>Specifies the scrolling distance in scroller.</summary>
        public Property<double?> ScrollStep => Property<double?>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind<TRow>(Arg<TRow> newChanges) => Method([newChanges]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Specifies the width of the Toolbar in pixels/numbers/percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the width of the Toolbar in pixels/numbers/percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.customFilterOperators.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.customFilterOperators")]
    public sealed class ActionBeginEventArgsFilterModelCustomFilterOperators : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.dialogObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.dialogObj")]
    public sealed class ActionBeginEventArgsFilterModelDialogObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.eventHandlers.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.eventHandlers")]
    public sealed class ActionBeginEventArgsFilterModelEventHandlers : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.existingPredicate.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.existingPredicate")]
    public sealed class ActionBeginEventArgsFilterModelExistingPredicate : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.foreignKeyQuery.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.foreignKeyQuery")]
    public sealed class ActionBeginEventArgsFilterModelForeignKeyQuery : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.localeObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.localeObj")]
    public sealed class ActionBeginEventArgsFilterModelLocaleObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.options.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.options")]
    public sealed class ActionBeginEventArgsFilterModelOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.parent.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.parent")]
    public sealed class ActionBeginEventArgsFilterModelParent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.searchInputArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.searchInputArgs")]
    public sealed class ActionBeginEventArgsFilterModelSearchInputArgs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.valueFormatter.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.valueFormatter")]
    public sealed class ActionBeginEventArgsFilterModelValueFormatter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionBegin.filterModel.values.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionBegin.filterModel.values")]
    public sealed class ActionBeginEventArgsFilterModelValues : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.customFilterOperators.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.customFilterOperators")]
    public sealed class ActionCompleteEventArgsFilterModelCustomFilterOperators : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.dialogObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.dialogObj")]
    public sealed class ActionCompleteEventArgsFilterModelDialogObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.eventHandlers.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.eventHandlers")]
    public sealed class ActionCompleteEventArgsFilterModelEventHandlers : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.existingPredicate.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.existingPredicate")]
    public sealed class ActionCompleteEventArgsFilterModelExistingPredicate : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.foreignKeyQuery.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.foreignKeyQuery")]
    public sealed class ActionCompleteEventArgsFilterModelForeignKeyQuery : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.localeObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.localeObj")]
    public sealed class ActionCompleteEventArgsFilterModelLocaleObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.options.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.options")]
    public sealed class ActionCompleteEventArgsFilterModelOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.parent.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.parent")]
    public sealed class ActionCompleteEventArgsFilterModelParent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.result.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.result")]
    public sealed class ActionCompleteEventArgsFilterModelResult : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.searchInputArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.searchInputArgs")]
    public sealed class ActionCompleteEventArgsFilterModelSearchInputArgs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.valueFormatter.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.valueFormatter")]
    public sealed class ActionCompleteEventArgsFilterModelValueFormatter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.actionComplete.filterModel.values.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.actionComplete.filterModel.values")]
    public sealed class ActionCompleteEventArgsFilterModelValues : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.bulkChanges.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.bulkChanges")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceBulkChanges : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.changedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.changedProperties")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.childChangedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.childChangedProperties")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceChildChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.l10n.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.l10n")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceL10n : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.localObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.localObserver")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceLocalObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.modelObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.modelObserver")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceModelObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.moduleLoader.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.moduleLoader")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceModuleLoader : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.oldProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.oldProperties")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceOldProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.popupObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.popupObj")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstancePopupObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.properties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.properties")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.randomId.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.randomId")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceRandomId : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.dialogInstance.tooltipInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs.dialogInstance.tooltipInstance")]
    public sealed class BeforeCustomFilterOpenEventArgsDialogInstanceTooltipInstance : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.aggregateModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.aggregateModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectAggregateModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.ariaService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.ariaService")]
    public sealed class BeforeExcelExportEventArgsGridObjectAriaService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.bulkChanges.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.bulkChanges")]
    public sealed class BeforeExcelExportEventArgsGridObjectBulkChanges : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.changedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.changedProperties")]
    public sealed class BeforeExcelExportEventArgsGridObjectChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.childChangedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.childChangedProperties")]
    public sealed class BeforeExcelExportEventArgsGridObjectChildChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.clipboardModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.clipboardModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectClipboardModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.contentModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.contentModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectContentModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.contentRowIndexes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.contentRowIndexes")]
    public sealed class BeforeExcelExportEventArgsGridObjectContentRowIndexes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.defaultChartLocale.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.defaultChartLocale")]
    public sealed class BeforeExcelExportEventArgsGridObjectDefaultChartLocale : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.defaultLocale.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.defaultLocale")]
    public sealed class BeforeExcelExportEventArgsGridObjectDefaultLocale : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.detailRowModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.detailRowModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectDetailRowModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.editModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.editModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectEditModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.excelExportModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.excelExportModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectExcelExportModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.expandedRows.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.expandedRows")]
    public sealed class BeforeExcelExportEventArgsGridObjectExpandedRows : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.filterModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.filterModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectFilterModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.filterOperators.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.filterOperators")]
    public sealed class BeforeExcelExportEventArgsGridObjectFilterOperators : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.focusModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.focusModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectFocusModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.getShowHideService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.getShowHideService")]
    public sealed class BeforeExcelExportEventArgsGridObjectGetShowHideService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.groupModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.groupModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectGroupModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.headerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.headerModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectHeaderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.keyConfigs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.keyConfigs")]
    public sealed class BeforeExcelExportEventArgsGridObjectKeyConfigs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.keyboardModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.keyboardModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectKeyboardModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.localObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.localObserver")]
    public sealed class BeforeExcelExportEventArgsGridObjectLocalObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.localeObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.localeObj")]
    public sealed class BeforeExcelExportEventArgsGridObjectLocaleObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.loggerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.loggerModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectLoggerModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.media.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.media")]
    public sealed class BeforeExcelExportEventArgsGridObjectMedia : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.mediaBindInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.mediaBindInstance")]
    public sealed class BeforeExcelExportEventArgsGridObjectMediaBindInstance : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.mergeCells.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.mergeCells")]
    public sealed class BeforeExcelExportEventArgsGridObjectMergeCells : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.modelObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.modelObserver")]
    public sealed class BeforeExcelExportEventArgsGridObjectModelObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.moduleLoader.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.moduleLoader")]
    public sealed class BeforeExcelExportEventArgsGridObjectModuleLoader : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.oldProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.oldProperties")]
    public sealed class BeforeExcelExportEventArgsGridObjectOldProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.pagerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.pagerModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectPagerModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.pdfExportModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.pdfExportModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectPdfExportModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.pinnedRowIndexes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.pinnedRowIndexes")]
    public sealed class BeforeExcelExportEventArgsGridObjectPinnedRowIndexes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.pinnedTopRowKeys.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.pinnedTopRowKeys")]
    public sealed class BeforeExcelExportEventArgsGridObjectPinnedTopRowKeys : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.printModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.printModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectPrintModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.properties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.properties")]
    public sealed class BeforeExcelExportEventArgsGridObjectProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.randomId.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.randomId")]
    public sealed class BeforeExcelExportEventArgsGridObjectRandomId : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.renderModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.renderModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectRenderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.reorderModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.reorderModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectReorderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.resizeModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.resizeModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectResizeModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.scrollModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.scrollModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectScrollModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.searchModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.searchModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectSearchModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.selectionModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.selectionModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectSelectionModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.serviceLocator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.serviceLocator")]
    public sealed class BeforeExcelExportEventArgsGridObjectServiceLocator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.sortModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.sortModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectSortModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.toolTipObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.toolTipObj")]
    public sealed class BeforeExcelExportEventArgsGridObjectToolTipObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.toolbarModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.toolbarModule")]
    public sealed class BeforeExcelExportEventArgsGridObjectToolbarModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.vGroupOffsets.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.vGroupOffsets")]
    public sealed class BeforeExcelExportEventArgsGridObjectVGroupOffsets : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.valueFormatterService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.valueFormatterService")]
    public sealed class BeforeExcelExportEventArgsGridObjectValueFormatterService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforeExcelExport.gridObject.widthService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforeExcelExport.gridObject.widthService")]
    public sealed class BeforeExcelExportEventArgsGridObjectWidthService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.aggregateModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.aggregateModule")]
    public sealed class BeforePdfExportEventArgsGridObjectAggregateModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.ariaService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.ariaService")]
    public sealed class BeforePdfExportEventArgsGridObjectAriaService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.bulkChanges.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.bulkChanges")]
    public sealed class BeforePdfExportEventArgsGridObjectBulkChanges : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.changedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.changedProperties")]
    public sealed class BeforePdfExportEventArgsGridObjectChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.childChangedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.childChangedProperties")]
    public sealed class BeforePdfExportEventArgsGridObjectChildChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.clipboardModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.clipboardModule")]
    public sealed class BeforePdfExportEventArgsGridObjectClipboardModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.contentModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.contentModule")]
    public sealed class BeforePdfExportEventArgsGridObjectContentModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.contentRowIndexes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.contentRowIndexes")]
    public sealed class BeforePdfExportEventArgsGridObjectContentRowIndexes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.defaultChartLocale.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.defaultChartLocale")]
    public sealed class BeforePdfExportEventArgsGridObjectDefaultChartLocale : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.defaultLocale.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.defaultLocale")]
    public sealed class BeforePdfExportEventArgsGridObjectDefaultLocale : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.detailRowModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.detailRowModule")]
    public sealed class BeforePdfExportEventArgsGridObjectDetailRowModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.editModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.editModule")]
    public sealed class BeforePdfExportEventArgsGridObjectEditModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.excelExportModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.excelExportModule")]
    public sealed class BeforePdfExportEventArgsGridObjectExcelExportModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.expandedRows.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.expandedRows")]
    public sealed class BeforePdfExportEventArgsGridObjectExpandedRows : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.filterModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.filterModule")]
    public sealed class BeforePdfExportEventArgsGridObjectFilterModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.filterOperators.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.filterOperators")]
    public sealed class BeforePdfExportEventArgsGridObjectFilterOperators : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.focusModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.focusModule")]
    public sealed class BeforePdfExportEventArgsGridObjectFocusModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.getShowHideService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.getShowHideService")]
    public sealed class BeforePdfExportEventArgsGridObjectGetShowHideService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.groupModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.groupModule")]
    public sealed class BeforePdfExportEventArgsGridObjectGroupModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.headerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.headerModule")]
    public sealed class BeforePdfExportEventArgsGridObjectHeaderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.keyConfigs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.keyConfigs")]
    public sealed class BeforePdfExportEventArgsGridObjectKeyConfigs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.keyboardModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.keyboardModule")]
    public sealed class BeforePdfExportEventArgsGridObjectKeyboardModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.localObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.localObserver")]
    public sealed class BeforePdfExportEventArgsGridObjectLocalObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.localeObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.localeObj")]
    public sealed class BeforePdfExportEventArgsGridObjectLocaleObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.loggerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.loggerModule")]
    public sealed class BeforePdfExportEventArgsGridObjectLoggerModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.media.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.media")]
    public sealed class BeforePdfExportEventArgsGridObjectMedia : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.mediaBindInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.mediaBindInstance")]
    public sealed class BeforePdfExportEventArgsGridObjectMediaBindInstance : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.mergeCells.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.mergeCells")]
    public sealed class BeforePdfExportEventArgsGridObjectMergeCells : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.modelObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.modelObserver")]
    public sealed class BeforePdfExportEventArgsGridObjectModelObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.moduleLoader.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.moduleLoader")]
    public sealed class BeforePdfExportEventArgsGridObjectModuleLoader : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.oldProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.oldProperties")]
    public sealed class BeforePdfExportEventArgsGridObjectOldProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.pagerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.pagerModule")]
    public sealed class BeforePdfExportEventArgsGridObjectPagerModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.pdfExportModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.pdfExportModule")]
    public sealed class BeforePdfExportEventArgsGridObjectPdfExportModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.pinnedRowIndexes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.pinnedRowIndexes")]
    public sealed class BeforePdfExportEventArgsGridObjectPinnedRowIndexes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.pinnedTopRowKeys.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.pinnedTopRowKeys")]
    public sealed class BeforePdfExportEventArgsGridObjectPinnedTopRowKeys : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.printModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.printModule")]
    public sealed class BeforePdfExportEventArgsGridObjectPrintModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.properties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.properties")]
    public sealed class BeforePdfExportEventArgsGridObjectProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.randomId.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.randomId")]
    public sealed class BeforePdfExportEventArgsGridObjectRandomId : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.renderModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.renderModule")]
    public sealed class BeforePdfExportEventArgsGridObjectRenderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.reorderModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.reorderModule")]
    public sealed class BeforePdfExportEventArgsGridObjectReorderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.resizeModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.resizeModule")]
    public sealed class BeforePdfExportEventArgsGridObjectResizeModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.scrollModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.scrollModule")]
    public sealed class BeforePdfExportEventArgsGridObjectScrollModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.searchModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.searchModule")]
    public sealed class BeforePdfExportEventArgsGridObjectSearchModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.selectionModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.selectionModule")]
    public sealed class BeforePdfExportEventArgsGridObjectSelectionModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.serviceLocator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.serviceLocator")]
    public sealed class BeforePdfExportEventArgsGridObjectServiceLocator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.sortModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.sortModule")]
    public sealed class BeforePdfExportEventArgsGridObjectSortModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.toolTipObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.toolTipObj")]
    public sealed class BeforePdfExportEventArgsGridObjectToolTipObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.toolbarModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.toolbarModule")]
    public sealed class BeforePdfExportEventArgsGridObjectToolbarModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.vGroupOffsets.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.vGroupOffsets")]
    public sealed class BeforePdfExportEventArgsGridObjectVGroupOffsets : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.valueFormatterService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.valueFormatterService")]
    public sealed class BeforePdfExportEventArgsGridObjectValueFormatterService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Grid.beforePdfExport.gridObject.widthService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid.beforePdfExport.gridObject.widthService")]
    public sealed class BeforePdfExportEventArgsGridObjectWidthService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as MenuEventArgs.column.edit.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs.column.edit")]
    public sealed class MenuEventArgsColumnEdit : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as MenuEventArgs.column.filter.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs.column.filter")]
    public sealed class MenuEventArgsColumnFilter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as MenuEventArgs.column.parent.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs.column.parent")]
    public sealed class MenuEventArgsColumnParent : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as MenuEventArgs.column.templateOptions.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs.column.templateOptions")]
    public sealed class MenuEventArgsColumnTemplateOptions : JsObject
    {
    }

    /// <summary>The HTMLUListElement interface provides special properties (beyond those defined on the regular HTMLElement interface it also has available to it by inheritance) for manipulating unordered list ( ) elements.</summary>
    [Mirrors("lib.dom", "HTMLUListElement")]
    public sealed class HTMLUListElement : JsObject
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

    /// <summary>What EJ2 passes or holds as DataStateChangeEventArgs.action.filterModel.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataStateChangeEventArgs.action.filterModel")]
    public sealed class DataStateChangeEventArgsActionFilterModel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as DataStateChangeEventArgs.action.query.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataStateChangeEventArgs.action.query")]
    public sealed class DataStateChangeEventArgsActionQuery : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.cell.attributes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.cell.attributes")]
    public sealed class AggregateQueryCellInfoEventArgsCellAttributes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.cell.column.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.cell.column")]
    public sealed class AggregateQueryCellInfoEventArgsCellColumn : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.row.attributes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.row.attributes")]
    public sealed class AggregateQueryCellInfoEventArgsRowAttributes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.row.data.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.row.data")]
    public sealed class AggregateQueryCellInfoEventArgsRowData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.style.gridRow.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.style.gridRow")]
    public sealed class AggregateQueryCellInfoEventArgsStyleGridRow : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.style.style.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs.style.style")]
    public sealed class AggregateQueryCellInfoEventArgsStyleStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.aggregateModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.aggregateModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceAggregateModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.ariaService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.ariaService")]
    public sealed class ExcelExportCompleteArgsGridInstanceAriaService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.bulkChanges.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.bulkChanges")]
    public sealed class ExcelExportCompleteArgsGridInstanceBulkChanges : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.changedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.changedProperties")]
    public sealed class ExcelExportCompleteArgsGridInstanceChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.childChangedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.childChangedProperties")]
    public sealed class ExcelExportCompleteArgsGridInstanceChildChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.clipboardModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.clipboardModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceClipboardModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.contentModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.contentModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceContentModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.contentRowIndexes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.contentRowIndexes")]
    public sealed class ExcelExportCompleteArgsGridInstanceContentRowIndexes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.defaultChartLocale.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.defaultChartLocale")]
    public sealed class ExcelExportCompleteArgsGridInstanceDefaultChartLocale : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.defaultLocale.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.defaultLocale")]
    public sealed class ExcelExportCompleteArgsGridInstanceDefaultLocale : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.detailRowModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.detailRowModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceDetailRowModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.editModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.editModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceEditModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.excelExportModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.excelExportModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceExcelExportModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.filterModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.filterModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceFilterModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.filterOperators.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.filterOperators")]
    public sealed class ExcelExportCompleteArgsGridInstanceFilterOperators : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.focusModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.focusModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceFocusModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.getShowHideService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.getShowHideService")]
    public sealed class ExcelExportCompleteArgsGridInstanceGetShowHideService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.groupModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.groupModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceGroupModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.headerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.headerModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceHeaderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.keyConfigs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.keyConfigs")]
    public sealed class ExcelExportCompleteArgsGridInstanceKeyConfigs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.keyboardModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.keyboardModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceKeyboardModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.localObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.localObserver")]
    public sealed class ExcelExportCompleteArgsGridInstanceLocalObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.localeObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.localeObj")]
    public sealed class ExcelExportCompleteArgsGridInstanceLocaleObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.loggerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.loggerModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceLoggerModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.media.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.media")]
    public sealed class ExcelExportCompleteArgsGridInstanceMedia : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.mediaBindInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.mediaBindInstance")]
    public sealed class ExcelExportCompleteArgsGridInstanceMediaBindInstance : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.mergeCells.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.mergeCells")]
    public sealed class ExcelExportCompleteArgsGridInstanceMergeCells : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.modelObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.modelObserver")]
    public sealed class ExcelExportCompleteArgsGridInstanceModelObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.moduleLoader.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.moduleLoader")]
    public sealed class ExcelExportCompleteArgsGridInstanceModuleLoader : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.oldProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.oldProperties")]
    public sealed class ExcelExportCompleteArgsGridInstanceOldProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.pagerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.pagerModule")]
    public sealed class ExcelExportCompleteArgsGridInstancePagerModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.pdfExportModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.pdfExportModule")]
    public sealed class ExcelExportCompleteArgsGridInstancePdfExportModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.pinnedRowIndexes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.pinnedRowIndexes")]
    public sealed class ExcelExportCompleteArgsGridInstancePinnedRowIndexes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.pinnedTopRowKeys.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.pinnedTopRowKeys")]
    public sealed class ExcelExportCompleteArgsGridInstancePinnedTopRowKeys : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.printModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.printModule")]
    public sealed class ExcelExportCompleteArgsGridInstancePrintModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.properties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.properties")]
    public sealed class ExcelExportCompleteArgsGridInstanceProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.randomId.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.randomId")]
    public sealed class ExcelExportCompleteArgsGridInstanceRandomId : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.renderModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.renderModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceRenderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.reorderModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.reorderModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceReorderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.resizeModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.resizeModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceResizeModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.scrollModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.scrollModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceScrollModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.searchModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.searchModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceSearchModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.selectionModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.selectionModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceSelectionModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.serviceLocator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.serviceLocator")]
    public sealed class ExcelExportCompleteArgsGridInstanceServiceLocator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.sortModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.sortModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceSortModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.toolTipObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.toolTipObj")]
    public sealed class ExcelExportCompleteArgsGridInstanceToolTipObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.toolbarModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.toolbarModule")]
    public sealed class ExcelExportCompleteArgsGridInstanceToolbarModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.vGroupOffsets.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.vGroupOffsets")]
    public sealed class ExcelExportCompleteArgsGridInstanceVGroupOffsets : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.valueFormatterService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.valueFormatterService")]
    public sealed class ExcelExportCompleteArgsGridInstanceValueFormatterService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.gridInstance.widthService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs.gridInstance.widthService")]
    public sealed class ExcelExportCompleteArgsGridInstanceWidthService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelHeaderQueryCellInfoEventArgs.gridCell.column.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelHeaderQueryCellInfoEventArgs.gridCell.column")]
    public sealed class ExcelHeaderQueryCellInfoEventArgsGridCellColumn : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExportDetailTemplateEventArgs.row.gridCells.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailTemplateEventArgs.row.gridCells")]
    public sealed class ExportDetailTemplateEventArgsRowGridCells : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExportDetailTemplateEventArgs.row.grouping.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailTemplateEventArgs.row.grouping")]
    public sealed class ExportDetailTemplateEventArgsRowGrouping : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExportDetailTemplateEventArgs.row.pdfGrid.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailTemplateEventArgs.row.pdfGrid")]
    public sealed class ExportDetailTemplateEventArgsRowPdfGrid : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExportDetailTemplateEventArgs.row.rowStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailTemplateEventArgs.row.rowStyle")]
    public sealed class ExportDetailTemplateEventArgsRowRowStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExportGroupCaptionEventArgs.data.aggregates.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportGroupCaptionEventArgs.data.aggregates")]
    public sealed class ExportGroupCaptionEventArgsDataAggregates : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.aggregateModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.aggregateModule")]
    public sealed class PdfExportCompleteArgsGridInstanceAggregateModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.ariaService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.ariaService")]
    public sealed class PdfExportCompleteArgsGridInstanceAriaService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.bulkChanges.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.bulkChanges")]
    public sealed class PdfExportCompleteArgsGridInstanceBulkChanges : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.changedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.changedProperties")]
    public sealed class PdfExportCompleteArgsGridInstanceChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.childChangedProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.childChangedProperties")]
    public sealed class PdfExportCompleteArgsGridInstanceChildChangedProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.clipboardModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.clipboardModule")]
    public sealed class PdfExportCompleteArgsGridInstanceClipboardModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.contentModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.contentModule")]
    public sealed class PdfExportCompleteArgsGridInstanceContentModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.contentRowIndexes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.contentRowIndexes")]
    public sealed class PdfExportCompleteArgsGridInstanceContentRowIndexes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.defaultChartLocale.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.defaultChartLocale")]
    public sealed class PdfExportCompleteArgsGridInstanceDefaultChartLocale : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.defaultLocale.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.defaultLocale")]
    public sealed class PdfExportCompleteArgsGridInstanceDefaultLocale : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.detailRowModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.detailRowModule")]
    public sealed class PdfExportCompleteArgsGridInstanceDetailRowModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.editModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.editModule")]
    public sealed class PdfExportCompleteArgsGridInstanceEditModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.excelExportModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.excelExportModule")]
    public sealed class PdfExportCompleteArgsGridInstanceExcelExportModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.filterModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.filterModule")]
    public sealed class PdfExportCompleteArgsGridInstanceFilterModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.filterOperators.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.filterOperators")]
    public sealed class PdfExportCompleteArgsGridInstanceFilterOperators : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.focusModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.focusModule")]
    public sealed class PdfExportCompleteArgsGridInstanceFocusModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.getShowHideService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.getShowHideService")]
    public sealed class PdfExportCompleteArgsGridInstanceGetShowHideService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.groupModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.groupModule")]
    public sealed class PdfExportCompleteArgsGridInstanceGroupModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.headerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.headerModule")]
    public sealed class PdfExportCompleteArgsGridInstanceHeaderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.keyConfigs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.keyConfigs")]
    public sealed class PdfExportCompleteArgsGridInstanceKeyConfigs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.keyboardModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.keyboardModule")]
    public sealed class PdfExportCompleteArgsGridInstanceKeyboardModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.localObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.localObserver")]
    public sealed class PdfExportCompleteArgsGridInstanceLocalObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.localeObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.localeObj")]
    public sealed class PdfExportCompleteArgsGridInstanceLocaleObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.loggerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.loggerModule")]
    public sealed class PdfExportCompleteArgsGridInstanceLoggerModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.media.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.media")]
    public sealed class PdfExportCompleteArgsGridInstanceMedia : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.mediaBindInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.mediaBindInstance")]
    public sealed class PdfExportCompleteArgsGridInstanceMediaBindInstance : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.mergeCells.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.mergeCells")]
    public sealed class PdfExportCompleteArgsGridInstanceMergeCells : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.modelObserver.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.modelObserver")]
    public sealed class PdfExportCompleteArgsGridInstanceModelObserver : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.moduleLoader.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.moduleLoader")]
    public sealed class PdfExportCompleteArgsGridInstanceModuleLoader : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.oldProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.oldProperties")]
    public sealed class PdfExportCompleteArgsGridInstanceOldProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.pagerModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.pagerModule")]
    public sealed class PdfExportCompleteArgsGridInstancePagerModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.pdfExportModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.pdfExportModule")]
    public sealed class PdfExportCompleteArgsGridInstancePdfExportModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.pinnedRowIndexes.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.pinnedRowIndexes")]
    public sealed class PdfExportCompleteArgsGridInstancePinnedRowIndexes : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.pinnedTopRowKeys.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.pinnedTopRowKeys")]
    public sealed class PdfExportCompleteArgsGridInstancePinnedTopRowKeys : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.printModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.printModule")]
    public sealed class PdfExportCompleteArgsGridInstancePrintModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.properties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.properties")]
    public sealed class PdfExportCompleteArgsGridInstanceProperties : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.randomId.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.randomId")]
    public sealed class PdfExportCompleteArgsGridInstanceRandomId : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.renderModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.renderModule")]
    public sealed class PdfExportCompleteArgsGridInstanceRenderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.reorderModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.reorderModule")]
    public sealed class PdfExportCompleteArgsGridInstanceReorderModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.resizeModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.resizeModule")]
    public sealed class PdfExportCompleteArgsGridInstanceResizeModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.scrollModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.scrollModule")]
    public sealed class PdfExportCompleteArgsGridInstanceScrollModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.searchModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.searchModule")]
    public sealed class PdfExportCompleteArgsGridInstanceSearchModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.selectionModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.selectionModule")]
    public sealed class PdfExportCompleteArgsGridInstanceSelectionModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.serviceLocator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.serviceLocator")]
    public sealed class PdfExportCompleteArgsGridInstanceServiceLocator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.sortModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.sortModule")]
    public sealed class PdfExportCompleteArgsGridInstanceSortModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.toolTipObj.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.toolTipObj")]
    public sealed class PdfExportCompleteArgsGridInstanceToolTipObj : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.toolbarModule.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.toolbarModule")]
    public sealed class PdfExportCompleteArgsGridInstanceToolbarModule : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.vGroupOffsets.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.vGroupOffsets")]
    public sealed class PdfExportCompleteArgsGridInstanceVGroupOffsets : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.valueFormatterService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.valueFormatterService")]
    public sealed class PdfExportCompleteArgsGridInstanceValueFormatterService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfExportCompleteArgs.gridInstance.widthService.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfExportCompleteArgs.gridInstance.widthService")]
    public sealed class PdfExportCompleteArgsGridInstanceWidthService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfHeaderQueryCellInfoEventArgs.cell.cellStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeaderQueryCellInfoEventArgs.cell.cellStyle")]
    public sealed class PdfHeaderQueryCellInfoEventArgsCellCellStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfHeaderQueryCellInfoEventArgs.cell.gridRow.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeaderQueryCellInfoEventArgs.cell.gridRow")]
    public sealed class PdfHeaderQueryCellInfoEventArgsCellGridRow : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfHeaderQueryCellInfoEventArgs.gridCell.column.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeaderQueryCellInfoEventArgs.gridCell.column")]
    public sealed class PdfHeaderQueryCellInfoEventArgsGridCellColumn : JsObject
    {
    }
}

/// <summary>A value EJ2 takes or answers as BatchChanges, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "BatchChanges")]
public sealed class FusionGridBatchChanges<TRow>
{
    /// <summary>EJ2's addedRecords.</summary>
    [JsonPropertyName("addedRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? AddedRecords { get; init; }

    /// <summary>EJ2's changedRecords.</summary>
    [JsonPropertyName("changedRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? ChangedRecords { get; init; }

    /// <summary>EJ2's deletedRecords.</summary>
    [JsonPropertyName("deletedRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DeletedRecords { get; init; }
}

/// <summary>Define options for custom command buttons.</summary>
[Mirrors("@syncfusion/ej2-grids", "CommandModel")]
public sealed class FusionGridCommandModel
{
    /// <summary>Define the command Button tooltip.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Define the command Button type.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridCommandButtonType? Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as DataResult, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "DataResult")]
public sealed class FusionGridDataResult<TRow>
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
public sealed class FusionGridDateFormatOptions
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

/// <summary>A value EJ2 takes or answers as DialogDimension, built in C#.</summary>
[Mirrors("@syncfusion/ej2-popups", "DialogDimension")]
public sealed class FusionGridDialogDimension
{
    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelExportProperties, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "ExcelExportProperties")]
public sealed class FusionGridExcelExportProperties<TRow>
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
    public FusionGridExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the footer content for exported document.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridExcelFooter? Footer { get; init; }

    /// <summary>Defines the header content for exported document.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridExcelHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported excel.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the excel document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridMultipleExport? MultipleExport { get; init; }

    /// <summary>Defines the delimiter for CSV file export.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Separator { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridExcelTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelFooter")]
public sealed class FusionGridExcelFooter
{
    /// <summary>Defines the number of rows between the grid data and footer.</summary>
    [JsonPropertyName("footerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FooterRows { get; init; }

    /// <summary>Defines the rows in footer content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGridExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelHeader, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelHeader")]
public sealed class FusionGridExcelHeader
{
    /// <summary>Defines the number of rows between the header and grid data.</summary>
    [JsonPropertyName("headerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HeaderRows { get; init; }

    /// <summary>Defines the rows in header content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGridExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelRow, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelRow")]
public sealed class FusionGridExcelRow
{
    /// <summary>Defines the index for cells.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelStyle")]
public sealed class FusionGridExcelStyle
{
    /// <summary>Defines the background color for cell style.</summary>
    [JsonPropertyName("backColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackColor { get; init; }

    /// <summary>Defines the bold style for fonts.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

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
    public FusionGridExcelHAlign? HAlign { get; init; }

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
    public FusionGridExcelVAlign? VAlign { get; init; }

    /// <summary>Defines the wrapText for cell style.</summary>
    [JsonPropertyName("wrapText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WrapText { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelTheme, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelTheme")]
public sealed class FusionGridExcelTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridExcelStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridExcelStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridExcelStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as FilterUI, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "FilterUI")]
public sealed class FusionGridFilterUI
{
    /// <summary>Defines the field.</summary>
    [JsonPropertyName("field")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { get; init; }

    /// <summary>Defines the first operator for excel filter.</summary>
    [JsonPropertyName("firstOperator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FirstOperator { get; init; }

    /// <summary>Defines the Operator.</summary>
    [JsonPropertyName("operator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Operator { get; init; }

    /// <summary>Defines the second Operator for excel filter.</summary>
    [JsonPropertyName("secondOperator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SecondOperator { get; init; }
}

/// <summary>A value EJ2 takes or answers as IIndex, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "IIndex")]
public sealed class FusionGridIndex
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
public sealed class FusionGridMenuItemModel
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
public sealed class FusionGridMultipleExport
{
    /// <summary>Defines the number of blank rows between the multiple grid data.</summary>
    [JsonPropertyName("blankRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankRows { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridMultipleExportType? Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as MultiplePdfExport, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "MultiplePdfExport")]
public sealed class FusionGridMultiplePdfExport
{
    /// <summary>Defines the blank space between the multiple grid data.</summary>
    [JsonPropertyName("blankSpace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankSpace { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridMultiplePdfExportType? Type { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionGridNumberFormatOptions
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

/// <summary>A value EJ2 takes or answers as PdfExportProperties, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "PdfExportProperties")]
public sealed class FusionGridPdfExportProperties<TRow>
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
    public FusionGridExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the Pdf footer.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPdfFooter? Footer { get; init; }

    /// <summary>Defines the Pdf header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPdfHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported Pdf.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the pdf document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridMultiplePdfExport? MultipleExport { get; init; }

    /// <summary>Defines the Pdf orientation.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPageOrientation? PageOrientation { get; init; }

    /// <summary>Defines the Pdf page size.</summary>
    [JsonPropertyName("pageSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPdfPageSize? PageSize { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPdfTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfFooter")]
public sealed class FusionGridPdfFooter
{
    /// <summary>Defines the footer contents.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGridPdfHeaderFooterContent>? Contents { get; init; }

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
public sealed class FusionGridPdfHeader
{
    /// <summary>Defines the header contents.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGridPdfHeaderFooterContent>? Contents { get; init; }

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
public sealed class FusionGridPdfHeaderFooterContent
{
    /// <summary>Defines the format for customizing page number.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Defines the page number type.</summary>
    [JsonPropertyName("pageNumberType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPdfPageNumberType? PageNumberType { get; init; }

    /// <summary>Defines the base64 string for image content type.</summary>
    [JsonPropertyName("src")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Src { get; init; }

    /// <summary>Defines the content type.</summary>
    [JsonPropertyName("type")]
    public required FusionGridContentType Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfTheme, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfTheme")]
public sealed class FusionGridPdfTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPdfThemeStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPdfThemeStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGridPdfThemeStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfThemeStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfThemeStyle")]
public sealed class FusionGridPdfThemeStyle
{
    /// <summary>Defines the bold of theme style.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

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
public sealed class FusionGridRowInfo<TRow>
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
public sealed class FusionGridSelectedCell
{
    /// <summary>EJ2's cellIndexes.</summary>
    [JsonPropertyName("cellIndexes")]
    public required IReadOnlyList<int> CellIndexes { get; init; }

    /// <summary>EJ2's rowIndex.</summary>
    [JsonPropertyName("rowIndex")]
    public required int RowIndex { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridAction>))]
public enum FusionGridAction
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridAdaptiveMode>))]
public enum FusionGridAdaptiveMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Desktop.</summary>
    [JsonStringEnumMemberName("Desktop")]
    Desktop,

    /// <summary>EJ2's Mobile.</summary>
    [JsonStringEnumMemberName("Mobile")]
    Mobile,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridAggregateTemplateType>))]
public enum FusionGridAggregateTemplateType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridBlobSaveType>))]
public enum FusionGridBlobSaveType
{
    /// <summary>EJ2's application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.</summary>
    [JsonStringEnumMemberName("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet,

    /// <summary>EJ2's text/csv.</summary>
    [JsonStringEnumMemberName("text/csv")]
    TextCsv,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridCellSelectionMode>))]
public enum FusionGridCellSelectionMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridChartType>))]
public enum FusionGridChartType
{
    /// <summary>EJ2's Area.</summary>
    [JsonStringEnumMemberName("Area")]
    Area,

    /// <summary>EJ2's Bar.</summary>
    [JsonStringEnumMemberName("Bar")]
    Bar,

    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's Pie.</summary>
    [JsonStringEnumMemberName("Pie")]
    Pie,

    /// <summary>EJ2's Scatter.</summary>
    [JsonStringEnumMemberName("Scatter")]
    Scatter,

    /// <summary>EJ2's StackingArea.</summary>
    [JsonStringEnumMemberName("StackingArea")]
    StackingArea,

    /// <summary>EJ2's StackingArea100.</summary>
    [JsonStringEnumMemberName("StackingArea100")]
    StackingArea100,

    /// <summary>EJ2's StackingBar.</summary>
    [JsonStringEnumMemberName("StackingBar")]
    StackingBar,

    /// <summary>EJ2's StackingBar100.</summary>
    [JsonStringEnumMemberName("StackingBar100")]
    StackingBar100,

    /// <summary>EJ2's StackingColumn.</summary>
    [JsonStringEnumMemberName("StackingColumn")]
    StackingColumn,

    /// <summary>EJ2's StackingColumn100.</summary>
    [JsonStringEnumMemberName("StackingColumn100")]
    StackingColumn100,

    /// <summary>EJ2's StackingLine.</summary>
    [JsonStringEnumMemberName("StackingLine")]
    StackingLine,

    /// <summary>EJ2's StackingLine100.</summary>
    [JsonStringEnumMemberName("StackingLine100")]
    StackingLine100,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridCheckState>))]
public enum FusionGridCheckState
{
    /// <summary>EJ2's Check.</summary>
    [JsonStringEnumMemberName("Check")]
    Check,

    /// <summary>EJ2's Intermediate.</summary>
    [JsonStringEnumMemberName("Intermediate")]
    Intermediate,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Uncheck.</summary>
    [JsonStringEnumMemberName("Uncheck")]
    Uncheck,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridCheckboxSelectionType>))]
public enum FusionGridCheckboxSelectionType
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's ResetOnRowClick.</summary>
    [JsonStringEnumMemberName("ResetOnRowClick")]
    ResetOnRowClick,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridClipMode>))]
public enum FusionGridClipMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridColumnQueryModeType>))]
public enum FusionGridColumnQueryModeType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridCommandButtonType>))]
public enum FusionGridCommandButtonType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridContentType>))]
public enum FusionGridContentType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridDisplayMode>))]
public enum FusionGridDisplayMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridEditMode>))]
public enum FusionGridEditMode
{
    /// <summary>EJ2's Batch.</summary>
    [JsonStringEnumMemberName("Batch")]
    Batch,

    /// <summary>EJ2's Dialog.</summary>
    [JsonStringEnumMemberName("Dialog")]
    Dialog,

    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridExcelHAlign>))]
public enum FusionGridExcelHAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridExcelVAlign>))]
public enum FusionGridExcelVAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridExportType>))]
public enum FusionGridExportType
{
    /// <summary>EJ2's AllPages.</summary>
    [JsonStringEnumMemberName("AllPages")]
    AllPages,

    /// <summary>EJ2's CurrentPage.</summary>
    [JsonStringEnumMemberName("CurrentPage")]
    CurrentPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridFilterBarMode>))]
public enum FusionGridFilterBarMode
{
    /// <summary>EJ2's Immediate.</summary>
    [JsonStringEnumMemberName("Immediate")]
    Immediate,

    /// <summary>EJ2's OnEnter.</summary>
    [JsonStringEnumMemberName("OnEnter")]
    OnEnter,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridFilterOperator>))]
public enum FusionGridFilterOperator
{
    /// <summary>EJ2's equal.</summary>
    [JsonStringEnumMemberName("equal")]
    Equal,

    /// <summary>EJ2's notequal.</summary>
    [JsonStringEnumMemberName("notequal")]
    NotEqual,

    /// <summary>EJ2's lessthan.</summary>
    [JsonStringEnumMemberName("lessthan")]
    LessThan,

    /// <summary>EJ2's greaterthan.</summary>
    [JsonStringEnumMemberName("greaterthan")]
    GreaterThan,

    /// <summary>EJ2's lessthanorequal.</summary>
    [JsonStringEnumMemberName("lessthanorequal")]
    LessThanOrEqual,

    /// <summary>EJ2's greaterthanorequal.</summary>
    [JsonStringEnumMemberName("greaterthanorequal")]
    GreaterThanOrEqual,

    /// <summary>EJ2's contains.</summary>
    [JsonStringEnumMemberName("contains")]
    Contains,

    /// <summary>EJ2's doesnotcontain.</summary>
    [JsonStringEnumMemberName("doesnotcontain")]
    DoesNotContain,

    /// <summary>EJ2's startswith.</summary>
    [JsonStringEnumMemberName("startswith")]
    StartsWith,

    /// <summary>EJ2's doesnotstartwith.</summary>
    [JsonStringEnumMemberName("doesnotstartwith")]
    DoesNotStartWith,

    /// <summary>EJ2's endswith.</summary>
    [JsonStringEnumMemberName("endswith")]
    EndsWith,

    /// <summary>EJ2's doesnotendwith.</summary>
    [JsonStringEnumMemberName("doesnotendwith")]
    DoesNotEndWith,

    /// <summary>EJ2's like.</summary>
    [JsonStringEnumMemberName("like")]
    Like,

    /// <summary>EJ2's wildcard.</summary>
    [JsonStringEnumMemberName("wildcard")]
    Wildcard,

    /// <summary>EJ2's isnull.</summary>
    [JsonStringEnumMemberName("isnull")]
    IsNull,

    /// <summary>EJ2's isnotnull.</summary>
    [JsonStringEnumMemberName("isnotnull")]
    IsNotNull,

    /// <summary>EJ2's isempty.</summary>
    [JsonStringEnumMemberName("isempty")]
    IsEmpty,

    /// <summary>EJ2's isnotempty.</summary>
    [JsonStringEnumMemberName("isnotempty")]
    IsNotEmpty,

    /// <summary>EJ2's in.</summary>
    [JsonStringEnumMemberName("in")]
    In,

    /// <summary>EJ2's notin.</summary>
    [JsonStringEnumMemberName("notin")]
    NotIn,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridFilterType>))]
public enum FusionGridFilterType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridFreeze>))]
public enum FusionGridFreeze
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridGetFrozenMode>))]
public enum FusionGridGetFrozenMode
{
    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Left-Right.</summary>
    [JsonStringEnumMemberName("Left-Right")]
    LeftRight,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridGridLine>))]
public enum FusionGridGridLine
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridHierarchyGridPrintMode>))]
public enum FusionGridHierarchyGridPrintMode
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridIndicatorType>))]
public enum FusionGridIndicatorType
{
    /// <summary>EJ2's Shimmer.</summary>
    [JsonStringEnumMemberName("Shimmer")]
    Shimmer,

    /// <summary>EJ2's Spinner.</summary>
    [JsonStringEnumMemberName("Spinner")]
    Spinner,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridItemAlign>))]
public enum FusionGridItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridItemType>))]
public enum FusionGridItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridMenuOpenType>))]
public enum FusionGridMenuOpenType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridMultipleExportType>))]
public enum FusionGridMultipleExportType
{
    /// <summary>EJ2's AppendToSheet.</summary>
    [JsonStringEnumMemberName("AppendToSheet")]
    AppendToSheet,

    /// <summary>EJ2's NewSheet.</summary>
    [JsonStringEnumMemberName("NewSheet")]
    NewSheet,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridMultiplePdfExportType>))]
public enum FusionGridMultiplePdfExportType
{
    /// <summary>EJ2's AppendToPage.</summary>
    [JsonStringEnumMemberName("AppendToPage")]
    AppendToPage,

    /// <summary>EJ2's NewPage.</summary>
    [JsonStringEnumMemberName("NewPage")]
    NewPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridNewRowPosition>))]
public enum FusionGridNewRowPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridOverflowMode>))]
public enum FusionGridOverflowMode
{
    /// <summary>EJ2's Extended.</summary>
    [JsonStringEnumMemberName("Extended")]
    Extended,

    /// <summary>EJ2's MultiRow.</summary>
    [JsonStringEnumMemberName("MultiRow")]
    MultiRow,

    /// <summary>EJ2's Popup.</summary>
    [JsonStringEnumMemberName("Popup")]
    Popup,

    /// <summary>EJ2's Scrollable.</summary>
    [JsonStringEnumMemberName("Scrollable")]
    Scrollable,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridOverflowOption>))]
public enum FusionGridOverflowOption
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridPageOrientation>))]
public enum FusionGridPageOrientation
{
    /// <summary>EJ2's Landscape.</summary>
    [JsonStringEnumMemberName("Landscape")]
    Landscape,

    /// <summary>EJ2's Portrait.</summary>
    [JsonStringEnumMemberName("Portrait")]
    Portrait,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridPdfHAlign>))]
public enum FusionGridPdfHAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridPdfPageNumberType>))]
public enum FusionGridPdfPageNumberType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridPdfPageSize>))]
public enum FusionGridPdfPageSize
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridPdfVAlign>))]
public enum FusionGridPdfVAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridResizeMode>))]
public enum FusionGridResizeMode
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridRowRenderingDirection>))]
public enum FusionGridRowRenderingDirection
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridSelectionMode>))]
public enum FusionGridSelectionMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridSelectionType>))]
public enum FusionGridSelectionType
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridSortDirection>))]
public enum FusionGridSortDirection
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGridWrapMode>))]
public enum FusionGridWrapMode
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
