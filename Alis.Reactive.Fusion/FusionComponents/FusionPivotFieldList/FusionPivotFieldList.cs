using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A field list: EJ2's PivotFieldList, the fields of a report a person places in rows, columns, values and filters.
/// </summary>
[Mirrors("@syncfusion/ej2-pivotview", "PivotFieldList")]
public sealed class FusionPivotFieldList : FusionComponent
{
    /// <summary>It triggers when UI action begins in the Pivot FieldList.</summary>
    public Event<PivotActionBeginEventArgs> ActionBegin => Event<PivotActionBeginEventArgs>();

    /// <summary>It triggers when UI action in the Pivot FieldList completed.</summary>
    public Event<PivotActionCompleteEventArgs> ActionComplete => Event<PivotActionCompleteEventArgs>();

    /// <summary>It triggers when UI action failed to achieve the desired results in the Pivot FieldList.</summary>
    public Event<PivotActionFailureEventArgs> ActionFailure => Event<PivotActionFailureEventArgs>();

    /// <summary>It triggers after the response is returned from the service.</summary>
    public Event<AfterServiceInvokeEventArgs> AfterServiceInvoke => Event<AfterServiceInvokeEventArgs>();

    /// <summary>It allows to change the each cell value during engine populating.</summary>
    public Event<AggregateEventArgs> AggregateCellInfo => Event<AggregateEventArgs>();

    /// <summary>It triggers before aggregate type context menu opens.</summary>
    public Event<AggregateMenuOpenEventArgs> AggregateMenuOpen => Event<AggregateMenuOpenEventArgs>();

    /// <summary>Allows you to show a menu with built-in aggregate options displayed in the pivot button's dropdown icon of fieldList UI.</summary>
    public Property<IReadOnlyList<FusionPivotFieldListAggregateTypes>> AggregateTypes => Property<IReadOnlyList<FusionPivotFieldListAggregateTypes>>();

    /// <summary>Allows the built-in calculated field dialog to be displayed in the component.</summary>
    public Property<bool> AllowCalculatedField => Property<bool>();

    /// <summary>Allows the pivot table component to be updated only on demand, meaning, you can perform a variety of operations such as drag-and-drop fields between row, column, value and filter axes, apply sorting and filtering inside the Field List, resulting the field list UI would be updated on its own, but not the pivot table.</summary>
    public Property<bool> AllowDeferLayoutUpdate => Property<bool>();

    /// <summary>It triggers before service get invoked from client.</summary>
    public Event<BeforeServiceInvokeEventArgs> BeforeServiceInvoke => Event<BeforeServiceInvokeEventArgs>();

    /// <summary>It triggers before a calculated field created/edited during runtime.</summary>
    public Event<CalculatedFieldCreateEventArgs> CalculatedFieldCreate => Event<CalculatedFieldCreateEventArgs>();

    /// <summary>Allows you to add the CSS class name to the field list element.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>It trigger when the Pivot Field List rendered.</summary>
    public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

    /// <summary>Allows the following pivot report information such as rows, columns, values, filters, etc., that are used to render the pivot table and field list.</summary>
    public DataSourceSettingsModel DataSourceSettings => LiveObject<DataSourceSettingsModel>();

    /// <summary>Destroys the Field Table component.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>It enables the search option in the field list UI, which can be used to search specific fields at runtime.</summary>
    public Property<bool> EnableFieldSearching => Property<bool>();

    /// <summary>Allows to restrict the cross-site scripting while using cell template, meaning it will remove the unwanted scripts,styles or HTML in your cell template.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>It triggers after the pivot engine populated and allows to customize the pivot datasource settings.</summary>
    public Event<EnginePopulatedEventArgs> EnginePopulated => Event<EnginePopulatedEventArgs>();

    /// <summary>It triggers before the pivot engine starts to populate and allows to customize the pivot datasource settings.</summary>
    public Event<EnginePopulatingEventArgs> EnginePopulating => Event<EnginePopulatingEventArgs>();

    /// <summary>It trigger when a field drag (move) starts.</summary>
    public Event<FieldDragStartEventArgs> FieldDragStart => Event<FieldDragStartEventArgs>();

    /// <summary>It triggers before a field drops into any axis.</summary>
    public Event<FieldDropEventArgs> FieldDrop => Event<FieldDropEventArgs>();

    /// <summary>It triggers before removing the field from any axis during runtime.</summary>
    public Event<FieldRemoveEventArgs> FieldRemove => Event<FieldRemoveEventArgs>();

    /// <summary>Get the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Mirrors EJ2's isRequiredUpdate.</summary>
    public Property<bool> IsRequiredUpdate => Property<bool>();

    /// <summary>Allows to load members inside the member filter dialog on-demand.</summary>
    public Property<bool> LoadOnDemandInMemberEditor => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Allows you to set the limit for displaying members while loading large data in the member filter dialog.</summary>
    public Property<double> MaxNodeLimitInMemberEditor => Property<double>();

    /// <summary>It triggers before member editor dialog opens.</summary>
    public Event<MemberEditorOpenEventArgs> MemberEditorOpen => Event<MemberEditorOpenEventArgs>();

    /// <summary>It triggers before the filtering applied.</summary>
    public Event<MemberFilteringEventArgs> MemberFiltering => Event<MemberFilteringEventArgs>();

    /// <summary>It trigger when a field getting dropped into any axis.</summary>
    public Event<FieldDroppedEventArgs> OnFieldDropped => Event<FieldDroppedEventArgs>();

    /// <summary>It triggers before the sorting performed.</summary>
    public Event<HeadersSortEventArgs> OnHeadersSort => Event<HeadersSortEventArgs>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Allows to show field list either in static or popup mode.</summary>
    public Property<FusionPivotFieldListMode> RenderMode => Property<FusionPivotFieldListMode>();

    /// <summary>Allows you to create a pivot button with "Values" as a caption used to display in the field list UI.</summary>
    public Property<bool> ShowValuesButton => Property<bool>();

    /// <summary>Allows the appearance of the loading indicator to be customized with either an HTML string or the element’s ID, that can be used to displayed with custom formats in the field list UI.</summary>
    public WriteOnly<string> SpinnerTemplate => WriteOnly<string>();

    /// <summary>Allows you to set the specific target element to the fieldlist dialog.</summary>
    public Property<string?> Target => Property<string?>();

    /// <summary>Allows you to set the specific target element to the fieldlist dialog.</summary>
    public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", nullable: true);

    /// <summary>Updates the Pivot Field List component using dataSource from PivotView component.</summary>
    public void Update(TypedSource<PivotView> control) => Method([(Arg<PivotView>)control]);

    /// <summary>Updates the PivotView component using dataSource from Pivot Field List component.</summary>
    public void UpdateView(TypedSource<PivotView> control) => Method([(Arg<PivotView>)control]);

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Allows you to set the specific target element to the fieldlist dialog.</summary>
    public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target");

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
        public PivotActionInfo ActionInfo => LiveObject<PivotActionInfo>(optional: true);

        /// <summary>Defines name of the current UI action completed.</summary>
        public Property<string> ActionName => Property<string>(optional: true);

