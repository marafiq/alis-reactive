using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A Gantt chart: EJ2's Gantt, tasks on a timeline a person schedules, moves, stretches and edits.
/// </summary>
[Mirrors("@syncfusion/ej2-gantt", "Gantt")]
public sealed class FusionGantt : FusionComponent
{
    /// <summary>Event triggered when a Gantt action (sorting, filtering, searching, etc.) begins.</summary>
    public Event<ActionBeginEventArgs> ActionBegin => Event<ActionBeginEventArgs>();

    /// <summary>Event triggered after a Gantt action (sorting, filtering, etc.) has completed.</summary>
    public Event<ActionCompleteEventArgs> ActionComplete => Event<ActionCompleteEventArgs>();

    /// <summary>Event triggered when a Gantt action fails during execution.</summary>
    public Event<FailureEventArgs> ActionFailure => Event<FailureEventArgs>();

    /// <summary>Defines the tabs and fields to be displayed in the add dialog.</summary>
    public LiveObjects<AddDialogFieldSettingsModel> AddDialogFields => LiveObjects<AddDialogFieldSettingsModel>();

    /// <summary>To add dependency for Task.</summary>
    public void AddPredecessor(Arg<double> id, Arg<string> predecessorString) => Method([id, predecessorString]);

    /// <summary>To add dependency for Task.</summary>
    public void AddPredecessor(Arg<string> id, Arg<string> predecessorString) => Method([id, predecessorString]);

    /// <summary>Method to add record.</summary>
    public void AddRecord(Arg<FusionGanttGanttData> data, Arg<FusionGanttRowPosition> rowPosition, Arg<int> rowIndex) => Method([data, rowPosition, rowIndex]);

    /// <summary>Method to add record.</summary>
    public void AddRecord<TRow>(Arg<TRow> data, Arg<FusionGanttRowPosition> rowPosition, Arg<int> rowIndex) => Method([data, rowPosition, rowIndex]);

