using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A sparkline: EJ2's Sparkline, a small line, area or column trend that a person hovers for its values.
/// </summary>
[Mirrors("@syncfusion/ej2-charts", "Sparkline")]
public sealed class FusionSparkline : FusionComponent
{
    /// <summary>Triggers before sparkline axis render.</summary>
    public Event<IAxisRenderingEventArgs> AxisRendering => Event<IAxisRenderingEventArgs>();

    /// <summary>To configure Sparkline container area customization.</summary>
    public AxisSettingsModel AxisSettings => LiveObject<AxisSettingsModel>();

    /// <summary>To configure Sparkline points border color and width.</summary>
    public SparklineBorderModel Border => LiveObject<SparklineBorderModel>();

    /// <summary>To configure Sparkline container area customization.</summary>
    public ContainerAreaModel ContainerArea => LiveObject<ContainerAreaModel>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Triggers before the sparkline datalabel render.</summary>
    public Event<IDataLabelRenderingEventArgs> DataLabelRendering => Event<IDataLabelRenderingEventArgs>();

    /// <summary>To configure Sparkline dataLabel configuration.</summary>
    public SparklineDataLabelSettingsModel DataLabelSettings => LiveObject<SparklineDataLabelSettingsModel>();

    /// <summary>To configure sparkline data source.</summary>
    public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

    /// <summary>Destroy the component.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>To configure sparkline series last x value point color.</summary>
    public Property<string> EndPointColor => Property<string>();

    /// <summary>To configure sparkline series fill.</summary>
    public Property<string> Fill => Property<string>();

    /// <summary>To apply internationalization for sparkline.</summary>
    public Property<string?> Format => Property<string?>();

    /// <summary>Get component name.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>To configure Sparkline height.</summary>
    public Property<string> Height => Property<string>();

    /// <summary>To configure sparkline series highest y value point color.</summary>
    public Property<string> HighPointColor => Property<string>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>To configure sparkline line series width.</summary>
    public Property<double> LineWidth => Property<double>();

    /// <summary>Triggers before sparkline render.</summary>
    public Event<ISparklineLoadEventArgs> Load => Event<ISparklineLoadEventArgs>();

    /// <summary>Triggers after sparkline rendered.</summary>
    public Event<ISparklineLoadedEventArgs> Loaded => Event<ISparklineLoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>To configure sparkline series lowest y value point color.</summary>
    public Property<string> LowPointColor => Property<string>();

    /// <summary>Triggers before the sparkline marker render.</summary>
    public Event<IMarkerRenderingEventArgs> MarkerRendering => Event<IMarkerRenderingEventArgs>();

    /// <summary>To configure Sparkline marker configuration.</summary>
    public SparklineMarkerSettingsModel MarkerSettings => LiveObject<SparklineMarkerSettingsModel>();

    /// <summary>To configure sparkline series negative y value point color.</summary>
    public Property<string> NegativePointColor => Property<string>();

    /// <summary>To configure sparkline line series opacity.</summary>
    public Property<double> Opacity => Property<double>();

    /// <summary>To configure Sparkline container area customization.</summary>
    public PaddingModel Padding => LiveObject<PaddingModel>();

    /// <summary>To configure sparkline series color palette.</summary>
    public Property<IReadOnlyList<string>> Palette => Property<IReadOnlyList<string>>();

    /// <summary>Triggers while mouse click on the sparkline point region.</summary>
    public Event<IPointRegionEventArgs> PointRegionMouseClick => Event<IPointRegionEventArgs>();

    /// <summary>Triggers while mouse move on the sparkline point region.</summary>
    public Event<IPointRegionEventArgs> PointRegionMouseMove => Event<IPointRegionEventArgs>();

    /// <summary>Triggers before sparkline points render.</summary>
    public Event<ISparklinePointEventArgs> PointRendering => Event<ISparklinePointEventArgs>();

    /// <summary>Specifies the query for filter the data.</summary>
    public QueryObject Query => LiveObject<QueryObject>(nullable: true);