        /// <summary>Defines the current data source settings information such as rows, columns, values, filters, etc., that are used to render the pivot table and field list.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the current field information on which field the action takes.</summary>
        public FieldItemInfo FieldInfo => LiveObject<FieldItemInfo>(optional: true);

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
        public Property<FusionPivotFieldListSummaryTypes> AggregateType => Property<FusionPivotFieldListSummaryTypes>(optional: true);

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
        public ReadOnly<double?> Value => ReadOnly<double?>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The aggregate menu open event arguments provide the necessary information to customize the aggregate menu options before it opens.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "AggregateMenuOpenEventArgs")]
    public sealed class AggregateMenuOpenEventArgs : JsObject
    {
        /// <summary>Defines aggregate types collection that used to show it in the aggregate menu when it opens.</summary>
        public Property<IReadOnlyList<FusionPivotFieldListAggregateTypes>> AggregateTypes => Property<IReadOnlyList<FusionPivotFieldListAggregateTypes>>(optional: true);

        /// <summary>Defines an option to restrict the context menu from open.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the menu count to be displayed initially.</summary>
        public Property<int> DisplayMenuCount => Property<int>(optional: true);

        /// <summary>Defines the selected field name to open the aggregate menu.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The before service invoke event arguments provide the necessary information about the service before it get invoked.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "BeforeServiceInvokeEventArgs")]
    public sealed class BeforeServiceInvokeEventArgs : JsObject
    {
        /// <summary>Defines the action which is being performed.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Defines the aggregate item.</summary>
        public IFieldOptions AggregatedItem => LiveObject<IFieldOptions>(optional: true);

        /// <summary>Defines the calculated item.</summary>
        public ICalculatedFields CalculatedItem => LiveObject<ICalculatedFields>(optional: true);

        /// <summary>Defines the data source settings.</summary>
        public IDataOptions DataSourceSettings => LiveObject<IDataOptions>(optional: true);

        /// <summary>Defines the drill item.</summary>
        public IDrilledItem DrillItem => LiveObject<IDrilledItem>(optional: true);

        /// <summary>Defines the raw data needs to be updated.</summary>
        public UpdateRawDataArgs EditArgs => LiveObject<UpdateRawDataArgs>(optional: true);

        /// <summary>Defines the options for customizing the excel document during export.</summary>
        public ExcelExportProperties ExcelExportProperties => LiveObject<ExcelExportProperties>(optional: true);

        /// <summary>Allows you to export the pivot table data of all pages.</summary>
        public Property<bool> ExportAllPages => Property<bool>(optional: true);

        /// <summary>Defines the raw data needs to be fetched.</summary>
        public FetchRawDataArgs FetchRawDataArgs => LiveObject<FetchRawDataArgs>(optional: true);

        /// <summary>Defines the filter item.</summary>
        public IFilter FilterItem => LiveObject<IFilter>(optional: true);

        /// <summary>Defines the hash string.</summary>
        public Property<string> Hash => Property<string>(optional: true);

        /// <summary>Defines whether the pivot table's group settings are modified or not.</summary>
        public Property<bool> IsGroupingUpdated => Property<bool>(optional: true);

        /// <summary>Defines the member name.</summary>
        public Property<string> MemberName => Property<string>(optional: true);

        /// <summary>Defines the sort item.</summary>
        public ISort SortItem => LiveObject<ISort>(optional: true);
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

    /// <summary>What EJ2 passes or holds as PivotFieldList.dataBound.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotFieldList.dataBound")]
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
        public Property<FusionPivotFieldListGrandTotalsPosition> GrandTotalsPosition => Property<FusionPivotFieldListGrandTotalsPosition>(optional: true);

        /// <summary>Allows specific fields to group their data on the basis of their type.</summary>
        public LiveObjects<GroupSettingsModel> GroupSettings => LiveObjects<GroupSettingsModel>(optional: true);

        /// <summary>Allows you to set the specific culture code as number type to render pivot table with desired localization.</summary>
        public Property<double> LocaleIdentifier => Property<double>(optional: true);

        /// <summary>Allows to set the mode of rendering the pivot table.</summary>
        public Property<FusionPivotFieldListRenderMode> Mode => Property<FusionPivotFieldListRenderMode>(optional: true);

        /// <summary>Allows to set the provider type to identify the given connection is either Relational or SSAS to render the pivot table and field list.</summary>
        public Property<FusionPivotFieldListProviderType> ProviderType => Property<FusionPivotFieldListProviderType>(optional: true);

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
        public Property<FusionPivotFieldListSubTotalsPosition> SubTotalsPosition => Property<FusionPivotFieldListSubTotalsPosition>(optional: true);

        /// <summary>Allows to define the data source type.</summary>
        public Property<FusionPivotFieldListDataSourceType> Type => Property<FusionPivotFieldListDataSourceType>(optional: true);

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

        /// <summary>Defines the updated pivot table cell information from the populated engine to update the pivot table.</summary>
        public LiveObjects<IAxisSet> PivotValues => LiveObjects<IAxisSet>(optional: true);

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
        public Property<FusionPivotFieldListSorting> SortOrder => Property<FusionPivotFieldListSorting>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Represents the PivotView component.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "PivotView")]
    public sealed class PivotView : JsObject
    {
        /// <summary>Allows you to show a menu with built-in aggregate options displayed in the pivot button's dropdown icon of field list and groupingBar UI.</summary>
        public Property<IReadOnlyList<FusionPivotFieldListAggregateTypes>> AggregateTypes => Property<IReadOnlyList<FusionPivotFieldListAggregateTypes>>();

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

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Allows the table cell elements to be customized with either an HTML string or the element’s ID, that can be used to add additional HTML elements with custom formats to the cell elements that are displayed in the pivot table.</summary>
        public WriteOnly<string> CellTemplate => WriteOnly<string>();

        /// <summary>Exports the currently rendered Pivot Chart to a file (for example, PNG, JPEG, SVG, or PDF), depending on the configured options.</summary>
        public void ChartExport<TRow>(Arg<FusionPivotFieldListPivotViewExportType> type, Arg<FusionPivotFieldListPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([type, pdfExportProperties, isMultipleExport]);

        /// <summary>Exports the currently rendered Pivot Chart to a file (for example, PNG, JPEG, SVG, or PDF), depending on the configured options.</summary>
        public void ChartExport<TRow>(Arg<FusionPivotFieldListPivotViewExportType> type, Arg<FusionPivotFieldListPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([type, pdfExportProperties]);

        /// <summary>Exports the currently rendered Pivot Chart to a file (for example, PNG, JPEG, SVG, or PDF), depending on the configured options.</summary>
        public void ChartExport(Arg<FusionPivotFieldListPivotViewExportType> type) => MethodAsync([type]);

        /// <summary>Allows a set of options to customize a pivot chart with a variety of settings, such as chart series, chart area, axis labels, legends, border, crosshairs, theme, title, tooltip, zooming, etc.</summary>
        public ChartSettingsModel ChartSettings => LiveObject<ChartSettingsModel>();

        /// <summary>Allows you to display the pivot chart with specific chart types from built-in chart options, invoked from the toolbar.</summary>
        public Property<IReadOnlyList<FusionPivotFieldListChartSeriesType>> ChartTypes => Property<IReadOnlyList<FusionPivotFieldListChartSeriesType>>();

        /// <summary>Opens the Calculated Field dialog to create or edit custom measures in the Pivot Table.</summary>
        public void CreateCalculatedFieldDialog() => Method();

        /// <summary>Allows you to add the CSS class name to the pivot table element.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
        public void CsvExport<TRow>(Arg<FusionPivotFieldListExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook, Arg<bool> isBlob) => Method([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook, isBlob]);

        /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
        public void CsvExport<TRow>(Arg<FusionPivotFieldListExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook) => Method([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook]);

        /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
        public void CsvExport<TRow>(Arg<FusionPivotFieldListExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => Method([excelExportProperties, isMultipleExport]);

        /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
        public void CsvExport<TRow>(Arg<FusionPivotFieldListExcelExportProperties<TRow>> excelExportProperties) => Method([excelExportProperties]);

        /// <summary>Exports the current Pivot Table view to a CSV file in a flattened, tabular (non-pivot) format.</summary>
        public void CsvExport() => Method();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Allows the following pivot report information such as rows, columns, values, filters, etc., that are used to render the pivot table and field list.</summary>
        public DataSourceSettingsModel DataSourceSettings => LiveObject<DataSourceSettingsModel>();

        /// <summary>To destroy the PivotView elements.</summary>
        public void Destroy() => Method();

        /// <summary>Allow options to configure the view port as either pivot table or pivot chart or both table and chart.</summary>
        public DisplayOptionModel DisplayOption => LiveObject<DisplayOptionModel>();

        /// <summary>Allow options for performing CRUD operations, such as add, edit, delete, and update the raw items of any cell from the pivot table.</summary>
        public CellEditSettingsModel EditSettings => LiveObject<CellEditSettingsModel>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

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

        /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
        public void ExcelExport<TRow>(Arg<FusionPivotFieldListExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook, Arg<bool> isBlob) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook, isBlob]);

        /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
        public void ExcelExport<TRow>(Arg<FusionPivotFieldListExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport, TypedSource<Workbook?> workbook) => MethodAsync([excelExportProperties, isMultipleExport, (Arg<Workbook?>)workbook]);

        /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
        public void ExcelExport<TRow>(Arg<FusionPivotFieldListExcelExportProperties<TRow>> excelExportProperties, Arg<bool> isMultipleExport) => MethodAsync([excelExportProperties, isMultipleExport]);

        /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
        public void ExcelExport<TRow>(Arg<FusionPivotFieldListExcelExportProperties<TRow>> excelExportProperties) => MethodAsync([excelExportProperties]);

        /// <summary>Export the Pivot table data to an Excel file (.xlsx).</summary>
        public void ExcelExport() => MethodAsync();

        /// <summary>Allows you to export the pivot table data of all pages, i.e.</summary>
        public Property<bool> ExportAllPages => Property<bool>();

        /// <summary>Exports the Pivot Table data to the specified format, preserving structure when exporting to Excel.</summary>
        public void ExportAsPivot(Arg<FusionPivotFieldListPivotExportType> exportType) => Method([exportType]);

        /// <summary>Exports the Pivot Table data to the specified format, preserving structure when exporting to Excel.</summary>
        public void ExportAsPivot() => Method();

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

        /// <summary>Allow a set of options to display a hyperlink to link data for individual cells that are shown in the pivot table.</summary>
        public HyperlinkSettingsModel HyperlinkSettings => LiveObject<HyperlinkSettingsModel>();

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

        /// <summary>Allows to load members inside the member filter dialog on-demand.</summary>
        public Property<bool> LoadOnDemandInMemberEditor => Property<bool>();

        /// <summary>Loads pivot Layout.</summary>
        public void LoadPersistData(Arg<string> persistData) => Method([persistData]);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Allows you to set the limit for displaying members while loading large data in the member filter dialog.</summary>
        public Property<double> MaxNodeLimitInMemberEditor => Property<double>();

        /// <summary>Allows you to set the maximum number of raw data that used to view it in a data grid inside a new window while performing drill through on summarized cells in the pivot table.</summary>
        public Property<double> MaxRowsInDrillThrough => Property<double>();

        /// <summary>Configures paging settings to divide large datasets into smaller, manageable pages for display when enablePaging is set to true.</summary>
        public PageSettingsModel PageSettings => LiveObject<PageSettingsModel>();

        /// <summary>Allows a set of options for customizing the paging UI with a variety of settings such as UI position, template and visibility to a specific axis info such as page size, paging data.</summary>
        public PagerSettingsModel PagerSettings => LiveObject<PagerSettingsModel>();

        /// <summary>Exports the current Pivot Table view to a PDF document.</summary>
        public void PdfExport<TRow>(Arg<FusionPivotFieldListPdfExportProperties<TRow>> pdfExportProperties, Arg<bool> isMultipleExport) => MethodAsync([pdfExportProperties, isMultipleExport]);

        /// <summary>Exports the current Pivot Table view to a PDF document.</summary>
        public void PdfExport<TRow>(Arg<FusionPivotFieldListPdfExportProperties<TRow>> pdfExportProperties) => MethodAsync([pdfExportProperties]);

        /// <summary>Exports the current Pivot Table view to a PDF document.</summary>
        public void PdfExport() => MethodAsync();

        /// <summary>It holds the collection of cell information that has been populated from the engine on the basis of the given pivot report to render the component as table and chart.</summary>
        public LiveObjects<IAxisSet> PivotValues => LiveObjects<IAxisSet>();

        /// <summary>Mirrors EJ2's pivotView.</summary>
        public PivotView PivotViewValue => LiveObject<PivotView>(name: "pivotView");

        /// <summary>Prints the rendered Pivot Chart using the browser’s native print dialog.</summary>
        public void PrintChart() => Method();

        /// <summary>Refreshes the Pivot Table for blazor layoutRefresh is called for other base refresh is called.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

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
        public Property<IReadOnlyList<FusionPivotFieldListToolbar>?> Toolbar => Property<IReadOnlyList<FusionPivotFieldListToolbar>?>();

        /// <summary>Allows the built-in toolbar options that used to access features like switching between pivot table and pivot chart, changing chart types, conditional formatting, number formatting, exporting, etc… with ease at runtime.</summary>
        public LiveObjects<ItemModel> ToolbarObjects => LiveObjects<ItemModel>(name: "toolbar", nullable: true);

        /// <summary>It allows to define the "ID" of div which is used as template in toolbar panel.</summary>
        public WriteOnly<string> ToolbarTemplate => WriteOnly<string>();

        /// <summary>Allows the tooltip element to be customized with either an HTML string or the element’s ID, can be used to displayed with custom formats either by mouse hovering or by touch in the pivot table.</summary>
        public WriteOnly<string> TooltipTemplate => WriteOnly<string>();

        /// <summary>Allow options for customizing the virtual scrolling experience in the pivot table.</summary>
        public VirtualScrollSettingsModel VirtualScrollSettings => LiveObject<VirtualScrollSettingsModel>();

        /// <summary>Allow the width of the pivot table to be set.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Allow the width of the pivot table to be set.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's pivotView.</summary>
        public ReadOnly<PivotView> PivotViewValueSource => ReadOnly<PivotView>(name: "pivotView");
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
        public Property<FusionPivotFieldListGrandTotalsPosition> GrandTotalsPosition => Property<FusionPivotFieldListGrandTotalsPosition>(optional: true);

        /// <summary>Allows specific fields to group their data on the basis of their type.</summary>
        public LiveObjects<IGroupSettings> GroupSettings => LiveObjects<IGroupSettings>(optional: true);

        /// <summary>Allows you to set the specific culture code as number type to render pivot table with desired localization.</summary>
        public Property<double> LocaleIdentifier => Property<double>(optional: true);

        /// <summary>Allows to set the mode of rendering the pivot table.</summary>
        public Property<FusionPivotFieldListRenderMode> Mode => Property<FusionPivotFieldListRenderMode>(optional: true);

        /// <summary>Allows to set the provider type to identify the given connection is either Relational or SSAS to render the pivot table and field list.</summary>
        public Property<FusionPivotFieldListProviderType> ProviderType => Property<FusionPivotFieldListProviderType>(optional: true);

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
        public Property<FusionPivotFieldListSubTotalsPosition> SubTotalsPosition => Property<FusionPivotFieldListSubTotalsPosition>(optional: true);

        /// <summary>Allows to define the data source type.</summary>
        public Property<FusionPivotFieldListDataSourceType> Type => Property<FusionPivotFieldListDataSourceType>(optional: true);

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
        public WriteOnly<FusionPivotFieldListPivotReportInfo> ReportNameObject => WriteOnly<FusionPivotFieldListPivotReportInfo>(name: "reportName", optional: true);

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
        public Property<FusionPivotFieldListSummaryTypes> Type => Property<FusionPivotFieldListSummaryTypes>(optional: true);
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
        public Property<FusionPivotFieldListExcelExportPropertiesExportType> ExportType => Property<FusionPivotFieldListExcelExportPropertiesExportType>(optional: true);

        /// <summary>Defines the file name for the exported file.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Defines the footer content for exported document.</summary>
        public ExcelFooter Footer => LiveObject<ExcelFooter>(optional: true);

        /// <summary>Defines the header content for exported document.</summary>
        public ExcelHeader Header => LiveObject<ExcelHeader>(optional: true);

        /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
        public Property<FusionPivotFieldListHierarchyExportMode> HierarchyExportMode => Property<FusionPivotFieldListHierarchyExportMode>(optional: true);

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
        public Property<FusionPivotFieldListOperators> Condition => Property<FusionPivotFieldListOperators>(optional: true);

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
        public Property<FusionPivotFieldListFilterType> Type => Property<FusionPivotFieldListFilterType>(optional: true);

        /// <summary>Allows you to set the start value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<DateTime> Value1Date => WriteOnly<DateTime>(name: "value1", optional: true);

        /// <summary>Allows you to set the start value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<string> Value1 => WriteOnly<string>(optional: true);

        /// <summary>Allows you to set the end value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<DateTime> Value2Date => WriteOnly<DateTime>(name: "value2", optional: true);

        /// <summary>Allows you to set the end value to display the filter items in the pivot table based on the condition applied.</summary>
        public WriteOnly<string> Value2 => WriteOnly<string>(optional: true);
    }

    /// <summary>Allows specific fields associated with sort settings to order their members either in ascending or descending that used to be displayed in the pivot table.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ISort")]
    public sealed class ISort : JsObject
    {
        /// <summary>Allows to set the field name to order their members either in ascending or descending in the pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows to apply sorting to the specified field either by ascending or descending or JSON order.</summary>
        public Property<FusionPivotFieldListSorting> Order => Property<FusionPivotFieldListSorting>(optional: true);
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
        public Property<FusionPivotFieldListSummaryTypes> Type => Property<FusionPivotFieldListSummaryTypes>(optional: true);
    }

    /// <summary>Interface for a class ConditionalFormatSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ConditionalFormatSettingsModel")]
    public sealed class ConditionalFormatSettingsModel : JsObject
    {
        /// <summary>Allows to apply conditional formatting to the grand totals of row and column axis in the pivot table.</summary>
        public Property<bool> ApplyGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows you to choose the operator type such as equals, greater than, less than, etc.</summary>
        public Property<FusionPivotFieldListCondition> Conditions => Property<FusionPivotFieldListCondition>(optional: true);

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
        public Property<FusionPivotFieldListOperators> Condition => Property<FusionPivotFieldListOperators>(optional: true);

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
        public Property<FusionPivotFieldListFilterType> Type => Property<FusionPivotFieldListFilterType>(optional: true);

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
        public Property<IReadOnlyList<FusionPivotFieldListGroupInterval>> GroupInterval => Property<IReadOnlyList<FusionPivotFieldListGroupInterval>>(optional: true);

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
        public Property<FusionPivotFieldListGroupType> Type => Property<FusionPivotFieldListGroupType>(optional: true);
    }

    /// <summary>Interface for a class Sort.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "SortModel")]
    public sealed class SortModel : JsObject
    {
        /// <summary>Allows to set the field name to order their members either in ascending or descending in the pivot table.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Allows to apply sorting to the specified field either by ascending or descending or JSON order.</summary>
        public Property<FusionPivotFieldListSorting> Order => Property<FusionPivotFieldListSorting>(optional: true);
    }

    /// <summary>Interface for a class ValueSortSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ValueSortSettingsModel")]
    public sealed class ValueSortSettingsModel : JsObject
    {
        /// <summary>Defines the header text of the column field for which value-based sorting is applied (Relational).</summary>
        public Property<string> ColumnHeaderText => Property<string>(optional: true);

        /// <summary>Sets the sorting order for the specified column header field (Relational).</summary>
        public Property<FusionPivotFieldListSorting> ColumnSortOrder => Property<FusionPivotFieldListSorting>(optional: true);

        /// <summary>It allows to set the delimiter, which is used a separator to split the given header text.</summary>
        public Property<string> HeaderDelimiter => Property<string>(optional: true);

        /// <summary>It allows to set the member name of a specific field for value sorting.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>It allows to set the measure name to achieve value sorting based on this.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Defines the header text of the row field for which value-based sorting is applied (Relational).</summary>
        public Property<string> RowHeaderText => Property<string>(optional: true);

        /// <summary>Sets the sorting order for the specified row header field (Relational).</summary>
        public Property<FusionPivotFieldListSorting> RowSortOrder => Property<FusionPivotFieldListSorting>(optional: true);

        /// <summary>Allows to apply sorting to the specified field either by ascending or descending.</summary>
        public Property<FusionPivotFieldListSorting> SortOrder => Property<FusionPivotFieldListSorting>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IFieldListOptions.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IFieldListOptions")]
    public sealed class IFieldListOptions : JsObject
    {
    }

    /// <summary>Interface for a class ChartSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ChartSettingsModel")]
    public sealed class ChartSettingsModel : JsObject
    {
        /// <summary>Allow options for customizing the selection mode to be done either by a specific series or point or cluster or by dragging it to the pivot chart.</summary>
        public Property<FusionPivotFieldListAccumulationSelectionMode> AccumulationSelectionMode => Property<FusionPivotFieldListAccumulationSelectionMode>(optional: true);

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
        public Property<FusionPivotFieldListAccumulationSelectionMode> HighlightMode => Property<FusionPivotFieldListAccumulationSelectionMode>(optional: true);

        /// <summary>Specifies whether series or data point for accumulation chart has to be selected.</summary>
        public Property<FusionPivotFieldListSelectionPattern> HighlightPattern => Property<FusionPivotFieldListSelectionPattern>(optional: true);

        /// <summary>Allows you to perform multiple selection in the pivot chart.</summary>
        public Property<bool> IsMultiSelect => Property<bool>(optional: true);

        /// <summary>Allows you to render the pivot chart in a transposed manner or not.</summary>
        public Property<bool> IsTransposed => Property<bool>(optional: true);

        /// <summary>Allow options for customizing legends with different properties such as legend visibility, height, width, position, legend padding, alignment, textStyle, border, margin, background, opacity, description, tabIndex in the pivot chart.</summary>
        public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>(optional: true);

        /// <summary>Allow options to customize the left, right, top and bottom margins of the pivot chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Allows the chart series to be displayed, depending on the value fields specified, in either a stacked or single chart area.</summary>
        public Property<FusionPivotFieldListMultipleAxisMode> MultipleAxisMode => Property<FusionPivotFieldListMultipleAxisMode>(optional: true);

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
        public Property<FusionPivotFieldListChartSelectionMode> SelectionMode => Property<FusionPivotFieldListChartSelectionMode>(optional: true);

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
        public Property<FusionPivotFieldListChartTheme> Theme => Property<FusionPivotFieldListChartTheme>(optional: true);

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

    /// <summary>Workbook class.</summary>
    [Mirrors("@syncfusion/ej2-excel-export", "Workbook")]
    public sealed class Workbook : JsObject
    {
        /// <summary>Mirrors EJ2's csvLineSeparator.</summary>
        public Property<FusionPivotFieldListCsvLineSeparator> CsvLineSeparator => Property<FusionPivotFieldListCsvLineSeparator>();

        /// <summary>Mirrors EJ2's csvQualifier.</summary>
        public Property<string> CsvQualifier => Property<string>();

        /// <summary>Checks if given year is a leap year.</summary>
        public MethodResult<bool> IsLeapYear(Arg<int> year) => Method<bool>([year]);

        /// <summary>Mirrors EJ2's save.</summary>
        public void Save(Arg<string> fileName, Arg<string> proxyUrl) => Method([fileName, proxyUrl]);

        /// <summary>Mirrors EJ2's save.</summary>
        public void Save(Arg<string> fileName) => Method([fileName]);

        /// <summary>Returns a Promise with a Blob based on the specified BlobSaveType and optional encoding.</summary>
        public void SaveAsBlob(Arg<FusionPivotFieldListBlobSaveType> blobSaveType, Arg<string> encodingType) => MethodAsync([blobSaveType, encodingType]);

        /// <summary>Returns a Promise with a Blob based on the specified BlobSaveType and optional encoding.</summary>
        public void SaveAsBlob(Arg<FusionPivotFieldListBlobSaveType> blobSaveType) => MethodAsync([blobSaveType]);
    }

    /// <summary>Interface for a class DisplayOption.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "DisplayOptionModel")]
    public sealed class DisplayOptionModel : JsObject
    {
        /// <summary>Allows you to set the primary view to be either table or chart.The available options are: Table: Allows you to display the pivot table as primary view.</summary>
        public Property<FusionPivotFieldListPrimary> Primary => Property<FusionPivotFieldListPrimary>(optional: true);

        /// <summary>Allows you to choose the view port as either table or chart or both table and chart.</summary>
        public Property<FusionPivotFieldListView> View => Property<FusionPivotFieldListView>(optional: true);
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
        public Property<FusionPivotFieldListEditMode> Mode => Property<FusionPivotFieldListEditMode>(optional: true);

        /// <summary>Allows to show the confirmation dialog to save and discard CRUD operations performed in the data grid that used to update the appropriate cells in the pivot table.</summary>
        public Property<bool> ShowConfirmDialog => Property<bool>(optional: true);

        /// <summary>Allows to show the confirmation dialog to delete any records from the data grid.</summary>
        public Property<bool> ShowDeleteConfirmDialog => Property<bool>(optional: true);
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
        public Property<FusionPivotFieldListClipMode> ClipMode => Property<FusionPivotFieldListClipMode>(optional: true);

        /// <summary>Allow to set width to the pivot table columns commonly.</summary>
        public Property<double> ColumnWidth => Property<double>(optional: true);

        /// <summary>Allows to show built-in context with pre-defined menu option or custom menu options by simply right clicking on the pivot table cell.</summary>
        public Property<IReadOnlyList<FusionPivotFieldListContextMenuItems>?> ContextMenuItems => Property<IReadOnlyList<FusionPivotFieldListContextMenuItems>?>(optional: true);

        /// <summary>Allows to show built-in context with pre-defined menu option or custom menu options by simply right clicking on the pivot table cell.</summary>
        public WriteOnly<IReadOnlyList<FusionPivotFieldListContextMenuItemModel>?> ContextMenuItemsObjects => WriteOnly<IReadOnlyList<FusionPivotFieldListContextMenuItemModel>?>(name: "contextMenuItems", optional: true);

        /// <summary>Allow the options for customizing the cell borders of each cell to be displayed in the pivot table.</summary>
        public Property<FusionPivotFieldListGridLine> GridLines => Property<FusionPivotFieldListGridLine>(optional: true);

        /// <summary>Allow the height of the pivot table content to be set, meaning that the height given should be applied without considering the column headers in the pivot table.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Allow the height of the pivot table content to be set, meaning that the height given should be applied without considering the column headers in the pivot table.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Specifies the layout options for displaying the pivot table in either a compact or tabular format.</summary>
        public Property<FusionPivotFieldListGridLayout> Layout => Property<FusionPivotFieldListGridLayout>(optional: true);

        /// <summary>Allow options to print either the current page shown in the pivot table on its own or the entire pivot table.</summary>
        public Property<FusionPivotFieldListExcelExportPropertiesExportType> PrintMode => Property<FusionPivotFieldListExcelExportPropertiesExportType>(optional: true);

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
        public Property<FusionPivotFieldListView> DisplayMode => Property<FusionPivotFieldListView>(optional: true);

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
        public Property<FusionPivotFieldListGrandTotalsPosition> Position => Property<FusionPivotFieldListGrandTotalsPosition>(optional: true);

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

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionPivotFieldListItemAlign> Align => Property<FusionPivotFieldListItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionPivotFieldListOverflowOption> Overflow => Property<FusionPivotFieldListOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionPivotFieldListDisplayMode> ShowTextOn => Property<FusionPivotFieldListDisplayMode>(optional: true);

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
        public Property<FusionPivotFieldListItemType> Type => Property<FusionPivotFieldListItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class VirtualScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "VirtualScrollSettingsModel")]
    public sealed class VirtualScrollSettingsModel : JsObject
    {
        /// <summary>Allows to show only the current view page while performing virtual scrolling, or also show the previous and next page in the pivot table.</summary>
        public Property<bool> AllowSinglePage => Property<bool>(optional: true);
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

    /// <summary>Allows a collection of values fields to change the appearance of the pivot table value cells with different style properties such as background color, font color, font family, and font size based on specific conditions.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "IConditionalFormatSettings")]
    public sealed class IConditionalFormatSettings : JsObject
    {
        /// <summary>Allows to apply conditional formatting to the grand totals of row and column axis in the pivot table.</summary>
        public Property<bool> ApplyGrandTotals => Property<bool>(optional: true);

        /// <summary>Allows you to choose the operator type such as equals, greater than, less than, etc.</summary>
        public Property<FusionPivotFieldListCondition> Conditions => Property<FusionPivotFieldListCondition>(optional: true);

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
        public Property<IReadOnlyList<FusionPivotFieldListGroupInterval>> GroupInterval => Property<IReadOnlyList<FusionPivotFieldListGroupInterval>>(optional: true);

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
        public Property<FusionPivotFieldListGroupType> Type => Property<FusionPivotFieldListGroupType>(optional: true);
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
        public Property<FusionPivotFieldListSorting> ColumnSortOrder => Property<FusionPivotFieldListSorting>(optional: true);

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
        public Property<FusionPivotFieldListSorting> RowSortOrder => Property<FusionPivotFieldListSorting>(optional: true);

        /// <summary>Allows to apply sorting to the specified field either by ascending or descending.</summary>
        public Property<FusionPivotFieldListSorting> SortOrder => Property<FusionPivotFieldListSorting>(optional: true);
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
        public ChartSettings ChartSettings => LiveObject<ChartSettings>(optional: true);

        /// <summary>Defines the current display settings such as current view port as either pivot table or pivot chart or both table and chart.</summary>
        public DisplayOption DisplayOption => LiveObject<DisplayOption>(optional: true);

        /// <summary>Defines the pivot table settings such as column width, row height, grid lines, text wrap settings, selection settings, etc.</summary>
        public GridSettings GridSettings => LiveObject<GridSettings>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as INumberIndex.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "INumberIndex")]
    public sealed class INumberIndex : JsObject
    {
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
        public Property<FusionPivotFieldListClipMode> ClipMode => Property<FusionPivotFieldListClipMode>();

        /// <summary>commands provides an option to display command buttons in every cell.</summary>
        public LiveObjects<CommandModel> Commands => LiveObjects<CommandModel>(nullable: true);

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

        /// <summary>Defines the column data source which will act as foreign data source.</summary>
        public WriteOnly<FusionPivotFieldListDataResult<TRow>> DataSourceDataResult<TRow>() => WriteOnly<FusionPivotFieldListDataResult<TRow>>(name: "dataSource");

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
        public Property<FusionPivotFieldListFreeze> Freeze => Property<FusionPivotFieldListFreeze>();

        /// <summary>Defines the header template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string?> HeaderText => Property<string?>();

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionPivotFieldListPdfHAlign?> HeaderTextAlign => Property<FusionPivotFieldListPdfHAlign?>();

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
        public Property<FusionPivotFieldListPdfHAlign> TextAlign => Property<FusionPivotFieldListPdfHAlign>();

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
        public Property<FusionPivotFieldListMultipleExportType> Type => Property<FusionPivotFieldListMultipleExportType>(optional: true);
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

    /// <summary>Allows to specify the custom group information of specific field to create custom groups.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ICustomGroups")]
    public sealed class ICustomGroups : JsObject
    {
        /// <summary>Allows user to set the group name (or title) for selected headers for custom grouping.</summary>
        public Property<string> GroupName => Property<string>(optional: true);

        /// <summary>It allows to set the headers which needs to be grouped from display.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);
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
        public Property<FusionPivotFieldListChartDrawType> DrawType => Property<FusionPivotFieldListChartDrawType>(optional: true);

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
        public Property<FusionPivotFieldListGroupModes> GroupMode => Property<FusionPivotFieldListGroupModes>(optional: true);

        /// <summary>Allows to combine the y values into slice named other for pie, funnel, doughnut and pyramid chart Series.</summary>
        public Property<string?> GroupTo => Property<string?>(optional: true);

        /// <summary>Allows to set inner radius for pie and doughnut series chart.</summary>
        public Property<string?> InnerRadius => Property<string?>(optional: true);

        /// <summary>Specifies whether to join start and end point of a line/area series used in polar/radar chart to form a closed path.</summary>
        public Property<bool> IsClosed => Property<bool>(optional: true);

        /// <summary>Allows to set the shape of the legend.</summary>
        public Property<FusionPivotFieldListLegendShape> LegendShape => Property<FusionPivotFieldListLegendShape>(optional: true);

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
        public Property<FusionPivotFieldListPyramidModes> PyramidMode => Property<FusionPivotFieldListPyramidModes>(optional: true);

        /// <summary>Allows to set the axis, based on which the line series will be split.</summary>
        public Property<FusionPivotFieldListSegment> SegmentAxis => Property<FusionPivotFieldListSegment>(optional: true);

        /// <summary>Allows to set the collection of regions that helps to differentiate a line series.</summary>
        public LiveObjects<ChartSegmentModel> Segments => LiveObjects<ChartSegmentModel>(optional: true);

        /// <summary>Allows to set the custom style for the selected series or points.</summary>
        public Property<string?> SelectionStyle => Property<string?>(optional: true);

        /// <summary>Allows to set the type of spline to be rendered.</summary>
        public Property<FusionPivotFieldListSplineType> SplineType => Property<FusionPivotFieldListSplineType>(optional: true);

        /// <summary>This allows grouping the chart series in stacked column / bar charts.</summary>
        public Property<string> StackingGroup => Property<string>(optional: true);

        /// <summary>Allows to defines start angle for the pie, funnel, doughnut and pyramid chart series.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);

        /// <summary>Allows to set the provided value will be considered as a Tooltip name.</summary>
        public Property<string> TooltipMappingName => Property<string>(optional: true);

        /// <summary>Allows to set the collection of trendlines that are used to predict the trend.</summary>
        public LiveObjects<TrendlineModel> Trendlines => LiveObjects<TrendlineModel>(optional: true);

        /// <summary>Allows to set the type of the series are Line - Allows to display the pivot chart with line series.</summary>
        public Property<FusionPivotFieldListChartSeriesType> Type => Property<FusionPivotFieldListChartSeriesType>(optional: true);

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
        public Property<FusionPivotFieldListLineType> LineType => Property<FusionPivotFieldListLineType>(optional: true);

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
        public Property<FusionPivotFieldListAlignment> Alignment => Property<FusionPivotFieldListAlignment>(optional: true);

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
        public Property<FusionPivotFieldListLegendLayout> Layout => Property<FusionPivotFieldListLegendLayout>(optional: true);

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
        public Property<FusionPivotFieldListLegendMode> Mode => Property<FusionPivotFieldListLegendMode>(optional: true);

        /// <summary>Customizes the opacity of the legend.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Option to customize the padding around the legend items.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Sets the position of the legend in the chart.</summary>
        public Property<FusionPivotFieldListLegendPosition> Position => Property<FusionPivotFieldListLegendPosition>(optional: true);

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
        public Property<FusionPivotFieldListLabelOverflow> TextOverflow => Property<FusionPivotFieldListLabelOverflow>(optional: true);

        /// <summary>The textStyle property provides options to customize the appearance of the text in the legend, including the font family, size, style, weight, and color.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the text wrap behavior for the legend text when it overflows.</summary>
        public Property<FusionPivotFieldListTextWrap> TextWrap => Property<FusionPivotFieldListTextWrap>(optional: true);

        /// <summary>Specifies the title of the legend.</summary>
        public Property<string?> Title => Property<string?>(optional: true);

        /// <summary>The titlePosition property specifies the position of the legend title.</summary>
        public Property<FusionPivotFieldListLegendTitlePosition> TitlePosition => Property<FusionPivotFieldListLegendTitlePosition>(optional: true);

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
        public Property<FusionPivotFieldListEdgeLabelPlacement> EdgeLabelPlacement => Property<FusionPivotFieldListEdgeLabelPlacement>(optional: true);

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
        public Property<FusionPivotFieldListLabelIntersectAction> LabelIntersectAction => Property<FusionPivotFieldListLabelIntersectAction>(optional: true);

        /// <summary>Allows to set the placement of a label for category axis.</summary>
        public Property<FusionPivotFieldListLabelPlacement> LabelPlacement => Property<FusionPivotFieldListLabelPlacement>(optional: true);

        /// <summary>Allows to set the placement of a labels to the axis line.</summary>
        public Property<FusionPivotFieldListAccumulationLabelPosition> LabelPosition => Property<FusionPivotFieldListAccumulationLabelPosition>(optional: true);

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
        public Property<FusionPivotFieldListAccumulationLabelPosition> TickPosition => Property<FusionPivotFieldListAccumulationLabelPosition>(optional: true);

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
        public Property<FusionPivotFieldListTitlePosition> Position => Property<FusionPivotFieldListTitlePosition>(optional: true);

        /// <summary>Specifies the font size for the chart title and subtitle.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>The textAlignment property determines how the text is aligned within the specified area.</summary>
        public Property<FusionPivotFieldListAlignment> TextAlignment => Property<FusionPivotFieldListAlignment>(optional: true);

        /// <summary>The textOverflow property determines how the text in the chart title and subtitle behaves when it exceeds the available space.</summary>
        public Property<FusionPivotFieldListTextOverflow> TextOverflow => Property<FusionPivotFieldListTextOverflow>(optional: true);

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
        public Property<FusionPivotFieldListZoomMode> Mode => Property<FusionPivotFieldListZoomMode>(optional: true);

        /// <summary>Allows to set the toolkit options for the zooming as follows: Zoom - Renders the zoom button.</summary>
        public Property<IReadOnlyList<FusionPivotFieldListToolbarItems>> ToolbarItems => Property<IReadOnlyList<FusionPivotFieldListToolbarItems>>(optional: true);
    }

    /// <summary>Configures the text wrap settings of the Grid.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TextWrapSettings")]
    public sealed class TextWrapSettings : JsObject
    {
        /// <summary>The wrapMode property defines how the text in the grid cells should be wrapped.</summary>
        public Property<FusionPivotFieldListWrapMode> WrapMode => Property<FusionPivotFieldListWrapMode>();
    }

    /// <summary>Interface for a class ConditionalSettings.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ConditionalSettingsModel")]
    public sealed class ConditionalSettingsModel : JsObject
    {
        /// <summary>Allows to choose the operator type such as Equals, GreaterThan, LessThan, etc.</summary>
        public Property<FusionPivotFieldListCondition> Conditions => Property<FusionPivotFieldListCondition>(optional: true);

        /// <summary>Allows to specify the row or column header to get visibility of hyperlink option for specific row or column header.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Allows to specify the value field caption to get visibility of hyperlink option for specific measure.</summary>
        public Property<string> Measure => Property<string>(optional: true);

        /// <summary>Allows to set the start value to get visibility of hyperlink option based on the condition applied.</summary>
        public Property<double> Value1 => Property<double>(optional: true);

        /// <summary>Allows you to set the end value to get visibility of hyperlink option based on the condition applied.</summary>
        public Property<double> Value2 => Property<double>(optional: true);
    }

    /// <summary>Allows a set of options to customize a pivot chart with a variety of settings, such as chart series, chart area, axis labels, legends, border, crosshairs, theme, title, tooltip, zooming, etc.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "ChartSettings")]
    public sealed class ChartSettings : JsObject
    {
        /// <summary>Allow options for customizing the selection mode to be done either by a specific series or point or cluster or by dragging it to the pivot chart.</summary>
        public Property<FusionPivotFieldListAccumulationSelectionMode> AccumulationSelectionMode => Property<FusionPivotFieldListAccumulationSelectionMode>();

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
        public Property<FusionPivotFieldListAccumulationSelectionMode> HighlightMode => Property<FusionPivotFieldListAccumulationSelectionMode>();

        /// <summary>Specifies whether series or data point for accumulation chart has to be selected.</summary>
        public Property<FusionPivotFieldListSelectionPattern> HighlightPattern => Property<FusionPivotFieldListSelectionPattern>();

        /// <summary>Allows you to perform multiple selection in the pivot chart.</summary>
        public Property<bool> IsMultiSelect => Property<bool>();

        /// <summary>Allows you to render the pivot chart in a transposed manner or not.</summary>
        public Property<bool> IsTransposed => Property<bool>();

        /// <summary>Allow options for customizing legends with different properties such as legend visibility, height, width, position, legend padding, alignment, textStyle, border, margin, background, opacity, description, tabIndex in the pivot chart.</summary>
        public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>();

        /// <summary>Allow options to customize the left, right, top and bottom margins of the pivot chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Allows the chart series to be displayed, depending on the value fields specified, in either a stacked or single chart area.</summary>
        public Property<FusionPivotFieldListMultipleAxisMode> MultipleAxisMode => Property<FusionPivotFieldListMultipleAxisMode>();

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
        public Property<FusionPivotFieldListChartSelectionMode> SelectionMode => Property<FusionPivotFieldListChartSelectionMode>();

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
        public Property<FusionPivotFieldListChartTheme> Theme => Property<FusionPivotFieldListChartTheme>();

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
    public sealed class DisplayOption : JsObject
    {
        /// <summary>Allows you to set the primary view to be either table or chart.The available options are: Table: Allows you to display the pivot table as primary view.</summary>
        public Property<FusionPivotFieldListPrimary> Primary => Property<FusionPivotFieldListPrimary>();

        /// <summary>Allows you to choose the view port as either table or chart or both table and chart.</summary>
        public Property<FusionPivotFieldListView> View => Property<FusionPivotFieldListView>();
    }

    /// <summary>Represents Pivot widget model class.</summary>
    [Mirrors("@syncfusion/ej2-pivotview", "GridSettings")]
    public sealed class GridSettings : JsObject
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
        public Property<FusionPivotFieldListClipMode> ClipMode => Property<FusionPivotFieldListClipMode>();

        /// <summary>Allow to set width to the pivot table columns commonly.</summary>
        public Property<double> ColumnWidth => Property<double>();

        /// <summary>Allows to show built-in context with pre-defined menu option or custom menu options by simply right clicking on the pivot table cell.</summary>
        public Property<IReadOnlyList<FusionPivotFieldListContextMenuItems>?> ContextMenuItems => Property<IReadOnlyList<FusionPivotFieldListContextMenuItems>?>();

        /// <summary>Allows to show built-in context with pre-defined menu option or custom menu options by simply right clicking on the pivot table cell.</summary>
        public WriteOnly<IReadOnlyList<FusionPivotFieldListContextMenuItemModel>?> ContextMenuItemsObjects => WriteOnly<IReadOnlyList<FusionPivotFieldListContextMenuItemModel>?>(name: "contextMenuItems");

        /// <summary>Allow the options for customizing the cell borders of each cell to be displayed in the pivot table.</summary>
        public Property<FusionPivotFieldListGridLine> GridLines => Property<FusionPivotFieldListGridLine>();

        /// <summary>Allow the height of the pivot table content to be set, meaning that the height given should be applied without considering the column headers in the pivot table.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Allow the height of the pivot table content to be set, meaning that the height given should be applied without considering the column headers in the pivot table.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Specifies the layout options for displaying the pivot table in either a compact or tabular format.</summary>
        public Property<FusionPivotFieldListGridLayout> Layout => Property<FusionPivotFieldListGridLayout>();

        /// <summary>Allow options to print either the current page shown in the pivot table on its own or the entire pivot table.</summary>
        public Property<FusionPivotFieldListExcelExportPropertiesExportType> PrintMode => Property<FusionPivotFieldListExcelExportPropertiesExportType>();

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

    /// <summary>Define options for custom command buttons.</summary>
    [Mirrors("@syncfusion/ej2-grids", "CommandModel")]
    public sealed class CommandModel : JsObject
    {
        /// <summary>Define the button model.</summary>
        public CommandButtonOptions ButtonOption => LiveObject<CommandButtonOptions>(optional: true);

        /// <summary>Define the command Button tooltip.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Define the command Button type.</summary>
        public Property<FusionPivotFieldListCommandButtonType> Type => Property<FusionPivotFieldListCommandButtonType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as TemplateProps.</summary>
    [Mirrors("@syncfusion/ej2-grids", "TemplateProps")]
    public sealed class TemplateProps : JsObject
    {
        /// <summary>Specifies whether the aria-label attribute is enabled for template column cells.</summary>
        public Property<bool> EnableAriaLabel => Property<bool>(optional: true);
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
        public Property<FusionPivotFieldListExcelHAlign> HAlign => Property<FusionPivotFieldListExcelHAlign>(optional: true);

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
        public Property<FusionPivotFieldListExcelVAlign> VAlign => Property<FusionPivotFieldListExcelVAlign>(optional: true);

        /// <summary>Defines the wrapText for cell style.</summary>
        public Property<bool> WrapText => Property<bool>(optional: true);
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
        public Property<FusionPivotFieldListAccumulationLabelPosition> Position => Property<FusionPivotFieldListAccumulationLabelPosition>(optional: true);

        /// <summary>Allows to set the roundedCornerX for the data label.</summary>
        public Property<double> Rx => Property<double>(optional: true);

        /// <summary>Allows to set the roundedCornerY for the data label.</summary>
        public Property<double> Ry => Property<double>(optional: true);

        /// <summary>Allows custom template to show the data label.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Allows to set the visibility of data label to the series renders.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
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
        public Property<FusionPivotFieldListEmptyPointMode> Mode => Property<FusionPivotFieldListEmptyPointMode>(optional: true);
    }

    /// <summary>Interface for a class ErrorBarSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ErrorBarSettingsModel")]
    public sealed class ErrorBarSettingsModel : JsObject
    {
        /// <summary>The color of the error bar's stroke, which accepts values in hex, rgba, or as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the direction of the error bar.</summary>
        public Property<FusionPivotFieldListErrorBarDirection> Direction => Property<FusionPivotFieldListErrorBarDirection>(optional: true);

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
        public Property<FusionPivotFieldListErrorBarMode> Mode => Property<FusionPivotFieldListErrorBarMode>(optional: true);

        /// <summary>Specifies the type of error bar.</summary>
        public Property<FusionPivotFieldListErrorBarType> Type => Property<FusionPivotFieldListErrorBarType>(optional: true);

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
        public Property<FusionPivotFieldListChartShape?> Shape => Property<FusionPivotFieldListChartShape?>(optional: true);

        /// <summary>If set to true, this enables the marker for the series.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the marker in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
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
        public Property<FusionPivotFieldListLegendShape> LegendShape => Property<FusionPivotFieldListLegendShape>(optional: true);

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
        public Property<FusionPivotFieldListTrendlineTypes> Type => Property<FusionPivotFieldListTrendlineTypes>(optional: true);

        /// <summary>The visible property controls the display of the trendline.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the width of the trendline.</summary>
        public Property<double> Width => Property<double>(optional: true);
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
        public Property<FusionPivotFieldListAlignment> TextAlignment => Property<FusionPivotFieldListAlignment>(optional: true);

        /// <summary>Specifies how the chart title text should handle overflow.</summary>
        public Property<FusionPivotFieldListTextOverflow> TextOverflow => Property<FusionPivotFieldListTextOverflow>(optional: true);
    }

    /// <summary>Interface for a class LabelBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LabelBorderModel")]
    public sealed class LabelBorderModel : JsObject
    {
        /// <summary>The color of the border, which accepts values in hex and rgba as valid CSS color strings.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the border type for the labels.</summary>
        public Property<FusionPivotFieldListBorderType> Type => Property<FusionPivotFieldListBorderType>(optional: true);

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
        public Property<FusionPivotFieldListAnchor> HorizontalAlignment => Property<FusionPivotFieldListAnchor>(optional: true);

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
        public Property<FusionPivotFieldListSizeType> SizeType => Property<FusionPivotFieldListSizeType>(optional: true);

        /// <summary>If set to true, the strip line is rendered from the axis origin.</summary>
        public Property<bool> StartFromAxis => Property<bool>(optional: true);

        /// <summary>Defines the text to be displayed on the strip line.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>The textStyle property enables customization of the text appearance on the strip line.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the position of the strip line text vertically.</summary>
        public Property<FusionPivotFieldListAnchor> VerticalAlignment => Property<FusionPivotFieldListAnchor>(optional: true);

        /// <summary>If set to true, the strip line on the axis will render.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the order of the strip line.</summary>
        public Property<FusionPivotFieldListZIndex> ZIndex => Property<FusionPivotFieldListZIndex>(optional: true);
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
        public Property<FusionPivotFieldListIconPosition> IconPosition => Property<FusionPivotFieldListIconPosition>(optional: true);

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
        public Property<FusionPivotFieldListExcelBorderLineStyle> LineStyle => Property<FusionPivotFieldListExcelBorderLineStyle>(optional: true);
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
        public Property<FusionPivotFieldListConnectorType> Type => Property<FusionPivotFieldListConnectorType>(optional: true);

        /// <summary>Width of the connector line in pixels for pie, funnel, doughnut and pyramid chart.</summary>
        public Property<double> Width => Property<double>(optional: true);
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

    /// <summary>Interface for a class DataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DataLabelSettingsModel")]
    public sealed class DataLabelSettingsModel : JsObject
    {
        /// <summary>Specifies the alignment of the data label relative to the data point.</summary>
        public Property<FusionPivotFieldListAlignment> Alignment => Property<FusionPivotFieldListAlignment>(optional: true);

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
        public Property<FusionPivotFieldListDataLabelIntersectAction> LabelIntersectAction => Property<FusionPivotFieldListDataLabelIntersectAction>(optional: true);

        /// <summary>Configures the margin for the data label.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the data source field that contains the data label value.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Specifies the opacity level for the data label background, which controls its transparency.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the position of the data label relative to the data point.</summary>
        public Property<FusionPivotFieldListLabelPosition> Position => Property<FusionPivotFieldListLabelPosition>(optional: true);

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

    /// <summary>What EJ2 passes or holds as Hyperlink.</summary>
    [Mirrors("@syncfusion/ej2-grids", "Hyperlink")]
    public sealed class Hyperlink : JsObject
    {
        /// <summary>Defines the display text for hyperlink.</summary>
        public Property<string> DisplayText => Property<string>(optional: true);

        /// <summary>Defines the Url for hyperlink.</summary>
        public Property<string> Target => Property<string>(optional: true);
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
}

/// <summary>Defines the context menu item model.</summary>
[Mirrors("@syncfusion/ej2-grids", "ContextMenuItemModel")]
public sealed class FusionPivotFieldListContextMenuItemModel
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
    public IReadOnlyList<FusionPivotFieldListMenuItemModel>? Items { get; init; }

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
public sealed class FusionPivotFieldListDataResult<TRow>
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
public sealed class FusionPivotFieldListDateFormatOptions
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
public sealed class FusionPivotFieldListExcelBorder
{
    /// <summary>Defines the color of border.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the line style of border.</summary>
    [JsonPropertyName("lineStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListExcelBorderLineStyle? LineStyle { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelCell, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelCell")]
public sealed class FusionPivotFieldListExcelCell
{
    /// <summary>Defines the column span for the cell.</summary>
    [JsonPropertyName("colSpan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColSpan { get; init; }

    /// <summary>Defines the hyperlink of the cell.</summary>
    [JsonPropertyName("hyperlink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListHyperlink? Hyperlink { get; init; }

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
    public FusionPivotFieldListExcelStyle? Style { get; init; }
}

/// <summary>The event argument that holds configuration details for exporting Pivot Table data to Excel.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-pivotview", "ExcelExportProperties")]
public sealed class FusionPivotFieldListExcelExportProperties<TRow>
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
    public FusionPivotFieldListExcelExportPropertiesExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the footer content for exported document.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListExcelFooter? Footer { get; init; }

    /// <summary>Defines the header content for exported document.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListExcelHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListHierarchyExportMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported excel.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the excel document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListMultipleExport? MultipleExport { get; init; }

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
    public FusionPivotFieldListExcelTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelFooter")]
public sealed class FusionPivotFieldListExcelFooter
{
    /// <summary>Defines the number of rows between the grid data and footer.</summary>
    [JsonPropertyName("footerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FooterRows { get; init; }

    /// <summary>Defines the rows in footer content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotFieldListExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelHeader, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelHeader")]
public sealed class FusionPivotFieldListExcelHeader
{
    /// <summary>Defines the number of rows between the header and grid data.</summary>
    [JsonPropertyName("headerRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HeaderRows { get; init; }

    /// <summary>Defines the rows in header content.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotFieldListExcelRow>? Rows { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelRow, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelRow")]
public sealed class FusionPivotFieldListExcelRow
{
    /// <summary>Defines the cells in a row.</summary>
    [JsonPropertyName("cells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotFieldListExcelCell>? Cells { get; init; }

    /// <summary>Defines the index for cells.</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelStyle")]
public sealed class FusionPivotFieldListExcelStyle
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
    public FusionPivotFieldListExcelBorder? Borders { get; init; }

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
    public FusionPivotFieldListExcelHAlign? HAlign { get; init; }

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
    public FusionPivotFieldListExcelVAlign? VAlign { get; init; }

    /// <summary>Defines the wrapText for cell style.</summary>
    [JsonPropertyName("wrapText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WrapText { get; init; }
}

/// <summary>A value EJ2 takes or answers as ExcelTheme, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "ExcelTheme")]
public sealed class FusionPivotFieldListExcelTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListExcelStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListExcelStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListExcelStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as Hyperlink, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "Hyperlink")]
public sealed class FusionPivotFieldListHyperlink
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

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionPivotFieldListMenuItemModel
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
public sealed class FusionPivotFieldListMultipleExport
{
    /// <summary>Defines the number of blank rows between the multiple grid data.</summary>
    [JsonPropertyName("blankRows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankRows { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListMultipleExportType? Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as MultiplePdfExport, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "MultiplePdfExport")]
public sealed class FusionPivotFieldListMultiplePdfExport
{
    /// <summary>Defines the blank space between the multiple grid data.</summary>
    [JsonPropertyName("blankSpace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BlankSpace { get; init; }

    /// <summary>Indicates whether to append the multiple grid in same sheet or different sheet.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListMultiplePdfExportType? Type { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionPivotFieldListNumberFormatOptions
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
public sealed class FusionPivotFieldListPdfBorder
{
    /// <summary>Defines the border color.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Defines the border dash style.</summary>
    [JsonPropertyName("dashStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfDashStyle? DashStyle { get; init; }

    /// <summary>Defines the line style of border.</summary>
    [JsonPropertyName("lineStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListBorderLineStyle? LineStyle { get; init; }

    /// <summary>Defines the border width.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfContentStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfContentStyle")]
public sealed class FusionPivotFieldListPdfContentStyle
{
    /// <summary>Defines the dash style.</summary>
    [JsonPropertyName("dashStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfDashStyle? DashStyle { get; init; }

    /// <summary>Defines the font size.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Defines the horizontal alignment.</summary>
    [JsonPropertyName("hAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfHAlign? HAlign { get; init; }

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
    public FusionPivotFieldListPdfVAlign? VAlign { get; init; }
}

/// <summary>The event argument that holds configuration details for exporting Pivot Table data to PDF.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-pivotview", "PdfExportProperties")]
public sealed class FusionPivotFieldListPdfExportProperties<TRow>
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
    public FusionPivotFieldListExcelExportPropertiesExportType? ExportType { get; init; }

    /// <summary>Defines the file name for the exported file.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Defines the Pdf footer.</summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfFooter? Footer { get; init; }

    /// <summary>Defines the Pdf header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfHeader? Header { get; init; }

    /// <summary>Defines the hierarchy export mode for the pdf grid.</summary>
    [JsonPropertyName("hierarchyExportMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListHierarchyExportMode? HierarchyExportMode { get; init; }

    /// <summary>Indicates whether to show the hidden columns in exported Pdf.</summary>
    [JsonPropertyName("includeHiddenColumn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHiddenColumn { get; init; }

    /// <summary>Exports multiple grid into the pdf document.</summary>
    [JsonPropertyName("multipleExport")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListMultiplePdfExport? MultipleExport { get; init; }

    /// <summary>Defines the Pdf orientation.</summary>
    [JsonPropertyName("pageOrientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPageOrientation? PageOrientation { get; init; }

    /// <summary>Defines the Pdf page size.</summary>
    [JsonPropertyName("pageSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfPageSize? PageSize { get; init; }

    /// <summary>Defines the IDs of the Pivot Table instances to be exported to PDF.</summary>
    [JsonPropertyName("pivotTableIds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? PivotTableIds { get; init; }

    /// <summary>Defines the theme for exported data.</summary>
    [JsonPropertyName("theme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfTheme? Theme { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfFooter, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfFooter")]
public sealed class FusionPivotFieldListPdfFooter
{
    /// <summary>Defines the footer contents.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotFieldListPdfHeaderFooterContent>? Contents { get; init; }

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
public sealed class FusionPivotFieldListPdfHeader
{
    /// <summary>Defines the header contents.</summary>
    [JsonPropertyName("contents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPivotFieldListPdfHeaderFooterContent>? Contents { get; init; }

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
public sealed class FusionPivotFieldListPdfHeaderFooterContent
{
    /// <summary>Defines the format for customizing page number.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Defines the page number type.</summary>
    [JsonPropertyName("pageNumberType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfPageNumberType? PageNumberType { get; init; }

    /// <summary>Defines the pdf points for drawing line.</summary>
    [JsonPropertyName("points")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfPoints? Points { get; init; }

    /// <summary>Defines the position of the content.</summary>
    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfPosition? Position { get; init; }

    /// <summary>Defines the size of content.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfSize? Size { get; init; }

    /// <summary>Defines the base64 string for image content type.</summary>
    [JsonPropertyName("src")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Src { get; init; }

    /// <summary>Defines the style of content.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfContentStyle? Style { get; init; }

    /// <summary>Defines the content type.</summary>
    [JsonPropertyName("type")]
    public required FusionPivotFieldListContentType Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfPoints, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfPoints")]
public sealed class FusionPivotFieldListPdfPoints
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
public sealed class FusionPivotFieldListPdfPosition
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
public sealed class FusionPivotFieldListPdfSize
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
public sealed class FusionPivotFieldListPdfTheme
{
    /// <summary>Defines the theme style of caption content.</summary>
    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfThemeStyle? Caption { get; init; }

    /// <summary>Defines the style of header content.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfThemeStyle? Header { get; init; }

    /// <summary>Defines the theme style of record content.</summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfThemeStyle? Record { get; init; }
}

/// <summary>A value EJ2 takes or answers as PdfThemeStyle, built in C#.</summary>
[Mirrors("@syncfusion/ej2-grids", "PdfThemeStyle")]
public sealed class FusionPivotFieldListPdfThemeStyle
{
    /// <summary>Defines the bold of theme style.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

    /// <summary>Defines the borders of theme style.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPivotFieldListPdfBorder? Border { get; init; }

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
public sealed class FusionPivotFieldListPivotReportInfo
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListAccumulationLabelPosition>))]
public enum FusionPivotFieldListAccumulationLabelPosition
{
    /// <summary>EJ2's Inside.</summary>
    [JsonStringEnumMemberName("Inside")]
    Inside,

    /// <summary>EJ2's Outside.</summary>
    [JsonStringEnumMemberName("Outside")]
    Outside,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListAccumulationSelectionMode>))]
public enum FusionPivotFieldListAccumulationSelectionMode
{
    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListAggregateTypes>))]
public enum FusionPivotFieldListAggregateTypes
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListAlignment>))]
public enum FusionPivotFieldListAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListAnchor>))]
public enum FusionPivotFieldListAnchor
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListBlobSaveType>))]
public enum FusionPivotFieldListBlobSaveType
{
    /// <summary>EJ2's application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.</summary>
    [JsonStringEnumMemberName("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet,

    /// <summary>EJ2's text/csv.</summary>
    [JsonStringEnumMemberName("text/csv")]
    TextCsv,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListBorderLineStyle>))]
public enum FusionPivotFieldListBorderLineStyle
{
    /// <summary>EJ2's Thick.</summary>
    [JsonStringEnumMemberName("Thick")]
    Thick,

    /// <summary>EJ2's Thin.</summary>
    [JsonStringEnumMemberName("Thin")]
    Thin,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListBorderType>))]
public enum FusionPivotFieldListBorderType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListChartDrawType>))]
public enum FusionPivotFieldListChartDrawType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListChartSelectionMode>))]
public enum FusionPivotFieldListChartSelectionMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListChartSeriesType>))]
public enum FusionPivotFieldListChartSeriesType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListChartShape>))]
public enum FusionPivotFieldListChartShape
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListChartTheme>))]
public enum FusionPivotFieldListChartTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListClipMode>))]
public enum FusionPivotFieldListClipMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListCommandButtonType>))]
public enum FusionPivotFieldListCommandButtonType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListCondition>))]
public enum FusionPivotFieldListCondition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListConnectorType>))]
public enum FusionPivotFieldListConnectorType
{
    /// <summary>EJ2's Curve.</summary>
    [JsonStringEnumMemberName("Curve")]
    Curve,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListContentType>))]
public enum FusionPivotFieldListContentType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListContextMenuItems>))]
public enum FusionPivotFieldListContextMenuItems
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListCsvLineSeparator>))]
public enum FusionPivotFieldListCsvLineSeparator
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListDataLabelIntersectAction>))]
public enum FusionPivotFieldListDataLabelIntersectAction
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListDataSourceType>))]
public enum FusionPivotFieldListDataSourceType
{
    /// <summary>EJ2's CSV.</summary>
    [JsonStringEnumMemberName("CSV")]
    CSV,