    /// <summary>Method to add record.</summary>
    public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<FusionGanttRowPosition> rowPosition, Arg<int> rowIndex) => Method([data, rowPosition, rowIndex]);

    /// <summary>Method to add record.</summary>
    public void AddRecord(Arg<FusionGanttGanttData> data, Arg<FusionGanttRowPosition> rowPosition) => Method([data, rowPosition]);

    /// <summary>Method to add record.</summary>
    public void AddRecord<TRow>(Arg<TRow> data, Arg<FusionGanttRowPosition> rowPosition) => Method([data, rowPosition]);

    /// <summary>Method to add record.</summary>
    public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<FusionGanttRowPosition> rowPosition) => Method([data, rowPosition]);

    /// <summary>Method to add record.</summary>
    public void AddRecord(Arg<FusionGanttGanttData> data) => Method([data]);

    /// <summary>Method to add record.</summary>
    public void AddRecord<TRow>(Arg<TRow> data) => Method([data]);

    /// <summary>Method to add record.</summary>
    public void AddRecord<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

    /// <summary>Method to add record.</summary>
    public void AddRecord() => Method();

    /// <summary>Enables exporting the Gantt chart to Excel (.xlsx) and CSV formats.</summary>
    public Property<bool> AllowExcelExport => Property<bool>();

    /// <summary>Enables or disables filtering functionality in the Gantt chart.</summary>
    public Property<bool> AllowFiltering => Property<bool>();

    /// <summary>Enables or disables keyboard interactions in the Gantt chart.</summary>
    public Property<bool> AllowKeyboard => Property<bool>();

    /// <summary>Specifies whether dependency connections are supported for parent tasks.</summary>
    public Property<bool> AllowParentDependency => Property<bool>();

    /// <summary>If allowPdfExport set to true, then it will allow the user to export Gantt chart to PDF file.</summary>
    public Property<bool> AllowPdfExport => Property<bool>();

    /// <summary>If allowReordering is set to true, Gantt chart columns can be reordered.</summary>
    public Property<bool> AllowReordering => Property<bool>();

    /// <summary>Enables column resizing in the Gantt chart when allowResizing is set to true.</summary>
    public Property<bool> AllowResizing => Property<bool>();

    /// <summary>If allowRowDragAndDrop set to true, then it will allow the user to perform row drag and drop action in Gantt chart.</summary>
    public Property<bool> AllowRowDragAndDrop => Property<bool>();

    /// <summary>Specifies whether to enable row selection in the Gantt chart.</summary>
    public Property<bool> AllowSelection => Property<bool>();

    /// <summary>If allowSorting is set to true, it enables sorting of Gantt chart tasks when the column header is clicked.</summary>
    public Property<bool> AllowSorting => Property<bool>();

    /// <summary>Specifies whether taskbar drag and drop is enabled in the Gantt chart.</summary>
    public Property<bool> AllowTaskbarDragAndDrop => Property<bool>();

    /// <summary>Specifies whether taskbars can overlap in the Gantt chart.</summary>
    public Property<bool> AllowTaskbarOverlap => Property<bool>();

    /// <summary>Enables or disables the rendering of unscheduled tasks in the Gantt chart.</summary>
    public Property<bool> AllowUnscheduledTasks => Property<bool>();

    /// <summary>Specifies whether to auto calculate the start and end dates based on factors such as working time, holidays, weekends, and task dependencies.</summary>
    public Property<bool> AutoCalculateDateScheduling => Property<bool>();

    /// <summary>Adjusts the width of specified columns to fit their content, preventing wrapping or truncation.</summary>
    public void AutoFitColumns(Arg<Field> fieldNames) => Method([fieldNames]);

    /// <summary>Adjusts the width of specified columns to fit their content, preventing wrapping or truncation.</summary>
    public void AutoFitColumns() => Method();

    /// <summary>Specifies whether to automatically scroll the corresponding taskbar into view when a task is selected.</summary>
    public Property<bool> AutoFocusTasks => Property<bool>();

    /// <summary>Determines whether to automatically validate and update predecessor offsets in the IPredecessor collection and columns during initial load.</summary>
    public Property<bool> AutoUpdatePredecessorOffset => Property<bool>();

    /// <summary>Specifies the color of the baseline bar in the Gantt chart.</summary>
    public Property<string?> BaselineColor => Property<string?>();

    /// <summary>Event triggered before data is bound to the TreeGrid.</summary>
    public Event<BeforeDataBoundArgs> BeforeDataBound => Event<BeforeDataBoundArgs>();

    /// <summary>Event triggered before Gantt data is exported to Excel.</summary>
    public Event<BeforeExcelExportEventArgs> BeforeExcelExport => Event<BeforeExcelExportEventArgs>();

    /// <summary>Event triggered before Gantt data is exported to PDF.</summary>
    public Event<BeforePdfExportEventArgs> BeforePdfExport => Event<BeforePdfExportEventArgs>();

    /// <summary>Event triggered before a tooltip is rendered.</summary>
    public Event<BeforeTooltipRenderEventArgs> BeforeTooltipRender => Event<BeforeTooltipRenderEventArgs>();

    /// <summary>Defines the calendar configuration for the project, including working times, holidays, and task-specific calendars.</summary>
    public CalendarSettingsModel CalendarSettings => LiveObject<CalendarSettingsModel>();

    /// <summary>Cancels the current edit operation and reverts the changes made during editing.</summary>
    public void CancelEdit() => Method();

    /// <summary>Event triggered after a cell has been deselected.</summary>
    public Event<CellDeselectEventArgs> CellDeselected => Event<CellDeselectEventArgs>();

    /// <summary>Event triggered before a selected cell is deselected.</summary>
    public Event<CellDeselectEventArgs> CellDeselecting => Event<CellDeselectEventArgs>();

    /// <summary>Event triggered when a cell enters edit mode in the Gantt chart.</summary>
    public Event<CellEditArgs> CellEdit => Event<CellEditArgs>();

    /// <summary>Event triggered before a cell value is saved during editing.</summary>
    public Event<CellSaveArgs> CellSave => Event<CellSaveArgs>();

    /// <summary>Event triggered after a cell has been selected.</summary>
    public Event<CellSelectEventArgs> CellSelected => Event<CellSelectEventArgs>();

    /// <summary>Event triggered before a cell is selected.</summary>
    public Event<CellSelectingEventArgs> CellSelecting => Event<CellSelectingEventArgs>();

    /// <summary>To change the mode of a record.</summary>
    public void ChangeTaskMode<TRow>(Arg<TRow> data) => Method([data]);

    /// <summary>Clears the filtered columns in Gantt.</summary>
    public void ClearFiltering(Arg<IReadOnlyList<string>> fields) => Method([fields]);

    /// <summary>Clears the filtered columns in Gantt.</summary>
    public void ClearFiltering() => Method();

    /// <summary>Clears the stack collection for redo action.</summary>
    public void ClearRedoCollection() => Method();

    /// <summary>Deselects the current selected rows and cells.</summary>
    public void ClearSelection() => Method();

    /// <summary>Clears all the sorted columns of the Gantt.</summary>
    public void ClearSorting() => Method();

    /// <summary>Clears the stack collection for undo action.</summary>
    public void ClearUndoCollection() => Method();

    /// <summary>Method to collapse all the rows of Gantt.</summary>
    public void CollapseAll() => Method();

    /// <summary>Defines whether all root tasks should be rendered in a collapsed state.</summary>
    public Property<bool> CollapseAllParentTasks => Property<bool>();

    /// <summary>Collapse the record by id value.</summary>
    public void CollapseByID(Arg<double> id) => Method([id]);

    /// <summary>Collapse the record by id value.</summary>
    public void CollapseByID(Arg<string> id) => Method([id]);

    /// <summary>Collapse the record by index value.</summary>
    public void CollapseByIndex(Arg<int> index) => Method([index]);

    /// <summary>Event triggered after a row has been collapsed.</summary>
    public Event<ICollapsingEventArgs> Collapsed => Event<ICollapsingEventArgs>();

    /// <summary>Event triggered before a row is collapsed.</summary>
    public Event<ICollapsingEventArgs> Collapsing => Event<ICollapsingEventArgs>();

    /// <summary>Event triggered continuously while a column header is being dragged.</summary>
    public Event<ColumnDragEventArgs> ColumnDrag => Event<ColumnDragEventArgs>();

    /// <summary>Event triggered when column header drag starts.</summary>
    public Event<ColumnDragEventArgs> ColumnDragStart => Event<ColumnDragEventArgs>();

    /// <summary>Event triggered when a dragged column header is dropped.</summary>
    public Event<ColumnDragEventArgs> ColumnDrop => Event<ColumnDragEventArgs>();

    /// <summary>Mirrors EJ2's columnLoop.</summary>
    public Property<double> ColumnLoop => Property<double>();

    /// <summary>Event triggered when an item in the column menu is clicked.</summary>
    public Event<ColumnMenuClickEventArgs> ColumnMenuClick => Event<ColumnMenuClickEventArgs>();

    /// <summary>columnMenuItems defines both built-in and custom menu items for the Gantt chart column menu.</summary>
    public Property<IReadOnlyList<FusionGanttColumnMenuItems>?> ColumnMenuItems => Property<IReadOnlyList<FusionGanttColumnMenuItems>?>();

    /// <summary>columnMenuItems defines both built-in and custom menu items for the Gantt chart column menu.</summary>
    public WriteOnly<IReadOnlyList<FusionGanttColumnMenuItemModel>?> ColumnMenuItemsObjects => WriteOnly<IReadOnlyList<FusionGanttColumnMenuItemModel>?>(name: "columnMenuItems");

    /// <summary>Event triggered before the column menu is opened.</summary>
    public Event<ColumnMenuOpenEventArgs> ColumnMenuOpen => Event<ColumnMenuOpenEventArgs>();

    /// <summary>Specifies the background color of dependency (connector) lines in the Gantt chart.</summary>
    public Property<string?> ConnectorLineBackground => Property<string?>();

    /// <summary>Defines the width of the dependency lines in the Gantt chart.</summary>
    public Property<double> ConnectorLineWidth => Property<double>();

    /// <summary>Event triggered when an item in the context menu is clicked.</summary>
    public Event<ContextMenuClickEventArgs> ContextMenuClick => Event<ContextMenuClickEventArgs>();

    /// <summary>Defines the built-in and custom items that appear in the context menu of the Gantt chart.</summary>
    public Property<IReadOnlyList<FusionGanttContextMenuItems>?> ContextMenuItems => Property<IReadOnlyList<FusionGanttContextMenuItems>?>();

    /// <summary>Defines the built-in and custom items that appear in the context menu of the Gantt chart.</summary>
    public WriteOnly<IReadOnlyList<FusionGanttContextMenuItemModel>?> ContextMenuItemsObjects => WriteOnly<IReadOnlyList<FusionGanttContextMenuItemModel>?>(name: "contextMenuItems");

    /// <summary>The contextMenuModule is responsible for managing and invoking the context menu in the Gantt chart.</summary>
    public ContextMenu ContextMenuModule => LiveObject<ContextMenu>();

    /// <summary>Event triggered before the context menu is opened.</summary>
    public Event<ContextMenuOpenEventArgs> ContextMenuOpen => Event<ContextMenuOpenEventArgs>();

    /// <summary>Method to convert task data to milestone data.</summary>
    public void ConvertToMilestone(Arg<string> id) => Method([id]);

    /// <summary>Export Gantt data to CSV file.</summary>
    public void CsvExport<TRow>(Arg<FusionGanttExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

    /// <summary>Export Gantt data to CSV file.</summary>
    public void CsvExport<TRow>(Arg<FusionGanttExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

    /// <summary>Export Gantt data to CSV file.</summary>
    public void CsvExport() => MethodAsync();

    /// <summary>Specifies the current zooming level of the Gantt chart.</summary>
    public ZoomTimelineSettings CurrentZoomingLevel => LiveObject<ZoomTimelineSettings>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Event triggered after the data source is bound to the TreeGrid part of Gantt.</summary>
    public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

    /// <summary>Defines the data source for the Gantt chart, which is used to render rows and tasks.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Event triggered after actions like sorting, filtering complete.</summary>
    public Event<DataStateChangeEventArgs> DataStateChange => Event<DataStateChangeEventArgs>();

    /// <summary>Specifies the date format for displaying dates in the Gantt chart, including in tooltips and grid cells.</summary>
    public Property<string> DateFormat => Property<string>();

    /// <summary>The dayMarkersModule is used to manage and manipulate event markers in the Gantt chart.</summary>
    public DayMarkers DayMarkersModule => LiveObject<DayMarkers>();

    /// <summary>Defines the customized working time for the project to ensure accurate task scheduling, and works only when the timeline is configured with topTier.unit as 'Day' and bottomTier.unit as 'Hour' or when timelineViewMode is set to 'Hour' or 'Day'.</summary>
    public LiveObjects<DayWorkingTimeModel> DayWorkingTime => LiveObjects<DayWorkingTimeModel>();

    /// <summary>Method to delete record.</summary>
    public void DeleteRecord(Arg<FusionGanttGanttData> taskDetail) => Method([taskDetail]);

    /// <summary>Method to delete record.</summary>
    public void DeleteRecord(Arg<IReadOnlyList<FusionGanttGanttData>> taskDetail) => Method([taskDetail]);

    /// <summary>Method to delete record.</summary>
    public void DeleteRecord(Arg<double> taskDetail) => Method([taskDetail]);

    /// <summary>Method to delete record.</summary>
    public void DeleteRecord(Arg<IReadOnlyList<double>> taskDetail) => Method([taskDetail]);

    /// <summary>Method to delete record.</summary>
    public void DeleteRecord(Arg<string> taskDetail) => Method([taskDetail]);

    /// <summary>Method to delete record.</summary>
    public void DeleteRecord(Arg<IReadOnlyList<string>> taskDetail) => Method([taskDetail]);

    /// <summary>Event triggered when the Gantt component is being destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>If disableHtmlEncode is set to true, the Gantt component disables HTML entity encoding across the Gantt content, allowing custom HTML elements to be rendered.</summary>
    public Property<bool> DisableHtmlEncode => Property<bool>();

    /// <summary>durationUnit Specifies the duration unit for each task.</summary>
    public Property<FusionGanttDurationUnit> DurationUnit => Property<FusionGanttDurationUnit>();

    /// <summary>Defines the tabs and fields to be displayed in the edit dialog.</summary>
    public LiveObjects<EditDialogFieldSettingsModel> EditDialogFields => LiveObjects<EditDialogFieldSettingsModel>();

    /// <summary>The editModule handles the manipulation of Gantt chart records, including editing, updating, and deleting tasks.</summary>
    public Edit EditModule => LiveObject<Edit>();

    /// <summary>Configures the edit settings for the Gantt chart, such as enabling or disabling task modifications.</summary>
    public EditSettingsModel EditSettings => LiveObject<EditSettingsModel>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Defines a custom template to display when the Gantt chart has no records.</summary>
    public WriteOnly<string> EmptyRecordTemplate => WriteOnly<string>();

    /// <summary>Defines a custom template to display when the Gantt chart has no records. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<EmptyRecordTemplateArgs, string> EmptyRecordTemplateCallback => Callback<EmptyRecordTemplateArgs, string>(name: "emptyRecordTemplate");

    /// <summary>Specifies whether to enable an adaptive UI mode, which optimizes the layout of pop-ups for filtering, editing, and other features on smaller screens, such as mobile devices.</summary>
    public Property<bool> EnableAdaptiveUI => Property<bool>();

    /// <summary>Enables the automatic update of WBS codes when performing actions like sorting, filtering, row drag and drop, and other grid operations that change the task order or hierarchy.</summary>
    public Property<bool> EnableAutoWbsUpdate => Property<bool>();

    /// <summary>If enableContextMenu is set to true, enables the context menu in the Gantt chart.</summary>
    public Property<bool> EnableContextMenu => Property<bool>();

    /// <summary>Enables the highlighting of critical tasks in the Gantt Chart that directly affect the project's end date.</summary>
    public Property<bool> EnableCriticalPath => Property<bool>();

    /// <summary>If enableHover is set to true, it enables hover in the Gantt chart and highlights the rows, chart rows, header cells and timeline cells.</summary>
    public Property<bool> EnableHover => Property<bool>();

    /// <summary>Specifies whether to display or remove the untrusted HTML values in the TreeGrid component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>If enableImmutableMode is set to true, the Gantt Chart will reuse existing rows from previous results instead of performing a full refresh when Gantt actions are executed.</summary>
    public Property<bool> EnableImmutableMode => Property<bool>();

    /// <summary>Enables or disables ToolBar items.</summary>
    public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> isEnable) => Method([items, isEnable]);

    /// <summary>Enables the rendering of child taskbars on the parent row when it is in a collapsed state in the Gantt chart.</summary>
    public Property<bool> EnableMultiTaskbar => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>If enablePredecessorValidation is set to true, enables validation for predecessor links in the Gantt chart.</summary>
    public Property<bool> EnablePredecessorValidation => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables better performance for projects with a large time span by initially rendering only the visible timeline cells when enableVirtualization is enabled.</summary>
    public Property<bool> EnableTimelineVirtualization => Property<bool>();

    /// <summary>enableUndoRedo enables or disables the undo/redo functionality in the Gantt chart.</summary>
    public Property<bool> EnableUndoRedo => Property<bool>();

    /// <summary>Specifies whether to display a shimmer effect during scrolling in the virtual scrolling feature when enableVirtualization is enabled.</summary>
    public Property<bool> EnableVirtualMaskRow => Property<bool>();

    /// <summary>If enableVirtualization is set to true, the Gantt chart will render only the rows visible within the viewport.</summary>
    public Property<bool> EnableVirtualization => Property<bool>();

    /// <summary>Enables Work Breakdown Structure (WBS) functionality in the Gantt Chart.</summary>
    public Property<bool> EnableWBS => Property<bool>();

    /// <summary>Event triggered when a task is saved through cell editing.</summary>
    public Event<ITaskbarEditedEventArgs> EndEdit => Event<ITaskbarEditedEventArgs>();

    /// <summary>Defines the events and milestones along the project timeline.</summary>
    public LiveObjects<EventMarkerModel> EventMarkers => LiveObjects<EventMarkerModel>();

    /// <summary>Export Gantt data to Excel file(.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionGanttExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

    /// <summary>Export Gantt data to Excel file(.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionGanttExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

    /// <summary>Export Gantt data to Excel file(.xlsx).</summary>
    public void ExcelExport() => MethodAsync();

    /// <summary>Event triggered after Gantt data has been successfully exported to Excel.</summary>
    public Event<ExcelExportCompleteArgs> ExcelExportComplete => Event<ExcelExportCompleteArgs>();

    /// <summary>The excelExportModule is used for exporting Gantt data to an Excel file.</summary>
    public ExcelExportObject ExcelExportModule => LiveObject<ExcelExportObject>();

    /// <summary>Event triggered before each header cell is exported to Excel.</summary>
    public Event<ExcelHeaderQueryCellInfoEventArgs> ExcelHeaderQueryCellInfo => Event<ExcelHeaderQueryCellInfoEventArgs>();

    /// <summary>Event triggered before each cell (header or data) is exported to Excel.</summary>
    public Event<ExcelQueryCellInfoEventArgs> ExcelQueryCellInfo => Event<ExcelQueryCellInfoEventArgs>();

    /// <summary>Method to expand all the rows of Gantt.</summary>
    public void ExpandAll() => Method();

    /// <summary>Expand the record by task id.</summary>
    public void ExpandByID(Arg<double> id) => Method([id]);

    /// <summary>Expand the record by task id.</summary>
    public void ExpandByID(Arg<string> id) => Method([id]);

    /// <summary>Expand the records by index value.</summary>
    public void ExpandByIndex(Arg<int> index) => Method([index]);

    /// <summary>Expand the records by index value.</summary>
    public void ExpandByIndex(Arg<IReadOnlyList<int>> index) => Method([index]);

    /// <summary>Event triggered after a row has been expanded.</summary>
    public Event<ICollapsingEventArgs> Expanded => Event<ICollapsingEventArgs>();

    /// <summary>Mirrors EJ2's expandedRecords.</summary>
    public LiveObjects<IGanttData> ExpandedRecords => LiveObjects<IGanttData>();

    /// <summary>Event triggered before a row is expanded.</summary>
    public Event<ICollapsingEventArgs> Expanding => Event<ICollapsingEventArgs>();

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>Filters TreeGrid row by column name with the given options.</summary>
    public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue) => Method([fieldName, filterOperator, filterValue]);

    /// <summary>The filterModule is used to manage and apply filtering operations in the Gantt chart.</summary>
    public Filter FilterModule => LiveObject<Filter>();

    /// <summary>Configures the filter settings for the Gantt chart, enabling users to filter tasks based on specific columns or criteria.</summary>
    public FilterSettingsModel FilterSettings => LiveObject<FilterSettingsModel>();

    /// <summary>To show all project task in available chart width.</summary>
    public void FitToProject() => Method();

    /// <summary>Specifies the number of columns that should remain visible and fixed on the left side of the Gantt during horizontal scrolling.</summary>
    public Property<double> FrozenColumns => Property<double>();

    /// <summary>Mirrors EJ2's generateWBSCodes.</summary>
    public void GenerateWBSCodes(Arg<IReadOnlyList<FusionGanttGanttData>> flatDataCollection) => Method([flatDataCollection]);

    /// <summary>To get all the critical tasks in Gantt.</summary>
    public MethodResult<IReadOnlyList<FusionGanttGanttData>> GetCriticalTasks() => Method<IReadOnlyList<FusionGanttGanttData>>();

    /// <summary>Retrieves the current view data, reflecting the latest state after filtering, sorting, and CRUD operations.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetCurrentViewData<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Get duration value as string combined with duration and unit values.</summary>
    public MethodResult<string> GetDurationString(Arg<double> duration, Arg<string> durationUnit) => Method<string>([duration, durationUnit]);

    /// <summary>Get expanded records from given record collection.</summary>
    public MethodResult<IReadOnlyList<FusionGanttGanttData>> GetExpandedRecords(Arg<IReadOnlyList<FusionGanttGanttData>> records) => Method<IReadOnlyList<FusionGanttGanttData>>([records]);

    /// <summary>Mirrors EJ2's getFormatedDate.</summary>
    public MethodResult<string> GetFormatedDate(Arg<DateTime> date, Arg<string> format) => Method<string>([date, format]);

    /// <summary>Mirrors EJ2's getFormatedDate.</summary>
    public MethodResult<string> GetFormatedDate(Arg<DateTime> date) => Method<string>([date]);

    /// <summary>Gets the Gantt columns.</summary>
    public LiveObjects<ColumnModel> GetGanttColumns() => ReturnedObjects<ColumnModel>();

    /// <summary>Gets the columns from the TreeGrid.</summary>
    public LiveObjects<Column> GetGridColumns() => ReturnedObjects<Column>();

    /// <summary>Mirrors EJ2's getMaxRootWBSCode.</summary>
    public MethodResult<string> GetMaxRootWBSCode(Arg<IReadOnlyList<FusionGanttGanttData>> parentDataCollection, Arg<FusionGanttGanttData> parentItem) => Method<string>([parentDataCollection, parentItem]);

    /// <summary>Mirrors EJ2's getMaxRootWBSCode.</summary>
    public MethodResult<string> GetMaxRootWBSCode(Arg<IReadOnlyList<FusionGanttGanttData>> parentDataCollection) => Method<string>([parentDataCollection]);

    /// <summary>Mirrors EJ2's getModuleName.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Method to get record by id value.</summary>
    public MethodResult<FusionGanttGanttData> GetRecordByID(Arg<string> id) => Method<FusionGanttGanttData>([id]);

    /// <summary>To retrieve the collection of actions to reapply.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetRedoActions<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Method to get the row element by task id.</summary>
    public HTMLElement GetRowByID(Arg<double> id) => ReturnedObject<HTMLElement>([id]);

    /// <summary>Method to get the row element by task id.</summary>
    public HTMLElement GetRowByID(Arg<string> id) => ReturnedObject<HTMLElement>([id]);

    /// <summary>Method to get chart row value by index.</summary>
    public HTMLElement GetRowByIndex(Arg<int> index) => ReturnedObject<HTMLElement>([index]);

    /// <summary>Method to get task by uniqueId value.</summary>
    public MethodResult<FusionGanttGanttData> GetTaskByUniqueID(Arg<string> id) => Method<FusionGanttGanttData>([id]);

    /// <summary>Retrieves the internal Gantt properties for a task using its Task ID.</summary>
    public MethodResult<FusionGanttGanttTaskInfo> GetTaskInfo(Arg<string> taskId) => Method<FusionGanttGanttTaskInfo>([taskId]);

    /// <summary>Method to get taskbarHeight.</summary>
    public MethodResult<double> GetTaskbarHeight() => Method<double>();

    /// <summary>To retrieve the collection of previously recorded actions.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetUndoActions<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Get work value as string combined with work and unit values.</summary>
    public MethodResult<string> GetWorkString(Arg<double> work, Arg<string> workUnit) => Method<string>([work, workUnit]);

    /// <summary>Configures the grid lines displayed in the TreeGrid and Gantt chart.</summary>
    public Property<FusionGanttGridLine> GridLines => Property<FusionGanttGridLine>();

    /// <summary>Event triggered before each header cell element is rendered.</summary>
    public Event<HeaderCellInfoEventArgs> HeaderCellInfo => Event<HeaderCellInfoEventArgs>();

    /// <summary>Defines the height of the Gantt component container.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the height of the Gantt component container.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Hides one or more columns in the Gantt chart based on the specified column names or header texts.</summary>
    public void HideColumn(Arg<Field> keys, Arg<string> hideBy) => Method([keys, hideBy]);

    /// <summary>Hides one or more columns in the Gantt chart based on the specified column names or header texts.</summary>
    public void HideColumn(Arg<Field> keys) => Method([keys]);

    /// <summary>Mirrors EJ2's hideMaskRow.</summary>
    public void HideMaskRow() => Method();

    /// <summary>Method used to hide spinner.</summary>
    public void HideSpinner() => Method();

    /// <summary>If highlightWeekends is set to true, it highlights all weekend days in the week-day timeline mode.</summary>
    public Property<bool> HighlightWeekends => Property<bool>();

    /// <summary>Defines holidays within the project timeline, allowing you to mark specific dates as holidays.</summary>
    public LiveObjects<HolidayModel> Holidays => LiveObjects<HolidayModel>();

    /// <summary>Specifies whether weekend days are considered working days in the Gantt chart.</summary>
    public Property<bool> IncludeWeekend => Property<bool>();

    /// <summary>To indent the level of selected task to the hierarchical Gantt task.</summary>
    public void Indent() => Method();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Mirrors EJ2's isLocaleChanged.</summary>
    public Property<bool> IsLocaleChanged => Property<bool>();

    /// <summary>Mirrors EJ2's isToolBarClick.</summary>
    public Property<bool> IsToolBarClick => Property<bool>();

    /// <summary>Mirrors EJ2's isVirtualScroll.</summary>
    public Property<bool> IsVirtualScroll => Property<bool>();

    /// <summary>Mirrors EJ2's keyActionHandler.</summary>
    public void KeyActionHandler(TypedSource<KeyboardEventArgs> e) => Method([(Arg<KeyboardEventArgs>)e]);

    /// <summary>The keyboardModule is responsible for managing keyboard interactions in the Gantt chart.</summary>
    public KeyboardEvents KeyboardModule => LiveObject<KeyboardEvents>();

    /// <summary>Configures the labels displayed on the right, left, and inside the taskbars in the Gantt chart.</summary>
    public LabelSettingsModel LabelSettings => LiveObject<LabelSettingsModel>();

    /// <summary>Gets or sets whether to load child records on demand in remote data binding.</summary>
    public Property<bool> LoadChildOnDemand => Property<bool>();

    /// <summary>Specifies the type of loading indicator to display during scrolling action in the virtual scrolling feature when enableVirtualization is enabled.</summary>
    public LoadingIndicatorModel LoadingIndicator => LiveObject<LoadingIndicatorModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Defines a custom template for rendering milestone tasks in the Gantt chart.</summary>
    public WriteOnly<string> MilestoneTemplate => WriteOnly<string>();

    /// <summary>Defines a custom template for rendering milestone tasks in the Gantt chart. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<MilestoneTemplateArgs, string> MilestoneTemplateCallback => Callback<MilestoneTemplateArgs, string>(name: "milestoneTemplate");

    /// <summary>To update timeline at end point with one unit.</summary>
    public void NextTimeSpan(Arg<string> mode) => Method([mode]);

    /// <summary>To update timeline at end point with one unit.</summary>
    public void NextTimeSpan() => Method();

    /// <summary>Event triggered on mouse move over the Gantt component.</summary>
    public Event<IMouseMoveEventArgs> OnMouseMove => Event<IMouseMoveEventArgs>();

    /// <summary>Event triggered when a taskbar element is clicked.</summary>
    public Event<ITaskbarClickEventArgs> OnTaskbarClick => Event<ITaskbarClickEventArgs>();

    /// <summary>Method to open Add dialog.</summary>
    public void OpenAddDialog() => Method();

    /// <summary>Method to open Edit dialog.</summary>
    public void OpenEditDialog(Arg<double> taskId) => Method([taskId]);

    /// <summary>Method to open Edit dialog.</summary>
    public void OpenEditDialog(Arg<string> taskId) => Method([taskId]);

    /// <summary>Method to open Edit dialog.</summary>
    public void OpenEditDialog() => Method();

    /// <summary>To outdent the level of selected task from the hierarchical Gantt task.</summary>
    public void Outdent() => Method();

    /// <summary>Defines a custom template for rendering parent task bars in the Gantt chart.</summary>
    public WriteOnly<string> ParentTaskbarTemplate => WriteOnly<string>();

    /// <summary>Defines a custom template for rendering parent task bars in the Gantt chart. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<ParentTaskbarTemplateArgs, string> ParentTaskbarTemplateCallback => Callback<ParentTaskbarTemplateArgs, string>(name: "parentTaskbarTemplate");

    /// <summary>Event triggered before each column header cell is exported to PDF.</summary>
    public Event<PdfColumnHeaderQueryCellInfoEventArgs> PdfColumnHeaderQueryCellInfo => Event<PdfColumnHeaderQueryCellInfoEventArgs>();

    /// <summary>Export Gantt data to PDF document.</summary>
    public void PdfExport(Arg<FusionGanttPdfExportProperties> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([pdfExportProperties, isMultipleExport]);

    /// <summary>Export Gantt data to PDF document.</summary>
    public void PdfExport(Arg<FusionGanttPdfExportProperties> pdfExportProperties) => MethodAsync([pdfExportProperties]);

    /// <summary>Export Gantt data to PDF document.</summary>
    public void PdfExport() => MethodAsync();

    /// <summary>Event triggered after Gantt data has been exported to PDF.</summary>
    public Event<PdfExportCompleteEventArgs> PdfExportComplete => Event<PdfExportCompleteEventArgs>();

    /// <summary>Event triggered before each cell is exported to PDF.</summary>
    public Event<PdfQueryCellInfoEventArgs> PdfQueryCellInfo => Event<PdfQueryCellInfoEventArgs>();

    /// <summary>Event triggered before each taskbar is exported to PDF.</summary>
    public Event<PdfQueryTaskbarInfoEventArgs> PdfQueryTaskbarInfo => Event<PdfQueryTaskbarInfoEventArgs>();

    /// <summary>Event triggered before each timeline cell is exported to PDF.</summary>
    public Event<PdfQueryTimelineCellInfoEventArgs> PdfQueryTimelineCellInfo => Event<PdfQueryTimelineCellInfoEventArgs>();

    /// <summary>Mirrors EJ2's previousFlatData.</summary>
    public LiveObjects<IGanttData> PreviousFlatData => LiveObjects<IGanttData>();

    /// <summary>Mirrors EJ2's previousGanttColumns.</summary>
    public LiveObjects<ColumnModel> PreviousGanttColumns => LiveObjects<ColumnModel>();

    /// <summary>Updates the Gantt timeline to the previous time span by one unit.</summary>
    public void PreviousTimeSpan(Arg<string> mode) => Method([mode]);

    /// <summary>Updates the Gantt timeline to the previous time span by one unit.</summary>
    public void PreviousTimeSpan() => Method();

    /// <summary>Defines the end date of the project.</summary>
    public WriteOnly<DateTime> ProjectEndDateDate => WriteOnly<DateTime>(name: "projectEndDate");

    /// <summary>Defines the end date of the project.</summary>
    public WriteOnly<string> ProjectEndDate => WriteOnly<string>();

    /// <summary>Defines the start date of the project.</summary>
    public WriteOnly<DateTime> ProjectStartDateDate => WriteOnly<DateTime>(name: "projectStartDate");

    /// <summary>Defines the start date of the project.</summary>
    public WriteOnly<string> ProjectStartDate => WriteOnly<string>();

    /// <summary>Defines an external [Query](https://ej2.syncfusion.com/documentation/data/api-query.html) that will be executed in conjunction with data processing to filter, sort the data.</summary>
    public QueryObject Query => LiveObject<QueryObject>(nullable: true);

    /// <summary>Event triggered per taskbar before rendering in the Gantt chart.</summary>
    public Event<IQueryTaskbarInfoEventArgs> QueryTaskbarInfo => Event<IQueryTaskbarInfoEventArgs>();

    /// <summary>If readOnly is set to true, the Gantt chart becomes read-only, meaning tasks and other elements cannot be edited.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Event triggered when a record is double-clicked.</summary>
    public Event<RecordDoubleClickEventArgs> RecordDoubleClick => Event<RecordDoubleClickEventArgs>();

    /// <summary>Initiates a redo action to reapply the most recent undone change performed.</summary>
    public void Redo() => Method();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Refreshes the column definitions and layout of the TreeGrid pane.</summary>
    public void RefreshColumns(Arg<bool> refreshUI) => Method([refreshUI]);

    /// <summary>Refreshes the column definitions and layout of the TreeGrid pane.</summary>
    public void RefreshColumns() => Method();

    /// <summary>Mirrors EJ2's removeCriticalPathStyles.</summary>
    public void RemoveCriticalPathStyles() => Method();

    /// <summary>To remove dependency from task.</summary>
    public void RemovePredecessor(Arg<double> id) => Method([id]);

    /// <summary>To remove dependency from task.</summary>
    public void RemovePredecessor(Arg<string> id) => Method([id]);

    /// <summary>To remove sorted records of particular column.</summary>
    public void RemoveSortColumn(Arg<Field> columnName) => Method([columnName]);

    /// <summary>If renderBaseline is set to true, baselines will be rendered for tasks in the Gantt chart.</summary>
    public Property<bool> RenderBaseline => Property<bool>();

    /// <summary>Changes the TreeGrid column positions by field names.</summary>
    public void ReorderColumns(Arg<Field> fromFName, Arg<Field> toFName) => Method([fromFName, toFName]);

    /// <summary>Reorder the rows based on given indexes and position.</summary>
    public void ReorderRows(Arg<IReadOnlyList<int>> fromIndexes, Arg<int> toIndex, Arg<string> position) => Method([fromIndexes, toIndex, position]);

    /// <summary>Event triggered when column resizing starts in the Grid.</summary>
    public Event<ResizeArgs> ResizeStart => Event<ResizeArgs>();

    /// <summary>Event triggered when column resizing completes.</summary>
    public Event<ResizeArgs> ResizeStop => Event<ResizeArgs>();

    /// <summary>Event triggered continuously while a column is being resized.</summary>
    public Event<ResizeArgs> Resizing => Event<ResizeArgs>();

    /// <summary>Defines the mapping properties to extract resource values, such as id, name, unit, and group from the resource collection in the Gantt chart.</summary>
    public ResourceFieldsModel ResourceFields => LiveObject<ResourceFieldsModel>();

    /// <summary>Defines the mapping property to retrieve the resource ID value from the resource collection.</summary>
    public Property<string?> ResourceIDMapping => Property<string?>();

    /// <summary>Defines the mapping property to retrieve the resource name value from the resource collection.</summary>
    public Property<string?> ResourceNameMapping => Property<string?>();

    /// <summary>Event triggered before each row element is rendered.</summary>
    public Event<RowDataBoundEventArgs> RowDataBound => Event<RowDataBoundEventArgs>();

    /// <summary>Event triggered after a row has been deselected.</summary>
    public Event<RowDeselectEventArgs> RowDeselected => Event<RowDeselectEventArgs>();

    /// <summary>Event triggered before a selected row is deselected.</summary>
    public Event<RowDeselectEventArgs> RowDeselecting => Event<RowDeselectEventArgs>();

    /// <summary>Event triggered continuously while row elements are being dragged.</summary>
    public Event<RowDragEventArgs> RowDrag => Event<RowDragEventArgs>();

    /// <summary>The rowDragAndDropModule manages the row reordering functionality in the Gantt chart.</summary>
    public RowDD RowDragAndDropModule => LiveObject<RowDD>();

    /// <summary>Event triggered when a row drag operation starts.</summary>
    public Event<RowDragEventArgs> RowDragStart => Event<RowDragEventArgs>();

    /// <summary>Event triggered before the row drag operation officially begins.</summary>
    public Event<RowDragEventArgs> RowDragStartHelper => Event<RowDragEventArgs>();

    /// <summary>Event triggered when dragged row elements are dropped onto a target row.</summary>
    public Event<RowDragEventArgs> RowDrop => Event<RowDragEventArgs>();

    /// <summary>Defines the height of grid and chart rows in the Gantt chart.</summary>
    public Property<double> RowHeight => Property<double>();

    /// <summary>Event triggered after a row has been selected.</summary>
    public Event<RowSelectEventArgs> RowSelected => Event<RowSelectEventArgs>();

    /// <summary>Event triggered before a row is selected.</summary>
    public Event<RowSelectingEventArgs> RowSelecting => Event<RowSelectingEventArgs>();

    /// <summary>Mirrors EJ2's scrollLeftValue.</summary>
    public Property<double> ScrollLeftValue => Property<double>();

    /// <summary>Scrolls the Gantt chart's timeline horizontally to bring the specified date into view.</summary>
    public void ScrollToDate(Arg<DateTime> date) => Method([date]);

    /// <summary>Scrolls the Gantt chart's timeline horizontally to bring the specified date into view.</summary>
    public void ScrollToDate(Arg<string> date) => Method([date]);

    /// <summary>To move horizontal scroll bar of Gantt to specific task id.</summary>
    public void ScrollToTask(Arg<string> taskId) => Method([taskId]);

    /// <summary>Method to perform search action in Gantt.</summary>
    public void Search(Arg<string> keyVal) => Method([keyVal]);

    /// <summary>Configures the search functionality within the Gantt chart.</summary>
    public SearchSettingsModel SearchSettings => LiveObject<SearchSettingsModel>();

    /// <summary>Selects a cell by the given index.</summary>
    public void SelectCell(Arg<FusionGanttIndex> cellIndex, Arg<bool> isToggle) => Method([cellIndex, isToggle]);

    /// <summary>Selects a cell by the given index.</summary>
    public void SelectCell(Arg<FusionGanttIndex> cellIndex) => Method([cellIndex]);

    /// <summary>Selects a collection of cells by row and column indexes.</summary>
    public void SelectCells(Arg<IReadOnlyList<FusionGanttSelectedCell>> rowCellIndexes) => Method([rowCellIndexes]);

    /// <summary>Selects a row by given index.</summary>
    public void SelectRow(Arg<int> index, Arg<bool> isToggle) => Method([index, isToggle]);

    /// <summary>Selects a row by given index.</summary>
    public void SelectRow(Arg<int> index) => Method([index]);

    /// <summary>Selects a collection of rows by indexes.</summary>
    public void SelectRows(Arg<IReadOnlyList<double>> records) => Method([records]);

    /// <summary>The selectedRowIndex allows you to specify the index of the row to be selected at the time of initial rendering.</summary>
    public Property<int> SelectedRowIndex => Property<int>();

    /// <summary>The selectionModule is used to manipulate selection operation in the Gantt chart.</summary>
    public Selection SelectionModule => LiveObject<Selection>();

    /// <summary>Configures the settings for selection in the Gantt chart.</summary>
    public SelectionSettingsModel SelectionSettings => LiveObject<SelectionSettingsModel>();

    /// <summary>To set scroll top for chart scroll container.</summary>
    public void SetScrollTop(Arg<double> scrollTop) => Method([scrollTop]);

    /// <summary>Method to set splitter position.</summary>
    public void SetSplitterPosition(Arg<double> value, Arg<string> type) => Method([value, type]);

    /// <summary>Method to set splitter position.</summary>
    public void SetSplitterPosition(Arg<string> value, Arg<string> type) => Method([value, type]);

    /// <summary>Shows a column by its column name.</summary>
    public void ShowColumn(Arg<Field> keys, Arg<string> showBy) => Method([keys, showBy]);

    /// <summary>Shows a column by its column name.</summary>
    public void ShowColumn(Arg<Field> keys) => Method([keys]);

    /// <summary>If showColumnMenu set to true, enables the column menu options for each column header in the Gantt chart.</summary>
    public Property<bool> ShowColumnMenu => Property<bool>();

    /// <summary>Mirrors EJ2's showIndicator.</summary>
    public Property<bool> ShowIndicator => Property<bool>();

    /// <summary>To show notes column cell values inside the cell or in tooltip.</summary>
    public Property<bool> ShowInlineNotes => Property<bool>();

    /// <summary>Mirrors EJ2's showMaskRow.</summary>
    public void ShowMaskRow() => Method();

    /// <summary>If showOverAllocation set to true, enables the rendering of the overallocation container in the Gantt chart.</summary>
    public Property<bool> ShowOverAllocation => Property<bool>();

    /// <summary>Method used to show spinner.</summary>
    public void ShowSpinner() => Method();

    /// <summary>Mirrors EJ2's singleTier.</summary>
    public Property<double> SingleTier => Property<double>();

    /// <summary>Sorts a column with the given options.</summary>
    public void SortColumn(Arg<Field> columnName, Arg<FusionGanttSortDirection> direction, Arg<bool> isMultiSort) => Method([columnName, direction, isMultiSort]);

    /// <summary>Sorts a column with the given options.</summary>
    public void SortColumn(Arg<Field> columnName, Arg<FusionGanttSortDirection> direction) => Method([columnName, direction]);

    /// <summary>The sortModule is used to manipulate sorting operation in Gantt.</summary>
    public Sort SortModule => LiveObject<Sort>();

    /// <summary>Configures the sorting options for the Gantt chart.</summary>
    public SortSettingsModel SortSettings => LiveObject<SortSettingsModel>();

    /// <summary>Splits the taskbar of a specified task into segments based on the given date.</summary>
    public void SplitTask(Arg<double> taskId, Arg<DateTime> splitDate) => Method([taskId, splitDate]);

    /// <summary>Splits the taskbar of a specified task into segments based on the given date.</summary>
    public void SplitTask(Arg<double> taskId, Arg<IReadOnlyList<DateTime>> splitDate) => Method([taskId, splitDate]);

    /// <summary>Splits the taskbar of a specified task into segments based on the given date.</summary>
    public void SplitTask(Arg<string> taskId, Arg<DateTime> splitDate) => Method([taskId, splitDate]);

    /// <summary>Splits the taskbar of a specified task into segments based on the given date.</summary>
    public void SplitTask(Arg<string> taskId, Arg<IReadOnlyList<DateTime>> splitDate) => Method([taskId, splitDate]);

    /// <summary>Event triggered when splitter resizing begins in the Gantt component.</summary>
    public Event<ResizeEventArgs> SplitterResizeStart => Event<ResizeEventArgs>();

    /// <summary>Event triggered when splitter resizing action completes.</summary>
    public Event<ISplitterResizedEventArgs> SplitterResized => Event<ISplitterResizedEventArgs>();

    /// <summary>Event triggered continuously while the splitter bar is being dragged.</summary>
    public Event<ResizingEventArgs> SplitterResizing => Event<ResizingEventArgs>();

    /// <summary>Configures the splitter settings for the Gantt chart.</summary>
    public SplitterSettingsModel SplitterSettings => LiveObject<SplitterSettingsModel>();

    /// <summary>Defines the mapping properties used to extract task-related values—such as ID, start date, end date, duration, and progress—from the data source.</summary>
    public TaskFieldsModel TaskFields => LiveObject<TaskFieldsModel>();

    /// <summary>Specifies task schedule mode for a project.</summary>
    public Property<FusionGanttScheduleMode> TaskMode => Property<FusionGanttScheduleMode>();

    /// <summary>taskType Specifies the task type for task whether fixedUnit or fixedWork or fixedDuration.</summary>
    public Property<FusionGanttTaskType> TaskType => Property<FusionGanttTaskType>();

    /// <summary>Mirrors EJ2's taskbarEditModule.</summary>
    public TaskbarEdit TaskbarEditModule => LiveObject<TaskbarEdit>();

    /// <summary>Event triggered after a taskbar has been dragged and dropped to a new position.</summary>
    public Event<ITaskbarEditedEventArgs> TaskbarEdited => Event<ITaskbarEditedEventArgs>();

    /// <summary>Event triggered while a taskbar is being dragged.</summary>
    public Event<ITaskbarEditedEventArgs> TaskbarEditing => Event<ITaskbarEditedEventArgs>();

    /// <summary>Defines height of the taskbar element in the Gantt chart.</summary>
    public Property<double?> TaskbarHeight => Property<double?>();

    /// <summary>The task bar template that renders customized child task bars from the given template.</summary>
    public WriteOnly<string> TaskbarTemplate => WriteOnly<string>();

    /// <summary>The task bar template that renders customized child task bars from the given template. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TaskbarTemplateArgs, string> TaskbarTemplateCallback => Callback<TaskbarTemplateArgs, string>(name: "taskbarTemplate");

    /// <summary>Configures timeline settings of Gantt.</summary>
    public TimelineSettingsModel TimelineSettings => LiveObject<TimelineSettingsModel>();

    /// <summary>Specifies the template used to render custom HTML content in timeline cells.</summary>
    public WriteOnly<string> TimelineTemplate => WriteOnly<string>();

    /// <summary>Specifies the template used to render custom HTML content in timeline cells. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TimelineTemplateArgs, string> TimelineTemplateCallback => Callback<TimelineTemplateArgs, string>(name: "timelineTemplate");

    /// <summary>Specifies the time zone used for task date and scheduling calculations in the Gantt chart.</summary>
    public Property<string?> Timezone => Property<string?>();

    /// <summary>toolbar defines the toolbar items of the Gantt.</summary>
    public Property<IReadOnlyList<string>?> Toolbar => Property<IReadOnlyList<string>?>();

    /// <summary>toolbar defines the toolbar items of the Gantt.</summary>
    public LiveObjects<ItemModel> ToolbarObjects => LiveObjects<ItemModel>(name: "toolbar", nullable: true);

    /// <summary>Event triggered when a toolbar item is clicked.</summary>
    public Event<ClickEventArgs> ToolbarClick => Event<ClickEventArgs>();

    /// <summary>Enables or disables default tooltip of Gantt element and defines customized tooltip for Gantt elements.</summary>
    public TooltipSettingsModel TooltipSettings => LiveObject<TooltipSettingsModel>();

    /// <summary>To define expander column index in Grid.</summary>
    public Property<int> TreeColumnIndex => Property<int>();

    /// <summary>Initiates an undo action to revert the most recent change performed.</summary>
    public void Undo() => Method();

    /// <summary>undoRedoActions Defines action items that retain for undo and redo operation.</summary>
    public Property<IReadOnlyList<FusionGanttUndoRedoActions>> UndoRedoActions => Property<IReadOnlyList<FusionGanttUndoRedoActions>>();

    /// <summary>The undoRedoModule manages the undo and redo functionality in the Gantt chart.</summary>
    public UndoRedo UndoRedoModule => LiveObject<UndoRedo>();

    /// <summary>Specifies the number of undo and redo actions to retain in history.</summary>
    public Property<int> UndoRedoStepsCount => Property<int>();

    /// <summary>To update the horizontal (left) and vertical (top) scroll positions of the Gantt chart.</summary>
    public void UpdateChartScrollOffset(Arg<double> left, Arg<double> top) => Method([left, top]);

    /// <summary>Specifies whether to update offset value on a task for all the predecessor edit actions.</summary>
    public Property<bool> UpdateOffsetOnTaskbarEdit => Property<bool>();

    /// <summary>To modify current dependency values of Task by task id.</summary>
    public void UpdatePredecessor(Arg<double> id, Arg<string> predecessorString) => Method([id, predecessorString]);

    /// <summary>To modify current dependency values of Task by task id.</summary>
    public void UpdatePredecessor(Arg<string> id, Arg<string> predecessorString) => Method([id, predecessorString]);

    /// <summary>To validate project start date and end date.</summary>
    public void UpdateProjectDates(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<bool> isTimelineRoundOff, Arg<string> isFrom) => Method([startDate, endDate, isTimelineRoundOff, isFrom]);

    /// <summary>To validate project start date and end date.</summary>
    public void UpdateProjectDates(Arg<DateTime> startDate, Arg<DateTime> endDate, Arg<bool> isTimelineRoundOff) => Method([startDate, endDate, isTimelineRoundOff]);

    /// <summary>Method to update record by ID.</summary>
    public void UpdateRecordByID<TRow>(Arg<TRow> data) => Method([data]);

    /// <summary>Method to update record by Index.</summary>
    public void UpdateRecordByIndex<TRow>(Arg<int> index, Arg<TRow> data) => Method([index, data]);

    /// <summary>To update existing taskId with new unique Id.</summary>
    public void UpdateTaskId(Arg<double> currentId, Arg<double> newId) => Method([currentId, newId]);

    /// <summary>To update existing taskId with new unique Id.</summary>
    public void UpdateTaskId(Arg<double> currentId, Arg<string> newId) => Method([currentId, newId]);

    /// <summary>To update existing taskId with new unique Id.</summary>
    public void UpdateTaskId(Arg<string> currentId, Arg<double> newId) => Method([currentId, newId]);

    /// <summary>To update existing taskId with new unique Id.</summary>
    public void UpdateTaskId(Arg<string> currentId, Arg<string> newId) => Method([currentId, newId]);

    /// <summary>If validateManualTasksOnLinking is set to true, it enables date validation while connecting manually scheduled tasks with predecessor.</summary>
    public Property<bool> ValidateManualTasksOnLinking => Property<bool>();

    /// <summary>Specifies the view type of the Gantt chart.</summary>
    public Property<FusionGanttViewType> ViewType => Property<FusionGanttViewType>();

    /// <summary>The virtualScrollModule is used to handle virtual scroll in Gantt.</summary>
    public VirtualScroll VirtualScrollModule => LiveObject<VirtualScroll>();

    /// <summary>Specifies the working days in a week for accurate planning, and works only when the timeline is configured with topTier.unit as 'Day' and bottomTier.unit as 'Hour' or when timelineViewMode is set to 'Hour' or 'Day'.</summary>
    public LiveObjects<WeekWorkingTimeModel> WeekWorkingTime => LiveObjects<WeekWorkingTimeModel>();

    /// <summary>Defines the width of the Gantt component container.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the width of the Gantt component container.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>workUnit Specifies the work unit for each tasks whether day or hour or minute.</summary>
    public Property<FusionGanttDurationUnit> WorkUnit => Property<FusionGanttDurationUnit>();

    /// <summary>Specifies the project's workweek (working days).</summary>
    public Property<IReadOnlyList<string>> WorkWeek => Property<IReadOnlyList<string>>();

    /// <summary>To perform Zoom in action on Gantt timeline.</summary>
    public void ZoomIn() => Method();

    /// <summary>To perform zoom out action on Gantt timeline.</summary>
    public void ZoomOut() => Method();

    /// <summary>Defines the available zoom levels for the Gantt timeline.</summary>
    public LiveObjects<ZoomTimelineSettings> ZoomingLevels => LiveObjects<ZoomTimelineSettings>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin")]
    public sealed class ActionBeginEventArgs : JsObject
    {
        /// <summary>Gets General, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> General<TRow>() => Property<TRow>(name: "General", optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Cell => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsColumn Column => LiveObject<ActionBeginEventArgsColumn>(optional: true);

        /// <summary>Gets columnName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Gets columnObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsColumnObject ColumnObject => LiveObject<ActionBeginEventArgsColumnObject>(optional: true);

        /// <summary>Gets dialogModel, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsDialogModel DialogModel => LiveObject<ActionBeginEventArgsDialogModel>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets draggableType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DraggableType => Property<string>(optional: true);

        /// <summary>Gets dropIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> DropIndex => Property<int>(optional: true);

        /// <summary>Gets dropPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DropPosition => Property<string>(optional: true);

        /// <summary>Gets dropRecord, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> DropRecord<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsForeignKeyData ForeignKeyData => LiveObject<ActionBeginEventArgsForeignKeyData>(optional: true);

        /// <summary>Gets fromIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Gets isForeignKey, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsForeignKey => Property<bool>(optional: true);

        /// <summary>Gets modifiedRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ModifiedRecords<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets modifiedTaskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ModifiedTaskData<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets previousValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PreviousValue => Property<string>(optional: true);

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Gets rows, which EJ2 passes here at run time (seen by the probe).</summary>
        public LiveObjects<HTMLElement> Rows => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Gets tabModel, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsTabModel TabModel => LiveObject<ActionBeginEventArgsTabModel>(optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets taskBarEditAction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TaskBarEditAction => Property<string>(optional: true);

        /// <summary>Gets toColumnUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ToColumnUid => Property<string>(optional: true);

        /// <summary>Gets toIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ToIndex => Property<int>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets validationRules, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsValidationRules ValidationRules => LiveObject<ActionBeginEventArgsValidationRules>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets cell, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> CellSource => ReadOnly<HTMLElement?>(name: "cell", optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> RowSource => ReadOnly<HTMLElement?>(name: "row", optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> TargetSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionComplete.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionComplete")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsColumn Column => LiveObject<ActionCompleteEventArgsColumn>(optional: true);

        /// <summary>Gets columnName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets draggableType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DraggableType => Property<string>(optional: true);

        /// <summary>Gets dropIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> DropIndex => Property<int>(optional: true);

        /// <summary>Gets dropPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DropPosition => Property<string>(optional: true);

        /// <summary>Gets dropRecord, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsDropRecord DropRecord => LiveObject<ActionCompleteEventArgsDropRecord>(optional: true);

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets fromIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Gets modifiedTaskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ModifiedTaskData<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets modifiedTasks, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> ModifiedTasks<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets previousData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PreviousData => Property<string>(optional: true);

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets taskBarEditAction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TaskBarEditAction => Property<string>(optional: true);

        /// <summary>Gets toColumnUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ToColumnUid => Property<string>(optional: true);

        /// <summary>Gets toIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ToIndex => Property<int>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> RowSource => ReadOnly<HTMLElement?>(name: "row", optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> TargetSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as FailureEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "FailureEventArgs")]
    public sealed class FailureEventArgs : JsObject
    {
    }

    /// <summary>Interface for a class AddDialogFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "AddDialogFieldSettingsModel")]
    public sealed class AddDialogFieldSettingsModel : JsObject
    {
        /// <summary>Specifies the edited column fields to be placed inside the tab.</summary>
        public Property<IReadOnlyList<string>?> Fields => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Defines header text of tab item.</summary>
        public Property<string?> HeaderText => Property<string?>(optional: true);

        /// <summary>Specifies the types of tabs that contain editors for columns.</summary>
        public Property<FusionGanttDialogFieldType?> Type => Property<FusionGanttDialogFieldType?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeDataBoundArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeDataBoundArgs")]
    public sealed class BeforeDataBoundArgs : JsObject
    {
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
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforeExcelExport.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforeExcelExport")]
    public sealed class BeforeExcelExportEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets isCsv, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCsv => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport")]
    public sealed class BeforePdfExportEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets ganttObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObject GanttObject => LiveObject<BeforePdfExportEventArgsGanttObject>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BeforeTooltipRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "BeforeTooltipRenderEventArgs")]
    public sealed class BeforeTooltipRenderEventArgs : JsObject
    {
        /// <summary>Contains the original event arguments from the tooltip control.</summary>
        public TooltipEventArgs Args => LiveObject<TooltipEventArgs>(optional: true);

        /// <summary>Determines whether the tooltip rendering should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the content to be displayed inside the tooltip.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class CalendarSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "CalendarSettingsModel")]
    public sealed class CalendarSettingsModel : JsObject
    {
        /// <summary>Defines the default calendar for the entire project.</summary>
        public ProjectCalendarModel ProjectCalendar => LiveObject<ProjectCalendarModel>(optional: true);

        /// <summary>Defines a list of custom calendars assignable to specific tasks.</summary>
        public LiveObjects<TaskCalendarModel> TaskCalendars => LiveObjects<TaskCalendarModel>(optional: true);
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
    [Mirrors("@syncfusion/ej2-gantt", "CellEditArgs")]
    public sealed class CellEditArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the cell object.</summary>
        public ElementObject Cell => LiveObject<ElementObject>(optional: true);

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
        public ElementObject Cell => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Defines the Column Object.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true, nullable: true);

        /// <summary>Defines the column name.</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Defines the column object.</summary>
        public ColumnObject ColumnObject => LiveObject<ColumnObject>(optional: true, nullable: true);

        /// <summary>Defines isForeignKey option value.</summary>
        public Property<bool> IsForeignKey => Property<bool>(optional: true);

        /// <summary>Defines the previous value of the cell.</summary>
        public Property<string> PreviousValue => Property<string>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets direction, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Direction => Property<string>(optional: true);

        /// <summary>Gets foreignKeyData, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSaveArgsForeignKeyData ForeignKeyData => LiveObject<CellSaveArgsForeignKeyData>(optional: true);

        /// <summary>Gets fromIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets toColumnUid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ToColumnUid => Property<string>(optional: true);

        /// <summary>Gets toIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ToIndex => Property<int>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets validationRules, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellSaveArgsValidationRules ValidationRules => LiveObject<CellSaveArgsValidationRules>(optional: true);

        /// <summary>Defines the cell object.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> RowSource => ReadOnly<HTMLElement?>(name: "row", optional: true);

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> TargetSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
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
    [Mirrors("@syncfusion/ej2-gantt", "CellSelectingEventArgs")]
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

    /// <summary>What EJ2 passes or holds as ICollapsingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ICollapsingEventArgs")]
    public sealed class ICollapsingEventArgs : JsObject
    {
        /// <summary>Determines whether the collapsing action should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Represents the Gantt chart row element being collapsed.</summary>
        public Node ChartRow => LiveObject<Node>(nullable: true);

        /// <summary>Contains the parent row data associated with the collapsing action.</summary>
        public IGanttData Data => LiveObject<IGanttData>(optional: true);

        /// <summary>Represents the TreeGrid row element being collapsed.</summary>
        public Node GridRow => LiveObject<Node>(nullable: true);

        /// <summary>Specifies the name of the action (e.g., 'collapse', 'expand').</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Row => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets row, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> RowSource => ReadOnly<HTMLElement?>(name: "row", optional: true);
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

    /// <summary>What EJ2 passes or holds as ColumnMenuClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnMenuClickEventArgs")]
    public sealed class ColumnMenuClickEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's column.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Mirrors EJ2's item.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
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
        public Property<FusionGanttMenuOpenType> ShowSubMenuOn => Property<FusionGanttMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>What EJ2 passes or holds as ContextMenuClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ContextMenuClickEventArgs")]
    public sealed class ContextMenuClickEventArgs : JsObject
    {
        /// <summary>Defines the selected chart type from the context menu.</summary>
        public Property<FusionGanttChartType> ChartType => Property<FusionGanttChartType>(optional: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Defines the Menu Items.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the selected records from the Grid.</summary>
        public Property<IReadOnlyList<TRow>> Records<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Mirrors EJ2's rowInfo.</summary>
        public RowInfo RowInfo => LiveObject<RowInfo>(optional: true);

        /// <summary>Specifies the type of context menu (e.g., 'Header', 'Row', 'Chart').</summary>
        public Property<FusionGanttContextMenuType> Type => Property<FusionGanttContextMenuType>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The ContextMenu module is used to handle the context menu items &amp; sub-menu items.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ContextMenu")]
    public sealed class ContextMenu : JsObject
    {
        /// <summary>To get ContextMenu module name.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Mirrors EJ2's segmentIndex.</summary>
        public Property<int> SegmentIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as ContextMenuOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ContextMenuOpenEventArgs")]
    public sealed class ContextMenuOpenEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Represents the Gantt chart row element where the context menu is opened.</summary>
        public ElementObject ChartRow => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public ColumnObject Column => LiveObject<ColumnObject>(optional: true);

        /// <summary>Defines the collection of menu items to be disabled.</summary>
        public Property<IReadOnlyList<string>> DisableItems => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Represents the TreeGrid row element where the context menu is opened.</summary>
        public ElementObject GridRow => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the collection of submenu items to be hidden.</summary>
        public Property<IReadOnlyList<string>> HideChildItems => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the collection of menu items to be hidden.</summary>
        public Property<IReadOnlyList<string>> HideItems => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Mirrors EJ2's isFocused.</summary>
        public Property<bool> IsFocused => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's items.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Specifies the left position (in pixels) where the context menu should appear.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>(nullable: true);

        /// <summary>Gets rowData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Mirrors EJ2's rowInfo.</summary>
        public RowInfo RowInfo => LiveObject<RowInfo>(optional: true);

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionGanttMenuOpenType> ShowSubMenuOn => Property<FusionGanttMenuOpenType>(optional: true);

        /// <summary>Represents the target DOM element that triggered the context menu.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Specifies the top position (in pixels) where the context menu should appear.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Specifies the type of context menu (e.g., 'Header', 'Row', 'Chart').</summary>
        public Property<FusionGanttContextMenuType> Type => Property<FusionGanttContextMenuType>(optional: true);

        /// <summary>Represents the Gantt chart row element where the context menu is opened.</summary>
        public ReadOnly<ElementObject?> ChartRowSource => ReadOnly<ElementObject?>(name: "chartRow", optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>Represents the TreeGrid row element where the context menu is opened.</summary>
        public ReadOnly<ElementObject?> GridRowSource => ReadOnly<ElementObject?>(name: "gridRow", optional: true);

        /// <summary>Represents the target DOM element that triggered the context menu.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as ZoomTimelineSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ZoomTimelineSettings")]
    public sealed class ZoomTimelineSettings : JsObject
    {
        /// <summary>Represents the configuration settings for the bottom tier of the timeline.</summary>
        public TimelineTierSettingsModel BottomTier => LiveObject<TimelineTierSettingsModel>(optional: true);

        /// <summary>Represents the current zoom level of the timeline.</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Specifies the width allocated per day in the timeline view.</summary>
        public Property<double> PerDayWidth => Property<double>(optional: true);

        /// <summary>Indicates whether tooltips should be displayed on the timeline.</summary>
        public Property<bool> ShowTooltip => Property<bool>(optional: true);

        /// <summary>Defines the unit size of the timeline in pixels.</summary>
        public Property<double> TimelineUnitSize => Property<double>(optional: true);

        /// <summary>Specifies the timeline view mode (e.g., 'Day', 'Week', 'Month').</summary>
        public Property<FusionGanttTimelineViewMode> TimelineViewMode => Property<FusionGanttTimelineViewMode>(optional: true);

        /// <summary>Represents the configuration settings for the top tier of the timeline.</summary>
        public TimelineTierSettingsModel TopTier => LiveObject<TimelineTierSettingsModel>(optional: true);

        /// <summary>Determines whether the timescale view should be updated after zooming.</summary>
        public Property<bool> UpdateTimescaleView => Property<bool>(optional: true);

        /// <summary>Specifies the starting day of the week (0 for Sunday, 1 for Monday, etc.).</summary>
        public Property<double> WeekStartDay => Property<double>(optional: true);

        /// <summary>Defines the background color for weekends in the timeline.</summary>
        public Property<string> WeekendBackground => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.dataBound.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.dataBound")]
    public sealed class DataBoundEventArgs : JsObject
    {
        /// <summary>Gets isGanttCreated, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsGanttCreated => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DataStateChangeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-treegrid", "DataStateChangeEventArgs")]
    public sealed class DataStateChangeEventArgs : JsObject
    {
        /// <summary>Cancel the row expanding action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the child records for the respective parent row.</summary>
        public LiveObjects<ITreeData> ChildData => LiveObjects<ITreeData>(optional: true);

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
        public HTMLTableRowElement Row => LiveObject<HTMLTableRowElement>(optional: true);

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
    }

    /// <summary>DayMarkers module is used to render event markers, holidays and to highlight the weekend days.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "DayMarkers")]
    public sealed class DayMarkers : JsObject
    {
        /// <summary>To get module name.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Mirrors EJ2's nonworkingDayRender.</summary>
        public NonWorkingDay NonworkingDayRender => LiveObject<NonWorkingDay>();
    }

    /// <summary>Interface for a class DayWorkingTime.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "DayWorkingTimeModel")]
    public sealed class DayWorkingTimeModel : JsObject
    {
        /// <summary>Defines the start time of the working time range for the day.</summary>
        public Property<double?> From => Property<double?>(optional: true);

        /// <summary>Defines the end time of the working time range for the day.</summary>
        public Property<double?> To => Property<double?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class EditDialogFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "EditDialogFieldSettingsModel")]
    public sealed class EditDialogFieldSettingsModel : JsObject
    {
        /// <summary>Specifies the edited column fields to be placed inside the tab.</summary>
        public Property<IReadOnlyList<string>?> Fields => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Defines header text of tab item.</summary>
        public Property<string?> HeaderText => Property<string?>(optional: true);

        /// <summary>Specifies the types of tabs that contain editors for columns.</summary>
        public Property<FusionGanttDialogFieldType?> Type => Property<FusionGanttDialogFieldType?>(optional: true);
    }

    /// <summary>The Edit Module is used to handle editing actions.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Edit")]
    public sealed class Edit : JsObject
    {
        /// <summary>Mirrors EJ2's add.</summary>
        public void Add(Arg<FusionGanttGanttData> record, Arg<IReadOnlyList<FusionGanttGanttData>> totalRecords) => Method([record, totalRecords]);

        /// <summary>Mirrors EJ2's addRowSelectedItem.</summary>
        public IGanttData AddRowSelectedItem => LiveObject<IGanttData>();

        /// <summary>Mirrors EJ2's cellEditModule.</summary>
        public CellEditObject CellEditModule => LiveObject<CellEditObject>();

        /// <summary>Mirrors EJ2's confirmDialog.</summary>
        public Dialog ConfirmDialog => LiveObject<Dialog>();

        /// <summary>Mirrors EJ2's createNewRecord.</summary>
        public MethodResult<FusionGanttGanttData> CreateNewRecord() => Method<FusionGanttGanttData>();

        /// <summary>Method to delete record.</summary>
        public void DeleteRecord(Arg<FusionGanttGanttData> taskDetail) => Method([taskDetail]);

        /// <summary>Method to delete record.</summary>
        public void DeleteRecord(Arg<IReadOnlyList<FusionGanttGanttData>> taskDetail) => Method([taskDetail]);

        /// <summary>Method to delete record.</summary>
        public void DeleteRecord(Arg<double> taskDetail) => Method([taskDetail]);

        /// <summary>Method to delete record.</summary>
        public void DeleteRecord(Arg<IReadOnlyList<double>> taskDetail) => Method([taskDetail]);

        /// <summary>Method to delete record.</summary>
        public void DeleteRecord(Arg<string> taskDetail) => Method([taskDetail]);

        /// <summary>Method to delete record.</summary>
        public void DeleteRecord(Arg<IReadOnlyList<string>> taskDetail) => Method([taskDetail]);

        /// <summary>Mirrors EJ2's deletedRecord.</summary>
        public LiveObjects<IGanttData> DeletedRecord => LiveObjects<IGanttData>();

        /// <summary>indent a selected record.</summary>
        public void Indent() => Method();

        /// <summary>Mirrors EJ2's isAdded.</summary>
        public Property<bool> IsAdded => Property<bool>();

        /// <summary>Mirrors EJ2's isBreakLoop.</summary>
        public Property<bool> IsBreakLoop => Property<bool>();

        /// <summary>Mirrors EJ2's isDialogEditing.</summary>
        public Property<bool> IsDialogEditing => Property<bool>();

        /// <summary>Mirrors EJ2's isFirstCall.</summary>
        public Property<bool> IsFirstCall => Property<bool>();

        /// <summary>Mirrors EJ2's newlyAddedRecordBackup.</summary>
        public IGanttData NewlyAddedRecordBackup => LiveObject<IGanttData>();

        /// <summary>To perform outdent operation for selected row.</summary>
        public void Outdent() => Method();

        /// <summary>Mirrors EJ2's removeFromDataSource.</summary>
        public void RemoveFromDataSource(Arg<IReadOnlyList<string>> deleteRecordIDs) => Method([deleteRecordIDs]);

        /// <summary>Mirrors EJ2's removePredecessorOnDelete.</summary>
        public void RemovePredecessorOnDelete(Arg<FusionGanttGanttData> record) => Method([record]);

        /// <summary>Mirrors EJ2's taskbarEditModule.</summary>
        public TaskbarEdit TaskbarEditModule => LiveObject<TaskbarEdit>();

        /// <summary>Method to update record with new values.</summary>
        public void UpdateRecordByID<TRow>(Arg<TRow> data) => Method([data]);

        /// <summary>To update duration, work, resource unit.</summary>
        public void UpdateResourceRelatedFields(Arg<FusionGanttGanttData> currentData, Arg<string> column) => Method([currentData, column]);

        /// <summary>Method to update TaskID of a gantt record.</summary>
        public void UpdateTaskId(Arg<double> currentId, Arg<double> newId) => Method([currentId, newId]);

        /// <summary>Method to update TaskID of a gantt record.</summary>
        public void UpdateTaskId(Arg<double> currentId, Arg<string> newId) => Method([currentId, newId]);

        /// <summary>Method to update TaskID of a gantt record.</summary>
        public void UpdateTaskId(Arg<string> currentId, Arg<double> newId) => Method([currentId, newId]);

        /// <summary>Method to update TaskID of a gantt record.</summary>
        public void UpdateTaskId(Arg<string> currentId, Arg<string> newId) => Method([currentId, newId]);
    }

    /// <summary>Interface for a class EditSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "EditSettingsModel")]
    public sealed class EditSettingsModel : JsObject
    {
        /// <summary>If allowAdding is set to true, new records can be added to the Gantt.</summary>
        public Property<bool> AllowAdding => Property<bool>(optional: true);

        /// <summary>If allowDeleting is set to true, existing record can be deleted from the Gantt.</summary>
        public Property<bool> AllowDeleting => Property<bool>(optional: true);

        /// <summary>If allowEditing is set to true, values can be updated in the existing record.</summary>
        public Property<bool> AllowEditing => Property<bool>(optional: true);

        /// <summary>If allowNextRowEdit is set as true, editing is continued to next row with keyboard navigation.</summary>
        public Property<bool> AllowNextRowEdit => Property<bool>(optional: true);

        /// <summary>Enable or disable the taskbar editing, such as updating start date, end date, progress and dependency tasks values, through user interaction.</summary>
        public Property<bool> AllowTaskbarEditing => Property<bool>(optional: true);

        /// <summary>Defines edit mode in Gantt.</summary>
        public Property<FusionGanttEditMode> Mode => Property<FusionGanttEditMode>(optional: true);

        /// <summary>Defines the row position for new records.</summary>
        public Property<FusionGanttRowPosition> NewRowPosition => Property<FusionGanttRowPosition>(optional: true);

        /// <summary>If showDeleteConfirmDialog is set to true, a confirmation dialog will be displayed before performing the delete action.</summary>
        public Property<bool> ShowDeleteConfirmDialog => Property<bool>(optional: true);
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

    /// <summary>What EJ2 passes or holds as Gantt.emptyRecordTemplate.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.emptyRecordTemplate")]
    public sealed class EmptyRecordTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>What EJ2 passes or holds as ITaskbarEditedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ITaskbarEditedEventArgs")]
    public sealed class ITaskbarEditedEventArgs : JsObject
    {
        /// <summary>Represents the action type associated with the edit operation.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Specifies whether the event can be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Represents the fields being edited in the taskbar.</summary>
        public ITaskData EditingFields => LiveObject<ITaskData>(optional: true, nullable: true);

        /// <summary>Represents the previous values of the task before editing.</summary>
        public ITaskData PreviousData => LiveObject<ITaskData>(optional: true, nullable: true);

        /// <summary>Specifies the index of the edited task in the data collection.</summary>
        public Property<int> RecordIndex => Property<int>(optional: true);

        /// <summary>Indicates whether the task duration should be rounded off after editing.</summary>
        public Property<bool> RoundOffDuration => Property<bool>(optional: true);

        /// <summary>Specifies the index of the segment being edited (for split tasks).</summary>
        public Property<int> SegmentIndex => Property<int>(optional: true);

        /// <summary>References the target HTML element involved in the edit action.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Indicates the type of taskbar edit action performed (e.g., progress change, resize).</summary>
        public Property<string> TaskBarEditAction => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>References the target HTML element involved in the edit action.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class EventMarker.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "EventMarkerModel")]
    public sealed class EventMarkerModel : JsObject
    {
        /// <summary>Specifies a custom CSS class for the event marker.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Specifies the date or day of the event marker.</summary>
        public WriteOnly<DateTime> DayDate => WriteOnly<DateTime>(name: "day", optional: true);

        /// <summary>Specifies the date or day of the event marker.</summary>
        public WriteOnly<string> Day => WriteOnly<string>(optional: true);

        /// <summary>Specifies the label for the event marker.</summary>
        public Property<string?> Label => Property<string?>(optional: true);

        /// <summary>Vertical offset of the label from the timeline top.</summary>
        public Property<string> Top => Property<string>(optional: true);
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

    /// <summary>Gantt Excel Export module.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ExcelExport")]
    public sealed class ExcelExportObject : JsObject
    {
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

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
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

    /// <summary>Specifies Gantt-chart interfaces.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "IGanttData")]
    public sealed class IGanttData : JsObject
    {
        /// <summary>Represents the child records of the task, which include its subtasks or hierarchical breakdown within the Gantt chart structure.</summary>
        public LiveObjects<IGanttData> ChildRecords => LiveObjects<IGanttData>(optional: true);

        /// <summary>Indicates whether the task is expanded in the Gantt chart view.</summary>
        public Property<bool> Expanded => Property<bool>(optional: true);

        /// <summary>Contains internal properties used for Gantt chart calculations and rendering.</summary>
        public ITaskData GanttProperties => LiveObject<ITaskData>(optional: true);

        /// <summary>Indicates whether the task has child records (subtasks) within its hierarchy.</summary>
        public Property<bool> HasChildRecords => Property<bool>(optional: true);

        /// <summary>Specifies the index position of the task in the data collection.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Represents the indicator values associated with the task (e.g., milestones, custom markers).</summary>
        public LiveObjects<IIndicator> Indicators => LiveObjects<IIndicator>(optional: true);

        /// <summary>Indicates whether the task lies on the critical path.</summary>
        public Property<bool> IsCritical => Property<bool>(optional: true);

        /// <summary>Indicates whether the task is marked for deletion.</summary>
        public Property<bool> IsDelete => Property<bool>(optional: true);

        /// <summary>Specifies the hierarchical level of the task within the Gantt chart structure (e.g., 0 for root tasks, 1 for subtasks).</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Represents the direct parent item of the task.</summary>
        public IParent ParentItem => LiveObject<IParent>(optional: true);

        /// <summary>Specifies the unique identifier of the parent task, used to maintain hierarchy.</summary>
        public Property<string> ParentUniqueID => Property<string>(optional: true);

        /// <summary>Specifies the slack value for a critical path task, representing the amount of time the task can be delayed without affecting the overall project completion date.</summary>
        public WriteOnly<double> SlackNumber => WriteOnly<double>(name: "slack", optional: true);

        /// <summary>Specifies the slack value for a critical path task, representing the amount of time the task can be delayed without affecting the overall project completion date.</summary>
        public WriteOnly<string> Slack => WriteOnly<string>(optional: true);

        /// <summary>Specifies the unique identifier of the task.</summary>
        public Property<string> UniqueID => Property<string>(optional: true);
    }

    /// <summary>The Filter module is used to handle filter action.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Filter")]
    public sealed class Filter : JsObject
    {
        /// <summary>Mirrors EJ2's closeFilterOnContextClick.</summary>
        public void CloseFilterOnContextClick(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>This method is used to destroy the filter module.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's filterMenuElement.</summary>
        public HTMLElement FilterMenuElement => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's filterMenuElement.</summary>
        public ReadOnly<HTMLElement> FilterMenuElementSource => ReadOnly<HTMLElement>(name: "filterMenuElement");
    }

    /// <summary>Interface for a class FilterSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "FilterSettingsModel")]
    public sealed class FilterSettingsModel : JsObject
    {
        /// <summary>Specifies the columns to be filtered at initial rendering of the Gantt.</summary>
        public LiveObjects<PredicateModel> Columns => LiveObjects<PredicateModel>(optional: true);

        /// <summary>Defines the filter types.</summary>
        public Property<FusionGanttFilterHierarchyMode> HierarchyMode => Property<FusionGanttFilterHierarchyMode>(optional: true);

        /// <summary>If ignoreAccent set to true, then filter ignores the diacritic characters or accents while filtering.</summary>
        public Property<bool> IgnoreAccent => Property<bool>(optional: true);

        /// <summary>The operators is used to override the default operators in filter menu.</summary>
        public ICustomOptr Operators => LiveObject<ICustomOptr>(optional: true, nullable: true);

        /// <summary>Defines filter type of Gantt.</summary>
        public Property<FusionGanttFilterType> Type => Property<FusionGanttFilterType>(optional: true);
    }

    /// <summary>Interface for a class GanttColumn.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ColumnModel")]
    public sealed class ColumnModel : JsObject
    {
        /// <summary>If allowEditing set to false, then it disables editing of a particular column.</summary>
        public Property<bool> AllowEditing => Property<bool>(optional: true);

        /// <summary>If allowFiltering set to false, then it disables filtering option and filter bar element of a particular column.</summary>
        public Property<bool> AllowFiltering => Property<bool>(optional: true);

        /// <summary>If allowReordering set to false, then it disables reorder of a particular column.</summary>
        public Property<bool> AllowReordering => Property<bool>(optional: true);

        /// <summary>If allowResizing is set to false, it disables resize option of a particular column.</summary>
        public Property<bool> AllowResizing => Property<bool>(optional: true);

        /// <summary>If allowSorting set to false, then it disables sorting option of a particular column.</summary>
        public Property<bool> AllowSorting => Property<bool>(optional: true);

        /// <summary>Defines the overflow mode for cell content.</summary>
        public Property<FusionGanttClipMode> ClipMode => Property<FusionGanttClipMode>(optional: true);

        /// <summary>If disableHtmlEncode is set to true, it disables HTML encoding for the content of specific column.</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>(optional: true);

        /// <summary>If displayAsCheckBox is set to true, it displays the column value as a check box instead of Boolean value.</summary>
        public Property<bool> DisplayAsCheckBox => Property<bool>(optional: true);

        /// <summary>Defines the type of component used for editing the field.</summary>
        public Property<string> EditType => Property<string>(optional: true);

        /// <summary>Defines the field name of column which is mapped with mapping name of DataSource.</summary>
        public Property<string?> Field => Property<string?>(optional: true);

        /// <summary>Specifies a custom template or UI for filtering within this column, utilizing either string templates or HTML element IDs.</summary>
        public WriteOnly<string> FilterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Determines which side (left, right, or fixed) the column should be frozen on.</summary>
        public Property<FusionGanttFreeze> Freeze => Property<FusionGanttFreeze>(optional: true);

        /// <summary>Defines the header template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string?> HeaderText => Property<string?>(optional: true);

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionGanttPdfHAlign> HeaderTextAlign => Property<FusionGanttPdfHAlign>(optional: true);

        /// <summary>Column visibility can change based on [Media Queries](http://cssmediaqueries.com/what-are-css-media-queries.html).</summary>
        public Property<string?> HideAtMedia => Property<string?>(optional: true);

        /// <summary>Freezes the column if set to true.</summary>
        public Property<bool> IsFrozen => Property<bool>(optional: true);

        /// <summary>If isPrimaryKey is set to true, considers this column as the primary key constraint.</summary>
        public Property<bool> IsPrimaryKey => Property<bool>(optional: true);

        /// <summary>Prevents column reordering when set to true, locking the column into a set position.</summary>
        public Property<bool> LockColumn => Property<bool>(optional: true);

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth", optional: true);

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>(optional: true);

        /// <summary>Defines the minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth", optional: true);

        /// <summary>Defines the minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>(optional: true);

        /// <summary>Decides if the column menu should be available, providing options for column customization.</summary>
        public Property<bool> ShowColumnMenu => Property<bool>(optional: true);

        /// <summary>Defines the column template that renders customized element in each cell of the column.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the alignment of the column in both header and content cells.</summary>
        public Property<FusionGanttPdfHAlign> TextAlign => Property<FusionGanttPdfHAlign>(optional: true);

        /// <summary>If visible is set to false, hides the particular column.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Configures column collection in Gantt.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Column")]
    public sealed class Column : JsObject
    {
        /// <summary>If allowEditing set to false, then it disables editing of a particular column.</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>If allowFiltering set to false, then it disables filtering option and filter bar element of a particular column.</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>If allowReordering set to false, then it disables reorder of a particular column.</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>If allowResizing is set to false, it disables resize option of a particular column.</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>If allowSorting set to false, then it disables sorting option of a particular column.</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>Defines the overflow mode for cell content.</summary>
        public Property<FusionGanttClipMode> ClipMode => Property<FusionGanttClipMode>();

        /// <summary>If disableHtmlEncode is set to true, it disables HTML encoding for the content of specific columns.</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>If displayAsCheckBox is set to true, it displays the column value as a check box instead of Boolean value.</summary>
        public Property<bool> DisplayAsCheckBox => Property<bool>();

        /// <summary>Defines the type of component used for editing the field.</summary>
        public Property<string> EditType => Property<string>();

        /// <summary>Defines the field name of column which is mapped with mapping name of DataSource.</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Specifies a custom template or UI for filtering within this column, utilizing either string templates or HTML element IDs.</summary>
        public WriteOnly<string> FilterTemplate => WriteOnly<string>();

        /// <summary>Indicates the column freeze position.</summary>
        public Property<FusionGanttFreeze> Freeze => Property<FusionGanttFreeze>();

        /// <summary>Defines the header template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string?> HeaderText => Property<string?>();

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionGanttPdfHAlign> HeaderTextAlign => Property<FusionGanttPdfHAlign>();

        /// <summary>Column visibility can change based on [Media Queries](http://cssmediaqueries.com/what-are-css-media-queries.html).</summary>
        public Property<string?> HideAtMedia => Property<string?>();

        /// <summary>Freezes the column if set to true.</summary>
        public Property<bool> IsFrozen => Property<bool>();

        /// <summary>If isPrimaryKey is set to true, considers this column as the primary key constraint.</summary>
        public Property<bool> IsPrimaryKey => Property<bool>();

        /// <summary>Determines whether the column is locked in its current position.</summary>
        public Property<bool> LockColumn => Property<bool>();

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth");

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>();

        /// <summary>Defines the minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth");

        /// <summary>Defines the minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>();

        /// <summary>Disables column menu for the column if set to false.</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Defines the column template that renders customized element in each cell of the column.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Defines the alignment of the column in both header and content cells.</summary>
        public Property<FusionGanttPdfHAlign> TextAlign => Property<FusionGanttPdfHAlign>();

        /// <summary>If visible is set to false, hides the particular column.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();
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

    /// <summary>Interface for a class Holiday.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "HolidayModel")]
    public sealed class HolidayModel : JsObject
    {
        /// <summary>Defines a custom CSS class for styling the holiday marker and label.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Specifies the start date of the holiday.</summary>
        public WriteOnly<DateTime> FromDate => WriteOnly<DateTime>(name: "from", optional: true);

        /// <summary>Specifies the start date of the holiday.</summary>
        public WriteOnly<string> From => WriteOnly<string>(optional: true);

        /// <summary>Defines a label or description for the holiday.</summary>
        public Property<string?> Label => Property<string?>(optional: true);

        /// <summary>Specifies the end date of the holiday.</summary>
        public WriteOnly<DateTime> ToDate => WriteOnly<DateTime>(name: "to", optional: true);

        /// <summary>Specifies the end date of the holiday.</summary>
        public WriteOnly<string> To => WriteOnly<string>(optional: true);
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

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for a class LabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "LabelSettingsModel")]
    public sealed class LabelSettingsModel : JsObject
    {
        /// <summary>Defines left side label of task.</summary>
        public Property<string?> LeftLabel => Property<string?>(optional: true);

        /// <summary>Defines right side label of task.</summary>
        public Property<string?> RightLabel => Property<string?>(optional: true);

        /// <summary>Defines label which is placed inside the taskbar.</summary>
        public Property<string?> TaskLabel => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class LoadingIndicator.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "LoadingIndicatorModel")]
    public sealed class LoadingIndicatorModel : JsObject
    {
        /// <summary>Defines the loading indicator.</summary>
        public Property<FusionGanttIndicatorType> IndicatorType => Property<FusionGanttIndicatorType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.milestoneTemplate.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.milestoneTemplate")]
    public sealed class MilestoneTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>What EJ2 passes or holds as IMouseMoveEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "IMouseMoveEventArgs")]
    public sealed class IMouseMoveEventArgs : JsObject
    {
        /// <summary>Gets column, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseMoveEventArgsColumn Column => LiveObject<IMouseMoveEventArgsColumn>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the timeline date.</summary>
        public Property<DateTime> Date => Property<DateTime>(optional: true);

        /// <summary>Defines the event markers.</summary>
        public EventMarkerModel EventMarkers => LiveObject<EventMarkerModel>(optional: true);

        /// <summary>Defines the indicator.</summary>
        public IIndicator Indicator => LiveObject<IIndicator>(optional: true);

        /// <summary>Gets originalEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public MouseEvent OriginalEvent => LiveObject<MouseEvent>(optional: true);

        /// <summary>Defines the predecessor.</summary>
        public PredecessorTooltip Predecessor => LiveObject<PredecessorTooltip>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ITaskbarClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ITaskbarClickEventArgs")]
    public sealed class ITaskbarClickEventArgs : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the row index of record.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the target element.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the taskbar element.</summary>
        public ElementObject TaskbarElement => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the target element.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);

        /// <summary>Defines the taskbar element.</summary>
        public ReadOnly<ElementObject?> TaskbarElementSource => ReadOnly<ElementObject?>(name: "taskbarElement", optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.parentTaskbarTemplate.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.parentTaskbarTemplate")]
    public sealed class ParentTaskbarTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>What EJ2 passes or holds as PdfColumnHeaderQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PdfColumnHeaderQueryCellInfoEventArgs")]
    public sealed class PdfColumnHeaderQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the PDF grid current cell.</summary>
        public PdfTreeGridCell Cell => LiveObject<PdfTreeGridCell>(optional: true);

        /// <summary>Defines the current cell with column.</summary>
        public ColumnModel Column => LiveObject<ColumnModel>(optional: true);

        /// <summary>Defines the customized string content or image for the header cell.</summary>
        public ITemplateDetails HeaderTemplate => LiveObject<ITemplateDetails>(optional: true);

        /// <summary>Specify the image of the column header cell.</summary>
        public PdfImage Image => LiveObject<PdfImage>(optional: true, nullable: true);

        /// <summary>Defines the style of the current cell.</summary>
        public PdfGanttCellStyle Style => LiveObject<PdfGanttCellStyle>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfExportComplete.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfExportComplete")]
    public sealed class PdfExportCompleteEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PdfQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PdfQueryCellInfoEventArgs")]
    public sealed class PdfQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the current PDF cell.</summary>
        public PdfTreeGridCell Cell => LiveObject<PdfTreeGridCell>(optional: true);

        /// <summary>Defines the column of the current cell.</summary>
        public ColumnModel Column => LiveObject<ColumnModel>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public HyperlinkObject HyperLink => LiveObject<HyperlinkObject>(optional: true);

        /// <summary>Defines the image details.</summary>
        public ImageObject Image => LiveObject<ImageObject>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public PdfGanttCellStyle Style => LiveObject<PdfGanttCellStyle>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo")]
    public sealed class PdfQueryTaskbarInfoEventArgs : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Gets labelSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsLabelSettings LabelSettings => LiveObject<PdfQueryTaskbarInfoEventArgsLabelSettings>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets taskbar, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbar Taskbar => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbar>();

        /// <summary>Gets taskbarTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarTemplate TaskbarTemplate => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarTemplate>();
    }

    /// <summary>What EJ2 passes or holds as PdfQueryTimelineCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PdfQueryTimelineCellInfoEventArgs")]
    public sealed class PdfQueryTimelineCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the timeline cell.</summary>
        public PdfGanttCellStyle TimelineCell => LiveObject<PdfGanttCellStyle>(optional: true);

        /// <summary>Specify the value of the timeline cell.</summary>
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

    /// <summary>What EJ2 passes or holds as IQueryTaskbarInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "IQueryTaskbarInfoEventArgs")]
    public sealed class IQueryTaskbarInfoEventArgs : JsObject
    {
        /// <summary>Specifies the color used for the baseline representation.</summary>
        public ReadOnly<string?> BaselineColor => ReadOnly<string?>(optional: true);

        /// <summary>Represents the Gantt task data associated with the taskbar.</summary>
        public IGanttData Data => LiveObject<IGanttData>();

        /// <summary>Specifies the color of the left-side label.</summary>
        public ReadOnly<string?> LeftLabelColor => ReadOnly<string?>(optional: true);

        /// <summary>Specifies the color used for milestones.</summary>
        public Property<string> MilestoneColor => Property<string>(optional: true);

        /// <summary>Specifies the background color of the progress bar within the taskbar.</summary>
        public Property<string> ProgressBarBgColor => Property<string>(optional: true);

        /// <summary>Specifies the color of the right-side label.</summary>
        public ReadOnly<string?> RightLabelColor => ReadOnly<string?>(optional: true);

        /// <summary>References the row element in which the taskbar is rendered.</summary>
        public ElementObject RowElement => LiveObject<ElementObject>();

        /// <summary>Specifies the color of the task label displayed on the taskbar.</summary>
        public Property<string> TaskLabelColor => Property<string>(optional: true);

        /// <summary>Specifies the background color of the taskbar.</summary>
        public Property<string> TaskbarBgColor => Property<string>(optional: true);

        /// <summary>Specifies the border color of the taskbar.</summary>
        public Property<string> TaskbarBorderColor => Property<string>(optional: true);

        /// <summary>References the taskbar element in the Gantt chart.</summary>
        public ElementObject TaskbarElement => LiveObject<ElementObject>();

        /// <summary>Indicates the type of the taskbar (e.g., task, milestone, baseline).</summary>
        public Property<string> TaskbarType => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>References the row element in which the taskbar is rendered.</summary>
        public ReadOnly<ElementObject> RowElementSource => ReadOnly<ElementObject>(name: "rowElement");

        /// <summary>References the taskbar element in the Gantt chart.</summary>
        public ReadOnly<ElementObject> TaskbarElementSource => ReadOnly<ElementObject>(name: "taskbarElement");
    }

    /// <summary>What EJ2 passes or holds as RecordDoubleClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "RecordDoubleClickEventArgs")]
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
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the row index of record.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the target element.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the cell element.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Specifies mouse or touch event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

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

    /// <summary>Interface for a class ResourceFields.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ResourceFieldsModel")]
    public sealed class ResourceFieldsModel : JsObject
    {
        /// <summary>Specifies the field to map the group of the resource from the resource collection.</summary>
        public Property<string?> Group => Property<string?>(optional: true);

        /// <summary>Specifies the field to map the ID of a resource from the resource collection.</summary>
        public Property<string?> Id => Property<string?>(optional: true);

        /// <summary>Specifies the field to map the name of the resource from the resource collection.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Specifies the field to map the unit of the resource from the resource collection.</summary>
        public Property<string?> Unit => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "RowDataBoundEventArgs")]
    public sealed class RowDataBoundEventArgs : JsObject
    {
        /// <summary>Represents the Gantt row data associated with the row binding event.</summary>
        public IGanttData Data => LiveObject<IGanttData>();

        /// <summary>Defines whether the row should be select or not.</summary>
        public Property<bool> IsSelectable => Property<bool>(optional: true);

        /// <summary>Specifies the row element in the DOM.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the row height.</summary>
        public Property<double> RowHeight => Property<double>(optional: true);

        /// <summary>Gets isPrinting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPrinting => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the row element in the DOM.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowDeselectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "RowDeselectEventArgs")]
    public sealed class RowDeselectEventArgs : JsObject
    {
        /// <summary>Represents the collection of Gantt row data associated with the deselection event.</summary>
        public LiveObjects<IGanttData> Data => LiveObjects<IGanttData>(optional: true);

        /// <summary>Defines whether header checkbox is clicked or not.</summary>
        public Property<bool> IsHeaderCheckboxClicked => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies the DOM element of the row that was selected or deselected.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Specifies the index of the row that was selected or deselected.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for row deselect.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true, nullable: true);

        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the DOM element of the row that was selected or deselected.</summary>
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

        /// <summary>Gets dropRecord, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> DropRecord<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets selectedRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public LiveObjects<HTMLElement> SelectedRow => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Defines the target element from which drag starts.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);

        /// <summary>Gets cloneElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> CloneElementSource => ReadOnly<HTMLElement?>(name: "cloneElement", optional: true);

        /// <summary>Gets dragelement, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> DragelementSource => ReadOnly<HTMLElement?>(name: "dragelement", optional: true);
    }

    /// <summary>Gantt Excel Export module.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "RowDD")]
    public sealed class RowDD : JsObject
    {
        /// <summary>Mirrors EJ2's isTest.</summary>
        public Property<bool> IsTest => Property<bool>();

        /// <summary>Reorder the rows based on given indexes and position.</summary>
        public void ReorderRows(Arg<IReadOnlyList<int>> fromIndexes, Arg<int> toIndex, Arg<string> position) => Method([fromIndexes, toIndex, position]);
    }

    /// <summary>What EJ2 passes or holds as RowSelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "RowSelectEventArgs")]
    public sealed class RowSelectEventArgs : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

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
    [Mirrors("@syncfusion/ej2-gantt", "RowSelectingEventArgs")]
    public sealed class RowSelectingEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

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

    /// <summary>Interface for a class SearchSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "SearchSettingsModel")]
    public sealed class SearchSettingsModel : JsObject
    {
        /// <summary>Specifies the columns to be searched at initial rendering of the Gantt.</summary>
        public Property<IReadOnlyList<string>> Fields => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the search types.</summary>
        public Property<FusionGanttFilterHierarchyMode> HierarchyMode => Property<FusionGanttFilterHierarchyMode>(optional: true);

        /// <summary>If ignoreCase set to true, then search ignores the diacritic characters or accents while filtering.</summary>
        public Property<bool> IgnoreCase => Property<bool>(optional: true);

        /// <summary>A key word for searching the Gantt content.</summary>
        public Property<string> Key => Property<string>(optional: true);

        /// <summary>Defines the operator to search records.</summary>
        public Property<string> Operator => Property<string>(optional: true);
    }

    /// <summary>The Selection module is used to handle cell and row selection.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Selection")]
    public sealed class Selection : JsObject
    {
        /// <summary>Deselects the current selected rows and cells.</summary>
        public void ClearSelection() => Method();

        /// <summary>Mirrors EJ2's enableSelectMultiTouch.</summary>
        public Property<bool> EnableSelectMultiTouch => Property<bool>();

        /// <summary>Mirrors EJ2's endIndex.</summary>
        public Property<int> EndIndex => Property<int>();

        /// <summary>Get the selected records for cell selection.</summary>
        public MethodResult<IReadOnlyList<FusionGanttGanttData>> GetCellSelectedRecords() => Method<IReadOnlyList<FusionGanttGanttData>>();

        /// <summary>Gets the collection of selected records.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetSelectedRecords<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Gets the collection of selected row and cell indexes.</summary>
        public MethodResult<IReadOnlyList<FusionGanttSelectedCell>> GetSelectedRowCellIndexes() => Method<IReadOnlyList<FusionGanttSelectedCell>>();

        /// <summary>Gets the collection of selected row indexes.</summary>
        public MethodResult<IReadOnlyList<int>> GetSelectedRowIndexes() => Method<IReadOnlyList<int>>();

        /// <summary>Gets the collection of selected rows.</summary>
        public LiveObjects<ElementObject> GetSelectedRows() => ReturnedObjects<ElementObject>();

        /// <summary>Mirrors EJ2's isMultiCtrlRequest.</summary>
        public Property<bool> IsMultiCtrlRequest => Property<bool>();

        /// <summary>Mirrors EJ2's isMultiShiftRequest.</summary>
        public Property<bool> IsMultiShiftRequest => Property<bool>();

        /// <summary>Mirrors EJ2's isSelectionFromChart.</summary>
        public Property<bool> IsSelectionFromChart => Property<bool>();

        /// <summary>Selects a cell by given index.</summary>
        public void SelectCell(Arg<FusionGanttIndex> cellIndex, Arg<bool> isToggle) => Method([cellIndex, isToggle]);

        /// <summary>Selects a cell by given index.</summary>
        public void SelectCell(Arg<FusionGanttIndex> cellIndex) => Method([cellIndex]);

        /// <summary>Selects a collection of cells by row and column indexes.</summary>
        public void SelectCells(Arg<IReadOnlyList<FusionGanttSelectedCell>> rowCellIndexes) => Method([rowCellIndexes]);

        /// <summary>Selects a row by given index.</summary>
        public void SelectRow(Arg<int> index, Arg<bool> isToggle, Arg<bool> isPreventFocus) => Method([index, isToggle, isPreventFocus]);

        /// <summary>Selects a row by given index.</summary>
        public void SelectRow(Arg<int> index, Arg<bool> isToggle) => Method([index, isToggle]);

        /// <summary>Selects a row by given index.</summary>
        public void SelectRow(Arg<int> index) => Method([index]);

        /// <summary>Selects a collection of rows by indexes.</summary>
        public void SelectRows(Arg<IReadOnlyList<double>> records) => Method([records]);

        /// <summary>Selects a range of rows from start and end row indexes.</summary>
        public void SelectRowsByRange(Arg<int> startIndex, Arg<int> endIndex) => Method([startIndex, endIndex]);

        /// <summary>Selects a range of rows from start and end row indexes.</summary>
        public void SelectRowsByRange(Arg<int> startIndex) => Method([startIndex]);

        /// <summary>Mirrors EJ2's selectedRowIndex.</summary>
        public Property<int> SelectedRowIndex => Property<int>();

        /// <summary>Mirrors EJ2's selectedRowIndexes.</summary>
        public Property<IReadOnlyList<int>> SelectedRowIndexes => Property<IReadOnlyList<int>>();

        /// <summary>Mirrors EJ2's startIndex.</summary>
        public Property<int> StartIndex => Property<int>();
    }

    /// <summary>Interface for a class SelectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "SelectionSettingsModel")]
    public sealed class SelectionSettingsModel : JsObject
    {
        /// <summary>The cell selection modes are flow and box.</summary>
        public Property<FusionGanttCellSelectionMode> CellSelectionMode => Property<FusionGanttCellSelectionMode>(optional: true);

        /// <summary>If 'enableToggle' set to true, then the user can able to perform toggle for the selected row.</summary>
        public Property<bool> EnableToggle => Property<bool>(optional: true);

        /// <summary>Defines the selection mode for the Gantt.</summary>
        public Property<FusionGanttSelectionMode> Mode => Property<FusionGanttSelectionMode>(optional: true);

        /// <summary>If 'persistSelection' set to true, then the Gantt selection is persisted on all operations.</summary>
        public Property<bool> PersistSelection => Property<bool>(optional: true);

        /// <summary>Defines the selection type for rows or cells.</summary>
        public Property<FusionGanttSelectionType> Type => Property<FusionGanttSelectionType>(optional: true);
    }

    /// <summary>The Sort module is used to handle sorting action.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Sort")]
    public sealed class Sort : JsObject
    {
        /// <summary>Method to clear all sorted columns.</summary>
        public void ClearSorting() => Method();

        /// <summary>To clear sorting for specific column.</summary>
        public void RemoveSortColumn(Arg<Field> columnName) => Method([columnName]);

        /// <summary>Sort a column with given options.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionGanttSortDirection> direction, Arg<bool> isMultiSort) => Method([columnName, direction, isMultiSort]);

        /// <summary>Sort a column with given options.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionGanttSortDirection> direction) => Method([columnName, direction]);
    }

    /// <summary>Interface for a class SortSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "SortSettingsModel")]
    public sealed class SortSettingsModel : JsObject
    {
        /// <summary>If allowUnsort set to false, the user can not get the Tree grid in unsorted state by clicking the sorted column header.</summary>
        public Property<bool> AllowUnsort => Property<bool>(optional: true);

        /// <summary>Specifies the columns to sort by when the Gantt chart is initially rendered.</summary>
        public LiveObjects<SortDescriptorModel> Columns => LiveObjects<SortDescriptorModel>(optional: true);
    }

    /// <summary>Provides information about a Resize event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ResizeEventArgs")]
    public sealed class ResizeEventArgs : JsObject
    {
        /// <summary>Control the resize action whether the resize action happens continuously.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Contains the root element of resizing pane.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Contains the index of resizing pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Contains the corresponding resizing pane.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Contains the root element of resizing pane.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Contains default event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public ReadOnly<HTMLElement?> SeparatorSource => ReadOnly<HTMLElement?>(name: "separator", optional: true);
    }

    /// <summary>What EJ2 passes or holds as ISplitterResizedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ISplitterResizedEventArgs")]
    public sealed class ISplitterResizedEventArgs : JsObject
    {
        /// <summary>Determines whether the resize event can be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Represents the main element associated with the splitter resize event.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains the original event object triggered during resizing.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Indicates the index of the pane(s) being resized.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Represents the collection of pane elements involved in the resize action.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Specifies the size of each pane after resizing, in pixels.</summary>
        public Property<IReadOnlyList<double>> PaneSize => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Represents the separator element between the panes.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Represents the main element associated with the splitter resize event.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Contains the original event object triggered during resizing.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Represents the separator element between the panes.</summary>
        public ReadOnly<HTMLElement?> SeparatorSource => ReadOnly<HTMLElement?>(name: "separator", optional: true);
    }

    /// <summary>Provides information about a Resizing event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ResizingEventArgs")]
    public sealed class ResizingEventArgs : JsObject
    {
        /// <summary>Contains the root element of resizing pane.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Contains the index of resizing pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Contains the corresponding resizing pane.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Contains a pane size when it resizes.</summary>
        public Property<IReadOnlyList<double>> PaneSize => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Contains the root element of resizing pane.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Contains default event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public ReadOnly<HTMLElement?> SeparatorSource => ReadOnly<HTMLElement?>(name: "separator", optional: true);
    }

    /// <summary>Interface for a class SplitterSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "SplitterSettingsModel")]
    public sealed class SplitterSettingsModel : JsObject
    {
        /// <summary>Defines splitter position with respect to column index value.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Defines minimum width of Grid part, splitter can't be moved less than this value on grid side.</summary>
        public Property<string?> Minimum => Property<string?>(optional: true);

        /// <summary>Defines splitter position at initial load, it accepts values in pixels.</summary>
        public Property<string?> Position => Property<string?>(optional: true);

        /// <summary>Defines splitter bar size.</summary>
        public Property<double> SeparatorSize => Property<double>(optional: true);

        /// <summary>Defines predefined view of Gantt.</summary>
        public Property<FusionGanttSplitterView> View => Property<FusionGanttSplitterView>(optional: true);
    }

    /// <summary>Interface for a class TaskFields.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "TaskFieldsModel")]
    public sealed class TaskFieldsModel : JsObject
    {
        /// <summary>To map baseline duration of task from data source.</summary>
        public Property<string> BaselineDuration => Property<string>(optional: true);

        /// <summary>To map baseline end date of task from data source.</summary>
        public Property<string> BaselineEndDate => Property<string>(optional: true);

        /// <summary>To map baseline start date of task from data source.</summary>
        public Property<string> BaselineStartDate => Property<string>(optional: true);

        /// <summary>Maps the calendar field from the data source to assign custom calendars to tasks.</summary>
        public Property<string?> CalendarId => Property<string?>(optional: true);

        /// <summary>To map child of task from data source.</summary>
        public Property<string?> Child => Property<string?>(optional: true);

        /// <summary>Maps the constraint date value from the data source for each task.</summary>
        public Property<string?> ConstraintDate => Property<string?>(optional: true);

        /// <summary>Maps the constraint type value from the data source for each task.</summary>
        public Property<string?> ConstraintType => Property<string?>(optional: true);

        /// <summary>To map custom css class of task from data source.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>To map dependency of task from data source.</summary>
        public Property<string?> Dependency => Property<string?>(optional: true);

        /// <summary>To map duration of task from data source.</summary>
        public Property<string?> Duration => Property<string?>(optional: true);

        /// <summary>To map duration unit of task from data source.</summary>
        public Property<string> DurationUnit => Property<string>(optional: true);

        /// <summary>To map end date of task from data source.</summary>
        public Property<string?> EndDate => Property<string?>(optional: true);

        /// <summary>To map expand status of parent record from data source.</summary>
        public Property<string> ExpandState => Property<string>(optional: true);

        /// <summary>Gets or sets a field name of data object in data source that specifies whether the current record has child records.</summary>
        public Property<string?> HasChildMapping => Property<string?>(optional: true);

        /// <summary>To map id of task from data source.</summary>
        public Property<string?> Id => Property<string?>(optional: true);

        /// <summary>To map indicators of task from data source.</summary>
        public Property<string?> Indicators => Property<string?>(optional: true);

        /// <summary>To map schedule mode of task from data source.</summary>
        public Property<string?> Manual => Property<string?>(optional: true);

        /// <summary>To map milestone of task from data source.</summary>
        public Property<string?> Milestone => Property<string?>(optional: true);

        /// <summary>To map name of task from data source.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>To map notes value of task from data source.</summary>
        public Property<string?> Notes => Property<string?>(optional: true);

        /// <summary>To map parent id of task from data source.</summary>
        public Property<string?> ParentID => Property<string?>(optional: true);

        /// <summary>To map progress of task from data source.</summary>
        public Property<string?> Progress => Property<string?>(optional: true);

        /// <summary>To map assigned resources of task from data source.</summary>
        public Property<string> ResourceInfo => Property<string>(optional: true);

        /// <summary>To map segment id details of a task from data source.</summary>
        public Property<string?> SegmentId => Property<string?>(optional: true);

        /// <summary>To map segments details of a task from data source.</summary>
        public Property<string?> Segments => Property<string?>(optional: true);

        /// <summary>To map start date of task from data source.</summary>
        public Property<string?> StartDate => Property<string?>(optional: true);

        /// <summary>To map taskType value of task from data source.</summary>
        public Property<string?> Type => Property<string?>(optional: true);

        /// <summary>To map work of task from data source.</summary>
        public Property<string?> Work => Property<string?>(optional: true);
    }

    /// <summary>File for handling taskbar editing operation in Gantt.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "TaskbarEdit")]
    public sealed class TaskbarEdit : JsObject
    {
        /// <summary>To calculate duration from start date and end date.</summary>
        public void CalculateDuration(Arg<FusionGanttGanttData> ganttData, Arg<bool> isBaseline) => Method([ganttData, isBaseline]);

        /// <summary>To calculate duration from start date and end date.</summary>
        public void CalculateDuration(Arg<FusionGanttGanttData> ganttData) => Method([ganttData]);

        /// <summary>Mirrors EJ2's calculateEndDate.</summary>
        public void CalculateEndDate(Arg<FusionGanttGanttData> ganttData, Arg<bool> isBaseline) => Method([ganttData, isBaseline]);

        /// <summary>Mirrors EJ2's calculateEndDate.</summary>
        public void CalculateEndDate(Arg<FusionGanttGanttData> ganttData) => Method([ganttData]);

        /// <summary>Mirrors EJ2's connectorSecondAction.</summary>
        public Property<string> ConnectorSecondAction => Property<string>();

        /// <summary>Mirrors EJ2's connectorSecondElement.</summary>
        public ElementObject ConnectorSecondElement => LiveObject<ElementObject>();

        /// <summary>Mirrors EJ2's connectorSecondRecord.</summary>
        public IGanttData ConnectorSecondRecord => LiveObject<IGanttData>();

        /// <summary>Mirrors EJ2's currentItemPrevTop.</summary>
        public Property<double> CurrentItemPrevTop => Property<double>();

        /// <summary>Mirrors EJ2's currentItemTop.</summary>
        public Property<double> CurrentItemTop => Property<double>();

        /// <summary>Mirrors EJ2's dependencyCancel.</summary>
        public Property<bool> DependencyCancel => Property<bool>();

        /// <summary>Mirrors EJ2's dragMouseLeave.</summary>
        public Property<bool> DragMouseLeave => Property<bool>();

        /// <summary>Mirrors EJ2's dragMoveY.</summary>
        public Property<double> DragMoveY => Property<double>();

        /// <summary>Mirrors EJ2's draggedRecordMarginTop.</summary>
        public Property<string> DraggedRecordMarginTop => Property<string>();

        /// <summary>Mirrors EJ2's drawPredecessor.</summary>
        public Property<bool> DrawPredecessor => Property<bool>();

        /// <summary>Mirrors EJ2's ensurePosition.</summary>
        public void EnsurePosition(Arg<IReadOnlyList<FusionGanttGanttData>> draggedRecords, Arg<FusionGanttGanttData> currentRecord) => Method([draggedRecords, currentRecord]);

        /// <summary>Mirrors EJ2's finalPredecessor.</summary>
        public Property<string> FinalPredecessor => Property<string>();

        /// <summary>Mirrors EJ2's fromPredecessorText.</summary>
        public Property<string> FromPredecessorText => Property<string>();

        /// <summary>Mirrors EJ2's getDateByConstraint.</summary>
        public MethodResult<DateTime> GetDateByConstraint(Arg<FusionGanttTaskData> ganttData, Arg<DateTime> date, Arg<bool> validPredecessor) => Method<DateTime>([ganttData, date, validPredecessor]);

        /// <summary>Mirrors EJ2's getDateByConstraint.</summary>
        public MethodResult<DateTime> GetDateByConstraint(Arg<FusionGanttTaskData> ganttData, Arg<DateTime> date) => Method<DateTime>([ganttData, date]);

        /// <summary>Gets task field mappings based on baseline context.</summary>
        public void GetFieldMappings(Arg<bool> isBaseline) => Method([isBaseline]);

        /// <summary>Mirrors EJ2's isMouseDragged.</summary>
        public Property<bool> IsMouseDragged => Property<bool>();

        /// <summary>Mirrors EJ2's leftValue.</summary>
        public Property<double> LeftValue => Property<double>();

        /// <summary>Mirrors EJ2's mouseMoveX.</summary>
        public Property<double> MouseMoveX => Property<double>();

        /// <summary>Mirrors EJ2's mouseMoveY.</summary>
        public Property<double> MouseMoveY => Property<double>();

        /// <summary>Mirrors EJ2's previousIds.</summary>
        public Property<IReadOnlyList<string>> PreviousIds => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's previousItem.</summary>
        public ITaskData PreviousItem => LiveObject<ITaskData>();

        /// <summary>Mirrors EJ2's previousItemProperty.</summary>
        public Property<IReadOnlyList<string>> PreviousItemProperty => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's remove.</summary>
        public MethodResult<DateTime> Remove(Arg<DateTime> date, Arg<string> timezone) => Method<DateTime>([date, timezone]);

        /// <summary>Mirrors EJ2's removeLastBorder.</summary>
        public void RemoveLastBorder(TypedSource<ElementObject> element) => Method([(Arg<ElementObject>)element]);

        /// <summary>Mirrors EJ2's reverse.</summary>
        public MethodResult<DateTime> Reverse(Arg<DateTime> date, Arg<double> fromOffset, Arg<double> toOffset) => Method<DateTime>([date, fromOffset, toOffset]);

        /// <summary>Mirrors EJ2's reverse.</summary>
        public MethodResult<DateTime> Reverse(Arg<DateTime> date, Arg<double> fromOffset, Arg<string> toOffset) => Method<DateTime>([date, fromOffset, toOffset]);

        /// <summary>Mirrors EJ2's reverse.</summary>
        public MethodResult<DateTime> Reverse(Arg<DateTime> date, Arg<string> fromOffset, Arg<double> toOffset) => Method<DateTime>([date, fromOffset, toOffset]);

        /// <summary>Mirrors EJ2's reverse.</summary>
        public MethodResult<DateTime> Reverse(Arg<DateTime> date, Arg<string> fromOffset, Arg<string> toOffset) => Method<DateTime>([date, fromOffset, toOffset]);

        /// <summary>Mirrors EJ2's roundOffDuration.</summary>
        public Property<bool> RoundOffDuration => Property<bool>();

        /// <summary>Mirrors EJ2's segmentIndex.</summary>
        public Property<int> SegmentIndex => Property<int>();

        /// <summary>Mirrors EJ2's sumOfDuration.</summary>
        public MethodResult<double> SumOfDuration(Arg<IReadOnlyList<FusionGanttTaskSegment>> segments) => Method<double>([segments]);

        /// <summary>Mirrors EJ2's taskBarEditAction.</summary>
        public Property<string> TaskBarEditAction => Property<string>();

        /// <summary>Mirrors EJ2's taskBarEditElement.</summary>
        public HTMLElement TaskBarEditElement => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's taskBarEditRecord.</summary>
        public IGanttData TaskBarEditRecord => LiveObject<IGanttData>();

        /// <summary>Mirrors EJ2's taskbarEditedArgs.</summary>
        public ITaskbarEditedEventArgs TaskbarEditedArgs => LiveObject<ITaskbarEditedEventArgs>();

        /// <summary>Mirrors EJ2's timerCount.</summary>
        public Property<int> TimerCount => Property<int>();

        /// <summary>Mirrors EJ2's toPredecessorText.</summary>
        public Property<string> ToPredecessorText => Property<string>();

        /// <summary>Mirrors EJ2's tooltipPositionX.</summary>
        public Property<double> TooltipPositionX => Property<double>();

        /// <summary>Mirrors EJ2's topValue.</summary>
        public Property<double> TopValue => Property<double>();

        /// <summary>Mirrors EJ2's totalDuration.</summary>
        public MethodResult<double> TotalDuration(Arg<IReadOnlyList<FusionGanttTaskSegment>> segments) => Method<double>([segments]);

        /// <summary>Mirrors EJ2's touchEdit.</summary>
        public Property<bool> TouchEdit => Property<bool>();

        /// <summary>Mirrors EJ2's updateSegmentProgress.</summary>
        public void UpdateSegmentProgress(Arg<FusionGanttTaskData> taskData) => Method([taskData]);

        /// <summary>Mirrors EJ2's connectorSecondElement.</summary>
        public ReadOnly<ElementObject> ConnectorSecondElementSource => ReadOnly<ElementObject>(name: "connectorSecondElement");

        /// <summary>Mirrors EJ2's taskBarEditElement.</summary>
        public ReadOnly<HTMLElement> TaskBarEditElementSource => ReadOnly<HTMLElement>(name: "taskBarEditElement");
    }

    /// <summary>What EJ2 passes or holds as Gantt.taskbarTemplate.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.taskbarTemplate")]
    public sealed class TaskbarTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>Interface for a class TimelineSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "TimelineSettingsModel")]
    public sealed class TimelineSettingsModel : JsObject
    {
        /// <summary>Defines bottom tier settings in timeline.</summary>
        public TimelineTierSettingsModel BottomTier => LiveObject<TimelineTierSettingsModel>(optional: true);

        /// <summary>Enables or disables tooltip for timeline cells.</summary>
        public Property<bool> ShowTooltip => Property<bool>(optional: true);

        /// <summary>Enables or disables the display of weekend cells in the Gantt Chart timeline.</summary>
        public Property<bool> ShowWeekend => Property<bool>(optional: true);

        /// <summary>Defines width of timeline cell.</summary>
        public Property<double> TimelineUnitSize => Property<double>(optional: true);

        /// <summary>Defines timeline mode of Gantt header.</summary>
        public Property<FusionGanttTimelineViewMode> TimelineViewMode => Property<FusionGanttTimelineViewMode>(optional: true);

        /// <summary>Defines top tier setting in timeline.</summary>
        public TimelineTierSettingsModel TopTier => LiveObject<TimelineTierSettingsModel>(optional: true);

        /// <summary>Enables or disables timeline auto update on editing action.</summary>
        public Property<bool> UpdateTimescaleView => Property<bool>(optional: true);

        /// <summary>Specifies the end date for the visible timeline rendering in the Gantt chart UI.</summary>
        public WriteOnly<DateTime> ViewEndDateDate => WriteOnly<DateTime>(name: "viewEndDate", optional: true);

        /// <summary>Specifies the end date for the visible timeline rendering in the Gantt chart UI.</summary>
        public WriteOnly<string> ViewEndDate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the start date for the visible timeline rendering in the Gantt chart UI.</summary>
        public WriteOnly<DateTime> ViewStartDateDate => WriteOnly<DateTime>(name: "viewStartDate", optional: true);

        /// <summary>Specifies the start date for the visible timeline rendering in the Gantt chart UI.</summary>
        public WriteOnly<string> ViewStartDate => WriteOnly<string>(optional: true);

        /// <summary>Sets the first day of the week for timeline week calculations and labels.</summary>
        public Property<double> WeekStartDay => Property<double>(optional: true);

        /// <summary>Defines the background color for weekend cells when the timeline shows day-level units (i.e., timelineViewMode is 'Day' or 'Week' and bottomTier.unit is 'Day').</summary>
        public Property<string?> WeekendBackground => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.timelineTemplate.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.timelineTemplate")]
    public sealed class TimelineTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets date, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Date => Property<string>();

        /// <summary>Gets tier, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Tier => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionGanttItemAlign> Align => Property<FusionGanttItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionGanttOverflowOption> Overflow => Property<FusionGanttOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionGanttDisplayMode> ShowTextOn => Property<FusionGanttDisplayMode>(optional: true);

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
        public Property<FusionGanttItemType> Type => Property<FusionGanttItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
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

        /// <summary>Defines the current Event arguments.</summary>
        public ReadOnly<EventObject> OriginalEventSource => ReadOnly<EventObject>(name: "originalEvent");
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>Defines template for baseline tooltip element.</summary>
        public WriteOnly<string> Baseline => WriteOnly<string>(optional: true);

        /// <summary>Defines template for dependency line tooltip.</summary>
        public WriteOnly<string> ConnectorLine => WriteOnly<string>(optional: true);

        /// <summary>Defines tooltip template for taskbar editing action.</summary>
        public WriteOnly<string> Editing => WriteOnly<string>(optional: true);

        /// <summary>Enables or disables tooltip of Gantt element.</summary>
        public Property<bool> ShowTooltip => Property<bool>(optional: true);

        /// <summary>Defines tooltip template for taskbar elements.</summary>
        public WriteOnly<string> Taskbar => WriteOnly<string>(optional: true);

        /// <summary>Defines template for timeLine tooltip element.</summary>
        public WriteOnly<string> Timeline => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as UndoRedo.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "UndoRedo")]
    public sealed class UndoRedo : JsObject
    {
        /// <summary>Mirrors EJ2's getModuleName.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();
    }

    /// <summary>Gantt Virtual Scroll module will handle Virtualization.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "VirtualScroll")]
    public sealed class VirtualScroll : JsObject
    {
    }

    /// <summary>Interface for a class WeekWorkingTime.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "WeekWorkingTimeModel")]
    public sealed class WeekWorkingTimeModel : JsObject
    {
        /// <summary>Defines the day of the week to apply customized working time.</summary>
        public Property<FusionGanttDayOfWeek?> DayOfWeek => Property<FusionGanttDayOfWeek?>(optional: true);

        /// <summary>Defines the time range for each day of the week.</summary>
        public LiveObjects<DayWorkingTimeModel> TimeRange => LiveObjects<DayWorkingTimeModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.column.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.column")]
    public sealed class ActionBeginEventArgsColumn : JsObject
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

        /// <summary>Gets clipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ClipMode => Property<string>();

        /// <summary>Gets disableHtmlEncode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Gets edit, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsColumnEdit Edit => LiveObject<ActionBeginEventArgsColumnEdit>();

        /// <summary>Gets editType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> EditType => Property<string>();

        /// <summary>Gets enableColumnSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Gets enableGroupByFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableGroupByFormat => Property<bool>();

        /// <summary>Gets enableRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Gets field, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Gets filter, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsColumnFilter Filter => LiveObject<ActionBeginEventArgsColumnFilter>();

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
        public ActionBeginEventArgsColumnTemplateOptions TemplateOptions => LiveObject<ActionBeginEventArgsColumnTemplateOptions>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets uid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>Gets valueAccessor, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ValueAccessor() => Method();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.columnObject.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.columnObject")]
    public sealed class ActionBeginEventArgsColumnObject : JsObject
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

        /// <summary>Gets clipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ClipMode => Property<string>();

        /// <summary>Gets disableHtmlEncode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Gets edit, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsColumnObjectEdit Edit => LiveObject<ActionBeginEventArgsColumnObjectEdit>();

        /// <summary>Gets editType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> EditType => Property<string>();

        /// <summary>Gets enableColumnSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Gets enableGroupByFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableGroupByFormat => Property<bool>();

        /// <summary>Gets enableRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Gets field, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Gets filter, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsColumnObjectFilter Filter => LiveObject<ActionBeginEventArgsColumnObjectFilter>();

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
        public ActionBeginEventArgsColumnObjectTemplateOptions TemplateOptions => LiveObject<ActionBeginEventArgsColumnObjectTemplateOptions>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets uid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>Gets valueAccessor, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ValueAccessor() => Method();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.dialogModel.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.dialogModel")]
    public sealed class ActionBeginEventArgsDialogModel : JsObject
    {
        /// <summary>Gets allowDragging, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowDragging => Property<bool>();

        /// <summary>Gets animationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsDialogModelAnimationSettings AnimationSettings => LiveObject<ActionBeginEventArgsDialogModelAnimationSettings>();

        /// <summary>Gets beforeClose, which EJ2 passes here at run time (seen by the probe).</summary>
        public void BeforeClose() => Method();

        /// <summary>Gets close, which EJ2 passes here at run time (seen by the probe).</summary>
        public void Close() => Method();

        /// <summary>Gets closeOnEscape, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> CloseOnEscape => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets header, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Header => Property<string>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets isModal, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsModal => Property<bool>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets open, which EJ2 passes here at run time (seen by the probe).</summary>
        public void Open() => Method();

        /// <summary>Gets position, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsDialogModelPosition Position => LiveObject<ActionBeginEventArgsDialogModelPosition>();

        /// <summary>Gets showCloseIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowCloseIcon => Property<bool>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.foreignKeyData")]
    public sealed class ActionBeginEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.tabModel.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.tabModel")]
    public sealed class ActionBeginEventArgsTabModel : JsObject
    {
        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets swipeMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SwipeMode => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.validationRules.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.validationRules")]
    public sealed class ActionBeginEventArgsValidationRules : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionComplete.column.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionComplete.column")]
    public sealed class ActionCompleteEventArgsColumn : JsObject
    {
        /// <summary>Gets allowEditing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>Gets allowFiltering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>Gets allowReordering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>Gets allowResizing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>Gets allowSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>Gets clipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ClipMode => Property<string>();

        /// <summary>Gets disableHtmlEncode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Gets edit, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsColumnEdit Edit => LiveObject<ActionCompleteEventArgsColumnEdit>();

        /// <summary>Gets editType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> EditType => Property<string>();

        /// <summary>Gets enableColumnSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Gets enableRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Gets field, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Gets filter, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsColumnFilter Filter => LiveObject<ActionCompleteEventArgsColumnFilter>();

        /// <summary>Gets headerText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Gets showColumnMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Gets showInColumnChooser, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowInColumnChooser => Property<bool>();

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

    /// <summary>What EJ2 passes or holds as Gantt.actionComplete.dropRecord.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionComplete.dropRecord")]
    public sealed class ActionCompleteEventArgsDropRecord : JsObject
    {
        /// <summary>Gets Duration, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Duration => Property<double>(name: "Duration");

        /// <summary>Gets TaskID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TaskID => Property<double>(name: "TaskID");

        /// <summary>Gets TaskName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TaskName => Property<string>(name: "TaskName");

        /// <summary>Gets expanded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Expanded => Property<bool>();

        /// <summary>Gets ganttProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsDropRecordGanttProperties GanttProperties => LiveObject<ActionCompleteEventArgsDropRecordGanttProperties>();

        /// <summary>Gets hasChildRecords, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChildRecords => Property<bool>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets taskData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> TaskData<TRow>() => Property<TRow>();

        /// <summary>Gets uniqueID, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueID => Property<string>();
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

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject")]
    public sealed class BeforePdfExportEventArgsGanttObject : JsObject
    {
        /// <summary>Gets allowExcelExport, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowExcelExport => Property<bool>();

        /// <summary>Gets allowFiltering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>Gets allowKeyboard, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowKeyboard => Property<bool>();

        /// <summary>Gets allowParentDependency, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowParentDependency => Property<bool>();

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

        /// <summary>Gets allowTaskbarDragAndDrop, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowTaskbarDragAndDrop => Property<bool>();

        /// <summary>Gets allowTaskbarOverlap, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowTaskbarOverlap => Property<bool>();

        /// <summary>Gets allowUnscheduledTasks, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowUnscheduledTasks => Property<bool>();

        /// <summary>Gets autoCalculateDateScheduling, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AutoCalculateDateScheduling => Property<bool>();

        /// <summary>Gets calendarSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectCalendarSettings CalendarSettings => LiveObject<BeforePdfExportEventArgsGanttObjectCalendarSettings>();

        /// <summary>Gets collapseAllParentTasks, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> CollapseAllParentTasks => Property<bool>();

        /// <summary>Gets connectorLineWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ConnectorLineWidth => Property<double>();

        /// <summary>Gets dataSource, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets disableHtmlEncode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Gets durationUnit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DurationUnit => Property<string>();

        /// <summary>Gets editSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectEditSettings EditSettings => LiveObject<BeforePdfExportEventArgsGanttObjectEditSettings>();

        /// <summary>Gets enableAdaptiveUI, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableAdaptiveUI => Property<bool>();

        /// <summary>Gets enableContextMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableContextMenu => Property<bool>();

        /// <summary>Gets enableCriticalPath, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableCriticalPath => Property<bool>();

        /// <summary>Gets enableHover, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableHover => Property<bool>();

        /// <summary>Gets enableHtmlSanitizer, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Gets enableImmutableMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableImmutableMode => Property<bool>();

        /// <summary>Gets enableMultiTaskbar, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableMultiTaskbar => Property<bool>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enablePredecessorValidation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePredecessorValidation => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets enableTimelineVirtualization, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableTimelineVirtualization => Property<bool>();

        /// <summary>Gets enableUndoRedo, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableUndoRedo => Property<bool>();

        /// <summary>Gets enableVirtualMaskRow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableVirtualMaskRow => Property<bool>();

        /// <summary>Gets enableVirtualization, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableVirtualization => Property<bool>();

        /// <summary>Gets enableWBS, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableWBS => Property<bool>();

        /// <summary>Gets filterSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectFilterSettings FilterSettings => LiveObject<BeforePdfExportEventArgsGanttObjectFilterSettings>();

        /// <summary>Gets frozenColumns, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FrozenColumns => Property<double>();

        /// <summary>Gets gridLines, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GridLines => Property<string>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets highlightWeekends, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HighlightWeekends => Property<bool>();

        /// <summary>Gets includeWeekend, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IncludeWeekend => Property<bool>();

        /// <summary>Gets labelSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectLabelSettings LabelSettings => LiveObject<BeforePdfExportEventArgsGanttObjectLabelSettings>();

        /// <summary>Gets loadChildOnDemand, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> LoadChildOnDemand => Property<bool>();

        /// <summary>Gets loadingIndicator, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectLoadingIndicator LoadingIndicator => LiveObject<BeforePdfExportEventArgsGanttObjectLoadingIndicator>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets projectEndDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ProjectEndDate => Property<string>();

        /// <summary>Gets projectStartDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ProjectStartDate => Property<string>();

        /// <summary>Gets readOnly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

        /// <summary>Gets renderBaseline, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> RenderBaseline => Property<bool>();

        /// <summary>Gets resourceFields, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectResourceFields ResourceFields => LiveObject<BeforePdfExportEventArgsGanttObjectResourceFields>();

        /// <summary>Gets rowHeight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowHeight => Property<double>();

        /// <summary>Gets searchSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectSearchSettings SearchSettings => LiveObject<BeforePdfExportEventArgsGanttObjectSearchSettings>();

        /// <summary>Gets selectedRowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> SelectedRowIndex => Property<int>();

        /// <summary>Gets selectionSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectSelectionSettings SelectionSettings => LiveObject<BeforePdfExportEventArgsGanttObjectSelectionSettings>();

        /// <summary>Gets showColumnMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Gets showOverAllocation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowOverAllocation => Property<bool>();

        /// <summary>Gets sortSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectSortSettings SortSettings => LiveObject<BeforePdfExportEventArgsGanttObjectSortSettings>();

        /// <summary>Gets splitterSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectSplitterSettings SplitterSettings => LiveObject<BeforePdfExportEventArgsGanttObjectSplitterSettings>();

        /// <summary>Gets taskFields, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectTaskFields TaskFields => LiveObject<BeforePdfExportEventArgsGanttObjectTaskFields>();

        /// <summary>Gets taskMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TaskMode => Property<string>();

        /// <summary>Gets taskType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TaskType => Property<string>();

        /// <summary>Gets timelineSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectTimelineSettings TimelineSettings => LiveObject<BeforePdfExportEventArgsGanttObjectTimelineSettings>();

        /// <summary>Gets tooltipSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforePdfExportEventArgsGanttObjectTooltipSettings TooltipSettings => LiveObject<BeforePdfExportEventArgsGanttObjectTooltipSettings>();

        /// <summary>Gets treeColumnIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TreeColumnIndex => Property<int>();

        /// <summary>Gets viewType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ViewType => Property<string>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets workUnit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> WorkUnit => Property<string>();
    }

    /// <summary>Interface for Tooltip event arguments.</summary>
    [Mirrors("@syncfusion/ej2-popups", "TooltipEventArgs")]
    public sealed class TooltipEventArgs : JsObject
    {
        /// <summary>It illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>It is used to denote the Collided Tooltip position.</summary>
        public Property<string> CollidedPosition => Property<string>(optional: true);

        /// <summary>It is used to denote the Tooltip element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>It is used to specify the current event object.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>It is used to denote the current target element where the Tooltip is to be displayed.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>It is used to denote the type of the triggered event.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>It is used to denote the Tooltip element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>It is used to specify the current event object.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>It is used to denote the current target element where the Tooltip is to be displayed.</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
    }

    /// <summary>Interface for a class ProjectCalendar.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ProjectCalendarModel")]
    public sealed class ProjectCalendarModel : JsObject
    {
        /// <summary>Defines a collection of calendar exceptions that override default working behavior.</summary>
        public LiveObjects<CalendarExceptionModel> Exceptions => LiveObjects<CalendarExceptionModel>(optional: true);

        /// <summary>Defines a collection of holiday markers for the project calendar.</summary>
        public LiveObjects<HolidayModel> Holidays => LiveObjects<HolidayModel>(optional: true);

        /// <summary>Defines the default working time range for each day.</summary>
        public LiveObjects<DayWorkingTimeModel> WorkingTime => LiveObjects<DayWorkingTimeModel>(optional: true);
    }

    /// <summary>Interface for a class TaskCalendar.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "TaskCalendarModel")]
    public sealed class TaskCalendarModel : JsObject
    {
        /// <summary>Specifies the unique identifier for the task calendar.</summary>
        public Property<string?> CalendarId => Property<string?>(optional: true);

        /// <summary>Defines a collection of calendar exceptions that override default behavior.</summary>
        public LiveObjects<CalendarExceptionModel> Exceptions => LiveObjects<CalendarExceptionModel>(optional: true);

        /// <summary>Defines a collection of visual holiday markers.</summary>
        public LiveObjects<HolidayModel> Holidays => LiveObjects<HolidayModel>(optional: true);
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

    /// <summary>What EJ2 passes or holds as Gantt.CellEditArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.CellEditArgs.foreignKeyData")]
    public sealed class CellEditArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.CellEditArgs.validationRules.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.CellEditArgs.validationRules")]
    public sealed class CellEditArgsValidationRules : JsObject
    {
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
        public Property<FusionGanttClipMode> ClipMode => Property<FusionGanttClipMode>();

        /// <summary>commands provides an option to display command buttons in every cell.</summary>
        public LiveObjects<CommandModel> Commands => LiveObjects<CommandModel>(nullable: true);

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public WriteOnly<FusionGanttDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionGanttDataResult<TRow>>(name: "dataSource");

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
        public Property<FusionGanttFreeze> Freeze => Property<FusionGanttFreeze>();

        /// <summary>Defines the header template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string?> HeaderText => Property<string?>();

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionGanttPdfHAlign?> HeaderTextAlign => Property<FusionGanttPdfHAlign?>();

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
        public Property<FusionGanttPdfHAlign> TextAlign => Property<FusionGanttPdfHAlign>();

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

    /// <summary>What EJ2 passes or holds as Gantt.CellSaveArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.CellSaveArgs.foreignKeyData")]
    public sealed class CellSaveArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.CellSaveArgs.validationRules.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.CellSaveArgs.validationRules")]
    public sealed class CellSaveArgsValidationRules : JsObject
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

    /// <summary>What EJ2 passes or holds as Gantt.CellSelectEventArgs.previousRowCellIndex.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.CellSelectEventArgs.previousRowCellIndex")]
    public sealed class CellSelectEventArgsPreviousRowCellIndex : JsObject
    {
        /// <summary>Gets cellIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CellIndex => Property<int>();

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.CellSelectEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.CellSelectEventArgs.foreignKeyData")]
    public sealed class CellSelectEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.CellSelectingEventArgs.previousRowCellIndex.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.CellSelectingEventArgs.previousRowCellIndex")]
    public sealed class CellSelectingEventArgsPreviousRowCellIndex : JsObject
    {
        /// <summary>Gets cellIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> CellIndex => Property<int>();

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.CellSelectingEventArgs.foreignKeyData.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.CellSelectingEventArgs.foreignKeyData")]
    public sealed class CellSelectingEventArgsForeignKeyData : JsObject
    {
    }

    /// <summary>The DOM Node interface is an abstract base class upon which many other DOM API objects are based, thus letting those object types be used similarly and often interchangeably.</summary>
    [Mirrors("lib.dom", "Node")]
    public sealed class Node : JsObject
    {
        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The textContent property of the Node interface represents the text content of the node and its descendants.</summary>
        public Property<string?> TextContent => Property<string?>();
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

        /// <summary>returns particular cell element.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>returns particular row element.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);
    }

    /// <summary>Interface for a class TimelineTierSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "TimelineTierSettingsModel")]
    public sealed class TimelineTierSettingsModel : JsObject
    {
        /// <summary>Defines number of timeline units combined for single cell.</summary>
        public Property<int> Count => Property<int>(optional: true);

        /// <summary>Defines timeline cell format.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Defines timeline mode of Gantt header.</summary>
        public Property<FusionGanttTimelineViewMode> Unit => Property<FusionGanttTimelineViewMode>(optional: true);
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

    /// <summary>What EJ2 passes or holds as NonWorkingDay.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "NonWorkingDay")]
    public sealed class NonWorkingDay : JsObject
    {
        /// <summary>Mirrors EJ2's nonworkingContainer.</summary>
        public HTMLElement NonworkingContainer => LiveObject<HTMLElement>();

        /// <summary>Method to remove containers of holiday and weekend.</summary>
        public void RemoveContainers() => Method();

        /// <summary>Mirrors EJ2's nonworkingContainer.</summary>
        public ReadOnly<HTMLElement> NonworkingContainerSource => ReadOnly<HTMLElement>(name: "nonworkingContainer");
    }

    /// <summary>To handle cell edit action on default columns and custom columns.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "CellEdit")]
    public sealed class CellEditObject : JsObject
    {
        /// <summary>Mirrors EJ2's currentEditedRowData.</summary>
        public IGanttData CurrentEditedRowData => LiveObject<IGanttData>();

        /// <summary>Mirrors EJ2's editedColumn.</summary>
        public ColumnModel EditedColumn => LiveObject<ColumnModel>();

        /// <summary>Mirrors EJ2's isResourceCellEdited.</summary>
        public Property<bool> IsResourceCellEdited => Property<bool>();

        /// <summary>Mirrors EJ2's validateEndDateWithSegments.</summary>
        public MethodResult<IReadOnlyList<FusionGanttTaskSegment>> ValidateEndDateWithSegments(Arg<FusionGanttTaskData> ganttProp) => Method<IReadOnlyList<FusionGanttTaskSegment>>([ganttProp]);
    }

    /// <summary>Represents the dialog component that displays the information and get input from the user.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Dialog")]
    public sealed class Dialog : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Specifies the value whether the dialog component can be dragged by the end-user.</summary>
        public Property<bool> AllowDragging => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Specifies the animation settings of the dialog component.</summary>
        public AnimationSettingsModel AnimationSettings => LiveObject<AnimationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Event triggers before the dialog is closed.</summary>
        public Event<BeforeCloseEventArgs> BeforeClose => Event<BeforeCloseEventArgs>();

        /// <summary>Event triggers when the dialog is being opened.</summary>
        public Event<BeforeOpenEventArgs> BeforeOpen => Event<BeforeOpenEventArgs>();

        /// <summary>Event triggers before sanitize the value.</summary>
        public Event<BeforeSanitizeHtmlArgs> BeforeSanitizeHtml => Event<BeforeSanitizeHtmlArgs>();

        /// <summary>Configures the action buttons that contains button properties with primary attributes and click events.</summary>
        public LiveObjects<ButtonPropsModel> Buttons => LiveObjects<ButtonPropsModel>();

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
        public HTMLElement Element => LiveObject<HTMLElement>();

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
        public MethodResult<FusionGanttDialogDimension> GetDimension() => Method<FusionGanttDialogDimension>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Specifies the value that can be displayed in the dialog's title area that can be configured with plain text or HTML elements.</summary>
        public WriteOnly<string> Header => WriteOnly<string>();

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Closes the dialog if it is in visible state.</summary>
        public void Hide(TypedSource<EventObject?> @event) => Method([(Arg<EventObject?>)@event]);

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

        /// <summary>Specifies the value where the dialog can be positioned within the document or target.</summary>
        public PositionDataModel Position => LiveObject<PositionDataModel>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Refreshes the dialog's position when the user changes its header and footer height/width dynamically.</summary>
        public void RefreshPosition() => Method();

        /// <summary>Specifies the resize handles direction in the dialog component that can be resized by the end-user.</summary>
        public Property<IReadOnlyList<FusionGanttResizeHandles>> ResizeHandles => Property<IReadOnlyList<FusionGanttResizeHandles>>();

        /// <summary>Mirrors EJ2's sanitizeHelper.</summary>
        public MethodResult<string> SanitizeHelper(Arg<string> value) => Method<string>([value]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Opens the dialog if it is in hidden state.</summary>
        public void Show(Arg<bool> isFullScreen) => Method([isFullScreen]);

        /// <summary>Opens the dialog if it is in hidden state.</summary>
        public void Show() => Method();

        /// <summary>Specifies the value that represents whether the close icon is shown in the dialog component.</summary>
        public Property<bool> ShowCloseIcon => Property<bool>();

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public Property<string?> Target => Property<string?>();

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", nullable: true);

        /// <summary>Specifies the value that represents whether the dialog component is visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another component.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target");
    }

    /// <summary>What EJ2 passes or holds as ITaskData.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ITaskData")]
    public sealed class ITaskData : JsObject
    {
        /// <summary>Defines the auto scheduled task's duration.</summary>
        public Property<double> AutoDuration => Property<double>(optional: true);

        /// <summary>Defines the auto scheduled task's end date.</summary>
        public Property<DateTime> AutoEndDate => Property<DateTime>(optional: true);

        /// <summary>Defines the auto scheduled task's left.</summary>
        public Property<double> AutoLeft => Property<double>(optional: true);

        /// <summary>Defines the auto scheduled task's start date.</summary>
        public Property<DateTime> AutoStartDate => Property<DateTime>(optional: true);

        /// <summary>Defines the auto scheduled task's width.</summary>
        public Property<double> AutoWidth => Property<double>(optional: true);

        /// <summary>Defines the duration of the baseline.</summary>
        public Property<double> BaselineDuration => Property<double>(optional: true);

        /// <summary>Defines the baseline enddate of task.</summary>
        public Property<DateTime> BaselineEndDate => Property<DateTime>(optional: true);

        /// <summary>Defines the baselineleft of task.</summary>
        public Property<double> BaselineLeft => Property<double>(optional: true);

        /// <summary>Defines the baseline startdate of task.</summary>
        public Property<DateTime> BaselineStartDate => Property<DateTime>(optional: true);

        /// <summary>Defines the baseline width of task.</summary>
        public Property<double> BaselineWidth => Property<double>(optional: true);

        /// <summary>Provides the calendar context used for task scheduling, including working hours, holidays, and overrides.</summary>
        public CalendarContext CalendarContext => LiveObject<CalendarContext>(optional: true);

        /// <summary>Identifies the calendar configuration to be used for this task, linking it to a specific calendar definition (e.g., project-level or resource-specific calendar).</summary>
        public Property<string> CalendarId => Property<string>(optional: true);

        /// <summary>Defines the constraint date of the task.</summary>
        public Property<DateTime> ConstraintDate => Property<DateTime>(optional: true);

        /// <summary>Defines the constraint type of the task.</summary>
        public Property<FusionGanttConstraintType> ConstraintType => Property<FusionGanttConstraintType>(optional: true);

        /// <summary>Defines the css class of task.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines the duration of task.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Defines the duration unit of task.</summary>
        public Property<string> DurationUnit => Property<string>(optional: true);

        /// <summary>Defines overlap index.</summary>
        public Property<int> EOverlapIndex => Property<int>(optional: true);

        /// <summary>Defines whether overlapped with other taskbar or not.</summary>
        public Property<bool> EOverlapped => Property<bool>(optional: true);

        /// <summary>Defines the end date of task.</summary>
        public Property<DateTime> EndDate => Property<DateTime>(optional: true);

        /// <summary>Defines the indicators of task.</summary>
        public LiveObjects<IIndicator> Indicators => LiveObjects<IIndicator>(optional: true);

        /// <summary>Defines the task is auto schedule-able or not.</summary>
        public Property<bool> IsAutoSchedule => Property<bool>(optional: true);

        /// <summary>Defines the critical path of task.</summary>
        public Property<bool> IsCritical => Property<bool>(optional: true);

        /// <summary>Defines the task is milestone or not.</summary>
        public Property<bool> IsMilestone => Property<bool>(optional: true);

        /// <summary>Defines the left of task.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Defines the notes of task.</summary>
        public Property<string> Notes => Property<string>(optional: true);

        /// <summary>Defines the parent id of task.</summary>
        public Property<string> ParentId => Property<string>(optional: true);

        /// <summary>Defines the predecessor of task.</summary>
        public LiveObjects<IPredecessor> Predecessor => LiveObjects<IPredecessor>(optional: true);

        /// <summary>Defines the progress of task.</summary>
        public Property<double> Progress => Property<double>(optional: true);

        /// <summary>Defines the progress width of task.</summary>
        public Property<double> ProgressWidth => Property<double>(optional: true);

        /// <summary>Defines the resource names of task.</summary>
        public Property<string> ResourceNames => Property<string>(optional: true);

        /// <summary>It have taskId for ProjectView and uniqueID for resourceView.</summary>
        public Property<string> RowUniqueID => Property<string>(optional: true);

        /// <summary>Defines task segments, which represent portions of a task split into smaller, manageable intervals for better scheduling and tracking.</summary>
        public LiveObjects<ITaskSegment> Segments => LiveObjects<ITaskSegment>(optional: true);

        /// <summary>Defines shared task unique ids.</summary>
        public Property<IReadOnlyList<string>> SharedTaskUniqueIds => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the slack value for a critical path task, representing the amount of time the task can be delayed without impacting the overall project schedule.</summary>
        public WriteOnly<double> SlackNumber => WriteOnly<double>(name: "slack", optional: true);

        /// <summary>Defines the slack value for a critical path task, representing the amount of time the task can be delayed without impacting the overall project schedule.</summary>
        public WriteOnly<string> Slack => WriteOnly<string>(optional: true);

        /// <summary>Defines the start date of task.</summary>
        public Property<DateTime> StartDate => Property<DateTime>(optional: true);

        /// <summary>Defines the id of task.</summary>
        public Property<string> TaskId => Property<string>(optional: true);

        /// <summary>Defines the name of task.</summary>
        public Property<string> TaskName => Property<string>(optional: true);

        /// <summary>Defines task type.</summary>
        public Property<FusionGanttTaskType> TaskType => Property<FusionGanttTaskType>(optional: true);

        /// <summary>Defines the total duration of task.</summary>
        public Property<double> TotalDuration => Property<double>(optional: true);

        /// <summary>Defines the total progress of task.</summary>
        public Property<double> TotalProgress => Property<double>(optional: true);

        /// <summary>Defines the unique id of task.</summary>
        public Property<string> UniqueID => Property<string>(optional: true);

        /// <summary>Defines the WBS (Work Breakdown Structure) code for each task, providing a unique identifier that organizes tasks hierarchically for better project visibility and management.</summary>
        public Property<string> WbsCode => Property<string>(optional: true);

        /// <summary>Defines the WBS predecessor code for each task, indicating its preceding task in the hierarchy to establish dependencies and maintain proper sequencing in project planning.</summary>
        public Property<string> WbsPredecessor => Property<string>(optional: true);

        /// <summary>Defines the width of task.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Defines the work of the task.</summary>
        public Property<double> Work => Property<double>(optional: true);

        /// <summary>Defines work timeline ranges.</summary>
        public LiveObjects<IWorkTimelineRanges> WorkTimelineRanges => LiveObjects<IWorkTimelineRanges>(optional: true);

        /// <summary>Defines the work unit of task.</summary>
        public Property<string> WorkUnit => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance")]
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

        /// <summary>Gets currentViewData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> CurrentViewData<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets dataSource, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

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

        /// <summary>Gets enableHeaderFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableHeaderFocus => Property<bool>();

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

        /// <summary>Gets rowHeight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RowHeight => Property<double>();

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

    /// <summary>What EJ2 passes or holds as Gantt.ExcelHeaderQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelHeaderQueryCellInfoEventArgs.cell")]
    public sealed class ExcelHeaderQueryCellInfoEventArgsCell : JsObject
    {
        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelHeaderQueryCellInfoEventArgs.gridCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelHeaderQueryCellInfoEventArgs.gridCell")]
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
        public Property<FusionGanttExcelHAlign> HAlign => Property<FusionGanttExcelHAlign>(optional: true);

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
        public Property<FusionGanttExcelVAlign> VAlign => Property<FusionGanttExcelVAlign>(optional: true);

        /// <summary>Defines the wrapText for cell style.</summary>
        public Property<bool> WrapText => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelQueryCellInfoEventArgs.cell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelQueryCellInfoEventArgs.cell")]
    public sealed class ExcelQueryCellInfoEventArgsCell : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as IIndicator.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "IIndicator")]
    public sealed class IIndicator : JsObject
    {
        /// <summary>Contains the Base64-encoded image used for the indicator in PDF export.</summary>
        public Property<string> Base64 => Property<string>(optional: true);

        /// <summary>Specifies the date associated with the indicator.</summary>
        public WriteOnly<DateTime> DateDate => WriteOnly<DateTime>(name: "date", optional: true);

        /// <summary>Specifies the date associated with the indicator.</summary>
        public WriteOnly<string> Date => WriteOnly<string>(optional: true);

        /// <summary>Defines the CSS class for the indicator icon.</summary>
        public Property<string> IconClass => Property<string>(optional: true);

        /// <summary>Represents the name or label of the indicator.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the tooltip text displayed for the indicator.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IParent.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "IParent")]
    public sealed class IParent : JsObject
    {
        /// <summary>Indicates whether the parent task is expanded in the Gantt chart view.</summary>
        public Property<bool> Expanded => Property<bool>(optional: true);

        /// <summary>Specifies the index position of the parent task in the data collection.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Specifies the hierarchical level of the parent task within the Gantt chart structure.</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Represents the task ID of the parent task.</summary>
        public Property<string> TaskId => Property<string>(optional: true);

        /// <summary>Represents the unique identifier of the parent task.</summary>
        public Property<string> UniqueID => Property<string>(optional: true);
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

    /// <summary>What EJ2 passes or holds as ICustomOptr.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ICustomOptr")]
    public sealed class ICustomOptr : JsObject
    {
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.IMouseMoveEventArgs.column.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.IMouseMoveEventArgs.column")]
    public sealed class IMouseMoveEventArgsColumn : JsObject
    {
        /// <summary>Gets allowEditing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>Gets allowFiltering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowFiltering => Property<bool>();

        /// <summary>Gets allowReordering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>Gets allowResizing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>Gets allowSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>Gets clipMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ClipMode => Property<string>(optional: true);

        /// <summary>Gets disableHtmlEncode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Gets edit, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseMoveEventArgsColumnEdit Edit => LiveObject<IMouseMoveEventArgsColumnEdit>();

        /// <summary>Gets editType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> EditType => Property<string>();

        /// <summary>Gets enableColumnSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableColumnSpan => Property<bool>();

        /// <summary>Gets enableRowSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRowSpan => Property<bool>();

        /// <summary>Gets field, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Field => Property<string>();

        /// <summary>Gets filter, which EJ2 passes here at run time (seen by the probe).</summary>
        public IMouseMoveEventArgsColumnFilter Filter => LiveObject<IMouseMoveEventArgsColumnFilter>();

        /// <summary>Gets headerText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Gets isPrimaryKey, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPrimaryKey => Property<bool>(optional: true);

        /// <summary>Gets showColumnMenu, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowColumnMenu => Property<bool>();

        /// <summary>Gets showInColumnChooser, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowInColumnChooser => Property<bool>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets uid, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Uid => Property<string>();

        /// <summary>Gets valueAccessor, which EJ2 passes here at run time (seen by the probe).</summary>
        public void ValueAccessor() => Method();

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

    /// <summary>What EJ2 passes or holds as PredecessorTooltip.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PredecessorTooltip")]
    public sealed class PredecessorTooltip : JsObject
    {
        /// <summary>Represents the ID of the predecessor's source task.</summary>
        public Property<string> FromId => Property<string>(optional: true);

        /// <summary>Specifies the name of the predecessor's source task.</summary>
        public Property<string> FromName => Property<string>(optional: true);

        /// <summary>Defines the display text for the link type.</summary>
        public Property<string> LinkText => Property<string>(optional: true);

        /// <summary>Indicates the type of link between tasks (e.g., 'Finish-to-Start', 'Start-to-Start').</summary>
        public Property<string> LinkType => Property<string>(optional: true);

        /// <summary>Represents the offset value applied to the predecessor link.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Contains the formatted offset value as a string.</summary>
        public Property<string> OffsetString => Property<string>(optional: true);

        /// <summary>Specifies the unit of the offset (e.g., days, hours).</summary>
        public Property<string> OffsetUnit => Property<string>(optional: true);

        /// <summary>Represents the ID of the predecessor's target task.</summary>
        public Property<string> ToId => Property<string>(optional: true);

        /// <summary>Specifies the name of the predecessor's target task.</summary>
        public Property<string> ToName => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfTreeGridCell.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PdfTreeGridCell")]
    public sealed class PdfTreeGridCell : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ITemplateDetails.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ITemplateDetails")]
    public sealed class ITemplateDetails : JsObject
    {
        /// <summary>Defines the appearance customization details of the template content.</summary>
        public PdfGanttFontStyle FontStyle => LiveObject<PdfGanttFontStyle>(optional: true);

        /// <summary>Specifies the images used in the template content.</summary>
        public LiveObjects<ImageObject> Image => LiveObjects<ImageObject>(optional: true);

        /// <summary>Defines the value of template content.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>PdfImage class represents the base class for images and provides functionality for the 'PdfBitmap' class.</summary>
    [Mirrors("@syncfusion/ej2-pdf-export", "PdfImage")]
    public sealed class PdfImage : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfGanttCellStyle.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PdfGanttCellStyle")]
    public sealed class PdfGanttCellStyle : JsObject
    {
        /// <summary>Defines the background color of the cell.</summary>
        public PdfColor BackgroundColor => LiveObject<PdfColor>(optional: true);

        /// <summary>Defines the border color of the cell.</summary>
        public PdfColor BorderColor => LiveObject<PdfColor>(optional: true);

        /// <summary>Defines the cell borders.</summary>
        public PdfBorders Borders => LiveObject<PdfBorders>(optional: true);

        /// <summary>Defines the fontBrush.</summary>
        public PdfColor FontBrush => LiveObject<PdfColor>(optional: true);

        /// <summary>Defines the font color.</summary>
        public PdfColor FontColor => LiveObject<PdfColor>(optional: true);

        /// <summary>Defines the fontFamily.</summary>
        public Property<FusionGanttPdfFontFamily> FontFamily => Property<FusionGanttPdfFontFamily>(optional: true);

        /// <summary>Defines the font size.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the font style.</summary>
        public Property<FusionGanttPdfFontStyle> FontStyle => Property<FusionGanttPdfFontStyle>(optional: true);

        /// <summary>Defines the format of the cell value.</summary>
        public PdfStringFormat Format => LiveObject<PdfStringFormat>(optional: true);

        /// <summary>Defines the cell padding.</summary>
        public PdfPaddings Padding => LiveObject<PdfPaddings>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Hyperlink.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Hyperlink")]
    public sealed class HyperlinkObject : JsObject
    {
        /// <summary>Defines the display text for hyperlink.</summary>
        public Property<string> DisplayText => Property<string>(optional: true);

        /// <summary>Defines the Url for hyperlink.</summary>
        public Property<string> Target => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Image.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Image")]
    public sealed class ImageObject : JsObject
    {
        /// <summary>Defines the base 64 string for image.</summary>
        public Property<string> Base64 => Property<string>();

        /// <summary>Defines the height for the image.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the height for the image.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.labelSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.labelSettings")]
    public sealed class PdfQueryTaskbarInfoEventArgsLabelSettings : JsObject
    {
        /// <summary>Gets leftLabel, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsLabelSettingsLeftLabel LeftLabel => LiveObject<PdfQueryTaskbarInfoEventArgsLabelSettingsLeftLabel>();

        /// <summary>Gets rightLabel, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsLabelSettingsRightLabel RightLabel => LiveObject<PdfQueryTaskbarInfoEventArgsLabelSettingsRightLabel>();

        /// <summary>Gets taskLabel, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsLabelSettingsTaskLabel TaskLabel => LiveObject<PdfQueryTaskbarInfoEventArgsLabelSettingsTaskLabel>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbar : JsObject
    {
        /// <summary>Gets baselineBorderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarBaselineBorderColor BaselineBorderColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarBaselineBorderColor>();

        /// <summary>Gets baselineColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarBaselineColor BaselineColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarBaselineColor>();

        /// <summary>Gets manualChildBackground, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarManualChildBackground ManualChildBackground => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarManualChildBackground>();

        /// <summary>Gets manualChildBorder, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarManualChildBorder ManualChildBorder => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarManualChildBorder>();

        /// <summary>Gets manualChildProgress, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarManualChildProgress ManualChildProgress => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarManualChildProgress>();

        /// <summary>Gets manualLineColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarManualLineColor ManualLineColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarManualLineColor>();

        /// <summary>Gets manualParentBackground, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarManualParentBackground ManualParentBackground => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarManualParentBackground>();

        /// <summary>Gets manualParentBorder, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarManualParentBorder ManualParentBorder => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarManualParentBorder>();

        /// <summary>Gets manualParentProgress, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarManualParentProgress ManualParentProgress => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarManualParentProgress>();

        /// <summary>Gets milestoneColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarMilestoneColor MilestoneColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarMilestoneColor>();

        /// <summary>Gets progressColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarProgressColor ProgressColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarProgressColor>();

        /// <summary>Gets progressFontColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarProgressFontColor ProgressFontColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarProgressFontColor>();

        /// <summary>Gets splitLineBackground, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarSplitLineBackground SplitLineBackground => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarSplitLineBackground>();

        /// <summary>Gets taskBorderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarTaskBorderColor TaskBorderColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarTaskBorderColor>();

        /// <summary>Gets taskColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarTaskColor TaskColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarTaskColor>();

        /// <summary>Gets unscheduledTaskBarColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarUnscheduledTaskBarColor UnscheduledTaskBarColor => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarUnscheduledTaskBarColor>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbarTemplate.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbarTemplate")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarTemplate : JsObject
    {
        /// <summary>Gets fontStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public PdfQueryTaskbarInfoEventArgsTaskbarTemplateFontStyle FontStyle => LiveObject<PdfQueryTaskbarInfoEventArgsTaskbarTemplateFontStyle>();
    }

    /// <summary>What EJ2 passes or holds as Gantt.RowDragEventArgs.originalEvent.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.RowDragEventArgs.originalEvent")]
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

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
    }

    /// <summary>Interface for a class SortDescriptor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "SortDescriptorModel")]
    public sealed class SortDescriptorModel : JsObject
    {
        /// <summary>Defines the direction of the sort operation.</summary>
        public Property<FusionGanttSortDirection?> Direction => Property<FusionGanttSortDirection?>(optional: true);

        /// <summary>Defines the field (column) name to sort by.</summary>
        public Property<string> Field => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.column.edit.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.column.edit")]
    public sealed class ActionBeginEventArgsColumnEdit : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.column.filter.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.column.filter")]
    public sealed class ActionBeginEventArgsColumnFilter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.column.templateOptions.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.column.templateOptions")]
    public sealed class ActionBeginEventArgsColumnTemplateOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.columnObject.edit.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.columnObject.edit")]
    public sealed class ActionBeginEventArgsColumnObjectEdit : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.columnObject.filter.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.columnObject.filter")]
    public sealed class ActionBeginEventArgsColumnObjectFilter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.columnObject.templateOptions.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.columnObject.templateOptions")]
    public sealed class ActionBeginEventArgsColumnObjectTemplateOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.dialogModel.animationSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.dialogModel.animationSettings")]
    public sealed class ActionBeginEventArgsDialogModelAnimationSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionBegin.dialogModel.position.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionBegin.dialogModel.position")]
    public sealed class ActionBeginEventArgsDialogModelPosition : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionComplete.column.edit.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionComplete.column.edit")]
    public sealed class ActionCompleteEventArgsColumnEdit : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionComplete.column.filter.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionComplete.column.filter")]
    public sealed class ActionCompleteEventArgsColumnFilter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.actionComplete.dropRecord.ganttProperties.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.actionComplete.dropRecord.ganttProperties")]
    public sealed class ActionCompleteEventArgsDropRecordGanttProperties : JsObject
    {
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

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.calendarSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.calendarSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectCalendarSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.editSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.editSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectEditSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.filterSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.filterSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectFilterSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.labelSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.labelSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectLabelSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.loadingIndicator.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.loadingIndicator")]
    public sealed class BeforePdfExportEventArgsGanttObjectLoadingIndicator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.resourceFields.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.resourceFields")]
    public sealed class BeforePdfExportEventArgsGanttObjectResourceFields : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.searchSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.searchSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectSearchSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.selectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.selectionSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectSelectionSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.sortSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.sortSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectSortSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.splitterSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.splitterSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectSplitterSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.taskFields.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.taskFields")]
    public sealed class BeforePdfExportEventArgsGanttObjectTaskFields : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.timelineSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.timelineSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectTimelineSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.beforePdfExport.ganttObject.tooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.beforePdfExport.ganttObject.tooltipSettings")]
    public sealed class BeforePdfExportEventArgsGanttObjectTooltipSettings : JsObject
    {
    }

    /// <summary>Interface for a class CalendarException.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "CalendarExceptionModel")]
    public sealed class CalendarExceptionModel : JsObject
    {
        /// <summary>Specifies the start date of the calendar exception.</summary>
        public WriteOnly<DateTime> FromDate => WriteOnly<DateTime>(name: "from", optional: true);

        /// <summary>Specifies the start date of the calendar exception.</summary>
        public WriteOnly<string> From => WriteOnly<string>(optional: true);

        /// <summary>Defines a label or description for the exception.</summary>
        public Property<string?> Label => Property<string?>(optional: true);

        /// <summary>Specifies the end date of the calendar exception.</summary>
        public WriteOnly<DateTime> ToDate => WriteOnly<DateTime>(name: "to", optional: true);

        /// <summary>Specifies the end date of the calendar exception.</summary>
        public WriteOnly<string> To => WriteOnly<string>(optional: true);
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
        public Property<FusionGanttCommandButtonType> Type => Property<FusionGanttCommandButtonType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TemplateProps.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TemplateProps")]
    public sealed class TemplateProps : JsObject
    {
        /// <summary>Specifies whether the aria-label attribute is enabled for template column cells.</summary>
        public Property<bool> EnableAriaLabel => Property<bool>(optional: true);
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
        public Property<FusionGanttDialogEffect> Effect => Property<FusionGanttDialogEffect>(optional: true);
    }

    /// <summary>Provides information about a BeforeClose event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeCloseEventArgs")]
    public sealed class BeforeCloseEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns whether the dialog, is closed by "close icon", "overlayClick", "escape" and "user action".</summary>
        public Property<string> ClosedBy => Property<string>(optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Returns the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Determines whether the event is triggered by interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets or sets a value indicating Whether to prevent focus from returning to the previously active element after dialog closure.</summary>
        public Property<bool> PreventFocus => Property<bool>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTMLElement> ContainerSource => ReadOnly<HTMLElement>(name: "container");

        /// <summary>Returns the element of the dialog.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Provides information about a BeforeOpen event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeOpenEventArgs")]
    public sealed class BeforeOpenEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specify the value to override max-height value of dialog.</summary>
        public Property<string> MaxHeight => Property<string>();

        /// <summary>Returns the target element of the dialog.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTMLElement> ContainerSource => ReadOnly<HTMLElement>(name: "container");

        /// <summary>Returns the element of the dialog.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Provides information about a BeforeSanitizeHtml event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeSanitizeHtmlArgs")]
    public sealed class BeforeSanitizeHtmlArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the selectors object which carrying both tags and attributes selectors to block list of cross-site scripting attack.</summary>
        public SanitizeSelectors Selectors => LiveObject<SanitizeSelectors>(optional: true);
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

    /// <summary>Calendar context is used to manage working time configurations for tasks and projects.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "CalendarContext")]
    public sealed class CalendarContext : JsObject
    {
        /// <summary>Mirrors EJ2's defaultHolidays.</summary>
        public Property<IReadOnlyList<double>> DefaultHolidays => Property<IReadOnlyList<double>>();

        /// <summary>Checks if the provided date falls within any exception period.</summary>
        public MethodResult<bool> GetExceptionForDate(Arg<DateTime> date) => Method<bool>([date]);
    }

    /// <summary>What EJ2 passes or holds as IPredecessor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "IPredecessor")]
    public sealed class IPredecessor : JsObject
    {
        /// <summary>Represents the starting task ID or reference for the predecessor.</summary>
        public Property<string> From => Property<string>(optional: true);

        /// <summary>Determines whether the predecessor link is drawable in the UI.</summary>
        public Property<bool> IsDrawn => Property<bool>(optional: true);

        /// <summary>Defines the offset value applied to the dependency.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Indicates the unit of the offset (e.g., days, hours).</summary>
        public Property<string> OffsetUnit => Property<string>(optional: true);

        /// <summary>Represents the ending task ID or reference for the predecessor.</summary>
        public Property<string> To => Property<string>(optional: true);

        /// <summary>Specifies the type of dependency (e.g., Finish-to-Start, Start-to-Start).</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ITaskSegment.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "ITaskSegment")]
    public sealed class ITaskSegment : JsObject
    {
        /// <summary>Represents the duration of the segment in days or hours.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the end date of the segment.</summary>
        public Property<DateTime> EndDate => Property<DateTime>(optional: true);

        /// <summary>Specifies the left position of the segment in the Gantt chart timeline.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Represents the gap or offset duration between two segments.</summary>
        public Property<double> OffsetDuration => Property<double>(optional: true);

        /// <summary>Defines the width representing progress within the segment.</summary>
        public Property<double> ProgressWidth => Property<double>(optional: true);

        /// <summary>Indicates the index of the segment within the task.</summary>
        public Property<int> SegmentIndex => Property<int>(optional: true);

        /// <summary>Indicates whether progress should be displayed in the split taskbar.</summary>
        public Property<bool> ShowProgress => Property<bool>(optional: true);

        /// <summary>Specifies the start date of the segment.</summary>
        public Property<DateTime> StartDate => Property<DateTime>(optional: true);

        /// <summary>Defines the visual width of the segment in the Gantt chart.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IWorkTimelineRanges.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "IWorkTimelineRanges")]
    public sealed class IWorkTimelineRanges : JsObject
    {
        /// <summary>Specifies the end date of the task.</summary>
        public Property<DateTime> EndDate => Property<DateTime>(optional: true);

        /// <summary>Specifies the range start date for resource usage.</summary>
        public Property<DateTime> From => Property<DateTime>(optional: true);

        /// <summary>Defines the height of the resource usage or resource histogram.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Indicates whether the resource is over-allocated.</summary>
        public Property<bool> IsOverAllocated => Property<bool>(optional: true);

        /// <summary>Represents the left position value of the resource usage or resource histogram in the Gantt chart.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies the start date of the task.</summary>
        public Property<DateTime> StartDate => Property<DateTime>(optional: true);

        /// <summary>References the associated task details in the Gantt chart.</summary>
        public IGanttData Task => LiveObject<IGanttData>(optional: true);

        /// <summary>Specifies the range end date for resource usage.</summary>
        public Property<DateTime> To => Property<DateTime>(optional: true);

        /// <summary>Defines the width of the resource usage or resource histogram.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Indicates the amount of work allocated per day for the resource.</summary>
        public Property<double> WorkPerDay => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.columnChooserSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.columnChooserSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceColumnChooserSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.editSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.editSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceEditSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.filterSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.filterSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceFilterSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.groupSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.groupSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceGroupSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.infiniteScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.infiniteScrollSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceInfiniteScrollSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.loadingIndicator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.loadingIndicator")]
    public sealed class ExcelExportCompleteArgsGridInstanceLoadingIndicator : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.pageSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.pageSettings")]
    public sealed class ExcelExportCompleteArgsGridInstancePageSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.query.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.query")]
    public sealed class ExcelExportCompleteArgsGridInstanceQuery : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.rowDropSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.rowDropSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceRowDropSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.searchSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.searchSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceSearchSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.selectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.selectionSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceSelectionSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.showHider.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.showHider")]
    public sealed class ExcelExportCompleteArgsGridInstanceShowHider : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.sortSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.sortSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceSortSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelExportCompleteArgs.gridInstance.textWrapSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelExportCompleteArgs.gridInstance.textWrapSettings")]
    public sealed class ExcelExportCompleteArgsGridInstanceTextWrapSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.ExcelHeaderQueryCellInfoEventArgs.gridCell.column.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Gantt.ExcelHeaderQueryCellInfoEventArgs.gridCell.column")]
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
        public Property<FusionGanttExcelBorderLineStyle> LineStyle => Property<FusionGanttExcelBorderLineStyle>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Gantt.IMouseMoveEventArgs.column.edit.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.IMouseMoveEventArgs.column.edit")]
    public sealed class IMouseMoveEventArgsColumnEdit : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.IMouseMoveEventArgs.column.filter.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.IMouseMoveEventArgs.column.filter")]
    public sealed class IMouseMoveEventArgsColumnFilter : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfGanttFontStyle.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PdfGanttFontStyle")]
    public sealed class PdfGanttFontStyle : JsObject
    {
        /// <summary>Defines the background color of the cell.</summary>
        public PdfColor BackgroundColor => LiveObject<PdfColor>(optional: true);

        /// <summary>Defines the border color of the cell.</summary>
        public PdfColor BorderColor => LiveObject<PdfColor>(optional: true);

        /// <summary>Defines the fontBrush.</summary>
        public PdfColor FontBrush => LiveObject<PdfColor>(optional: true);

        /// <summary>Defines the font color.</summary>
        public PdfColor FontColor => LiveObject<PdfColor>(optional: true);

        /// <summary>Defines the fontFamily.</summary>
        public Property<FusionGanttPdfFontFamily> FontFamily => Property<FusionGanttPdfFontFamily>(optional: true);

        /// <summary>Defines the font size.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the font style.</summary>
        public Property<FusionGanttPdfFontStyle> FontStyle => Property<FusionGanttPdfFontStyle>(optional: true);

        /// <summary>Defines the format of the cell value.</summary>
        public PdfStringFormat Format => LiveObject<PdfStringFormat>(optional: true);
    }

    /// <summary>Implements structures and routines working with color.</summary>
    [Mirrors("@syncfusion/ej2-pdf-export", "PdfColor")]
    public sealed class PdfColor : JsObject
    {
    }

    /// <summary>PdfBorders class used represents the cell border of the PDF grid.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PdfBorders")]
    public sealed class PdfBorders : JsObject
    {
    }

    /// <summary>PdfStringFormat class represents the text layout information on PDF.</summary>
    [Mirrors("@syncfusion/ej2-pdf-export", "PdfStringFormat")]
    public sealed class PdfStringFormat : JsObject
    {
        /// <summary>Gets or sets the horizontal text alignment typescript // create a new PDF document let document : PdfDocument = new PdfDocument(); // add a pages to the document let page1 : PdfPage = document.pages.add(); // set font let font : PdfStandardFont = new PdfStandardFont(PdfFontFamily.Helvetica, 20); // set brush let blackBrush : PdfSolidBrush = new PdfSolidBrush(new PdfColor(0, 0, 0)); // // set the format for string let stringFormat : PdfStringFormat = new PdfStringFormat(); // set the text alignment stringFormat.alignment = PdfTextAlignment.Center; // // draw the text page1.graphics.drawString('Hello World', font, blackBrush, new PointF(10, 10), stringFormat); // save the document document.save('output.pdf'); // destroy the document document.destroy();.</summary>
        public Property<FusionGanttPdfTextAlignment> Alignment => Property<FusionGanttPdfTextAlignment>();

        /// <summary>Gets or sets value that indicates a size among the characters in the text.</summary>
        public Property<double> CharacterSpacing => Property<double>();

        /// <summary>Gets or sets the vertical text alignment.</summary>
        public Property<FusionGanttPdfVerticalAlignment> LineAlignment => Property<FusionGanttPdfVerticalAlignment>();

        /// <summary>Gets or sets value that indicates the vertical distance between the baselines of adjacent lines of text.</summary>
        public Property<double> LineSpacing => Property<double>();

        /// <summary>Mirrors EJ2's textDirection.</summary>
        public Property<FusionGanttPdfTextDirection> TextDirection => Property<FusionGanttPdfTextDirection>();

        /// <summary>Gets or sets value that indicates a size among the words in the text.</summary>
        public Property<double> WordSpacing => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfPaddings.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "PdfPaddings")]
    public sealed class PdfPaddings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.labelSettings.leftLabel.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.labelSettings.leftLabel")]
    public sealed class PdfQueryTaskbarInfoEventArgsLabelSettingsLeftLabel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.labelSettings.rightLabel.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.labelSettings.rightLabel")]
    public sealed class PdfQueryTaskbarInfoEventArgsLabelSettingsRightLabel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.labelSettings.taskLabel.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.labelSettings.taskLabel")]
    public sealed class PdfQueryTaskbarInfoEventArgsLabelSettingsTaskLabel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.baselineBorderColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.baselineBorderColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarBaselineBorderColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.baselineColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.baselineColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarBaselineColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.manualChildBackground.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.manualChildBackground")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarManualChildBackground : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.manualChildBorder.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.manualChildBorder")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarManualChildBorder : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.manualChildProgress.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.manualChildProgress")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarManualChildProgress : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.manualLineColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.manualLineColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarManualLineColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.manualParentBackground.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.manualParentBackground")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarManualParentBackground : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.manualParentBorder.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.manualParentBorder")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarManualParentBorder : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.manualParentProgress.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.manualParentProgress")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarManualParentProgress : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.milestoneColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.milestoneColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarMilestoneColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.progressColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.progressColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarProgressColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.progressFontColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.progressFontColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarProgressFontColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.splitLineBackground.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.splitLineBackground")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarSplitLineBackground : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.taskBorderColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.taskBorderColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarTaskBorderColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.taskColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.taskColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarTaskColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbar.unscheduledTaskBarColor.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbar.unscheduledTaskBarColor")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarUnscheduledTaskBarColor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Gantt.pdfQueryTaskbarInfo.taskbarTemplate.fontStyle.</summary>
    [Mirrors("@syncfusion/ej2-gantt", "Gantt.pdfQueryTaskbarInfo.taskbarTemplate.fontStyle")]
    public sealed class PdfQueryTaskbarInfoEventArgsTaskbarTemplateFontStyle : JsObject
    {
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
        public Property<FusionGanttIconPosition> IconPosition => Property<FusionGanttIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>Provides information about a SanitizeSelectors.</summary>
    [Mirrors("@syncfusion/ej2-popups", "SanitizeSelectors")]
    public sealed class SanitizeSelectors : JsObject
    {
        /// <summary>Returns the attributes.</summary>
        public LiveObjects<SanitizeRemoveAttrs> Attributes => LiveObjects<SanitizeRemoveAttrs>(optional: true);

        /// <summary>Returns the tags.</summary>
        public Property<IReadOnlyList<string>> Tags => Property<IReadOnlyList<string>>(optional: true);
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
        public Property<FusionGanttIconPosition> IconPosition => Property<FusionGanttIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>Provides information about a SanitizeRemoveAttributes.</summary>
    [Mirrors("@syncfusion/ej2-popups", "SanitizeRemoveAttrs")]
    public sealed class SanitizeRemoveAttrs : JsObject
    {
        /// <summary>Defines the attribute name to sanitize.</summary>
        public Property<string> Attribute => Property<string>(optional: true);

        /// <summary>Defines the selector that sanitize the specified attributes within the selector.</summary>
        public Property<string> Selector => Property<string>(optional: true);
    }
}

/// <summary>A value EJ2 takes or answers as ColumnMenuItemModel, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ColumnMenuItemModel")]
public sealed class FusionGanttColumnMenuItemModel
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
    public IReadOnlyList<FusionGanttMenuItemModel>? Items { get; init; }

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
public sealed class FusionGanttContextMenuItemModel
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
    public IReadOnlyList<FusionGanttMenuItemModel>? Items { get; init; }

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
public sealed class FusionGanttDataResult<TRow>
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
public sealed class FusionGanttDateFormatOptions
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
public sealed class FusionGanttDialogDimension
{
    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelBorder, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelBorder")]
public sealed class FusionGanttExcelBorder
{
    /// <summary>Defines the color of border.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the line style of border.</summary>
    [JsonPropertyName("lineStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttExcelBorderLineStyle? LineStyle { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelCell, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelCell")]
public sealed class FusionGanttExcelCell
{
    /// <summary>Defines the column span for the cell.</summary>
    [JsonPropertyName("colSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColSpan { get; init; }

    /// <summary>Defines the hyperlink of the cell.</summary>
    [JsonPropertyName("hyperlink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttHyperlink? Hyperlink { get; init; }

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
    public FusionGanttExcelStyle? Style { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelExportProperties, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "ExcelExportProperties")]
public sealed class FusionGanttExcelExportProperties<TRow>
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
    public FusionGanttExcelExportPropertiesExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the footer content for exported document.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttExcelFooter? Footer { get; init; }

    /// <summary>Defines the header content for exported document.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttExcelHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttHierarchyExportMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported excel.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the excel document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttMultipleExport? MultipleExport { get; init; }

    /// <summary>Defines the delimiter for CSV file export.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Separator { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttExcelTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelFooter")]
public sealed class FusionGanttExcelFooter
{
    /// <summary>Defines the number of rows between the grid data and footer.</summary>
    [JsonPropertyName("footerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FooterRows { get; init; }

    /// <summary>Defines the rows in footer content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelHeader, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelHeader")]
public sealed class FusionGanttExcelHeader
{
    /// <summary>Defines the number of rows between the header and grid data.</summary>
    [JsonPropertyName("headerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HeaderRows { get; init; }

    /// <summary>Defines the rows in header content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelRow, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelRow")]
public sealed class FusionGanttExcelRow
{
    /// <summary>Defines the cells in a row.</summary>
    [JsonPropertyName("cells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttExcelCell>? Cells { get; init; }

    /// <summary>Defines the index for cells.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelStyle")]
public sealed class FusionGanttExcelStyle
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
    public FusionGanttExcelBorder? Borders { get; init; }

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
    public FusionGanttExcelHAlign? HAlign { get; init; }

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
    public FusionGanttExcelVAlign? VAlign { get; init; }

    /// <summary>Defines the wrapText for cell style.</summary>
    [JsonPropertyName("wrapText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WrapText { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelTheme, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelTheme")]
public sealed class FusionGanttExcelTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttExcelStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttExcelStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttExcelStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as FitToWidthSettings, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "FitToWidthSettings")]
public sealed class FusionGanttFitToWidthSettings
{
    /// <summary>Specifies the chart width in percentage while exporting.</summary>
    [JsonPropertyName("chartWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ChartWidth { get; init; }

    /// <summary>Specifies the grid width in percentage while exporting.</summary>
    [JsonPropertyName("gridWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GridWidth { get; init; }

    /// <summary>Specifies whether to export gantt data where each row is adjusted and rendered to fit the PDF document page size.</summary>
    [JsonPropertyName("isFitToWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsFitToWidth { get; init; }
}

/// <summary>Specifies Gantt-chart interfaces.</summary>
[Mirrors("@syncfusion/ej2-gantt", "IGanttData")]
public sealed class FusionGanttGanttData
{
    /// <summary>Indicates whether the task is expanded in the Gantt chart view.</summary>
    [JsonPropertyName("expanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Expanded { get; init; }

    /// <summary>Contains internal properties used for Gantt chart calculations and rendering.</summary>
    [JsonPropertyName("ganttProperties")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttTaskData? GanttProperties { get; init; }

    /// <summary>Indicates whether the task has child records (subtasks) within its hierarchy.</summary>
    [JsonPropertyName("hasChildRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HasChildRecords { get; init; }

    /// <summary>Specifies the index position of the task in the data collection.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>Represents the indicator values associated with the task (e.g., milestones, custom markers).</summary>
    [JsonPropertyName("indicators")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttIndicator>? Indicators { get; init; }

    /// <summary>Indicates whether the task lies on the critical path.</summary>
    [JsonPropertyName("isCritical")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCritical { get; init; }

    /// <summary>Indicates whether the task is marked for deletion.</summary>
    [JsonPropertyName("isDelete")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsDelete { get; init; }

    /// <summary>Specifies the hierarchical level of the task within the Gantt chart structure (e.g., 0 for root tasks, 1 for subtasks).</summary>
    [JsonPropertyName("level")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Level { get; init; }

    /// <summary>Represents the direct parent item of the task.</summary>
    [JsonPropertyName("parentItem")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttParent? ParentItem { get; init; }

    /// <summary>Specifies the unique identifier of the parent task, used to maintain hierarchy.</summary>
    [JsonPropertyName("parentUniqueID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ParentUniqueID { get; init; }

    /// <summary>Specifies the unique identifier of the task.</summary>
    [JsonPropertyName("uniqueID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? UniqueID { get; init; }
}

/// <summary>A value EJ2 takes or answers as IGanttStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "IGanttStyle")]
public sealed class FusionGanttGanttStyle
{
    /// <summary>Defines the cell style.</summary>
    [JsonPropertyName("cell")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfGanttCellStyle? Cell { get; init; }

    /// <summary>Defines the columnHeader style.</summary>
    [JsonPropertyName("columnHeader")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfGanttCellStyle? ColumnHeader { get; init; }

    /// <summary>Defines the event marker customization to rely with theme.</summary>
    [JsonPropertyName("eventMarker")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfEventMarkerStyle? EventMarker { get; init; }

    /// <summary>Defines the font family.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfFontFamily? FontFamily { get; init; }

    /// <summary>Defines the footer format.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfGanttCellStyle? Footer { get; init; }

    /// <summary>Defines the holidays customization to rely with theme.</summary>
    [JsonPropertyName("holiday")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfGanttCellStyle? Holiday { get; init; }

    /// <summary>Defines the font style.</summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfGanttCellStyle? Label { get; init; }

    /// <summary>Defines the timeline style.</summary>
    [JsonPropertyName("timeline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfGanttCellStyle? Timeline { get; init; }
}

/// <summary>A value EJ2 takes or answers as IGanttTaskInfo, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "IGanttTaskInfo")]
public sealed class FusionGanttGanttTaskInfo
{
    /// <summary>Specifies the left position of an auto-scheduled task.</summary>
    [JsonPropertyName("autoTaskLeft")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? AutoTaskLeft { get; init; }

    /// <summary>Specifies the width of an auto-scheduled task.</summary>
    [JsonPropertyName("autoTaskWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? AutoTaskWidth { get; init; }

    /// <summary>Specifies the baseline left position of the task.</summary>
    [JsonPropertyName("baselineLeft")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BaselineLeft { get; init; }

    /// <summary>Specifies the baseline width of the task.</summary>
    [JsonPropertyName("baselineWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BaselineWidth { get; init; }

    /// <summary>Specifies whether the task is auto-schedulable.</summary>
    [JsonPropertyName("isAutoSchedule")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsAutoSchedule { get; init; }

    /// <summary>Specifies whether the task is on the critical path.</summary>
    [JsonPropertyName("isCritical")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCritical { get; init; }

    /// <summary>Specifies the end date of an auto-scheduled taskbar within a manually scheduled parent task.</summary>
    [JsonPropertyName("manualTaskAutoEndDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? ManualTaskAutoEndDate { get; init; }

    /// <summary>Specifies the left position of an auto-scheduled taskbar within a manually scheduled parent task.</summary>
    [JsonPropertyName("manualTaskAutoLeft")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ManualTaskAutoLeft { get; init; }

    /// <summary>Specifies the start date of an auto-scheduled taskbar within a manually scheduled parent task.</summary>
    [JsonPropertyName("manualTaskAutoStartDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? ManualTaskAutoStartDate { get; init; }

    /// <summary>Specifies the width of an auto-scheduled taskbar within a manually scheduled parent task.</summary>
    [JsonPropertyName("manualTaskAutoWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ManualTaskAutoWidth { get; init; }

    /// <summary>Specifies the left position of a manually scheduled task.</summary>
    [JsonPropertyName("manualTaskLeft")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ManualTaskLeft { get; init; }

    /// <summary>Specifies the width of a manually scheduled task.</summary>
    [JsonPropertyName("manualTaskWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ManualTaskWidth { get; init; }

    /// <summary>Specifies the width of the task's progress bar.</summary>
    [JsonPropertyName("progressWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ProgressWidth { get; init; }

    /// <summary>Specifies the segments of the task.</summary>
    [JsonPropertyName("segments")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttTaskSegment>? Segments { get; init; }

    /// <summary>Specifies the Work Breakdown Structure (WBS) code for the task.</summary>
    [JsonPropertyName("wbsCode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WbsCode { get; init; }

    /// <summary>Specifies the WBS predecessor code for the task, which identifies the preceding task in the Work Breakdown Structure.</summary>
    [JsonPropertyName("wbsPredecessor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WbsPredecessor { get; init; }
}

/// <summary>A value EJ2 takes or answers as Hyperlink, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "Hyperlink")]
public sealed class FusionGanttHyperlink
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
public sealed class FusionGanttIndex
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

/// <summary>A value EJ2 takes or answers as IIndicator, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "IIndicator")]
public sealed class FusionGanttIndicator
{
    /// <summary>Contains the Base64-encoded image used for the indicator in PDF export.</summary>
    [JsonPropertyName("base64")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Base64 { get; init; }

    /// <summary>Defines the CSS class for the indicator icon.</summary>
    [JsonPropertyName("iconClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconClass { get; init; }

    /// <summary>Represents the name or label of the indicator.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Specifies the tooltip text displayed for the indicator.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }
}

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionGanttMenuItemModel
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
public sealed class FusionGanttMultipleExport
{
    /// <summary>Defines the number of blank rows between the multiple grid data.</summary>
    [JsonPropertyName("blankRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankRows { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttMultipleExportType? Type { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionGanttNumberFormatOptions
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

/// <summary>A value EJ2 takes or answers as IParent, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "IParent")]
public sealed class FusionGanttParent
{
    /// <summary>Indicates whether the parent task is expanded in the Gantt chart view.</summary>
    [JsonPropertyName("expanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Expanded { get; init; }

    /// <summary>Specifies the index position of the parent task in the data collection.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>Specifies the hierarchical level of the parent task within the Gantt chart structure.</summary>
    [JsonPropertyName("level")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Level { get; init; }

    /// <summary>Represents the task ID of the parent task.</summary>
    [JsonPropertyName("taskId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TaskId { get; init; }

    /// <summary>Represents the unique identifier of the parent task.</summary>
    [JsonPropertyName("uniqueID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? UniqueID { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfContentStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "PdfContentStyle")]
public sealed class FusionGanttPdfContentStyle
{
    /// <summary>Defines the dash style.</summary>
    [JsonPropertyName("dashStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfDashStyle? DashStyle { get; init; }

    /// <summary>Defines the font size.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Defines the horizontal alignment.</summary>
    [JsonPropertyName("hAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfHAlign? HAlign { get; init; }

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
    public FusionGanttPdfVAlign? VAlign { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfEventMarkerStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "PdfEventMarkerStyle")]
public sealed class FusionGanttPdfEventMarkerStyle
{
    /// <summary>Defines the event marker label style.</summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfGanttCellStyle? Label { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfExportProperties, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "PdfExportProperties")]
public sealed class FusionGanttPdfExportProperties
{
    /// <summary>Enable the footer.</summary>
    [JsonPropertyName("enableFooter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableFooter { get; init; }

    /// <summary>Enable the header.</summary>
    [JsonPropertyName("enableHeader")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableHeader { get; init; }

    /// <summary>Indicates to export current data or all data.</summary>
    [JsonPropertyName("exportType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfExportPropertiesExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the export options in rendering each row fit to the PDF page width.</summary>
    [JsonPropertyName("fitToWidthSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttFitToWidthSettings? FitToWidthSettings { get; init; }

    /// <summary>Defines the Pdf footer.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfFooter? Footer { get; init; }

    /// <summary>Defines the style for exported Gantt.</summary>
    [JsonPropertyName("ganttStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttGanttStyle? GanttStyle { get; init; }

    /// <summary>Defines the Pdf header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfHeader? Header { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported Pdf.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Defines the Pdf orientation.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPageOrientation? PageOrientation { get; init; }

    /// <summary>Defines the Pdf page size.</summary>
    [JsonPropertyName("pageSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfPageSize? PageSize { get; init; }

    /// <summary>Indicates whether to show the predecessors in exported Pdf.</summary>
    [JsonPropertyName("showPredecessorLines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowPredecessorLines { get; init; }

    /// <summary>Defines the theme for exported Gantt.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "PdfFooter")]
public sealed class FusionGanttPdfFooter
{
    /// <summary>Represents the collection of footer contents to be displayed.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttPdfHeaderFooterContent>? Contents { get; init; }

    /// <summary>Defines the footer content distance from bottom.</summary>
    [JsonPropertyName("fromBottom")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FromBottom { get; init; }

    /// <summary>Defines the height of footer content.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfGanttCellStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "PdfGanttCellStyle")]
public sealed class FusionGanttPdfGanttCellStyle
{
    /// <summary>Defines the fontFamily.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfFontFamily? FontFamily { get; init; }

    /// <summary>Defines the font size.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Defines the font style.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfFontStyle? FontStyle { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfHeader, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "PdfHeader")]
public sealed class FusionGanttPdfHeader
{
    /// <summary>Represents the collection of header contents to be displayed.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttPdfHeaderFooterContent>? Contents { get; init; }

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
[Mirrors("@syncfusion/ej2-gantt", "PdfHeaderFooterContent")]
public sealed class FusionGanttPdfHeaderFooterContent
{
    /// <summary>Defines the format for customizing page number.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Defines the page number type.</summary>
    [JsonPropertyName("pageNumberType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfPageNumberType? PageNumberType { get; init; }

    /// <summary>Defines the pdf points for drawing line.</summary>
    [JsonPropertyName("points")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfPoints? Points { get; init; }

    /// <summary>Defines the position of the content.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfPosition? Position { get; init; }

    /// <summary>Defines the size of content.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfSize? Size { get; init; }

    /// <summary>Defines the base64 string for image content type.</summary>
    [JsonPropertyName("src")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Src { get; init; }

    /// <summary>Defines the style of content.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttPdfContentStyle? Style { get; init; }

    /// <summary>Defines the content type.</summary>
    [JsonPropertyName("type")]
    public required FusionGanttContentType Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfPoints, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "PdfPoints")]
public sealed class FusionGanttPdfPoints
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
[Mirrors("@syncfusion/ej2-gantt", "PdfPosition")]
public sealed class FusionGanttPdfPosition
{
    /// <summary>Defines the x position.</summary>
    [JsonPropertyName("x")]
    public required double X { get; init; }

    /// <summary>Defines the y position.</summary>
    [JsonPropertyName("y")]
    public required double Y { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfSize, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "PdfSize")]
public sealed class FusionGanttPdfSize
{
    /// <summary>Defines the height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Defines the width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as IPredecessor, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "IPredecessor")]
public sealed class FusionGanttPredecessor
{
    /// <summary>Represents the starting task ID or reference for the predecessor.</summary>
    [JsonPropertyName("from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? From { get; init; }

    /// <summary>Determines whether the predecessor link is drawable in the UI.</summary>
    [JsonPropertyName("isDrawn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsDrawn { get; init; }

    /// <summary>Defines the offset value applied to the dependency.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Offset { get; init; }

    /// <summary>Indicates the unit of the offset (e.g., days, hours).</summary>
    [JsonPropertyName("offsetUnit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OffsetUnit { get; init; }

    /// <summary>Represents the ending task ID or reference for the predecessor.</summary>
    [JsonPropertyName("to")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? To { get; init; }

    /// <summary>Specifies the type of dependency (e.g., Finish-to-Start, Start-to-Start).</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as ISelectedCell, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ISelectedCell")]
public sealed class FusionGanttSelectedCell
{
    /// <summary>EJ2's cellIndexes.</summary>
    [JsonPropertyName("cellIndexes")]
    public required IReadOnlyList<int> CellIndexes { get; init; }

    /// <summary>EJ2's rowIndex.</summary>
    [JsonPropertyName("rowIndex")]
    public required int RowIndex { get; init; }
}

/// <summary>A value EJ2 takes or answers as ITaskAddedEventArgs, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "ITaskAddedEventArgs")]
public sealed class FusionGanttTaskAddedEventArgs
{
    /// <summary>Defines the action associated with the event (e.g., 'add', 'insert').</summary>
    [JsonPropertyName("action")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Action { get; init; }

    /// <summary>Determines whether the event can be canceled.</summary>
    [JsonPropertyName("cancel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Cancel { get; init; }

    /// <summary>Contains the collection of records that were modified during the operation.</summary>
    [JsonPropertyName("modifiedRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttGanttData>? ModifiedRecords { get; init; }

    /// <summary>Specifies the type of request triggering the event (e.g., 'addTask').</summary>
    [JsonPropertyName("requestType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RequestType { get; init; }

    /// <summary>Indicates the row position where the new task is added (e.g., 'Above', 'Below').</summary>
    [JsonPropertyName("rowPosition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RowPosition { get; init; }
}

/// <summary>A value EJ2 takes or answers as ITaskData, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "ITaskData")]
public sealed class FusionGanttTaskData
{
    /// <summary>Defines the auto scheduled task's duration.</summary>
    [JsonPropertyName("autoDuration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? AutoDuration { get; init; }

    /// <summary>Defines the auto scheduled task's end date.</summary>
    [JsonPropertyName("autoEndDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? AutoEndDate { get; init; }

    /// <summary>Defines the auto scheduled task's left.</summary>
    [JsonPropertyName("autoLeft")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? AutoLeft { get; init; }

    /// <summary>Defines the auto scheduled task's start date.</summary>
    [JsonPropertyName("autoStartDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? AutoStartDate { get; init; }

    /// <summary>Defines the auto scheduled task's width.</summary>
    [JsonPropertyName("autoWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? AutoWidth { get; init; }

    /// <summary>Defines the duration of the baseline.</summary>
    [JsonPropertyName("baselineDuration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BaselineDuration { get; init; }

    /// <summary>Defines the baseline enddate of task.</summary>
    [JsonPropertyName("baselineEndDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? BaselineEndDate { get; init; }

    /// <summary>Defines the baselineleft of task.</summary>
    [JsonPropertyName("baselineLeft")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BaselineLeft { get; init; }

    /// <summary>Defines the baseline startdate of task.</summary>
    [JsonPropertyName("baselineStartDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? BaselineStartDate { get; init; }

    /// <summary>Defines the baseline width of task.</summary>
    [JsonPropertyName("baselineWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BaselineWidth { get; init; }

    /// <summary>Identifies the calendar configuration to be used for this task, linking it to a specific calendar definition (e.g., project-level or resource-specific calendar).</summary>
    [JsonPropertyName("calendarId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CalendarId { get; init; }

    /// <summary>Defines the constraint date of the task.</summary>
    [JsonPropertyName("constraintDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? ConstraintDate { get; init; }

    /// <summary>Defines the constraint type of the task.</summary>
    [JsonPropertyName("constraintType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttConstraintType? ConstraintType { get; init; }

    /// <summary>Defines the css class of task.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Defines the duration of task.</summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Duration { get; init; }

    /// <summary>Defines the duration unit of task.</summary>
    [JsonPropertyName("durationUnit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DurationUnit { get; init; }

    /// <summary>Defines overlap index.</summary>
    [JsonPropertyName("eOverlapIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EOverlapIndex { get; init; }

    /// <summary>Defines whether overlapped with other taskbar or not.</summary>
    [JsonPropertyName("eOverlapped")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EOverlapped { get; init; }

    /// <summary>Defines the end date of task.</summary>
    [JsonPropertyName("endDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? EndDate { get; init; }

    /// <summary>Defines the indicators of task.</summary>
    [JsonPropertyName("indicators")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttIndicator>? Indicators { get; init; }

    /// <summary>Defines the task is auto schedule-able or not.</summary>
    [JsonPropertyName("isAutoSchedule")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsAutoSchedule { get; init; }

    /// <summary>Defines the critical path of task.</summary>
    [JsonPropertyName("isCritical")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCritical { get; init; }

    /// <summary>Defines the task is milestone or not.</summary>
    [JsonPropertyName("isMilestone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsMilestone { get; init; }

    /// <summary>Defines the left of task.</summary>
    [JsonPropertyName("left")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Left { get; init; }

    /// <summary>Defines the notes of task.</summary>
    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }

    /// <summary>Defines the parent id of task.</summary>
    [JsonPropertyName("parentId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ParentId { get; init; }

    /// <summary>Defines the predecessor of task.</summary>
    [JsonPropertyName("predecessor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttPredecessor>? Predecessor { get; init; }

    /// <summary>Defines the progress of task.</summary>
    [JsonPropertyName("progress")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Progress { get; init; }

    /// <summary>Defines the progress width of task.</summary>
    [JsonPropertyName("progressWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ProgressWidth { get; init; }

    /// <summary>Defines the resource names of task.</summary>
    [JsonPropertyName("resourceNames")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResourceNames { get; init; }

    /// <summary>It have taskId for ProjectView and uniqueID for resourceView.</summary>
    [JsonPropertyName("rowUniqueID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RowUniqueID { get; init; }

    /// <summary>Defines task segments, which represent portions of a task split into smaller, manageable intervals for better scheduling and tracking.</summary>
    [JsonPropertyName("segments")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttTaskSegment>? Segments { get; init; }

    /// <summary>Defines shared task unique ids.</summary>
    [JsonPropertyName("sharedTaskUniqueIds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? SharedTaskUniqueIds { get; init; }

    /// <summary>Defines the start date of task.</summary>
    [JsonPropertyName("startDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? StartDate { get; init; }

    /// <summary>Defines the id of task.</summary>
    [JsonPropertyName("taskId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TaskId { get; init; }

    /// <summary>Defines the name of task.</summary>
    [JsonPropertyName("taskName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TaskName { get; init; }

    /// <summary>Defines task type.</summary>
    [JsonPropertyName("taskType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionGanttTaskType? TaskType { get; init; }

    /// <summary>Defines the total duration of task.</summary>
    [JsonPropertyName("totalDuration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? TotalDuration { get; init; }

    /// <summary>Defines the total progress of task.</summary>
    [JsonPropertyName("totalProgress")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? TotalProgress { get; init; }

    /// <summary>Defines the unique id of task.</summary>
    [JsonPropertyName("uniqueID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? UniqueID { get; init; }

    /// <summary>Defines the WBS (Work Breakdown Structure) code for each task, providing a unique identifier that organizes tasks hierarchically for better project visibility and management.</summary>
    [JsonPropertyName("wbsCode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WbsCode { get; init; }

    /// <summary>Defines the WBS predecessor code for each task, indicating its preceding task in the hierarchy to establish dependencies and maintain proper sequencing in project planning.</summary>
    [JsonPropertyName("wbsPredecessor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WbsPredecessor { get; init; }

    /// <summary>Defines the width of task.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>Defines the work of the task.</summary>
    [JsonPropertyName("work")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Work { get; init; }

    /// <summary>Defines work timeline ranges.</summary>
    [JsonPropertyName("workTimelineRanges")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionGanttWorkTimelineRanges>? WorkTimelineRanges { get; init; }

    /// <summary>Defines the work unit of task.</summary>
    [JsonPropertyName("workUnit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WorkUnit { get; init; }
}

/// <summary>A value EJ2 takes or answers as ITaskSegment, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "ITaskSegment")]
public sealed class FusionGanttTaskSegment
{
    /// <summary>Represents the duration of the segment in days or hours.</summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Duration { get; init; }

    /// <summary>Specifies the end date of the segment.</summary>
    [JsonPropertyName("endDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? EndDate { get; init; }

    /// <summary>Specifies the left position of the segment in the Gantt chart timeline.</summary>
    [JsonPropertyName("left")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Left { get; init; }

    /// <summary>Represents the gap or offset duration between two segments.</summary>
    [JsonPropertyName("offsetDuration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? OffsetDuration { get; init; }

    /// <summary>Defines the width representing progress within the segment.</summary>
    [JsonPropertyName("progressWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ProgressWidth { get; init; }

    /// <summary>Indicates the index of the segment within the task.</summary>
    [JsonPropertyName("segmentIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SegmentIndex { get; init; }

    /// <summary>Indicates whether progress should be displayed in the split taskbar.</summary>
    [JsonPropertyName("showProgress")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowProgress { get; init; }

    /// <summary>Specifies the start date of the segment.</summary>
    [JsonPropertyName("startDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? StartDate { get; init; }

    /// <summary>Defines the visual width of the segment in the Gantt chart.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as IWorkTimelineRanges, built in C#.</summary>
[Mirrors("@syncfusion/ej2-gantt", "IWorkTimelineRanges")]
public sealed class FusionGanttWorkTimelineRanges
{
    /// <summary>Specifies the end date of the task.</summary>
    [JsonPropertyName("endDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? EndDate { get; init; }

    /// <summary>Specifies the range start date for resource usage.</summary>
    [JsonPropertyName("from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? From { get; init; }

    /// <summary>Defines the height of the resource usage or resource histogram.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Indicates whether the resource is over-allocated.</summary>
    [JsonPropertyName("isOverAllocated")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsOverAllocated { get; init; }

    /// <summary>Represents the left position value of the resource usage or resource histogram in the Gantt chart.</summary>
    [JsonPropertyName("left")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Left { get; init; }

    /// <summary>Specifies the start date of the task.</summary>
    [JsonPropertyName("startDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? StartDate { get; init; }

    /// <summary>Specifies the range end date for resource usage.</summary>
    [JsonPropertyName("to")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? To { get; init; }

    /// <summary>Defines the width of the resource usage or resource histogram.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>Indicates the amount of work allocated per day for the resource.</summary>
    [JsonPropertyName("workPerDay")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? WorkPerDay { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttCellSelectionMode>))]
public enum FusionGanttCellSelectionMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttChartType>))]
public enum FusionGanttChartType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttClipMode>))]
public enum FusionGanttClipMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttColumnMenuItems>))]
public enum FusionGanttColumnMenuItems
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

    /// <summary>EJ2's SortAscending.</summary>
    [JsonStringEnumMemberName("SortAscending")]
    SortAscending,

    /// <summary>EJ2's SortDescending.</summary>
    [JsonStringEnumMemberName("SortDescending")]
    SortDescending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttCommandButtonType>))]
public enum FusionGanttCommandButtonType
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

/// <summary>Defines the constraint types used for task scheduling.</summary>
public enum FusionGanttConstraintType
{
    /// <summary>EJ2's 1.</summary>
    AsLateAsPossible = 1,

    /// <summary>EJ2's 0.</summary>
    AsSoonAsPossible = 0,

    /// <summary>EJ2's 6.</summary>
    FinishNoEarlierThan = 6,

    /// <summary>EJ2's 7.</summary>
    FinishNoLaterThan = 7,

    /// <summary>EJ2's 3.</summary>
    MustFinishOn = 3,

    /// <summary>EJ2's 2.</summary>
    MustStartOn = 2,

    /// <summary>EJ2's 4.</summary>
    StartNoEarlierThan = 4,

    /// <summary>EJ2's 5.</summary>
    StartNoLaterThan = 5,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttContentType>))]
public enum FusionGanttContentType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttContextMenuItems>))]
public enum FusionGanttContextMenuItems
{
    /// <summary>EJ2's Add.</summary>
    [JsonStringEnumMemberName("Add")]
    Add,

    /// <summary>EJ2's AutoFit.</summary>
    [JsonStringEnumMemberName("AutoFit")]
    AutoFit,

    /// <summary>EJ2's AutoFitAll.</summary>
    [JsonStringEnumMemberName("AutoFitAll")]
    AutoFitAll,

    /// <summary>EJ2's Cancel.</summary>
    [JsonStringEnumMemberName("Cancel")]
    Cancel,

    /// <summary>EJ2's Convert.</summary>
    [JsonStringEnumMemberName("Convert")]
    Convert,

    /// <summary>EJ2's DeleteDependency.</summary>
    [JsonStringEnumMemberName("DeleteDependency")]
    DeleteDependency,

    /// <summary>EJ2's DeleteTask.</summary>
    [JsonStringEnumMemberName("DeleteTask")]
    DeleteTask,

    /// <summary>EJ2's Merge Task.</summary>
    [JsonStringEnumMemberName("Merge Task")]
    MergeTask,

    /// <summary>EJ2's Save.</summary>
    [JsonStringEnumMemberName("Save")]
    Save,

    /// <summary>EJ2's SortAscending.</summary>
    [JsonStringEnumMemberName("SortAscending")]
    SortAscending,

    /// <summary>EJ2's SortDescending.</summary>
    [JsonStringEnumMemberName("SortDescending")]
    SortDescending,

    /// <summary>EJ2's Split Task.</summary>
    [JsonStringEnumMemberName("Split Task")]
    SplitTask,

    /// <summary>EJ2's TaskInformation.</summary>
    [JsonStringEnumMemberName("TaskInformation")]
    TaskInformation,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttContextMenuType>))]
public enum FusionGanttContextMenuType
{
    /// <summary>EJ2's Content.</summary>
    [JsonStringEnumMemberName("Content")]
    Content,

    /// <summary>EJ2's Header.</summary>
    [JsonStringEnumMemberName("Header")]
    Header,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttDayOfWeek>))]
public enum FusionGanttDayOfWeek
{
    /// <summary>EJ2's Friday.</summary>
    [JsonStringEnumMemberName("Friday")]
    Friday,

    /// <summary>EJ2's Monday.</summary>
    [JsonStringEnumMemberName("Monday")]
    Monday,

    /// <summary>EJ2's Saturday.</summary>
    [JsonStringEnumMemberName("Saturday")]
    Saturday,

    /// <summary>EJ2's Sunday.</summary>
    [JsonStringEnumMemberName("Sunday")]
    Sunday,

    /// <summary>EJ2's Thursday.</summary>
    [JsonStringEnumMemberName("Thursday")]
    Thursday,

    /// <summary>EJ2's Tuesday.</summary>
    [JsonStringEnumMemberName("Tuesday")]
    Tuesday,

    /// <summary>EJ2's Wednesday.</summary>
    [JsonStringEnumMemberName("Wednesday")]
    Wednesday,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttDialogEffect>))]
public enum FusionGanttDialogEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttDialogFieldType>))]
public enum FusionGanttDialogFieldType
{
    /// <summary>EJ2's Advanced.</summary>
    [JsonStringEnumMemberName("Advanced")]
    Advanced,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Dependency.</summary>
    [JsonStringEnumMemberName("Dependency")]
    Dependency,

    /// <summary>EJ2's General.</summary>
    [JsonStringEnumMemberName("General")]
    General,

    /// <summary>EJ2's Notes.</summary>
    [JsonStringEnumMemberName("Notes")]
    Notes,

    /// <summary>EJ2's Resources.</summary>
    [JsonStringEnumMemberName("Resources")]
    Resources,

    /// <summary>EJ2's Segments.</summary>
    [JsonStringEnumMemberName("Segments")]
    Segments,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttDisplayMode>))]
public enum FusionGanttDisplayMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttDurationUnit>))]
public enum FusionGanttDurationUnit
{
    /// <summary>EJ2's Day.</summary>
    [JsonStringEnumMemberName("Day")]
    Day,

    /// <summary>EJ2's Hour.</summary>
    [JsonStringEnumMemberName("Hour")]
    Hour,

    /// <summary>EJ2's Minute.</summary>
    [JsonStringEnumMemberName("Minute")]
    Minute,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttEditMode>))]
public enum FusionGanttEditMode
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Dialog.</summary>
    [JsonStringEnumMemberName("Dialog")]
    Dialog,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttExcelBorderLineStyle>))]
public enum FusionGanttExcelBorderLineStyle
{
    /// <summary>EJ2's thick.</summary>
    [JsonStringEnumMemberName("thick")]
    Thick,

    /// <summary>EJ2's thin.</summary>
    [JsonStringEnumMemberName("thin")]
    Thin,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttExcelExportPropertiesExportType>))]
public enum FusionGanttExcelExportPropertiesExportType
{
    /// <summary>EJ2's AllPages.</summary>
    [JsonStringEnumMemberName("AllPages")]
    AllPages,

    /// <summary>EJ2's CurrentPage.</summary>
    [JsonStringEnumMemberName("CurrentPage")]
    CurrentPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttExcelHAlign>))]
public enum FusionGanttExcelHAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttExcelVAlign>))]
public enum FusionGanttExcelVAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttFilterHierarchyMode>))]
public enum FusionGanttFilterHierarchyMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttFilterType>))]
public enum FusionGanttFilterType
{
    /// <summary>EJ2's Excel.</summary>
    [JsonStringEnumMemberName("Excel")]
    Excel,

    /// <summary>EJ2's Menu.</summary>
    [JsonStringEnumMemberName("Menu")]
    Menu,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttFreeze>))]
public enum FusionGanttFreeze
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttGridLine>))]
public enum FusionGanttGridLine
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttHierarchyExportMode>))]
public enum FusionGanttHierarchyExportMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttIconPosition>))]
public enum FusionGanttIconPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttIndicatorType>))]
public enum FusionGanttIndicatorType
{
    /// <summary>EJ2's Shimmer.</summary>
    [JsonStringEnumMemberName("Shimmer")]
    Shimmer,

    /// <summary>EJ2's Spinner.</summary>
    [JsonStringEnumMemberName("Spinner")]
    Spinner,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttItemAlign>))]
public enum FusionGanttItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttItemType>))]
public enum FusionGanttItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttMenuOpenType>))]
public enum FusionGanttMenuOpenType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttMultipleExportType>))]
public enum FusionGanttMultipleExportType
{
    /// <summary>EJ2's AppendToSheet.</summary>
    [JsonStringEnumMemberName("AppendToSheet")]
    AppendToSheet,

    /// <summary>EJ2's NewSheet.</summary>
    [JsonStringEnumMemberName("NewSheet")]
    NewSheet,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttOverflowOption>))]
public enum FusionGanttOverflowOption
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttPageOrientation>))]
public enum FusionGanttPageOrientation
{
    /// <summary>EJ2's Landscape.</summary>
    [JsonStringEnumMemberName("Landscape")]
    Landscape,

    /// <summary>EJ2's Portrait.</summary>
    [JsonStringEnumMemberName("Portrait")]
    Portrait,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttPdfDashStyle>))]
public enum FusionGanttPdfDashStyle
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttPdfExportPropertiesExportType>))]
public enum FusionGanttPdfExportPropertiesExportType
{
    /// <summary>EJ2's AllData.</summary>
    [JsonStringEnumMemberName("AllData")]
    AllData,

    /// <summary>EJ2's CurrentViewData.</summary>
    [JsonStringEnumMemberName("CurrentViewData")]
    CurrentViewData,
}

/// <summary>Specifies the font family from the standard font.</summary>
public enum FusionGanttPdfFontFamily
{
    /// <summary>EJ2's 1.</summary>
    Courier = 1,

    /// <summary>EJ2's 0.</summary>
    Helvetica = 0,

    /// <summary>EJ2's 3.</summary>
    Symbol = 3,

    /// <summary>EJ2's 2.</summary>
    TimesRoman = 2,

    /// <summary>EJ2's 4.</summary>
    ZapfDingbats = 4,
}

/// <summary>public Enum for PdfFontStyle.</summary>
public enum FusionGanttPdfFontStyle
{
    /// <summary>EJ2's 1.</summary>
    Bold = 1,

    /// <summary>EJ2's 2.</summary>
    Italic = 2,

    /// <summary>EJ2's 0.</summary>
    Regular = 0,

    /// <summary>EJ2's 8.</summary>
    Strikeout = 8,

    /// <summary>EJ2's 4.</summary>
    Underline = 4,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttPdfHAlign>))]
public enum FusionGanttPdfHAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttPdfPageNumberType>))]
public enum FusionGanttPdfPageNumberType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttPdfPageSize>))]
public enum FusionGanttPdfPageSize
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

/// <summary>public Enum for public.</summary>
public enum FusionGanttPdfTextAlignment
{
    /// <summary>EJ2's 1.</summary>
    Center = 1,

    /// <summary>EJ2's 3.</summary>
    Justify = 3,

    /// <summary>EJ2's 0.</summary>
    Left = 0,

    /// <summary>EJ2's 2.</summary>
    Right = 2,
}

/// <summary>public Enum for the text rendering direction.</summary>
public enum FusionGanttPdfTextDirection
{
    /// <summary>EJ2's 1.</summary>
    LeftToRight = 1,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 2.</summary>
    RightToLeft = 2,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttPdfTheme>))]
public enum FusionGanttPdfTheme
{
    /// <summary>EJ2's Bootstrap.</summary>
    [JsonStringEnumMemberName("Bootstrap")]
    Bootstrap,

    /// <summary>EJ2's Bootstrap 4.</summary>
    [JsonStringEnumMemberName("Bootstrap 4")]
    Bootstrap4,

    /// <summary>EJ2's Fabric.</summary>
    [JsonStringEnumMemberName("Fabric")]
    Fabric,

    /// <summary>EJ2's Material.</summary>
    [JsonStringEnumMemberName("Material")]
    Material,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttPdfVAlign>))]
public enum FusionGanttPdfVAlign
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

/// <summary>public Enum for PdfVerticalAlignment.</summary>
public enum FusionGanttPdfVerticalAlignment
{
    /// <summary>EJ2's 2.</summary>
    Bottom = 2,

    /// <summary>EJ2's 1.</summary>
    Middle = 1,

    /// <summary>EJ2's 0.</summary>
    Top = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttResizeHandles>))]
public enum FusionGanttResizeHandles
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttRowPosition>))]
public enum FusionGanttRowPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttScheduleMode>))]
public enum FusionGanttScheduleMode
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Manual.</summary>
    [JsonStringEnumMemberName("Manual")]
    Manual,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttSelectionMode>))]
public enum FusionGanttSelectionMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttSelectionType>))]
public enum FusionGanttSelectionType
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttSortDirection>))]
public enum FusionGanttSortDirection
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttSplitterView>))]
public enum FusionGanttSplitterView
{
    /// <summary>EJ2's Chart.</summary>
    [JsonStringEnumMemberName("Chart")]
    Chart,

    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Grid.</summary>
    [JsonStringEnumMemberName("Grid")]
    Grid,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttTaskType>))]
public enum FusionGanttTaskType
{
    /// <summary>EJ2's FixedDuration.</summary>
    [JsonStringEnumMemberName("FixedDuration")]
    FixedDuration,

    /// <summary>EJ2's FixedUnit.</summary>
    [JsonStringEnumMemberName("FixedUnit")]
    FixedUnit,

    /// <summary>EJ2's FixedWork.</summary>
    [JsonStringEnumMemberName("FixedWork")]
    FixedWork,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttTimelineViewMode>))]
public enum FusionGanttTimelineViewMode
{
    /// <summary>EJ2's Day.</summary>
    [JsonStringEnumMemberName("Day")]
    Day,

    /// <summary>EJ2's Hour.</summary>
    [JsonStringEnumMemberName("Hour")]
    Hour,

    /// <summary>EJ2's Minutes.</summary>
    [JsonStringEnumMemberName("Minutes")]
    Minutes,

    /// <summary>EJ2's Month.</summary>
    [JsonStringEnumMemberName("Month")]
    Month,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Week.</summary>
    [JsonStringEnumMemberName("Week")]
    Week,

    /// <summary>EJ2's Year.</summary>
    [JsonStringEnumMemberName("Year")]
    Year,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttUndoRedoActions>))]
public enum FusionGanttUndoRedoActions
{
    /// <summary>EJ2's Add.</summary>
    [JsonStringEnumMemberName("Add")]
    Add,

    /// <summary>EJ2's ColumnReorder.</summary>
    [JsonStringEnumMemberName("ColumnReorder")]
    ColumnReorder,

    /// <summary>EJ2's ColumnResize.</summary>
    [JsonStringEnumMemberName("ColumnResize")]
    ColumnResize,

    /// <summary>EJ2's ColumnState.</summary>
    [JsonStringEnumMemberName("ColumnState")]
    ColumnState,

    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's Edit.</summary>
    [JsonStringEnumMemberName("Edit")]
    Edit,

    /// <summary>EJ2's Filtering.</summary>
    [JsonStringEnumMemberName("Filtering")]
    Filtering,

    /// <summary>EJ2's Indent.</summary>
    [JsonStringEnumMemberName("Indent")]
    Indent,

    /// <summary>EJ2's NextTimeSpan.</summary>
    [JsonStringEnumMemberName("NextTimeSpan")]
    NextTimeSpan,

    /// <summary>EJ2's Outdent.</summary>
    [JsonStringEnumMemberName("Outdent")]
    Outdent,

    /// <summary>EJ2's PreviousTimeSpan.</summary>
    [JsonStringEnumMemberName("PreviousTimeSpan")]
    PreviousTimeSpan,

    /// <summary>EJ2's RowDragAndDrop.</summary>
    [JsonStringEnumMemberName("RowDragAndDrop")]
    RowDragAndDrop,

    /// <summary>EJ2's Search.</summary>
    [JsonStringEnumMemberName("Search")]
    Search,

    /// <summary>EJ2's Sorting.</summary>
    [JsonStringEnumMemberName("Sorting")]
    Sorting,

    /// <summary>EJ2's TaskbarDragAndDrop.</summary>
    [JsonStringEnumMemberName("TaskbarDragAndDrop")]
    TaskbarDragAndDrop,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,

    /// <summary>EJ2's ZoomToFit.</summary>
    [JsonStringEnumMemberName("ZoomToFit")]
    ZoomToFit,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionGanttViewType>))]
public enum FusionGanttViewType
{
    /// <summary>EJ2's ProjectView.</summary>
    [JsonStringEnumMemberName("ProjectView")]
    ProjectView,

    /// <summary>EJ2's ResourceView.</summary>
    [JsonStringEnumMemberName("ResourceView")]
    ResourceView,
}