    /// <summary>To configure Sparkline axis line customization.</summary>
    public LiveObjects<RangeBandSettingsModel> RangeBandSettings => LiveObjects<RangeBandSettingsModel>();

    /// <summary>To configure Sparkline series type.</summary>
    public Property<FusionSparklineSparklineRangePadding> RangePadding => Property<FusionSparklineSparklineRangePadding>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>To render sparkline elements.</summary>
    public void RenderSparkline() => Method();

    /// <summary>Triggers on resizing the sparkline.</summary>
    public Event<ISparklineResizeEventArgs> Resize => Event<ISparklineResizeEventArgs>();

    /// <summary>Triggers before sparkline series render.</summary>
    public Event<ISeriesRenderingEventArgs> SeriesRendering => Event<ISeriesRenderingEventArgs>();

    /// <summary>Triggers while mouse click on the sparkline container.</summary>
    public Event<ISparklineMouseEventArgs> SparklineMouseClick => Event<ISparklineMouseEventArgs>();

    /// <summary>Triggers while mouse move on the sparkline container.</summary>
    public Event<ISparklineMouseEventArgs> SparklineMouseMove => Event<ISparklineMouseEventArgs>();

    /// <summary>Mirrors EJ2's sparklineTooltipModule.</summary>
    public SparklineTooltip SparklineTooltipModule => LiveObject<SparklineTooltip>();

    /// <summary>To configure sparkline series first x value point color.</summary>
    public Property<string> StartPointColor => Property<string>();

    /// <summary>To configure sparkline theme.</summary>
    public Property<FusionSparklineSparklineTheme> Theme => Property<FusionSparklineSparklineTheme>();

    /// <summary>To configure sparkline winloss series tie y value point color.</summary>
    public Property<string> TiePointColor => Property<string>();

    /// <summary>Triggers before sparkline tooltip render.</summary>
    public Event<ITooltipRenderingEventArgs> TooltipInitialize => Event<ITooltipRenderingEventArgs>();

    /// <summary>To configure Sparkline tooltip settings.</summary>
    public SparklineTooltipSettingsModel TooltipSettings => LiveObject<SparklineTooltipSettingsModel>();

    /// <summary>To configure Sparkline series type.</summary>
    public Property<FusionSparklineSparklineType> Type => Property<FusionSparklineSparklineType>();

    /// <summary>To enable the separator.</summary>
    public Property<bool> UseGroupingSeparator => Property<bool>();

    /// <summary>To configure sparkline series value type.</summary>
    public Property<FusionSparklineSparklineValueType> ValueType => Property<FusionSparklineSparklineValueType>();

    /// <summary>To configure Sparkline width.</summary>
    public Property<string> Width => Property<string>();

    /// <summary>To configure sparkline series xName.</summary>
    public Property<string?> XName => Property<string?>();

    /// <summary>To configure sparkline series yName.</summary>
    public Property<string?> YName => Property<string?>();

    /// <summary>Specifies the axis rendering Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAxisRenderingEventArgs")]
    public sealed class IAxisRenderingEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the sparkline axis line color.</summary>
        public Property<string> LineColor => Property<string>();

        /// <summary>Defines the sparkline axis line width.</summary>
        public Property<double> LineWidth => Property<double>();

        /// <summary>Defines the sparkline axis max x.</summary>
        public Property<double> MaxX => Property<double>();

        /// <summary>Defines the sparkline axis max y.</summary>
        public Property<double> MaxY => Property<double>();

        /// <summary>Defines the sparkline axis min x.</summary>
        public Property<double> MinX => Property<double>();