    /// <summary>EJ2's JSON.</summary>
    [JsonStringEnumMemberName("JSON")]
    JSON,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListDisplayMode>))]
public enum FusionPivotFieldListDisplayMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListEdgeLabelPlacement>))]
public enum FusionPivotFieldListEdgeLabelPlacement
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListEditMode>))]
public enum FusionPivotFieldListEditMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListEmptyPointMode>))]
public enum FusionPivotFieldListEmptyPointMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListErrorBarDirection>))]
public enum FusionPivotFieldListErrorBarDirection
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListErrorBarMode>))]
public enum FusionPivotFieldListErrorBarMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListErrorBarType>))]
public enum FusionPivotFieldListErrorBarType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListExcelBorderLineStyle>))]
public enum FusionPivotFieldListExcelBorderLineStyle
{
    /// <summary>EJ2's thick.</summary>
    [JsonStringEnumMemberName("thick")]
    Thick,

    /// <summary>EJ2's thin.</summary>
    [JsonStringEnumMemberName("thin")]
    Thin,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListExcelExportPropertiesExportType>))]
public enum FusionPivotFieldListExcelExportPropertiesExportType
{
    /// <summary>EJ2's AllPages.</summary>
    [JsonStringEnumMemberName("AllPages")]
    AllPages,

