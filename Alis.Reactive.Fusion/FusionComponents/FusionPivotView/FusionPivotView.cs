using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A pivot view: EJ2's PivotView, which summarizes rows of data in a table, a chart or both.
/// </summary>
[Mirrors("@syncfusion/ej2-pivotview", "PivotView")]
public sealed class FusionPivotView : FusionComponent
{
    /// <summary>It triggers when UI action begins in the Pivot Table.</summary>
    public Event<PivotActionBeginEventArgs> ActionBegin => Event<PivotActionBeginEventArgs>();

    /// <summary>It triggers when UI action in the Pivot Table completed.</summary>
    public Event<PivotActionCompleteEventArgs> ActionComplete => Event<PivotActionCompleteEventArgs>();

    /// <summary>It triggers when UI action failed to achieve the desired results in the Pivot Table.</summary>
    public Event<PivotActionFailureEventArgs> ActionFailure => Event<PivotActionFailureEventArgs>();

    /// <summary>It triggers after the response is returned from the service.</summary>
    public Event<AfterServiceInvokeEventArgs> AfterServiceInvoke => Event<AfterServiceInvokeEventArgs>();

    /// <summary>It allows to change the each cell value during engine populating.</summary>
    public Event<AggregateEventArgs> AggregateCellInfo => Event<AggregateEventArgs>();

    /// <summary>It triggers before aggregate type context menu opens.</summary>
    public Event<AggregateMenuOpenEventArgs> AggregateMenuOpen => Event<AggregateMenuOpenEventArgs>();

    /// <summary>Allows you to show a menu with built-in aggregate options displayed in the pivot button's dropdown icon of field list and groupingBar UI.</summary>
    public Property<IReadOnlyList<FusionPivotViewAggregateTypes>> AggregateTypes => Property<IReadOnlyList<FusionPivotViewAggregateTypes>>();

    /// <summary>Allows the built-in calculated field dialog to be displayed in the component.</summary>
    public Property<bool> AllowCalculatedField => Property<bool>();

    /// <summary>Allows you to change the appearance of the pivot table value cells with different style properties such as background color, font color, font family, and font size based on specific conditions.</summary>
    public Property<bool> AllowConditionalFormatting => Property<bool>();

    /// <summary>Allows large amounts of data to be loaded without any degradation of performance by compressing raw data on the basis of its uniqueness.</summary>
    public Property<bool> AllowDataCompression => Property<bool>();

    /// <summary>Allows the pivot table component to be updated only on demand, meaning, you can perform a variety of operations such as drag-and-drop fields between row, column, value and filter axes, apply sorting and filtering inside the Field List, resulting the field list UI would be updated on its own, but not the pivot table.</summary>
    public Property<bool> AllowDeferLayoutUpdate => Property<bool>();

    /// <summary>Allows to view the underlying raw data of a summarized cell in the pivot table.</summary>
    public Property<bool> AllowDrillThrough => Property<bool>();

    /// <summary>Allows the pivot table data to be exported as an Excel document.</summary>
    public Property<bool> AllowExcelExport => Property<bool>();

    /// <summary>Allows you to show the grouping UI in the pivot table that automatically groups date, time, number and string at runtime.</summary>
    public Property<bool> AllowGrouping => Property<bool>();

    /// <summary>Allows you to apply required number formatting to the pivot table values such as number, currency, percentage or other custom formats at runtime through a built-in dialog, invoked from the toolbar.</summary>
    public Property<bool> AllowNumberFormatting => Property<bool>();

    /// <summary>Allows the pivot table data to be exported as an PDF document.</summary>
    public Property<bool> AllowPdfExport => Property<bool>();

    /// <summary>It allows to set properties for exporting.</summary>
    public Event<BeforeExportEventArgs> BeforeExport => Event<BeforeExportEventArgs>();

    /// <summary>It triggers before service get invoked from client.</summary>
    public Event<BeforeServiceInvokeEventArgs> BeforeServiceInvoke => Event<BeforeServiceInvokeEventArgs>();

    /// <summary>It triggers when a value cell is clicked in the pivot table for Editing.</summary>
    public Event<BeginDrillThroughEventArgs> BeginDrillThrough => Event<BeginDrillThroughEventArgs>();

    /// <summary>It triggers before a calculated field created/edited during runtime.</summary>
    public Event<CalculatedFieldCreateEventArgs> CalculatedFieldCreate => Event<CalculatedFieldCreateEventArgs>();

    /// <summary>It triggers when a cell is clicked in the pivot table.</summary>
    public Event<CellClickEventArgs> CellClick => Event<CellClickEventArgs>();

    /// <summary>It triggers when a cell got selected in the pivot table.</summary>
    public Event<PivotCellSelectedEventArgs> CellSelected => Event<PivotCellSelectedEventArgs>();

    /// <summary>It triggers before a cell selected in pivot table.</summary>
    public Event<PivotCellSelectedEventArgs> CellSelecting => Event<PivotCellSelectedEventArgs>();

    /// <summary>Allows the table cell elements to be customized with either an HTML string or the element’s ID, that can be used to add additional HTML elements with custom formats to the cell elements that are displayed in the pivot table.</summary>
    public WriteOnly<string> CellTemplate => WriteOnly<string>();

    /// <summary>Allows the table cell elements to be customized with either an HTML string or the element’s ID, that can be used to add additional HTML elements with custom formats to the cell elements that are displayed in the pivot table. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<CellTemplateArgs, string> CellTemplateCallback => Callback<CellTemplateArgs, string>(name: "cellTemplate");

    /// <summary>Exports the currently rendered Pivot Chart to a file (for example, PNG, JPEG, SVG, or PDF), depending on the configured options.</summary>
    public void ChartExport<TRow>(Arg<FusionPivotViewBeforeExportEventArgsExportType> type, Arg<FusionPivotViewPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([type, pdfExportProperties, isMultipleExport]);

    /// <summary>Exports the currently rendered Pivot Chart to a file (for example, PNG, JPEG, SVG, or PDF), depending on the configured options.</summary>
    public void ChartExport<TRow>(Arg<FusionPivotViewBeforeExportEventArgsExportType> type, Arg<FusionPivotViewPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([type, pdfExportProperties]);

    /// <summary>Exports the currently rendered Pivot Chart to a file (for example, PNG, JPEG, SVG, or PDF), depending on the configured options.</summary>
    public void ChartExport(Arg<FusionPivotViewBeforeExportEventArgsExportType> type) => MethodAsync([type]);

    /// <summary>It triggers when the pivot chart series are created.</summary>
    public Event<ChartSeriesCreatedEventArgs> ChartSeriesCreated => Event<ChartSeriesCreatedEventArgs>();

    /// <summary>Allows a set of options to customize a pivot chart with a variety of settings, such as chart series, chart area, axis labels, legends, border, crosshairs, theme, title, tooltip, zooming, etc.</summary>
    public ChartSettingsModel ChartSettings => LiveObject<ChartSettingsModel>();

    /// <summary>Allows you to display the pivot chart with specific chart types from built-in chart options, invoked from the toolbar.</summary>
    public Property<IReadOnlyList<FusionPivotViewPivotSeriesChartSeriesType>> ChartTypes => Property<IReadOnlyList<FusionPivotViewPivotSeriesChartSeriesType>>();

    /// <summary>It allows to do changes before applying the conditional formatting.</summary>
    public Event<IConditionalFormatSettings> ConditionalFormatting => Event<IConditionalFormatSettings>();

    /// <summary>Opens the Calculated Field dialog to create or edit custom measures in the Pivot Table.</summary>
    public void CreateCalculatedFieldDialog() => Method();

    /// <summary>Allows you to add the CSS class name to the pivot table element.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
    public void CsvExport<TRow>(Arg<FusionPivotViewExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook, Arg<bool> isBlob) => Method([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook, isBlob]);

    /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
    public void CsvExport<TRow>(Arg<FusionPivotViewExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook) => Method([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook]);

    /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
    public void CsvExport<TRow>(Arg<FusionPivotViewExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => Method([excelExportProperties, isMultipleExport]);

    /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
    public void CsvExport<TRow>(Arg<FusionPivotViewExcelExportProperties<TRow>> excelExportProperties) => Method([excelExportProperties]);

    /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
    public void CsvExport() => Method();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>It triggers when the pivot table rendered.</summary>
    public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

    /// <summary>Allows the following pivot report information such as rows, columns, values, filters, etc., that are used to render the pivot table and field list.</summary>
    public DataSourceSettingsModel DataSourceSettings => LiveObject<DataSourceSettingsModel>();

    /// <summary>To destroy the PivotView elements.</summary>
    public void Destroy() => Method();

    /// <summary>It triggers when pivot table component getting destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Allow options to configure the view port as either pivot table or pivot chart or both table and chart.</summary>
    public DisplayOptionModel DisplayOption => LiveObject<DisplayOptionModel>();

    /// <summary>It triggers before the header to be either expanded or collapsed in the pivot table.</summary>
    public Event<DrillArgs> Drill => Event<DrillArgs>();

    /// <summary>It triggers when a value cell is clicked in the pivot table for Drill-Through.</summary>
    public Event<DrillThroughEventArgs> DrillThrough => Event<DrillThroughEventArgs>();

    /// <summary>It triggers when editing is made in the raw data of pivot table.</summary>
    public Event<EditCompletedEventArgs> EditCompleted => Event<EditCompletedEventArgs>();

    /// <summary>Allow options for performing CRUD operations, such as add, edit, delete, and update the raw items of any cell from the pivot table.</summary>
    public CellEditSettingsModel EditSettings => LiveObject<CellEditSettingsModel>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>It enables the search option in the field list UI, which can be used to search specific fields at runtime.</summary>
    public Property<bool> EnableFieldSearching => Property<bool>();

    /// <summary>Allows to restrict the cross-site scripting while using cell template, meaning it will remove the unwanted scripts,styles or HTML in your cell template.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Allows large amounts of data to be displayed page-by-page.</summary>
    public Property<bool> EnablePaging => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Allows you to sort individual value field and its aggregated values either in row or column axis to ascending or descending order.</summary>
    public Property<bool> EnableValueSorting => Property<bool>();

    /// <summary>Allows to load the large amounts of data without any performance degradation by rendering rows and columns only in the current content view port.</summary>
    public Property<bool> EnableVirtualization => Property<bool>();

    /// <summary>Mirrors EJ2's encodeHtml.</summary>
    public MethodResult<string> EncodeHtml(Arg<string> value) => Method<string>([value]);

    /// <summary>It triggers after the pivot engine populated and allows to customize the pivot datasource settings.</summary>
    public Event<EnginePopulatedEventArgs> EnginePopulated => Event<EnginePopulatedEventArgs>();

    /// <summary>It triggers before the pivot engine starts to populate and allows to customize the pivot datasource settings.</summary>
    public Event<EnginePopulatingEventArgs> EnginePopulating => Event<EnginePopulatingEventArgs>();

    /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionPivotViewExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook, Arg<bool> isBlob) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook, isBlob]);

    /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionPivotViewExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook]);

    /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionPivotViewExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

    /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
    public void ExcelExport<TRow>(Arg<FusionPivotViewExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

    /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
    public void ExcelExport() => MethodAsync();

    /// <summary>Allows you to export the pivot table data of all pages, i.e.</summary>
    public Property<bool> ExportAllPages => Property<bool>();

    /// <summary>Exports the Pivot Table data to the specified format, preserving structure when exporting to Excel.</summary>
    public void ExportAsPivot(Arg<FusionPivotViewPivotExportType> exportType) => Method([exportType]);

    /// <summary>Exports the Pivot Table data to the specified format, preserving structure when exporting to Excel.</summary>
    public void ExportAsPivot() => Method();

    /// <summary>It triggers when exporting to PDF, Excel, or CSV is complete.</summary>
    public Event<ExportCompleteEventArgs> ExportComplete => Event<ExportCompleteEventArgs>();

    /// <summary>It allows you to fetch the report names from specified storage.</summary>
    public Event<FetchReportArgs> FetchReport => Event<FetchReportArgs>();

    /// <summary>It triggers when a field drag (move) starts.</summary>
    public Event<FieldDragStartEventArgs> FieldDragStart => Event<FieldDragStartEventArgs>();

    /// <summary>It triggers before a field drops into any axis.</summary>
    public Event<FieldDropEventArgs> FieldDrop => Event<FieldDropEventArgs>();

    /// <summary>It allows to identify whether the field list updated or not.</summary>
    public Event<FieldListRefreshedEventArgs> FieldListRefreshed => Event<FieldListRefreshedEventArgs>();

    /// <summary>It triggers before removing the field from any axis during runtime.</summary>
    public Event<FieldRemoveEventArgs> FieldRemove => Event<FieldRemoveEventArgs>();

    /// <summary>Get the Pivot widget properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData(Arg<bool> isRemoveDatasource) => Method<string>([isRemoveDatasource]);

    /// <summary>Get the Pivot widget properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Allows the set of options to customize rows, columns, values cell and its content in the pivot table.</summary>
    public GridSettingsModel GridSettings => LiveObject<GridSettingsModel>();

    /// <summary>Allows a set of options for customizing the grouping bar UI with a variety of settings such as UI visibility to a specific view port, customizing the pivot button features such as filtering, sorting, changing aggregate types, removing any fields.</summary>
    public GroupingBarSettingsModel GroupingBarSettings => LiveObject<GroupingBarSettingsModel>();

    /// <summary>Allow the height of the pivot table to be set.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Allow the height of the pivot table to be set.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>It triggers when a hyperlink cell is clicked in the pivot table.</summary>
    public Event<HyperCellClickEventArgs> HyperlinkCellClick => Event<HyperCellClickEventArgs>();

    /// <summary>Allow a set of options to display a hyperlink to link data for individual cells that are shown in the pivot table.</summary>
    public HyperlinkSettingsModel HyperlinkSettings => LiveObject<HyperlinkSettingsModel>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Allows to load members inside the member filter dialog on-demand.</summary>
    public Property<bool> LoadOnDemandInMemberEditor => Property<bool>();

    /// <summary>Loads pivot Layout.</summary>
    public void LoadPersistData(Arg<string> persistData) => Method([persistData]);

    /// <summary>It allows to load the report from specified storage.</summary>
    public Event<LoadReportArgs> LoadReport => Event<LoadReportArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Allows you to set the limit for displaying members while loading large data in the member filter dialog.</summary>
    public Property<double> MaxNodeLimitInMemberEditor => Property<double>();

    /// <summary>Allows you to set the maximum number of raw data that used to view it in a data grid inside a new window while performing drill through on summarized cells in the pivot table.</summary>
    public Property<double> MaxRowsInDrillThrough => Property<double>();

    /// <summary>It triggers before member editor dialog opens.</summary>
    public Event<MemberEditorOpenEventArgs> MemberEditorOpen => Event<MemberEditorOpenEventArgs>();

    /// <summary>It triggers before the filtering applied.</summary>
    public Event<MemberFilteringEventArgs> MemberFiltering => Event<MemberFilteringEventArgs>();

    /// <summary>It allows to set the new report.</summary>
    public Event<NewReportArgs> NewReport => Event<NewReportArgs>();

    /// <summary>It triggers before number format is applied to specific field during runtime.</summary>
    public Event<NumberFormattingEventArgs> NumberFormatting => Event<NumberFormattingEventArgs>();

    /// <summary>It triggers after a field dropped into the axis.</summary>
    public Event<FieldDroppedEventArgs> OnFieldDropped => Event<FieldDroppedEventArgs>();

    /// <summary>It triggers before the sorting performed.</summary>
    public Event<HeadersSortEventArgs> OnHeadersSort => Event<HeadersSortEventArgs>();

    /// <summary>It allows any customization of Pivot cell style while PDF exporting.</summary>
    public Event<PdfCellRenderArgs> OnPdfCellRender => Event<PdfCellRenderArgs>();

    /// <summary>Configures paging settings to divide large datasets into smaller, manageable pages for display when enablePaging is set to true.</summary>
    public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>();

    /// <summary>Allows a set of options for customizing the paging UI with a variety of settings such as UI position, template and visibility to a specific axis info such as page size, paging data.</summary>
    public PagerSettingsModel PagerSettings => LiveObject<PagerSettingsModel>();

    /// <summary>Exports the current Pivot Table view to a PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionPivotViewPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([pdfExportProperties, isMultipleExport]);

    /// <summary>Exports the current Pivot Table view to a PDF document.</summary>
    public void PdfExport<TRow>(Arg<FusionPivotViewPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([pdfExportProperties]);

    /// <summary>Exports the current Pivot Table view to a PDF document.</summary>
    public void PdfExport() => MethodAsync();

    /// <summary>Prints the rendered Pivot Chart using the browser’s native print dialog.</summary>
    public void PrintChart() => Method();

    /// <summary>Refreshes the Pivot Table for blazor layoutRefresh is called for other base refresh is called.</summary>
    public void Refresh() => Method();

    /// <summary>It allows you to remove the current report from the specified storage.</summary>
    public Event<RemoveReportArgs> RemoveReport => Event<RemoveReportArgs>();

    /// <summary>It allows you to rename the current report.</summary>
    public Event<RenameReportArgs> RenameReport => Event<RenameReportArgs>();

    /// <summary>It allows you to save the report to the specified storage.</summary>
    public Event<SaveReportArgs> SaveReport => Event<SaveReportArgs>();

    /// <summary>Opens the Conditional Formatting dialog to create, edit, or remove rules applied to value cells in the Pivot Table.</summary>
    public void ShowConditionalFormattingDialog() => Method();

    /// <summary>Allows built-in popup field list to be enabled in the pivot table UI.</summary>
    public Property<bool> ShowFieldList => Property<bool>();

    /// <summary>Allows you to show the grouping bar UI in the pivot table that automatically populates fields from the bound report.</summary>
    public Property<bool> ShowGroupingBar => Property<bool>();

    /// <summary>Opens the Number Formatting dialog to configure numeric formats such as decimals, currency, and percentage for value fields.</summary>
    public void ShowNumberFormattingDialog() => Method();

    /// <summary>Allows you to show the toolbar UI that holds built-in toolbar options to accessing frequently used features like switching between pivot table and pivot chart, changing chart types, conditional formatting, number formatting, exporting, etc… with ease at runtime.</summary>
    public Property<bool> ShowToolbar => Property<bool>();

    /// <summary>Allows you to display the tooltip to the value cells either by mouse hovering or by touch in the pivot table.</summary>
    public Property<bool> ShowTooltip => Property<bool>();

    /// <summary>Allows you to create a pivot button with "Values" as a caption used to display in the grouping bar and field list UI.</summary>
    public Property<bool> ShowValuesButton => Property<bool>();

    /// <summary>Allows the appearance of the loading indicator to be customized with either an HTML string or the element’s ID, that can be used to displayed with custom formats in the pivot table.</summary>
    public WriteOnly<string> SpinnerTemplate => WriteOnly<string>();

    /// <summary>Allows the built-in toolbar options that used to access features like switching between pivot table and pivot chart, changing chart types, conditional formatting, number formatting, exporting, etc… with ease at runtime.</summary>
    public Property<IReadOnlyList<FusionPivotViewToolbar>?> Toolbar => Property<IReadOnlyList<FusionPivotViewToolbar>?>();

    /// <summary>Allows the built-in toolbar options that used to access features like switching between pivot table and pivot chart, changing chart types, conditional formatting, number formatting, exporting, etc… with ease at runtime.</summary>
    public LiveObjects<ItemModel> ToolbarObjects => LiveObjects<ItemModel>(name: "toolbar", nullable: true);

    /// <summary>It allows to change the toolbar items.</summary>
    public Event<ClickEventArgs> ToolbarClick => Event<ClickEventArgs>();

    /// <summary>It allows to change the toolbar items.</summary>
    public Event<ToolbarArgs> ToolbarRender => Event<ToolbarArgs>();

    /// <summary>It allows to define the "ID" of div which is used as template in toolbar panel.</summary>
    public WriteOnly<string> ToolbarTemplate => WriteOnly<string>();

    /// <summary>Allows the tooltip element to be customized with either an HTML string or the element’s ID, can be used to displayed with custom formats either by mouse hovering or by touch in the pivot table.</summary>
    public WriteOnly<string> TooltipTemplate => WriteOnly<string>();

    /// <summary>Allows the tooltip element to be customized with either an HTML string or the element’s ID, can be used to displayed with custom formats either by mouse hovering or by touch in the pivot table. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TooltipTemplateArgs, string> TooltipTemplateCallback => Callback<TooltipTemplateArgs, string>(name: "tooltipTemplate");

    /// <summary>Allow options for customizing the virtual scrolling experience in the pivot table.</summary>
    public VirtualScrollSettingsModel VirtualScrollSettings => LiveObject<VirtualScrollSettingsModel>();

    /// <summary>Allow the width of the pivot table to be set.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Allow the width of the pivot table to be set.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>The action begins event arguments provide information about the current UI action, such as the action name, current datasource settings, and the selected field information which are configured based on the UI actions like [drill down/up](../../pivotview/drill-down/#drill-down-and-drill-up), [value sorting](../../pivotview/sorting/#value-sorting), built-in [toolbar](../../pivotview/tool-bar/#built-in-toolbar-options) options, [grouping bar](../../pivotview/grouping-bar/) and [field list](../../pivotview/field-list/) buttons actions such as [sorting](../../pivotview/sorting/), [filtering](../../pivotview/filtering/), [editing](../../pivotview/calculated-field/#editing-through-the-field-list-and-the-groupingbar), [aggregate type](../../pivotview/aggregation/#modifying-aggregation-type-for-value-fields-at-runtime) change and so on, CRUD operation in [editing](../../pivotview/editing/) in the Pivot Table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotActionBeginEventArgs")]
    public sealed class PivotActionBeginEventArgs : JsObject
    {
        /// <summary>Defines name of the current UI action when it begins.</summary>
        public Property<string> ActionName => Property<string>(optional: true);

        /// <summary>Allow to restrict the current UI action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current data source settings information such as rows, columns, values, filters, etc., that are used to render the pivot table and field list.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the current field information on which field the action takes.</summary>
        public FieldItemInfo FieldInfo => LiveObject<FieldItemInfo>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The action complete event arguments provide information about the current UI action, such as the current action name, current datasource settings, selected field information, and the current action information which are configured based on the UI actions like [drill down/up](../../pivotview/drill-down/#drill-down-and-drill-up), [value sorting](../../pivotview/sorting/#value-sorting), built-in [toolbar](../../pivotview/tool-bar/#built-in-toolbar-options) options, [grouping bar](../../pivotview/grouping-bar/) and [field list](../../pivotview/field-list/) buttons actions such as [sorting](../../pivotview/sorting/), [filtering](../../pivotview/filtering/), [editing](../../pivotview/calculated-field/#editing-through-the-field-list-and-the-groupingbar), [aggregate type](../../pivotview/aggregation/#modifying-aggregation-type-for-value-fields-at-runtime) change and so on, CRUD operation in [editing](../../pivotview/editing/) in the Pivot Table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotActionCompleteEventArgs")]
    public sealed class PivotActionCompleteEventArgs : JsObject
    {
        /// <summary>Defines the unique information of the current UI action performed.</summary>
        public PivotActionInfo ActionInfo => LiveObject<PivotActionInfo>(optional: true, nullable: true);

        /// <summary>Defines name of the current UI action completed.</summary>
        public Property<string> ActionName => Property<string>(optional: true);

        /// <summary>Defines the current data source settings information such as rows, columns, values, filters, etc., that are used to render the pivot table and field list.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the current field information on which field the action takes.</summary>
        public FieldItemInfo FieldInfo => LiveObject<FieldItemInfo>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>When the current UI action fails to achieve the desired result, the action failure event arguments provide necessary information about the current UI action, such as the current action name and failure information which are configured based on the UI actions like [drill down/up](../../pivotview/drill-down/#drill-down-and-drill-up), [value sorting](../../pivotview/sorting/#value-sorting), built-in [toolbar](../../pivotview/tool-bar/#built-in-toolbar-options) options, [grouping bar](../../pivotview/grouping-bar/) and [field list](../../pivotview/field-list/) buttons actions such as [sorting](../../pivotview/sorting/), [filtering](../../pivotview/filtering/), [editing](../../pivotview/calculated-field/#editing-through-the-field-list-and-the-groupingbar), [aggregate type](../../pivotview/aggregation/#modifying-aggregation-type-for-value-fields-at-runtime) change and so on, CRUD operation in [editing](../../pivotview/editing/) in the Pivot Table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotActionFailureEventArgs")]
    public sealed class PivotActionFailureEventArgs : JsObject
    {
        /// <summary>Defines the name of the current action before it is completed.</summary>
        public Property<string> ActionName => Property<string>(optional: true);
    }

    /// <summary>Represents the arguments that provide necessary information about the service after it has been invoked.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "AfterServiceInvokeEventArgs")]
    public sealed class AfterServiceInvokeEventArgs : JsObject
    {
        /// <summary>Defines the current action performed during the service invocation.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Defines the response received from the service.</summary>
        public Property<string> Response => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The aggregate event arguments provide the necessary information on each pivot value cell framing in the pivot engine for pivot table render.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "AggregateEventArgs")]
    public sealed class AggregateEventArgs : JsObject
    {
        /// <summary>Defines the current aggregate type of the value cell.</summary>
        public Property<FusionPivotViewSummaryTypes> AggregateType => Property<FusionPivotViewSummaryTypes>(optional: true);

        /// <summary>Defines the actual data source collection that used to aggregate the value of the current cell.</summary>
        public LiveObjects<IDataSet> CellSets => LiveObjects<IDataSet>(optional: true);

        /// <summary>Defines the column header information of the value cell.</summary>
        public IAxisSet Column => LiveObject<IAxisSet>(optional: true);

        /// <summary>Defines whether the column header cell type is header or sub-total or grand-total.</summary>
        public Property<string> ColumnCellType => Property<string>(optional: true);

        /// <summary>Defines the field name of the value cell.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Defines the row header information of the value cell.</summary>
        public IAxisSet Row => LiveObject<IAxisSet>(optional: true);

        /// <summary>Defines whether the row header cell type is header or sub-total or grand-total.</summary>
        public Property<string> RowCellType => Property<string>(optional: true);

        /// <summary>Defines an option to restrict the number formating of the current value cell.</summary>
        public Property<bool> SkipFormatting => Property<bool>(optional: true);

        /// <summary>Defines the aggregate cell value of the current cell.</summary>
        public Property<double> Value => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The aggregate menu open event arguments provide the necessary information to customize the aggregate menu options before it opens.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "AggregateMenuOpenEventArgs")]
    public sealed class AggregateMenuOpenEventArgs : JsObject
    {
        /// <summary>Defines aggregate types collection that used to show it in the aggregate menu when it opens.</summary>
        public Property<IReadOnlyList<FusionPivotViewAggregateTypes>> AggregateTypes => Property<IReadOnlyList<FusionPivotViewAggregateTypes>>(optional: true);

        /// <summary>Defines an option to restrict the context menu from open.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the menu count to be displayed initially.</summary>
        public Property<int> DisplayMenuCount => Property<int>(optional: true);

        /// <summary>Defines the selected field name to open the aggregate menu.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The before export event arguments provides the necessary information to customize before exporting the file.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "BeforeExportEventArgs")]
    public sealed class BeforeExportEventArgs : JsObject
    {
        /// <summary>Defines option to disable the repeat headers.</summary>
        public Property<bool> AllowRepeatHeader => Property<bool>(optional: true);

        /// <summary>Defines the number of columns that will be exported for each PDF page.</summary>
        public Property<double> ColumnSize => Property<double>(optional: true);

        /// <summary>Determines if the table or chart will be exported to the current document.</summary>
        public Property<FusionPivotViewExportView> CurrentExportView => Property<FusionPivotViewExportView>(optional: true);

        /// <summary>Defines the additional settings for excel export such as multiple export, header, footer, etc.</summary>
        public ExcelExportProperties ExcelExportProperties => LiveObject<ExcelExportProperties>(optional: true, nullable: true);

        /// <summary>Defines exported field name.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Defines footer text.</summary>
        public Property<string> Footer => Property<string>(optional: true);

        /// <summary>Defines header text.</summary>
        public Property<string> Header => Property<string>(optional: true);

        /// <summary>Defines content height to be export.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>A file-like object of immutable, raw data.</summary>
        public ReadOnly<bool?> IsBlob => ReadOnly<bool?>(optional: true);

        /// <summary>Defines an option to export multiple pivot table to the same PDF file.</summary>
        public ReadOnly<bool?> IsMultipleExport => ReadOnly<bool?>(optional: true);

        /// <summary>Defines the page orientation of PDF export.</summary>
        public Property<FusionPivotViewPdfPageOrientation> Orientation => Property<FusionPivotViewPdfPageOrientation>(optional: true);

        /// <summary>Defines the additional settings for PDF export such as page size, orientation, header, footer, etc.</summary>
        public PdfExportProperties PdfExportProperties => LiveObject<PdfExportProperties>(optional: true, nullable: true);

        /// <summary>Specifies the margins of a PDF document when exporting a pivot table or pivot chart.</summary>
        public PdfMargins PdfMargins => LiveObject<PdfMargins>(optional: true, nullable: true);

        /// <summary>Defines the theme style for PDF.</summary>
        public PdfTheme Style => LiveObject<PdfTheme>(optional: true);

        /// <summary>Defines the pivot chart export type.</summary>
        public Property<FusionPivotViewBeforeExportEventArgsExportType> Type => Property<FusionPivotViewBeforeExportEventArgsExportType>(optional: true);

        /// <summary>Defines content width to be export.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Defines current excel work book that holds the pivot table information which will be used to export.</summary>
        public Workbook Workbook => LiveObject<Workbook>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines current excel work book that holds the pivot table information which will be used to export.</summary>
        public ReadOnly<Workbook?> WorkbookSource => ReadOnly<Workbook?>(name: "workbook", optional: true);
    }

    /// <summary>The before service invoke event arguments provide the necessary information about the service before it get invoked.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "BeforeServiceInvokeEventArgs")]
    public sealed class BeforeServiceInvokeEventArgs : JsObject
    {
        /// <summary>Defines the action which is being performed.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Defines the aggregate item.</summary>
        public IFieldOptions AggregatedItem => LiveObject<IFieldOptions>(optional: true, nullable: true);

        /// <summary>Defines the calculated item.</summary>
        public ICalculatedFields CalculatedItem => LiveObject<ICalculatedFields>(optional: true, nullable: true);

        /// <summary>Gets customProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeServiceInvokeEventArgsCustomProperties CustomProperties => LiveObject<BeforeServiceInvokeEventArgsCustomProperties>(optional: true);

        /// <summary>Defines the data source settings.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the drill item.</summary>
        public IDrilledItem DrillItem => LiveObject<IDrilledItem>(optional: true, nullable: true);

        /// <summary>Defines the raw data needs to be updated.</summary>
        public UpdateRawDataArgs EditArgs => LiveObject<UpdateRawDataArgs>(optional: true, nullable: true);

        /// <summary>Defines the options for customizing the excel document during export.</summary>
        public ExcelExportProperties ExcelExportProperties => LiveObject<ExcelExportProperties>(optional: true, nullable: true);

        /// <summary>Allows you to export the pivot table data of all pages.</summary>
        public Property<bool> ExportAllPages => Property<bool>(optional: true);

        /// <summary>Defines the raw data needs to be fetched.</summary>
        public FetchRawDataArgs FetchRawDataArgs => LiveObject<FetchRawDataArgs>(optional: true, nullable: true);

        /// <summary>Defines the filter item.</summary>
        public IFilter FilterItem => LiveObject<IFilter>(optional: true, nullable: true);

        /// <summary>Defines the hash string.</summary>
        public Property<string> Hash => Property<string>(optional: true);

        /// <summary>Gets internalProperties, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeServiceInvokeEventArgsInternalProperties InternalProperties => LiveObject<BeforeServiceInvokeEventArgsInternalProperties>(optional: true);

        /// <summary>Defines whether the pivot table's group settings are modified or not.</summary>
        public Property<bool> IsGroupingUpdated => Property<bool>(optional: true);

        /// <summary>Defines the member name.</summary>
        public ReadOnly<string?> MemberName => ReadOnly<string?>(optional: true);

        /// <summary>Defines the sort item.</summary>
        public ISort SortItem => LiveObject<ISort>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The begin drill-through event arguments provide the necessary information about the cell clicked on the pivot table for drill-through and editing.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "BeginDrillThroughEventArgs")]
    public sealed class BeginDrillThroughEventArgs : JsObject
    {
        /// <summary>Defines the current cell clicked information.</summary>
        public DrillThroughEventArgs CellInfo => LiveObject<DrillThroughEventArgs>();

        /// <summary>Defines the grid instance that used to customize the grid features such as grouping, filtering, sorting, etc., in the drill-through popup dialog.</summary>
        public GridObject GridObj => LiveObject<GridObject>();

        /// <summary>Defines the current event type.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The calculated field create event arguments provide the necessary information about the calculated field settings before it creates to update the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "CalculatedFieldCreateEventArgs")]
    public sealed class CalculatedFieldCreateEventArgs : JsObject
    {
        /// <summary>Defines current calculated field's information that used to modify and update.</summary>
        public ICalculatedFields CalculatedField => LiveObject<ICalculatedFields>(optional: true);

        /// <summary>Defines current calculated fields collection in the current pivot report.</summary>
        public LiveObjects<ICalculatedFieldSettings> CalculatedFieldSettings => LiveObjects<ICalculatedFieldSettings>(optional: true);

        /// <summary>Defines an option to restrict the calculated field create operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines current pivot report.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the field name to create/update the calculated field settings.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The cell click event arguments provides the necessary information about the cell clicked in the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "CellClickEventArgs")]
    public sealed class CellClickEventArgs : JsObject
    {
        /// <summary>Defines the cell element that is clicked.</summary>
        public ElementObject CurrentCell => LiveObject<ElementObject>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellClickEventArgsData Data => LiveObject<CellClickEventArgsData>();

        /// <summary>Defines the native event properties.</summary>
        public MouseEvent NativeEvent => LiveObject<MouseEvent>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the cell element that is clicked.</summary>
        public ReadOnly<ElementObject> CurrentCellSource => ReadOnly<ElementObject>(name: "currentCell");
    }

    /// <summary>The cell selected event arguments provide the necessary information about the pivot cells that have been selected.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotCellSelectedEventArgs")]
    public sealed class PivotCellSelectedEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the cell selection operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the index of the current selected cell.</summary>
        public IIndex CellIndex => LiveObject<IIndex>(optional: true);

        /// <summary>Defines the indexes of the current selected/deselected cells.</summary>
        public LiveObjects<ISelectedCell> CellIndexes => LiveObjects<ISelectedCell>(optional: true);

        /// <summary>Defines the currently selected/deselected cells.</summary>
        public LiveObjects<ElementObject> Cells => LiveObjects<ElementObject>(optional: true);

        /// <summary>Defines the element.</summary>
        public ElementObject CurrentCell => LiveObject<ElementObject>(nullable: true);

        /// <summary>Defines the cell element that is selected.</summary>
        public ElementObject CurrentTarget => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the current cell item.</summary>
        public IAxisSet Data => LiveObject<IAxisSet>(optional: true, nullable: true);

        /// <summary>Defines the whether the current cell is clicked of not.</summary>
        public Property<bool> IsCellClick => Property<bool>(optional: true);

        /// <summary>Defines whether the CTRL key is pressed or not.</summary>
        public Property<bool> IsCtrlPressed => Property<bool>(optional: true);

        /// <summary>Defines whether the SHIFT key is pressed or not.</summary>
        public Property<bool> IsShiftPressed => Property<bool>(optional: true);

        /// <summary>Defines the previously selected cell element.</summary>
        public ElementObject PreviousRowCell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected cell index.</summary>
        public Property<int> PreviousRowCellIndex => Property<int>(optional: true);

        /// <summary>Defines the collection of selected cells item.</summary>
        public LiveObjects<CellSelectedObject> SelectedCellsInfo => LiveObjects<CellSelectedObject>(optional: true, nullable: true);

        /// <summary>Defines the cell element that is selected.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the element.</summary>
        public ReadOnly<ElementObject?> CurrentCellSource => ReadOnly<ElementObject?>(name: "currentCell");

        /// <summary>Defines the cell element that is selected.</summary>
        public ReadOnly<ElementObject?> CurrentTargetSource => ReadOnly<ElementObject?>(name: "currentTarget", optional: true);

        /// <summary>Defines the previously selected cell element.</summary>
        public ReadOnly<ElementObject?> PreviousRowCellSource => ReadOnly<ElementObject?>(name: "previousRowCell", optional: true);

        /// <summary>Defines the cell element that is selected.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as PivotView.cellTemplate.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.cellTemplate")]
    public sealed class CellTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets cellInfo, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellTemplateArgsCellInfo CellInfo => LiveObject<CellTemplateArgsCellInfo>();

        /// <summary>Gets targetCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement TargetCell => LiveObject<HTMLElement>();

        /// <summary>Gets targetCell, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement> TargetCellSource => ReadOnly<HTMLElement>(name: "targetCell");
    }

    /// <summary>The chart series created event arguments provide the necessary information about the chart series that used to create the pivot chart.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ChartSeriesCreatedEventArgs")]
    public sealed class ChartSeriesCreatedEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the pivot chart rendering.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the collection of chart series information that used to render the pivot chart.</summary>
        public LiveObjects<SeriesModel> Series => LiveObjects<SeriesModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class ChartSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ChartSettingsModel")]
    public sealed class ChartSettingsModel : JsObject
    {
        /// <summary>Allow options for customizing the selection mode to be done either by a specific series or point or cluster or by dragging it to the pivot chart.</summary>
        public Property<FusionPivotViewAccumulationSelectionMode> AccumulationSelectionMode => Property<FusionPivotViewAccumulationSelectionMode>(optional: true);

        /// <summary>Allows you to change the background color of the chart series in the pivot chart.</summary>
        public Property<string?> Background => Property<string?>(optional: true);

        /// <summary>Allow options to customize the border of the chart series such as color and border size in the pivot chart.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Allow options to customize the chart area with a variety of settings such as background color, border, opacity and background image in the pivot chart.</summary>
        public ChartAreaModel ChartArea => LiveObject<ChartAreaModel>(optional: true);

        /// <summary>Allow options to customize the chart series with different settings such as fill color, animation of the series, series width, border, visibility of the series, opacity, chart series types, marker, tooltip, trendlines, etc., in the pivot chart.</summary>
        public PivotSeriesModel ChartSeries => LiveObject<PivotSeriesModel>(optional: true);

        /// <summary>Allows to specify the delimiter to split the column headers.</summary>
        public Property<string> ColumnDelimiter => Property<string>(optional: true);

        /// <summary>Allows to specify the column whose values will be considered to draw the pivot chart.</summary>
        public Property<string> ColumnHeader => Property<string>(optional: true);

        /// <summary>Allow options to customize the crosshair line with different settings such as color and width of the line, line types that are shown horizontally and vertically to indicate the value of the axis at the mouse hover or touch position in the pivot chart.</summary>
        public CrosshairSettingsModel Crosshair => LiveObject<CrosshairSettingsModel>(optional: true);

        /// <summary>Allows you to add a description of the pivot chart.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>Allows you to enable/disable the tooltip animation while performing the mouse move from one point to another in the pivot chart.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Allows to Enable or disable the border in pie and doughnut chart while mouse moving.</summary>
        public Property<bool> EnableBorderOnMouseMove => Property<bool>(optional: true);

        /// <summary>Allows you to render the pivot chart in canvas mode.</summary>
        public Property<bool> EnableCanvas => Property<bool>(optional: true);

        /// <summary>Allows the pivot chart to be exported to either PDF or PNG or JPEG or SVG filter formats.</summary>
        public Property<bool> EnableExport => Property<bool>(optional: true);

        /// <summary>It allows you to draw a pivot chart with multiple value fields as a single or stacked chart area.</summary>
        public Property<bool> EnableMultipleAxis => Property<bool>(optional: true);

        /// <summary>Enable or disable scroll bar while multiple axis.</summary>
        public Property<bool> EnableScrollOnMultiAxis => Property<bool>(optional: true);

        /// <summary>Allows you to draw points of the column type pivot chart series as side by side.</summary>
        public Property<bool> EnableSideBySidePlacement => Property<bool>(optional: true);

        /// <summary>Allows to set the labels placed smartly without overlapping.</summary>
        public Property<bool> EnableSmartLabels => Property<bool>(optional: true);

        /// <summary>Specifies whether point has to get highlighted or not.</summary>
        public Property<FusionPivotViewAccumulationSelectionMode> HighlightMode => Property<FusionPivotViewAccumulationSelectionMode>(optional: true);

        /// <summary>Specifies whether series or data point for accumulation chart has to be selected.</summary>
        public Property<FusionPivotViewSelectionPattern> HighlightPattern => Property<FusionPivotViewSelectionPattern>(optional: true);

        /// <summary>Allows you to perform multiple selection in the pivot chart.</summary>
        public Property<bool> IsMultiSelect => Property<bool>(optional: true);

        /// <summary>Allows you to render the pivot chart in a transposed manner or not.</summary>
        public Property<bool> IsTransposed => Property<bool>(optional: true);

        /// <summary>Allow options for customizing legends with different properties such as legend visibility, height, width, position, legend padding, alignment, textStyle, border, margin, background, opacity, description, tabIndex in the pivot chart.</summary>
        public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>(optional: true);

        /// <summary>Allow options to customize the left, right, top and bottom margins of the pivot chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Allows the chart series to be displayed, depending on the value fields specified, in either a stacked or single chart area.</summary>
        public Property<FusionPivotViewMultipleAxisMode> MultipleAxisMode => Property<FusionPivotViewMultipleAxisMode>(optional: true);

        /// <summary>Allows you to draw the chart series points with custom color in the pivot chart.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Allow options to customize the center of pie series chart with properties x and y.</summary>
        public PivotPieChartCenterModel PieCenter => LiveObject<PivotPieChartCenterModel>(optional: true);

        /// <summary>Allow options to customize the horizontal(row) axis with different properties such as labelIntersectAction, labelStyle, title, description, crosshairTooltip, labelFormat, titleStyle, plotOffset, edgeLabelPlacement, labelPlacement, tickPosition, opposedPosition, minor and major grid lines, minor and major tick lines, border, etc.</summary>
        public PivotAxisModel PrimaryXAxis => LiveObject<PivotAxisModel>(optional: true);

        /// <summary>Allow options to customize the vertical(value) axis with different properties such as labelIntersectAction, labelStyle, title, description, crosshairTooltip, labelFormat, titleStyle, plotOffset, edgeLabelPlacement, labelPlacement, tickPosition, opposedPosition, minor and major grid lines, minor and major tick lines, border, etc.</summary>
        public PivotAxisModel PrimaryYAxis => LiveObject<PivotAxisModel>(optional: true);

        /// <summary>Allows you to highlight a specific point of the series while rendering the pivot chart.</summary>
        public LiveObjects<IndexesModel> SelectedDataIndexes => LiveObjects<IndexesModel>(optional: true);

        /// <summary>Allow options for customizing the selection mode to be done either by a specific series or point or cluster or by dragging it to the pivot chart.</summary>
        public Property<FusionPivotViewChartSelectionMode> SelectionMode => Property<FusionPivotViewChartSelectionMode>(optional: true);

        /// <summary>Allows to display chart series in accordance with member name in all chart area.</summary>
        public Property<bool> ShowMemberSeries => Property<bool>(optional: true);

        /// <summary>Allows you to display the multi-level label feature in the pivot chart.</summary>
        public Property<bool> ShowMultiLevelLabels => Property<bool>(optional: true);

        /// <summary>Allows to display data points in different colors in multiple charts.</summary>
        public Property<bool> ShowPointColorByMembers => Property<bool>(optional: true);

        /// <summary>Allows you to add the subtitle to the pivot chart.</summary>
        public Property<string> SubTitle => Property<string>(optional: true);

        /// <summary>Allow options to customize the subtitle in the pivot chart with different properties such as fontStyle, font size, fontWeight, font color, testAlignment, fontFamily, opacity, textOverflow.</summary>
        public TitleSettingsModel SubTitleStyle => LiveObject<TitleSettingsModel>(optional: true);

        /// <summary>Allows you to highlight specific legends by clicking the mouse or by interacting with the keyboard in the pivot chart.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Allows you to draw a pivot chart with either material, fabric, bootstrap, highcontrast light, material dark, fabric dark, highcontrast, bootstrap dark, bootstrap4 theme.</summary>
        public Property<FusionPivotViewChartTheme> Theme => Property<FusionPivotViewChartTheme>(optional: true);

        /// <summary>Allows you to add title to the pivot chart.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Allow options to customize the title in the pivot chart with different properties such as fontStyle, font size, fontWeight, font color, testAlignment, fontFamily, opacity, textOverflow.</summary>
        public TitleSettingsModel TitleStyle => LiveObject<TitleSettingsModel>(optional: true);

        /// <summary>Allow options to customize the tooltip of the pivot chart with different properties such as visibility of the tooltip, enableMarker, fill color, opacity, header for tooltip, format, textStyle, template, border, enableAnimation.</summary>
        public PivotTooltipSettingsModel Tooltip => LiveObject<PivotTooltipSettingsModel>(optional: true);

        /// <summary>Allows the group separator to be shown to the values in the pivot chart.</summary>
        public Property<bool> UseGroupingSeparator => Property<bool>(optional: true);

        /// <summary>Allows you to draw a pivot chart with a specific value field during initial loading.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Allow options to customize the pivot chart zooming with different properties such as enablePinchZooming, enableSelectionZooming, enableDeferredZooming, enableMouseWheelZooming, zoom modes, toolbarItems, enableScrollbar and enablePan.</summary>
        public PivotZoomSettingsModel ZoomSettings => LiveObject<PivotZoomSettingsModel>(optional: true);
    }

    /// <summary>Allows a collection of values fields to change the appearance of the pivot table value cells with different style properties such as background color, font color, font family, and font size based on specific conditions.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IConditionalFormatSettings")]
    public sealed class IConditionalFormatSettings : JsObject
    {
        /// <summary>Allows to apply conditional formatting to the grand totals of row and column axis in the pivot table.</summary>
        public Property<bool> ApplyGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows you to choose the operator type such as equals, greater than, less than, etc.</summary>
        public Property<FusionPivotViewCondition> Conditions => Property<FusionPivotViewCondition>(optional: true);

        /// <summary>Allows to set the header text of a specific row/column field to apply conditional formatting.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Allows to set the value field name to apply conditional formatting.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Allows to set the custom styles for the formatting applied values in the pivot table.</summary>
        public IStyle Style => LiveObject<IStyle>(optional: true);

        /// <summary>Allows you to set the start value for applying conditional formatting.</summary>
        public Property<double> Value1 => Property<double>(optional: true);

        /// <summary>Allows you to set the end value for applying conditional formatting.</summary>
        public Property<double> Value2 => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Workbook class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Workbook")]
    public sealed class Workbook : JsObject
    {
        /// <summary>Mirrors EJ2's csvLineSeparator.</summary>
        public Property<FusionPivotViewCsvLineSeparator> CsvLineSeparator => Property<FusionPivotViewCsvLineSeparator>();

        /// <summary>Mirrors EJ2's csvQualifier.</summary>
        public Property<string> CsvQualifier => Property<string>();

        /// <summary>Checks if given year is a leap year.</summary>
        public MethodResult<bool> IsLeapYear(Arg<int> year) => Method<bool>([year]);

        /// <summary>Mirrors EJ2's save.</summary>
        public void Save(Arg<string> fileName, Arg<string> proxyUrl) => Method([fileName, proxyUrl]);

        /// <summary>Mirrors EJ2's save.</summary>
        public void Save(Arg<string> fileName) => Method([fileName]);

        /// <summary>Returns a Promise with a Blob based on the specified BlobSaveType and optional encoding.</summary>
        public void SaveAsBlob(Arg<FusionPivotViewBlobSaveType> blobSaveType, Arg<string> encodingType) => MethodAsync([blobSaveType, encodingType]);

        /// <summary>Returns a Promise with a Blob based on the specified BlobSaveType and optional encoding.</summary>
        public void SaveAsBlob(Arg<FusionPivotViewBlobSaveType> blobSaveType) => MethodAsync([blobSaveType]);
    }

    /// <summary>What EJ2 passes or holds as PivotView.dataBound.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.dataBound")]
    public sealed class DataBoundEventArgs : JsObject
    {
    }

    /// <summary>Interface for a class DataSourceSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "DataSourceSettingsModel")]
    public sealed class DataSourceSettingsModel : JsObject
    {
        /// <summary>Allows to perform filter operation based on the selective headers used to be displayed in the pivot table.</summary>
        public Property<bool> AllowLabelFilter => Property<bool>(optional: true);

        /// <summary>Allows to perform filter operation based on the selective filter members of the specific fields used to be displayed in the pivot table.</summary>
        public Property<bool> AllowMemberFilter => Property<bool>(optional: true);

        /// <summary>Allows to perform filter operation based only on value fields and its resultant aggregated values over other fields defined in row and column axes that used to be displayed in the pivot table.</summary>
        public Property<bool> AllowValueFilter => Property<bool>(optional: true);

        /// <summary>Allows to show the value field header always in pivot table, even if it holds a single field in the value field axis.</summary>
        public Property<bool> AlwaysShowValueHeader => Property<bool>(optional: true);

        /// <summary>Allows you to set the credential information to access the specified SSAS cube.</summary>
        public AuthenticationModel Authentication => LiveObject<AuthenticationModel>(optional: true);

        /// <summary>Allows to create new calculated fields from the bound data source or using simple formula with basic arithmetic operators in the pivot table.</summary>
        public LiveObjects<CalculatedFieldSettingsModel> CalculatedFieldSettings => LiveObjects<CalculatedFieldSettingsModel>(optional: true);

        /// <summary>Allows to set the database name of SSAS cube as string type that used to retrieve the data from the specified connection string.</summary>
        public Property<string> Catalog => Property<string>(optional: true);

        /// <summary>Allows specific fields associated with field information that needs to be displayed in column axis of pivot table.</summary>
        public LiveObjects<FieldOptionsModel> Columns => LiveObjects<FieldOptionsModel>(optional: true);

        /// <summary>Allows a collection of values fields to change the appearance of the pivot table value cells with different style properties such as background color, font color, font family, and font size based on specific conditions.</summary>
        public LiveObjects<ConditionalFormatSettingsModel> ConditionalFormatSettings => LiveObjects<ConditionalFormatSettingsModel>(optional: true);

        /// <summary>Allows you to set the SSAS cube name as string type that used to retrieve data for pivot table rendering.</summary>
        public Property<string> Cube => Property<string>(optional: true);

        /// <summary>Allows specific fields used to display their the headers to be either expanded or collapsed in the pivot table.</summary>
        public LiveObjects<DrillOptionsModel> DrilledMembers => LiveObjects<DrillOptionsModel>(optional: true);

        /// <summary>Allows to show custom string to the empty value cells that used to display in the pivot table.</summary>
        public Property<string> EmptyCellsTextContent => Property<string>(optional: true);

        /// <summary>Allows to perform sort operation to order members of a specific fields either in ascending or descending that used to be displayed in the pivot table.</summary>
        public Property<bool> EnableSorting => Property<bool>(optional: true);

        /// <summary>Allows you to restrict the specific field(s) from displaying it in the field list UI.</summary>
        public Property<IReadOnlyList<string>> ExcludeFields => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Allows you to either expand or collapse all the headers that are displayed in the pivot table.</summary>
        public Property<bool> ExpandAll => Property<bool>(optional: true);

        /// <summary>Allows specific fields associated with field information that can be used while creating fieldlist.</summary>
        public LiveObjects<FieldOptionsModel> FieldMapping => LiveObjects<FieldOptionsModel>(optional: true);

        /// <summary>Allows specific fields associated with either selective or conditional-based filter members that used to be displayed in the pivot table.</summary>
        public LiveObjects<FilterModel> FilterSettings => LiveObjects<FilterModel>(optional: true);

        /// <summary>Allows to filter the values in other axis based on the collection of filter fields in pivot table.</summary>
        public LiveObjects<FieldOptionsModel> Filters => LiveObjects<FieldOptionsModel>(optional: true);

        /// <summary>Allows specific fields used to display the values with specific format that used to be displayed in the pivot table.</summary>
        public LiveObjects<FormatSettingsModel> FormatSettings => LiveObjects<FormatSettingsModel>(optional: true);

        /// <summary>Allows the grand totals to be displayed at the top or bottom of the pivot table's row and column axes.</summary>
        public Property<FusionPivotViewGrandTotalsPosition> GrandTotalsPosition => Property<FusionPivotViewGrandTotalsPosition>(optional: true);

        /// <summary>Allows specific fields to group their data on the basis of their type.</summary>
        public LiveObjects<GroupSettingsModel> GroupSettings => LiveObjects<GroupSettingsModel>(optional: true);

        /// <summary>Allows you to set the specific culture code as number type to render pivot table with desired localization.</summary>
        public Property<double> LocaleIdentifier => Property<double>(optional: true);

        /// <summary>Allows to set the mode of rendering the pivot table.</summary>
        public Property<FusionPivotViewRenderMode> Mode => Property<FusionPivotViewRenderMode>(optional: true);

        /// <summary>Allows to set the provider type to identify the given connection is either Relational or SSAS to render the pivot table and field list.</summary>
        public Property<FusionPivotViewProviderType> ProviderType => Property<FusionPivotViewProviderType>(optional: true);

        /// <summary>Allows you to assign multiple roles to the OLAP cube, separated by commas, each of which can access only restricted OLAP cube information such as measures, dimensions, and more that can be rendered in the pivot table.</summary>
        public Property<string> Roles => Property<string>(optional: true);

        /// <summary>Allows specific fields associated with field information that needs to be displayed in row axis of pivot table.</summary>
        public LiveObjects<FieldOptionsModel> Rows => LiveObjects<FieldOptionsModel>(optional: true);

        /// <summary>Allows the pivot button with specific value field caption along with the aggregation type, to be displayed in the grouping bar and field list UI.</summary>
        public Property<bool> ShowAggregationOnValueField => Property<bool>(optional: true);

        /// <summary>Allows to show or hide grand totals in column axis of the pivot table.</summary>
        public Property<bool> ShowColumnGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows to show or hide sub-totals in column axis of the pivot table.</summary>
        public Property<bool> ShowColumnSubTotals => Property<bool>(optional: true);

        /// <summary>Allows to show or hide grand totals in both rows and columns axis of the pivot table.</summary>
        public Property<bool> ShowGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows the undefined headers to be displayed in the pivot table, when the specific field(s) are not defined in the raw data.</summary>
        public Property<bool> ShowHeaderWhenEmpty => Property<bool>(optional: true);

        /// <summary>Allows to show or hide grand totals in row axis of the pivot table.</summary>
        public Property<bool> ShowRowGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows to show or hide sub-totals in row axis of the pivot table.</summary>
        public Property<bool> ShowRowSubTotals => Property<bool>(optional: true);

        /// <summary>Allows to show or hide sub-totals in both rows and columns axis of the pivot table.</summary>
        public Property<bool> ShowSubTotals => Property<bool>(optional: true);

        /// <summary>Allows specific fields associated with sort settings to order their members either in ascending or descending that used to be displayed in the pivot table.</summary>
        public LiveObjects<SortModel> SortSettings => LiveObjects<SortModel>(optional: true);

        /// <summary>Allows the row and column sub-totals to be displayed at the top or bottom of the header group in the pivot table.</summary>
        public Property<FusionPivotViewSubTotalsPosition> SubTotalsPosition => Property<FusionPivotViewSubTotalsPosition>(optional: true);

        /// <summary>Allows to define the data source type.</summary>
        public Property<FusionPivotViewDataSourceType> Type => Property<FusionPivotViewDataSourceType>(optional: true);

        /// <summary>Service endpoint URL used by the data source to process requests and retrieve data for rendering the Pivot Table and Field List.</summary>
        public Property<string> Url => Property<string>(optional: true);

        /// <summary>Allows you to set the value fields that to be plotted either in row or column axis in the pivot table.</summary>
        public Property<string> ValueAxis => Property<string>(optional: true);

        /// <summary>Allows you to display the value headers based on the index position in row or column axis in the pivot table.</summary>
        public Property<int> ValueIndex => Property<int>(optional: true);

        /// <summary>Allows to sort individual value field and its aggregated values either in row or column axis to ascending or descending order.</summary>
        public ValueSortSettingsModel ValueSortSettings => LiveObject<ValueSortSettingsModel>(optional: true);

        /// <summary>Allows specific fields associated with field information that needs to be displayed as aggregated numeric values in pivot table.</summary>
        public LiveObjects<FieldOptionsModel> Values => LiveObjects<FieldOptionsModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PivotView.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class DisplayOption.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "DisplayOptionModel")]
    public sealed class DisplayOptionModel : JsObject
    {
        /// <summary>Allows you to set the primary view to be either table or chart.The available options are: Table: Allows you to display the pivot table as primary view.</summary>
        public Property<FusionPivotViewExportView> Primary => Property<FusionPivotViewExportView>(optional: true);

        /// <summary>Allows you to choose the view port as either table or chart or both table and chart.</summary>
        public Property<FusionPivotViewView> View => Property<FusionPivotViewView>(optional: true);
    }

    /// <summary>The drill event arguments provide the necessary information about the pivot cell that performing drill operation.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "DrillArgs")]
    public sealed class DrillArgs : JsObject
    {
        /// <summary>Defines an option to restrict the drill operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current cell drill information.</summary>
        public IDrilledItem DrillInfo => LiveObject<IDrilledItem>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The drill-through event arguments provides the necessary information about the cell clicked in the pivot table for drill-through.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "DrillThroughEventArgs")]
    public sealed class DrillThroughEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the drill-through operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the column header of the clicked cell.</summary>
        public Property<string> ColumnHeaders => Property<string>();

        /// <summary>Defines the cell item that is clicked.</summary>
        public IAxisSet CurrentCell => LiveObject<IAxisSet>();

        /// <summary>Defines the cell element that is clicked.</summary>
        public ElementObject CurrentTarget => LiveObject<ElementObject>();

        /// <summary>Defines the grid cell information that used to render multiple header rows(stacked headers) on the Grid header in drill-through popup dialog.</summary>
        public LiveObjects<ColumnModel> GridColumns => LiveObjects<ColumnModel>(optional: true);

        /// <summary>Defines the actual cell set information about the clicked cell.</summary>
        public LiveObjects<IDataSet> RawData => LiveObjects<IDataSet>();

        /// <summary>Defines the row header of the clicked cell.</summary>
        public Property<string> RowHeaders => Property<string>();

        /// <summary>Defines the actual value of the clicked cell.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the cell element that is clicked.</summary>
        public ReadOnly<ElementObject> CurrentTargetSource => ReadOnly<ElementObject>(name: "currentTarget");
    }

    /// <summary>The event argument which holds the editing information of the raw data made in corresponding aggregated cell.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "EditCompletedEventArgs")]
    public sealed class EditCompletedEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the pivot table update.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the edited raw data.</summary>
        public LiveObjects<IDataSet> CurrentData => LiveObjects<IDataSet>();

        /// <summary>Defines the actual raw data.</summary>
        public LiveObjects<IDataSet> PreviousData => LiveObjects<IDataSet>();

        /// <summary>Defines the index position of the actual raw data.</summary>
        public Property<IReadOnlyList<double>> PreviousPosition => Property<IReadOnlyList<double>>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class CellEditSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "CellEditSettingsModel")]
    public sealed class CellEditSettingsModel : JsObject
    {
        /// <summary>Allows to add a new record to the data grid used to update the appropriate cells in the pivot table.</summary>
        public Property<bool> AllowAdding => Property<bool>(optional: true);

        /// <summary>Allows an additional column appended in the data grid layout holds the command buttons to perform the CRUD operations to edit, delete, and update the raw items to the data grid that used to update the appropriate cells in the pivot table.</summary>
        public Property<bool> AllowCommandColumns => Property<bool>(optional: true);

        /// <summary>Allows to delete the existing record from the data grid that used to update the appropriate cells in the pivot table.</summary>
        public Property<bool> AllowDeleting => Property<bool>(optional: true);

        /// <summary>Allows to restrict CRUD operations by double-clicking the appropriate value cell in the pivot table.</summary>
        public Property<bool> AllowEditOnDblClick => Property<bool>(optional: true);

        /// <summary>Allows to edit the existing record in the data grid that used to update the appropriate cells in the pivot table.</summary>
        public Property<bool> AllowEditing => Property<bool>(optional: true);

        /// <summary>Allows direct editing of a value cell without opening the edit dialog.</summary>
        public Property<bool> AllowInlineEditing => Property<bool>(optional: true);

        /// <summary>Allow options for performing CRUD operations with different modes in the data grid that used to update the appropriate cells in the pivot table.</summary>
        public Property<FusionPivotViewEditMode> Mode => Property<FusionPivotViewEditMode>(optional: true);

        /// <summary>Allows to show the confirmation dialog to save and discard CRUD operations performed in the data grid that used to update the appropriate cells in the pivot table.</summary>
        public Property<bool> ShowConfirmDialog => Property<bool>(optional: true);

        /// <summary>Allows to show the confirmation dialog to delete any records from the data grid.</summary>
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

    /// <summary>The engine populated event arguments provides the necessary information about the engine populated using updated report.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "EnginePopulatedEventArgs")]
    public sealed class EnginePopulatedEventArgs : JsObject
    {
        /// <summary>Defines the updated report to get updated pivot table cell collection and field list information.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true, nullable: true);

        /// <summary>Defines the updated field list information from the populated engine to update the field list.</summary>
        public IFieldListOptions PivotFieldList => LiveObject<IFieldListOptions>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The engine populating event arguments provides the necessary information to customize the report before populating the pivot engine.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "EnginePopulatingEventArgs")]
    public sealed class EnginePopulatingEventArgs : JsObject
    {
        /// <summary>Defines current report.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The export complete event arguments provide the necessary information about the exported data after completing the file export.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ExportCompleteEventArgs")]
    public sealed class ExportCompleteEventArgs : JsObject
    {
        /// <summary>Defines the current export type such as PDF, Excel, and CSV.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The fetch report event arguments provides the necessary information to fetch reports from storage.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FetchReportArgs")]
    public sealed class FetchReportArgs : JsObject
    {
        /// <summary>Defines the report list from storage.</summary>
        public Property<IReadOnlyList<string>> ReportName => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The field drag start event arguments provides the necessary information about the drag field and its axis.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FieldDragStartEventArgs")]
    public sealed class FieldDragStartEventArgs : JsObject
    {
        /// <summary>Defines the axis where the field is dragged.</summary>
        public Property<string> Axis => Property<string>(optional: true);

        /// <summary>Defines an option to restrict the field drag operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines current report.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines drag field item.</summary>
        public IFieldOptions FieldItem => LiveObject<IFieldOptions>(optional: true);

        /// <summary>Defines drag field name.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The field drop event arguments provides the necessary information to customize the drop field and its drop axis.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FieldDropEventArgs")]
    public sealed class FieldDropEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the field drop operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines current report.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the axis where the field has been dragged.</summary>
        public Property<string> DraggedAxis => Property<string>(optional: true);

        /// <summary>Defines the axis where the field will drop.</summary>
        public Property<string> DropAxis => Property<string>(optional: true);

        /// <summary>Defines drop field item.</summary>
        public IFieldOptions DropField => LiveObject<IFieldOptions>(optional: true);

        /// <summary>Defines drop field position.</summary>
        public Property<double> DropPosition => Property<double>(optional: true);

        /// <summary>Defines drop field name.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The field list refreshed event arguments provide the necessary information to render the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FieldListRefreshedEventArgs")]
    public sealed class FieldListRefreshedEventArgs : JsObject
    {
        /// <summary>Defines the current report.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The field remove event arguments provide the necessary information about the selected field information before it removes.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FieldRemoveEventArgs")]
    public sealed class FieldRemoveEventArgs : JsObject
    {
        /// <summary>Defines the axis name where the selected field would be removed.</summary>
        public Property<string> Axis => Property<string>(optional: true);

        /// <summary>Defines an option to restrict the field remove operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current pivot report.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the selected field information.</summary>
        public IFieldOptions FieldItem => LiveObject<IFieldOptions>(optional: true);

        /// <summary>Defines the selected field name to remove from the current pivot report.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class GridSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "GridSettingsModel")]
    public sealed class GridSettingsModel : JsObject
    {
        /// <summary>Allows the component to be fit based on the width of its columns.</summary>
        public Property<bool> AllowAutoResizing => Property<bool>(optional: true);

        /// <summary>Allows to reorder a specific column header from one index to another index in the pivot table by drag-and-drop.</summary>
        public Property<bool> AllowReordering => Property<bool>(optional: true);

        /// <summary>Allows the columns to be resized by clicking and dragging the right edge of the column headers.</summary>
        public Property<bool> AllowResizing => Property<bool>(optional: true);

        /// <summary>Allows a row or column or cell to be highlighted by simply clicking or arrow key in the pivot table.</summary>
        public Property<bool> AllowSelection => Property<bool>(optional: true);

        /// <summary>Allow to enable the content of the cells to be wrapped when they exceed the width of the cells in the pivot table.</summary>
        public Property<bool> AllowTextWrap => Property<bool>(optional: true);

        /// <summary>Allows the contents of the cell overflow to be displayed in the pivot table.</summary>
        public Property<FusionPivotViewClipMode> ClipMode => Property<FusionPivotViewClipMode>(optional: true);

        /// <summary>Allow to set width to the pivot table columns commonly.</summary>
        public Property<double> ColumnWidth => Property<double>(optional: true);

        /// <summary>Allows to show built-in context with pre-defined menu option or custom menu options by simply right clicking on the pivot table cell.</summary>
        public Property<IReadOnlyList<FusionPivotViewGridSettingsContextMenuItems>?> ContextMenuItems => Property<IReadOnlyList<FusionPivotViewGridSettingsContextMenuItems>?>(optional: true);

        /// <summary>Allows to show built-in context with pre-defined menu option or custom menu options by simply right clicking on the pivot table cell.</summary>
        public WriteOnly<IReadOnlyList<FusionPivotViewContextMenuItemModel>?> ContextMenuItemsObjects => WriteOnly<IReadOnlyList<FusionPivotViewContextMenuItemModel>?>(name: "contextMenuItems", optional: true);

        /// <summary>Allow the options for customizing the cell borders of each cell to be displayed in the pivot table.</summary>
        public Property<FusionPivotViewGridLine> GridLines => Property<FusionPivotViewGridLine>(optional: true);

        /// <summary>Allow the height of the pivot table content to be set, meaning that the height given should be applied without considering the column headers in the pivot table.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Allow the height of the pivot table content to be set, meaning that the height given should be applied without considering the column headers in the pivot table.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Specifies the layout options for displaying the pivot table in either a compact or tabular format.</summary>
        public Property<FusionPivotViewGridLayout> Layout => Property<FusionPivotViewGridLayout>(optional: true);

        /// <summary>Allow options to print either the current page shown in the pivot table on its own or the entire pivot table.</summary>
        public Property<FusionPivotViewExcelExportPropertiesExportType> PrintMode => Property<FusionPivotViewExcelExportPropertiesExportType>(optional: true);

        /// <summary>Allow to set height to the pivot table rows commonly.</summary>
        public Property<double?> RowHeight => Property<double?>(optional: true);

        /// <summary>Allows to highlight specific row in the pivot table during initial rendering.</summary>
        public Property<int> SelectedRowIndex => Property<int>(optional: true);

        /// <summary>Allows the options for customizing the content of the cells to be wrapped in either rows and column headers or values or both headers and values in the pivot table.</summary>
        public TextWrapSettings TextWrapSettings => LiveObject<TextWrapSettings>(optional: true);

        /// <summary>Allow to set width of the pivot table.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Allow to set width of the pivot table.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class GroupingBarSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "GroupingBarSettingsModel")]
    public sealed class GroupingBarSettingsModel : JsObject
    {
        /// <summary>Allows to restrict the pivot buttons that were used to drag on runtime in the Grouping Bar UI.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>(optional: true);

        /// <summary>Allow options to show the Grouping Bar UI to specific view port such as either pivot table or pivot chart or both table and chart.</summary>
        public Property<FusionPivotViewView> DisplayMode => Property<FusionPivotViewView>(optional: true);

        /// <summary>Allows to show an additional UI along with the Grouping Bar UI, which contains the fields that aren't bound in the current report.</summary>
        public Property<bool> ShowFieldsPanel => Property<bool>(optional: true);

        /// <summary>Allows to show or hide the filter icon that used to be displayed on the pivot button of the Grouping Bar UI.</summary>
        public Property<bool> ShowFilterIcon => Property<bool>(optional: true);

        /// <summary>Allows to show or hide the remove icon that used to be displayed in the pivot button of the Grouping Bar UI.</summary>
        public Property<bool> ShowRemoveIcon => Property<bool>(optional: true);

        /// <summary>Allows to show or hide the sort icon that used to be displayed in the pivot button of the Grouping Bar UI.</summary>
        public Property<bool> ShowSortIcon => Property<bool>(optional: true);

        /// <summary>Allows to show or hide the value type icon that used to be displayed in the pivot button of the Grouping Bar UI.</summary>
        public Property<bool> ShowValueTypeIcon => Property<bool>(optional: true);
    }

    /// <summary>The hyperlink cell click event arguments provides the necessary information about the cell clicked in the pivot table for hyperlink.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "HyperCellClickEventArgs")]
    public sealed class HyperCellClickEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the hyperlink cell click operation.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the cell element that is clicked.</summary>
        public ElementObject CurrentCell => LiveObject<ElementObject>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public HyperCellClickEventArgsData Data => LiveObject<HyperCellClickEventArgsData>();

        /// <summary>Defines the native event properties.</summary>
        public MouseEvent NativeEvent => LiveObject<MouseEvent>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the cell element that is clicked.</summary>
        public ReadOnly<ElementObject> CurrentCellSource => ReadOnly<ElementObject>(name: "currentCell");
    }

    /// <summary>Interface for a class HyperlinkSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "HyperlinkSettingsModel")]
    public sealed class HyperlinkSettingsModel : JsObject
    {
        /// <summary>Allow options for setting the visibility of hyperlink based on specific condition.</summary>
        public LiveObjects<ConditionalSettingsModel> ConditionalSettings => LiveObjects<ConditionalSettingsModel>(optional: true);

        /// <summary>Allows to add the CSS class name to the hyperlink options.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Header caption (row or column) used to set the visibility of hyperlink in the cells based on specific row or column header.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>Allows to set the visibility of hyperlink in column headers that are currently shown in the pivot table.</summary>
        public Property<bool> ShowColumnHeaderHyperlink => Property<bool>(optional: true);

        /// <summary>Allows to set the visibility of hyperlink in all cells that are currently shown in the pivot table.</summary>
        public Property<bool> ShowHyperlink => Property<bool>(optional: true);

        /// <summary>Allows to set the visibility of hyperlink in row headers that are currently shown in the pivot table.</summary>
        public Property<bool> ShowRowHeaderHyperlink => Property<bool>(optional: true);

        /// <summary>Allows to set the visibility of hyperlink in summary cells that are currently shown in the pivot table.</summary>
        public Property<bool> ShowSummaryCellHyperlink => Property<bool>(optional: true);

        /// <summary>Allows to set the visibility of hyperlink in value cells that are currently shown in the pivot table.</summary>
        public Property<bool> ShowValueCellHyperlink => Property<bool>(optional: true);
    }

    /// <summary>The load report event arguments provides the necessary information to load the report.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "LoadReportArgs")]
    public sealed class LoadReportArgs : JsObject
    {
        /// <summary>Defines current report.</summary>
        public Property<string> Report => Property<string>(optional: true);

        /// <summary>Defines report name to load.</summary>
        public Property<string> ReportName => Property<string>(optional: true);
    }

    /// <summary>The member editor open event arguments provide the necessary information about the selected field and its filter settings on before filter popup opens.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "MemberEditorOpenEventArgs")]
    public sealed class MemberEditorOpenEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the member editor popup from open.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the selected field name to perform filtering.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Defines selected field's filter settings.</summary>
        public IFilter FilterSetting => LiveObject<IFilter>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The member filtering event arguments provides the necessary information about the filtering which is performing.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "MemberFilteringEventArgs")]
    public sealed class MemberFilteringEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the filtering operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current report.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the filter settings that is currently applied.</summary>
        public IFilter FilterSettings => LiveObject<IFilter>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The new report event arguments provides the necessary information to create a new report.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "NewReportArgs")]
    public sealed class NewReportArgs : JsObject
    {
        /// <summary>Defines current report.</summary>
        public Property<string> Report => Property<string>(optional: true);
    }

    /// <summary>The number formatting event arguments provide the necessary information about the format settings of the selected field before it creates to update the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "NumberFormattingEventArgs")]
    public sealed class NumberFormattingEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the format field create operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the selected field name that used to apply the number formatting.</summary>
        public Property<string> FormatName => Property<string>(optional: true);

        /// <summary>Defines the current format settings collection.</summary>
        public LiveObjects<IFormatSettings> FormatSettings => LiveObjects<IFormatSettings>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The field dropped event arguments provides the necessary information about the dropped field and its dropped axis.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FieldDroppedEventArgs")]
    public sealed class FieldDroppedEventArgs : JsObject
    {
        /// <summary>Defines current report.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the axis where the field has been dropped.</summary>
        public Property<string> DroppedAxis => Property<string>(optional: true);

        /// <summary>Defines the dropped field item.</summary>
        public IFieldOptions DroppedField => LiveObject<IFieldOptions>(optional: true);

        /// <summary>Defines the position where the field has been dropped.</summary>
        public Property<double> DroppedPosition => Property<double>(optional: true);

        /// <summary>Defines the dropped field name.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Defines the current sorting information such as field name, sort order and members which is to be sorted.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "HeadersSortEventArgs")]
    public sealed class HeadersSortEventArgs : JsObject
    {
        /// <summary>Defines an option to restrict the unwanted custom sorting operation.</summary>
        public Property<bool> IsOrderChanged => Property<bool>(name: "IsOrderChanged", optional: true);

        /// <summary>Defines the name of the field to be sorted.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Defines the hierarchy.</summary>
        public Property<string> LevelName => Property<string>(optional: true);

        /// <summary>Defines the sort order for the members to be sorted.</summary>
        public Property<FusionPivotViewSorting> SortOrder => Property<FusionPivotViewSorting>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The PDF cell render event arguments provides the necessary information to customize the pivot cells while PDF exporting.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PdfCellRenderArgs")]
    public sealed class PdfCellRenderArgs : JsObject
    {
        /// <summary>Defines the current PDF cell.</summary>
        public PdfGridCell Cell => LiveObject<PdfGridCell>(optional: true);

        /// <summary>Defines the current cell's PDF column, which is used to customize the column width.</summary>
        public PdfGridColumn Column => LiveObject<PdfGridColumn>(optional: true);

        /// <summary>Defines the current cell item.</summary>
        public IAxisSet PivotCell => LiveObject<IAxisSet>(optional: true, nullable: true);

        /// <summary>Defines the style of the current cell.</summary>
        public PdfStyle Style => LiveObject<PdfStyle>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class PageSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PageSettingsModel")]
    public sealed class PageSettingsModel : JsObject
    {
        /// <summary>Allows to set the total number of records to be displayed on each page of the pivot table’s column axis.</summary>
        public Property<double> ColumnPageSize => Property<double>(optional: true);

        /// <summary>Allows to set the current column page number to be displayed in the pivot table.</summary>
        public Property<double> CurrentColumnPage => Property<double>(optional: true);

        /// <summary>Allows to set the current row page number to be displayed in the pivot table.</summary>
        public Property<double> CurrentRowPage => Property<double>(optional: true);

        /// <summary>Allows to set the total number of records to be displayed on each page of the pivot table’s row axis.</summary>
        public Property<double> RowPageSize => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PagerSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PagerSettingsModel")]
    public sealed class PagerSettingsModel : JsObject
    {
        /// <summary>Allows to choose from a variety of page sizes in the Paging UI that can be used to display the pivot table's columns.</summary>
        public Property<IReadOnlyList<double>> ColumnPageSizes => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Allows the Paging UI to be displayed with the absolute minimum of information by hiding all paging data except for the navigation options.</summary>
        public Property<bool> EnableCompactView => Property<bool>(optional: true);

        /// <summary>When the property is set to “true”, it allows to display the row and column paging options as vice versa.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Allows to display the Pager UI either at top or bottom of the Pivot Table UI.</summary>
        public Property<FusionPivotViewGrandTotalsPosition> Position => Property<FusionPivotViewGrandTotalsPosition>(optional: true);

        /// <summary>Allows to choose from a variety of page sizes in the Paging UI that can be used to display the pivot table's rows.</summary>
        public Property<IReadOnlyList<double>> RowPageSizes => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Allows to show column page size information in the Pager UI.</summary>
        public Property<bool> ShowColumnPageSize => Property<bool>(optional: true);

        /// <summary>Allows to show or hide column paging options in the Pager UI.</summary>
        public Property<bool> ShowColumnPager => Property<bool>(optional: true);

        /// <summary>Allows to show row page size information in the Pager UI.</summary>
        public Property<bool> ShowRowPageSize => Property<bool>(optional: true);

        /// <summary>Allows to show or hide row paging options in the Pager UI.</summary>
        public Property<bool> ShowRowPager => Property<bool>(optional: true);

        /// <summary>Allows the Pager UI to be customized by using an HTML string or the element's ID to display custom elements instead of the standard ones.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>The remove report event arguments provides the necessary information to remove the report.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "RemoveReportArgs")]
    public sealed class RemoveReportArgs : JsObject
    {
        /// <summary>Defines current report.</summary>
        public Property<string> Report => Property<string>(optional: true);

        /// <summary>Defines report name to remove the report.</summary>
        public Property<string> ReportName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The rename report event arguments provides the necessary information to rename the report.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "RenameReportArgs")]
    public sealed class RenameReportArgs : JsObject
    {
        /// <summary>Defines whether report already exist with this name or not.</summary>
        public Property<bool> IsReportExists => Property<bool>(optional: true);

        /// <summary>Defines rename of current report.</summary>
        public Property<string> Rename => Property<string>(optional: true);

        /// <summary>Defines current report.</summary>
        public Property<string> Report => Property<string>(optional: true);

        /// <summary>Defines current report name to rename.</summary>
        public Property<string> ReportName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The save report event arguments provides the necessary information to save the report.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "SaveReportArgs")]
    public sealed class SaveReportArgs : JsObject
    {
        /// <summary>Defines current dataSource.</summary>
        public Property<string> Report => Property<string>(optional: true);

        /// <summary>Defines report name to save.</summary>
        public Property<string> ReportName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionPivotViewItemAlign> Align => Property<FusionPivotViewItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionPivotViewOverflowOption> Overflow => Property<FusionPivotViewOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionPivotViewDisplayMode> ShowTextOn => Property<FusionPivotViewDisplayMode>(optional: true);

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
        public Property<FusionPivotViewItemType> Type => Property<FusionPivotViewItemType>(optional: true);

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

    /// <summary>The toolbar event arguments provides the necessary information to customize options of the toolbar creating.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ToolbarArgs")]
    public sealed class ToolbarArgs : JsObject
    {
        /// <summary>Defines the collection of items used to add or remove items to create as toolbar options.</summary>
        public LiveObjects<ItemModel> CustomToolbar => LiveObjects<ItemModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PivotView.tooltipTemplate.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.tooltipTemplate")]
    public sealed class TooltipTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets aggregateType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AggregateType => Property<string>();

        /// <summary>Gets columnFields, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnFields => Property<string>();

        /// <summary>Gets columnHeaders, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnHeaders => Property<string>();

        /// <summary>Gets rowFields, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RowFields => Property<string>();

        /// <summary>Gets rowHeaders, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RowHeaders => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets valueField, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ValueField => Property<string>();
    }

    /// <summary>Interface for a class VirtualScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "VirtualScrollSettingsModel")]
    public sealed class VirtualScrollSettingsModel : JsObject
    {
        /// <summary>Allows to show only the current view page while performing virtual scrolling, or also show the previous and next page in the pivot table.</summary>
        public Property<bool> AllowSinglePage => Property<bool>(optional: true);
    }

    /// <summary>Allows the following pivot report information such as rows, columns, values, filters, etc., that are used to render the pivot table and field list.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IDataOptions")]
    public sealed class IDataOptions : JsObject
    {
        /// <summary>Allows to perform filter operation based on the selective headers used to be displayed in the pivot table.</summary>
        public Property<bool> AllowLabelFilter => Property<bool>(optional: true);

        /// <summary>Allows to perform filter operation based on the selective filter members of the specific fields used to be displayed in the pivot table.</summary>
        public Property<bool> AllowMemberFilter => Property<bool>(optional: true);

        /// <summary>Allows to perform filter operation based only on value fields and its resultant aggregated values over other fields defined in row and column axes that used to be displayed in the pivot table.</summary>
        public Property<bool> AllowValueFilter => Property<bool>(optional: true);

        /// <summary>Allows to show the value field header always in pivot table, even if it holds a single field in the value field axis.</summary>
        public Property<bool> AlwaysShowValueHeader => Property<bool>(optional: true);

        /// <summary>Allows you to set the credential information to access the specified SSAS cube.</summary>
        public IAuthenticationInfo Authentication => LiveObject<IAuthenticationInfo>(optional: true);

        /// <summary>Allows to create new calculated fields from the bound data source or using simple formula with basic arithmetic operators in the pivot table.</summary>
        public LiveObjects<ICalculatedFieldSettings> CalculatedFieldSettings => LiveObjects<ICalculatedFieldSettings>(optional: true);

        /// <summary>Allows to set the database name of SSAS cube as string type that used to retrieve the data from the specified connection string.</summary>
        public Property<string> Catalog => Property<string>(optional: true);

        /// <summary>Allows specific fields associated with field information that needs to be displayed in column axis of pivot table.</summary>
        public LiveObjects<IFieldOptions> Columns => LiveObjects<IFieldOptions>(optional: true);

        /// <summary>Allows a collection of values fields to change the appearance of the pivot table value cells with different style properties such as background color, font color, font family, and font size based on specific conditions.</summary>
        public LiveObjects<IConditionalFormatSettings> ConditionalFormatSettings => LiveObjects<IConditionalFormatSettings>(optional: true);

        /// <summary>Allows you to set the SSAS cube name as string type that used to retrieve data for pivot table rendering.</summary>
        public Property<string> Cube => Property<string>(optional: true);

        /// <summary>Allows specific fields used to display their the headers to be either expanded or collapsed in the pivot table.</summary>
        public LiveObjects<IDrillOptions> DrilledMembers => LiveObjects<IDrillOptions>(optional: true);

        /// <summary>Allows to show custom string to the empty value cells that used to display in the pivot table.</summary>
        public Property<string> EmptyCellsTextContent => Property<string>(optional: true);

        /// <summary>Allows to perform sort operation to order members of a specific fields either in ascending or descending that used to be displayed in the pivot table.</summary>
        public Property<bool> EnableSorting => Property<bool>(optional: true);

        /// <summary>Allows you to restrict the specific field(s) from displaying it in the field list UI.</summary>
        public Property<IReadOnlyList<string>> ExcludeFields => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Allows you to either expand or collapse all the headers that are displayed in the pivot table.</summary>
        public Property<bool> ExpandAll => Property<bool>(optional: true);

        /// <summary>Allows specific fields associated with field information that can be used while creating fieldlist.</summary>
        public LiveObjects<IFieldOptions> FieldMapping => LiveObjects<IFieldOptions>(optional: true);

        /// <summary>Allows specific fields associated with either selective or conditional-based filter members that used to be displayed in the pivot table.</summary>
        public LiveObjects<IFilter> FilterSettings => LiveObjects<IFilter>(optional: true);

        /// <summary>Allows to filter the values in other axis based on the collection of filter fields in pivot table.</summary>
        public LiveObjects<IFieldOptions> Filters => LiveObjects<IFieldOptions>(optional: true);

        /// <summary>Allows specific fields used to display the values with specific format that used to be displayed in the pivot table.</summary>
        public LiveObjects<IFormatSettings> FormatSettings => LiveObjects<IFormatSettings>(optional: true);

        /// <summary>Allows the grand totals to be position at first position in the row and column axis of the pivot table.</summary>
        public Property<FusionPivotViewGrandTotalsPosition> GrandTotalsPosition => Property<FusionPivotViewGrandTotalsPosition>(optional: true);

        /// <summary>Allows specific fields to group their data on the basis of their type.</summary>
        public LiveObjects<IGroupSettings> GroupSettings => LiveObjects<IGroupSettings>(optional: true);

        /// <summary>Allows you to set the specific culture code as number type to render pivot table with desired localization.</summary>
        public Property<double> LocaleIdentifier => Property<double>(optional: true);

        /// <summary>Allows to set the mode of rendering the pivot table.</summary>
        public Property<FusionPivotViewRenderMode> Mode => Property<FusionPivotViewRenderMode>(optional: true);

        /// <summary>Allows to set the provider type to identify the given connection is either Relational or SSAS to render the pivot table and field list.</summary>
        public Property<FusionPivotViewProviderType> ProviderType => Property<FusionPivotViewProviderType>(optional: true);

        /// <summary>Allows you to assign multiple roles to the OLAP cube, separated by commas, each of which can access only restricted OLAP cube information such as measures, dimensions, and more that can be rendered in the pivot table.</summary>
        public Property<string> Roles => Property<string>(optional: true);

        /// <summary>Allows specific fields associated with field information that needs to be displayed in row axis of pivot table.</summary>
        public LiveObjects<IFieldOptions> Rows => LiveObjects<IFieldOptions>(optional: true);

        /// <summary>Allows the pivot button with specific value field caption along with the aggregation type, to be displayed in the grouping bar and field list UI.</summary>
        public Property<bool> ShowAggregationOnValueField => Property<bool>(optional: true);

        /// <summary>Allows to show or hide grand totals in column axis of the pivot table.</summary>
        public Property<bool> ShowColumnGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows to show or hide sub-totals in column axis of the pivot table.</summary>
        public Property<bool> ShowColumnSubTotals => Property<bool>(optional: true);

        /// <summary>Allows to show or hide grand totals in both rows and columns axis of the pivot table.</summary>
        public Property<bool> ShowGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows the undefined headers to be displayed in the pivot table, when the specific field(s) are not defined in the raw data.</summary>
        public Property<bool> ShowHeaderWhenEmpty => Property<bool>(optional: true);

        /// <summary>Allows to show or hide grand totals in row axis of the pivot table.</summary>
        public Property<bool> ShowRowGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows to show or hide sub-totals in row axis of the pivot table.</summary>
        public Property<bool> ShowRowSubTotals => Property<bool>(optional: true);

        /// <summary>Allows to show or hide sub-totals in both rows and columns axis of the pivot table.</summary>
        public Property<bool> ShowSubTotals => Property<bool>(optional: true);

        /// <summary>Allows specific fields associated with sort settings to order their members either in ascending or descending that used to be displayed in the pivot table.</summary>
        public LiveObjects<ISort> SortSettings => LiveObjects<ISort>(optional: true);

        /// <summary>Allows the row and column sub-totals to be displayed at the top or bottom of the header group in the pivot table.</summary>
        public Property<FusionPivotViewSubTotalsPosition> SubTotalsPosition => Property<FusionPivotViewSubTotalsPosition>(optional: true);

        /// <summary>Allows to define the data source type.</summary>
        public Property<FusionPivotViewDataSourceType> Type => Property<FusionPivotViewDataSourceType>(optional: true);

        /// <summary>Allows to set the URL as string type, which helps to identify the service endpoint where the data are processed and retrieved to render the pivot table and field list.</summary>
        public Property<string> Url => Property<string>(optional: true);

        /// <summary>Allows you to set the value fields that to be plotted either in row or column axis in the pivot table.</summary>
        public Property<string> ValueAxis => Property<string>(optional: true);

        /// <summary>Allows you to display the value headers based on the index position in row or column axis in the pivot table.</summary>
        public Property<int> ValueIndex => Property<int>(optional: true);

        /// <summary>Allows to sort individual value field and its aggregated values either in row or column axis to ascending or descending order.</summary>
        public IValueSortSettings ValueSortSettings => LiveObject<IValueSortSettings>(optional: true);

        /// <summary>Allows specific fields associated with field information that needs to be displayed as aggregated numeric values in pivot table.</summary>
        public LiveObjects<IFieldOptions> Values => LiveObjects<IFieldOptions>(optional: true);
    }

    /// <summary>Allows to configure the specific field information during UI operation at runtime.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FieldItemInfo")]
    public sealed class FieldItemInfo : JsObject
    {
        /// <summary>Specifies the axis name where the field currently exists.</summary>
        public Property<string> Axis => Property<string>(optional: true);

        /// <summary>Specifies the field information as an object.</summary>
        public IFieldOptions FieldItem => LiveObject<IFieldOptions>(optional: true);

        /// <summary>Specifies the field name.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Specifies the position of the field in the axis.</summary>
        public Property<double> Position => Property<double>(optional: true);
    }

    /// <summary>Defines the unique information of the current UI action performed such as sorting, filtering, drill, editing, report manipulation, summarization, etc.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotActionInfo")]
    public sealed class PivotActionInfo : JsObject
    {
        /// <summary>Defines the selected calculated field’s settings that used to create new calculated fields from the bound data source or using simple formula with basic arithmetic operators in the pivot table.</summary>
        public ICalculatedFieldSettings CalculatedFieldInfo => LiveObject<ICalculatedFieldSettings>(optional: true);

        /// <summary>Defines the current condition formatting settings that used to change the appearance of the pivot table value cells with different style properties such as background color, font color, font family, and font size based on specific conditions.</summary>
        public LiveObjects<IConditionalFormatSettings> ConditionalFormattingInfo => LiveObjects<IConditionalFormatSettings>(optional: true);

        /// <summary>Defines the selected field’s drilled members settings that used to display the headers to be either expanded or collapsed in the pivot table.</summary>
        public IDrillOptions DrillInfo => LiveObject<IDrillOptions>(optional: true);

        /// <summary>Defines the edited information such as current edit type, action and its edited record information such as edited data, previous data and index positions of before editing performed.</summary>
        public PivotEditInfo EditInfo => LiveObject<PivotEditInfo>(optional: true);

        /// <summary>Defines the export information such as current export type and its additional settings such as page size, orientation, header, footer, etc.</summary>
        public PivotExportInfo ExportInfo => LiveObject<PivotExportInfo>(optional: true);

        /// <summary>Defines the selected field’s filter settings with either selective or conditional-based filter members that used to be displayed in the pivot table.</summary>
        public IFilter FilterInfo => LiveObject<IFilter>(optional: true);

        /// <summary>Defines the current format settings that used to display the values with specific format that used to be displayed in the pivot table.</summary>
        public LiveObjects<IFormatSettings> NumberFormattingInfo => LiveObjects<IFormatSettings>(optional: true);

        /// <summary>Defines the report name that used to create, load, rename save and save as current report.</summary>
        public Property<string> ReportName => Property<string>(optional: true);

        /// <summary>Defines the report name that used to create, load, rename save and save as current report.</summary>
        public WriteOnly<FusionPivotViewPivotReportInfo> ReportNameObject => WriteOnly<FusionPivotViewPivotReportInfo>(name: "reportName", optional: true);

        /// <summary>Defines the selected field’s sort settings to order their members either in ascending or descending that used to be displayed in the pivot table.</summary>
        public ISort SortInfo => LiveObject<ISort>(optional: true);

        /// <summary>Defines the current toolbar information such as current display options and its settings such as chart settings, grid settings, etc.</summary>
        public PivotToolbarInfo ToolbarInfo => LiveObject<PivotToolbarInfo>(optional: true);

        /// <summary>Defines the current value sort settings from current pivot report.</summary>
        public IValueSortSettings ValueSortInfo => LiveObject<IValueSortSettings>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IDataSet.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IDataSet")]
    public sealed class IDataSet : JsObject
    {
    }

    /// <summary>Allows you to configure the pivot cell information retrieved from the data source.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IAxisSet")]
    public sealed class IAxisSet : JsObject
    {
        /// <summary>It allows to set the actual text.</summary>
        public WriteOnly<double> ActualTextNumber => WriteOnly<double>(name: "actualText", optional: true);

        /// <summary>It allows to set the actual text.</summary>
        public WriteOnly<string> ActualText => WriteOnly<string>(optional: true);

        /// <summary>It allows to set actual value of the cell.</summary>
        public Property<double> ActualValue => Property<double>(optional: true);

        /// <summary>It allows to set the axis name of the member.</summary>
        public Property<string> Axis => Property<string>(optional: true);

        /// <summary>It allows to set column index to the cell.</summary>
        public Property<int> ColIndex => Property<int>(optional: true);

        /// <summary>It allows to set column ordinal of the cell.</summary>
        public Property<double> ColOrdinal => Property<double>(optional: true);

        /// <summary>It allows to set column span to the cell.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Specifies the column header of a value cell.</summary>
        public WriteOnly<DateTime> ColumnHeadersDate => WriteOnly<DateTime>(name: "columnHeaders", optional: true);

        /// <summary>Specifies the column header of a value cell.</summary>
        public WriteOnly<double> ColumnHeadersNumber => WriteOnly<double>(name: "columnHeaders", optional: true);

        /// <summary>Specifies the column header of a value cell.</summary>
        public WriteOnly<string> ColumnHeaders => WriteOnly<string>(optional: true);

        /// <summary>It allows to custom class names to the cell.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>It allows set the formatted date string of the cell.</summary>
        public WriteOnly<double> DateTextNumber => WriteOnly<double>(name: "dateText", optional: true);

        /// <summary>It allows set the formatted date string of the cell.</summary>
        public WriteOnly<string> DateText => WriteOnly<string>(optional: true);

        /// <summary>It allows to set depth of the cell.</summary>
        public Property<double> Depth => Property<double>(optional: true);

        /// <summary>It allows to set the visibility of hyperlink to the cell.</summary>
        public Property<bool> EnableHyperlink => Property<bool>(optional: true);

        /// <summary>It allows to set the formatted text.</summary>
        public Property<string> FormattedText => Property<string>(optional: true);

        /// <summary>It allows to set whether the member has children or not.</summary>
        public Property<bool> HasChild => Property<bool>(optional: true);

        /// <summary>It allows to set whether the member field is a attribute hierarchy or not.</summary>
        public Property<string> Hierarchy => Property<string>(optional: true);

        /// <summary>Specifies its position collections in data source.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Specifies its position collections in data source with indexed object.</summary>
        public INumberIndex IndexObject => LiveObject<INumberIndex>(optional: true);

        /// <summary>It allows to set whether the member is drilled or not.</summary>
        public Property<bool> IsDrilled => Property<bool>(optional: true);

        /// <summary>Specifies whether the cell is grand summary or not.</summary>
        public Property<bool> IsGrandSum => Property<bool>(optional: true);

        /// <summary>Specifies whether the level of the cell is filtered or not.</summary>
        public Property<bool> IsLevelFiltered => Property<bool>(optional: true);

        /// <summary>It allows to set whether field is a namedset or not.</summary>
        public Property<bool> IsNamedSet => Property<bool>(optional: true);

        /// <summary>Specifies whether the cell is summary or not.</summary>
        public Property<bool> IsSum => Property<bool>(optional: true);

        /// <summary>It allows to set level of the member.</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>It allows to set the parent unique name.</summary>
        public Property<string> LevelUniqueName => Property<string>(optional: true);

        /// <summary>It allows to set member type.</summary>
        public Property<double> MemberType => Property<double>(optional: true);

        /// <summary>It allows to set the cell ordinal.</summary>
        public Property<double> Ordinal => Property<double>(optional: true);

        /// <summary>It allows to set the parent unique name.</summary>
        public Property<string> ParentUniqueName => Property<string>(optional: true);

        /// <summary>Specifies the row header of a value cell.</summary>
        public WriteOnly<DateTime> RowHeadersDate => WriteOnly<DateTime>(name: "rowHeaders", optional: true);

        /// <summary>Specifies the row header of a value cell.</summary>
        public WriteOnly<double> RowHeadersNumber => WriteOnly<double>(name: "rowHeaders", optional: true);

        /// <summary>Specifies the row header of a value cell.</summary>
        public WriteOnly<string> RowHeaders => WriteOnly<string>(optional: true);

        /// <summary>It allows to set row index to the cell.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>It allows to set row ordinal of the cell.</summary>
        public Property<double> RowOrdinal => Property<double>(optional: true);

        /// <summary>It allows to set row span to the cell.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>It allows enable/disable sub totals.</summary>
        public Property<bool> ShowSubTotals => Property<bool>(optional: true);

        /// <summary>It allows to set the style information for conditional formatting.</summary>
        public IStyle Style => LiveObject<IStyle>(optional: true);

        /// <summary>It allows to set the member type.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>It allows to set value of the cell.</summary>
        public Property<double> Value => Property<double>(optional: true);

        /// <summary>Specifies the data collection which is to be framed for value sorted members.</summary>
        public IDataSet ValueSort => LiveObject<IDataSet>(optional: true);
    }

    /// <summary>The event argument that holds configuration details for exporting Pivot Table data to Excel.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ExcelExportProperties")]
    public sealed class ExcelExportProperties : JsObject
    {
        /// <summary>Defines the columns which are to be customized for Export alone.</summary>
        public LiveObjects<Column> Columns => LiveObjects<Column>(optional: true);

        /// <summary>Defines the data source dynamically before exporting.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Defines filter icons while exporting.</summary>
        public Property<bool> EnableFilter => Property<bool>(optional: true);

        /// <summary>Indicates to export current page or all page.</summary>
        public Property<FusionPivotViewExcelExportPropertiesExportType> ExportType => Property<FusionPivotViewExcelExportPropertiesExportType>(optional: true);

        /// <summary>Defines the file name for the exported file.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Defines the footer content for exported document.</summary>
        public ExcelFooter Footer => LiveObject<ExcelFooter>(optional: true);

        /// <summary>Defines the header content for exported document.</summary>
        public ExcelHeader Header => LiveObject<ExcelHeader>(optional: true);

        /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
        public Property<FusionPivotViewHierarchyGridPrintMode> HierarchyExportMode => Property<FusionPivotViewHierarchyGridPrintMode>(optional: true);

        /// <summary>Indicates whether to show the hidden columns in exported excel.</summary>
        public Property<bool> IncludeHiddenColumn => Property<bool>(optional: true);

        /// <summary>Exports multiple grid into the excel document.</summary>
        public MultipleExport MultipleExport => LiveObject<MultipleExport>(optional: true);

        /// <summary>Defines the IDs of the Pivot Table instances to be exported to Excel.</summary>
        public Property<IReadOnlyList<string>> PivotTableIds => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defined the query dynamically before exporting.</summary>
        public Query Query => LiveObject<Query>(optional: true);

        /// <summary>Defines the delimiter for CSV file export.</summary>
        public Property<string> Separator => Property<string>(optional: true);

        /// <summary>Defines the theme for exported data.</summary>
        public ExcelTheme Theme => LiveObject<ExcelTheme>(optional: true);
    }

    /// <summary>The event argument that holds configuration details for exporting Pivot Table data to PDF.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PdfExportProperties")]
    public sealed class PdfExportProperties : JsObject
    {
        /// <summary>Defines the overflow of columns for the pdf grid.</summary>
        public Property<bool> AllowHorizontalOverflow => Property<bool>(optional: true);

        /// <summary>Defines the columns which are to be customized for Export alone.</summary>
        public LiveObjects<Column> Columns => LiveObjects<Column>(optional: true);

        /// <summary>Defines the data source dynamically before exporting.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Indicates to export current page or all page.</summary>
        public Property<FusionPivotViewExcelExportPropertiesExportType> ExportType => Property<FusionPivotViewExcelExportPropertiesExportType>(optional: true);

        /// <summary>Defines the file name for the exported file.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Defines the Pdf footer.</summary>
        public PdfFooter Footer => LiveObject<PdfFooter>(optional: true);

        /// <summary>Defines the Pdf header.</summary>
        public PdfHeader Header => LiveObject<PdfHeader>(optional: true);

        /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
        public Property<FusionPivotViewHierarchyGridPrintMode> HierarchyExportMode => Property<FusionPivotViewHierarchyGridPrintMode>(optional: true);

        /// <summary>Indicates whether to show the hidden columns in exported Pdf.</summary>
        public Property<bool> IncludeHiddenColumn => Property<bool>(optional: true);

        /// <summary>Exports multiple grid into the pdf document.</summary>
        public MultiplePdfExport MultipleExport => LiveObject<MultiplePdfExport>(optional: true);

        /// <summary>Defines the Pdf orientation.</summary>
        public Property<FusionPivotViewPageOrientation> PageOrientation => Property<FusionPivotViewPageOrientation>(optional: true);

        /// <summary>Defines the Pdf page size.</summary>
        public Property<FusionPivotViewPdfPageSize> PageSize => Property<FusionPivotViewPdfPageSize>(optional: true);

        /// <summary>Defines the IDs of the Pivot Table instances to be exported to PDF.</summary>
        public Property<IReadOnlyList<string>> PivotTableIds => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defined the query dynamically before exporting.</summary>
        public Query Query => LiveObject<Query>(optional: true);

        /// <summary>Defines the theme for exported data.</summary>
        public PdfThemeObject Theme => LiveObject<PdfThemeObject>(optional: true);
    }

    /// <summary>Interface for defining the margins of the PDF document when exporting a pivot table or pivot chart.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PdfMargins")]
    public sealed class PdfMargins : JsObject
    {
        /// <summary>Specifies the bottom margin of the PDF document.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Specifies the left margin of the PDF document.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies the right margin of the PDF document.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Specifies the top margin of the PDF document.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Defines the theme options for PDF export.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PdfTheme")]
    public sealed class PdfTheme : JsObject
    {
        /// <summary>Defines the style of header content.</summary>
        public PdfThemeStyle Header => LiveObject<PdfThemeStyle>(optional: true);

        /// <summary>Defines the theme style of record content.</summary>
        public PdfThemeStyle Record => LiveObject<PdfThemeStyle>(optional: true);
    }

    /// <summary>Allows specific fields associated with field information that needs to be displayed in the field axes of pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IFieldOptions")]
    public sealed class IFieldOptions : JsObject
    {
        /// <summary>Allows you to restrict the specific field's pivot button that is used to drag on runtime in the grouping bar and field list UI.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>(optional: true);

        /// <summary>Allows you to set the axis name to the specific field.</summary>
        public Property<string> Axis => Property<string>(optional: true);

        /// <summary>Allows you to set the selective field, which used to display the values with either DifferenceFrom or PercentageOfDifferenceFrom or PercentageOfParentTotal aggregate types.</summary>
        public Property<string> BaseField => Property<string>(optional: true);

        /// <summary>Allows you to set the selective item of a specific field, which used to display the values with either DifferenceFrom or PercentageOfDifferenceFrom aggregate types.</summary>
        public Property<string> BaseItem => Property<string>(optional: true);

        /// <summary>Allows you to set caption to the specific field.</summary>
        public Property<string> Caption => Property<string>(optional: true);

        /// <summary>Allows to specify the data type of specific field.</summary>
        public Property<string> DataType => Property<string>(optional: true);

        /// <summary>Allows you to expand or collapse all of the pivot table's headers for a specific field.</summary>
        public Property<bool> ExpandAll => Property<bool>(optional: true);

        /// <summary>Allows you to create group folder for fields in pivot field list.</summary>
        public Property<string> GroupName => Property<string>(optional: true);

        /// <summary>Allows to set whether the specified field is a calculated field or not.</summary>
        public Property<bool> IsCalculatedField => Property<bool>(optional: true);

        /// <summary>Allows you to set whether the specified field is a named set or not.</summary>
        public Property<bool> IsNamedSet => Property<bool>(optional: true);

        /// <summary>Allows you to set the field name that needs to be displayed in row/column/value/filter axis of pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows you to show or hide the edit icon of a specific field that used to be displayed on the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowEditIcon => Property<bool>(optional: true);

        /// <summary>Allows you to show or hide the filter icon of a specific field that used to be displayed on the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowFilterIcon => Property<bool>(optional: true);

        /// <summary>Allows you to display all members items of a specific field to the pivot table, even doesn't have any data in its row/column intersection in data source.</summary>
        public Property<bool> ShowNoDataItems => Property<bool>(optional: true);

        /// <summary>Allows you to show or hide the remove icon of a specific field that used to be displayed in the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowRemoveIcon => Property<bool>(optional: true);

        /// <summary>Allows you to show or hide the sort icon of a specific field that used to be displayed in the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowSortIcon => Property<bool>(optional: true);

        /// <summary>Allows to show or hide sub-totals to a specific field in row/column axis of the pivot table.</summary>
        public Property<bool> ShowSubTotals => Property<bool>(optional: true);

        /// <summary>Allows you to show or hide the value type icon of a specific field that used to be displayed in the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowValueTypeIcon => Property<bool>(optional: true);

        /// <summary>Allows to display the values in the pivot table with appropriate aggregations such as sum, product, count, average, etc… The available types are, Sum: Allows to display the pivot table values with sum.</summary>
        public Property<FusionPivotViewSummaryTypes> Type => Property<FusionPivotViewSummaryTypes>(optional: true);
    }

    /// <summary>Configures the specific calculated field information.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ICalculatedFields")]
    public sealed class ICalculatedFields : JsObject
    {
        /// <summary>It allows to set the calculated field's actual formula.</summary>
        public Property<string> ActualFormula => Property<string>(optional: true);

        /// <summary>It allows to set the caption to the calculated field that used to be displayed in the pivot table UI.</summary>
        public Property<string> Caption => Property<string>(optional: true);

        /// <summary>It allows to set format string that used to create calculated member with specified formatted values that to be displayed in the pivot table.</summary>
        public Property<string> FormatString => Property<string>(optional: true);

        /// <summary>It allows to set the formula/expression to the specified calculated field.</summary>
        public Property<string> Formula => Property<string>(optional: true);

        /// <summary>It allows to set hierarchy unique name, that used to create calculated member.</summary>
        public Property<string> HierarchyUniqueName => Property<string>(optional: true);

        /// <summary>It allows to set the field name that used to create as a calculated field.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PivotView.BeforeServiceInvokeEventArgs.customProperties.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.BeforeServiceInvokeEventArgs.customProperties")]
    public sealed class BeforeServiceInvokeEventArgsCustomProperties : JsObject
    {
    }

    /// <summary>Allows you to configure the drill information of a specific field item that used to display the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IDrilledItem")]
    public sealed class IDrilledItem : JsObject
    {
        /// <summary>It allows to set whether the member performs drill-down or drill-up operation.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>It allows to set the axis name of the specific field.</summary>
        public Property<string> Axis => Property<string>();

        /// <summary>It allows to set the selected cell information.</summary>
        public IAxisSet CurrentCell => LiveObject<IAxisSet>(optional: true);

        /// <summary>It allows to set the delimiter, which is used a member separator.</summary>
        public Property<string> Delimiter => Property<string>();

        /// <summary>It allows to set the field name whose members to be drilled.</summary>
        public Property<string> FieldName => Property<string>();

        /// <summary>It allows to set the member name of the specific field.</summary>
        public Property<string> MemberName => Property<string>();
    }

    /// <summary>Defines the raw data needs to be fetched.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "UpdateRawDataArgs")]
    public sealed class UpdateRawDataArgs : JsObject
    {
        /// <summary>Defines the raw data needs to be added.</summary>
        public LiveObjects<IDataSet> AddedData => LiveObjects<IDataSet>();

        /// <summary>Defines the raw data needs to be updated.</summary>
        public LiveObjects<IDataSet> UpdatedData => LiveObjects<IDataSet>();
    }

    /// <summary>Defines the raw data needs to be updated.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FetchRawDataArgs")]
    public sealed class FetchRawDataArgs : JsObject
    {
        /// <summary>Defines the column index.</summary>
        public Property<int> ColumnIndex => Property<int>();

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>();
    }

    /// <summary>Allows specific fields associated with either selective or conditional-based filter members that used to be displayed in the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IFilter")]
    public sealed class IFilter : JsObject
    {
        /// <summary>Allows you to choose the operator type such as equals, greater than, less than, etc.</summary>
        public Property<FusionPivotViewOperators> Condition => Property<FusionPivotViewOperators>(optional: true);

        /// <summary>Allows you to specify the field members that used to be displayed based on the filter type provided in the pivot table.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Allows to set level of the field to fetch data from the cube for filtering.</summary>
        public Property<int> LevelCount => Property<int>(optional: true);

        /// <summary>Allows to set value field for evaluation using conditions and operands for filtering.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Allows you to set the field name that used to display the selective or conditional-based filter members that used to be displayed in the pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows to set level name of a specified field, where the filtering settings to be applied.</summary>
        public Property<string> SelectedField => Property<string>(optional: true);

        /// <summary>It allows excel-like date filtering operation through UI and code-behind.</summary>
        public Property<bool> ShowDateFilter => Property<bool>(optional: true);

        /// <summary>It allows excel-like label filtering operation through UI and code-behind.</summary>
        public Property<bool> ShowLabelFilter => Property<bool>(optional: true);

        /// <summary>It allows excel-like number filtering operation through UI and code-behind.</summary>
        public Property<bool> ShowNumberFilter => Property<bool>(optional: true);

        /// <summary>Allows you to set the specific filter type to display the filter members in the pivot table.</summary>
        public Property<FusionPivotViewFilterFilterType> Type => Property<FusionPivotViewFilterFilterType>(optional: true);

        /// <summary>Allows you to set the start value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<DateTime> Value1Date => WriteOnly<DateTime>(name: "value1", optional: true);

        /// <summary>Allows you to set the start value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<string> Value1 => WriteOnly<string>(optional: true);

        /// <summary>Allows you to set the end value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<DateTime> Value2Date => WriteOnly<DateTime>(name: "value2", optional: true);

        /// <summary>Allows you to set the end value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<string> Value2 => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PivotView.BeforeServiceInvokeEventArgs.internalProperties.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.BeforeServiceInvokeEventArgs.internalProperties")]
    public sealed class BeforeServiceInvokeEventArgsInternalProperties : JsObject
    {
        /// <summary>Gets allowDataCompression, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowDataCompression => Property<bool>();

        /// <summary>Gets chartType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ChartType => Property<string>();

        /// <summary>Gets enableAutoFit, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableAutoFit => Property<bool>();

        /// <summary>Gets enableDrillThrough, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableDrillThrough => Property<bool>();

        /// <summary>Gets enableOptimizedRendering, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableOptimizedRendering => Property<bool>();

        /// <summary>Gets enablePaging, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePaging => Property<bool>();

        /// <summary>Gets enableValueSorting, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableValueSorting => Property<bool>();

        /// <summary>Gets enableVirtualization, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableVirtualization => Property<bool>();

        /// <summary>Gets headers, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeServiceInvokeEventArgsInternalPropertiesHeaders Headers => LiveObject<BeforeServiceInvokeEventArgsInternalPropertiesHeaders>();

        /// <summary>Gets isTabular, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsTabular => Property<bool>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets pageSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeServiceInvokeEventArgsInternalPropertiesPageSettings PageSettings => LiveObject<BeforeServiceInvokeEventArgsInternalPropertiesPageSettings>();

        /// <summary>Gets requestType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RequestType => Property<string>();

        /// <summary>Gets showFieldList, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowFieldList => Property<bool>();

        /// <summary>Gets showGroupingBar, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowGroupingBar => Property<bool>();

        /// <summary>Gets showPivotChart, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowPivotChart => Property<bool>();

        /// <summary>Gets showTooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowTooltip => Property<bool>();
    }

    /// <summary>Allows specific fields associated with sort settings to order their members either in ascending or descending that used to be displayed in the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ISort")]
    public sealed class ISort : JsObject
    {
        /// <summary>Allows to set the field name to order their members either in ascending or descending in the pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows to apply sorting to the specified field either by ascending or descending or JSON order.</summary>
        public Property<FusionPivotViewSorting> Order => Property<FusionPivotViewSorting>(optional: true);
    }

    /// <summary>Represents the Grid component.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Grid")]
    public sealed class GridObject : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Triggers when any Grid action failed to achieve the desired results.</summary>
        public Event<FailureEventArgs> ActionFailure => Event<FailureEventArgs>();

        /// <summary>Mirrors EJ2's adaptiveDlgTarget.</summary>
        public HTMLElement AdaptiveDlgTarget => LiveObject<HTMLElement>();

        /// <summary>One of the adaptiveUIMode enumeration that specifies the Adaptive Mode.</summary>
        public Property<FusionPivotViewAdaptiveMode> AdaptiveUIMode => Property<FusionPivotViewAdaptiveMode>();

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

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>If allowSorting is set to true, it allows sorting of grid records when column header is clicked.</summary>
        public Property<bool> AllowSorting => Property<bool>();

        /// <summary>If allowTextWrap set to true, then text content will wrap to the next line when its text content exceeds the width of the Column Cells.</summary>
        public Property<bool> AllowTextWrap => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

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
        public void BatchAsyncUpdate<TRow>(Arg<FusionPivotViewBatchChanges<TRow>> changes) => Method([changes]);

        /// <summary>Triggers when cancel the batch edit changes batch mode.</summary>
        public Event<BatchCancelArgs> BatchCancel => Event<BatchCancelArgs>();

        /// <summary>Triggers when records are deleted in batch mode.</summary>
        public Event<BatchDeleteArgs> BatchDelete => Event<BatchDeleteArgs>();

        /// <summary>Apply the changes to the Grid without refreshing the rows.</summary>
        public void BatchUpdate<TRow>(Arg<FusionPivotViewBatchChanges<TRow>> changes) => Method([changes]);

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

        /// <summary>Triggers before adaptive filter and sort dialogs open.</summary>
        public Event<AdaptiveDialogEventArgs> BeforeOpenAdaptiveDialog => Event<AdaptiveDialogEventArgs>();

        /// <summary>Triggers before the columnChooser open.</summary>
        public Event<ColumnChooserEventArgs> BeforeOpenColumnChooser => Event<ColumnChooserEventArgs>();

        /// <summary>Triggers before Grid paste action.</summary>
        public Event<BeforePasteEventArgs> BeforePaste => Event<BeforePasteEventArgs>();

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
        public void ChangeDataSource<TRow>(Arg<FusionPivotViewDataResult<TRow>> dataSource, Arg<IReadOnlyList<string>> columns) => Method([dataSource, columns]);

        /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
        public void ChangeDataSource<TRow>(Arg<IReadOnlyList<TRow>> dataSource, Arg<IReadOnlyList<string>> columns) => Method([dataSource, columns]);

        /// <summary>Remove the existing columns along with the grid actions like sorting, filtering, searching, grouping, aggregate, etc., and grid will refresh with new columns based on the updated new data source.</summary>
        public void ChangeDataSource<TRow>(Arg<FusionPivotViewDataResult<TRow>> dataSource) => Method([dataSource]);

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
        public Property<FusionPivotViewClipMode> ClipMode => Property<FusionPivotViewClipMode>();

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
        public Property<IReadOnlyList<FusionPivotViewColumnMenuItems>?> ColumnMenuItems => Property<IReadOnlyList<FusionPivotViewColumnMenuItems>?>();

        /// <summary>columnMenuItems defines both built-in and custom column menu items.</summary>
        public WriteOnly<IReadOnlyList<FusionPivotViewColumnMenuItemModel>?> ColumnMenuItemsObjects => WriteOnly<IReadOnlyList<FusionPivotViewColumnMenuItemModel>?>(name: "columnMenuItems");

        /// <summary>Triggers before column menu opens.</summary>
        public Event<ColumnMenuOpenEventArgs> ColumnMenuOpen => Event<ColumnMenuOpenEventArgs>();

        /// <summary>columnQueryModeprovides options to retrive data from the datasource.Their types are All: It Retrives whole datasource.</summary>
        public Property<FusionPivotViewColumnQueryModeType> ColumnQueryMode => Property<FusionPivotViewColumnQueryModeType>();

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
        public Property<IReadOnlyList<FusionPivotViewGridContextMenuItems>?> ContextMenuItems => Property<IReadOnlyList<FusionPivotViewGridContextMenuItems>?>();

        /// <summary>contextMenuItems defines both built-in and custom context menu items.</summary>
        public WriteOnly<IReadOnlyList<FusionPivotViewContextMenuItemModel>?> ContextMenuItemsObjects => WriteOnly<IReadOnlyList<FusionPivotViewContextMenuItemModel>?>(name: "contextMenuItems");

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
        public void CsvExport<TRow>(Arg<FusionPivotViewGridsExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook, Arg<bool> isBlob) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook, isBlob]);

        /// <summary>Export Grid data to CSV file.</summary>
        public void CsvExport<TRow>(Arg<FusionPivotViewGridsExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook]);

        /// <summary>Export Grid data to CSV file.</summary>
        public void CsvExport<TRow>(Arg<FusionPivotViewGridsExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

        /// <summary>Export Grid data to CSV file.</summary>
        public void CsvExport<TRow>(Arg<FusionPivotViewGridsExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

        /// <summary>Export Grid data to CSV file.</summary>
        public void CsvExport() => MethodAsync();

        /// <summary>Gets or sets the current action details.</summary>
        public ActionArgs CurrentAction => LiveObject<ActionArgs>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Mirrors EJ2's dataReady.</summary>
        public void DataReady() => Method();

        /// <summary>It is used to render grid table rows.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>It is used to render grid table rows.</summary>
        public WriteOnly<FusionPivotViewDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionPivotViewDataResult<TRow>>(name: "dataSource");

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
        public void DestroyTemplate(Arg<IReadOnlyList<string>> propertyNames) => Method([propertyNames]);

        /// <summary>Destroys the given template reference.</summary>
        public void DestroyTemplate() => Method();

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

        /// <summary>Changes a particular cell into edited state based on the row index and field name provided in the batch mode.</summary>
        public void EditCell(Arg<int> index, Arg<Field> field) => Method([index, field]);

        /// <summary>The editModule is used to handle Grid content manipulation.</summary>
        public Edit EditModule => LiveObject<Edit>();

        /// <summary>Configures the edit settings.</summary>
        public EditSettingsModel EditSettings => LiveObject<EditSettingsModel>();

        /// <summary>Defines the version for Grid persistence.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>The empty record template that renders customized element or text or image instead of displaying the empty record message in the grid.</summary>
        public WriteOnly<string> EmptyRecordTemplate => WriteOnly<string>();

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
        public void ExcelExport<TRow>(Arg<FusionPivotViewGridsExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook, Arg<bool> isBlob) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook, isBlob]);

        /// <summary>Export Grid data to Excel file(.xlsx).</summary>
        public void ExcelExport<TRow>(Arg<FusionPivotViewGridsExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook]);

        /// <summary>Export Grid data to Excel file(.xlsx).</summary>
        public void ExcelExport<TRow>(Arg<FusionPivotViewGridsExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

        /// <summary>Export Grid data to Excel file(.xlsx).</summary>
        public void ExcelExport<TRow>(Arg<FusionPivotViewGridsExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

        /// <summary>Export Grid data to Excel file(.xlsx).</summary>
        public void ExcelExport() => MethodAsync();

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
        public Property<IReadOnlyList<string>?> ExportGrids => Property<IReadOnlyList<string>?>();

        /// <summary>Triggers before exporting each caption row to PDF/Excel/CSV document.</summary>
        public Event<ExportGroupCaptionEventArgs> ExportGroupCaption => Event<ExportGroupCaptionEventArgs>();

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters grid row by column name with the given options.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue, Arg<string> actualOperator) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue, actualOperator]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent, Arg<string> actualFilterValue) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent, actualFilterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate, Arg<bool> matchCase) => MethodAsync([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue, Arg<string> predicate) => MethodAsync([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime?> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool?> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>?> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>?> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double?> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>?> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string?> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

        /// <summary>Applies a filter on a column and resolves when filtering completes.</summary>
        public void FilterByColumnAsync(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>?> filterValue) => MethodAsync([fieldName, filterOperator, filterValue]);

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
        public MethodResult<TRow?> GetBatchChanges<TRow>() => Method<TRow?>();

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

        /// <summary>Gets all the Grid's data rows.</summary>
        public LiveObjects<ElementObject> GetDataRows() => ReturnedObjects<ElementObject>();

        /// <summary>Get the current Filter operator and field.</summary>
        public MethodResult<FusionPivotViewFilterUI> GetFilterUIInfo() => Method<FusionPivotViewFilterUI>();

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
        public MethodResult<FusionPivotViewGetFrozenMode> GetFrozenMode() => Method<FusionPivotViewGetFrozenMode>();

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
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Gets a row by index.</summary>
        public ElementObject GetRowByIndex(Arg<int> index) => ReturnedObject<ElementObject>([index]);

        /// <summary>Get row index by primary key or row data.</summary>
        public MethodResult<int> GetRowIndexByPrimaryKey(Arg<double> value) => Method<int>([value]);

        /// <summary>Get row index by primary key or row data.</summary>
        public MethodResult<int> GetRowIndexByPrimaryKey(Arg<string> value) => Method<int>([value]);

        /// <summary>Get a row information based on cell.</summary>
        public MethodResult<FusionPivotViewRowInfo<TRow>> GetRowInfo<TRow>(TypedSource<ElementObject> target) => Method<FusionPivotViewRowInfo<TRow>>([(Arg<ElementObject>)target]);

        /// <summary>Get a row information based on cell.</summary>
        public MethodResult<FusionPivotViewRowInfo<TRow>> GetRowInfo<TRow>(TypedSource<EventTarget> target) => Method<FusionPivotViewRowInfo<TRow>>([(Arg<EventTarget>)target]);

        /// <summary>Gets all the data rows of the Grid.</summary>
        public LiveObjects<ElementObject> GetRows() => ReturnedObjects<ElementObject>();

        /// <summary>Get an array of row objects.</summary>
        public void GetRowsObject() => Method();

        /// <summary>Gets the collection of selected columns uid.</summary>
        public MethodResult<IReadOnlyList<string>> GetSelectedColumnsUid() => Method<IReadOnlyList<string>>();

        /// <summary>Gets the collection of selected records.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetSelectedRecords<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Gets the collection of selected row and cell indexes.</summary>
        public MethodResult<IReadOnlyList<FusionPivotViewSelectedCell>> GetSelectedRowCellIndexes() => Method<IReadOnlyList<FusionPivotViewSelectedCell>>();

        /// <summary>Gets the collection of selected row indexes.</summary>
        public MethodResult<IReadOnlyList<int>> GetSelectedRowIndexes() => Method<IReadOnlyList<int>>();

        /// <summary>Gets the collection of selected rows.</summary>
        public LiveObjects<ElementObject> GetSelectedRows() => ReturnedObjects<ElementObject>();

        /// <summary>Gets UID by column name.</summary>
        public MethodResult<string> GetUidByColumnField(Arg<Field> field) => Method<string>([field]);

        /// <summary>Gets the visible columns from the Grid.</summary>
        public LiveObjects<Column> GetVisibleColumns() => ReturnedObjects<Column>();

        /// <summary>Navigates to the specified target page.</summary>
        public void GoToPage(Arg<int> pageNo) => Method([pageNo]);

        /// <summary>Navigates to the given page number and resolves when paging completes.</summary>
        public void GoToPageAsync(Arg<int> pageNo) => MethodAsync([pageNo]);

        /// <summary>Defines the mode of grid lines.</summary>
        public Property<FusionPivotViewGridLine> GridLines => Property<FusionPivotViewGridLine>();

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
        public GroupSettingsModelObject GroupSettings => LiveObject<GroupSettingsModelObject>();

        /// <summary>Triggered for stacked header.</summary>
        public Event<HeaderCellInfoEventArgs> HeaderCellInfo => Event<HeaderCellInfoEventArgs>();

        /// <summary>Defines the scrollable height of the grid content.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Defines the scrollable height of the grid content.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Hides a column by column name.</summary>
        public void HideColumns(Arg<Field> keys, Arg<string> hideBy) => Method([keys, hideBy]);

        /// <summary>Hides a column by column name.</summary>
        public void HideColumns(Arg<Field> keys) => Method([keys]);

        /// <summary>Hides the scrollbar placeholder of Grid content when grid content is not overflown.</summary>
        public void HideScroll() => Method();

        /// <summary>By default, grid shows the spinner for all its actions.</summary>
        public void HideSpinner() => Method();

        /// <summary>Defines the hierarchy grid print modes.</summary>
        public Property<FusionPivotViewHierarchyGridPrintMode> HierarchyPrintMode => Property<FusionPivotViewHierarchyGridPrintMode>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Configures the infinite scroll settings.</summary>
        public InfiniteScrollSettingsModel InfiniteScrollSettings => LiveObject<InfiniteScrollSettingsModel>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isFrozenGrid.</summary>
        public MethodResult<bool> IsFrozenGrid() => Method<bool>();

        /// <summary>Mirrors EJ2's isPreventScrollEvent.</summary>
        public Property<bool> IsPreventScrollEvent => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isSelectedRowIndexUpdating.</summary>
        public Property<bool> IsSelectedRowIndexUpdating => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Triggers when any keyboard keys are pressed inside the grid.</summary>
        public Event<KeyboardEventArgs> KeyPressed => Event<KeyboardEventArgs>();

        /// <summary>The keyboardModule is used to manipulate keyboard interactions in the Grid.</summary>
        public KeyboardEvents KeyboardModule => LiveObject<KeyboardEvents>();

        /// <summary>Triggers when collapse the caption row in lazy load grouping.</summary>
        public Event<LazyLoadArgs> LazyLoadGroupCollapse => Event<LazyLoadArgs>();

        /// <summary>Triggers when expand the caption row in lazy load grouping.</summary>
        public Event<LazyLoadArgs> LazyLoadGroupExpand => Event<LazyLoadArgs>();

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
        public PageSettingsModelObject PageSettings => LiveObject<PageSettingsModelObject>();

        /// <summary>The pagerModule is used to manipulate paging in the Grid.</summary>
        public Page PagerModule => LiveObject<Page>();

        /// <summary>It used to render pager template.</summary>
        public WriteOnly<string> PagerTemplate => WriteOnly<string>();

        /// <summary>Gets the parent Grid details.</summary>
        public ParentDetails ParentDetails => LiveObject<ParentDetails>();

        /// <summary>Triggers before exporting aggregate cell to PDF document.</summary>
        public Event<AggregateQueryCellInfoEventArgs> PdfAggregateQueryCellInfo => Event<AggregateQueryCellInfoEventArgs>();

        /// <summary>Export Grid data to PDF document.</summary>
        public void PdfExport<TRow>(Arg<FusionPivotViewGridsPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([pdfExportProperties, isMultipleExport]);

        /// <summary>Export Grid data to PDF document.</summary>
        public void PdfExport<TRow>(Arg<FusionPivotViewGridsPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([pdfExportProperties]);

        /// <summary>Export Grid data to PDF document.</summary>
        public void PdfExport() => MethodAsync();

        /// <summary>Triggers after Grid data is exported to PDF document.</summary>
        public Event<PdfExportCompleteArgs> PdfExportComplete => Event<PdfExportCompleteArgs>();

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
        public Property<FusionPivotViewExcelExportPropertiesExportType> PrintMode => Property<FusionPivotViewExcelExportPropertiesExportType>();

        /// <summary>The printModule is used to handle the printing feature of the Grid.</summary>
        public Print PrintModule => LiveObject<Print>();

        /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/api/data/query) that will be executed along with data processing.</summary>
        public Query Query => LiveObject<Query>(nullable: true);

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
        public Property<FusionPivotViewRowRenderingDirection> RowRenderingMode => Property<FusionPivotViewRowRenderingDirection>();

        /// <summary>Triggers after a row is selected.</summary>
        public Event<RowSelectEventArgs> RowSelected => Event<RowSelectEventArgs>();

        /// <summary>Triggers before row selection occurs.</summary>
        public Event<RowSelectingEventArgs> RowSelecting => Event<RowSelectingEventArgs>();

        /// <summary>The row template that renders customized rows from the given template.</summary>
        public WriteOnly<string> RowTemplate => WriteOnly<string>();

        /// <summary>Saves the cell that is currently edited.</summary>
        public void SaveCell() => Method();

        /// <summary>The scrollModule is used to manipulate scrolling in the Grid.</summary>
        public Scroll ScrollModule => LiveObject<Scroll>();

        /// <summary>Searches Grid records using the given key.</summary>
        public void Search(Arg<string> searchString) => Method([searchString]);

        /// <summary>Searches the Grid using the given text and resolves when complete.</summary>
        public void SearchAsync(Arg<string> searchString) => MethodAsync([searchString]);

        /// <summary>The searchModule is used to manipulate searching in the Grid.</summary>
        public Search SearchModule => LiveObject<Search>();

        /// <summary>Configures the search behavior in the Grid.</summary>
        public SearchSettingsModel SearchSettings => LiveObject<SearchSettingsModel>();

        /// <summary>Selects a cell by the given index.</summary>
        public void SelectCell(Arg<FusionPivotViewIndex> cellIndex, Arg<bool> isToggle) => Method([cellIndex, isToggle]);

        /// <summary>Selects a cell by the given index.</summary>
        public void SelectCell(Arg<FusionPivotViewIndex> cellIndex) => Method([cellIndex]);

        /// <summary>Selects a collection of cells by row and column indexes.</summary>
        public void SelectCells(Arg<IReadOnlyList<FusionPivotViewSelectedCell>> rowCellIndexes) => Method([rowCellIndexes]);

        /// <summary>Selects a range of cells from start and end indexes.</summary>
        public void SelectCellsByRange(Arg<FusionPivotViewIndex> startIndex, Arg<FusionPivotViewIndex> endIndex) => Method([startIndex, endIndex]);

        /// <summary>Selects a range of cells from start and end indexes.</summary>
        public void SelectCellsByRange(Arg<FusionPivotViewIndex> startIndex) => Method([startIndex]);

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
        public void ServerCsvExport(Arg<string> url, Arg<FusionPivotViewExportHeaders> headers) => Method([url, headers]);

        /// <summary>Sends a Post request to export Grid to CSV file in server side.</summary>
        public void ServerCsvExport(Arg<string> url) => Method([url]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Sends a Post request to export Grid to Excel file in server side.</summary>
        public void ServerExcelExport(Arg<string> url, Arg<FusionPivotViewExportHeaders> headers) => Method([url, headers]);

        /// <summary>Sends a Post request to export Grid to Excel file in server side.</summary>
        public void ServerExcelExport(Arg<string> url) => Method([url]);

        /// <summary>Sends a Post request to export Grid to Pdf file in server side.</summary>
        public void ServerPdfExport(Arg<string> url, Arg<FusionPivotViewExportHeaders> headers) => Method([url, headers]);

        /// <summary>Sends a Post request to export Grid to Pdf file in server side.</summary>
        public void ServerPdfExport(Arg<string> url) => Method([url]);

        /// <summary>Updates particular cell value based on the given primary key value.</summary>
        public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<DateTime?> value) => Method([key, field, value]);

        /// <summary>Updates particular cell value based on the given primary key value.</summary>
        public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<bool?> value) => Method([key, field, value]);

        /// <summary>Updates particular cell value based on the given primary key value.</summary>
        public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<double?> value) => Method([key, field, value]);

        /// <summary>Updates particular cell value based on the given primary key value.</summary>
        public void SetCellValue(Arg<double> key, Arg<Field> field, Arg<string?> value) => Method([key, field, value]);

        /// <summary>Updates particular cell value based on the given primary key value.</summary>
        public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<DateTime?> value) => Method([key, field, value]);

        /// <summary>Updates particular cell value based on the given primary key value.</summary>
        public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<bool?> value) => Method([key, field, value]);

        /// <summary>Updates particular cell value based on the given primary key value.</summary>
        public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<double?> value) => Method([key, field, value]);

        /// <summary>Updates particular cell value based on the given primary key value.</summary>
        public void SetCellValue(Arg<string> key, Arg<Field> field, Arg<string?> value) => Method([key, field, value]);

        /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
        public void SetCellValueAsync(Arg<double> key, Arg<Field> field, Arg<DateTime?> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

        /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
        public void SetCellValueAsync(Arg<double> key, Arg<Field> field, Arg<bool?> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

        /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
        public void SetCellValueAsync(Arg<double> key, Arg<Field> field, Arg<double?> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

        /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
        public void SetCellValueAsync(Arg<double> key, Arg<Field> field, Arg<string?> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

        /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
        public void SetCellValueAsync(Arg<string> key, Arg<Field> field, Arg<DateTime?> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

        /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
        public void SetCellValueAsync(Arg<string> key, Arg<Field> field, Arg<bool?> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

        /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
        public void SetCellValueAsync(Arg<string> key, Arg<Field> field, Arg<double?> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

        /// <summary>Updates a single cell value (by primary key) and resolves after an optional delay.</summary>
        public void SetCellValueAsync(Arg<string> key, Arg<Field> field, Arg<string?> value, Arg<double> delay) => MethodAsync([key, field, value, delay]);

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
        public void ShowColumns(Arg<Field> keys, Arg<string> showBy) => Method([keys, showBy]);

        /// <summary>Shows a column by its column name.</summary>
        public void ShowColumns(Arg<Field> keys) => Method([keys]);

        /// <summary>The showHider is used to manipulate column's show/hide operation in the Grid.</summary>
        public ShowHide ShowHider => LiveObject<ShowHide>();

        /// <summary>Mirrors EJ2's showMaskRow.</summary>
        public void ShowMaskRow(Arg<string> axisDirection, TypedSource<ElementObject?> dialogElement) => Method([axisDirection, (Arg<ElementObject?>)dialogElement]);

        /// <summary>Mirrors EJ2's showMaskRow.</summary>
        public void ShowMaskRow(Arg<string> axisDirection) => Method([axisDirection]);

        /// <summary>Mirrors EJ2's showMaskRow.</summary>
        public void ShowMaskRow() => Method();

        /// <summary>By default, grid shows the spinner for all its actions.</summary>
        public void ShowSpinner() => Method();

        /// <summary>Sorts a column with the given options.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionPivotViewSortDirection> direction, Arg<bool> isMultiSort) => Method([columnName, direction, isMultiSort]);

        /// <summary>Sorts a column with the given options.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionPivotViewSortDirection> direction) => Method([columnName, direction]);

        /// <summary>Sorts a column and resolves when sorting finishes.</summary>
        public void SortColumnAsync(Arg<Field> columnName, Arg<FusionPivotViewSortDirection> direction, Arg<bool> isMultiSort) => MethodAsync([columnName, direction, isMultiSort]);

        /// <summary>Sorts a column and resolves when sorting finishes.</summary>
        public void SortColumnAsync(Arg<Field> columnName, Arg<FusionPivotViewSortDirection> direction) => MethodAsync([columnName, direction]);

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

        /// <summary>Mirrors EJ2's adaptiveDlgTarget.</summary>
        public ReadOnly<HTMLElement> AdaptiveDlgTargetSource => ReadOnly<HTMLElement>(name: "adaptiveDlgTarget");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Allows options to create new calculated fields from the bound data source or using simple formula with basic arithmetic operators in the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ICalculatedFieldSettings")]
    public sealed class ICalculatedFieldSettings : JsObject
    {
        /// <summary>It allows to set format string that used to create calculated member with specified formatted values that to be displayed in the pivot table.</summary>
        public Property<string> FormatString => Property<string>(optional: true);

        /// <summary>It allows to set the formula/expression to the specified calculated field.</summary>
        public Property<string> Formula => Property<string>(optional: true);

        /// <summary>It allows to set hierarchy unique name, that used to create calculated member.</summary>
        public Property<string> HierarchyUniqueName => Property<string>(optional: true);

        /// <summary>It allows to set the field name that used to create as a calculated field.</summary>
        public Property<string> Name => Property<string>(optional: true);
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

    /// <summary>What EJ2 passes or holds as PivotView.CellClickEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.CellClickEventArgs.data")]
    public sealed class CellClickEventArgsData : JsObject
    {
        /// <summary>Gets actualText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ActualText => Property<string>();

        /// <summary>Gets actualValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ActualValue => Property<double>(optional: true);

        /// <summary>Gets axis, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Axis => Property<string>();

        /// <summary>Gets colIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ColIndex => Property<int>();

        /// <summary>Gets columnHeaders, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnHeaders => Property<string>(optional: true);

        /// <summary>Gets formattedText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FormattedText => Property<string>();

        /// <summary>Gets indexObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellClickEventArgsDataIndexObject IndexObject => LiveObject<CellClickEventArgsDataIndexObject>(nullable: true);

        /// <summary>Gets isGrandSum, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsGrandSum => Property<bool>(optional: true);

        /// <summary>Gets isSum, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSum => Property<bool>(optional: true);

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Gets rowHeaders, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RowHeaders => Property<string>(optional: true);

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Gets showSubTotals, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowSubTotals => Property<bool>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Value => Property<double>(optional: true);

        /// <summary>Gets valueSort, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellClickEventArgsDataValueSort ValueSort => LiveObject<CellClickEventArgsDataValueSort>(optional: true);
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

    /// <summary>What EJ2 passes or holds as IIndex.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IIndex")]
    public sealed class IIndex : JsObject
    {
        /// <summary>Mirrors EJ2's cellIndex.</summary>
        public Property<int> CellIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's rowIndex.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);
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

    /// <summary>Defines the selected cells information on the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "CellSelectedObject")]
    public sealed class CellSelectedObject : JsObject
    {
        /// <summary>Defines the column header of the current cell.</summary>
        public WriteOnly<DateTime> ColumnHeadersDate => WriteOnly<DateTime>(name: "columnHeaders");

        /// <summary>Defines the column header of the current cell.</summary>
        public WriteOnly<double> ColumnHeadersNumber => WriteOnly<double>(name: "columnHeaders");

        /// <summary>Defines the column header of the current cell.</summary>
        public WriteOnly<string> ColumnHeaders => WriteOnly<string>();

        /// <summary>Defines the current cell item.</summary>
        public IAxisSet CurrentCell => LiveObject<IAxisSet>();

        /// <summary>Defines the measure of the current cell.</summary>
        public Property<string> Measure => Property<string>();

        /// <summary>Defines the row header of the current cell.</summary>
        public WriteOnly<DateTime> RowHeadersDate => WriteOnly<DateTime>(name: "rowHeaders");

        /// <summary>Defines the row header of the current cell.</summary>
        public WriteOnly<double> RowHeadersNumber => WriteOnly<double>(name: "rowHeaders");

        /// <summary>Defines the row header of the current cell.</summary>
        public WriteOnly<string> RowHeaders => WriteOnly<string>();

        /// <summary>Defines the current cell value.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value");

        /// <summary>Defines the current cell value.</summary>
        public WriteOnly<string> Value => WriteOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as PivotView.cellTemplate.cellInfo.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.cellTemplate.cellInfo")]
    public sealed class CellTemplateArgsCellInfo : JsObject
    {
        /// <summary>Gets actualText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ActualText => Property<string>();

        /// <summary>Gets actualValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ActualValue => Property<double>(optional: true);

        /// <summary>Gets axis, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Axis => Property<string>();

        /// <summary>Gets colIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ColIndex => Property<int>();

        /// <summary>Gets colSpan, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Gets columnHeaders, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnHeaders => Property<string>(optional: true);

        /// <summary>Gets formattedText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FormattedText => Property<string>();

        /// <summary>Gets hasChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChild => Property<bool>(optional: true);

        /// <summary>Gets indexObject, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellTemplateArgsCellInfoIndexObject IndexObject => LiveObject<CellTemplateArgsCellInfoIndexObject>(optional: true);

        /// <summary>Gets isDrilled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsDrilled => Property<bool>(optional: true);

        /// <summary>Gets isGrandSum, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsGrandSum => Property<bool>(optional: true);

        /// <summary>Gets isSum, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSum => Property<bool>(optional: true);

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Gets ordinal, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Ordinal => Property<double>(optional: true);

        /// <summary>Gets rowHeaders, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RowHeaders => Property<string>(optional: true);

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Gets showSubTotals, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowSubTotals => Property<bool>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Value => Property<double>(optional: true);

        /// <summary>Gets valueSort, which EJ2 passes here at run time (seen by the probe).</summary>
        public CellTemplateArgsCellInfoValueSort ValueSort => LiveObject<CellTemplateArgsCellInfoValueSort>(optional: true);
    }

    /// <summary>Interface for a class Series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesModel")]
    public sealed class SeriesModel : JsObject
    {
        /// <summary>Options to improve accessibility for series elements.</summary>
        public SeriesAccessibilityModel Accessibility => LiveObject<SeriesAccessibilityModel>(optional: true);

        /// <summary>Options for customizing the animation of the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>This property is used in financial charts to visualize price movements in stocks.</summary>
        public Property<string?> BearFillColor => Property<string?>(optional: true);

        /// <summary>The binInterval property controls the width of each bin and the interval between bins for histogram points.</summary>
        public Property<double?> BinInterval => Property<double?>(optional: true);

        /// <summary>Options for customizing the border of the series.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the box plot mode for the box and whisker chart series.</summary>
        public Property<FusionPivotViewBoxPlotMode> BoxPlotMode => Property<FusionPivotViewBoxPlotMode>(optional: true);

        /// <summary>This property is used in financial charts to visualize price movements in stocks.</summary>
        public Property<string?> BullFillColor => Property<string?>(optional: true);

        /// <summary>Specifies the tension parameter for cardinal splines.</summary>
        public Property<double> CardinalSplineTension => Property<double>(optional: true);

        /// <summary>The data source field that contains the close value.</summary>
        public Property<string> Close => Property<string>(optional: true);

        /// <summary>The data source field that contains the color mapping value.</summary>
        public Property<string> ColorName => Property<string>(optional: true);

        /// <summary>Defines the shape of the data in a column and bar chart.</summary>
        public Property<FusionPivotViewShapeType> ColumnFacet => Property<FusionPivotViewShapeType>(optional: true);

        /// <summary>This property determines the space between columns in a column or bar chart.</summary>
        public Property<double> ColumnSpacing => Property<double>(optional: true);

        /// <summary>The columnWidth property can be used to customize the width of the columns in a column series.</summary>
        public Property<double?> ColumnWidth => Property<double?>(optional: true);

        /// <summary>To render the column series points with a specific column width in pixels.</summary>
        public Property<double?> ColumnWidthInPixel => Property<double?>(optional: true);

        /// <summary>Specifies the appearance of the line connecting adjacent points in waterfall charts.</summary>
        public ConnectorModel Connector => LiveObject<ConnectorModel>(optional: true);

        /// <summary>The cornerRadius property specifies the radius for the corners of the column series points to create a rounded appearance in the chart.</summary>
        public CornerRadiusModel CornerRadius => LiveObject<CornerRadiusModel>(optional: true);

        /// <summary>Defines the pattern of dashes and gaps used to stroke the lines in Line type series.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Specifies the data source for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Customize the drag settings for the series with this property to configure drag behavior in the chart.</summary>
        public DragSettingsModel DragSettings => LiveObject<DragSettingsModel>(optional: true);

        /// <summary>Specifies the type of series to be drawn in radar or polar charts.</summary>
        public Property<FusionPivotViewChartDrawType> DrawType => Property<FusionPivotViewChartDrawType>(optional: true);

        /// <summary>Customization options for the appearance of empty points in the series.</summary>
        public EmptyPointSettingsModel EmptyPointSettings => LiveObject<EmptyPointSettingsModel>(optional: true);

        /// <summary>This property is used to improve chart performance through data mapping for the series data source.</summary>
        public Property<bool> EnableComplexProperty => Property<bool>(optional: true);

        /// <summary>This property is applicable for the candle series.</summary>
        public Property<bool> EnableSolidCandles => Property<bool>(optional: true);

        /// <summary>Controls whether the tooltip for the chart series is enabled or disabled.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>Options for displaying and customizing error bars for individual points in a series.</summary>
        public ErrorBarSettingsModel ErrorBar => LiveObject<ErrorBarSettingsModel>(optional: true);

        /// <summary>The fill color for the series, which accepts values in hex or rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Defines the name that specifies the chart series are mutually exclusive and can be overlaid.</summary>
        public Property<string> GroupName => Property<string>(optional: true);

        /// <summary>The data source field that contains the high value.</summary>
        public Property<string> High => Property<string>(optional: true);

        /// <summary>Defines the collection of indexes for the intermediate summary columns in waterfall charts.</summary>
        public Property<IReadOnlyList<int>> IntermediateSumIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Specifies whether to join the start and end points of a line/area series used in a polar/radar chart to form a closed path.</summary>
        public Property<bool> IsClosed => Property<bool>(optional: true);

        /// <summary>Configures the options for displaying series names as inline labels in the chart.</summary>
        public SeriesLabelSettingsModel LabelSettings => LiveObject<SeriesLabelSettingsModel>(optional: true);

        /// <summary>Options for customizing and displaying the last value in the series.</summary>
        public LastValueLabelSettingsModel LastValueLabel => LiveObject<LastValueLabelSettingsModel>(optional: true);

        /// <summary>The URL for the image to be displayed as a legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>(optional: true);

        /// <summary>Specifies the shape of the legend icon for each series.</summary>
        public Property<FusionPivotViewLegendShape> LegendShape => Property<FusionPivotViewLegendShape>(optional: true);

        /// <summary>Applies a linear gradient fill to the series.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>The data source field that contains the low value.</summary>
        public Property<string> Low => Property<string>(optional: true);

        /// <summary>Options for displaying and customizing markers for individual points in a series.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>(optional: true);

        /// <summary>Specifies the maximum radius for the data points in the series.</summary>
        public Property<double> MaxRadius => Property<double>(optional: true);

        /// <summary>Specifies the minimum radius for the data points in the series.</summary>
        public Property<double> MinRadius => Property<double>(optional: true);

        /// <summary>The name property allows setting a name for the series, which will be displayed in the legend, identifying different series in the chart, especially when multiple series are present.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the visual representation of negative changes in waterfall charts.</summary>
        public Property<string> NegativeFillColor => Property<string>(optional: true);

        /// <summary>When set to true, the step series will be rendered without the vertical lines (risers) connecting the horizontal steps.</summary>
        public Property<bool> NoRisers => Property<bool>(optional: true);

        /// <summary>The nonHighlightStyle property is used to specify custom CSS styles for the non-highlighted series or points.</summary>
        public Property<string?> NonHighlightStyle => Property<string?>(optional: true);

        /// <summary>Sets the opacity of the series, with a value between 0 and 1 where 0 is fully transparent and 1 is fully opaque.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>The data source field that contains the open value.</summary>
        public Property<string> Open => Property<string>(optional: true);

        /// <summary>Options for customizing the Pareto line series, including its appearance and behavior in the chart.</summary>
        public ParetoOptionsModel ParetoOptions => LiveObject<ParetoOptionsModel>(optional: true);

        /// <summary>The data source field that contains the color value of a point.</summary>
        public Property<string> PointColorMapping => Property<string>(optional: true);

        /// <summary>Specifies a query to select data from the data source.</summary>
        public Query Query => LiveObject<Query>(optional: true);

        /// <summary>Applies a radial gradient fill to the series.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Removes a data point from the series data source at the specified index.</summary>
        public void RemovePoint(Arg<int> index, Arg<double> duration) => Method([index, duration], optional: true);

        /// <summary>Removes a data point from the series data source at the specified index.</summary>
        public void RemovePoint(Arg<int> index) => Method([index], optional: true);

        /// <summary>Defines the axis along which the line series will be split.</summary>
        public Property<FusionPivotViewSegment> SegmentAxis => Property<FusionPivotViewSegment>(optional: true);

        /// <summary>Specifies a collection of regions used to differentiate a line series.</summary>
        public LiveObjects<ChartSegmentModel> Segments => LiveObjects<ChartSegmentModel>(optional: true);

        /// <summary>The selectionStyle property is used to specify custom CSS styles for the selected series or points.</summary>
        public Property<string?> SelectionStyle => Property<string?>(optional: true);

        /// <summary>Sets the data source with the provided data.</summary>
        public void SetData<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<double> duration) => Method([data, duration], optional: true);

        /// <summary>Sets the data source with the provided data.</summary>
        public void SetData<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data], optional: true);

        /// <summary>If set to true, the mean value for the box and whisker plot will be visible.</summary>
        public Property<bool> ShowMean => Property<bool>(optional: true);

        /// <summary>Enables or disables the display of tooltips for the nearest data point to the cursor for series.</summary>
        public Property<bool> ShowNearestTooltip => Property<bool>(optional: true);

        /// <summary>Specifies whether to display the normal distribution curve for the histogram series.</summary>
        public Property<bool> ShowNormalDistribution => Property<bool>(optional: true);

        /// <summary>Specifies whether to display outliers in the Box and Whisker chart.</summary>
        public Property<bool> ShowOutliers => Property<bool>(optional: true);

        /// <summary>The data source field that contains the size value for the y-axis.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>Specifies the type of spline used for rendering.</summary>
        public Property<FusionPivotViewSplineType> SplineType => Property<FusionPivotViewSplineType>(optional: true);

        /// <summary>This property allows the grouping of series in stacked column and stacked bar charts.</summary>
        public Property<string> StackingGroup => Property<string>(optional: true);

        /// <summary>The step property can be used to change the position of the steps in step line, step area, and step range area chart types.</summary>
        public Property<FusionPivotViewItemAlign> Step => Property<FusionPivotViewItemAlign>(optional: true);

        /// <summary>Defines the collection of indexes for the overall summary columns in waterfall charts.</summary>
        public Property<IReadOnlyList<int>> SumIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the visual representation of summaries in waterfall charts.</summary>
        public Property<string> SummaryFillColor => Property<string>(optional: true);

        /// <summary>Use this property to define a custom format for how tooltips are displayed.</summary>
        public Property<string> TooltipFormat => Property<string>(optional: true);

        /// <summary>The data source field that contains the value to be displayed in the tooltip.</summary>
        public Property<string> TooltipMappingName => Property<string>(optional: true);

        /// <summary>Defines the collection of trendlines used to predict the trend.</summary>
        public LiveObjects<TrendlineModel> Trendlines => LiveObjects<TrendlineModel>(optional: true);

        /// <summary>The type of the series determines the visual representation of the data.</summary>
        public Property<FusionPivotViewSeriesChartSeriesType> Type => Property<FusionPivotViewSeriesChartSeriesType>(optional: true);

        /// <summary>The unSelectedStyle property is used to specify custom CSS styles for the deselected series or points.</summary>
        public Property<string?> UnSelectedStyle => Property<string?>(optional: true);

        /// <summary>If set to true, the series will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the data source field that contains the volume value in candle charts.</summary>
        public Property<string> Volume => Property<string>(optional: true);

        /// <summary>The stroke width for the series, applicable only for Line type series.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>The name of the horizontal axis associated with the series.</summary>
        public Property<string?> XAxisName => Property<string?>(optional: true);

        /// <summary>The data source field that contains the x value.</summary>
        public Property<string> XName => Property<string>(optional: true);

        /// <summary>The name of the vertical axis associated with the series.</summary>
        public Property<string?> YAxisName => Property<string?>(optional: true);

        /// <summary>The data source field that contains the y value.</summary>
        public Property<string> YName => Property<string>(optional: true);

        /// <summary>The z-order of the series, which controls the stack order of the series.</summary>
        public Property<double> ZOrder => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Border.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BorderModel")]
    public sealed class BorderModel : JsObject
    {
        /// <summary>Specifies the color of the border, accepting values in hex or RGBA as valid CSS color strings.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Sets the length of dashes in the stroke of border.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>The width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ChartArea.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ChartAreaModel")]
    public sealed class ChartAreaModel : JsObject
    {
        /// <summary>The background property accepts both hex color codes and rgba color values for customizing the chart area's background.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>The background image of the chart area, specified as a URL or local image path.</summary>
        public Property<string?> BackgroundImage => Property<string?>(optional: true);

        /// <summary>Options to customize the border of the chart area.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Defines the margin options for the chart area, specifying the space between the chart container and the chart area.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>The opacity property controls the transparency of the background of the chart area.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Defines the width of the chart area element.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class PivotSeries.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotSeriesModel")]
    public sealed class PivotSeriesModel : JsObject
    {
        /// <summary>Allows options to customizing animation for the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true, nullable: true);

        /// <summary>Allows options to customizing the border of the series.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Allows to set the tension of cardinal spline types.</summary>
        public Property<double> CardinalSplineTension => Property<double>(optional: true);

        /// <summary>Allows to render the column series points with particular column spacing.</summary>
        public Property<double> ColumnSpacing => Property<double>(optional: true);

        /// <summary>Allows to render the column series points with particular column width.</summary>
        public Property<double?> ColumnWidth => Property<double?>(optional: true);

        /// <summary>Allows to render the column series points with particular rounded corner.</summary>
        public CornerRadiusModel CornerRadius => LiveObject<CornerRadiusModel>(optional: true);

        /// <summary>Allows to set the pattern of dashes and gaps to stroke the lines in Line type series.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Allows options to customize data label for the pie, funnel, pyramid, doughnut chart series.</summary>
        public PivotChartDataLabelModel DataLabel => LiveObject<PivotChartDataLabelModel>(optional: true, nullable: true);

        /// <summary>Allows to set the type of series to be drawn in radar or polar series.</summary>
        public Property<FusionPivotViewChartDrawType> DrawType => Property<FusionPivotViewChartDrawType>(optional: true);

        /// <summary>Allows options to customize the empty points in series.</summary>
        public EmptyPointSettingsModel EmptyPointSettings => LiveObject<EmptyPointSettingsModel>(optional: true);

        /// <summary>If set true, the Tooltip for series will be visible.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>Allows to set the end angle for the pie and doughnut chart series.</summary>
        public Property<double?> EndAngle => Property<double?>(optional: true);

        /// <summary>Allows options for displaying and customizing error bar for individual point in a series.</summary>
        public ErrorBarSettingsModel ErrorBar => LiveObject<ErrorBarSettingsModel>(optional: true);

        /// <summary>Allows to enable or disable series point explode on mouse click or touch for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<bool> Explode => Property<bool>(optional: true);

        /// <summary>Allows to enable or disable all series point explode on mouse click or touch for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<bool> ExplodeAll => Property<bool>(optional: true);

        /// <summary>Allows to set Index of the point to be exploded on load for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<int?> ExplodeIndex => Property<int?>(optional: true);

        /// <summary>Allows to set distance of the point from the center, which takes values in both pixels and percentage for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<string> ExplodeOffset => Property<string>(optional: true);

        /// <summary>Allows to set the fill color for the series that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Allows to set the distance between the segments of a funnel/pyramid series.</summary>
        public Property<double> GapRatio => Property<double>(optional: true);

        /// <summary>Allows to define the mode of grouping for pie, funnel, doughnut and pyramid chart series.</summary>
        public Property<FusionPivotViewGroupModes> GroupMode => Property<FusionPivotViewGroupModes>(optional: true);

        /// <summary>Allows to combine the y values into slice named other for pie, funnel, doughnut and pyramid chart Series.</summary>
        public Property<string?> GroupTo => Property<string?>(optional: true);

        /// <summary>Allows to set inner radius for pie and doughnut series chart.</summary>
        public Property<string?> InnerRadius => Property<string?>(optional: true);

        /// <summary>Specifies whether to join start and end point of a line/area series used in polar/radar chart to form a closed path.</summary>
        public Property<bool> IsClosed => Property<bool>(optional: true);

        /// <summary>Allows to set the shape of the legend.</summary>
        public Property<FusionPivotViewLegendShape> LegendShape => Property<FusionPivotViewLegendShape>(optional: true);

        /// <summary>Allows options for displaying and customizing markers for individual points in a series.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>(optional: true);

        /// <summary>Allows to set the maximum radius.</summary>
        public Property<double> MaxRadius => Property<double>(optional: true);

        /// <summary>Allows to set the minimum radius.</summary>
        public Property<double> MinRadius => Property<double>(optional: true);

        /// <summary>Allows to defines the height of the funnel chart neck with respect to the chart area.</summary>
        public Property<string> NeckHeight => Property<string>(optional: true);

        /// <summary>Allows to defines the width of the funnel chart neck with respect to the chart area.</summary>
        public Property<string> NeckWidth => Property<string>(optional: true);

        /// <summary>Allows to set the opacity of the series.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Allows you to draw the chart series points with custom color for the pie, funnel, doughnut and pyramid chart types.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines how the values have to be reflected, whether through height/surface of the segments in pyramid series.</summary>
        public Property<FusionPivotViewPyramidModes> PyramidMode => Property<FusionPivotViewPyramidModes>(optional: true);

        /// <summary>Allows to set the axis, based on which the line series will be split.</summary>
        public Property<FusionPivotViewSegment> SegmentAxis => Property<FusionPivotViewSegment>(optional: true);

        /// <summary>Allows to set the collection of regions that helps to differentiate a line series.</summary>
        public LiveObjects<ChartSegmentModel> Segments => LiveObjects<ChartSegmentModel>(optional: true);

        /// <summary>Allows to set the custom style for the selected series or points.</summary>
        public Property<string?> SelectionStyle => Property<string?>(optional: true);

        /// <summary>Allows to set the type of spline to be rendered.</summary>
        public Property<FusionPivotViewSplineType> SplineType => Property<FusionPivotViewSplineType>(optional: true);

        /// <summary>This allows grouping the chart series in stacked column / bar charts.</summary>
        public Property<string> StackingGroup => Property<string>(optional: true);

        /// <summary>Allows to defines start angle for the pie, funnel, doughnut and pyramid chart series.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);

        /// <summary>Allows to set the provided value will be considered as a Tooltip name.</summary>
        public Property<string> TooltipMappingName => Property<string>(optional: true);

        /// <summary>Allows to set the collection of trendlines that are used to predict the trend.</summary>
        public LiveObjects<TrendlineModel> Trendlines => LiveObjects<TrendlineModel>(optional: true);

        /// <summary>Allows to set the type of the series are Line - Allows to display the pivot chart with line series.</summary>
        public Property<FusionPivotViewPivotSeriesChartSeriesType> Type => Property<FusionPivotViewPivotSeriesChartSeriesType>(optional: true);

        /// <summary>Allows to set the visibility of series.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Allows to set the stroke width for the series that is applicable only for Line type series.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class CrosshairSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CrosshairSettingsModel")]
    public sealed class CrosshairSettingsModel : JsObject
    {
        /// <summary>Specifies the pattern of dashes and gaps used to stroke the crosshair line.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>If set to true, the crosshair line becomes visible.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>If set to true, highlights the entire category range when hovered over.</summary>
        public Property<bool> HighlightCategory => Property<bool>(optional: true);

        /// <summary>The color of the horizontal crosshair line accepts values in hex and rgba as valid CSS color strings.</summary>
        public Property<string> HorizontalLineColor => Property<string>(optional: true);

        /// <summary>The line property allows defining the appearance of the crosshair line, including its color and width.</summary>
        public BorderModel Line => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the line type for the crosshair.</summary>
        public Property<FusionPivotViewLineType> LineType => Property<FusionPivotViewLineType>(optional: true);

        /// <summary>Specifies the opacity level for the crosshair, which controls its transparency.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Enables or disables the crosshair snap behavior.</summary>
        public Property<bool> SnapToData => Property<bool>(optional: true);

        /// <summary>The color of the vertical crosshair line accepts values in hex and rgba as valid CSS color strings.</summary>
        public Property<string> VerticalLineColor => Property<string>(optional: true);
    }

    /// <summary>Interface for a class LegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LegendSettingsModel")]
    public sealed class LegendSettingsModel : JsObject
    {
        /// <summary>Options to improve accessibility for legend elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>(optional: true);

        /// <summary>Defines the alignment of the legend in the chart.</summary>
        public Property<FusionPivotViewAlignment> Alignment => Property<FusionPivotViewAlignment>(optional: true);

        /// <summary>The background color of the legend, which accepts values in hex and rgba as valid CSS color strings.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options for customizing the border of the legend.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Options to customize the left, right, top, and bottom padding for the chart legend container.</summary>
        public ContainerPaddingModel ContainerPadding => LiveObject<ContainerPaddingModel>(optional: true);

        /// <summary>A description of the legend that provides additional information for screen readers.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>If set to true, the series will be highlighted when hovering over the legend.</summary>
        public Property<bool> EnableHighlight => Property<bool>(optional: true);

        /// <summary>If set to true, the legend will be displayed using pages.</summary>
        public Property<bool> EnablePages => Property<bool>(optional: true);

        /// <summary>When set to true, all legend items are rendered with an equal width, which is the maximum width of all items.</summary>
        public Property<bool> FixedWidth => Property<bool>(optional: true);

        /// <summary>Specifies the height of the legend in pixels.</summary>
        public Property<string?> Height => Property<string?>(optional: true);

        /// <summary>If isInversed is set to true, it inverses the legend item content (image and text).</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Option to customize the padding between legend items.</summary>
        public Property<double?> ItemPadding => Property<double?>(optional: true);

        /// <summary>Specifies the layout of the legend items in the chart.</summary>
        public Property<FusionPivotViewLegendLayout> Layout => Property<FusionPivotViewLegendLayout>(optional: true);

        /// <summary>Specifies the location of the legend relative to the chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>Options for customizing the left, right, top, and bottom margins of the chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the maximum number of columns to allow in the available space when the layout is set to 'Auto'.</summary>
        public Property<double?> MaximumColumns => Property<double?>(optional: true);

        /// <summary>Specifies the maximum width of the legend text labels.</summary>
        public Property<double?> MaximumLabelWidth => Property<double?>(optional: true);

        /// <summary>Specifies the maximum width of the legend title.</summary>
        public Property<double> MaximumTitleWidth => Property<double>(optional: true);

        /// <summary>Defines the mode for displaying legend items.</summary>
        public Property<FusionPivotViewLegendMode> Mode => Property<FusionPivotViewLegendMode>(optional: true);

        /// <summary>Customizes the opacity of the legend.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Option to customize the padding around the legend items.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Sets the position of the legend in the chart.</summary>
        public Property<FusionPivotViewLegendPosition> Position => Property<FusionPivotViewLegendPosition>(optional: true);

        /// <summary>If reverse is set to true, it reverses the order of the legend items.</summary>
        public Property<bool> Reverse => Property<bool>(optional: true);

        /// <summary>Specify the height of the legend in pixels.</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Padding between the legend shape and text.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Specify the width of the legend in pixels.</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>The tabIndex property determines the order in which the legend receives focus when navigating through elements with the keyboard.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the custom template used to display the legend content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the behavior for handling the overflow of legend text.</summary>
        public Property<FusionPivotViewLabelOverflow> TextOverflow => Property<FusionPivotViewLabelOverflow>(optional: true);

        /// <summary>The textStyle property provides options to customize the appearance of the text in the legend, including the font family, size, style, weight, and color.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the text wrap behavior for the legend text when it overflows.</summary>
        public Property<FusionPivotViewTextWrap> TextWrap => Property<FusionPivotViewTextWrap>(optional: true);

        /// <summary>Specifies the title of the legend.</summary>
        public Property<string?> Title => Property<string?>(optional: true);

        /// <summary>The titlePosition property specifies the position of the legend title.</summary>
        public Property<FusionPivotViewLegendTitlePosition> TitlePosition => Property<FusionPivotViewLegendTitlePosition>(optional: true);

        /// <summary>The titleStyle property configures the font settings for the legend title, including font family, size, style, weight, and color.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>If set to true, the series visibility will collapse based on the legend's visibility.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>If set to true, the legend will be displayed for the chart.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the legend in pixels.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>The bottom margin of the chart, specified in pixels.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>The left margin of the chart, specified in pixels.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>The right margin of the chart, specified in pixels.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>The top margin of the chart, specified in pixels.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PivotPieChartCenter.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotPieChartCenterModel")]
    public sealed class PivotPieChartCenterModel : JsObject
    {
        /// <summary>X value of the center.</summary>
        public Property<string> X => Property<string>(optional: true);

        /// <summary>Y value of the center.</summary>
        public Property<string> Y => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PivotAxis.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotAxisModel")]
    public sealed class PivotAxisModel : JsObject
    {
        /// <summary>Allows to set the border of the multi level labels.</summary>
        public LabelBorderModel Border => LiveObject<LabelBorderModel>(optional: true);

        /// <summary>Allows to set the polar radar radius position.</summary>
        public Property<double> Coefficient => Property<double>(optional: true);

        /// <summary>Allows options to customize the crosshair ToolTip.</summary>
        public CrosshairTooltipModel CrosshairTooltip => LiveObject<CrosshairTooltipModel>(optional: true);

        /// <summary>Allows to set the description for axis and its element.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>Allows to set the position of labels at the edge of the axis.They are, Shift: Shifts the edge labels.</summary>
        public Property<FusionPivotViewEdgeLabelPlacement> EdgeLabelPlacement => Property<FusionPivotViewEdgeLabelPlacement>(optional: true);

        /// <summary>Allows to set the Trim property for an axis.</summary>
        public Property<bool> EnableTrim => Property<bool>(optional: true);

        /// <summary>Allows to set the interval for an axis.</summary>
        public Property<double?> Interval => Property<double?>(optional: true);

        /// <summary>Allows to specify the indexed category to the axis.</summary>
        public Property<bool> IsIndexed => Property<bool>(optional: true);

        /// <summary>Allows to specify whether the axis to be rendered in inversed manner or not.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>It used to format the axis label that accepts any global string format like 'C', 'n1', 'P' etc.</summary>
        public Property<string> LabelFormat => Property<string>(optional: true);

        /// <summary>Allows to set the actions like Hide, Rotate45, and Rotate90 when the axis labels intersect with each other.They are, Rotate45: Rotates the label to 45 degree when it intersects.</summary>
        public Property<FusionPivotViewLabelIntersectAction> LabelIntersectAction => Property<FusionPivotViewLabelIntersectAction>(optional: true);

        /// <summary>Allows to set the placement of a label for category axis.</summary>
        public Property<FusionPivotViewLabelPlacement> LabelPlacement => Property<FusionPivotViewLabelPlacement>(optional: true);

        /// <summary>Allows to set the placement of a labels to the axis line.</summary>
        public Property<FusionPivotViewAccumulationLabelPosition> LabelPosition => Property<FusionPivotViewAccumulationLabelPosition>(optional: true);

        /// <summary>Allows to set the angle to which the axis label gets rotated.</summary>
        public Property<double> LabelRotation => Property<double>(optional: true);

        /// <summary>Allows options to customize the axis label.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Allows options for customizing axis lines.</summary>
        public AxisLineModel LineStyle => LiveObject<AxisLineModel>(optional: true);

        /// <summary>Allows options for customizing major grid lines.</summary>
        public MajorGridLinesModel MajorGridLines => LiveObject<MajorGridLinesModel>(optional: true);

        /// <summary>Allows options for customizing major tick lines.</summary>
        public MajorTickLinesModel MajorTickLines => LiveObject<MajorTickLinesModel>(optional: true);

        /// <summary>Allows to set the maximum width of an axis label.</summary>
        public Property<double> MaximumLabelWidth => Property<double>(optional: true);

        /// <summary>Allows options for customizing minor grid lines.</summary>
        public MinorGridLinesModel MinorGridLines => LiveObject<MinorGridLinesModel>(optional: true);

        /// <summary>Allows options for customizing minor tick lines.</summary>
        public MinorTickLinesModel MinorTickLines => LiveObject<MinorTickLinesModel>(optional: true);

        /// <summary>Allows to set the number of minor ticks per interval.</summary>
        public Property<double> MinorTicksPerInterval => Property<double>(optional: true);

        /// <summary>If set to true, the axis will render at the opposite side of its default position.</summary>
        public Property<bool> OpposedPosition => Property<bool>(optional: true);

        /// <summary>Allows to set the left and right padding for the plot area in pixels.</summary>
        public Property<double> PlotOffset => Property<double>(optional: true);

        /// <summary>Allows to set the start angle for the series.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);

        /// <summary>Allows to set the stripLine collection for the axis.</summary>
        public LiveObjects<StripLineSettingsModel> StripLines => LiveObjects<StripLineSettingsModel>(optional: true);

        /// <summary>Allows to set the tabindex value for the axis.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Allows to set the placement of a ticks to the axis line.</summary>
        public Property<FusionPivotViewAccumulationLabelPosition> TickPosition => Property<FusionPivotViewAccumulationLabelPosition>(optional: true);

        /// <summary>Allows to set the title of an axis.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Allows options for customizing the axis title.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>If set to true, axis label will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Allows to scale the axis by this value.</summary>
        public Property<double?> ZoomFactor => Property<double?>(optional: true);
    }

    /// <summary>Interface for a class Indexes.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IndexesModel")]
    public sealed class IndexesModel : JsObject
    {
        /// <summary>Specifies the index of the data point within the series.</summary>
        public Property<double> Point => Property<double>(optional: true);

        /// <summary>Specifies the index of the series.</summary>
        public Property<double> Series => Property<double>(optional: true);
    }

    /// <summary>Interface for a class titleSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "titleSettingsModel")]
    public sealed class TitleSettingsModel : JsObject
    {
        /// <summary>Options to improve accessibility for chart title and subtitle elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>(optional: true);

        /// <summary>The background property sets the background color of the chart title and subtitle.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>The border property allows configuring the border settings for the chart title and subtitle.</summary>
        public TitleBorderModel Border => LiveObject<TitleBorderModel>(optional: true);

        /// <summary>The color property specifies the color of the text used for the chart title and subtitle.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>The fontFamily property specifies the font family for the text used in the chart title and subtitle.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>The fontStyle property specifies the style of the text used for the chart title and subtitle.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>The fontWeight property specifies the weight (thickness) of the text used for the chart title and subtitle.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Specifies the opacity for the text.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Defines the position for the chart title and subtitle.</summary>
        public Property<FusionPivotViewTitlePosition> Position => Property<FusionPivotViewTitlePosition>(optional: true);

        /// <summary>Specifies the font size for the chart title and subtitle.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>The textAlignment property determines how the text is aligned within the specified area.</summary>
        public Property<FusionPivotViewAlignment> TextAlignment => Property<FusionPivotViewAlignment>(optional: true);

        /// <summary>The textOverflow property determines how the text in the chart title and subtitle behaves when it exceeds the available space.</summary>
        public Property<FusionPivotViewTextOverflow> TextOverflow => Property<FusionPivotViewTextOverflow>(optional: true);

        /// <summary>Defines the X coordinate for the chart title and subtitle.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Defines the Y coordinate for the chart title and subtitle.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PivotTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotTooltipSettingsModel")]
    public sealed class PivotTooltipSettingsModel : JsObject
    {
        /// <summary>Allows options to customize tooltip borders.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Allows to set the visibility of the tooltip.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>If set to true, ToolTip will animate while moving from one point to another.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Allows to set the visibility of the marker.</summary>
        public Property<bool> EnableMarker => Property<bool>(optional: true);

        /// <summary>Allows to set the fill color of the tooltip that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Allows to set the format the ToolTip content.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Allows to set the header for tooltip.</summary>
        public Property<string?> Header => Property<string?>(optional: true);

        /// <summary>Allows to set the fill color of the tooltip that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>If set to true, a single ToolTip will be displayed for every index.</summary>
        public Property<bool> Shared => Property<bool>(optional: true);

        /// <summary>Allows to set the custom template to format the ToolTip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Allows options to customize the ToolTip text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface for a class PivotZoomSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotZoomSettingsModel")]
    public sealed class PivotZoomSettingsModel : JsObject
    {
        /// <summary>If set to true, zooming will be performed on mouse up.</summary>
        public Property<bool> EnableDeferredZooming => Property<bool>(optional: true);

        /// <summary>If set to true, chart can be zoomed by using mouse wheel.</summary>
        public Property<bool> EnableMouseWheelZooming => Property<bool>(optional: true);

        /// <summary>Specifies whether chart needs to be panned by default.</summary>
        public Property<bool> EnablePan => Property<bool>(optional: true);

        /// <summary>If to true, chart can be pinched to zoom in / zoom out.</summary>
        public Property<bool> EnablePinchZooming => Property<bool>(optional: true);

        /// <summary>Specifies whether axis needs to have scrollbar.</summary>
        public Property<bool> EnableScrollbar => Property<bool>(optional: true);

        /// <summary>If set to true, chart can be zoomed by a rectangular selecting region on the plot area.</summary>
        public Property<bool> EnableSelectionZooming => Property<bool>(optional: true);

        /// <summary>Allows to specify whether to allow zooming vertically or horizontally or in both ways.</summary>
        public Property<FusionPivotViewZoomMode> Mode => Property<FusionPivotViewZoomMode>(optional: true);

        /// <summary>Allows to set the toolkit options for the zooming as follows: Zoom - Renders the zoom button.</summary>
        public Property<IReadOnlyList<FusionPivotViewToolbarItems>> ToolbarItems => Property<IReadOnlyList<FusionPivotViewToolbarItems>>(optional: true);
    }

    /// <summary>Allows the style information to customize the pivot table cell appearance.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IStyle")]
    public sealed class IStyle : JsObject
    {
        /// <summary>It allows to set the background color to the value cell in the pivot table.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>It allows to set the font color to the value cell in the pivot table.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>It allows to set the font family to the value cell in the pivot table.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>It allows to set the font size to the value cell in the pivot table.</summary>
        public Property<string> FontSize => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Authentication.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "AuthenticationModel")]
    public sealed class AuthenticationModel : JsObject
    {
        /// <summary>It allows to set the password to access the specified SSAS cube.</summary>
        public Property<string> Password => Property<string>(optional: true);

        /// <summary>It allows to set the user name to access the specified SSAS cube.</summary>
        public Property<string> UserName => Property<string>(optional: true);
    }

    /// <summary>Interface for a class CalculatedFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "CalculatedFieldSettingsModel")]
    public sealed class CalculatedFieldSettingsModel : JsObject
    {
        /// <summary>It allows to set format string that used to create calculated member with specified formatted values that to be displayed in the pivot table.</summary>
        public Property<string> FormatString => Property<string>(optional: true);

        /// <summary>It allows to set the formula/expression to the specified calculated field.</summary>
        public Property<string> Formula => Property<string>(optional: true);

        /// <summary>It allows to set hierarchy unique name, that used to create calculated member.</summary>
        public Property<string> HierarchyUniqueName => Property<string>(optional: true);

        /// <summary>It allows to set the field name that used to create as a calculated field.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class FieldOptions.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FieldOptionsModel")]
    public sealed class FieldOptionsModel : JsObject
    {
        /// <summary>Allows you to restrict the specific field's pivot button that is used to drag on runtime in the grouping bar and field list UI.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>(optional: true);

        /// <summary>Allows you to set the axis name to the specific field.</summary>
        public Property<string> Axis => Property<string>(optional: true);

        /// <summary>Allows you to set the selective field, which used to display the values with either DifferenceFrom or PercentageOfDifferenceFrom or PercentageOfParentTotal aggregate types.</summary>
        public Property<string> BaseField => Property<string>(optional: true);

        /// <summary>Allows you to set the selective item of a specific field, which used to display the values with either DifferenceFrom or PercentageOfDifferenceFrom aggregate types.</summary>
        public Property<string> BaseItem => Property<string>(optional: true);

        /// <summary>Allows you to set caption to the specific field.</summary>
        public Property<string> Caption => Property<string>(optional: true);

        /// <summary>Allows to specify the data type of specific field.</summary>
        public Property<string> DataType => Property<string>(optional: true);

        /// <summary>Allows you to either expand or collapse all the headers that are displayed in the pivot table.</summary>
        public Property<bool> ExpandAll => Property<bool>(optional: true);

        /// <summary>Allows you to create group folder for fields in pivot field list.</summary>
        public Property<string> GroupName => Property<string>(optional: true);

        /// <summary>Allows to set whether the specified field is a calculated field or not.</summary>
        public Property<bool> IsCalculatedField => Property<bool>(optional: true);

        /// <summary>Allows you to set whether the specified field is a named set or not.</summary>
        public Property<bool> IsNamedSet => Property<bool>(optional: true);

        /// <summary>Allows you to set the field name that needs to be displayed in row/column/value/filter axis of pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows you to show or hide the edit icon of a specific field that used to be displayed on the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowEditIcon => Property<bool>(optional: true);

        /// <summary>Allows you to show or hide the filter icon of a specific field that used to be displayed on the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowFilterIcon => Property<bool>(optional: true);

        /// <summary>Allows you to display all members items of a specific field to the pivot table, even doesn't have any data in its row/column intersection in data source.</summary>
        public Property<bool> ShowNoDataItems => Property<bool>(optional: true);

        /// <summary>Allows you to show or hide the remove icon of a specific field that used to be displayed in the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowRemoveIcon => Property<bool>(optional: true);

        /// <summary>Allows you to show or hide the sort icon of a specific field that used to be displayed in the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowSortIcon => Property<bool>(optional: true);

        /// <summary>Allows to show or hide sub-totals to a specific field in row/column axis of the pivot table.</summary>
        public Property<bool> ShowSubTotals => Property<bool>(optional: true);

        /// <summary>Allows you to show or hide the value type icon of a specific field that used to be displayed in the pivot button of the grouping bar and field list UI.</summary>
        public Property<bool> ShowValueTypeIcon => Property<bool>(optional: true);

        /// <summary>Allows to display the values in the pivot table with appropriate aggregations such as sum, product, count, average, etc… The available types are, Sum: Allows to display the pivot table values with sum.</summary>
        public Property<FusionPivotViewSummaryTypes> Type => Property<FusionPivotViewSummaryTypes>(optional: true);
    }

    /// <summary>Interface for a class ConditionalFormatSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ConditionalFormatSettingsModel")]
    public sealed class ConditionalFormatSettingsModel : JsObject
    {
        /// <summary>Allows to apply conditional formatting to the grand totals of row and column axis in the pivot table.</summary>
        public Property<bool> ApplyGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows you to choose the operator type such as equals, greater than, less than, etc.</summary>
        public Property<FusionPivotViewCondition> Conditions => Property<FusionPivotViewCondition>(optional: true);

        /// <summary>Allows to set the header text of a specific row/column field to apply conditional formatting.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Allows to set the value field name to apply conditional formatting.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Allows to set the custom styles for the formatting applied values in the pivot table.</summary>
        public IStyle Style => LiveObject<IStyle>(optional: true);

        /// <summary>Allows you to set the start value for applying conditional formatting.</summary>
        public Property<double> Value1 => Property<double>(optional: true);

        /// <summary>Allows you to set the end value for applying conditional formatting.</summary>
        public Property<double> Value2 => Property<double>(optional: true);
    }

    /// <summary>Interface for a class DrillOptions.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "DrillOptionsModel")]
    public sealed class DrillOptionsModel : JsObject
    {
        /// <summary>It allows to set the delimiter, which is used a separator to split the given members.</summary>
        public Property<string> Delimiter => Property<string>(optional: true);

        /// <summary>It allows to set the members to be either expanded or collapsed in the pivot table.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>It allows to set the field name whose members to be either expanded or collapsed in the pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Filter.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FilterModel")]
    public sealed class FilterModel : JsObject
    {
        /// <summary>Allows you to choose the operator type such as equals, greater than, less than, etc.</summary>
        public Property<FusionPivotViewOperators> Condition => Property<FusionPivotViewOperators>(optional: true);

        /// <summary>Allows you to specify the field members that used to be displayed based on the filter type provided in the pivot table.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Allows to set level of the field to fetch data from the cube for filtering.</summary>
        public Property<int> LevelCount => Property<int>(optional: true);

        /// <summary>Allows to set value field for evaluation using conditions and operands for filtering.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Allows you to set the field name that used to display the selective or conditional-based filter members that used to be displayed in the pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows to set level name of a specified field, where the filtering settings to be applied.</summary>
        public Property<string> SelectedField => Property<string>(optional: true);

        /// <summary>Allows you to set the specific filter type to display the filter members in the pivot table.</summary>
        public Property<FusionPivotViewFilterFilterType> Type => Property<FusionPivotViewFilterFilterType>(optional: true);

        /// <summary>Allows you to set the start value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<DateTime> Value1Date => WriteOnly<DateTime>(name: "value1", optional: true);

        /// <summary>Allows you to set the start value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<string> Value1 => WriteOnly<string>(optional: true);

        /// <summary>Allows you to set the end value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<DateTime> Value2Date => WriteOnly<DateTime>(name: "value2", optional: true);

        /// <summary>Allows you to set the end value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<string> Value2 => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class FormatSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "FormatSettingsModel")]
    public sealed class FormatSettingsModel : JsObject
    {
        /// <summary>It allows to specify the currency code to be used for formatting.</summary>
        public Property<string> Currency => Property<string>(optional: true);

        /// <summary>It allows to specify custom number format for formatting.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>It allows to specify maximum fraction digits to the formatted value.</summary>
        public Property<double> MaximumFractionDigits => Property<double>(optional: true);

        /// <summary>It allows to specify maximum significant digits to the formatted value.</summary>
        public Property<double> MaximumSignificantDigits => Property<double>(optional: true);

        /// <summary>It allows to specify minimum fraction digits to the formatted value.</summary>
        public Property<double> MinimumFractionDigits => Property<double>(optional: true);

        /// <summary>It allows to specify minimum integer digits to the formatted value.</summary>
        public Property<double> MinimumIntegerDigits => Property<double>(optional: true);

        /// <summary>It allows to specify minimum significant digits to the formatted value.</summary>
        public Property<double> MinimumSignificantDigits => Property<double>(optional: true);

        /// <summary>It allows to set the field name to apply format settings.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>It allows to specify the skeleton such as full, medium, long, short, etc.</summary>
        public Property<string> Skeleton => Property<string>(optional: true);

        /// <summary>It allows to specify the type of date formatting either date, dateTime or time.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>It allows to use grouping to the formatted value,.</summary>
        public Property<bool> UseGrouping => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class GroupSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "GroupSettingsModel")]
    public sealed class GroupSettingsModel : JsObject
    {
        /// <summary>It allows to set the caption to custom field that will be used to created from custom group fields in the pivot table.</summary>
        public Property<string> Caption => Property<string>(optional: true);

        /// <summary>It allows to set the custom group information to create custom group fields.</summary>
        public LiveObjects<ICustomGroups> CustomGroups => LiveObjects<ICustomGroups>(optional: true);

        /// <summary>It allows to set the start value/date to group fields to the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<DateTime> EndingAtDate => WriteOnly<DateTime>(name: "endingAt", optional: true);

        /// <summary>It allows to set the start value/date to group fields to the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<double> EndingAtNumber => WriteOnly<double>(name: "endingAt", optional: true);

        /// <summary>It allows to set the start value/date to group fields to the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<string> EndingAt => WriteOnly<string>(optional: true);

        /// <summary>It allows to specify the date group intervals such as years or quarter or months or days or hours or minutes or seconds to group fields based on that in the pivot table.</summary>
        public Property<IReadOnlyList<FusionPivotViewGroupInterval>> GroupInterval => Property<IReadOnlyList<FusionPivotViewGroupInterval>>(optional: true);

        /// <summary>It allows to set the specific field name to apply group settings.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>It allows to set the interval range to group field based on the specified range.</summary>
        public Property<double> RangeInterval => Property<double>(optional: true);

        /// <summary>It allows to set the start value/date to group fields from the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<DateTime> StartingAtDate => WriteOnly<DateTime>(name: "startingAt", optional: true);

        /// <summary>It allows to set the start value/date to group fields from the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<double> StartingAtNumber => WriteOnly<double>(name: "startingAt", optional: true);

        /// <summary>It allows to set the start value/date to group fields from the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<string> StartingAt => WriteOnly<string>(optional: true);

        /// <summary>It allows to set the type as date or number or custom to the specified field for apply grouping.</summary>
        public Property<FusionPivotViewGroupType> Type => Property<FusionPivotViewGroupType>(optional: true);
    }

    /// <summary>Interface for a class Sort.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "SortModel")]
    public sealed class SortModel : JsObject
    {
        /// <summary>Allows to set the field name to order their members either in ascending or descending in the pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows to apply sorting to the specified field either by ascending or descending or JSON order.</summary>
        public Property<FusionPivotViewSorting> Order => Property<FusionPivotViewSorting>(optional: true);
    }

    /// <summary>Interface for a class ValueSortSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ValueSortSettingsModel")]
    public sealed class ValueSortSettingsModel : JsObject
    {
        /// <summary>Defines the header text of the column field for which value-based sorting is applied (Relational).</summary>
        public Property<string> ColumnHeaderText => Property<string>(optional: true);

        /// <summary>Sets the sorting order for the specified column header field (Relational).</summary>
        public Property<FusionPivotViewSorting> ColumnSortOrder => Property<FusionPivotViewSorting>(optional: true);

        /// <summary>It allows to set the delimiter, which is used a separator to split the given header text.</summary>
        public Property<string> HeaderDelimiter => Property<string>(optional: true);

        /// <summary>It allows to set the member name of a specific field for value sorting.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>It allows to set the measure name to achieve value sorting based on this.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Defines the header text of the row field for which value-based sorting is applied (Relational).</summary>
        public Property<string> RowHeaderText => Property<string>(optional: true);

        /// <summary>Sets the sorting order for the specified row header field (Relational).</summary>
        public Property<FusionPivotViewSorting> RowSortOrder => Property<FusionPivotViewSorting>(optional: true);

        /// <summary>Allows to apply sorting to the specified field either by ascending or descending.</summary>
        public Property<FusionPivotViewSorting> SortOrder => Property<FusionPivotViewSorting>(optional: true);
    }

    /// <summary>Interface for a class Column.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ColumnModel")]
    public sealed class ColumnModel : JsObject
    {
        /// <summary>If allowEditing set to false, then it disables editing of a particular column.</summary>
        public Property<bool> AllowEditing => Property<bool>(optional: true);

        /// <summary>If allowFiltering set to false, then it disables filtering option and filter bar element of a particular column.</summary>
        public Property<bool> AllowFiltering => Property<bool>(optional: true);

        /// <summary>If allowGrouping set to false, then it disables grouping of a particular column.</summary>
        public Property<bool> AllowGrouping => Property<bool>(optional: true);

        /// <summary>If allowReordering set to false, then it disables reorder of a particular column.</summary>
        public Property<bool> AllowReordering => Property<bool>(optional: true);

        /// <summary>If allowResizing set to false, it disables resize option of a particular column.</summary>
        public Property<bool> AllowResizing => Property<bool>(optional: true);

        /// <summary>If allowSearching set to false, then it disables Searching of a particular column.</summary>
        public Property<bool> AllowSearching => Property<bool>(optional: true);

        /// <summary>If allowSorting set to false, then it disables sorting option of a particular column.</summary>
        public Property<bool> AllowSorting => Property<bool>(optional: true);

        /// <summary>If autoFit set to true, then the particular column content width will be adjusted based on its content in the initial rendering itself.</summary>
        public Property<bool> AutoFit => Property<bool>(optional: true);

        /// <summary>Defines the cell content's overflow mode.</summary>
        public Property<FusionPivotViewClipMode> ClipMode => Property<FusionPivotViewClipMode>(optional: true);

        /// <summary>commands provides an option to display command buttons in every cell.</summary>
        public LiveObjects<CommandModel> Commands => LiveObjects<CommandModel>(optional: true, nullable: true);

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>(optional: true);

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public WriteOnly<FusionPivotViewDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionPivotViewDataResult<TRow>>(name: "dataSource", optional: true);

        /// <summary>Defines default values for the component when adding a new record to the Grid.</summary>
        public WriteOnly<DateTime> DefaultValueDate => WriteOnly<DateTime>(name: "defaultValue", optional: true);

        /// <summary>Defines default values for the component when adding a new record to the Grid.</summary>
        public WriteOnly<bool> DefaultValueBoolean => WriteOnly<bool>(name: "defaultValue", optional: true);

        /// <summary>Defines default values for the component when adding a new record to the Grid.</summary>
        public WriteOnly<double> DefaultValueNumber => WriteOnly<double>(name: "defaultValue", optional: true);

        /// <summary>Defines default values for the component when adding a new record to the Grid.</summary>
        public WriteOnly<string> DefaultValue => WriteOnly<string>(optional: true);

        /// <summary>If disableHtmlEncode is set to true, it encodes the HTML of the header and content cells.</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>(optional: true);

        /// <summary>If displayAsCheckBox is set to true, it displays the column value as a check box instead of Boolean value.</summary>
        public Property<bool> DisplayAsCheckBox => Property<bool>(optional: true);

        /// <summary>Defines the cell edit template that used as editor for a particular column.</summary>
        public WriteOnly<string> EditTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the type of component for editing.</summary>
        public Property<string> EditType => Property<string>(optional: true);

        /// <summary>Allows grid to perform column spanning on the specified column.</summary>
        public Property<bool> EnableColumnSpan => Property<bool>(optional: true);

        /// <summary>If enableGroupByFormat set to true, then it groups the particular column by formatted values.</summary>
        public Property<bool> EnableGroupByFormat => Property<bool>(optional: true);

        /// <summary>Allows grid to perform row spanning on the specified column.</summary>
        public Property<bool> EnableRowSpan => Property<bool>(optional: true);

        /// <summary>Defines the field name of column which is mapped with mapping name of DataSource.</summary>
        public Property<string> Field => Property<string>(optional: true);

        /// <summary>Defines the filter template/UI that used as filter for a particular column.</summary>
        public WriteOnly<string> FilterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the mapping column name of the foreign data source.</summary>
        public Property<string?> ForeignKeyField => Property<string?>(optional: true);

        /// <summary>Defines the display column name from the foreign data source which will be obtained from comparing local and foreign data.</summary>
        public Property<string?> ForeignKeyValue => Property<string?>(optional: true);

        /// <summary>defines which side the column need to freeze The available built-in freeze directions are Left - Freeze the column at left side.</summary>
        public Property<FusionPivotViewFreeze> Freeze => Property<FusionPivotViewFreeze>(optional: true);

        /// <summary>Defines the column template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string?> HeaderText => Property<string?>(optional: true);

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionPivotViewPdfHAlign?> HeaderTextAlign => Property<FusionPivotViewPdfHAlign?>(optional: true);

        /// <summary>column visibility can change based on its [Media Queries](http://cssmediaqueries.com/what-are-css-media-queries.html).</summary>
        public Property<string> HideAtMedia => Property<string>(optional: true);

        /// <summary>Gets the unique identifier value of the column.</summary>
        public Property<int?> Index => Property<int?>(optional: true);

        /// <summary>You can use this property to freeze selected columns in grid.</summary>
        public Property<bool> IsFrozen => Property<bool>(optional: true);

        /// <summary>If isIdentity is set to true, then this column is considered as identity column.</summary>
        public Property<bool> IsIdentity => Property<bool>(optional: true);

        /// <summary>If isPrimaryKey is set to true, considers this column as the primary key constraint.</summary>
        public Property<bool> IsPrimaryKey => Property<bool>(optional: true);

        /// <summary>Defines the mapping column name of the foreign data source.</summary>
        public Property<bool> LockColumn => Property<bool>(optional: true);

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth", optional: true);

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>(optional: true);

        /// <summary>Defines the minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth", optional: true);

        /// <summary>Defines the minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>(optional: true);

        /// <summary>If showColumnMenu set to false, then it disable the column menu of a particular column.</summary>
        public Property<bool> ShowColumnMenu => Property<bool>(optional: true);

        /// <summary>If showInColumnChooser set to false, then hides the particular column in column chooser.</summary>
        public Property<bool> ShowInColumnChooser => Property<bool>(optional: true);

        /// <summary>Defines the column template that renders customized element in each cell of the column.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Determines the behavior of the aria-label attribute for cells in template columns.</summary>
        public TemplateProps TemplateOptions => LiveObject<TemplateProps>(optional: true);

        /// <summary>Defines the alignment of the column in both header and content cells.</summary>
        public Property<FusionPivotViewPdfHAlign> TextAlign => Property<FusionPivotViewPdfHAlign>(optional: true);

        /// <summary>Defines the data type of the column.</summary>
        public Property<string?> Type => Property<string?>(optional: true);

        /// <summary>Gets the unique identifier value of the column.</summary>
        public Property<string> Uid => Property<string>(optional: true);

        /// <summary>If visible is set to false, hides the particular column.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IFieldListOptions.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IFieldListOptions")]
    public sealed class IFieldListOptions : JsObject
    {
    }

    /// <summary>Configures the text wrap settings of the Grid.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TextWrapSettings")]
    public sealed class TextWrapSettings : JsObject
    {
        /// <summary>The wrapMode property defines how the text in the grid cells should be wrapped.</summary>
        public Property<FusionPivotViewWrapMode> WrapMode => Property<FusionPivotViewWrapMode>();
    }

    /// <summary>What EJ2 passes or holds as PivotView.HyperCellClickEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.HyperCellClickEventArgs.data")]
    public sealed class HyperCellClickEventArgsData : JsObject
    {
        /// <summary>Gets actualText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ActualText => Property<string>();

        /// <summary>Gets axis, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Axis => Property<string>();

        /// <summary>Gets colIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ColIndex => Property<int>();

        /// <summary>Gets formattedText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FormattedText => Property<string>();

        /// <summary>Gets level, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Gets rowIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Gets valueSort, which EJ2 passes here at run time (seen by the probe).</summary>
        public HyperCellClickEventArgsDataValueSort ValueSort => LiveObject<HyperCellClickEventArgsDataValueSort>();
    }

    /// <summary>Interface for a class ConditionalSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ConditionalSettingsModel")]
    public sealed class ConditionalSettingsModel : JsObject
    {
        /// <summary>Allows to choose the operator type such as Equals, GreaterThan, LessThan, etc.</summary>
        public Property<FusionPivotViewCondition> Conditions => Property<FusionPivotViewCondition>(optional: true);

        /// <summary>Allows to specify the row or column header to get visibility of hyperlink option for specific row or column header.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Allows to specify the value field caption to get visibility of hyperlink option for specific measure.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Allows to set the start value to get visibility of hyperlink option based on the condition applied.</summary>
        public Property<double> Value1 => Property<double>(optional: true);

        /// <summary>Allows you to set the end value to get visibility of hyperlink option based on the condition applied.</summary>
        public Property<double> Value2 => Property<double>(optional: true);
    }

    /// <summary>Allows specific fields used to display the values with specific format that used to be displayed in the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IFormatSettings")]
    public sealed class IFormatSettings : JsObject
    {
        /// <summary>Species which currency symbol to consider.</summary>
        public Property<string> AltSymbol => Property<string>(optional: true);

        /// <summary>Specifies the calendar mode other than gregorian.</summary>
        public Property<string> Calendar => Property<string>(optional: true);

        /// <summary>Specifies the currency code to be used for formatting.</summary>
        public Property<string> Currency => Property<string>(optional: true);

        /// <summary>Specifies custom number format for formatting.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Specifies whether to ignore currency symbol in formatted value,.</summary>
        public Property<bool> IgnoreCurrency => Property<bool>(optional: true);

        /// <summary>Enable server side date formating.</summary>
        public Property<bool> IsServerRendered => Property<bool>(optional: true);

        /// <summary>Specifies maximum fraction digits in formatted value.</summary>
        public Property<double> MaximumFractionDigits => Property<double>(optional: true);

        /// <summary>Specifies maximum significant digits in formatted value.</summary>
        public Property<double> MaximumSignificantDigits => Property<double>(optional: true);

        /// <summary>Specifies minimum fraction digits in formatted value.</summary>
        public Property<double> MinimumFractionDigits => Property<double>(optional: true);

        /// <summary>Specifies minimum integer digits in formatted value.</summary>
        public Property<double> MinimumIntegerDigits => Property<double>(optional: true);

        /// <summary>Specifies minimum significant digits in formatted value.</summary>
        public Property<double> MinimumSignificantDigits => Property<double>(optional: true);

        /// <summary>It allows to set the field name to apply format settings.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the skeleton for perform formatting.</summary>
        public Property<string> Skeleton => Property<string>(optional: true);

        /// <summary>Specifies the type of date formatting either date, dateTime or time.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Specifies whether to use grouping or not in formatted value,.</summary>
        public Property<bool> UseGrouping => Property<bool>(optional: true);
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

    /// <summary>PdfGridColumn class represents the schema of a column in a 'PdfGrid'.</summary>
    [Mirrors("@syncfusion/ej2-pdf-export", "PdfGridColumn")]
    public sealed class PdfGridColumn : JsObject
    {
    }

    /// <summary>Defines the styles information to customize the PDF cell.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PdfStyle")]
    public sealed class PdfStyle : JsObject
    {
        /// <summary>Defines the background color.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Defines the font bold.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Defines the grid border.</summary>
        public PdfBorder Border => LiveObject<PdfBorder>(optional: true);

        /// <summary>Defines the font family.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Defines the font size.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the italic font.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Defines the strike-out font.</summary>
        public Property<bool> Strikeout => Property<bool>(optional: true);

        /// <summary>Defines the brush color of font.</summary>
        public Property<string> TextBrushColor => Property<string>(optional: true);

        /// <summary>Defines the pen color of font.</summary>
        public Property<string> TextPenColor => Property<string>(optional: true);

        /// <summary>Defines the underlined font.</summary>
        public Property<bool> Underline => Property<bool>(optional: true);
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

    /// <summary>Allows you to set the credential information to access the specified SSAS cube.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IAuthenticationInfo")]
    public sealed class IAuthenticationInfo : JsObject
    {
        /// <summary>It allows to set the password to access the specified SSAS cube.</summary>
        public Property<string> Password => Property<string>(optional: true);

        /// <summary>It allows to set the user name to access the specified SSAS cube.</summary>
        public Property<string> UserName => Property<string>(optional: true);
    }

    /// <summary>Allows specific fields used to display their the headers to be either expanded or collapsed in the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IDrillOptions")]
    public sealed class IDrillOptions : JsObject
    {
        /// <summary>It allows to set the delimiter, which is used a separator to split the given members.</summary>
        public Property<string> Delimiter => Property<string>(optional: true);

        /// <summary>It allows to set the members to be either expanded or collapsed in the pivot table.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>It allows to set the field name whose members to be either expanded or collapsed in the pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Allows specific fields to group their data on the basis of their type.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IGroupSettings")]
    public sealed class IGroupSettings : JsObject
    {
        /// <summary>It allows to set the caption to custom field that will be used to created from custom group fields in the pivot table.</summary>
        public Property<string> Caption => Property<string>(optional: true);

        /// <summary>It allows to set the custom group information to create custom group fields.</summary>
        public LiveObjects<ICustomGroups> CustomGroups => LiveObjects<ICustomGroups>(optional: true);

        /// <summary>It allows to set the start value/date to group fields to the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<DateTime> EndingAtDate => WriteOnly<DateTime>(name: "endingAt", optional: true);

        /// <summary>It allows to set the start value/date to group fields to the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<double> EndingAtNumber => WriteOnly<double>(name: "endingAt", optional: true);

        /// <summary>It allows to set the start value/date to group fields to the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<string> EndingAt => WriteOnly<string>(optional: true);

        /// <summary>It allows to specify the date group intervals such as years or quarter or months or days or hours or minutes or seconds to group fields based on that in the pivot table.</summary>
        public Property<IReadOnlyList<FusionPivotViewGroupInterval>> GroupInterval => Property<IReadOnlyList<FusionPivotViewGroupInterval>>(optional: true);

        /// <summary>It allows to set the specific field name to apply group settings.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>It allows to set the interval range to group field based on the specified range.</summary>
        public Property<double> RangeInterval => Property<double>(optional: true);

        /// <summary>It allows to set the start value/date to group fields from the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<DateTime> StartingAtDate => WriteOnly<DateTime>(name: "startingAt", optional: true);

        /// <summary>It allows to set the start value/date to group fields from the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<double> StartingAtNumber => WriteOnly<double>(name: "startingAt", optional: true);

        /// <summary>It allows to set the start value/date to group fields from the specified range that to be displayed in the pivot table.</summary>
        public WriteOnly<string> StartingAt => WriteOnly<string>(optional: true);

        /// <summary>It allows to set the type as date or number or custom to the specified field for apply grouping.</summary>
        public Property<FusionPivotViewGroupType> Type => Property<FusionPivotViewGroupType>(optional: true);
    }

    /// <summary>Allows to sort individual value field and its aggregated values either in row or column axis to ascending or descending order.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IValueSortSettings")]
    public sealed class IValueSortSettings : JsObject
    {
        /// <summary>Defines the header text of the column field for which value-based sorting is applied (Relational).</summary>
        public Property<string> ColumnHeaderText => Property<string>(optional: true);

        /// <summary>It allows to set the column index of the value cell.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Sets the sorting order for the specified column header field (Relational).</summary>
        public Property<FusionPivotViewSorting> ColumnSortOrder => Property<FusionPivotViewSorting>(optional: true);

        /// <summary>It allows to set the delimiter, which is used a separator to split the given header text.</summary>
        public Property<string> HeaderDelimiter => Property<string>(optional: true);

        /// <summary>It allows to set the member name of a specific field for value sorting.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>It allows to set the measure name to achieve value sorting based on this.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Defines the header text of the row field for which value-based sorting is applied (Relational).</summary>
        public Property<string> RowHeaderText => Property<string>(optional: true);

        /// <summary>It allows to set the row index of the value cell.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Sets the sorting order for the specified row header field (Relational).</summary>
        public Property<FusionPivotViewSorting> RowSortOrder => Property<FusionPivotViewSorting>(optional: true);

        /// <summary>Allows to apply sorting to the specified field either by ascending or descending.</summary>
        public Property<FusionPivotViewSorting> SortOrder => Property<FusionPivotViewSorting>(optional: true);
    }

    /// <summary>Defines the edited information such as current edit type, action and its edited record information such as edited data, previous data and index positions of before editing performed.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotEditInfo")]
    public sealed class PivotEditInfo : JsObject
    {
        /// <summary>Defines the current edit action such as add, edit, save and delete.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Defines the edited raw data.</summary>
        public LiveObjects<IDataSet> CurrentData => LiveObjects<IDataSet>(optional: true);

        /// <summary>Defines the data that used to update the pivot table.</summary>
        public LiveObjects<IDataSet> Data => LiveObjects<IDataSet>(optional: true);

        /// <summary>Defines the actual raw data.</summary>
        public LiveObjects<IDataSet> PreviousData => LiveObjects<IDataSet>(optional: true);

        /// <summary>Defines the index position of the actual raw data.</summary>
        public Property<IReadOnlyList<double>> PreviousPosition => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Defines the current edit type such as batch, inline, dialog and command columns.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>Defines the export information such as current export type and its additional settings such as page size, orientation, header, footer, etc.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotExportInfo")]
    public sealed class PivotExportInfo : JsObject
    {
        /// <summary>Defines the current export type such as PDF, Excel, and CSV.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>Defines the current toolbar information such as current display options and its settings such as chart settings, grid settings, etc.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotToolbarInfo")]
    public sealed class PivotToolbarInfo : JsObject
    {
        /// <summary>Defines the pivot chart settings such as chart series, chart area, axis labels, legends, border, crosshairs, theme, title, tooltip, zooming, etc.</summary>
        public ChartSettingsObject ChartSettings => LiveObject<ChartSettingsObject>(optional: true);

        /// <summary>Defines the current display settings such as current view port as either pivot table or pivot chart or both table and chart.</summary>
        public DisplayOptionObject DisplayOption => LiveObject<DisplayOptionObject>(optional: true);

        /// <summary>Defines the pivot table settings such as column width, row height, grid lines, text wrap settings, selection settings, etc.</summary>
        public GridSettingsObject GridSettings => LiveObject<GridSettingsObject>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as INumberIndex.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "INumberIndex")]
    public sealed class INumberIndex : JsObject
    {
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
        public Property<FusionPivotViewClipMode> ClipMode => Property<FusionPivotViewClipMode>();

        /// <summary>commands provides an option to display command buttons in every cell.</summary>
        public LiveObjects<CommandModel> Commands => LiveObjects<CommandModel>(nullable: true);

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public WriteOnly<FusionPivotViewDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionPivotViewDataResult<TRow>>(name: "dataSource");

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
        public Property<FusionPivotViewFreeze> Freeze => Property<FusionPivotViewFreeze>();

        /// <summary>Defines the header template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string?> HeaderText => Property<string?>();

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionPivotViewPdfHAlign?> HeaderTextAlign => Property<FusionPivotViewPdfHAlign?>();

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
        public Property<FusionPivotViewPdfHAlign> TextAlign => Property<FusionPivotViewPdfHAlign>();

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

    /// <summary>What EJ2 passes or holds as ExcelFooter.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelFooter")]
    public sealed class ExcelFooter : JsObject
    {
        /// <summary>Defines the number of rows between the grid data and footer.</summary>
        public Property<double> FooterRows => Property<double>(optional: true);

        /// <summary>Defines the rows in footer content.</summary>
        public LiveObjects<ExcelRow> Rows => LiveObjects<ExcelRow>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExcelHeader.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelHeader")]
    public sealed class ExcelHeader : JsObject
    {
        /// <summary>Defines the number of rows between the header and grid data.</summary>
        public Property<double> HeaderRows => Property<double>(optional: true);

        /// <summary>Defines the rows in header content.</summary>
        public LiveObjects<ExcelRow> Rows => LiveObjects<ExcelRow>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as MultipleExport.</summary>
    [Mirrors("@syncfusion/ej2-grids", "MultipleExport")]
    public sealed class MultipleExport : JsObject
    {
        /// <summary>Defines the number of blank rows between the multiple grid data.</summary>
        public Property<double> BlankRows => Property<double>(optional: true);

        /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
        public Property<FusionPivotViewMultipleExportType> Type => Property<FusionPivotViewMultipleExportType>(optional: true);
    }

    /// <summary>Query class is used to build query which is used by the DataManager to communicate with datasource.</summary>
    [Mirrors("@syncfusion/ej2-data", "Query")]
    public sealed class Query : JsObject
    {
        /// <summary>Adds additional parameter which will be sent along with the request which will be generated while DataManager execute.</summary>
        public MethodResult<Query> AddParams(Arg<string> key, Arg<string?> value) => Method<Query>([key, value]);

        /// <summary>Aggregate the data with given type and field name.</summary>
        public MethodResult<Query> Aggregate(Arg<string> type, Arg<Field> field) => Method<Query>([type, field]);

        /// <summary>Creates deep copy of the Query object.</summary>
        public Query Clone() => ReturnedObject<Query>();

        /// <summary>Expands the related table.</summary>
        public MethodResult<Query> Expand(Arg<string> tables) => Method<Query>([tables]);

        /// <summary>Sets the foreign key which is used to get data from the related table.</summary>
        public MethodResult<Query> ForeignKey(Arg<string> key) => Method<Query>([key]);

        /// <summary>Specifies the name of table to retrieve data in query execution.</summary>
        public MethodResult<Query> From(Arg<string> tableName) => Method<Query>([tableName]);

        /// <summary>Groups data with the given field name.</summary>
        public MethodResult<Query> Group(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Gets data based on the given page index and size.</summary>
        public MethodResult<Query> Page(Arg<int> pageIndex, Arg<int> pageSize) => Method<Query>([pageIndex, pageSize]);

        /// <summary>Gets data based on the given start and end index.</summary>
        public MethodResult<Query> Range(Arg<double> start, Arg<double> end) => Method<Query>([start, end]);

        /// <summary>It is used to get total number of records in the DataManager execution result.</summary>
        public MethodResult<Query> RequiresCount() => Method<Query>();

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey) => Method<Query>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey) => Method<Query>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey) => Method<Query>([searchKey]);

        /// <summary>Selects specified columns from the data source.</summary>
        public MethodResult<Query> Select(Arg<Field> fieldNames) => Method<Query>([fieldNames]);

        /// <summary>Sets the primary key.</summary>
        public MethodResult<Query> SetKey(Arg<Field> field) => Method<Query>([field]);

        /// <summary>Skips data with given number of records count from the top of the data source.</summary>
        public MethodResult<Query> Skip(Arg<double> nos) => Method<Query>([nos]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<Query>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName, Arg<string> comparer) => Method<Query>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Sorts data in descending order.</summary>
        public MethodResult<Query> SortByDesc(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction, Arg<string> foreignKeyValue) => Method<Query>([fieldName, comparer, isFromGroup, direction, foreignKeyValue]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction) => Method<Query>([fieldName, comparer, isFromGroup, direction]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<Query>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer) => Method<Query>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Gets data from the top of the data source based on given number of records count.</summary>
        public MethodResult<Query> Take(Arg<double> nos) => Method<Query>([nos]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator) => Method<Query>([(Arg<Predicate>)fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator) => Method<Query>([fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName) => Method<Query>([(Arg<Predicate>)fieldName]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName) => Method<Query>([fieldName]);
    }

    /// <summary>What EJ2 passes or holds as ExcelTheme.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelTheme")]
    public sealed class ExcelTheme : JsObject
    {
        /// <summary>Defines the theme style of caption content.</summary>
        public ExcelStyle Caption => LiveObject<ExcelStyle>(optional: true);

        /// <summary>Defines the style of header content.</summary>
        public ExcelStyle Header => LiveObject<ExcelStyle>(optional: true);

        /// <summary>Defines the theme style of record content.</summary>
        public ExcelStyle Record => LiveObject<ExcelStyle>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfFooter.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfFooter")]
    public sealed class PdfFooter : JsObject
    {
        /// <summary>Defines the footer contents.</summary>
        public LiveObjects<PdfHeaderFooterContent> Contents => LiveObjects<PdfHeaderFooterContent>(optional: true);

        /// <summary>Defines the footer content distance from bottom.</summary>
        public Property<double> FromBottom => Property<double>(optional: true);

        /// <summary>Defines the height of footer content.</summary>
        public Property<double> Height => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfHeader.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeader")]
    public sealed class PdfHeader : JsObject
    {
        /// <summary>Defines the header contents.</summary>
        public LiveObjects<PdfHeaderFooterContent> Contents => LiveObjects<PdfHeaderFooterContent>(optional: true);

        /// <summary>Defines the header content distance from top.</summary>
        public Property<double> FromTop => Property<double>(optional: true);

        /// <summary>Defines the height of header content.</summary>
        public Property<double> Height => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as MultiplePdfExport.</summary>
    [Mirrors("@syncfusion/ej2-grids", "MultiplePdfExport")]
    public sealed class MultiplePdfExport : JsObject
    {
        /// <summary>Defines the blank space between the multiple grid data.</summary>
        public Property<double> BlankSpace => Property<double>(optional: true);

        /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
        public Property<FusionPivotViewMultiplePdfExportType> Type => Property<FusionPivotViewMultiplePdfExportType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfTheme.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfTheme")]
    public sealed class PdfThemeObject : JsObject
    {
        /// <summary>Defines the theme style of caption content.</summary>
        public PdfThemeStyleObject Caption => LiveObject<PdfThemeStyleObject>(optional: true);

        /// <summary>Defines the style of header content.</summary>
        public PdfThemeStyleObject Header => LiveObject<PdfThemeStyleObject>(optional: true);

        /// <summary>Defines the theme style of record content.</summary>
        public PdfThemeStyleObject Record => LiveObject<PdfThemeStyleObject>(optional: true);
    }

    /// <summary>Defines the theme options for PDF export.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PdfThemeStyle")]
    public sealed class PdfThemeStyle : JsObject
    {
        /// <summary>Defines the bold of theme style.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Defines the borders of theme style.</summary>
        public PdfBorder Border => LiveObject<PdfBorder>(optional: true);

        /// <summary>Defines the font color of theme style.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Defines the font name of theme style.</summary>
        public Property<string> FontName => Property<string>(optional: true);

        /// <summary>Defines the font size of theme style.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the italic of theme style.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Defines the strikeout of theme style.</summary>
        public Property<bool> Strikeout => Property<bool>(optional: true);

        /// <summary>Defines the underline of theme style.</summary>
        public Property<bool> Underline => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PivotView.BeforeServiceInvokeEventArgs.internalProperties.headers.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.BeforeServiceInvokeEventArgs.internalProperties.headers")]
    public sealed class BeforeServiceInvokeEventArgsInternalPropertiesHeaders : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PivotView.BeforeServiceInvokeEventArgs.internalProperties.pageSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.BeforeServiceInvokeEventArgs.internalProperties.pageSettings")]
    public sealed class BeforeServiceInvokeEventArgsInternalPropertiesPageSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as FailureEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "FailureEventArgs")]
    public sealed class FailureEventArgs : JsObject
    {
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

        /// <summary>Defines the column index.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Defines the column object.</summary>
        public Column ColumnObject => LiveObject<Column>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the row element.</summary>
        public LiveObjects<ElementObject> RowElements => LiveObjects<ElementObject>(name: "row", optional: true);

        /// <summary>Defines the column object.</summary>
        public ReadOnly<Column?> ColumnObjectSource => ReadOnly<Column?>(name: "columnObject", optional: true);

        /// <summary>Defines the row element.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as BatchCancelArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BatchCancelArgs")]
    public sealed class BatchCancelArgs : JsObject
    {
        /// <summary>Defines the request type.</summary>
        public Property<string> RequestType => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BatchDeleteArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BatchDeleteArgs")]
    public sealed class BatchDeleteArgs : JsObject
    {
        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the deleted data.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);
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

        /// <summary>Defines the grid autofill data.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeBatchAddArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeBatchAddArgs")]
    public sealed class BeforeBatchAddArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);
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
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the row element.</summary>
        public LiveObjects<ElementObject> RowElements => LiveObjects<ElementObject>(name: "row", optional: true);

        /// <summary>Defines the deleted data.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeBatchSaveArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeBatchSaveArgs")]
    public sealed class BeforeBatchSaveArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeCopyEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCopyEventArgs")]
    public sealed class BeforeCopyEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the grid copied data.</summary>
        public Property<string> Data => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeCustomFilterOpenEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "BeforeCustomFilterOpenEventArgs")]
    public sealed class BeforeCustomFilterOpenEventArgs : JsObject
    {
        /// <summary>If cancel is set to true, the custom filter dialog will not be opened.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the field name of the column for which the custom filter is being opened.</summary>
        public Property<string> Column => Property<string>(optional: true);

        /// <summary>Specifies the target element for the custom filter menu items.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Specifies the target element for the custom filter menu items.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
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
        public Query Query => LiveObject<Query>(optional: true);

        /// <summary>Defines the request type.</summary>
        public Property<string> Request => Property<string>(optional: true);

        /// <summary>Defines the data.</summary>
        public Property<IReadOnlyList<TRow>> Result<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Defines the selected records.</summary>
        public VirtualInfo VirtualSelectRecords => LiveObject<VirtualInfo>(optional: true);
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

        /// <summary>Defines the parent element.</summary>
        public ReadOnly<ElementObject?> ElementSource => ReadOnly<ElementObject?>(name: "element", optional: true);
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
        public WriteOnly<DateTime> DataDate => WriteOnly<DateTime>(name: "data", optional: true);

        /// <summary>Mirrors EJ2's data.</summary>
        public WriteOnly<bool> DataBoolean => WriteOnly<bool>(name: "data", optional: true);

        /// <summary>Mirrors EJ2's data.</summary>
        public WriteOnly<double> DataNumber => WriteOnly<double>(name: "data", optional: true);

        /// <summary>Mirrors EJ2's data.</summary>
        public WriteOnly<string> Data => WriteOnly<string>(optional: true);

        /// <summary>Mirrors EJ2's rowIndex.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the grid pasted data.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);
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
        public Property<FusionPivotViewHierarchyGridPrintMode> HierarchyPrintMode => Property<FusionPivotViewHierarchyGridPrintMode>(optional: true);

        /// <summary>Defines the current action.</summary>
        public Property<FusionPivotViewAction> RequestType => Property<FusionPivotViewAction>(optional: true);

        /// <summary>Defines the type of event.</summary>
        public Property<string> Type => Property<string>(optional: true);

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

        /// <summary>Defines the currently selected/deselected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);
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

        /// <summary>Defines isForeignKey option value.</summary>
        public Property<bool> IsForeignKey => Property<bool>(optional: true);

        /// <summary>Defines the primaryKey.</summary>
        public Property<IReadOnlyList<string>> PrimaryKey => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the current row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the row data object.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Defines the cell object.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Defines the Column Object.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Defines the column object.</summary>
        public ReadOnly<Column?> ColumnObjectSource => ReadOnly<Column?>(name: "columnObject", optional: true);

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
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Defines the column name.</summary>
        public Property<string> ColumnName => Property<string>(optional: true);

        /// <summary>Defines the column object.</summary>
        public Column ColumnObject => LiveObject<Column>(optional: true);

        /// <summary>Defines isForeignKey option value.</summary>
        public Property<bool> IsForeignKey => Property<bool>(optional: true);

        /// <summary>Defines the previous value of the cell.</summary>
        public Property<string> PreviousValue => Property<string>(optional: true);

        /// <summary>Defines the row data object.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Defines the cell object.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Defines the Column Object.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Defines the column object.</summary>
        public ReadOnly<Column?> ColumnObjectSource => ReadOnly<Column?>(name: "columnObject", optional: true);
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

        /// <summary>Defines the currently selected/deselected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the previously selected cell element.</summary>
        public ElementObject PreviousRowCell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected cell index.</summary>
        public Property<int> PreviousRowCellIndex => Property<int>(optional: true);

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

        /// <summary>Defines the currently selected/deselected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines whether the CTRL key is pressed or not.</summary>
        public Property<bool> IsCtrlPressed => Property<bool>(optional: true);

        /// <summary>Defines whether the SHIFT key is pressed or not.</summary>
        public Property<bool> IsShiftPressed => Property<bool>(optional: true);

        /// <summary>Defines the previously selected cell element.</summary>
        public ElementObject PreviousRowCell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected cell index.</summary>
        public Property<int> PreviousRowCellIndex => Property<int>(optional: true);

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

        /// <summary>Defines the target element for selection.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class Grid.</summary>
    [Mirrors("@syncfusion/ej2-grids", "GridModel")]
    public sealed class GridModel : JsObject
    {
        /// <summary>One of the adaptiveUIMode enumeration that specifies the Adaptive Mode.</summary>
        public Property<FusionPivotViewAdaptiveMode> AdaptiveUIMode => Property<FusionPivotViewAdaptiveMode>(optional: true);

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

        /// <summary>Defines Grid options to render child Grid.</summary>
        public GridModel ChildGrid => LiveObject<GridModel>(optional: true);

        /// <summary>Defines the mode of clip.</summary>
        public Property<FusionPivotViewClipMode> ClipMode => Property<FusionPivotViewClipMode>(optional: true);

        /// <summary>Configures the column chooser in the Grid.</summary>
        public ColumnChooserSettingsModel ColumnChooserSettings => LiveObject<ColumnChooserSettingsModel>(optional: true);

        /// <summary>columnMenuItems defines both built-in and custom column menu items.</summary>
        public Property<IReadOnlyList<FusionPivotViewColumnMenuItems>?> ColumnMenuItems => Property<IReadOnlyList<FusionPivotViewColumnMenuItems>?>(optional: true);

        /// <summary>columnMenuItems defines both built-in and custom column menu items.</summary>
        public WriteOnly<IReadOnlyList<FusionPivotViewColumnMenuItemModel>?> ColumnMenuItemsObjects => WriteOnly<IReadOnlyList<FusionPivotViewColumnMenuItemModel>?>(name: "columnMenuItems", optional: true);

        /// <summary>columnQueryModeprovides options to retrive data from the datasource.Their types are All: It Retrives whole datasource.</summary>
        public Property<FusionPivotViewColumnQueryModeType> ColumnQueryMode => Property<FusionPivotViewColumnQueryModeType>(optional: true);

        /// <summary>contextMenuItems defines both built-in and custom context menu items.</summary>
        public Property<IReadOnlyList<FusionPivotViewGridContextMenuItems>?> ContextMenuItems => Property<IReadOnlyList<FusionPivotViewGridContextMenuItems>?>(optional: true);

        /// <summary>contextMenuItems defines both built-in and custom context menu items.</summary>
        public WriteOnly<IReadOnlyList<FusionPivotViewContextMenuItemModel>?> ContextMenuItemsObjects => WriteOnly<IReadOnlyList<FusionPivotViewContextMenuItemModel>?>(name: "contextMenuItems", optional: true);

        /// <summary>Defines the own class for the grid element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Gets or sets the current action details.</summary>
        public ActionArgs CurrentAction => LiveObject<ActionArgs>(optional: true);

        /// <summary>It is used to render grid table rows.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>It is used to render grid table rows.</summary>
        public WriteOnly<FusionPivotViewDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionPivotViewDataResult<TRow>>(name: "dataSource", optional: true);

        /// <summary>The detail template allows you to show or hide additional information about a particular row.</summary>
        public WriteOnly<string> DetailTemplate => WriteOnly<string>(optional: true);

        /// <summary>Configures the edit settings.</summary>
        public EditSettingsModel EditSettings => LiveObject<EditSettingsModel>(optional: true);

        /// <summary>Defines the version for Grid persistence.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>(optional: true);

        /// <summary>The empty record template that renders customized element or text or image instead of displaying the empty record message in the grid.</summary>
        public WriteOnly<string> EmptyRecordTemplate => WriteOnly<string>(optional: true);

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

        /// <summary>Defines the id of the grids that needs to be exported.</summary>
        public Property<IReadOnlyList<string>?> ExportGrids => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Configures the filter settings of the Grid.</summary>
        public FilterSettingsModel FilterSettings => LiveObject<FilterSettingsModel>(optional: true);

        /// <summary>Gets or sets the number of frozen columns.</summary>
        public Property<double> FrozenColumns => Property<double>(optional: true);

        /// <summary>Gets or sets the number of frozen rows.</summary>
        public Property<double> FrozenRows => Property<double>(optional: true);

        /// <summary>Defines the mode of grid lines.</summary>
        public Property<FusionPivotViewGridLine> GridLines => Property<FusionPivotViewGridLine>(optional: true);

        /// <summary>Configures the group settings.</summary>
        public GroupSettingsModelObject GroupSettings => LiveObject<GroupSettingsModelObject>(optional: true);

        /// <summary>Defines the scrollable height of the grid content.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Defines the scrollable height of the grid content.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Defines the hierarchy grid print modes.</summary>
        public Property<FusionPivotViewHierarchyGridPrintMode> HierarchyPrintMode => Property<FusionPivotViewHierarchyGridPrintMode>(optional: true);

        /// <summary>Configures the infinite scroll settings.</summary>
        public InfiniteScrollSettingsModel InfiniteScrollSettings => LiveObject<InfiniteScrollSettingsModel>(optional: true);

        /// <summary>Configures the Loading Indicator of the Grid.</summary>
        public LoadingIndicatorModel LoadingIndicator => LiveObject<LoadingIndicatorModel>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Configures the pager in the Grid.</summary>
        public PageSettingsModelObject PageSettings => LiveObject<PageSettingsModelObject>(optional: true);

        /// <summary>It used to render pager template.</summary>
        public WriteOnly<string> PagerTemplate => WriteOnly<string>(optional: true);

        /// <summary>Gets the parent Grid details.</summary>
        public ParentDetails ParentDetails => LiveObject<ParentDetails>(optional: true);

        /// <summary>Defines the print modes.</summary>
        public Property<FusionPivotViewExcelExportPropertiesExportType> PrintMode => Property<FusionPivotViewExcelExportPropertiesExportType>(optional: true);

        /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/api/data/query) that will be executed along with data processing.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Defines the relationship between parent and child datasource.</summary>
        public Property<string> QueryString => Property<string>(optional: true);

        /// <summary>Defines the resizing behavior of the Grid.</summary>
        public ResizeSettingsModel ResizeSettings => LiveObject<ResizeSettingsModel>(optional: true);

        /// <summary>Configures the row drop settings.</summary>
        public RowDropSettingsModel RowDropSettings => LiveObject<RowDropSettingsModel>(optional: true);

        /// <summary>Defines the height of Grid rows.</summary>
        public Property<double?> RowHeight => Property<double?>(optional: true);

        /// <summary>Defines the grid row elements rendering direction.</summary>
        public Property<FusionPivotViewRowRenderingDirection> RowRenderingMode => Property<FusionPivotViewRowRenderingDirection>(optional: true);

        /// <summary>The row template that renders customized rows from the given template.</summary>
        public WriteOnly<string> RowTemplate => WriteOnly<string>(optional: true);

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

        /// <summary>It used to render toolbar template.</summary>
        public WriteOnly<string> ToolbarTemplate => WriteOnly<string>(optional: true);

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
        /// <summary>Defines the search query.</summary>
        public LiveObjects<PredicateModel> Search => LiveObjects<PredicateModel>(optional: true);

        /// <summary>Defines the filter query.</summary>
        public LiveObjects<PredicateModel> Where => LiveObjects<PredicateModel>(optional: true);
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

        /// <summary>Defines the selected/deselected column.</summary>
        public ElementObject HeaderCell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public LiveObjects<ElementObject> HeaderCellElements => LiveObjects<ElementObject>(name: "headerCell", optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the target element for column deselect.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public ReadOnly<ElementObject?> HeaderCellSource => ReadOnly<ElementObject?>(name: "headerCell", optional: true);

        /// <summary>Defines the target element for column deselect.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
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

        /// <summary>Defines the column object that is dragged.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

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
        public Column Column => LiveObject<Column>(optional: true);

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
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionPivotViewMenuOpenType> ShowSubMenuOn => Property<FusionPivotViewMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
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

        /// <summary>Defines the selected/deselected column.</summary>
        public ElementObject HeaderCell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public LiveObjects<ElementObject> HeaderCellElements => LiveObjects<ElementObject>(name: "headerCell", optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the previously selected column index.</summary>
        public Property<int> PreviousColumnIndex => Property<int>(optional: true);

        /// <summary>Defines the target element for column selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public ReadOnly<ElementObject?> HeaderCellSource => ReadOnly<ElementObject?>(name: "headerCell", optional: true);

        /// <summary>Defines the target element for column selection.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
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

        /// <summary>Defines the selected/deselected column.</summary>
        public ElementObject HeaderCell => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public LiveObjects<ElementObject> HeaderCellElements => LiveObjects<ElementObject>(name: "headerCell", optional: true);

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

        /// <summary>Defines the selected/deselected column.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Defines the selected/deselected column.</summary>
        public ReadOnly<ElementObject?> HeaderCellSource => ReadOnly<ElementObject?>(name: "headerCell", optional: true);

        /// <summary>Defines the target element for column selection.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CommandClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CommandClickEventArgs")]
    public sealed class CommandClickEventArgs : JsObject
    {
        /// <summary>cancel the CRUD action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current command column .</summary>
        public CommandModel CommandColumn => LiveObject<CommandModel>(optional: true);

        /// <summary>returns particular row data.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the current target element.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the current target element.</summary>
        public ReadOnly<HTMLElement?> TargetSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as ContextMenuClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ContextMenuClickEventArgs")]
    public sealed class ContextMenuClickEventArgs : JsObject
    {
        /// <summary>Defines the selected chart type from the context menu.</summary>
        public Property<FusionPivotViewChartType> ChartType => Property<FusionPivotViewChartType>(optional: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public Column Column => LiveObject<Column>(optional: true);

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

        /// <summary>Mirrors EJ2's rowInfo.</summary>
        public RowInfo RowInfo => LiveObject<RowInfo>(optional: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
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
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's rowInfo.</summary>
        public RowInfo RowInfo => LiveObject<RowInfo>(optional: true);

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionPivotViewMenuOpenType> ShowSubMenuOn => Property<FusionPivotViewMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's column.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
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

        /// <summary>Mirrors EJ2's row.</summary>
        public ReadOnly<HTMLTableRowElement> RowSource => ReadOnly<HTMLTableRowElement>(name: "row");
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
        public Property<FusionPivotViewAction> RequestType => Property<FusionPivotViewAction>(optional: true);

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
        public Property<IReadOnlyList<string>> KeyList => Property<IReadOnlyList<string>>(name: "key", optional: true);

        /// <summary>Defines the query.</summary>
        public Query Query => LiveObject<Query>(optional: true);

        /// <summary>Defines the current action type.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Defines the state of the performed action.</summary>
        public DataStateChangeEventArgs State => LiveObject<DataStateChangeEventArgs>(optional: true);
    }

    /// <summary>Custom data service event types.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DataStateChangeEventArgs")]
    public sealed class DataStateChangeEventArgs : JsObject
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

    /// <summary>What EJ2 passes or holds as DetailExpandCollapseArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailExpandCollapseArgs")]
    public sealed class DetailExpandCollapseArgs : JsObject
    {
        /// <summary>Cancel the expand/collapse action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the child grid of the current row.</summary>
        public GridModel ChildGrid => LiveObject<GridModel>(optional: true);

        /// <summary>Defines the detail row element.</summary>
        public ElementObject DetailRow => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the parent row element.</summary>
        public ElementObject ParentRow => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the parent row data.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the detail row element.</summary>
        public ReadOnly<ElementObject?> DetailRowSource => ReadOnly<ElementObject?>(name: "detailRow", optional: true);

        /// <summary>Defines the parent row element.</summary>
        public ReadOnly<ElementObject?> ParentRowSource => ReadOnly<ElementObject?>(name: "parentRow", optional: true);
    }

    /// <summary>What EJ2 passes or holds as DetailDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailDataBoundEventArgs")]
    public sealed class DetailDataBoundEventArgs : JsObject
    {
        /// <summary>Defines the selected row data.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the details row element.</summary>
        public ElementObject DetailElement => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the details row element.</summary>
        public ReadOnly<ElementObject?> DetailElementSource => ReadOnly<ElementObject?>(name: "detailElement", optional: true);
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
        public MethodResult<TRow?> GetBatchChanges<TRow>() => Method<TRow?>();

        /// <summary>Gets the current value of the edited component.</summary>
        public MethodResult<TRow?> GetCurrentEditCellData<TRow>() => Method<TRow?>();

        /// <summary>Mirrors EJ2's isLastRow.</summary>
        public Property<bool> IsLastRow => Property<bool>(optional: true);

        /// <summary>Saves the cell that is currently edited.</summary>
        public void SaveCell() => Method();

        /// <summary>Edits any bound record in the Grid by TR element.</summary>
        public void StartEdit(TypedSource<HTMLTableRowElement?> tr) => Method([(Arg<HTMLTableRowElement?>)tr]);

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
        public Property<FusionPivotViewEditMode> Mode => Property<FusionPivotViewEditMode>(optional: true);

        /// <summary>Defines the position of adding a new row.</summary>
        public Property<FusionPivotViewGrandTotalsPosition> NewRowPosition => Property<FusionPivotViewGrandTotalsPosition>(optional: true);

        /// <summary>If showAddNewRow is set to true, it indicates whether to display the add new form by default in the grid.</summary>
        public Property<bool> ShowAddNewRow => Property<bool>(optional: true);

        /// <summary>if showConfirmDialog is set to false, confirm dialog does not show when batch changes are saved or discarded.</summary>
        public Property<bool> ShowConfirmDialog => Property<bool>(optional: true);

        /// <summary>If showDeleteConfirmDialog is set to true, confirm dialog will show delete action.</summary>
        public Property<bool> ShowDeleteConfirmDialog => Property<bool>(optional: true);

        /// <summary>Defines the custom edit elements for the dialog template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as AggregateQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "AggregateQueryCellInfoEventArgs")]
    public sealed class AggregateQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the data of the current cell.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the type of the cell.</summary>
        public Property<FusionPivotViewAggregateTemplateType> Type => Property<FusionPivotViewAggregateTemplateType>(optional: true);

        /// <summary>Defines the cell value.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExcelExportCompleteArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelExportCompleteArgs")]
    public sealed class ExcelExportCompleteArgs : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ExcelHeaderQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelHeaderQueryCellInfoEventArgs")]
    public sealed class ExcelHeaderQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the hyperlink.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the image details.</summary>
        public Image Image => LiveObject<Image>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public ExcelStyle Style => LiveObject<ExcelStyle>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExcelQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelQueryCellInfoEventArgs")]
    public sealed class ExcelQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the number of columns to be spanned.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Defines the column of the current cell.</summary>
        public Column Column => LiveObject<Column>();

        /// <summary>Defines the row data associated with this cell.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the hyperlink.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the image details.</summary>
        public Image Image => LiveObject<Image>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public ExcelStyle Style => LiveObject<ExcelStyle>(optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<DateTime> ValueDate => WriteOnly<DateTime>(name: "value", optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value", optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Defines the value of the current cell.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);

        /// <summary>Defines the column of the current cell.</summary>
        public ReadOnly<Column> ColumnSource => ReadOnly<Column>(name: "column");
    }

    /// <summary>What EJ2 passes or holds as ExportDetailDataBoundEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailDataBoundEventArgs")]
    public sealed class ExportDetailDataBoundEventArgs : JsObject
    {
        /// <summary>Defines the PDF grid current cell.</summary>
        public PdfGridCell Cell => LiveObject<PdfGridCell>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExportDetailTemplateEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportDetailTemplateEventArgs")]
    public sealed class ExportDetailTemplateEventArgs : JsObject
    {
        /// <summary>Defines the action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Define the detail template values.</summary>
        public DetailTemplateProperties Value => LiveObject<DetailTemplateProperties>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExportGroupCaptionEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExportGroupCaptionEventArgs")]
    public sealed class ExportGroupCaptionEventArgs : JsObject
    {
        /// <summary>Defines the group caption text.</summary>
        public Property<string> CaptionText => Property<string>(optional: true);

        /// <summary>Defines the grouped data items.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the style of the grouped cell.</summary>
        public PdfStyleObject Style => LiveObject<PdfStyleObject>(optional: true);

        /// <summary>Defines the export type.</summary>
        public Property<string> Type => Property<string>(optional: true);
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
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase, Arg<bool> ignoreAccent) => Method([fieldName, filterOperator, filterValue, predicate, matchCase, ignoreAccent]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate, Arg<bool> matchCase) => Method([fieldName, filterOperator, filterValue, predicate, matchCase]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue, Arg<string> predicate) => Method([fieldName, filterOperator, filterValue, predicate]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<DateTime> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<DateTime>> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<bool>> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<bool> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<double> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<double>> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<string> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Filters the Grid row by fieldName, filterOperator, and filterValue.</summary>
        public void FilterByColumn(Arg<Field> fieldName, Arg<string> filterOperator, Arg<IReadOnlyList<string>> filterValue) => Method([fieldName, filterOperator, filterValue]);

        /// <summary>Mirrors EJ2's filterObjIndex.</summary>
        public Property<int> FilterObjIndex => Property<int>();

        /// <summary>Mirrors EJ2's prevFilterObject.</summary>
        public PredicateModel PrevFilterObject => LiveObject<PredicateModel>();

        /// <summary>Renders checkbox items in Menu filter dialog.</summary>
        public HTMLElement RenderCheckboxOnFilterMenu() => ReturnedObject<HTMLElement>();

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
        public Property<FusionPivotViewIndicatorType> LoadingIndicator => Property<FusionPivotViewIndicatorType>(optional: true);

        /// <summary>Defines the filter bar modes.</summary>
        public Property<FusionPivotViewFilterBarMode> Mode => Property<FusionPivotViewFilterBarMode>(optional: true);

        /// <summary>The operators is used to override the default operators in filter menu.</summary>
        public ICustomOptr Operators => LiveObject<ICustomOptr>(optional: true, nullable: true);

        /// <summary>If 'showFilterBarOperator' is set to true, then it renders the dropdownlist component to select the operator in filterbar input.</summary>
        public Property<bool> ShowFilterBarOperator => Property<bool>(optional: true);

        /// <summary>Shows or hides the filtered status message on the pager.</summary>
        public Property<bool> ShowFilterBarStatus => Property<bool>(optional: true);

        /// <summary>Defines options for filtering type.</summary>
        public Property<FusionPivotViewFilterSettingsFilterType> Type => Property<FusionPivotViewFilterSettingsFilterType>(optional: true);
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

        /// <summary>Defines the aggregate type of a particular column.</summary>
        public Property<IReadOnlyList<FusionPivotViewType>?> TypeList => Property<IReadOnlyList<FusionPivotViewType>?>(name: "type", optional: true);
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
    public sealed class GroupSettingsModelObject : JsObject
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

        /// <summary>Defines the cell element.</summary>
        public ReadOnly<ElementObject?> NodeSource => ReadOnly<ElementObject?>(name: "node", optional: true);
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

    /// <summary>What EJ2 passes or holds as KeyboardEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "KeyboardEventArgs")]
    public sealed class KeyboardEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>Mirrors EJ2's action.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>The KeyboardEvent.altKey read-only property is a boolean value that indicates if the alt key (Option or ⌥ on macOS) was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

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

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public ReadOnly<EventTarget?> CurrentTargetSource => ReadOnly<EventTarget?>(name: "currentTarget");

        /// <summary>The read-only target property of the Event interface is a reference to the object onto which the event was dispatched.</summary>
        public ReadOnly<EventTarget?> TargetSource => ReadOnly<EventTarget?>(name: "target");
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

        /// <summary>Defines the caption row element.</summary>
        public ReadOnly<HTMLTableRowElement?> CaptionRowElementSource => ReadOnly<HTMLTableRowElement?>(name: "captionRowElement", optional: true);
    }

    /// <summary>Interface for a class LoadingIndicator.</summary>
    [Mirrors("@syncfusion/ej2-grids", "LoadingIndicatorModel")]
    public sealed class LoadingIndicatorModel : JsObject
    {
        /// <summary>Defines the loading indicator.</summary>
        public Property<FusionPivotViewIndicatorType> IndicatorType => Property<FusionPivotViewIndicatorType>(optional: true);
    }

    /// <summary>Interface for a class PageSettings.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PageSettingsModel")]
    public sealed class PageSettingsModelObject : JsObject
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

    /// <summary>What EJ2 passes or holds as ParentDetails.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ParentDetails")]
    public sealed class ParentDetails : JsObject
    {
        /// <summary>Mirrors EJ2's parentID.</summary>
        public Property<string> ParentID => Property<string>(optional: true);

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
    }

    /// <summary>What EJ2 passes or holds as PdfHeaderQueryCellInfoEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeaderQueryCellInfoEventArgs")]
    public sealed class PdfHeaderQueryCellInfoEventArgs : JsObject
    {
        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public PdfStyleObject Style => LiveObject<PdfStyleObject>(optional: true);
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

        /// <summary>Defines the data of the cell.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the style of the current cell.</summary>
        public PdfStyleObject Style => LiveObject<PdfStyleObject>(optional: true);

        /// <summary>Defines the column of the current cell.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);
    }

    /// <summary>The Print module is used to handle print action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Print")]
    public sealed class Print : JsObject
    {
        /// <summary>By default, prints all the Grid pages and hides the pager.</summary>
        public void PrintValue() => Method(name: "print");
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

        /// <summary>Defines the row data associated with this cell.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the current action.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Defines the no.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Defines the cell element.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Defines the column object associated with this cell.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);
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

        /// <summary>Specifies mouse or touch event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the current row data.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the target element.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the cell element.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Defines the column object.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Specifies mouse or touch event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Defines the row element.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);

        /// <summary>Defines the target element.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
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

        /// <summary>Specifies mouse or touch event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the row element.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the current row data.</summary>
        public Property<TRow> RowData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Defines the row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the target element.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the cell element.</summary>
        public ReadOnly<ElementObject?> CellSource => ReadOnly<ElementObject?>(name: "cell", optional: true);

        /// <summary>Defines the column object.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);

        /// <summary>Specifies mouse or touch event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Defines the row element.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);

        /// <summary>Defines the target element.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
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
        public Property<FusionPivotViewResizeMode> Mode => Property<FusionPivotViewResizeMode>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ResizeArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ResizeArgs")]
    public sealed class ResizeArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the resizing column details.</summary>
        public Column Column => LiveObject<Column>(optional: true);

        /// <summary>Defines the resizing column details.</summary>
        public ReadOnly<Column?> ColumnSource => ReadOnly<Column?>(name: "column", optional: true);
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
        public Property<double> RowHeight => Property<double>(optional: true);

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
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);

        /// <summary>Defines the target element for row deselect.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RowDeselectingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-grids", "RowDeselectingEventArgs")]
    public sealed class RowDeselectingEventArgs : JsObject
    {
        /// <summary>Defines the cancel option value.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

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
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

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

        /// <summary>Defines the selected row data.</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Defines the target element from index.</summary>
        public Property<int> DropIndex => Property<int>(optional: true);

        /// <summary>Defines the drag element from index.</summary>
        public Property<int> FromIndex => Property<int>(optional: true);

        /// <summary>Defines the selected row's element.</summary>
        public LiveObjects<ElementObject> Rows => LiveObjects<ElementObject>(optional: true);

        /// <summary>Defines the target element from which drag starts.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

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

        /// <summary>Defines whether header checkbox is clicked or not.</summary>
        public Property<bool> IsHeaderCheckboxClicked => Property<bool>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the previously selected row.</summary>
        public ElementObject PreviousRow => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected row index.</summary>
        public Property<int> PreviousRowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public LiveObjects<ElementObject> RowElements => LiveObjects<ElementObject>(name: "row", optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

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

        /// <summary>Defines the selected/deselected row.</summary>
        public ElementObject Row => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public LiveObjects<ElementObject> RowElements => LiveObjects<ElementObject>(name: "row", optional: true);

        /// <summary>Defines the selected/deselected row index.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Defines the selected/deselected row indexes.</summary>
        public Property<IReadOnlyList<int>> RowIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Defines the previously selected row.</summary>
        public ReadOnly<ElementObject?> PreviousRowSource => ReadOnly<ElementObject?>(name: "previousRow", optional: true);

        /// <summary>Defines the selected/deselected row.</summary>
        public ReadOnly<ElementObject?> RowSource => ReadOnly<ElementObject?>(name: "row", optional: true);

        /// <summary>Defines the target element for selection.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>The Scroll module is used to handle scrolling behaviour.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Scroll")]
    public sealed class Scroll : JsObject
    {
        /// <summary>Refresh makes the Grid adoptable with the height of parent container.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's updateFrozenShadow.</summary>
        public void UpdateFrozenShadow(TypedSource<HTMLElement?> content) => Method([(Arg<HTMLElement?>)content]);

        /// <summary>Mirrors EJ2's updateFrozenShadow.</summary>
        public void UpdateFrozenShadow() => Method();
    }

    /// <summary>The Search module is used to handle search action.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Search")]
    public sealed class Search : JsObject
    {
        /// <summary>Searches Grid records by given key.</summary>
        public void SearchValue(Arg<string> searchString) => Method([searchString], name: "search");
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
        public void SelectCell(Arg<FusionPivotViewIndex> cellIndex, Arg<bool> isToggle) => Method([cellIndex, isToggle]);

        /// <summary>Selects a cell by the given index.</summary>
        public void SelectCell(Arg<FusionPivotViewIndex> cellIndex) => Method([cellIndex]);

        /// <summary>Selects a collection of cells by row and column indexes.</summary>
        public void SelectCells(Arg<IReadOnlyList<FusionPivotViewSelectedCell>> rowCellIndexes) => Method([rowCellIndexes]);

        /// <summary>Selects a range of cells from start and end indexes.</summary>
        public void SelectCellsByRange(Arg<FusionPivotViewIndex> startIndex, Arg<FusionPivotViewIndex> endIndex) => Method([startIndex, endIndex]);

        /// <summary>Selects a range of cells from start and end indexes.</summary>
        public void SelectCellsByRange(Arg<FusionPivotViewIndex> startIndex) => Method([startIndex]);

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
        public Property<FusionPivotViewCellSelectionMode> CellSelectionMode => Property<FusionPivotViewCellSelectionMode>(optional: true);

        /// <summary>Defines options for checkbox selection Mode.</summary>
        public Property<FusionPivotViewCheckboxSelectionType> CheckboxMode => Property<FusionPivotViewCheckboxSelectionType>(optional: true);

        /// <summary>If 'checkboxOnly' set to true, then the Grid selection is allowed only through checkbox.</summary>
        public Property<bool> CheckboxOnly => Property<bool>(optional: true);

        /// <summary>If 'enableSimpleMultiRowSelection' set to true, then the user can able to perform multiple row selection with single clicks.</summary>
        public Property<bool> EnableSimpleMultiRowSelection => Property<bool>(optional: true);

        /// <summary>If 'enableToggle' set to true, then the user can able to perform toggle for the selected row.</summary>
        public Property<bool> EnableToggle => Property<bool>(optional: true);

        /// <summary>Grid supports row, cell, and both (row and cell) selection mode.</summary>
        public Property<FusionPivotViewSelectionMode> Mode => Property<FusionPivotViewSelectionMode>(optional: true);

        /// <summary>If 'persistSelection' set to true, then the Grid selection is persisted on all operations.</summary>
        public Property<bool> PersistSelection => Property<bool>(optional: true);

        /// <summary>Defines options for selection type.</summary>
        public Property<FusionPivotViewSelectionType> Type => Property<FusionPivotViewSelectionType>(optional: true);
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
        public void SortColumn(Arg<Field> columnName, Arg<FusionPivotViewSortDirection> direction, Arg<bool> isMultiSort) => Method([columnName, direction, isMultiSort]);

        /// <summary>Sorts a column with the given options.</summary>
        public void SortColumn(Arg<Field> columnName, Arg<FusionPivotViewSortDirection> direction) => Method([columnName, direction]);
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
        public Property<FusionPivotViewWrapMode> WrapMode => Property<FusionPivotViewWrapMode>(optional: true);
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

    /// <summary>What EJ2 passes or holds as PivotView.CellClickEventArgs.data.indexObject.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.CellClickEventArgs.data.indexObject")]
    public sealed class CellClickEventArgsDataIndexObject : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PivotView.CellClickEventArgs.data.valueSort.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.CellClickEventArgs.data.valueSort")]
    public sealed class CellClickEventArgsDataValueSort : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PivotView.cellTemplate.cellInfo.indexObject.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.cellTemplate.cellInfo.indexObject")]
    public sealed class CellTemplateArgsCellInfoIndexObject : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PivotView.cellTemplate.cellInfo.valueSort.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.cellTemplate.cellInfo.valueSort")]
    public sealed class CellTemplateArgsCellInfoValueSort : JsObject
    {
    }

    /// <summary>Interface for a class SeriesAccessibility.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesAccessibilityModel")]
    public sealed class SeriesAccessibilityModel : JsObject
    {
        /// <summary>Specifies the accessibility description of the chart element.</summary>
        public Property<string?> AccessibilityDescription => Property<string?>(optional: true);

        /// <summary>Accessibility description format for the chart element.</summary>
        public Property<string?> AccessibilityDescriptionFormat => Property<string?>(optional: true);

        /// <summary>Defines the accessibility role of the UI element, which helps screen readers understand the purpose of the element.</summary>
        public Property<string?> AccessibilityRole => Property<string?>(optional: true);

        /// <summary>Determines whether the chart elements can receive focus.</summary>
        public Property<bool> Focusable => Property<bool>(optional: true);

        /// <summary>Specifies the tab index for the chart elements.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AnimationModel")]
    public sealed class AnimationModel : JsObject
    {
        /// <summary>The option to delay the animation of the series, specified in milliseconds.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>The duration of the animation in milliseconds.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>If set to true, the series will be animated on initial loading.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Connector.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ConnectorModel")]
    public sealed class ConnectorModel : JsObject
    {
        /// <summary>Specifies the color of the connector line, accepting values in hex or rgba as valid CSS color strings.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the dash pattern of the connector line.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Specifies the length of the connector line in pixels.</summary>
        public Property<string?> Length => Property<string?>(optional: true);

        /// <summary>Specifies the type of connector line.</summary>
        public Property<FusionPivotViewConnectorType> Type => Property<FusionPivotViewConnectorType>(optional: true);

        /// <summary>Specifies the width of the connector line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class CornerRadius.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CornerRadiusModel")]
    public sealed class CornerRadiusModel : JsObject
    {
        /// <summary>Specifies the bottom-left corner radius value.</summary>
        public Property<double> BottomLeft => Property<double>(optional: true);

        /// <summary>Specifies the bottom-right corner radius value.</summary>
        public Property<double> BottomRight => Property<double>(optional: true);

        /// <summary>Specifies the top-left corner radius value.</summary>
        public Property<double> TopLeft => Property<double>(optional: true);

        /// <summary>Specifies the top-right corner radius value.</summary>
        public Property<double> TopRight => Property<double>(optional: true);
    }

    /// <summary>Interface for a class DragSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DragSettingsModel")]
    public sealed class DragSettingsModel : JsObject
    {
        /// <summary>If set to true, dragging of the points is enabled.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Sets the color of the point while it is being edited.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets the maximum y-coordinate value that a point can be dragged to.</summary>
        public Property<double?> MaxY => Property<double?>(optional: true);

        /// <summary>Sets the minimum y-coordinate value that a point can be dragged to.</summary>
        public Property<double?> MinY => Property<double?>(optional: true);
    }

    /// <summary>Interface for a class EmptyPointSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "EmptyPointSettingsModel")]
    public sealed class EmptyPointSettingsModel : JsObject
    {
        /// <summary>Options to customize the border for empty points in the series, including color and width.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Customizes the fill color for empty points in the series.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Defines the mode for handling empty or missing data points in the series.</summary>
        public Property<FusionPivotViewEmptyPointMode> Mode => Property<FusionPivotViewEmptyPointMode>(optional: true);
    }

    /// <summary>Interface for a class ErrorBarSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ErrorBarSettingsModel")]
    public sealed class ErrorBarSettingsModel : JsObject
    {
        /// <summary>The color of the error bar's stroke, which accepts values in hex, rgba, or as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the direction of the error bar.</summary>
        public Property<FusionPivotViewErrorBarDirection> Direction => Property<FusionPivotViewErrorBarDirection>(optional: true);

        /// <summary>The errorBarCap property allows customization of the appearance and behavior of the caps at the ends of error bars in a chart series.</summary>
        public ErrorBarCapSettingsModel ErrorBarCap => LiveObject<ErrorBarCapSettingsModel>(optional: true);

        /// <summary>Defines the color for the error bar, which is mapped to the data source mapping name.</summary>
        public Property<string> ErrorBarColorMapping => Property<string>(optional: true);

        /// <summary>The horizontal error of the point can also be mapped from the data source.</summary>
        public WriteOnly<double> HorizontalErrorNumber => WriteOnly<double>(name: "horizontalError", optional: true);

        /// <summary>The horizontal error of the point can also be mapped from the data source.</summary>
        public WriteOnly<string> HorizontalError => WriteOnly<string>(optional: true);

        /// <summary>The horizontal negative error of the point can be mapped from the data source as well.</summary>
        public WriteOnly<double> HorizontalNegativeErrorNumber => WriteOnly<double>(name: "horizontalNegativeError", optional: true);

        /// <summary>The horizontal negative error of the point can be mapped from the data source as well.</summary>
        public WriteOnly<string> HorizontalNegativeError => WriteOnly<string>(optional: true);

        /// <summary>The horizontal positive error of the point can be mapped from the data source as well.</summary>
        public WriteOnly<double> HorizontalPositiveErrorNumber => WriteOnly<double>(name: "horizontalPositiveError", optional: true);

        /// <summary>The horizontal positive error of the point can be mapped from the data source as well.</summary>
        public WriteOnly<string> HorizontalPositiveError => WriteOnly<string>(optional: true);

        /// <summary>Specifies the mode for the error bar.</summary>
        public Property<FusionPivotViewErrorBarMode> Mode => Property<FusionPivotViewErrorBarMode>(optional: true);

        /// <summary>Specifies the type of error bar.</summary>
        public Property<FusionPivotViewErrorBarType> Type => Property<FusionPivotViewErrorBarType>(optional: true);

        /// <summary>The vertical error for the point can also be mapped from the data source.</summary>
        public WriteOnly<double> VerticalErrorNumber => WriteOnly<double>(name: "verticalError", optional: true);

        /// <summary>The vertical error for the point can also be mapped from the data source.</summary>
        public WriteOnly<string> VerticalError => WriteOnly<string>(optional: true);

        /// <summary>The vertical negative error of the point can be mapped from the data source as well.</summary>
        public WriteOnly<double> VerticalNegativeErrorNumber => WriteOnly<double>(name: "verticalNegativeError", optional: true);

        /// <summary>The vertical negative error of the point can be mapped from the data source as well.</summary>
        public WriteOnly<string> VerticalNegativeError => WriteOnly<string>(optional: true);

        /// <summary>The vertical positive error of the point can be mapped from the data source as well.</summary>
        public WriteOnly<double> VerticalPositiveErrorNumber => WriteOnly<double>(name: "verticalPositiveError", optional: true);

        /// <summary>The vertical positive error of the point can be mapped from the data source as well.</summary>
        public WriteOnly<string> VerticalPositiveError => WriteOnly<string>(optional: true);

        /// <summary>If set to true, the error bar for the data will be rendered.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>The width property determines the thickness of the error bars rendered in the chart series.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SeriesLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesLabelSettingsModel")]
    public sealed class SeriesLabelSettingsModel : JsObject
    {
        /// <summary>Specifies the background color of the inline series label.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Specifies the border properties for the inline label.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the font properties for the series name label.</summary>
        public FontModel Font => LiveObject<FontModel>(optional: true);

        /// <summary>Sets the opacity of the series label.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Determines whether to show the label text even when it overlaps with other labels.</summary>
        public Property<bool> ShowOverlapText => Property<bool>(optional: true);

        /// <summary>Defines the custom text to display as the series label.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Enables or disables the rendering of series names as inline labels.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class LastValueLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LastValueLabelSettingsModel")]
    public sealed class LastValueLabelSettingsModel : JsObject
    {
        /// <summary>The background color for the label.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>The border properties for the label.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>The dash array of the grid lines behind the labels.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Enables or disables the display of the last value labels.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>The font proerties of the last value labels.</summary>
        public FontModel Font => LiveObject<FontModel>(optional: true);

        /// <summary>The line color for grid lines behind the labels.</summary>
        public Property<string> LineColor => Property<string>(optional: true);

        /// <summary>The width of the grid lines behind the labels.</summary>
        public Property<double> LineWidth => Property<double>(optional: true);

        /// <summary>Specifies the X-axis rounded corner radius for the last value label.</summary>
        public Property<double> Rx => Property<double>(optional: true);

        /// <summary>Specifies the Y-axis rounded corner radius for the last value label.</summary>
        public Property<double> Ry => Property<double>(optional: true);
    }

    /// <summary>Interface for a class LinearGradient.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LinearGradientModel")]
    public sealed class LinearGradientModel : JsObject
    {
        /// <summary>The collection of color stops in the gradient.</summary>
        public LiveObjects<GradientColorStopModel> GradientColorStop => LiveObjects<GradientColorStopModel>(optional: true);

        /// <summary>The x-coordinate of the gradient start point.</summary>
        public Property<double> X1 => Property<double>(optional: true);

        /// <summary>The x-coordinate of the gradient end point.</summary>
        public Property<double> X2 => Property<double>(optional: true);

        /// <summary>The y-coordinate of the gradient start point.</summary>
        public Property<double> Y1 => Property<double>(optional: true);

        /// <summary>The y-coordinate of the gradient end point.</summary>
        public Property<double> Y2 => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MarkerSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MarkerSettingsModel")]
    public sealed class MarkerSettingsModel : JsObject
    {
        /// <summary>The trackball is enabled by default when the mouse moves but disabling it can be achieved by setting the marker's allowHighlight property to 'false'.</summary>
        public Property<bool> AllowHighlight => Property<bool>(optional: true);

        /// <summary>Options for customizing the border of a marker, including setting the border's width and color.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>The dataLabel property can be used to show the data label and customize its position and styling.</summary>
        public DataLabelSettingsModel DataLabel => LiveObject<DataLabelSettingsModel>(optional: true);

        /// <summary>The fill color of the marker, which accepts values in hex and rgba as valid CSS color strings.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Specifies the height of the marker in pixels.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>The URL for the image to be displayed as a marker.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>If set to true, the marker will be filled with the series color.</summary>
        public Property<bool> IsFilled => Property<bool>(optional: true);

        /// <summary>This property allows for the adjustment of the marker's position relative to its data point by specifying horizontal and vertical offsets.</summary>
        public OffsetModel Offset => LiveObject<OffsetModel>(optional: true);

        /// <summary>Sets the opacity level for the marker, which controls its transparency.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Configures the shape of the marker used in the series.</summary>
        public Property<FusionPivotViewChartShape?> Shape => Property<FusionPivotViewChartShape?>(optional: true);

        /// <summary>If set to true, this enables the marker for the series.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the marker in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ParetoOptions.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ParetoOptionsModel")]
    public sealed class ParetoOptionsModel : JsObject
    {
        /// <summary>Sets the pattern of dashes and gaps for the stroke of the Pareto line series.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>The fill color of the Pareto line, which accepts values in hex or rgba as valid CSS color strings.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Options for displaying and customizing markers for individual points in a Pareto line.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>(optional: true);

        /// <summary>By default, the axis for the Pareto line is displayed, but this can be disabled using the showAxis property.</summary>
        public Property<bool> ShowAxis => Property<bool>(optional: true);

        /// <summary>The width property controls the thickness of the line for the Pareto series, affecting its visual weight on the chart.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class RadialGradient.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RadialGradientModel")]
    public sealed class RadialGradientModel : JsObject
    {
        /// <summary>The x-coordinate of the radial gradient center.</summary>
        public Property<double> Cx => Property<double>(optional: true);

        /// <summary>The y-coordinate of the radial gradient center.</summary>
        public Property<double> Cy => Property<double>(optional: true);

        /// <summary>The focal x-coordinate for the radial gradient.</summary>
        public Property<double?> Fx => Property<double?>(optional: true);

        /// <summary>The focal y-coordinate for the radial gradient.</summary>
        public Property<double?> Fy => Property<double?>(optional: true);

        /// <summary>The collection of color stops in the gradient.</summary>
        public LiveObjects<GradientColorStopModel> GradientColorStop => LiveObjects<GradientColorStopModel>(optional: true);

        /// <summary>The radius of the radial gradient.</summary>
        public Property<double> R => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ChartSegment.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ChartSegmentModel")]
    public sealed class ChartSegmentModel : JsObject
    {
        /// <summary>Defines the fill color for the region using a color name, hex code, or rgba value.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the dash pattern for the stroke of the series.</summary>
        public Property<string> DashArray => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Trendline.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TrendlineModel")]
    public sealed class TrendlineModel : JsObject
    {
        /// <summary>Options to improve accessibility for chart trendline elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>(optional: true);

        /// <summary>Options to customize the animation for trendlines.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>Defines the period by which the trend is to be backward forecasted.</summary>
        public Property<double> BackwardForecast => Property<double>(optional: true);

        /// <summary>Configures the pattern of dashes and gaps in the trendline stroke using the dashArray property.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Enables or disables the tooltip for the trendline using the enableTooltip property.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>The fill color for the trendline, which accepts values in hex or rgba as valid CSS color strings.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the period by which the trend must be forward forecasted.</summary>
        public Property<double> ForwardForecast => Property<double>(optional: true);

        /// <summary>Specifies the intercept value of the trendline.</summary>
        public Property<double?> Intercept => Property<double?>(optional: true);

        /// <summary>The legendShape property defines the shape used to represent the trendline in the chart legend.</summary>
        public Property<FusionPivotViewLegendShape> LegendShape => Property<FusionPivotViewLegendShape>(optional: true);

        /// <summary>Applies a linear gradient fill to the trendline.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>Options for customizing the markers for trendlines, including shape, size, color, and other visual aspects.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>(optional: true);

        /// <summary>The name property is used to assign a descriptive name to the trendline, which will be displayed in the chart as a legend.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the period, the price changes over which will be considered to predict the moving average trendline.</summary>
        public Property<double> Period => Property<double>(optional: true);

        /// <summary>Defines the polynomial order of the polynomial trendline.</summary>
        public Property<double> PolynomialOrder => Property<double>(optional: true);

        /// <summary>Applies a radial gradient fill to the trendline.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Defines the type of trendline used in the series.</summary>
        public Property<FusionPivotViewTrendlineTypes> Type => Property<FusionPivotViewTrendlineTypes>(optional: true);

        /// <summary>The visible property controls the display of the trendline.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the width of the trendline.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PivotChartDataLabel.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotChartDataLabelModel")]
    public sealed class PivotChartDataLabelModel : JsObject
    {
        /// <summary>Allows to specify the rotation angle to data label.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Allows to set the border to data labels.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Allows custom connector of the pie, funnel, pyramid and doughnut chart data label.</summary>
        public PivotChartConnectorStyleModel ConnectorStyle => LiveObject<PivotChartConnectorStyleModel>(optional: true, nullable: true);

        /// <summary>Allows to set whether rotation to data label is enable or not.</summary>
        public Property<bool> EnableRotation => Property<bool>(optional: true);

        /// <summary>Allows to set the background color of the data label accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Allows to customize the font of data labels.</summary>
        public FontModel Font => LiveObject<FontModel>(optional: true);

        /// <summary>Allows to specify the position of the data label.</summary>
        public Property<FusionPivotViewAccumulationLabelPosition> Position => Property<FusionPivotViewAccumulationLabelPosition>(optional: true);

        /// <summary>Allows to set the roundedCornerX for the data label.</summary>
        public Property<double> Rx => Property<double>(optional: true);

        /// <summary>Allows to set the roundedCornerY for the data label.</summary>
        public Property<double> Ry => Property<double>(optional: true);

        /// <summary>Allows custom template to show the data label.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Allows to set the visibility of data label to the series renders.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Accessibility.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccessibilityModel")]
    public sealed class AccessibilityModel : JsObject
    {
        /// <summary>Specifies the accessibility description of the chart element.</summary>
        public Property<string?> AccessibilityDescription => Property<string?>(optional: true);

        /// <summary>Defines the accessibility role of the UI element, which helps screen readers understand the purpose of the element.</summary>
        public Property<string?> AccessibilityRole => Property<string?>(optional: true);

        /// <summary>Determines whether the chart elements can receive focus.</summary>
        public Property<bool> Focusable => Property<bool>(optional: true);

        /// <summary>Specifies the tab index for the chart elements.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for a class ContainerPadding.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ContainerPaddingModel")]
    public sealed class ContainerPaddingModel : JsObject
    {
        /// <summary>Defines the bottom padding for the legend container in pixels.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Defines the left padding for the legend container in pixels.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Defines the right padding for the legend container in pixels.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Defines the top padding for the legend container in pixels.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Location.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LocationModel")]
    public sealed class LocationModel : JsObject
    {
        /// <summary>Specifies the X coordinate position of the legend or tooltip in pixels.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Specifies the Y coordinate position of the legend or tooltip in pixels.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Font.</summary>
    [Mirrors("@syncfusion/ej2-charts", "FontModel")]
    public sealed class FontModel : JsObject
    {
        /// <summary>Specifies the color of the text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the font family for the text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Specifies the style of the text.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Specifies the font weight of the text.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Specifies the opacity level for the text.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the size of the text.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>Specifies the alignment of the text.</summary>
        public Property<FusionPivotViewAlignment> TextAlignment => Property<FusionPivotViewAlignment>(optional: true);

        /// <summary>Specifies how the chart title text should handle overflow.</summary>
        public Property<FusionPivotViewTextOverflow> TextOverflow => Property<FusionPivotViewTextOverflow>(optional: true);
    }

    /// <summary>Interface for a class LabelBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LabelBorderModel")]
    public sealed class LabelBorderModel : JsObject
    {
        /// <summary>The color of the border, which accepts values in hex and rgba as valid CSS color strings.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the border type for the labels.</summary>
        public Property<FusionPivotViewBorderType> Type => Property<FusionPivotViewBorderType>(optional: true);

        /// <summary>The width property specifies the thickness of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class CrosshairTooltip.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CrosshairTooltipModel")]
    public sealed class CrosshairTooltipModel : JsObject
    {
        /// <summary>If set to true, the crosshair tooltip will be visible on the chart when interacting with the crosshair.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>The fill color of the tooltip accepts values in hex and rgba as valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Options for customizing the crosshair tooltip text, including font settings such as family, size, style, weight, and color.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface for a class AxisLine.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AxisLineModel")]
    public sealed class AxisLineModel : JsObject
    {
        /// <summary>Specifies the color of the axis line.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The dash array of the axis line, defining the pattern of dashes and gaps for the axis line.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>The width of the axis line in pixels, determining the thickness of the lines on the axis.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MajorGridLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MajorGridLinesModel")]
    public sealed class MajorGridLinesModel : JsObject
    {
        /// <summary>Specifies the color of the major grid line, accepting hex and rgba values as valid CSS color strings.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The dash array of the grid lines, defining the pattern of dashes and gaps for the major grid lines on the axis.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>The width of the major grid lines in pixels, determining the thickness of the lines on the axis.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MajorTickLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MajorTickLinesModel")]
    public sealed class MajorTickLinesModel : JsObject
    {
        /// <summary>Specifies the color of the major tick line, accepting hex and rgba values as valid CSS color strings.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The height of the ticks in pixels, which defines their length on the axis.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>The width of the major tick lines in pixels, determining the thickness of the lines on the axis.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MinorGridLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MinorGridLinesModel")]
    public sealed class MinorGridLinesModel : JsObject
    {
        /// <summary>Specifies the color of the minor grid line, accepting hex and rgba values as valid CSS color strings.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The dash array of the grid lines, defining the pattern of dashes and gaps for the minor grid lines on the chart's axis.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>The width of the minor grid lines in pixels, determining the thickness of the lines on the axis.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MinorTickLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MinorTickLinesModel")]
    public sealed class MinorTickLinesModel : JsObject
    {
        /// <summary>Specifies the color of the minor tick line, accepting hex and rgba values as valid CSS color strings.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The height of the ticks in pixels, which defines their length on the axis.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>The width of the minor tick lines in pixels, determining the thickness of the lines on the axis.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class StripLineSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StripLineSettingsModel")]
    public sealed class StripLineSettingsModel : JsObject
    {
        /// <summary>The border property allows customization of the border for the strip line.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>The color property specifies the color of the strip line.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the pattern of dashes and gaps used to render the strip line.</summary>
        public Property<string?> DashArray => Property<string?>(optional: true);

        /// <summary>Defines the position of the strip line text horizontally.</summary>
        public Property<FusionPivotViewAnchor> HorizontalAlignment => Property<FusionPivotViewAnchor>(optional: true);

        /// <summary>Specifies the URL of the background image for the strip line.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Specifies whether the strip line is repeated at regular intervals along the axis.</summary>
        public Property<bool> IsRepeat => Property<bool>(optional: true);

        /// <summary>Specifies whether the strip line is segmented.</summary>
        public Property<bool> IsSegmented => Property<bool>(optional: true);

        /// <summary>Specifies the opacity for the strip line.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Defines the degree of rotation applied to the text on the strip line.</summary>
        public Property<double?> Rotation => Property<double?>(optional: true);

        /// <summary>The name of the axis where the strip line segment is applied.</summary>
        public Property<string?> SegmentAxisName => Property<string?>(optional: true);

        /// <summary>Specifies the size of the strip line when starting from the origin.</summary>
        public Property<double?> Size => Property<double?>(optional: true);

        /// <summary>The sizeType property specifies how the size of the strip line is determined.</summary>
        public Property<FusionPivotViewSizeType> SizeType => Property<FusionPivotViewSizeType>(optional: true);

        /// <summary>If set to true, the strip line is rendered from the axis origin.</summary>
        public Property<bool> StartFromAxis => Property<bool>(optional: true);

        /// <summary>Defines the text to be displayed on the strip line.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>The textStyle property enables customization of the text appearance on the strip line.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the position of the strip line text vertically.</summary>
        public Property<FusionPivotViewAnchor> VerticalAlignment => Property<FusionPivotViewAnchor>(optional: true);

        /// <summary>If set to true, the strip line on the axis will render.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the order of the strip line.</summary>
        public Property<FusionPivotViewZIndex> ZIndex => Property<FusionPivotViewZIndex>(optional: true);
    }

    /// <summary>Interface for a class titleBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "titleBorderModel")]
    public sealed class TitleBorderModel : JsObject
    {
        /// <summary>The color of the border that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the radius of the corners for the border.</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>The width property defines the thickness of the border surrounding the chart title and subtitle.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Allows to specify the custom group information of specific field to create custom groups.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ICustomGroups")]
    public sealed class ICustomGroups : JsObject
    {
        /// <summary>Allows user to set the group name (or title) for selected headers for custom grouping.</summary>
        public Property<string> GroupName => Property<string>(optional: true);

        /// <summary>It allows to set the headers which needs to be grouped from display.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);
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
        public Property<FusionPivotViewCommandButtonType> Type => Property<FusionPivotViewCommandButtonType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TemplateProps.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TemplateProps")]
    public sealed class TemplateProps : JsObject
    {
        /// <summary>Specifies whether the aria-label attribute is enabled for template column cells.</summary>
        public Property<bool> EnableAriaLabel => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PivotView.HyperCellClickEventArgs.data.valueSort.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView.HyperCellClickEventArgs.data.valueSort")]
    public sealed class HyperCellClickEventArgsDataValueSort : JsObject
    {
    }

    /// <summary>Defines the border options for PDF export.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PdfBorder")]
    public sealed class PdfBorder : JsObject
    {
        /// <summary>Defines the border color.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the border dash style.</summary>
        public Property<FusionPivotViewPdfBorderStyle> DashStyle => Property<FusionPivotViewPdfBorderStyle>(optional: true);

        /// <summary>Defines the border width.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Allows a set of options to customize a pivot chart with a variety of settings, such as chart series, chart area, axis labels, legends, border, crosshairs, theme, title, tooltip, zooming, etc.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ChartSettings")]
    public sealed class ChartSettingsObject : JsObject
    {
        /// <summary>Allow options for customizing the selection mode to be done either by a specific series or point or cluster or by dragging it to the pivot chart.</summary>
        public Property<FusionPivotViewAccumulationSelectionMode> AccumulationSelectionMode => Property<FusionPivotViewAccumulationSelectionMode>();

        /// <summary>Allows you to change the background color of the chart series in the pivot chart.</summary>
        public Property<string?> Background => Property<string?>();

        /// <summary>Allow options to customize the border of the chart series such as color and border size in the pivot chart.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Allow options to customize the chart area with a variety of settings such as background color, border, opacity and background image in the pivot chart.</summary>
        public ChartAreaModel ChartArea => LiveObject<ChartAreaModel>();

        /// <summary>Allow options to customize the chart series with different settings such as fill color, animation of the series, series width, border, visibility of the series, opacity, chart series types, marker, tooltip, trendlines, etc., in the pivot chart.</summary>
        public PivotSeriesModel ChartSeries => LiveObject<PivotSeriesModel>();

        /// <summary>Allows to specify the delimiter to split the column headers.</summary>
        public Property<string> ColumnDelimiter => Property<string>();

        /// <summary>Allows to specify the column whose values will be considered to draw the pivot chart.</summary>
        public Property<string> ColumnHeader => Property<string>();

        /// <summary>Allow options to customize the crosshair line with different settings such as color and width of the line, line types that are shown horizontally and vertically to indicate the value of the axis at the mouse hover or touch position in the pivot chart.</summary>
        public CrosshairSettingsModel Crosshair => LiveObject<CrosshairSettingsModel>();

        /// <summary>Allows you to add a description of the pivot chart.</summary>
        public Property<string?> Description => Property<string?>();

        /// <summary>Allows you to enable/disable the tooltip animation while performing the mouse move from one point to another in the pivot chart.</summary>
        public Property<bool> EnableAnimation => Property<bool>();

        /// <summary>Allows to Enable or disable the border in pie and doughnut chart while mouse moving.</summary>
        public Property<bool> EnableBorderOnMouseMove => Property<bool>();

        /// <summary>Allows you to render the pivot chart in canvas mode.</summary>
        public Property<bool> EnableCanvas => Property<bool>();

        /// <summary>Allows the pivot chart to be exported to either PDF or PNG or JPEG or SVG filter formats.</summary>
        public Property<bool> EnableExport => Property<bool>();

        /// <summary>It allows you to draw a pivot chart with multiple value fields as a single or stacked chart area.</summary>
        public Property<bool> EnableMultipleAxis => Property<bool>();

        /// <summary>Enable or disable scroll bar while multiple axis.</summary>
        public Property<bool> EnableScrollOnMultiAxis => Property<bool>();

        /// <summary>Allows you to draw points of the column type pivot chart series as side by side.</summary>
        public Property<bool> EnableSideBySidePlacement => Property<bool>();

        /// <summary>Allows to set the labels placed smartly without overlapping.</summary>
        public Property<bool> EnableSmartLabels => Property<bool>();

        /// <summary>Specifies whether point has to get highlighted or not.</summary>
        public Property<FusionPivotViewAccumulationSelectionMode> HighlightMode => Property<FusionPivotViewAccumulationSelectionMode>();

        /// <summary>Specifies whether series or data point for accumulation chart has to be selected.</summary>
        public Property<FusionPivotViewSelectionPattern> HighlightPattern => Property<FusionPivotViewSelectionPattern>();

        /// <summary>Allows you to perform multiple selection in the pivot chart.</summary>
        public Property<bool> IsMultiSelect => Property<bool>();

        /// <summary>Allows you to render the pivot chart in a transposed manner or not.</summary>
        public Property<bool> IsTransposed => Property<bool>();

        /// <summary>Allow options for customizing legends with different properties such as legend visibility, height, width, position, legend padding, alignment, textStyle, border, margin, background, opacity, description, tabIndex in the pivot chart.</summary>
        public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>();

        /// <summary>Allow options to customize the left, right, top and bottom margins of the pivot chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Allows the chart series to be displayed, depending on the value fields specified, in either a stacked or single chart area.</summary>
        public Property<FusionPivotViewMultipleAxisMode> MultipleAxisMode => Property<FusionPivotViewMultipleAxisMode>();

        /// <summary>Allows you to draw the chart series points with custom color in the pivot chart.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>();

        /// <summary>Allow options to customize the center of pie series chart with properties x and y.</summary>
        public PivotPieChartCenterModel PieCenter => LiveObject<PivotPieChartCenterModel>();

        /// <summary>Allow options to customize the horizontal(row) axis with different properties such as labelIntersectAction, labelStyle, title, description, crosshairTooltip, labelFormat, titleStyle, plotOffset, edgeLabelPlacement, labelPlacement, tickPosition, opposedPosition, minor and major grid lines, minor and major tick lines, border, etc.</summary>
        public PivotAxisModel PrimaryXAxis => LiveObject<PivotAxisModel>();

        /// <summary>Allow options to customize the vertical(value) axis with different properties such as labelIntersectAction, labelStyle, title, description, crosshairTooltip, labelFormat, titleStyle, plotOffset, edgeLabelPlacement, labelPlacement, tickPosition, opposedPosition, minor and major grid lines, minor and major tick lines, border, etc.</summary>
        public PivotAxisModel PrimaryYAxis => LiveObject<PivotAxisModel>();

        /// <summary>Allows you to highlight a specific point of the series while rendering the pivot chart.</summary>
        public LiveObjects<IndexesModel> SelectedDataIndexes => LiveObjects<IndexesModel>();

        /// <summary>Allow options for customizing the selection mode to be done either by a specific series or point or cluster or by dragging it to the pivot chart.</summary>
        public Property<FusionPivotViewChartSelectionMode> SelectionMode => Property<FusionPivotViewChartSelectionMode>();

        /// <summary>Allows to display chart series in accordance with member name in all chart area.</summary>
        public Property<bool> ShowMemberSeries => Property<bool>();

        /// <summary>Allows you to display the multi-level label feature in the pivot chart.</summary>
        public Property<bool> ShowMultiLevelLabels => Property<bool>();

        /// <summary>Allows to display data points in different colors in multiple charts.</summary>
        public Property<bool> ShowPointColorByMembers => Property<bool>();

        /// <summary>Allows you to add the subtitle to the pivot chart.</summary>
        public Property<string> SubTitle => Property<string>();

        /// <summary>Allow options to customize the subtitle in the pivot chart with different properties such as fontStyle, font size, fontWeight, font color, testAlignment, fontFamily, opacity, textOverflow.</summary>
        public TitleSettingsModel SubTitleStyle => LiveObject<TitleSettingsModel>();

        /// <summary>Allows you to highlight specific legends by clicking the mouse or by interacting with the keyboard in the pivot chart.</summary>
        public Property<int> TabIndex => Property<int>();

        /// <summary>Allows you to draw a pivot chart with either material, fabric, bootstrap, highcontrast light, material dark, fabric dark, highcontrast, bootstrap dark, bootstrap4 theme.</summary>
        public Property<FusionPivotViewChartTheme> Theme => Property<FusionPivotViewChartTheme>();

        /// <summary>Allows you to add title to the pivot chart.</summary>
        public Property<string> Title => Property<string>();

        /// <summary>Allow options to customize the title in the pivot chart with different properties such as fontStyle, font size, fontWeight, font color, testAlignment, fontFamily, opacity, textOverflow.</summary>
        public TitleSettingsModel TitleStyle => LiveObject<TitleSettingsModel>();

        /// <summary>Allow options to customize the tooltip of the pivot chart with different properties such as visibility of the tooltip, enableMarker, fill color, opacity, header for tooltip, format, textStyle, template, border, enableAnimation.</summary>
        public PivotTooltipSettingsModel Tooltip => LiveObject<PivotTooltipSettingsModel>();

        /// <summary>Allows the group separator to be shown to the values in the pivot chart.</summary>
        public Property<bool> UseGroupingSeparator => Property<bool>();

        /// <summary>Allows you to draw a pivot chart with a specific value field during initial loading.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Allow options to customize the pivot chart zooming with different properties such as enablePinchZooming, enableSelectionZooming, enableDeferredZooming, enableMouseWheelZooming, zoom modes, toolbarItems, enableScrollbar and enablePan.</summary>
        public PivotZoomSettingsModel ZoomSettings => LiveObject<PivotZoomSettingsModel>();
    }

    /// <summary>Allow options to configure the view port as either pivot table or pivot chart or both table and chart.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "DisplayOption")]
    public sealed class DisplayOptionObject : JsObject
    {
        /// <summary>Allows you to set the primary view to be either table or chart.The available options are: Table: Allows you to display the pivot table as primary view.</summary>
        public Property<FusionPivotViewExportView> Primary => Property<FusionPivotViewExportView>();

        /// <summary>Allows you to choose the view port as either table or chart or both table and chart.</summary>
        public Property<FusionPivotViewView> View => Property<FusionPivotViewView>();
    }

    /// <summary>Represents Pivot widget model class.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "GridSettings")]
    public sealed class GridSettingsObject : JsObject
    {
        /// <summary>Allows the component to be fit based on the width of its columns.</summary>
        public Property<bool> AllowAutoResizing => Property<bool>();

        /// <summary>Allows to reorder a specific column header from one index to another index in the pivot table by drag-and-drop.</summary>
        public Property<bool> AllowReordering => Property<bool>();

        /// <summary>Allows the columns to be resized by clicking and dragging the right edge of the column headers.</summary>
        public Property<bool> AllowResizing => Property<bool>();

        /// <summary>Allows a row or column or cell to be highlighted by simply clicking or arrow key in the pivot table.</summary>
        public Property<bool> AllowSelection => Property<bool>();

        /// <summary>Allow to enable the content of the cells to be wrapped when they exceed the width of the cells in the pivot table.</summary>
        public Property<bool> AllowTextWrap => Property<bool>();

        /// <summary>Allows the contents of the cell overflow to be displayed in the pivot table.</summary>
        public Property<FusionPivotViewClipMode> ClipMode => Property<FusionPivotViewClipMode>();

        /// <summary>Allow to set width to the pivot table columns commonly.</summary>
        public Property<double> ColumnWidth => Property<double>();

        /// <summary>Allows to show built-in context with pre-defined menu option or custom menu options by simply right clicking on the pivot table cell.</summary>
        public Property<IReadOnlyList<FusionPivotViewGridSettingsContextMenuItems>?> ContextMenuItems => Property<IReadOnlyList<FusionPivotViewGridSettingsContextMenuItems>?>();

        /// <summary>Allows to show built-in context with pre-defined menu option or custom menu options by simply right clicking on the pivot table cell.</summary>
        public WriteOnly<IReadOnlyList<FusionPivotViewContextMenuItemModel>?> ContextMenuItemsObjects => WriteOnly<IReadOnlyList<FusionPivotViewContextMenuItemModel>?>(name: "contextMenuItems");

        /// <summary>Allow the options for customizing the cell borders of each cell to be displayed in the pivot table.</summary>
        public Property<FusionPivotViewGridLine> GridLines => Property<FusionPivotViewGridLine>();

        /// <summary>Allow the height of the pivot table content to be set, meaning that the height given should be applied without considering the column headers in the pivot table.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Allow the height of the pivot table content to be set, meaning that the height given should be applied without considering the column headers in the pivot table.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Specifies the layout options for displaying the pivot table in either a compact or tabular format.</summary>
        public Property<FusionPivotViewGridLayout> Layout => Property<FusionPivotViewGridLayout>();

        /// <summary>Allow options to print either the current page shown in the pivot table on its own or the entire pivot table.</summary>
        public Property<FusionPivotViewExcelExportPropertiesExportType> PrintMode => Property<FusionPivotViewExcelExportPropertiesExportType>();

        /// <summary>Allow to set height to the pivot table rows commonly.</summary>
        public Property<double?> RowHeight => Property<double?>();

        /// <summary>Allows to highlight specific row in the pivot table during initial rendering.</summary>
        public Property<int> SelectedRowIndex => Property<int>();

        /// <summary>Allows the options for customizing the content of the cells to be wrapped in either rows and column headers or values or both headers and values in the pivot table.</summary>
        public TextWrapSettings TextWrapSettings => LiveObject<TextWrapSettings>();

        /// <summary>Allow to set width of the pivot table.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Allow to set width of the pivot table.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as ExcelRow.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelRow")]
    public sealed class ExcelRow : JsObject
    {
        /// <summary>Defines the cells in a row.</summary>
        public LiveObjects<ExcelCell> Cells => LiveObjects<ExcelCell>(optional: true);

        /// <summary>Defines the index for cells.</summary>
        public Property<int> Index => Property<int>(optional: true);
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
        public Property<FusionPivotViewExcelHAlign> HAlign => Property<FusionPivotViewExcelHAlign>(optional: true);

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
        public Property<FusionPivotViewExcelVAlign> VAlign => Property<FusionPivotViewExcelVAlign>(optional: true);

        /// <summary>Defines the wrapText for cell style.</summary>
        public Property<bool> WrapText => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfHeaderFooterContent.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfHeaderFooterContent")]
    public sealed class PdfHeaderFooterContent : JsObject
    {
        /// <summary>Defines the format for customizing page number.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Defines the page number type.</summary>
        public Property<FusionPivotViewPdfPageNumberType> PageNumberType => Property<FusionPivotViewPdfPageNumberType>(optional: true);

        /// <summary>Defines the pdf points for drawing line.</summary>
        public PdfPoints Points => LiveObject<PdfPoints>(optional: true);

        /// <summary>Defines the position of the content.</summary>
        public PdfPosition Position => LiveObject<PdfPosition>(optional: true);

        /// <summary>Defines the size of content.</summary>
        public PdfSize Size => LiveObject<PdfSize>(optional: true);

        /// <summary>Defines the base64 string for image content type.</summary>
        public Property<string> Src => Property<string>(optional: true);

        /// <summary>Defines the alignment of header.</summary>
        public PdfStringFormat StringFormat => LiveObject<PdfStringFormat>(optional: true);

        /// <summary>Defines the style of content.</summary>
        public PdfContentStyle Style => LiveObject<PdfContentStyle>(optional: true);

        /// <summary>Defines the content type.</summary>
        public Property<FusionPivotViewContentType> Type => Property<FusionPivotViewContentType>();
    }

    /// <summary>What EJ2 passes or holds as PdfThemeStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfThemeStyle")]
    public sealed class PdfThemeStyleObject : JsObject
    {
        /// <summary>Defines the bold of theme style.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Defines the borders of theme style.</summary>
        public PdfBorderObject Border => LiveObject<PdfBorderObject>(optional: true);

        /// <summary>Defines the font color of theme style.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Defines the font name of theme style.</summary>
        public Property<string> FontName => Property<string>(optional: true);

        /// <summary>Defines the font size of theme style.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the italic of theme style.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Defines the strikeout of theme style.</summary>
        public Property<bool> Strikeout => Property<bool>(optional: true);

        /// <summary>Defines the underline of theme style.</summary>
        public Property<bool> Underline => Property<bool>(optional: true);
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
        public MethodResult<FusionPivotViewDialogDimension> GetDimension() => Method<FusionPivotViewDialogDimension>();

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
        public Property<IReadOnlyList<FusionPivotViewResizeHandles>> ResizeHandles => Property<IReadOnlyList<FusionPivotViewResizeHandles>>();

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

    /// <summary>The ContextMenu is a graphical user interface that appears on the user right click/touch hold operation.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ContextMenu")]
    public sealed class ContextMenuObject : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Specifies the animation settings for the sub menu open.</summary>
        public MenuAnimationSettingsModel AnimationSettings => LiveObject<MenuAnimationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Triggers before closing the menu.</summary>
        public Event<BeforeOpenCloseMenuEventArgs> BeforeClose => Event<BeforeOpenCloseMenuEventArgs>();

        /// <summary>Triggers while rendering each menu item.</summary>
        public Event<MenuEventArgs> BeforeItemRender => Event<MenuEventArgs>();

        /// <summary>Triggers before opening the menu item.</summary>
        public Event<BeforeOpenCloseMenuEventArgs> BeforeOpen => Event<BeforeOpenCloseMenuEventArgs>();

        /// <summary>Closes the ContextMenu if it is opened.</summary>
        public void Close() => Method();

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
        public MethodResult<IReadOnlyList<int>> GetItemIndex(TypedSource<MenuItem> item, Arg<bool> isUniqueId) => Method<IReadOnlyList<int>>([(Arg<MenuItem>)item, isUniqueId]);

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(Arg<string> item, Arg<bool> isUniqueId) => Method<IReadOnlyList<int>>([item, isUniqueId]);

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(TypedSource<MenuItem> item) => Method<IReadOnlyList<int>>([(Arg<MenuItem>)item]);

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(Arg<string> item) => Method<IReadOnlyList<int>>([item]);

        /// <summary>Mirrors EJ2's getMenuWidth.</summary>
        public MethodResult<double> GetMenuWidth(TypedSource<ElementObject> menuElement, Arg<double> width, Arg<bool> isRtl) => Method<double>([(Arg<ElementObject>)menuElement, width, isRtl]);

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>This method is used to hide the menu items in the Menu based on the items text.</summary>
        public void HideItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>This method is used to hide the menu items in the Menu based on the items text.</summary>
        public void HideItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>If hoverDelay is set by particular number, the menu will open after that period.</summary>
        public Property<double> HoverDelay => Property<double>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>It is used to insert the menu items after the specified menu item text.</summary>
        public void InsertAfter(Arg<IReadOnlyList<FusionPivotViewMenuItemModel>> items, Arg<string> text, Arg<bool> isUniqueId) => Method([items, text, isUniqueId]);

        /// <summary>It is used to insert the menu items after the specified menu item text.</summary>
        public void InsertAfter(Arg<IReadOnlyList<FusionPivotViewMenuItemModel>> items, Arg<string> text) => Method([items, text]);

        /// <summary>It is used to insert the menu items before the specified menu item text.</summary>
        public void InsertBefore(Arg<IReadOnlyList<FusionPivotViewMenuItemModel>> items, Arg<string> text, Arg<bool> isUniqueId) => Method([items, text, isUniqueId]);

        /// <summary>It is used to insert the menu items before the specified menu item text.</summary>
        public void InsertBefore(Arg<IReadOnlyList<FusionPivotViewMenuItemModel>> items, Arg<string> text) => Method([items, text]);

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

        /// <summary>Triggers while closing the menu.</summary>
        public Event<OpenCloseMenuEventArgs> OnClose => Event<OpenCloseMenuEventArgs>();

        /// <summary>Triggers while opening the menu item.</summary>
        public Event<OpenCloseMenuEventArgs> OnOpen => Event<OpenCloseMenuEventArgs>();

        /// <summary>This method is used to open the ContextMenu in specified position.</summary>
        public void Open(Arg<double> top, Arg<double> left, TypedSource<HTMLElement?> target) => Method([top, left, (Arg<HTMLElement?>)target]);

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
        public void ServerDataBind() => Method();

        /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
        public void SetItem(TypedSource<MenuItem> item, Arg<string> id, Arg<bool> isUniqueId) => Method([(Arg<MenuItem>)item, id, isUniqueId]);

        /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
        public void SetItem(TypedSource<MenuItem> item, Arg<string> id) => Method([(Arg<MenuItem>)item, id]);

        /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
        public void SetItem(TypedSource<MenuItem> item) => Method([(Arg<MenuItem>)item]);

        /// <summary>Specifies whether to show the sub menu or not on click.</summary>
        public Property<bool> ShowItemOnClick => Property<bool>();

        /// <summary>This method is used to show the menu items in the Menu based on the items text.</summary>
        public void ShowItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>This method is used to show the menu items in the Menu based on the items text.</summary>
        public void ShowItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Specifies target element selector in which the ContextMenu should be opened.</summary>
        public Property<string> Target => Property<string>();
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

    /// <summary>What EJ2 passes or holds as IDialogUI.</summary>
    [Mirrors("@syncfusion/ej2-grids", "IDialogUI")]
    public sealed class IDialogUI : JsObject
    {
        /// <summary>Mirrors EJ2's params.</summary>
        public DialogModel Params => LiveObject<DialogModel>(optional: true);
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

    /// <summary>What EJ2 passes or holds as DetailTemplateProperties.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailTemplateProperties")]
    public sealed class DetailTemplateProperties : JsObject
    {
        /// <summary>Defines the total columns length of the detail pdf grid.</summary>
        public Property<int> ColumnCount => Property<int>(optional: true);

        /// <summary>Defines the header content for detail row.</summary>
        public LiveObjects<DetailTemplateRow> ColumnHeader => LiveObjects<DetailTemplateRow>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the content content for detail row.</summary>
        public LiveObjects<DetailTemplateRow> Rows => LiveObjects<DetailTemplateRow>(optional: true);

        /// <summary>Defines the text for the cell.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfStyle")]
    public sealed class PdfStyleObject : JsObject
    {
        /// <summary>Defines the background color.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Defines the font bold.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Defines the grid border.</summary>
        public PdfBorderObject Border => LiveObject<PdfBorderObject>(optional: true);

        /// <summary>Mirrors EJ2's cellPadding.</summary>
        public PdfPaddings CellPadding => LiveObject<PdfPaddings>(optional: true);

        /// <summary>Defines the font family.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Defines the font size.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the indent alignment.</summary>
        public Property<FusionPivotViewPdfHAlign> Indent => Property<FusionPivotViewPdfHAlign>(optional: true);

        /// <summary>Defines the italic font.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Defines the cell indent.</summary>
        public Property<double> ParagraphIndent => Property<double>(optional: true);

        /// <summary>Defines the strike-out font.</summary>
        public Property<bool> Strikeout => Property<bool>(optional: true);

        /// <summary>Defines the horizontal alignment.</summary>
        public Property<FusionPivotViewPdfHAlign> TextAlignment => Property<FusionPivotViewPdfHAlign>(optional: true);

        /// <summary>Defines the brush color of font.</summary>
        public Property<string> TextBrushColor => Property<string>(optional: true);

        /// <summary>Defines the pen color of font.</summary>
        public Property<string> TextPenColor => Property<string>(optional: true);

        /// <summary>Defines the underlined font.</summary>
        public Property<bool> Underline => Property<bool>(optional: true);

        /// <summary>Defines the horizontal alignment.</summary>
        public Property<FusionPivotViewPdfVAlign> VerticalAlignment => Property<FusionPivotViewPdfVAlign>(optional: true);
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

    /// <summary>Interface for a class SortDescriptor.</summary>
    [Mirrors("@syncfusion/ej2-grids", "SortDescriptorModel")]
    public sealed class SortDescriptorModel : JsObject
    {
        /// <summary>Defines the direction of sort column.</summary>
        public Property<FusionPivotViewSortDirection> Direction => Property<FusionPivotViewSortDirection>(optional: true);

        /// <summary>Defines the field name of sort column.</summary>
        public Property<string> Field => Property<string>(optional: true);
    }

    /// <summary>The Toolbar control contains a group of commands that are aligned horizontally.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Toolbar")]
    public sealed class NavigationsToolbar : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>When this property is set to true, it allows the keyboard interaction in toolbar.</summary>
        public Property<bool> AllowKeyboard => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>The event will be fired before the control is rendered on a page.</summary>
        public Event<BeforeCreateArgs> BeforeCreate => Event<BeforeCreateArgs>();

        /// <summary>The event will be fired on clicking the Toolbar elements.</summary>
        public Event<ClickEventArgs> Clicked => Event<ClickEventArgs>();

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
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Enable or disable the popup collision.</summary>
        public Property<bool> EnableCollision => Property<bool>();

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(TypedSource<HTMLElement> items, Arg<bool> isEnable) => Method([(Arg<HTMLElement>)items, isEnable]);

        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(Arg<double> items, Arg<bool> isEnable) => Method([items, isEnable]);

        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(TypedSource<HTMLElement> items) => Method([(Arg<HTMLElement>)items]);

        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(Arg<double> items) => Method([items]);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Specifies the height of the Toolbar in pixels/number/percentage.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the Toolbar in pixels/number/percentage.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(TypedSource<ElementObject> index, Arg<bool> value) => Method([(Arg<ElementObject>)index, value]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(TypedSource<HTMLElement> index, Arg<bool> value) => Method([(Arg<HTMLElement>)index, value]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(Arg<int> index, Arg<bool> value) => Method([index, value]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(TypedSource<ElementObject> index) => Method([(Arg<ElementObject>)index]);

        /// <summary>Shows or hides the Toolbar item that is in the specified index.</summary>
        public void HideItem(TypedSource<HTMLElement> index) => Method([(Arg<HTMLElement>)index]);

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

        /// <summary>The event will be fired when the keyboard interaction occurs on the Toolbar.</summary>
        public Event<KeyDownEventArgs> KeyDown => Event<KeyDownEventArgs>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Specifies the Toolbar display mode when Toolbar content exceeds the viewing area.</summary>
        public Property<FusionPivotViewOverflowMode> OverflowMode => Property<FusionPivotViewOverflowMode>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Refresh the whole Toolbar component without re-rendering.</summary>
        public void RefreshOverflow() => Method();

        /// <summary>Removes the items from the Toolbar.</summary>
        public void RemoveItems(TypedSource<ElementObject> args) => Method([(Arg<ElementObject>)args]);

        /// <summary>Removes the items from the Toolbar.</summary>
        public void RemoveItems(TypedSource<HTMLElement> args) => Method([(Arg<HTMLElement>)args]);

        /// <summary>Removes the items from the Toolbar.</summary>
        public void RemoveItems(Arg<double> args) => Method([args]);

        /// <summary>Specifies the scrolling distance in scroller.</summary>
        public Property<double?> ScrollStep => Property<double?>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Specifies the width of the Toolbar in pixels/numbers/percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the width of the Toolbar in pixels/numbers/percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for a class ErrorBarCapSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ErrorBarCapSettingsModel")]
    public sealed class ErrorBarCapSettingsModel : JsObject
    {
        /// <summary>The stroke color of the cap, which accepts values in hex or rgba as valid CSS color strings.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The length of the caps on the error bars, measured in pixels.</summary>
        public Property<int> Length => Property<int>(optional: true);

        /// <summary>The opacity of the error bar caps in the chart.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>The width of the error bar cap in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class GradientColorStop.</summary>
    [Mirrors("@syncfusion/ej2-charts", "GradientColorStopModel")]
    public sealed class GradientColorStopModel : JsObject
    {
        /// <summary>The brightness adjustment for the color.</summary>
        public Property<double> Brighten => Property<double>(optional: true);

        /// <summary>The color of the stop.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>The lightness adjustment for the color.</summary>
        public Property<double> Lighten => Property<double>(optional: true);

        /// <summary>The offset position of the color stop.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>The opacity of the color stop.</summary>
        public Property<double> Opacity => Property<double>(optional: true);
    }

    /// <summary>Interface for a class DataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DataLabelSettingsModel")]
    public sealed class DataLabelSettingsModel : JsObject
    {
        /// <summary>Specifies the alignment of the data label relative to the data point.</summary>
        public Property<FusionPivotViewAlignment> Alignment => Property<FusionPivotViewAlignment>(optional: true);

        /// <summary>Specifies the rotation angle of the data label.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Configures the appearance of the border lines with options for width and color properties.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>If set to true, the data label will be rotated according to the specified angle.</summary>
        public Property<bool> EnableRotation => Property<bool>(optional: true);

        /// <summary>The background color of the data label accepts hex and rgba values as valid CSS color strings.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Customizes the appearance of the data label text with options for font size, color, style, weight, and family.</summary>
        public FontModel Font => LiveObject<FontModel>(optional: true);

        /// <summary>Used to format the data label, accepting global string formats like C, n1, P, etc.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Specifies the action to handle overlapping data labels.</summary>
        public Property<FusionPivotViewDataLabelIntersectAction> LabelIntersectAction => Property<FusionPivotViewDataLabelIntersectAction>(optional: true);

        /// <summary>Configures the margin for the data label.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the data source field that contains the data label value.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Specifies the opacity level for the data label background, which controls its transparency.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the position of the data label relative to the data point.</summary>
        public Property<FusionPivotViewLabelPosition> Position => Property<FusionPivotViewLabelPosition>(optional: true);

        /// <summary>Specifies the X-axis rounded corner radius for the data label.</summary>
        public Property<double> Rx => Property<double>(optional: true);

        /// <summary>Specifies the Y-axis rounded corner radius for the data label.</summary>
        public Property<double> Ry => Property<double>(optional: true);

        /// <summary>If set to true, data labels for zero values in the series are render.</summary>
        public Property<bool> ShowZero => Property<bool>(optional: true);

        /// <summary>Custom template for the data label.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>If set to true, data labels for the series are render.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Offset.</summary>
    [Mirrors("@syncfusion/ej2-charts", "OffsetModel")]
    public sealed class OffsetModel : JsObject
    {
        /// <summary>Specifies the x value of the marker's position.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Specifies the y value of the marker's position.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PivotChartConnectorStyle.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotChartConnectorStyleModel")]
    public sealed class PivotChartConnectorStyleModel : JsObject
    {
        /// <summary>Specifies the color of the connector line for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>dashArray of the connector line for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Length of the connector line in pixels for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<string> Length => Property<string>(optional: true);

        /// <summary>specifies the type of the connector line for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<FusionPivotViewConnectorType> Type => Property<FusionPivotViewConnectorType>(optional: true);

        /// <summary>Width of the connector line in pixels for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<double> Width => Property<double>(optional: true);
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
        public Property<FusionPivotViewIconPosition> IconPosition => Property<FusionPivotViewIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExcelCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelCell")]
    public sealed class ExcelCell : JsObject
    {
        /// <summary>Defines the column span for the cell.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink Hyperlink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the index for the cell.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Defines the row span for the cell.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Defines the style of the cell.</summary>
        public ExcelStyle Style => LiveObject<ExcelStyle>(optional: true);

        /// <summary>Defines the value of the cell.</summary>
        public WriteOnly<DateTime> ValueDate => WriteOnly<DateTime>(name: "value", optional: true);

        /// <summary>Defines the value of the cell.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value", optional: true);

        /// <summary>Defines the value of the cell.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Defines the value of the cell.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ExcelBorder.</summary>
    [Mirrors("@syncfusion/ej2-grids", "ExcelBorder")]
    public sealed class ExcelBorder : JsObject
    {
        /// <summary>Defines the color of border.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the line style of border.</summary>
        public Property<FusionPivotViewExcelBorderLineStyle> LineStyle => Property<FusionPivotViewExcelBorderLineStyle>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfPoints.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfPoints")]
    public sealed class PdfPoints : JsObject
    {
        /// <summary>Defines the x1 position.</summary>
        public Property<double> X1 => Property<double>();

        /// <summary>Defines the x2 position.</summary>
        public Property<double> X2 => Property<double>();

        /// <summary>Defines the y1 position.</summary>
        public Property<double> Y1 => Property<double>();

        /// <summary>Defines the y2 position.</summary>
        public Property<double> Y2 => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfPosition.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfPosition")]
    public sealed class PdfPosition : JsObject
    {
        /// <summary>Defines the x position.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the y position.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfSize.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfSize")]
    public sealed class PdfSize : JsObject
    {
        /// <summary>Defines the height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Defines the width.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>PdfStringFormat class represents the text layout information on PDF.</summary>
    [Mirrors("@syncfusion/ej2-pdf-export", "PdfStringFormat")]
    public sealed class PdfStringFormat : JsObject
    {
        /// <summary>Gets or sets the horizontal text alignment typescript // create a new PDF document let document : PdfDocument = new PdfDocument(); // add a pages to the document let page1 : PdfPage = document.pages.add(); // set font let font : PdfStandardFont = new PdfStandardFont(PdfFontFamily.Helvetica, 20); // set brush let blackBrush : PdfSolidBrush = new PdfSolidBrush(new PdfColor(0, 0, 0)); // // set the format for string let stringFormat : PdfStringFormat = new PdfStringFormat(); // set the text alignment stringFormat.alignment = PdfTextAlignment.Center; // // draw the text page1.graphics.drawString('Hello World', font, blackBrush, new PointF(10, 10), stringFormat); // save the document document.save('output.pdf'); // destroy the document document.destroy();.</summary>
        public Property<FusionPivotViewPdfTextAlignment> Alignment => Property<FusionPivotViewPdfTextAlignment>();

        /// <summary>Gets or sets value that indicates a size among the characters in the text.</summary>
        public Property<double> CharacterSpacing => Property<double>();

        /// <summary>Gets or sets the vertical text alignment.</summary>
        public Property<FusionPivotViewPdfVerticalAlignment> LineAlignment => Property<FusionPivotViewPdfVerticalAlignment>();

        /// <summary>Gets or sets value that indicates the vertical distance between the baselines of adjacent lines of text.</summary>
        public Property<double> LineSpacing => Property<double>();

        /// <summary>Mirrors EJ2's textDirection.</summary>
        public Property<FusionPivotViewPdfTextDirection> TextDirection => Property<FusionPivotViewPdfTextDirection>();

        /// <summary>Gets or sets value that indicates a size among the words in the text.</summary>
        public Property<double> WordSpacing => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfContentStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfContentStyle")]
    public sealed class PdfContentStyle : JsObject
    {
        /// <summary>Defines the dash style.</summary>
        public Property<FusionPivotViewPdfBorderStyle> DashStyle => Property<FusionPivotViewPdfBorderStyle>(optional: true);

        /// <summary>Defines the font size.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the horizontal alignment.</summary>
        public Property<FusionPivotViewPdfHAlign> HAlign => Property<FusionPivotViewPdfHAlign>(optional: true);

        /// <summary>Defines the pen color.</summary>
        public Property<string> PenColor => Property<string>(optional: true);

        /// <summary>Defines the pen size.</summary>
        public Property<double> PenSize => Property<double>(optional: true);

        /// <summary>Defines the text brush color.</summary>
        public Property<string> TextBrushColor => Property<string>(optional: true);

        /// <summary>Defines the text pen color.</summary>
        public Property<string> TextPenColor => Property<string>(optional: true);

        /// <summary>Defines the vertical alignment.</summary>
        public Property<FusionPivotViewPdfVAlign> VAlign => Property<FusionPivotViewPdfVAlign>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfBorder.</summary>
    [Mirrors("@syncfusion/ej2-grids", "PdfBorder")]
    public sealed class PdfBorderObject : JsObject
    {
        /// <summary>Defines the border color.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the border dash style.</summary>
        public Property<FusionPivotViewPdfBorderStyle> DashStyle => Property<FusionPivotViewPdfBorderStyle>(optional: true);

        /// <summary>Defines the line style of border.</summary>
        public Property<FusionPivotViewBorderLineStyle> LineStyle => Property<FusionPivotViewBorderLineStyle>(optional: true);

        /// <summary>Defines the border width.</summary>
        public Property<double> Width => Property<double>(optional: true);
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

    /// <summary>Interface for a class AnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-popups", "AnimationSettingsModel")]
    public sealed class AnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the delay in milliseconds to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specifies the duration in milliseconds that the animation takes to open or close the dialog.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the animation name that should be applied on open and close the dialog.</summary>
        public Property<FusionPivotViewDialogEffect> Effect => Property<FusionPivotViewDialogEffect>(optional: true);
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

    /// <summary>Interface for a class MenuAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuAnimationSettingsModel")]
    public sealed class MenuAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the time duration to transform object.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the easing effect applied while transform.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the effect that shown in the sub menu transform.</summary>
        public Property<FusionPivotViewMenuEffect> Effect => Property<FusionPivotViewMenuEffect>(optional: true);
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
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionPivotViewMenuOpenType> ShowSubMenuOn => Property<FusionPivotViewMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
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

    /// <summary>Specifies menu items.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuItem")]
    public sealed class MenuItem : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>();

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>();

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>();
    }

    /// <summary>Interface for open/close event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "OpenCloseMenuEventArgs")]
    public sealed class OpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's items.</summary>
        public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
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
        public Property<IReadOnlyList<FusionPivotViewResizeHandles>> ResizeHandles => Property<IReadOnlyList<FusionPivotViewResizeHandles>>(optional: true);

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

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as DetailTemplateRow.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailTemplateRow")]
    public sealed class DetailTemplateRow : JsObject
    {
        /// <summary>Defines the cells in a row.</summary>
        public LiveObjects<DetailTemplateCell> Cells => LiveObjects<DetailTemplateCell>(optional: true);

        /// <summary>Defines the index of the row.</summary>
        public Property<int> Index => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfPaddings.</summary>
    [Mirrors("@syncfusion/ej2-pdf-export", "PdfPaddings")]
    public sealed class PdfPaddings : JsObject
    {
    }

    /// <summary>An interface that holds options to control before the toolbar create.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "BeforeCreateArgs")]
    public sealed class BeforeCreateArgs : JsObject
    {
        /// <summary>Enable or disable the popup collision.</summary>
        public Property<bool> EnableCollision => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the scrolling distance in scroller.</summary>
        public Property<double> ScrollStep => Property<double>();
    }

    /// <summary>An interface that holds options to control keyDown event in the toolbar.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "KeyDownEventArgs")]
    public sealed class KeyDownEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current Toolbar item.</summary>
        public HTMLElement CurrentItem => LiveObject<HTMLElement>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the next Toolbar item.</summary>
        public HTMLElement NextItem => LiveObject<HTMLElement>(optional: true);

        /// <summary>Defines the keyboard event arguments.</summary>
        public KeyboardEventArgsObject OriginalEvent => LiveObject<KeyboardEventArgsObject>();

        /// <summary>Defines the current Toolbar item.</summary>
        public ReadOnly<HTMLElement?> CurrentItemSource => ReadOnly<HTMLElement?>(name: "currentItem", optional: true);

        /// <summary>Defines the next Toolbar item.</summary>
        public ReadOnly<HTMLElement?> NextItemSource => ReadOnly<HTMLElement?>(name: "nextItem", optional: true);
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
        public Property<FusionPivotViewIconPosition> IconPosition => Property<FusionPivotViewIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as DetailTemplateCell.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailTemplateCell")]
    public sealed class DetailTemplateCell : JsObject
    {
        /// <summary>Defines the column span for the cell.</summary>
        public Property<double> ColSpan => Property<double>(optional: true);

        /// <summary>Defines the hyperlink of the cell.</summary>
        public Hyperlink HyperLink => LiveObject<Hyperlink>(optional: true);

        /// <summary>Defines the index for the cell.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>Defines the row span for the cell.</summary>
        public Property<double> RowSpan => Property<double>(optional: true);

        /// <summary>Defines the style of the cell.</summary>
        public DetailTemplateCellStyle Style => LiveObject<DetailTemplateCellStyle>(optional: true);
    }

    /// <summary>KeyboardEvents.</summary>
    [Mirrors("@syncfusion/ej2-base", "KeyboardEventArgs")]
    public sealed class KeyboardEventArgsObject : JsObject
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

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public ReadOnly<EventTarget?> CurrentTargetSource => ReadOnly<EventTarget?>(name: "currentTarget");

        /// <summary>The read-only target property of the Event interface is a reference to the object onto which the event was dispatched.</summary>
        public ReadOnly<EventTarget?> TargetSource => ReadOnly<EventTarget?>(name: "target");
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

    /// <summary>What EJ2 passes or holds as DetailTemplateCellStyle.</summary>
    [Mirrors("@syncfusion/ej2-grids", "DetailTemplateCellStyle")]
    public sealed class DetailTemplateCellStyle : JsObject
    {
        /// <summary>Defines the background color for cell style.</summary>
        public Property<string> BackColor => Property<string>(optional: true);

        /// <summary>Defines the bold style for fonts.</summary>
        public Property<bool> Bold => Property<bool>(optional: true);

        /// <summary>Defines the borders for excel cell style.</summary>
        public ExcelBorder ExcelBorders => LiveObject<ExcelBorder>(optional: true);

        /// <summary>Defines the horizontal alignment for excel cell style.</summary>
        public Property<FusionPivotViewExcelHAlign> ExcelHAlign => Property<FusionPivotViewExcelHAlign>(optional: true);

        /// <summary>Defines the format of the excel cell.</summary>
        public Property<string> ExcelNumberFormat => Property<string>(optional: true);

        /// <summary>Defines the rotation degree for excel cell style.</summary>
        public Property<double> ExcelRotation => Property<double>(optional: true);

        /// <summary>Defines the type of the excel cell.</summary>
        public Property<string> ExcelType => Property<string>(optional: true);

        /// <summary>Defines the vertical alignment for excel cell style.</summary>
        public Property<FusionPivotViewExcelVAlign> ExcelVAlign => Property<FusionPivotViewExcelVAlign>(optional: true);

        /// <summary>Defines the color of font.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Defines the name of font.</summary>
        public Property<string> FontName => Property<string>(optional: true);

        /// <summary>Defines the size of font.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Defines the indent for cell style.</summary>
        public Property<double> Indent => Property<double>(optional: true);

        /// <summary>Defines the italic style for fonts.</summary>
        public Property<bool> Italic => Property<bool>(optional: true);

        /// <summary>Defines the grid border for the pdf cell.</summary>
        public PdfBorderObject PdfBorder => LiveObject<PdfBorderObject>(optional: true);

        /// <summary>Mirrors EJ2's pdfCellPadding.</summary>
        public PdfPaddings PdfCellPadding => LiveObject<PdfPaddings>(optional: true);

        /// <summary>Defines the font family for the pdf cell.</summary>
        public Property<string> PdfFontFamily => Property<string>(optional: true);

        /// <summary>Defines the indent alignment for the pdf cell.</summary>
        public Property<FusionPivotViewPdfHAlign> PdfIndent => Property<FusionPivotViewPdfHAlign>(optional: true);

        /// <summary>Defines the indent for the pdf cell.</summary>
        public Property<double> PdfParagraphIndent => Property<double>(optional: true);

        /// <summary>Defines the horizontal alignment for the pdf cell.</summary>
        public Property<FusionPivotViewPdfHAlign> PdfTextAlignment => Property<FusionPivotViewPdfHAlign>(optional: true);

        /// <summary>Defines the text pen color for the pdf cell.</summary>
        public Property<string> PdfTextPenColor => Property<string>(optional: true);

        /// <summary>Defines the vertical alignment for the pdf cell.</summary>
        public Property<FusionPivotViewPdfVAlign> PdfVerticalAlignment => Property<FusionPivotViewPdfVAlign>(optional: true);

        /// <summary>Defines the strike through of the cell.</summary>
        public Property<bool> StrikeThrough => Property<bool>(optional: true);

        /// <summary>Defines the underline style for fonts.</summary>
        public Property<bool> Underline => Property<bool>(optional: true);

        /// <summary>Defines the wrapText for cell style.</summary>
        public Property<bool> WrapText => Property<bool>(optional: true);
    }
}

/// <summary>A value EJ2 takes or answers as BatchChanges, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "BatchChanges")]
public sealed class FusionPivotViewBatchChanges<TRow>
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

/// <summary>A value EJ2 takes or answers as ColumnMenuItemModel, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ColumnMenuItemModel")]
public sealed class FusionPivotViewColumnMenuItemModel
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
    public IReadOnlyList<FusionPivotViewMenuItemModel>? Items { get; init; }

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

/// <summary>Define options for custom command buttons.</summary>
[Mirrors("@syncfusion/ej2-grids", "CommandModel")]
public sealed class FusionPivotViewCommandModel
{
    /// <summary>Define the command Button tooltip.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Define the command Button type.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewCommandButtonType? Type { get; init; }
}

/// <summary>Defines the context menu item model.</summary>
[Mirrors("@syncfusion/ej2-grids", "ContextMenuItemModel")]
public sealed class FusionPivotViewContextMenuItemModel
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
    public IReadOnlyList<FusionPivotViewMenuItemModel>? Items { get; init; }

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
public sealed class FusionPivotViewDataResult<TRow>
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
public sealed class FusionPivotViewDateFormatOptions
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
public sealed class FusionPivotViewDialogDimension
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
public sealed class FusionPivotViewExcelBorder
{
    /// <summary>Defines the color of border.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the line style of border.</summary>
    [JsonPropertyName("lineStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelBorderLineStyle? LineStyle { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelCell, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelCell")]
public sealed class FusionPivotViewExcelCell
{
    /// <summary>Defines the column span for the cell.</summary>
    [JsonPropertyName("colSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColSpan { get; init; }

    /// <summary>Defines the hyperlink of the cell.</summary>
    [JsonPropertyName("hyperlink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewHyperlink? Hyperlink { get; init; }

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
    public FusionPivotViewExcelStyle? Style { get; init; }
}

/// <summary>The event argument that holds configuration details for exporting Pivot Table data to Excel.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-pivotview", "ExcelExportProperties")]
public sealed class FusionPivotViewExcelExportProperties<TRow>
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
    public FusionPivotViewExcelExportPropertiesExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the footer content for exported document.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelFooter? Footer { get; init; }

    /// <summary>Defines the header content for exported document.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported excel.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the excel document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewMultipleExport? MultipleExport { get; init; }

    /// <summary>Defines the IDs of the Pivot Table instances to be exported to Excel.</summary>
    [JsonPropertyName("pivotTableIds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? PivotTableIds { get; init; }

    /// <summary>Defines the delimiter for CSV file export.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Separator { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelFooter")]
public sealed class FusionPivotViewExcelFooter
{
    /// <summary>Defines the number of rows between the grid data and footer.</summary>
    [JsonPropertyName("footerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FooterRows { get; init; }

    /// <summary>Defines the rows in footer content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotViewExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelHeader, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelHeader")]
public sealed class FusionPivotViewExcelHeader
{
    /// <summary>Defines the number of rows between the header and grid data.</summary>
    [JsonPropertyName("headerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HeaderRows { get; init; }

    /// <summary>Defines the rows in header content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotViewExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelRow, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelRow")]
public sealed class FusionPivotViewExcelRow
{
    /// <summary>Defines the cells in a row.</summary>
    [JsonPropertyName("cells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotViewExcelCell>? Cells { get; init; }

    /// <summary>Defines the index for cells.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelStyle")]
public sealed class FusionPivotViewExcelStyle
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
    public FusionPivotViewExcelBorder? Borders { get; init; }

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
    public FusionPivotViewExcelHAlign? HAlign { get; init; }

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
    public FusionPivotViewExcelVAlign? VAlign { get; init; }

    /// <summary>Defines the wrapText for cell style.</summary>
    [JsonPropertyName("wrapText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WrapText { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelTheme, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelTheme")]
public sealed class FusionPivotViewExcelTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExportHeaders, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExportHeaders")]
public sealed class FusionPivotViewExportHeaders
{
    /// <summary>EJ2's headers.</summary>
    [JsonPropertyName("headers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IReadOnlyDictionary<string, string>>? Headers { get; init; }
}

/// <summary>A value EJ2 takes or answers as FilterUI, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "FilterUI")]
public sealed class FusionPivotViewFilterUI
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

/// <summary>A value EJ2 takes or answers as ExcelExportProperties, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "ExcelExportProperties")]
public sealed class FusionPivotViewGridsExcelExportProperties<TRow>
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
    public FusionPivotViewExcelExportPropertiesExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the footer content for exported document.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelFooter? Footer { get; init; }

    /// <summary>Defines the header content for exported document.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported excel.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the excel document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewMultipleExport? MultipleExport { get; init; }

    /// <summary>Defines the delimiter for CSV file export.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Separator { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewExcelTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfExportProperties, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "PdfExportProperties")]
public sealed class FusionPivotViewGridsPdfExportProperties<TRow>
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
    public FusionPivotViewExcelExportPropertiesExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the Pdf footer.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfFooter? Footer { get; init; }

    /// <summary>Defines the Pdf header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported Pdf.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the pdf document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewMultiplePdfExport? MultipleExport { get; init; }

    /// <summary>Defines the Pdf orientation.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPageOrientation? PageOrientation { get; init; }

    /// <summary>Defines the Pdf page size.</summary>
    [JsonPropertyName("pageSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfPageSize? PageSize { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as Hyperlink, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "Hyperlink")]
public sealed class FusionPivotViewHyperlink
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
public sealed class FusionPivotViewIndex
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
public sealed class FusionPivotViewMenuItemModel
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
public sealed class FusionPivotViewMultipleExport
{
    /// <summary>Defines the number of blank rows between the multiple grid data.</summary>
    [JsonPropertyName("blankRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankRows { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewMultipleExportType? Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as MultiplePdfExport, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "MultiplePdfExport")]
public sealed class FusionPivotViewMultiplePdfExport
{
    /// <summary>Defines the blank space between the multiple grid data.</summary>
    [JsonPropertyName("blankSpace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankSpace { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewMultiplePdfExportType? Type { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionPivotViewNumberFormatOptions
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
public sealed class FusionPivotViewPdfBorder
{
    /// <summary>Defines the border color.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the border dash style.</summary>
    [JsonPropertyName("dashStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfBorderStyle? DashStyle { get; init; }

    /// <summary>Defines the line style of border.</summary>
    [JsonPropertyName("lineStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewBorderLineStyle? LineStyle { get; init; }

    /// <summary>Defines the border width.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfContentStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfContentStyle")]
public sealed class FusionPivotViewPdfContentStyle
{
    /// <summary>Defines the dash style.</summary>
    [JsonPropertyName("dashStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfBorderStyle? DashStyle { get; init; }

    /// <summary>Defines the font size.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Defines the horizontal alignment.</summary>
    [JsonPropertyName("hAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfHAlign? HAlign { get; init; }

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
    public FusionPivotViewPdfVAlign? VAlign { get; init; }
}

/// <summary>The event argument that holds configuration details for exporting Pivot Table data to PDF.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-pivotview", "PdfExportProperties")]
public sealed class FusionPivotViewPdfExportProperties<TRow>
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
    public FusionPivotViewExcelExportPropertiesExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the Pdf footer.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfFooter? Footer { get; init; }

    /// <summary>Defines the Pdf header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewHierarchyGridPrintMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported Pdf.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the pdf document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewMultiplePdfExport? MultipleExport { get; init; }

    /// <summary>Defines the Pdf orientation.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPageOrientation? PageOrientation { get; init; }

    /// <summary>Defines the Pdf page size.</summary>
    [JsonPropertyName("pageSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfPageSize? PageSize { get; init; }

    /// <summary>Defines the IDs of the Pivot Table instances to be exported to PDF.</summary>
    [JsonPropertyName("pivotTableIds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? PivotTableIds { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfFooter")]
public sealed class FusionPivotViewPdfFooter
{
    /// <summary>Defines the footer contents.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotViewPdfHeaderFooterContent>? Contents { get; init; }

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
public sealed class FusionPivotViewPdfHeader
{
    /// <summary>Defines the header contents.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotViewPdfHeaderFooterContent>? Contents { get; init; }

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
public sealed class FusionPivotViewPdfHeaderFooterContent
{
    /// <summary>Defines the format for customizing page number.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Defines the page number type.</summary>
    [JsonPropertyName("pageNumberType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfPageNumberType? PageNumberType { get; init; }

    /// <summary>Defines the pdf points for drawing line.</summary>
    [JsonPropertyName("points")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfPoints? Points { get; init; }

    /// <summary>Defines the position of the content.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfPosition? Position { get; init; }

    /// <summary>Defines the size of content.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfSize? Size { get; init; }

    /// <summary>Defines the base64 string for image content type.</summary>
    [JsonPropertyName("src")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Src { get; init; }

    /// <summary>Defines the style of content.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfContentStyle? Style { get; init; }

    /// <summary>Defines the content type.</summary>
    [JsonPropertyName("type")]
    public required FusionPivotViewContentType Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfPoints, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfPoints")]
public sealed class FusionPivotViewPdfPoints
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
public sealed class FusionPivotViewPdfPosition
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
public sealed class FusionPivotViewPdfSize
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
public sealed class FusionPivotViewPdfTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfThemeStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfThemeStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfThemeStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfThemeStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfThemeStyle")]
public sealed class FusionPivotViewPdfThemeStyle
{
    /// <summary>Defines the bold of theme style.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

    /// <summary>Defines the borders of theme style.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotViewPdfBorder? Border { get; init; }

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

/// <summary>Defines the report name that used to create, load, rename save and save as current report.</summary>
[Mirrors("@syncfusion/ej2-pivotview", "PivotReportInfo")]
public sealed class FusionPivotViewPivotReportInfo
{
    /// <summary>Defines the current report name after renamed.</summary>
    [JsonPropertyName("newName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NewName { get; init; }

    /// <summary>Defines the report name that used to be renamed.</summary>
    [JsonPropertyName("oldName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OldName { get; init; }
}

/// <summary>A value EJ2 takes or answers as RowInfo, built in C#.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-grids", "RowInfo")]
public sealed class FusionPivotViewRowInfo<TRow>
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
public sealed class FusionPivotViewSelectedCell
{
    /// <summary>EJ2's cellIndexes.</summary>
    [JsonPropertyName("cellIndexes")]
    public required IReadOnlyList<int> CellIndexes { get; init; }

    /// <summary>EJ2's rowIndex.</summary>
    [JsonPropertyName("rowIndex")]
    public required int RowIndex { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewAccumulationLabelPosition>))]
public enum FusionPivotViewAccumulationLabelPosition
{
    /// <summary>EJ2's Inside.</summary>
    [JsonStringEnumMemberName("Inside")]
    Inside,

    /// <summary>EJ2's Outside.</summary>
    [JsonStringEnumMemberName("Outside")]
    Outside,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewAccumulationSelectionMode>))]
public enum FusionPivotViewAccumulationSelectionMode
{
    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewAction>))]
public enum FusionPivotViewAction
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewAdaptiveMode>))]
public enum FusionPivotViewAdaptiveMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewAggregateTemplateType>))]
public enum FusionPivotViewAggregateTemplateType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewAggregateTypes>))]
public enum FusionPivotViewAggregateTypes
{
    /// <summary>EJ2's Avg.</summary>
    [JsonStringEnumMemberName("Avg")]
    Avg,

    /// <summary>EJ2's Count.</summary>
    [JsonStringEnumMemberName("Count")]
    Count,

    /// <summary>EJ2's DifferenceFrom.</summary>
    [JsonStringEnumMemberName("DifferenceFrom")]
    DifferenceFrom,

    /// <summary>EJ2's DistinctCount.</summary>
    [JsonStringEnumMemberName("DistinctCount")]
    DistinctCount,

    /// <summary>EJ2's Index.</summary>
    [JsonStringEnumMemberName("Index")]
    Index,

    /// <summary>EJ2's Max.</summary>
    [JsonStringEnumMemberName("Max")]
    Max,

    /// <summary>EJ2's Median.</summary>
    [JsonStringEnumMemberName("Median")]
    Median,

    /// <summary>EJ2's Min.</summary>
    [JsonStringEnumMemberName("Min")]
    Min,

    /// <summary>EJ2's PercentageOfColumnTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfColumnTotal")]
    PercentageOfColumnTotal,

    /// <summary>EJ2's PercentageOfDifferenceFrom.</summary>
    [JsonStringEnumMemberName("PercentageOfDifferenceFrom")]
    PercentageOfDifferenceFrom,

    /// <summary>EJ2's PercentageOfGrandTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfGrandTotal")]
    PercentageOfGrandTotal,

    /// <summary>EJ2's PercentageOfParentColumnTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfParentColumnTotal")]
    PercentageOfParentColumnTotal,

    /// <summary>EJ2's PercentageOfParentRowTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfParentRowTotal")]
    PercentageOfParentRowTotal,

    /// <summary>EJ2's PercentageOfParentTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfParentTotal")]
    PercentageOfParentTotal,

    /// <summary>EJ2's PercentageOfRowTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfRowTotal")]
    PercentageOfRowTotal,

    /// <summary>EJ2's PopulationStDev.</summary>
    [JsonStringEnumMemberName("PopulationStDev")]
    PopulationStDev,

    /// <summary>EJ2's PopulationVar.</summary>
    [JsonStringEnumMemberName("PopulationVar")]
    PopulationVar,

    /// <summary>EJ2's Product.</summary>
    [JsonStringEnumMemberName("Product")]
    Product,

    /// <summary>EJ2's RunningTotals.</summary>
    [JsonStringEnumMemberName("RunningTotals")]
    RunningTotals,

    /// <summary>EJ2's SampleStDev.</summary>
    [JsonStringEnumMemberName("SampleStDev")]
    SampleStDev,

    /// <summary>EJ2's SampleVar.</summary>
    [JsonStringEnumMemberName("SampleVar")]
    SampleVar,

    /// <summary>EJ2's Sum.</summary>
    [JsonStringEnumMemberName("Sum")]
    Sum,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewAlignment>))]
public enum FusionPivotViewAlignment
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Far.</summary>
    [JsonStringEnumMemberName("Far")]
    Far,

    /// <summary>EJ2's Near.</summary>
    [JsonStringEnumMemberName("Near")]
    Near,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewAnchor>))]
public enum FusionPivotViewAnchor
{
    /// <summary>EJ2's End.</summary>
    [JsonStringEnumMemberName("End")]
    End,

    /// <summary>EJ2's Middle.</summary>
    [JsonStringEnumMemberName("Middle")]
    Middle,

    /// <summary>EJ2's Start.</summary>
    [JsonStringEnumMemberName("Start")]
    Start,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewBeforeExportEventArgsExportType>))]
public enum FusionPivotViewBeforeExportEventArgsExportType
{
    /// <summary>EJ2's CSV.</summary>
    [JsonStringEnumMemberName("CSV")]
    CSV,

    /// <summary>EJ2's JPEG.</summary>
    [JsonStringEnumMemberName("JPEG")]
    JPEG,

    /// <summary>EJ2's PDF.</summary>
    [JsonStringEnumMemberName("PDF")]
    PDF,

    /// <summary>EJ2's PNG.</summary>
    [JsonStringEnumMemberName("PNG")]
    PNG,

    /// <summary>EJ2's Print.</summary>
    [JsonStringEnumMemberName("Print")]
    Print,

    /// <summary>EJ2's SVG.</summary>
    [JsonStringEnumMemberName("SVG")]
    SVG,

    /// <summary>EJ2's XLSX.</summary>
    [JsonStringEnumMemberName("XLSX")]
    XLSX,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewBlobSaveType>))]
public enum FusionPivotViewBlobSaveType
{
    /// <summary>EJ2's application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.</summary>
    [JsonStringEnumMemberName("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet,

    /// <summary>EJ2's text/csv.</summary>
    [JsonStringEnumMemberName("text/csv")]
    TextCsv,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewBorderLineStyle>))]
public enum FusionPivotViewBorderLineStyle
{
    /// <summary>EJ2's Thick.</summary>
    [JsonStringEnumMemberName("Thick")]
    Thick,

    /// <summary>EJ2's Thin.</summary>
    [JsonStringEnumMemberName("Thin")]
    Thin,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewBorderType>))]
public enum FusionPivotViewBorderType
{
    /// <summary>EJ2's Brace.</summary>
    [JsonStringEnumMemberName("Brace")]
    Brace,

    /// <summary>EJ2's CurlyBrace.</summary>
    [JsonStringEnumMemberName("CurlyBrace")]
    CurlyBrace,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's WithoutBorder.</summary>
    [JsonStringEnumMemberName("WithoutBorder")]
    WithoutBorder,

    /// <summary>EJ2's WithoutTopBorder.</summary>
    [JsonStringEnumMemberName("WithoutTopBorder")]
    WithoutTopBorder,

    /// <summary>EJ2's WithoutTopandBottomBorder.</summary>
    [JsonStringEnumMemberName("WithoutTopandBottomBorder")]
    WithoutTopandBottomBorder,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewBoxPlotMode>))]
public enum FusionPivotViewBoxPlotMode
{
    /// <summary>EJ2's Exclusive.</summary>
    [JsonStringEnumMemberName("Exclusive")]
    Exclusive,

    /// <summary>EJ2's Inclusive.</summary>
    [JsonStringEnumMemberName("Inclusive")]
    Inclusive,

    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewCellSelectionMode>))]
public enum FusionPivotViewCellSelectionMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewChartDrawType>))]
public enum FusionPivotViewChartDrawType
{
    /// <summary>EJ2's Area.</summary>
    [JsonStringEnumMemberName("Area")]
    Area,

    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's RangeColumn.</summary>
    [JsonStringEnumMemberName("RangeColumn")]
    RangeColumn,

    /// <summary>EJ2's Scatter.</summary>
    [JsonStringEnumMemberName("Scatter")]
    Scatter,

    /// <summary>EJ2's Spline.</summary>
    [JsonStringEnumMemberName("Spline")]
    Spline,

    /// <summary>EJ2's SplineArea.</summary>
    [JsonStringEnumMemberName("SplineArea")]
    SplineArea,

    /// <summary>EJ2's StackingArea.</summary>
    [JsonStringEnumMemberName("StackingArea")]
    StackingArea,

    /// <summary>EJ2's StackingColumn.</summary>
    [JsonStringEnumMemberName("StackingColumn")]
    StackingColumn,

    /// <summary>EJ2's StackingLine.</summary>
    [JsonStringEnumMemberName("StackingLine")]
    StackingLine,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewChartSelectionMode>))]
public enum FusionPivotViewChartSelectionMode
{
    /// <summary>EJ2's Cluster.</summary>
    [JsonStringEnumMemberName("Cluster")]
    Cluster,

    /// <summary>EJ2's DragX.</summary>
    [JsonStringEnumMemberName("DragX")]
    DragX,

    /// <summary>EJ2's DragXY.</summary>
    [JsonStringEnumMemberName("DragXY")]
    DragXY,

    /// <summary>EJ2's DragY.</summary>
    [JsonStringEnumMemberName("DragY")]
    DragY,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,

    /// <summary>EJ2's Series.</summary>
    [JsonStringEnumMemberName("Series")]
    Series,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewChartShape>))]
public enum FusionPivotViewChartShape
{
    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Cross.</summary>
    [JsonStringEnumMemberName("Cross")]
    Cross,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's HorizontalLine.</summary>
    [JsonStringEnumMemberName("HorizontalLine")]
    HorizontalLine,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's InvertedTriangle.</summary>
    [JsonStringEnumMemberName("InvertedTriangle")]
    InvertedTriangle,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Pentagon.</summary>
    [JsonStringEnumMemberName("Pentagon")]
    Pentagon,

    /// <summary>EJ2's Plus.</summary>
    [JsonStringEnumMemberName("Plus")]
    Plus,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Star.</summary>
    [JsonStringEnumMemberName("Star")]
    Star,

    /// <summary>EJ2's Triangle.</summary>
    [JsonStringEnumMemberName("Triangle")]
    Triangle,

    /// <summary>EJ2's VerticalLine.</summary>
    [JsonStringEnumMemberName("VerticalLine")]
    VerticalLine,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewChartTheme>))]
public enum FusionPivotViewChartTheme
{
    /// <summary>EJ2's Bootstrap.</summary>
    [JsonStringEnumMemberName("Bootstrap")]
    Bootstrap,

    /// <summary>EJ2's Bootstrap4.</summary>
    [JsonStringEnumMemberName("Bootstrap4")]
    Bootstrap4,

    /// <summary>EJ2's Bootstrap5.</summary>
    [JsonStringEnumMemberName("Bootstrap5")]
    Bootstrap5,

    /// <summary>EJ2's Bootstrap5Dark.</summary>
    [JsonStringEnumMemberName("Bootstrap5Dark")]
    Bootstrap5Dark,

    /// <summary>EJ2's BootstrapDark.</summary>
    [JsonStringEnumMemberName("BootstrapDark")]
    BootstrapDark,

    /// <summary>EJ2's Fabric.</summary>
    [JsonStringEnumMemberName("Fabric")]
    Fabric,

    /// <summary>EJ2's FabricDark.</summary>
    [JsonStringEnumMemberName("FabricDark")]
    FabricDark,

    /// <summary>EJ2's Fluent.</summary>
    [JsonStringEnumMemberName("Fluent")]
    Fluent,

    /// <summary>EJ2's Fluent2.</summary>
    [JsonStringEnumMemberName("Fluent2")]
    Fluent2,

    /// <summary>EJ2's Fluent2Dark.</summary>
    [JsonStringEnumMemberName("Fluent2Dark")]
    Fluent2Dark,

    /// <summary>EJ2's Fluent2HighContrast.</summary>
    [JsonStringEnumMemberName("Fluent2HighContrast")]
    Fluent2HighContrast,

    /// <summary>EJ2's FluentDark.</summary>
    [JsonStringEnumMemberName("FluentDark")]
    FluentDark,

    /// <summary>EJ2's HighContrast.</summary>
    [JsonStringEnumMemberName("HighContrast")]
    HighContrast,

    /// <summary>EJ2's HighContrastLight.</summary>
    [JsonStringEnumMemberName("HighContrastLight")]
    HighContrastLight,

    /// <summary>EJ2's Material.</summary>
    [JsonStringEnumMemberName("Material")]
    Material,

    /// <summary>EJ2's Material3.</summary>
    [JsonStringEnumMemberName("Material3")]
    Material3,

    /// <summary>EJ2's Material3Dark.</summary>
    [JsonStringEnumMemberName("Material3Dark")]
    Material3Dark,

    /// <summary>EJ2's MaterialDark.</summary>
    [JsonStringEnumMemberName("MaterialDark")]
    MaterialDark,

    /// <summary>EJ2's Tailwind.</summary>
    [JsonStringEnumMemberName("Tailwind")]
    Tailwind,

    /// <summary>EJ2's Tailwind3.</summary>
    [JsonStringEnumMemberName("Tailwind3")]
    Tailwind3,

    /// <summary>EJ2's Tailwind3Dark.</summary>
    [JsonStringEnumMemberName("Tailwind3Dark")]
    Tailwind3Dark,

    /// <summary>EJ2's TailwindDark.</summary>
    [JsonStringEnumMemberName("TailwindDark")]
    TailwindDark,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewChartType>))]
public enum FusionPivotViewChartType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewCheckboxSelectionType>))]
public enum FusionPivotViewCheckboxSelectionType
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's ResetOnRowClick.</summary>
    [JsonStringEnumMemberName("ResetOnRowClick")]
    ResetOnRowClick,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewClipMode>))]
public enum FusionPivotViewClipMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewColumnMenuItems>))]
public enum FusionPivotViewColumnMenuItems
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewColumnQueryModeType>))]
public enum FusionPivotViewColumnQueryModeType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewCommandButtonType>))]
public enum FusionPivotViewCommandButtonType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewCondition>))]
public enum FusionPivotViewCondition
{
    /// <summary>EJ2's Between.</summary>
    [JsonStringEnumMemberName("Between")]
    Between,

    /// <summary>EJ2's Equals.</summary>
    [JsonStringEnumMemberName("Equals")]
    Equals,

    /// <summary>EJ2's GreaterThan.</summary>
    [JsonStringEnumMemberName("GreaterThan")]
    GreaterThan,

    /// <summary>EJ2's GreaterThanOrEqualTo.</summary>
    [JsonStringEnumMemberName("GreaterThanOrEqualTo")]
    GreaterThanOrEqualTo,

    /// <summary>EJ2's LessThan.</summary>
    [JsonStringEnumMemberName("LessThan")]
    LessThan,

    /// <summary>EJ2's LessThanOrEqualTo.</summary>
    [JsonStringEnumMemberName("LessThanOrEqualTo")]
    LessThanOrEqualTo,

    /// <summary>EJ2's NotBetween.</summary>
    [JsonStringEnumMemberName("NotBetween")]
    NotBetween,

    /// <summary>EJ2's NotEquals.</summary>
    [JsonStringEnumMemberName("NotEquals")]
    NotEquals,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewConnectorType>))]
public enum FusionPivotViewConnectorType
{
    /// <summary>EJ2's Curve.</summary>
    [JsonStringEnumMemberName("Curve")]
    Curve,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewContentType>))]
public enum FusionPivotViewContentType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewCsvLineSeparator>))]
public enum FusionPivotViewCsvLineSeparator
{
    /// <summary>EJ2's CR.</summary>
    [JsonStringEnumMemberName("CR")]
    CR,

    /// <summary>EJ2's CRLF.</summary>
    [JsonStringEnumMemberName("CRLF")]
    CRLF,

    /// <summary>EJ2's LF.</summary>
    [JsonStringEnumMemberName("LF")]
    LF,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewDataLabelIntersectAction>))]
public enum FusionPivotViewDataLabelIntersectAction
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Rotate90.</summary>
    [JsonStringEnumMemberName("Rotate90")]
    Rotate90,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewDataSourceType>))]
public enum FusionPivotViewDataSourceType
{
    /// <summary>EJ2's CSV.</summary>
    [JsonStringEnumMemberName("CSV")]
    CSV,

    /// <summary>EJ2's JSON.</summary>
    [JsonStringEnumMemberName("JSON")]
    JSON,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewDialogEffect>))]
public enum FusionPivotViewDialogEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewDisplayMode>))]
public enum FusionPivotViewDisplayMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewEdgeLabelPlacement>))]
public enum FusionPivotViewEdgeLabelPlacement
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Shift.</summary>
    [JsonStringEnumMemberName("Shift")]
    Shift,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewEditMode>))]
public enum FusionPivotViewEditMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewEmptyPointMode>))]
public enum FusionPivotViewEmptyPointMode
{
    /// <summary>EJ2's Average.</summary>
    [JsonStringEnumMemberName("Average")]
    Average,

    /// <summary>EJ2's Drop.</summary>
    [JsonStringEnumMemberName("Drop")]
    Drop,

    /// <summary>EJ2's Gap.</summary>
    [JsonStringEnumMemberName("Gap")]
    Gap,

    /// <summary>EJ2's Zero.</summary>
    [JsonStringEnumMemberName("Zero")]
    Zero,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewErrorBarDirection>))]
public enum FusionPivotViewErrorBarDirection
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Minus.</summary>
    [JsonStringEnumMemberName("Minus")]
    Minus,

    /// <summary>EJ2's Plus.</summary>
    [JsonStringEnumMemberName("Plus")]
    Plus,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewErrorBarMode>))]
public enum FusionPivotViewErrorBarMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewErrorBarType>))]
public enum FusionPivotViewErrorBarType
{
    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Fixed.</summary>
    [JsonStringEnumMemberName("Fixed")]
    Fixed,

    /// <summary>EJ2's Percentage.</summary>
    [JsonStringEnumMemberName("Percentage")]
    Percentage,

    /// <summary>EJ2's StandardDeviation.</summary>
    [JsonStringEnumMemberName("StandardDeviation")]
    StandardDeviation,

    /// <summary>EJ2's StandardError.</summary>
    [JsonStringEnumMemberName("StandardError")]
    StandardError,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewExcelBorderLineStyle>))]
public enum FusionPivotViewExcelBorderLineStyle
{
    /// <summary>EJ2's thick.</summary>
    [JsonStringEnumMemberName("thick")]
    Thick,

    /// <summary>EJ2's thin.</summary>
    [JsonStringEnumMemberName("thin")]
    Thin,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewExcelExportPropertiesExportType>))]
public enum FusionPivotViewExcelExportPropertiesExportType
{
    /// <summary>EJ2's AllPages.</summary>
    [JsonStringEnumMemberName("AllPages")]
    AllPages,

    /// <summary>EJ2's CurrentPage.</summary>
    [JsonStringEnumMemberName("CurrentPage")]
    CurrentPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewExcelHAlign>))]
public enum FusionPivotViewExcelHAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewExcelVAlign>))]
public enum FusionPivotViewExcelVAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewExportView>))]
public enum FusionPivotViewExportView
{
    /// <summary>EJ2's Chart.</summary>
    [JsonStringEnumMemberName("Chart")]
    Chart,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewFilterBarMode>))]
public enum FusionPivotViewFilterBarMode
{
    /// <summary>EJ2's Immediate.</summary>
    [JsonStringEnumMemberName("Immediate")]
    Immediate,

    /// <summary>EJ2's OnEnter.</summary>
    [JsonStringEnumMemberName("OnEnter")]
    OnEnter,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewFilterFilterType>))]
public enum FusionPivotViewFilterFilterType
{
    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's Exclude.</summary>
    [JsonStringEnumMemberName("Exclude")]
    Exclude,

    /// <summary>EJ2's Include.</summary>
    [JsonStringEnumMemberName("Include")]
    Include,

    /// <summary>EJ2's Label.</summary>
    [JsonStringEnumMemberName("Label")]
    Label,

    /// <summary>EJ2's Number.</summary>
    [JsonStringEnumMemberName("Number")]
    Number,

    /// <summary>EJ2's Value.</summary>
    [JsonStringEnumMemberName("Value")]
    Value,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewFilterSettingsFilterType>))]
public enum FusionPivotViewFilterSettingsFilterType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewFreeze>))]
public enum FusionPivotViewFreeze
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGetFrozenMode>))]
public enum FusionPivotViewGetFrozenMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGrandTotalsPosition>))]
public enum FusionPivotViewGrandTotalsPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGridContextMenuItems>))]
public enum FusionPivotViewGridContextMenuItems
{
    /// <summary>EJ2's Area.</summary>
    [JsonStringEnumMemberName("Area")]
    Area,

    /// <summary>EJ2's AutoFit.</summary>
    [JsonStringEnumMemberName("AutoFit")]
    AutoFit,

    /// <summary>EJ2's AutoFitAll.</summary>
    [JsonStringEnumMemberName("AutoFitAll")]
    AutoFitAll,

    /// <summary>EJ2's Bar.</summary>
    [JsonStringEnumMemberName("Bar")]
    Bar,

    /// <summary>EJ2's Cancel.</summary>
    [JsonStringEnumMemberName("Cancel")]
    Cancel,

    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Copy.</summary>
    [JsonStringEnumMemberName("Copy")]
    Copy,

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

    /// <summary>EJ2's Group.</summary>
    [JsonStringEnumMemberName("Group")]
    Group,

    /// <summary>EJ2's LastPage.</summary>
    [JsonStringEnumMemberName("LastPage")]
    LastPage,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's NextPage.</summary>
    [JsonStringEnumMemberName("NextPage")]
    NextPage,

    /// <summary>EJ2's PdfExport.</summary>
    [JsonStringEnumMemberName("PdfExport")]
    PdfExport,

    /// <summary>EJ2's Pie.</summary>
    [JsonStringEnumMemberName("Pie")]
    Pie,

    /// <summary>EJ2's PinRow.</summary>
    [JsonStringEnumMemberName("PinRow")]
    PinRow,

    /// <summary>EJ2's PrevPage.</summary>
    [JsonStringEnumMemberName("PrevPage")]
    PrevPage,

    /// <summary>EJ2's Save.</summary>
    [JsonStringEnumMemberName("Save")]
    Save,

    /// <summary>EJ2's Scatter.</summary>
    [JsonStringEnumMemberName("Scatter")]
    Scatter,

    /// <summary>EJ2's SortAscending.</summary>
    [JsonStringEnumMemberName("SortAscending")]
    SortAscending,

    /// <summary>EJ2's SortDescending.</summary>
    [JsonStringEnumMemberName("SortDescending")]
    SortDescending,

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

    /// <summary>EJ2's Ungroup.</summary>
    [JsonStringEnumMemberName("Ungroup")]
    Ungroup,

    /// <summary>EJ2's UnpinRow.</summary>
    [JsonStringEnumMemberName("UnpinRow")]
    UnpinRow,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGridLayout>))]
public enum FusionPivotViewGridLayout
{
    /// <summary>EJ2's Compact.</summary>
    [JsonStringEnumMemberName("Compact")]
    Compact,

    /// <summary>EJ2's Tabular.</summary>
    [JsonStringEnumMemberName("Tabular")]
    Tabular,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGridLine>))]
public enum FusionPivotViewGridLine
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGridSettingsContextMenuItems>))]
public enum FusionPivotViewGridSettingsContextMenuItems
{
    /// <summary>EJ2's Aggregate.</summary>
    [JsonStringEnumMemberName("Aggregate")]
    Aggregate,

    /// <summary>EJ2's CalculatedField.</summary>
    [JsonStringEnumMemberName("CalculatedField")]
    CalculatedField,

    /// <summary>EJ2's Collapse.</summary>
    [JsonStringEnumMemberName("Collapse")]
    Collapse,

    /// <summary>EJ2's Csv Export.</summary>
    [JsonStringEnumMemberName("Csv Export")]
    CsvExport,

    /// <summary>EJ2's Drillthrough.</summary>
    [JsonStringEnumMemberName("Drillthrough")]
    Drillthrough,

    /// <summary>EJ2's Excel Export.</summary>
    [JsonStringEnumMemberName("Excel Export")]
    ExcelExport,

    /// <summary>EJ2's Expand.</summary>
    [JsonStringEnumMemberName("Expand")]
    Expand,

    /// <summary>EJ2's Pdf Export.</summary>
    [JsonStringEnumMemberName("Pdf Export")]
    PdfExport,

    /// <summary>EJ2's Sort Ascending.</summary>
    [JsonStringEnumMemberName("Sort Ascending")]
    SortAscending,

    /// <summary>EJ2's Sort Descending.</summary>
    [JsonStringEnumMemberName("Sort Descending")]
    SortDescending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGroupInterval>))]
public enum FusionPivotViewGroupInterval
{
    /// <summary>EJ2's Days.</summary>
    [JsonStringEnumMemberName("Days")]
    Days,

    /// <summary>EJ2's Hours.</summary>
    [JsonStringEnumMemberName("Hours")]
    Hours,

    /// <summary>EJ2's Minutes.</summary>
    [JsonStringEnumMemberName("Minutes")]
    Minutes,

    /// <summary>EJ2's Months.</summary>
    [JsonStringEnumMemberName("Months")]
    Months,

    /// <summary>EJ2's QuarterYear.</summary>
    [JsonStringEnumMemberName("QuarterYear")]
    QuarterYear,

    /// <summary>EJ2's Quarters.</summary>
    [JsonStringEnumMemberName("Quarters")]
    Quarters,

    /// <summary>EJ2's Seconds.</summary>
    [JsonStringEnumMemberName("Seconds")]
    Seconds,

    /// <summary>EJ2's Years.</summary>
    [JsonStringEnumMemberName("Years")]
    Years,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGroupModes>))]
public enum FusionPivotViewGroupModes
{
    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,

    /// <summary>EJ2's Value.</summary>
    [JsonStringEnumMemberName("Value")]
    Value,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewGroupType>))]
public enum FusionPivotViewGroupType
{
    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's Number.</summary>
    [JsonStringEnumMemberName("Number")]
    Number,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewHierarchyGridPrintMode>))]
public enum FusionPivotViewHierarchyGridPrintMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewIconPosition>))]
public enum FusionPivotViewIconPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewIndicatorType>))]
public enum FusionPivotViewIndicatorType
{
    /// <summary>EJ2's Shimmer.</summary>
    [JsonStringEnumMemberName("Shimmer")]
    Shimmer,

    /// <summary>EJ2's Spinner.</summary>
    [JsonStringEnumMemberName("Spinner")]
    Spinner,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewItemAlign>))]
public enum FusionPivotViewItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewItemType>))]
public enum FusionPivotViewItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLabelIntersectAction>))]
public enum FusionPivotViewLabelIntersectAction
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's MultipleRows.</summary>
    [JsonStringEnumMemberName("MultipleRows")]
    MultipleRows,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Rotate45.</summary>
    [JsonStringEnumMemberName("Rotate45")]
    Rotate45,

    /// <summary>EJ2's Rotate90.</summary>
    [JsonStringEnumMemberName("Rotate90")]
    Rotate90,

    /// <summary>EJ2's Trim.</summary>
    [JsonStringEnumMemberName("Trim")]
    Trim,

    /// <summary>EJ2's Wrap.</summary>
    [JsonStringEnumMemberName("Wrap")]
    Wrap,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLabelOverflow>))]
public enum FusionPivotViewLabelOverflow
{
    /// <summary>EJ2's Clip.</summary>
    [JsonStringEnumMemberName("Clip")]
    Clip,

    /// <summary>EJ2's Ellipsis.</summary>
    [JsonStringEnumMemberName("Ellipsis")]
    Ellipsis,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLabelPlacement>))]
public enum FusionPivotViewLabelPlacement
{
    /// <summary>EJ2's BetweenTicks.</summary>
    [JsonStringEnumMemberName("BetweenTicks")]
    BetweenTicks,

    /// <summary>EJ2's OnTicks.</summary>
    [JsonStringEnumMemberName("OnTicks")]
    OnTicks,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLabelPosition>))]
public enum FusionPivotViewLabelPosition
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Middle.</summary>
    [JsonStringEnumMemberName("Middle")]
    Middle,

    /// <summary>EJ2's Outer.</summary>
    [JsonStringEnumMemberName("Outer")]
    Outer,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLegendLayout>))]
public enum FusionPivotViewLegendLayout
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLegendMode>))]
public enum FusionPivotViewLegendMode
{
    /// <summary>EJ2's Gradient.</summary>
    [JsonStringEnumMemberName("Gradient")]
    Gradient,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,

    /// <summary>EJ2's Range.</summary>
    [JsonStringEnumMemberName("Range")]
    Range,

    /// <summary>EJ2's Series.</summary>
    [JsonStringEnumMemberName("Series")]
    Series,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLegendPosition>))]
public enum FusionPivotViewLegendPosition
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLegendShape>))]
public enum FusionPivotViewLegendShape
{
    /// <summary>EJ2's ActualRect.</summary>
    [JsonStringEnumMemberName("ActualRect")]
    ActualRect,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Cross.</summary>
    [JsonStringEnumMemberName("Cross")]
    Cross,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's HorizontalLine.</summary>
    [JsonStringEnumMemberName("HorizontalLine")]
    HorizontalLine,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's InvertedTriangle.</summary>
    [JsonStringEnumMemberName("InvertedTriangle")]
    InvertedTriangle,

    /// <summary>EJ2's Multiply.</summary>
    [JsonStringEnumMemberName("Multiply")]
    Multiply,

    /// <summary>EJ2's Pentagon.</summary>
    [JsonStringEnumMemberName("Pentagon")]
    Pentagon,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's SeriesType.</summary>
    [JsonStringEnumMemberName("SeriesType")]
    SeriesType,

    /// <summary>EJ2's TargetRect.</summary>
    [JsonStringEnumMemberName("TargetRect")]
    TargetRect,

    /// <summary>EJ2's Triangle.</summary>
    [JsonStringEnumMemberName("Triangle")]
    Triangle,

    /// <summary>EJ2's VerticalLine.</summary>
    [JsonStringEnumMemberName("VerticalLine")]
    VerticalLine,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLegendTitlePosition>))]
public enum FusionPivotViewLegendTitlePosition
{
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewLineType>))]
public enum FusionPivotViewLineType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewMenuEffect>))]
public enum FusionPivotViewMenuEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewMenuOpenType>))]
public enum FusionPivotViewMenuOpenType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewMultipleAxisMode>))]
public enum FusionPivotViewMultipleAxisMode
{
    /// <summary>EJ2's Combined.</summary>
    [JsonStringEnumMemberName("Combined")]
    Combined,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,

    /// <summary>EJ2's Stacked.</summary>
    [JsonStringEnumMemberName("Stacked")]
    Stacked,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewMultipleExportType>))]
public enum FusionPivotViewMultipleExportType
{
    /// <summary>EJ2's AppendToSheet.</summary>
    [JsonStringEnumMemberName("AppendToSheet")]
    AppendToSheet,

    /// <summary>EJ2's NewSheet.</summary>
    [JsonStringEnumMemberName("NewSheet")]
    NewSheet,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewMultiplePdfExportType>))]
public enum FusionPivotViewMultiplePdfExportType
{
    /// <summary>EJ2's AppendToPage.</summary>
    [JsonStringEnumMemberName("AppendToPage")]
    AppendToPage,

    /// <summary>EJ2's NewPage.</summary>
    [JsonStringEnumMemberName("NewPage")]
    NewPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewOperators>))]
public enum FusionPivotViewOperators
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's AfterOrEqualTo.</summary>
    [JsonStringEnumMemberName("AfterOrEqualTo")]
    AfterOrEqualTo,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,

    /// <summary>EJ2's BeforeOrEqualTo.</summary>
    [JsonStringEnumMemberName("BeforeOrEqualTo")]
    BeforeOrEqualTo,

    /// <summary>EJ2's BeginWith.</summary>
    [JsonStringEnumMemberName("BeginWith")]
    BeginWith,

    /// <summary>EJ2's Between.</summary>
    [JsonStringEnumMemberName("Between")]
    Between,

    /// <summary>EJ2's Contains.</summary>
    [JsonStringEnumMemberName("Contains")]
    Contains,

    /// <summary>EJ2's DoesNotBeginWith.</summary>
    [JsonStringEnumMemberName("DoesNotBeginWith")]
    DoesNotBeginWith,

    /// <summary>EJ2's DoesNotContains.</summary>
    [JsonStringEnumMemberName("DoesNotContains")]
    DoesNotContains,

    /// <summary>EJ2's DoesNotEndsWith.</summary>
    [JsonStringEnumMemberName("DoesNotEndsWith")]
    DoesNotEndsWith,

    /// <summary>EJ2's DoesNotEquals.</summary>
    [JsonStringEnumMemberName("DoesNotEquals")]
    DoesNotEquals,

    /// <summary>EJ2's EndsWith.</summary>
    [JsonStringEnumMemberName("EndsWith")]
    EndsWith,

    /// <summary>EJ2's Equals.</summary>
    [JsonStringEnumMemberName("Equals")]
    Equals,

    /// <summary>EJ2's GreaterThan.</summary>
    [JsonStringEnumMemberName("GreaterThan")]
    GreaterThan,

    /// <summary>EJ2's GreaterThanOrEqualTo.</summary>
    [JsonStringEnumMemberName("GreaterThanOrEqualTo")]
    GreaterThanOrEqualTo,

    /// <summary>EJ2's LessThan.</summary>
    [JsonStringEnumMemberName("LessThan")]
    LessThan,

    /// <summary>EJ2's LessThanOrEqualTo.</summary>
    [JsonStringEnumMemberName("LessThanOrEqualTo")]
    LessThanOrEqualTo,

    /// <summary>EJ2's NotBetween.</summary>
    [JsonStringEnumMemberName("NotBetween")]
    NotBetween,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewOverflowMode>))]
public enum FusionPivotViewOverflowMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewOverflowOption>))]
public enum FusionPivotViewOverflowOption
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPageOrientation>))]
public enum FusionPivotViewPageOrientation
{
    /// <summary>EJ2's Landscape.</summary>
    [JsonStringEnumMemberName("Landscape")]
    Landscape,

    /// <summary>EJ2's Portrait.</summary>
    [JsonStringEnumMemberName("Portrait")]
    Portrait,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPdfBorderStyle>))]
public enum FusionPivotViewPdfBorderStyle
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPdfHAlign>))]
public enum FusionPivotViewPdfHAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPdfPageNumberType>))]
public enum FusionPivotViewPdfPageNumberType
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

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionPivotViewPdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPdfPageSize>))]
public enum FusionPivotViewPdfPageSize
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
public enum FusionPivotViewPdfTextAlignment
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
public enum FusionPivotViewPdfTextDirection
{
    /// <summary>EJ2's 1.</summary>
    LeftToRight = 1,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 2.</summary>
    RightToLeft = 2,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPdfVAlign>))]
public enum FusionPivotViewPdfVAlign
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
public enum FusionPivotViewPdfVerticalAlignment
{
    /// <summary>EJ2's 2.</summary>
    Bottom = 2,

    /// <summary>EJ2's 1.</summary>
    Middle = 1,

    /// <summary>EJ2's 0.</summary>
    Top = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPivotExportType>))]
public enum FusionPivotViewPivotExportType
{
    /// <summary>EJ2's CSV.</summary>
    [JsonStringEnumMemberName("CSV")]
    CSV,

    /// <summary>EJ2's Excel.</summary>
    [JsonStringEnumMemberName("Excel")]
    Excel,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPivotSeriesChartSeriesType>))]
public enum FusionPivotViewPivotSeriesChartSeriesType
{
    /// <summary>EJ2's Area.</summary>
    [JsonStringEnumMemberName("Area")]
    Area,

    /// <summary>EJ2's Bar.</summary>
    [JsonStringEnumMemberName("Bar")]
    Bar,

    /// <summary>EJ2's Bubble.</summary>
    [JsonStringEnumMemberName("Bubble")]
    Bubble,

    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Doughnut.</summary>
    [JsonStringEnumMemberName("Doughnut")]
    Doughnut,

    /// <summary>EJ2's Funnel.</summary>
    [JsonStringEnumMemberName("Funnel")]
    Funnel,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's Pareto.</summary>
    [JsonStringEnumMemberName("Pareto")]
    Pareto,

    /// <summary>EJ2's Pie.</summary>
    [JsonStringEnumMemberName("Pie")]
    Pie,

    /// <summary>EJ2's Polar.</summary>
    [JsonStringEnumMemberName("Polar")]
    Polar,

    /// <summary>EJ2's Pyramid.</summary>
    [JsonStringEnumMemberName("Pyramid")]
    Pyramid,

    /// <summary>EJ2's Radar.</summary>
    [JsonStringEnumMemberName("Radar")]
    Radar,

    /// <summary>EJ2's Scatter.</summary>
    [JsonStringEnumMemberName("Scatter")]
    Scatter,

    /// <summary>EJ2's Spline.</summary>
    [JsonStringEnumMemberName("Spline")]
    Spline,

    /// <summary>EJ2's SplineArea.</summary>
    [JsonStringEnumMemberName("SplineArea")]
    SplineArea,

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

    /// <summary>EJ2's StepArea.</summary>
    [JsonStringEnumMemberName("StepArea")]
    StepArea,

    /// <summary>EJ2's StepLine.</summary>
    [JsonStringEnumMemberName("StepLine")]
    StepLine,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewProviderType>))]
public enum FusionPivotViewProviderType
{
    /// <summary>EJ2's Relational.</summary>
    [JsonStringEnumMemberName("Relational")]
    Relational,

    /// <summary>EJ2's SSAS.</summary>
    [JsonStringEnumMemberName("SSAS")]
    SSAS,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewPyramidModes>))]
public enum FusionPivotViewPyramidModes
{
    /// <summary>EJ2's Linear.</summary>
    [JsonStringEnumMemberName("Linear")]
    Linear,

    /// <summary>EJ2's Surface.</summary>
    [JsonStringEnumMemberName("Surface")]
    Surface,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewRenderMode>))]
public enum FusionPivotViewRenderMode
{
    /// <summary>EJ2's Local.</summary>
    [JsonStringEnumMemberName("Local")]
    Local,

    /// <summary>EJ2's Server.</summary>
    [JsonStringEnumMemberName("Server")]
    Server,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewResizeHandles>))]
public enum FusionPivotViewResizeHandles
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewResizeMode>))]
public enum FusionPivotViewResizeMode
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewRowRenderingDirection>))]
public enum FusionPivotViewRowRenderingDirection
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSegment>))]
public enum FusionPivotViewSegment
{
    /// <summary>EJ2's X.</summary>
    [JsonStringEnumMemberName("X")]
    X,

    /// <summary>EJ2's Y.</summary>
    [JsonStringEnumMemberName("Y")]
    Y,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSelectionMode>))]
public enum FusionPivotViewSelectionMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSelectionPattern>))]
public enum FusionPivotViewSelectionPattern
{
    /// <summary>EJ2's Box.</summary>
    [JsonStringEnumMemberName("Box")]
    Box,

    /// <summary>EJ2's Bubble.</summary>
    [JsonStringEnumMemberName("Bubble")]
    Bubble,

    /// <summary>EJ2's Chessboard.</summary>
    [JsonStringEnumMemberName("Chessboard")]
    Chessboard,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Crosshatch.</summary>
    [JsonStringEnumMemberName("Crosshatch")]
    Crosshatch,

    /// <summary>EJ2's DiagonalBackward.</summary>
    [JsonStringEnumMemberName("DiagonalBackward")]
    DiagonalBackward,

    /// <summary>EJ2's DiagonalForward.</summary>
    [JsonStringEnumMemberName("DiagonalForward")]
    DiagonalForward,

    /// <summary>EJ2's Dots.</summary>
    [JsonStringEnumMemberName("Dots")]
    Dots,

    /// <summary>EJ2's Grid.</summary>
    [JsonStringEnumMemberName("Grid")]
    Grid,

    /// <summary>EJ2's HorizontalDash.</summary>
    [JsonStringEnumMemberName("HorizontalDash")]
    HorizontalDash,

    /// <summary>EJ2's HorizontalStripe.</summary>
    [JsonStringEnumMemberName("HorizontalStripe")]
    HorizontalStripe,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Pacman.</summary>
    [JsonStringEnumMemberName("Pacman")]
    Pacman,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Star.</summary>
    [JsonStringEnumMemberName("Star")]
    Star,

    /// <summary>EJ2's Tile.</summary>
    [JsonStringEnumMemberName("Tile")]
    Tile,

    /// <summary>EJ2's Triangle.</summary>
    [JsonStringEnumMemberName("Triangle")]
    Triangle,

    /// <summary>EJ2's Turquoise.</summary>
    [JsonStringEnumMemberName("Turquoise")]
    Turquoise,

    /// <summary>EJ2's VerticalDash.</summary>
    [JsonStringEnumMemberName("VerticalDash")]
    VerticalDash,

    /// <summary>EJ2's VerticalStripe.</summary>
    [JsonStringEnumMemberName("VerticalStripe")]
    VerticalStripe,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSelectionType>))]
public enum FusionPivotViewSelectionType
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSeriesChartSeriesType>))]
public enum FusionPivotViewSeriesChartSeriesType
{
    /// <summary>EJ2's Area.</summary>
    [JsonStringEnumMemberName("Area")]
    Area,

    /// <summary>EJ2's Bar.</summary>
    [JsonStringEnumMemberName("Bar")]
    Bar,

    /// <summary>EJ2's BoxAndWhisker.</summary>
    [JsonStringEnumMemberName("BoxAndWhisker")]
    BoxAndWhisker,

    /// <summary>EJ2's Bubble.</summary>
    [JsonStringEnumMemberName("Bubble")]
    Bubble,

    /// <summary>EJ2's Candle.</summary>
    [JsonStringEnumMemberName("Candle")]
    Candle,

    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Hilo.</summary>
    [JsonStringEnumMemberName("Hilo")]
    Hilo,

    /// <summary>EJ2's HiloOpenClose.</summary>
    [JsonStringEnumMemberName("HiloOpenClose")]
    HiloOpenClose,

    /// <summary>EJ2's Histogram.</summary>
    [JsonStringEnumMemberName("Histogram")]
    Histogram,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's MultiColoredArea.</summary>
    [JsonStringEnumMemberName("MultiColoredArea")]
    MultiColoredArea,

    /// <summary>EJ2's MultiColoredLine.</summary>
    [JsonStringEnumMemberName("MultiColoredLine")]
    MultiColoredLine,

    /// <summary>EJ2's Pareto.</summary>
    [JsonStringEnumMemberName("Pareto")]
    Pareto,

    /// <summary>EJ2's Polar.</summary>
    [JsonStringEnumMemberName("Polar")]
    Polar,

    /// <summary>EJ2's Radar.</summary>
    [JsonStringEnumMemberName("Radar")]
    Radar,

    /// <summary>EJ2's RangeArea.</summary>
    [JsonStringEnumMemberName("RangeArea")]
    RangeArea,

    /// <summary>EJ2's RangeColumn.</summary>
    [JsonStringEnumMemberName("RangeColumn")]
    RangeColumn,

    /// <summary>EJ2's RangeStepArea.</summary>
    [JsonStringEnumMemberName("RangeStepArea")]
    RangeStepArea,

    /// <summary>EJ2's Scatter.</summary>
    [JsonStringEnumMemberName("Scatter")]
    Scatter,

    /// <summary>EJ2's Spline.</summary>
    [JsonStringEnumMemberName("Spline")]
    Spline,

    /// <summary>EJ2's SplineArea.</summary>
    [JsonStringEnumMemberName("SplineArea")]
    SplineArea,

    /// <summary>EJ2's SplineRangeArea.</summary>
    [JsonStringEnumMemberName("SplineRangeArea")]
    SplineRangeArea,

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

    /// <summary>EJ2's StackingStepArea.</summary>
    [JsonStringEnumMemberName("StackingStepArea")]
    StackingStepArea,

    /// <summary>EJ2's StepArea.</summary>
    [JsonStringEnumMemberName("StepArea")]
    StepArea,

    /// <summary>EJ2's StepLine.</summary>
    [JsonStringEnumMemberName("StepLine")]
    StepLine,

    /// <summary>EJ2's Waterfall.</summary>
    [JsonStringEnumMemberName("Waterfall")]
    Waterfall,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewShapeType>))]
public enum FusionPivotViewShapeType
{
    /// <summary>EJ2's Cylinder.</summary>
    [JsonStringEnumMemberName("Cylinder")]
    Cylinder,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSizeType>))]
public enum FusionPivotViewSizeType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Days.</summary>
    [JsonStringEnumMemberName("Days")]
    Days,

    /// <summary>EJ2's Hours.</summary>
    [JsonStringEnumMemberName("Hours")]
    Hours,

    /// <summary>EJ2's Minutes.</summary>
    [JsonStringEnumMemberName("Minutes")]
    Minutes,

    /// <summary>EJ2's Months.</summary>
    [JsonStringEnumMemberName("Months")]
    Months,

    /// <summary>EJ2's Pixel.</summary>
    [JsonStringEnumMemberName("Pixel")]
    Pixel,

    /// <summary>EJ2's Seconds.</summary>
    [JsonStringEnumMemberName("Seconds")]
    Seconds,

    /// <summary>EJ2's Years.</summary>
    [JsonStringEnumMemberName("Years")]
    Years,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSortDirection>))]
public enum FusionPivotViewSortDirection
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSorting>))]
public enum FusionPivotViewSorting
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSplineType>))]
public enum FusionPivotViewSplineType
{
    /// <summary>EJ2's Cardinal.</summary>
    [JsonStringEnumMemberName("Cardinal")]
    Cardinal,

    /// <summary>EJ2's Clamped.</summary>
    [JsonStringEnumMemberName("Clamped")]
    Clamped,

    /// <summary>EJ2's Monotonic.</summary>
    [JsonStringEnumMemberName("Monotonic")]
    Monotonic,

    /// <summary>EJ2's Natural.</summary>
    [JsonStringEnumMemberName("Natural")]
    Natural,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSubTotalsPosition>))]
public enum FusionPivotViewSubTotalsPosition
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewSummaryTypes>))]
public enum FusionPivotViewSummaryTypes
{
    /// <summary>EJ2's Avg.</summary>
    [JsonStringEnumMemberName("Avg")]
    Avg,

    /// <summary>EJ2's CalculatedField.</summary>
    [JsonStringEnumMemberName("CalculatedField")]
    CalculatedField,

    /// <summary>EJ2's Count.</summary>
    [JsonStringEnumMemberName("Count")]
    Count,

    /// <summary>EJ2's DifferenceFrom.</summary>
    [JsonStringEnumMemberName("DifferenceFrom")]
    DifferenceFrom,

    /// <summary>EJ2's DistinctCount.</summary>
    [JsonStringEnumMemberName("DistinctCount")]
    DistinctCount,

    /// <summary>EJ2's Index.</summary>
    [JsonStringEnumMemberName("Index")]
    Index,

    /// <summary>EJ2's Max.</summary>
    [JsonStringEnumMemberName("Max")]
    Max,

    /// <summary>EJ2's Median.</summary>
    [JsonStringEnumMemberName("Median")]
    Median,

    /// <summary>EJ2's Min.</summary>
    [JsonStringEnumMemberName("Min")]
    Min,

    /// <summary>EJ2's PercentageOfColumnTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfColumnTotal")]
    PercentageOfColumnTotal,

    /// <summary>EJ2's PercentageOfDifferenceFrom.</summary>
    [JsonStringEnumMemberName("PercentageOfDifferenceFrom")]
    PercentageOfDifferenceFrom,

    /// <summary>EJ2's PercentageOfGrandTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfGrandTotal")]
    PercentageOfGrandTotal,

    /// <summary>EJ2's PercentageOfParentColumnTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfParentColumnTotal")]
    PercentageOfParentColumnTotal,

    /// <summary>EJ2's PercentageOfParentRowTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfParentRowTotal")]
    PercentageOfParentRowTotal,

    /// <summary>EJ2's PercentageOfParentTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfParentTotal")]
    PercentageOfParentTotal,

    /// <summary>EJ2's PercentageOfRowTotal.</summary>
    [JsonStringEnumMemberName("PercentageOfRowTotal")]
    PercentageOfRowTotal,

    /// <summary>EJ2's PopulationStDev.</summary>
    [JsonStringEnumMemberName("PopulationStDev")]
    PopulationStDev,

    /// <summary>EJ2's PopulationVar.</summary>
    [JsonStringEnumMemberName("PopulationVar")]
    PopulationVar,

    /// <summary>EJ2's Product.</summary>
    [JsonStringEnumMemberName("Product")]
    Product,

    /// <summary>EJ2's RunningTotals.</summary>
    [JsonStringEnumMemberName("RunningTotals")]
    RunningTotals,

    /// <summary>EJ2's SampleStDev.</summary>
    [JsonStringEnumMemberName("SampleStDev")]
    SampleStDev,

    /// <summary>EJ2's SampleVar.</summary>
    [JsonStringEnumMemberName("SampleVar")]
    SampleVar,

    /// <summary>EJ2's Sum.</summary>
    [JsonStringEnumMemberName("Sum")]
    Sum,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewTextOverflow>))]
public enum FusionPivotViewTextOverflow
{
    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Trim.</summary>
    [JsonStringEnumMemberName("Trim")]
    Trim,

    /// <summary>EJ2's Wrap.</summary>
    [JsonStringEnumMemberName("Wrap")]
    Wrap,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewTextWrap>))]
public enum FusionPivotViewTextWrap
{
    /// <summary>EJ2's AnyWhere.</summary>
    [JsonStringEnumMemberName("AnyWhere")]
    AnyWhere,

    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,

    /// <summary>EJ2's Wrap.</summary>
    [JsonStringEnumMemberName("Wrap")]
    Wrap,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewTitlePosition>))]
public enum FusionPivotViewTitlePosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewToolbar>))]
public enum FusionPivotViewToolbar
{
    /// <summary>EJ2's Chart.</summary>
    [JsonStringEnumMemberName("Chart")]
    Chart,

    /// <summary>EJ2's ConditionalFormatting.</summary>
    [JsonStringEnumMemberName("ConditionalFormatting")]
    ConditionalFormatting,

    /// <summary>EJ2's Export.</summary>
    [JsonStringEnumMemberName("Export")]
    Export,

    /// <summary>EJ2's FieldList.</summary>
    [JsonStringEnumMemberName("FieldList")]
    FieldList,

    /// <summary>EJ2's Formatting.</summary>
    [JsonStringEnumMemberName("Formatting")]
    Formatting,

    /// <summary>EJ2's GrandTotal.</summary>
    [JsonStringEnumMemberName("GrandTotal")]
    GrandTotal,

    /// <summary>EJ2's Grid.</summary>
    [JsonStringEnumMemberName("Grid")]
    Grid,

    /// <summary>EJ2's Load.</summary>
    [JsonStringEnumMemberName("Load")]
    Load,

    /// <summary>EJ2's MDX.</summary>
    [JsonStringEnumMemberName("MDX")]
    MDX,

    /// <summary>EJ2's New.</summary>
    [JsonStringEnumMemberName("New")]
    New,

    /// <summary>EJ2's NumberFormatting.</summary>
    [JsonStringEnumMemberName("NumberFormatting")]
    NumberFormatting,

    /// <summary>EJ2's Remove.</summary>
    [JsonStringEnumMemberName("Remove")]
    Remove,

    /// <summary>EJ2's Rename.</summary>
    [JsonStringEnumMemberName("Rename")]
    Rename,

    /// <summary>EJ2's Save.</summary>
    [JsonStringEnumMemberName("Save")]
    Save,

    /// <summary>EJ2's SaveAs.</summary>
    [JsonStringEnumMemberName("SaveAs")]
    SaveAs,

    /// <summary>EJ2's SubTotal.</summary>
    [JsonStringEnumMemberName("SubTotal")]
    SubTotal,
}

/// <summary>Defines Predefined toolbar items.</summary>
public enum FusionPivotViewToolbarItem
{
    /// <summary>EJ2's 0.</summary>
    Add = 0,

    /// <summary>EJ2's 4.</summary>
    Cancel = 4,

    /// <summary>EJ2's 7.</summary>
    ColumnChooser = 7,

    /// <summary>EJ2's 10.</summary>
    CsvExport = 10,

    /// <summary>EJ2's 3.</summary>
    Delete = 3,

    /// <summary>EJ2's 1.</summary>
    Edit = 1,

    /// <summary>EJ2's 9.</summary>
    ExcelExport = 9,

    /// <summary>EJ2's 8.</summary>
    PdfExport = 8,

    /// <summary>EJ2's 5.</summary>
    Print = 5,

    /// <summary>EJ2's 6.</summary>
    Search = 6,

    /// <summary>EJ2's 2.</summary>
    Update = 2,

    /// <summary>EJ2's 11.</summary>
    WordExport = 11,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewToolbarItems>))]
public enum FusionPivotViewToolbarItems
{
    /// <summary>EJ2's Pan.</summary>
    [JsonStringEnumMemberName("Pan")]
    Pan,

    /// <summary>EJ2's Reset.</summary>
    [JsonStringEnumMemberName("Reset")]
    Reset,

    /// <summary>EJ2's Zoom.</summary>
    [JsonStringEnumMemberName("Zoom")]
    Zoom,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewTrendlineTypes>))]
public enum FusionPivotViewTrendlineTypes
{
    /// <summary>EJ2's Exponential.</summary>
    [JsonStringEnumMemberName("Exponential")]
    Exponential,

    /// <summary>EJ2's Linear.</summary>
    [JsonStringEnumMemberName("Linear")]
    Linear,

    /// <summary>EJ2's Logarithmic.</summary>
    [JsonStringEnumMemberName("Logarithmic")]
    Logarithmic,

    /// <summary>EJ2's MovingAverage.</summary>
    [JsonStringEnumMemberName("MovingAverage")]
    MovingAverage,

    /// <summary>EJ2's Polynomial.</summary>
    [JsonStringEnumMemberName("Polynomial")]
    Polynomial,

    /// <summary>EJ2's Power.</summary>
    [JsonStringEnumMemberName("Power")]
    Power,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewType>))]
public enum FusionPivotViewType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewView>))]
public enum FusionPivotViewView
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Chart.</summary>
    [JsonStringEnumMemberName("Chart")]
    Chart,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewWrapMode>))]
public enum FusionPivotViewWrapMode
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewZIndex>))]
public enum FusionPivotViewZIndex
{
    /// <summary>EJ2's Behind.</summary>
    [JsonStringEnumMemberName("Behind")]
    Behind,

    /// <summary>EJ2's Over.</summary>
    [JsonStringEnumMemberName("Over")]
    Over,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotViewZoomMode>))]
public enum FusionPivotViewZoomMode
{
    /// <summary>EJ2's X.</summary>
    [JsonStringEnumMemberName("X")]
    X,

    /// <summary>EJ2's XY.</summary>
    [JsonStringEnumMemberName("XY")]
    XY,

    /// <summary>EJ2's Y.</summary>
    [JsonStringEnumMemberName("Y")]
    Y,
}