        /// <summary>Defines the sparkline axis min y.</summary>
        public Property<double> MinY => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the sparkline axis value.</summary>
        public Property<double> Value => Property<double>();
    }

    /// <summary>Interface for a class AxisSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AxisSettingsModel")]
    public sealed class AxisSettingsModel : JsObject
    {
        /// <summary>To configure Sparkline axis line settings.</summary>
        public LineSettingsModel LineSettings => LiveObject<LineSettingsModel>(optional: true);

        /// <summary>To configure Sparkline x axis max value.</summary>
        public Property<double> MaxX => Property<double>(optional: true);

        /// <summary>To configure Sparkline y axis max value.</summary>
        public Property<double> MaxY => Property<double>(optional: true);

        /// <summary>To configure Sparkline x axis min value.</summary>
        public Property<double> MinX => Property<double>(optional: true);

        /// <summary>To configure Sparkline y axis min value.</summary>
        public Property<double> MinY => Property<double>(optional: true);

        /// <summary>To configure Sparkline horizontal axis line position.</summary>
        public Property<double> Value => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SparklineBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SparklineBorderModel")]
    public sealed class SparklineBorderModel : JsObject
    {
        /// <summary>The color of the border that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>The width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ContainerArea.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ContainerAreaModel")]
    public sealed class ContainerAreaModel : JsObject
    {
        /// <summary>To configure Sparkline background color.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>To configure Sparkline border color and width.</summary>
        public SparklineBorderModel Border => LiveObject<SparklineBorderModel>(optional: true);
    }

    /// <summary>Specifies the sparkline datalabel rendering Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IDataLabelRenderingEventArgs")]
    public sealed class IDataLabelRenderingEventArgs : JsObject
    {
        /// <summary>Defines the current sparkline label rect border.</summary>
        public SparklineBorderModel Border => LiveObject<SparklineBorderModel>(optional: true);

        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current sparkline label text color.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Defines the current sparkline label rect fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current sparkline label point index.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>Defines the current sparkline label text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the current sparkline label text location x.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Defines the current sparkline label text location y.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SparklineDataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SparklineDataLabelSettingsModel")]
    public sealed class SparklineDataLabelSettingsModel : JsObject
    {
        /// <summary>To configure Sparkline dataLabel border color and width.</summary>
        public SparklineBorderModel Border => LiveObject<SparklineBorderModel>(optional: true);

        /// <summary>To change the edge dataLabel placement.</summary>
        public Property<FusionSparklineEdgeLabelMode> EdgeLabelMode => Property<FusionSparklineEdgeLabelMode>(optional: true);

        /// <summary>To configure the dataLabel fill color.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>To configure the dataLabel format the value.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>To configure Sparkline dataLabel offset.</summary>
        public LabelOffsetModel Offset => LiveObject<LabelOffsetModel>(optional: true);

        /// <summary>To configure the dataLabel opacity.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>To configure Sparkline dataLabel text styles.</summary>
        public SparklineFontModel TextStyle => LiveObject<SparklineFontModel>(optional: true);

        /// <summary>To toggle the dataLabel visibility.</summary>
        public Property<IReadOnlyList<FusionSparklineVisible>> Visible => Property<IReadOnlyList<FusionSparklineVisible>>(optional: true);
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

    /// <summary>Specifies the Load Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISparklineLoadEventArgs")]
    public sealed class ISparklineLoadEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the Loaded Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISparklineLoadedEventArgs")]
    public sealed class ISparklineLoadedEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the sparkline marker rendering Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IMarkerRenderingEventArgs")]
    public sealed class IMarkerRenderingEventArgs : JsObject
    {
        /// <summary>Defines the current sparkline marker border.</summary>
        public SparklineBorderModel Border => LiveObject<SparklineBorderModel>(optional: true);

        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current sparkline marker fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current sparkline label point index.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>Defines the sparkline marker radius.</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Defines the current sparkline marker location x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current sparkline marker location y.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Interface for a class SparklineMarkerSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SparklineMarkerSettingsModel")]
    public sealed class SparklineMarkerSettingsModel : JsObject
    {
        /// <summary>To configure Sparkline marker border color and width.</summary>
        public SparklineBorderModel Border => LiveObject<SparklineBorderModel>(optional: true);

        /// <summary>To configure the marker fill color.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>To configure the marker opacity.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>To configure the marker size.</summary>
        public Property<double> Size => Property<double>(optional: true);

        /// <summary>To toggle the marker visibility.</summary>
        public Property<IReadOnlyList<FusionSparklineVisible>> Visible => Property<IReadOnlyList<FusionSparklineVisible>>(optional: true);
    }

    /// <summary>Interface for a class Padding.</summary>
    [Mirrors("@syncfusion/ej2-charts", "PaddingModel")]
    public sealed class PaddingModel : JsObject
    {
        /// <summary>To configure Sparkline bottom padding.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>To configure Sparkline left padding.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>To configure Sparkline right padding.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>To configure Sparkline top padding.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Specifies the sparkline mouse point region Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IPointRegionEventArgs")]
    public sealed class IPointRegionEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current sparkline mouse event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the sparkline point index region event.</summary>
        public Property<int> PointIndex => Property<int>();
    }

    /// <summary>Specifies the sparkline point related Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISparklinePointEventArgs")]
    public sealed class ISparklinePointEventArgs : JsObject
    {
        /// <summary>Defines the current sparkline point border.</summary>
        public SparklineBorderModel Border => LiveObject<SparklineBorderModel>();

        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current sparkline point fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current sparkline point index.</summary>
        public Property<int> PointIndex => Property<int>();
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

    /// <summary>Interface for a class RangeBandSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RangeBandSettingsModel")]
    public sealed class RangeBandSettingsModel : JsObject
    {
        /// <summary>To configure sparkline rangeband color.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>To configure sparkline end range.</summary>
        public Property<double> EndRange => Property<double>(optional: true);

        /// <summary>To configure sparkline rangeband opacity.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>To configure sparkline start range.</summary>
        public Property<double> StartRange => Property<double>(optional: true);
    }

    /// <summary>Sparkline Resize event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISparklineResizeEventArgs")]
    public sealed class ISparklineResizeEventArgs : JsObject
    {
        /// <summary>Defines the current size of the sparkline.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Defines the name of the Event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the previous size of the sparkline.</summary>
        public Size PreviousSize => LiveObject<Size>();
    }

    /// <summary>Specifies the sparkline series rendering Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISeriesRenderingEventArgs")]
    public sealed class ISeriesRenderingEventArgs : JsObject
    {
        /// <summary>Defines the current sparkline series border.</summary>
        public SparklineBorderModel Border => LiveObject<SparklineBorderModel>();

        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the sparkline series fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the sparkline series line width for applicable line and area.</summary>
        public Property<double> LineWidth => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the sparkline mouse related Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISparklineMouseEventArgs")]
    public sealed class ISparklineMouseEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current sparkline mouse event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Sparkline Tooltip Module.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SparklineTooltip")]
    public sealed class SparklineTooltip : JsObject
    {
        /// <summary>To destroy the tooltip.</summary>
        public void Destroy() => Method();

        /// <summary>To render tooltip.</summary>
        public void RenderTooltip(Arg<FusionSparklineSparkValues> points) => Method([points]);
    }

    /// <summary>Sparkline tooltip event args.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ITooltipRenderingEventArgs")]
    public sealed class ITooltipRenderingEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines tooltip text.</summary>
        public Property<IReadOnlyList<string>> Text => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines tooltip text style.</summary>
        public SparklineFontModel TextStyle => LiveObject<SparklineFontModel>(optional: true);
    }

    /// <summary>Interface for a class SparklineTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SparklineTooltipSettingsModel")]
    public sealed class SparklineTooltipSettingsModel : JsObject
    {
        /// <summary>To configure tooltip border color and width.</summary>
        public SparklineBorderModel Border => LiveObject<SparklineBorderModel>(optional: true);

        /// <summary>To customize the tooltip fill color.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>To customize the tooltip format.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>To customize the tooltip template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>To configure tooltip text styles.</summary>
        public SparklineFontModel TextStyle => LiveObject<SparklineFontModel>(optional: true);

        /// <summary>To configure the tracker line options.</summary>
        public TrackLineSettingsModel TrackLineSettings => LiveObject<TrackLineSettingsModel>(optional: true);

        /// <summary>Toggle the tooltip visibility.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class LineSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LineSettingsModel")]
    public sealed class LineSettingsModel : JsObject
    {
        /// <summary>To configure the sparkline axis line color.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>To configure the sparkline axis line dashArray.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>To configure the sparkline axis line opacity.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>To toggle the axis line visibility.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>To configure the sparkline axis line width.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class LabelOffset.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LabelOffsetModel")]
    public sealed class LabelOffsetModel : JsObject
    {
        /// <summary>To move the datalabel horizontally.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>To move the datalabel vertically.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SparklineFont.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SparklineFontModel")]
    public sealed class SparklineFontModel : JsObject
    {
        /// <summary>Color for the text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>FontFamily for the text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>FontStyle for the text.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>FontWeight for the text.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Opacity for the text.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Font size for the text.</summary>
        public Property<string> Size => Property<string>(optional: true);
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

    /// <summary>sparkline internal use of Size type.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>height of the size.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class TrackLineSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TrackLineSettingsModel")]
    public sealed class TrackLineSettingsModel : JsObject
    {
        /// <summary>To config the tracker line color.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Toggle the tracker line visibility.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>To config the tracker line width.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionSparklineDateFormatOptions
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

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionSparklineNumberFormatOptions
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

/// <summary>Sparkline internal rendering options.</summary>
[Mirrors("@syncfusion/ej2-charts", "SparkValues")]
public sealed class FusionSparklineSparkValues
{
    /// <summary>EJ2's degree.</summary>
    [JsonPropertyName("degree")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Degree { get; init; }

    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>EJ2's markerPosition.</summary>
    [JsonPropertyName("markerPosition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MarkerPosition { get; init; }

    /// <summary>EJ2's percent.</summary>
    [JsonPropertyName("percent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Percent { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>EJ2's x.</summary>
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>EJ2's xVal.</summary>
    [JsonPropertyName("xVal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? XVal { get; init; }

    /// <summary>EJ2's y.</summary>
    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }

    /// <summary>EJ2's yVal.</summary>
    [JsonPropertyName("yVal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? YVal { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSparklineEdgeLabelMode>))]
public enum FusionSparklineEdgeLabelMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSparklineSparklineRangePadding>))]
public enum FusionSparklineSparklineRangePadding
{
    /// <summary>EJ2's Additional.</summary>
    [JsonStringEnumMemberName("Additional")]
    Additional,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSparklineSparklineTheme>))]
public enum FusionSparklineSparklineTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSparklineSparklineType>))]
public enum FusionSparklineSparklineType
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

    /// <summary>EJ2's Pie.</summary>
    [JsonStringEnumMemberName("Pie")]
    Pie,

    /// <summary>EJ2's WinLoss.</summary>
    [JsonStringEnumMemberName("WinLoss")]
    WinLoss,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSparklineSparklineValueType>))]
public enum FusionSparklineSparklineValueType
{
    /// <summary>EJ2's Category.</summary>
    [JsonStringEnumMemberName("Category")]
    Category,

    /// <summary>EJ2's DateTime.</summary>
    [JsonStringEnumMemberName("DateTime")]
    DateTime,

    /// <summary>EJ2's Numeric.</summary>
    [JsonStringEnumMemberName("Numeric")]
    Numeric,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSparklineVisible>))]
public enum FusionSparklineVisible
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's End.</summary>
    [JsonStringEnumMemberName("End")]
    End,

    /// <summary>EJ2's High.</summary>
    [JsonStringEnumMemberName("High")]
    High,

    /// <summary>EJ2's Low.</summary>
    [JsonStringEnumMemberName("Low")]
    Low,

    /// <summary>EJ2's Negative.</summary>
    [JsonStringEnumMemberName("Negative")]
    Negative,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Start.</summary>
    [JsonStringEnumMemberName("Start")]
    Start,
}