    /// <summary>EJ2's CurrentPage.</summary>
    [JsonStringEnumMemberName("CurrentPage")]
    CurrentPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListExcelHAlign>))]
public enum FusionPivotFieldListExcelHAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListExcelVAlign>))]
public enum FusionPivotFieldListExcelVAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListFilterType>))]
public enum FusionPivotFieldListFilterType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListFreeze>))]
public enum FusionPivotFieldListFreeze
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListGrandTotalsPosition>))]
public enum FusionPivotFieldListGrandTotalsPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListGridLayout>))]
public enum FusionPivotFieldListGridLayout
{
    /// <summary>EJ2's Compact.</summary>
    [JsonStringEnumMemberName("Compact")]
    Compact,

    /// <summary>EJ2's Tabular.</summary>
    [JsonStringEnumMemberName("Tabular")]
    Tabular,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListGridLine>))]
public enum FusionPivotFieldListGridLine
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListGroupInterval>))]
public enum FusionPivotFieldListGroupInterval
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListGroupModes>))]
public enum FusionPivotFieldListGroupModes
{
    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,

    /// <summary>EJ2's Value.</summary>
    [JsonStringEnumMemberName("Value")]
    Value,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListGroupType>))]
public enum FusionPivotFieldListGroupType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListHierarchyExportMode>))]
public enum FusionPivotFieldListHierarchyExportMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListIconPosition>))]
public enum FusionPivotFieldListIconPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListItemAlign>))]
public enum FusionPivotFieldListItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListItemType>))]
public enum FusionPivotFieldListItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLabelIntersectAction>))]
public enum FusionPivotFieldListLabelIntersectAction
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLabelOverflow>))]
public enum FusionPivotFieldListLabelOverflow
{
    /// <summary>EJ2's Clip.</summary>
    [JsonStringEnumMemberName("Clip")]
    Clip,

    /// <summary>EJ2's Ellipsis.</summary>
    [JsonStringEnumMemberName("Ellipsis")]
    Ellipsis,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLabelPlacement>))]
public enum FusionPivotFieldListLabelPlacement
{
    /// <summary>EJ2's BetweenTicks.</summary>
    [JsonStringEnumMemberName("BetweenTicks")]
    BetweenTicks,

    /// <summary>EJ2's OnTicks.</summary>
    [JsonStringEnumMemberName("OnTicks")]
    OnTicks,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLabelPosition>))]
public enum FusionPivotFieldListLabelPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLegendLayout>))]
public enum FusionPivotFieldListLegendLayout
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLegendMode>))]
public enum FusionPivotFieldListLegendMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLegendPosition>))]
public enum FusionPivotFieldListLegendPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLegendShape>))]
public enum FusionPivotFieldListLegendShape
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLegendTitlePosition>))]
public enum FusionPivotFieldListLegendTitlePosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListLineType>))]
public enum FusionPivotFieldListLineType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListMode>))]
public enum FusionPivotFieldListMode
{
    /// <summary>EJ2's Fixed.</summary>
    [JsonStringEnumMemberName("Fixed")]
    Fixed,

    /// <summary>EJ2's Popup.</summary>
    [JsonStringEnumMemberName("Popup")]
    Popup,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListMultipleAxisMode>))]
public enum FusionPivotFieldListMultipleAxisMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListMultipleExportType>))]
public enum FusionPivotFieldListMultipleExportType
{
    /// <summary>EJ2's AppendToSheet.</summary>
    [JsonStringEnumMemberName("AppendToSheet")]
    AppendToSheet,

    /// <summary>EJ2's NewSheet.</summary>
    [JsonStringEnumMemberName("NewSheet")]
    NewSheet,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListMultiplePdfExportType>))]
public enum FusionPivotFieldListMultiplePdfExportType
{
    /// <summary>EJ2's AppendToPage.</summary>
    [JsonStringEnumMemberName("AppendToPage")]
    AppendToPage,

    /// <summary>EJ2's NewPage.</summary>
    [JsonStringEnumMemberName("NewPage")]
    NewPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListOperators>))]
public enum FusionPivotFieldListOperators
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListOverflowOption>))]
public enum FusionPivotFieldListOverflowOption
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPageOrientation>))]
public enum FusionPivotFieldListPageOrientation
{
    /// <summary>EJ2's Landscape.</summary>
    [JsonStringEnumMemberName("Landscape")]
    Landscape,

    /// <summary>EJ2's Portrait.</summary>
    [JsonStringEnumMemberName("Portrait")]
    Portrait,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPdfDashStyle>))]
public enum FusionPivotFieldListPdfDashStyle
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPdfHAlign>))]
public enum FusionPivotFieldListPdfHAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPdfPageNumberType>))]
public enum FusionPivotFieldListPdfPageNumberType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPdfPageSize>))]
public enum FusionPivotFieldListPdfPageSize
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPdfVAlign>))]
public enum FusionPivotFieldListPdfVAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPivotExportType>))]
public enum FusionPivotFieldListPivotExportType
{
    /// <summary>EJ2's CSV.</summary>
    [JsonStringEnumMemberName("CSV")]
    CSV,

    /// <summary>EJ2's Excel.</summary>
    [JsonStringEnumMemberName("Excel")]
    Excel,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPivotViewExportType>))]
public enum FusionPivotFieldListPivotViewExportType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPrimary>))]
public enum FusionPivotFieldListPrimary
{
    /// <summary>EJ2's Chart.</summary>
    [JsonStringEnumMemberName("Chart")]
    Chart,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListProviderType>))]
public enum FusionPivotFieldListProviderType
{
    /// <summary>EJ2's Relational.</summary>
    [JsonStringEnumMemberName("Relational")]
    Relational,

    /// <summary>EJ2's SSAS.</summary>
    [JsonStringEnumMemberName("SSAS")]
    SSAS,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListPyramidModes>))]
public enum FusionPivotFieldListPyramidModes
{
    /// <summary>EJ2's Linear.</summary>
    [JsonStringEnumMemberName("Linear")]
    Linear,

    /// <summary>EJ2's Surface.</summary>
    [JsonStringEnumMemberName("Surface")]
    Surface,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListRenderMode>))]
public enum FusionPivotFieldListRenderMode
{
    /// <summary>EJ2's Local.</summary>
    [JsonStringEnumMemberName("Local")]
    Local,

    /// <summary>EJ2's Server.</summary>
    [JsonStringEnumMemberName("Server")]
    Server,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListSegment>))]
public enum FusionPivotFieldListSegment
{
    /// <summary>EJ2's X.</summary>
    [JsonStringEnumMemberName("X")]
    X,

    /// <summary>EJ2's Y.</summary>
    [JsonStringEnumMemberName("Y")]
    Y,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListSelectionPattern>))]
public enum FusionPivotFieldListSelectionPattern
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListSizeType>))]
public enum FusionPivotFieldListSizeType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListSorting>))]
public enum FusionPivotFieldListSorting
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListSplineType>))]
public enum FusionPivotFieldListSplineType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListSubTotalsPosition>))]
public enum FusionPivotFieldListSubTotalsPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListSummaryTypes>))]
public enum FusionPivotFieldListSummaryTypes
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListTextOverflow>))]
public enum FusionPivotFieldListTextOverflow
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListTextWrap>))]
public enum FusionPivotFieldListTextWrap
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListTitlePosition>))]
public enum FusionPivotFieldListTitlePosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListToolbar>))]
public enum FusionPivotFieldListToolbar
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListToolbarItems>))]
public enum FusionPivotFieldListToolbarItems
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListTrendlineTypes>))]
public enum FusionPivotFieldListTrendlineTypes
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListView>))]
public enum FusionPivotFieldListView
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListWrapMode>))]
public enum FusionPivotFieldListWrapMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListZIndex>))]
public enum FusionPivotFieldListZIndex
{
    /// <summary>EJ2's Behind.</summary>
    [JsonStringEnumMemberName("Behind")]
    Behind,

    /// <summary>EJ2's Over.</summary>
    [JsonStringEnumMemberName("Over")]
    Over,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPivotFieldListZoomMode>))]
public enum FusionPivotFieldListZoomMode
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
