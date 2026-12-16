using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A stock chart: EJ2's StockChart, a series of readings over days that a person hovers, zooms and narrows to a period.
/// </summary>
[Mirrors("@syncfusion/ej2-charts", "StockChart")]
public sealed class FusionStockChart : FusionComponent
{
    /// <summary>The configuration for annotation in chart.</summary>
    public LiveObjects<StockChartAnnotationSettingsModel> Annotations => LiveObjects<StockChartAnnotationSettingsModel>();

    /// <summary>Secondary axis collection for the stockChart.</summary>
    public LiveObjects<StockChartAxisModel> Axes => LiveObjects<StockChartAxisModel>();

    /// <summary>Triggers before each axis label is rendered.</summary>
    public Event<IAxisLabelRenderEventArgs> AxisLabelRender => Event<IAxisLabelRenderEventArgs>();

    /// <summary>The background color of the stockChart that accepts value in hex and rgba as a valid CSS color string.</summary>
    public Property<string?> Background => Property<string?>();

    /// <summary>Triggers before the export process begins.</summary>
    public Event<IExportEventArgs> BeforeExport => Event<IExportEventArgs>();

    /// <summary>Options for customizing the color and width of the stockChart border.</summary>
    public StockChartBorderModel Border => LiveObject<StockChartBorderModel>();

    /// <summary>Options for configuring the border and background of the stockChart area.</summary>
    public StockChartAreaModel ChartArea => LiveObject<StockChartAreaModel>();

    /// <summary>Module Injection for components.</summary>
    public void ChartModuleInjection() => Method();

    /// <summary>Options for customizing the crosshair of the chart.</summary>
    public CrosshairSettingsModel Crosshair => LiveObject<CrosshairSettingsModel>();

    /// <summary>Triggers before the crosshairtooltip for the series is rendered.</summary>
    public Event<ICrosshairLabelRenderEventArgs> CrosshairLabelRender => Event<ICrosshairLabelRenderEventArgs>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Specifies the DataSource for the stockChart.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Destroy method.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Custom Range.</summary>
    public Property<bool> EnableCustomRange => Property<bool>();

    /// <summary>It specifies whether the periodSelector to be rendered in financial chart.</summary>
    public Property<bool> EnablePeriodSelector => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>It specifies whether the range navigator to be rendered in financial chart.</summary>
    public Property<bool> EnableSelector => Property<bool>();

    /// <summary>It specifies the types of Export types in financial chart.</summary>
    public Property<IReadOnlyList<FusionStockChartExportType>> ExportType => Property<IReadOnlyList<FusionStockChartExportType>>();

    /// <summary>Get component name.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>The height of the stockChart as a string accepts input both as '100px' or '100%'.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>It specifies the types of indicators in financial chart.</summary>
    public Property<IReadOnlyList<FusionStockChartTechnicalIndicators>> IndicatorType => Property<IReadOnlyList<FusionStockChartTechnicalIndicators>>();

    /// <summary>Defines the collection of technical indicators, that are used in financial markets.</summary>
    public LiveObjects<StockChartIndicatorModel> Indicators => LiveObjects<StockChartIndicatorModel>();

    /// <summary>Mirrors EJ2's isDateTimeCategory.</summary>
    public Property<bool> IsDateTimeCategory => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>If set true, enables the multi selection in chart.</summary>
    public Property<bool> IsMultiSelect => Property<bool>();

    /// <summary>If set true, enables the animation in chart.</summary>
    public Property<bool> IsSelect => Property<bool>();

    /// <summary>Mirrors EJ2's isStockChartRendered.</summary>
    public Property<bool> IsStockChartRendered => Property<bool>();

    /// <summary>It specifies whether the stockChart should be render in transposed manner or not.</summary>
    public Property<bool> IsTransposed => Property<bool>();

    /// <summary>Triggers after click on legend.</summary>
    public Event<IStockLegendClickEventArgs> LegendClick => Event<IStockLegendClickEventArgs>();

    /// <summary>Triggers before the legend is rendered.</summary>
    public Event<IStockLegendRenderEventArgs> LegendRender => Event<IStockLegendRenderEventArgs>();

    /// <summary>Options for customizing the legend of the stockChart.</summary>
    public StockChartLegendSettingsModel LegendSettings => LiveObject<StockChartLegendSettingsModel>();

    /// <summary>Triggers before the range navigator rendering.</summary>
    public Event<IStockChartEventArgs> Load => Event<IStockChartEventArgs>();

    /// <summary>Triggers after the range navigator rendering.</summary>
    public Event<IStockChartEventArgs> Loaded => Event<IStockChartEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Overall SVG.</summary>
    public ElementObject MainObject => LiveObject<ElementObject>();

    /// <summary>Options to customize left, right, top and bottom margins of the stockChart.</summary>
    public StockMarginModel Margin => LiveObject<StockMarginModel>();

    /// <summary>Specifies the template to be displayed when the chart has no data.</summary>
    public WriteOnly<string> NoDataTemplate => WriteOnly<string>();

    /// <summary>Triggers after the zoom selection is completed.</summary>
    public Event<IZoomingEventArgs> OnZooming => Event<IZoomingEventArgs>();

    /// <summary>To configure period selector options.</summary>
    public LiveObjects<PeriodsModel> Periods => LiveObjects<PeriodsModel>();

    /// <summary>Triggers on point click.</summary>
    public Event<IPointEventArgs> PointClick => Event<IPointEventArgs>();

    /// <summary>Triggers on point move.</summary>
    public Event<IPointEventArgs> PointMove => Event<IPointEventArgs>();

    /// <summary>Options to configure the horizontal axis.</summary>
    public StockChartAxisModel PrimaryXAxis => LiveObject<StockChartAxisModel>();

    /// <summary>Options to configure the vertical axis.</summary>
    public StockChartAxisModel PrimaryYAxis => LiveObject<StockChartAxisModel>();

    /// <summary>Triggers if the range is changed.</summary>
    public Event<IRangeChangeEventArgs> RangeChange => Event<IRangeChangeEventArgs>();

    /// <summary>To change the range for chart.</summary>
    public void RangeChanged(Arg<double> updatedStart, Arg<double> updatedEnd) => Method([updatedStart, updatedEnd]);

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Render period selector.</summary>
    public void RenderPeriodSelector() => Method();

    /// <summary>Mirrors EJ2's resizeTo.</summary>
    public Property<double> ResizeTo => Property<double>();

    /// <summary>Options to split stockChart into multiple plotting areas horizontally.</summary>
    public LiveObjects<StockChartRowModel> Rows => LiveObjects<StockChartRowModel>();

    /// <summary>Specifies the point indexes to be selected while loading a chart.</summary>
    public LiveObjects<StockChartIndexesModel> SelectedDataIndexes => LiveObjects<StockChartIndexesModel>();

    /// <summary>Specifies whether series or data point has to be selected.</summary>
    public Property<FusionStockChartSelectionMode> SelectionMode => Property<FusionStockChartSelectionMode>();

    /// <summary>Triggers before render the selector.</summary>
    public Event<IRangeSelectorRenderEventArgs> SelectorRender => Event<IRangeSelectorRenderEventArgs>();

    /// <summary>The configuration for series in the stockChart.</summary>
    public LiveObjects<StockSeriesModel> Series => LiveObjects<StockSeriesModel>();

    /// <summary>Triggers before the series is rendered.</summary>
    public Event<ISeriesRenderEventArgs> SeriesRender => Event<ISeriesRenderEventArgs>();

    /// <summary>It specifies the types of series in financial chart.</summary>
    public Property<IReadOnlyList<FusionStockChartChartSeriesType>> SeriesType => Property<IReadOnlyList<FusionStockChartChartSeriesType>>();

    /// <summary>Mirrors EJ2's sortedData.</summary>
    public Property<IReadOnlyList<double>> SortedData => Property<IReadOnlyList<double>>();

    /// <summary>DataManager Success.</summary>
    public void StockChartDataManagerSuccess() => Method();

    /// <summary>Triggers on clicking the stock chart.</summary>
    public Event<IMouseEventArgs> StockChartMouseClick => Event<IMouseEventArgs>();

    /// <summary>Triggers on mouse down.</summary>
    public Event<IMouseEventArgs> StockChartMouseDown => Event<IMouseEventArgs>();

    /// <summary>Triggers when cursor leaves the chart.</summary>
    public Event<IMouseEventArgs> StockChartMouseLeave => Event<IMouseEventArgs>();

    /// <summary>Triggers on hovering the stock chart.</summary>
    public Event<IMouseEventArgs> StockChartMouseMove => Event<IMouseEventArgs>();

    /// <summary>Triggers on mouse up.</summary>
    public Event<IMouseEventArgs> StockChartMouseUp => Event<IMouseEventArgs>();

    /// <summary>Triggers before the series is rendered.</summary>
    public Event<IStockEventRenderArgs> StockEventRender => Event<IStockEventRenderArgs>();

    /// <summary>The configuration for stock events in the stockChart.</summary>
    public LiveObjects<StockEventsSettingsModel> StockEvents => LiveObjects<StockEventsSettingsModel>();

    /// <summary>legendModule is used to manipulate and add legend to the Stockchart.</summary>
    public StockLegend StockLegendModule => LiveObject<StockLegend>();

    /// <summary>Mirrors EJ2's tempSeriesType.</summary>
    public Property<IReadOnlyList<FusionStockChartChartSeriesType>> TempSeriesType => Property<IReadOnlyList<FusionStockChartChartSeriesType>>();

    /// <summary>Specifies the theme for the stockChart.</summary>
    public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>();

    /// <summary>Title of the chart.</summary>
    public Property<string> Title => Property<string>();

    /// <summary>Options for customizing the title of the Chart.</summary>
    public StockChartFontModel TitleStyle => LiveObject<StockChartFontModel>();

    /// <summary>Options for customizing the tooltip of the chart.</summary>
    public StockTooltipSettingsModel Tooltip => LiveObject<StockTooltipSettingsModel>();

    /// <summary>Triggers before the tooltip for series is rendered.</summary>
    public Event<ITooltipRenderEventArgs> TooltipRender => Event<ITooltipRenderEventArgs>();

    /// <summary>It specifies the types of trendline types in financial chart.</summary>
    public Property<IReadOnlyList<FusionStockChartTrendlineTypes>> TrendlineType => Property<IReadOnlyList<FusionStockChartTrendlineTypes>>();

    /// <summary>The width of the stockChart as a string accepts input as both like '100px' or '100%'.</summary>
    public Property<string?> Width => Property<string?>();

    /// <summary>private.</summary>
    public Property<bool> ZoomChange => Property<bool>();

    /// <summary>Options to enable the zooming feature in the chart.</summary>
    public ZoomSettingsModel ZoomSettings => LiveObject<ZoomSettingsModel>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Overall SVG.</summary>
    public ReadOnly<ElementObject> MainObjectSource => ReadOnly<ElementObject>(name: "mainObject");

    /// <summary>Interface for a class StockChartAnnotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartAnnotationSettingsModel")]
    public sealed class StockChartAnnotationSettingsModel : JsObject
    {
        /// <summary>Content of the annotation, which accepts the id of the custom element.</summary>
        public Property<string?> Content => Property<string?>(optional: true);

        /// <summary>Specifies the coordinate units of the annotation.</summary>
        public Property<FusionStockChartUnits> CoordinateUnits => Property<FusionStockChartUnits>(optional: true);

        /// <summary>Information about annotation for assistive technology.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>Specifies the alignment of the annotation.</summary>
        public Property<FusionStockChartAlignment> HorizontalAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>Specifies the regions of the annotation.</summary>
        public Property<FusionStockChartRegions> Region => Property<FusionStockChartRegions>(optional: true);

        /// <summary>Specifies the position of the annotation.</summary>
        public Property<FusionStockChartChart3DDataLabelPosition> VerticalAlignment => Property<FusionStockChartChart3DDataLabelPosition>(optional: true);

        /// <summary>if set coordinateUnit as Pixel X specifies the axis value else is specifies pixel or percentage of coordinate.</summary>
        public WriteOnly<DateTime> XDate => WriteOnly<DateTime>(name: "x", optional: true);

        /// <summary>if set coordinateUnit as Pixel X specifies the axis value else is specifies pixel or percentage of coordinate.</summary>
        public WriteOnly<double> XNumber => WriteOnly<double>(name: "x", optional: true);

        /// <summary>if set coordinateUnit as Pixel X specifies the axis value else is specifies pixel or percentage of coordinate.</summary>
        public WriteOnly<string> X => WriteOnly<string>(optional: true);

        /// <summary>The name of horizontal axis associated with the annotation.</summary>
        public Property<string?> XAxisName => Property<string?>(optional: true);

        /// <summary>if set coordinateUnit as Pixel Y specifies the axis value else is specifies pixel or percentage of coordinate.</summary>
        public WriteOnly<double> YNumber => WriteOnly<double>(name: "y", optional: true);

        /// <summary>if set coordinateUnit as Pixel Y specifies the axis value else is specifies pixel or percentage of coordinate.</summary>
        public WriteOnly<string> Y => WriteOnly<string>(optional: true);

        /// <summary>The name of vertical axis associated with the annotation.</summary>
        public Property<string?> YAxisName => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class StockChartAxis.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartAxisModel")]
    public sealed class StockChartAxisModel : JsObject
    {
        /// <summary>The polar radar radius position.</summary>
        public Property<double> Coefficient => Property<double>(optional: true);

        /// <summary>Specifies axis name with which the axis line has to be crossed.</summary>
        public Property<string?> CrossesInAxis => Property<string?>(optional: true);

        /// <summary>Options to customize the crosshair ToolTip.</summary>
        public CrosshairTooltipModel CrosshairTooltip => LiveObject<CrosshairTooltipModel>(optional: true);

        /// <summary>Description for axis and its element.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>With this property, you can request axis to calculate intervals approximately equal to your specified interval.</summary>
        public Property<double?> DesiredIntervals => Property<double?>(optional: true);

        /// <summary>Specifies the position of labels at the edge of the axis.They are, None: No action will be performed.</summary>
        public Property<FusionStockChartEdgeLabelPlacement> EdgeLabelPlacement => Property<FusionStockChartEdgeLabelPlacement>(optional: true);

        /// <summary>If set to true, axis interval will be calculated automatically with respect to the zoomed range.</summary>
        public Property<bool> EnableAutoIntervalOnZooming => Property<bool>(optional: true);

        /// <summary>Specifies the Trim property for an axis.</summary>
        public Property<bool> EnableTrim => Property<bool>(optional: true);

        /// <summary>Specifies the interval for an axis.</summary>
        public Property<double?> Interval => Property<double?>(optional: true);

        /// <summary>Specifies the types like Years, Months, Days, Hours, Minutes, Seconds in date time axis.They are, Auto: Defines the interval of the axis based on data.</summary>
        public Property<FusionStockChartIntervalType> IntervalType => Property<FusionStockChartIntervalType>(optional: true);

        /// <summary>It specifies whether the axis to be rendered in inversed manner or not.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Used to format the axis label that accepts any global string format like 'C', 'n1', 'P' etc.</summary>
        public Property<string> LabelFormat => Property<string>(optional: true);

        /// <summary>Specifies the actions like Hide, Rotate45, and Rotate90 when the axis labels intersect with each other.They are, None: Shows all the labels.</summary>
        public Property<FusionStockChartLabelIntersectAction> LabelIntersectAction => Property<FusionStockChartLabelIntersectAction>(optional: true);

        /// <summary>Specifies the placement of a label for category axis.</summary>
        public Property<FusionStockChartLabelPlacement> LabelPlacement => Property<FusionStockChartLabelPlacement>(optional: true);

        /// <summary>Specifies the placement of a labels to the axis line.</summary>
        public Property<FusionStockChartAccumulationLabelPosition> LabelPosition => Property<FusionStockChartAccumulationLabelPosition>(optional: true);

        /// <summary>The angle to which the axis label gets rotated.</summary>
        public Property<double> LabelRotation => Property<double>(optional: true);

        /// <summary>Options to customize the axis label.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Options for customizing axis lines.</summary>
        public AxisLineModel LineStyle => LiveObject<AxisLineModel>(optional: true);

        /// <summary>The base value for logarithmic axis.</summary>
        public Property<double> LogBase => Property<double>(optional: true);

        /// <summary>Options for customizing major grid lines.</summary>
        public MajorGridLinesModel MajorGridLines => LiveObject<MajorGridLinesModel>(optional: true);

        /// <summary>Options for customizing major tick lines.</summary>
        public MajorTickLinesModel MajorTickLines => LiveObject<MajorTickLinesModel>(optional: true);

        /// <summary>Specifies the maximum width of an axis label.</summary>
        public Property<double> MaximumLabelWidth => Property<double>(optional: true);

        /// <summary>The maximum number of label count per 100 pixels with respect to the axis length.</summary>
        public Property<double> MaximumLabels => Property<double>(optional: true);

        /// <summary>Options for customizing minor grid lines.</summary>
        public MinorGridLinesModel MinorGridLines => LiveObject<MinorGridLinesModel>(optional: true);

        /// <summary>Options for customizing minor tick lines.</summary>
        public MinorTickLinesModel MinorTickLines => LiveObject<MinorTickLinesModel>(optional: true);

        /// <summary>Specifies the number of minor ticks per interval.</summary>
        public Property<double> MinorTicksPerInterval => Property<double>(optional: true);

        /// <summary>Unique identifier of an axis.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>If set to true, the axis will render at the opposite side of its default position.</summary>
        public Property<bool> OpposedPosition => Property<bool>(optional: true);

        /// <summary>Specifies whether axis elements like axis labels, axis title, etc has to be crossed with axis line.</summary>
        public Property<bool> PlaceNextToAxisLine => Property<bool>(optional: true);

        /// <summary>Left and right padding for the plot area in pixels.</summary>
        public Property<double> PlotOffset => Property<double>(optional: true);

        /// <summary>Specifies the padding for the axis range in terms of interval.They are, none: Padding cannot be applied to the axis.</summary>
        public Property<FusionStockChartChartRangePadding> RangePadding => Property<FusionStockChartChartRangePadding>(optional: true);

        /// <summary>Specifies the index of the row where the axis is associated, when the chart area is divided into multiple plot areas by using rows.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Specifies the skeleton format in which the dateTime format will process.</summary>
        public Property<string> Skeleton => Property<string>(optional: true);

        /// <summary>It specifies the type of format to be used in dateTime format process.</summary>
        public Property<FusionStockChartSkeletonType> SkeletonType => Property<FusionStockChartSkeletonType>(optional: true);

        /// <summary>Specifies the number of columns or rows an axis has to span horizontally or vertically.</summary>
        public Property<double> Span => Property<double>(optional: true);

        /// <summary>The start angle for the series.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);

        /// <summary>Specifies the stripLine collection for the axis.</summary>
        public LiveObjects<StockChartStripLineSettingsModel> StripLines => LiveObjects<StockChartStripLineSettingsModel>(optional: true);

        /// <summary>TabIndex value for the axis.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the placement of a ticks to the axis line.</summary>
        public Property<FusionStockChartAccumulationLabelPosition> TickPosition => Property<FusionStockChartAccumulationLabelPosition>(optional: true);

        /// <summary>Specifies the title of an axis.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Options for customizing the axis title.</summary>
        public StockChartFontModel TitleStyle => LiveObject<StockChartFontModel>(optional: true);

        /// <summary>Specifies the data types that the axis can handle: Double: This type is used for rendering a numeric axis to accommodate numeric data.</summary>
        public Property<FusionStockChartValueType> ValueType => Property<FusionStockChartValueType>(optional: true);

        /// <summary>If set to true, axis label will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>The axis is scaled by this factor.</summary>
        public Property<double> ZoomFactor => Property<double>(optional: true);

        /// <summary>Position of the zoomed axis.</summary>
        public Property<double> ZoomPosition => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IAxisLabelRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAxisLabelRenderEventArgs")]
    public sealed class IAxisLabelRenderEventArgs : JsObject
    {
        /// <summary>Defines the axis to which the label belongs.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the font style of the axis label.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the text of the axis label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the value associated with the axis label.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Defines the axis to which the label belongs.</summary>
        public ReadOnly<Axis> AxisSource => ReadOnly<Axis>(name: "axis");
    }

    /// <summary>Provides the event arguments for the chart export functionality.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IExportEventArgs")]
    public sealed class IExportEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines additional properties related to the Excel export functionality.</summary>
        public ExcelProperties ExcelProperties => LiveObject<ExcelProperties>(optional: true);

        /// <summary>Specifies the height of the exported chart in pixels.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the width of the exported chart in pixels.</summary>
        public ReadOnly<double?> Width => ReadOnly<double?>();
    }

    /// <summary>Interface for a class StockChartBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartBorderModel")]
    public sealed class StockChartBorderModel : JsObject
    {
        /// <summary>The color of the border that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>The width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class StockChartArea.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartAreaModel")]
    public sealed class StockChartAreaModel : JsObject
    {
        /// <summary>The background of the chart area that accepts value in hex and rgba as a valid CSS color string..</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options to customize the border of the chart area.</summary>
        public StockChartBorderModel Border => LiveObject<StockChartBorderModel>(optional: true);

        /// <summary>The opacity for background.</summary>
        public Property<double> Opacity => Property<double>(optional: true);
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
        public Property<FusionStockChartLineType> LineType => Property<FusionStockChartLineType>(optional: true);

        /// <summary>Specifies the opacity level for the crosshair, which controls its transparency.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Enables or disables the crosshair snap behavior.</summary>
        public Property<bool> SnapToData => Property<bool>(optional: true);

        /// <summary>The color of the vertical crosshair line accepts values in hex and rgba as valid CSS color strings.</summary>
        public Property<string> VerticalLineColor => Property<string>(optional: true);
    }

    /// <summary>Provides the event arguments for crosshair label render in both Chart and StockChart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ICrosshairLabelRenderEventArgs")]
    public sealed class ICrosshairLabelRenderEventArgs : JsObject
    {
        /// <summary>Defines the axis name associated with the crosshair label.</summary>
        public Property<string> AxisName => Property<string>(optional: true);

        /// <summary>Indicates the orientation of the axis associated with the label.</summary>
        public Property<FusionStockChartAxisOrientation> AxisOrientation => Property<FusionStockChartAxisOrientation>(optional: true);

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the background fill color of the label (if supported).</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Defines the text to be displayed in the crosshair label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies the text style for the label (if supported).</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Interface for a class StockChartIndicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartIndicatorModel")]
    public sealed class StockChartIndicatorModel : JsObject
    {
        /// <summary>Options to customizing animation for the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>Options for customizing the BollingerBand in the indicator.</summary>
        public Property<string> BandColor => Property<string>(optional: true);

        /// <summary>The DataSource field that contains the close value of y It is applicable for series and technical indicators.</summary>
        public Property<string> Close => Property<string>(optional: true);

        /// <summary>Defines the period, the price changes over which will define the %D value in stochastic indicators.</summary>
        public Property<double> DPeriod => Property<double>(optional: true);

        /// <summary>Defines the pattern of dashes and gaps to stroke the lines in Line type series.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Specifies the DataSource for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Sets the fast period to define the Macd line.</summary>
        public Property<double> FastPeriod => Property<double>(optional: true);

        /// <summary>Defines the field to compare the current value with previous values.</summary>
        public Property<FusionStockChartFinancialDataFields> Field => Property<FusionStockChartFinancialDataFields>(optional: true);

        /// <summary>The fill color for the series that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>The DataSource field that contains the high value of y It is applicable for series and technical indicators.</summary>
        public Property<string> High => Property<string>(optional: true);

        /// <summary>Defines the look back period, the price changes over which will define the %K value in stochastic indicators.</summary>
        public Property<double> KPeriod => Property<double>(optional: true);

        /// <summary>Applies a linear gradient fill to the series.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>The DataSource field that contains the low value of y It is applicable for series and technical indicators.</summary>
        public Property<string> Low => Property<string>(optional: true);

        /// <summary>Defines the appearance of lower line in technical indicators.</summary>
        public ConnectorModel LowerLine => LiveObject<ConnectorModel>(optional: true);

        /// <summary>Defines the appearance of the the MacdLine of Macd indicator.</summary>
        public StockChartConnectorModel MacdLine => LiveObject<StockChartConnectorModel>(optional: true);

        /// <summary>Defines the color of the negative bars in Macd indicators.</summary>
        public Property<string> MacdNegativeColor => Property<string>(optional: true);

        /// <summary>Defines the color of the positive bars in Macd indicators.</summary>
        public Property<string> MacdPositiveColor => Property<string>(optional: true);

        /// <summary>Defines the type of the Macd indicator.</summary>
        public Property<FusionStockChartMacdType> MacdType => Property<FusionStockChartMacdType>(optional: true);

        /// <summary>The DataSource field that contains the open value of y It is applicable for series and technical indicators.</summary>
        public Property<string> Open => Property<string>(optional: true);

        /// <summary>Defines the over-bought(threshold) values.</summary>
        public Property<double> OverBought => Property<double>(optional: true);

        /// <summary>Defines the over-sold(threshold) values.</summary>
        public Property<double> OverSold => Property<double>(optional: true);

        /// <summary>Defines the period, the price changes over which will be considered to predict the trend.</summary>
        public Property<double> Period => Property<double>(optional: true);

        /// <summary>Defines the appearance of period line in technical indicators.</summary>
        public StockChartConnectorModel PeriodLine => LiveObject<StockChartConnectorModel>(optional: true);

        /// <summary>The DataSource field that contains the color value of point It is applicable for series.</summary>
        public Property<string> PointColorMapping => Property<string>(optional: true);

        /// <summary>Specifies query to select data from DataSource.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Applies a radial gradient fill to the series.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Defines the name of the series, the data of which has to be depicted as indicator.</summary>
        public Property<string> SeriesName => Property<string>(optional: true);

        /// <summary>Enables/Disables the over-bought and over-sold regions.</summary>
        public Property<bool> ShowZones => Property<bool>(optional: true);

        /// <summary>Sets the slow period to define the Macd line.</summary>
        public Property<double> SlowPeriod => Property<double>(optional: true);

        /// <summary>Sets the standard deviation values that helps to define the upper and lower bollinger bands.</summary>
        public Property<double> StandardDeviation => Property<double>(optional: true);

        /// <summary>Defines the type of the technical indicator.</summary>
        public Property<FusionStockChartTechnicalIndicators> Type => Property<FusionStockChartTechnicalIndicators>(optional: true);

        /// <summary>Defines the appearance of the upper line in technical indicators.</summary>
        public StockChartConnectorModel UpperLine => LiveObject<StockChartConnectorModel>(optional: true);

        /// <summary>Defines the data source field that contains the volume value in candle charts It is applicable for financial series and technical indicators.</summary>
        public Property<string> Volume => Property<string>(optional: true);

        /// <summary>The stroke width for the series that is applicable only for Line type series.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>The name of the horizontal axis associated with the series.</summary>
        public Property<string?> XAxisName => Property<string?>(optional: true);

        /// <summary>The DataSource field that contains the x value.</summary>
        public Property<string> XName => Property<string>(optional: true);

        /// <summary>The name of the vertical axis associated with the series.</summary>
        public Property<string?> YAxisName => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IStockLegendClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IStockLegendClickEventArgs")]
    public sealed class IStockLegendClickEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current legend shape.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>Defines the current legend text.</summary>
        public Property<string> LegendText => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current series.</summary>
        public SeriesObject Series => LiveObject<SeriesObject>();

        /// <summary>Defines the current series.</summary>
        public ReadOnly<SeriesObject> SeriesSource => ReadOnly<SeriesObject>(name: "series");
    }

    /// <summary>What EJ2 passes or holds as IStockLegendRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IStockLegendRenderEventArgs")]
    public sealed class IStockLegendRenderEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current legend fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the current legend marker shape.</summary>
        public Property<FusionStockChartChartShape> MarkerShape => Property<FusionStockChartChartShape>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current legend shape.</summary>
        public Property<FusionStockChartLegendShape> Shape => Property<FusionStockChartLegendShape>();

        /// <summary>Defines the current legend text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class StockChartLegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartLegendSettingsModel")]
    public sealed class StockChartLegendSettingsModel : JsObject
    {
        /// <summary>Legend in stock chart can be aligned as follows: Near: Aligns the legend to the left of the stock chart.</summary>
        public Property<FusionStockChartAlignment> Alignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>The background color of the legend that accepts value in hex and rgba as a valid CSS color string in stock chart.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options to customize the border of the legend.</summary>
        public StockChartBorderModel Border => LiveObject<StockChartBorderModel>(optional: true);

        /// <summary>Options to customize left, right, top and bottom padding for legend container of the stock chart.</summary>
        public ContainerPaddingModel ContainerPadding => LiveObject<ContainerPaddingModel>(optional: true);

        /// <summary>Description for legends in stock chart.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>If set to true, legend will be visible using pages in stock chart.</summary>
        public Property<bool> EnablePages => Property<bool>(optional: true);

        /// <summary>The height of the legend in pixels.</summary>
        public Property<string?> Height => Property<string?>(optional: true);

        /// <summary>If set to true, legend will be Reversed in stock chart.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Option to customize the padding between legend items.</summary>
        public Property<double?> ItemPadding => Property<double?>(optional: true);

        /// <summary>Specifies the location of the legend, relative to the Stock chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>Options to customize left, right, top and bottom margins of the stock chart.</summary>
        public StockMarginModel Margin => LiveObject<StockMarginModel>(optional: true);

        /// <summary>maximum width for the legend title in stock chart.</summary>
        public Property<double> MaximumTitleWidth => Property<double>(optional: true);

        /// <summary>Mode of legend items.</summary>
        public Property<FusionStockChartLegendMode> Mode => Property<FusionStockChartLegendMode>(optional: true);

        /// <summary>Opacity of the legend in stock chart.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Option to customize the padding around the legend items.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Position of the legend in the Stock chart are, Auto: Places the legend based on area type.</summary>
        public Property<FusionStockChartLegendPosition> Position => Property<FusionStockChartLegendPosition>(optional: true);

        /// <summary>Shape height of the legend in pixels.</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Padding between the legend shape and text in stock chart.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Shape width of the legend in pixels.</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>TabIndex value for the legend in stock chart.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the custom template used to render the content of the legend item for the current series.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Options to customize the legend text.</summary>
        public StockChartFontModel TextStyle => LiveObject<StockChartFontModel>(optional: true);

        /// <summary>Title for legends in stock chart.</summary>
        public Property<string?> Title => Property<string?>(optional: true);

        /// <summary>legend title position in stock chart.</summary>
        public Property<FusionStockChartLegendTitlePosition> TitlePosition => Property<FusionStockChartLegendTitlePosition>(optional: true);

        /// <summary>Options to customize the legend title in stock chart.</summary>
        public StockChartFontModel TitleStyle => LiveObject<StockChartFontModel>(optional: true);

        /// <summary>If set to true, series' visibility collapses based on the legend visibility in stock chart.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>If set to true, legend will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>The width of the legend in pixels.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IStockChartEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IStockChartEventArgs")]
    public sealed class IStockChartEventArgs : JsObject
    {
        /// <summary>name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>theme.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>();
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

    /// <summary>Interface for a class StockMargin.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockMarginModel")]
    public sealed class StockMarginModel : JsObject
    {
        /// <summary>Bottom margin in pixels.</summary>
        public Property<double?> Bottom => Property<double?>(optional: true);

        /// <summary>Left margin in pixels.</summary>
        public Property<double?> Left => Property<double?>(optional: true);

        /// <summary>Right margin in pixels.</summary>
        public Property<double?> Right => Property<double?>(optional: true);

        /// <summary>Top margin in pixels.</summary>
        public Property<double?> Top => Property<double?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IZoomingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IZoomingEventArgs")]
    public sealed class IZoomingEventArgs : JsObject
    {
        /// <summary>Defines the collection of axis data that is involved in the zoom operation.</summary>
        public LiveObjects<IAxisData> AxisCollection => LiveObjects<IAxisData>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Periods.</summary>
    [Mirrors("@syncfusion/ej2-charts", "PeriodsModel")]
    public sealed class PeriodsModel : JsObject
    {
        /// <summary>Count value for the button.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>IntervalType of button.</summary>
        public Property<FusionStockChartRangeIntervalType> IntervalType => Property<FusionStockChartRangeIntervalType>(optional: true);

        /// <summary>To select the default period.</summary>
        public Property<bool> Selected => Property<bool>(optional: true);

        /// <summary>Text to be displayed on the button.</summary>
        public Property<string?> Text => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IPointEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IPointEventArgs")]
    public sealed class IPointEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the chart instance where the point was clicked.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the x-coordinate of the mouse relative to the page.</summary>
        public Property<double> PageX => Property<double>(optional: true);

        /// <summary>Defines the y-coordinate of the mouse relative to the page.</summary>
        public Property<double> PageY => Property<double>(optional: true);

        /// <summary>Defines the clicked point.</summary>
        public Points Point => LiveObject<Points>();

        /// <summary>Defines the index of the clicked point within the series.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>Defines the series associated with the clicked point.</summary>
        public SeriesModel Series => LiveObject<SeriesModel>();

        /// <summary>Defines the index of the series containing the clicked point.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Defines the x-coordinate of the mouse when the point was clicked.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the y-coordinate of the mouse when the point was clicked.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Defines the chart instance where the point was clicked.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");

        /// <summary>Defines the clicked point.</summary>
        public ReadOnly<Points> PointSource => ReadOnly<Points>(name: "point");

        /// <summary>Defines the series associated with the clicked point.</summary>
        public ReadOnly<SeriesModel> SeriesSource => ReadOnly<SeriesModel>(name: "series");
    }

    /// <summary>Interface for changed events.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IRangeChangeEventArgs")]
    public sealed class IRangeChangeEventArgs : JsObject
    {
        /// <summary>name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defined the zoomFactor of the stock chart.</summary>
        public Property<double> ZoomFactor => Property<double>();

        /// <summary>Defined the zoomPosition of the Stock chart.</summary>
        public Property<double> ZoomPosition => Property<double>();
    }

    /// <summary>Interface for a class StockChartRow.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartRowModel")]
    public sealed class StockChartRowModel : JsObject
    {
        /// <summary>Options to customize the border of the rows.</summary>
        public StockChartBorderModel Border => LiveObject<StockChartBorderModel>(optional: true);

        /// <summary>The height of the row as a string accept input both as '100px' and '100%'.</summary>
        public Property<string> Height => Property<string>(optional: true);
    }

    /// <summary>Interface for a class StockChartIndexes.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartIndexesModel")]
    public sealed class StockChartIndexesModel : JsObject
    {
        /// <summary>Specifies index of point.</summary>
        public Property<double> Point => Property<double>(optional: true);

        /// <summary>Specifies index of series.</summary>
        public Property<double> Series => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IRangeSelectorRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IRangeSelectorRenderEventArgs")]
    public sealed class IRangeSelectorRenderEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Content for calendar format.</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Enable custom format for calendar.</summary>
        public Property<bool> EnableCustomFormat => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines selector collections.</summary>
        public LiveObjects<ItemModel> Selector => LiveObjects<ItemModel>();
    }

    /// <summary>Interface for a class StockSeries.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockSeriesModel")]
    public sealed class StockSeriesModel : JsObject
    {
        /// <summary>Options to customizing animation for the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>This property is used in stock charts to visualize the price movements in stock.</summary>
        public Property<string> BearFillColor => Property<string>(optional: true);

        /// <summary>Options to customizing the border of the series.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>This property is used in financial charts to visualize the price movements in stock.</summary>
        public Property<string> BullFillColor => Property<string>(optional: true);

        /// <summary>It defines tension of cardinal spline types.</summary>
        public Property<double> CardinalSplineTension => Property<double>(optional: true);

        /// <summary>The DataSource field that contains the close value of y It is applicable for series and technical indicators.</summary>
        public Property<string> Close => Property<string>(optional: true);

        /// <summary>To render the column series points with particular column spacing.</summary>
        public Property<double> ColumnSpacing => Property<double>(optional: true);

        /// <summary>To render the column series points with particular column width.</summary>
        public Property<double?> ColumnWidth => Property<double?>(optional: true);

        /// <summary>To render the column series points with particular rounded corner.</summary>
        public CornerRadiusModel CornerRadius => LiveObject<CornerRadiusModel>(optional: true);

        /// <summary>Defines the pattern of dashes and gaps to stroke the lines in Line type series.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Specifies the DataSource for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>options to customize the empty points in series.</summary>
        public EmptyPointSettingsModel EmptyPointSettings => LiveObject<EmptyPointSettingsModel>(optional: true);

        /// <summary>This property is applicable for candle series.</summary>
        public Property<bool> EnableSolidCandles => Property<bool>(optional: true);

        /// <summary>If set true, the Tooltip for series will be visible.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>The fill color for the series that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>The DataSource field that contains the high value of y It is applicable for series and technical indicators.</summary>
        public Property<string> High => Property<string>(optional: true);

        /// <summary>Configures the options for displaying series names as inline labels in the stock chart.</summary>
        public SeriesLabelSettingsModel LabelSettings => LiveObject<SeriesLabelSettingsModel>(optional: true);

        /// <summary>Options for customizing and displaying the last value in the series.</summary>
        public LastValueLabelSettingsModel LastValueLabel => LiveObject<LastValueLabelSettingsModel>(optional: true);

        /// <summary>The URL for the Image that is to be displayed as a Legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>(optional: true);

        /// <summary>The shape of the legend.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>(optional: true);

        /// <summary>Applies a linear gradient fill to the series.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>The DataSource field that contains the low value of y It is applicable for series and technical indicators.</summary>
        public Property<string> Low => Property<string>(optional: true);

        /// <summary>Options for displaying and customizing markers for individual points in a series.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>(optional: true);

        /// <summary>The name of the series visible in legend.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>The opacity of the series.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>The DataSource field that contains the open value of y It is applicable for series and technical indicators.</summary>
        public Property<string> Open => Property<string>(optional: true);

        /// <summary>The DataSource field that contains the color value of point It is applicable for series.</summary>
        public Property<string> PointColorMapping => Property<string>(optional: true);

        /// <summary>Specifies query to select data from DataSource.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Applies a radial gradient fill to the series.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Custom style for the selected series or points.</summary>
        public Property<string?> SelectionStyle => Property<string?>(optional: true);

        /// <summary>Enables or disables the display of tooltips for the nearest data point to the cursor for series.</summary>
        public Property<bool> ShowNearestTooltip => Property<bool>(optional: true);

        /// <summary>The provided value will be considered as a Tooltip name.</summary>
        public Property<string> TooltipMappingName => Property<string>(optional: true);

        /// <summary>Defines the collection of trendlines that are used to predict the trend.</summary>
        public LiveObjects<TrendlineModel> Trendlines => LiveObjects<TrendlineModel>(optional: true);

        /// <summary>The type of the series are Line Column Area Spline Hilo HiloOpenClose Candle.</summary>
        public Property<FusionStockChartChartSeriesType> Type => Property<FusionStockChartChartSeriesType>(optional: true);

        /// <summary>Specifies the visibility of series.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the data source field that contains the volume value in candle charts It is applicable for financial series and technical indicators.</summary>
        public Property<string> Volume => Property<string>(optional: true);

        /// <summary>The stroke width for the series that is applicable only for Line type series.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>The name of the horizontal axis associated with the series.</summary>
        public Property<string?> XAxisName => Property<string?>(optional: true);

        /// <summary>The DataSource field that contains the x value.</summary>
        public Property<string> XName => Property<string>(optional: true);

        /// <summary>The name of the vertical axis associated with the series.</summary>
        public Property<string?> YAxisName => Property<string?>(optional: true);

        /// <summary>The DataSource field that contains the y value.</summary>
        public Property<string> YName => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ISeriesRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISeriesRenderEventArgs")]
    public sealed class ISeriesRenderEventArgs : JsObject
    {
        /// <summary>Defines the fill color of the series.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the series to be rendered.</summary>
        public SeriesObject Series => LiveObject<SeriesObject>();

        /// <summary>Defines the series to be rendered.</summary>
        public ReadOnly<SeriesObject> SeriesSource => ReadOnly<SeriesObject>(name: "series");
    }

    /// <summary>What EJ2 passes or holds as IMouseEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IMouseEventArgs")]
    public sealed class IMouseEventArgs : JsObject
    {
        /// <summary>Defines a collection of axis data, where the key is the axis name and the value is the axis value at the mouse location.</summary>
        public Property<IReadOnlyDictionary<string, double>> AxisData => Property<IReadOnlyDictionary<string, double>>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the ID of the element that is the target of the mouse event.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the x-coordinate of the mouse.</summary>
        public ReadOnly<double?> X => ReadOnly<double?>();

        /// <summary>Defines the y-coordinate of the mouse.</summary>
        public ReadOnly<double?> Y => ReadOnly<double?>();
    }

    /// <summary>Stock event render event.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IStockEventRenderArgs")]
    public sealed class IStockEventRenderArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the stock series.</summary>
        public StockSeriesModel Series => LiveObject<StockSeriesModel>();

        /// <summary>Event text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Event shape.</summary>
        public Property<FusionStockChartFlagType> Type => Property<FusionStockChartFlagType>();
    }

    /// <summary>Interface for a class StockEventsSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockEventsSettingsModel")]
    public sealed class StockEventsSettingsModel : JsObject
    {
        /// <summary>The background of the stock event that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options to customize the border of the stock events.</summary>
        public StockChartBorderModel Border => LiveObject<StockChartBorderModel>(optional: true);

        /// <summary>Date value of stock event in which stock event shows.</summary>
        public Property<DateTime> Date => Property<DateTime>(optional: true);

        /// <summary>Specifies the description for the chart which renders in tooltip for stock event.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Corresponding values in which stock event placed.</summary>
        public Property<string> PlaceAt => Property<string>(optional: true);

        /// <summary>To render stock events in particular series.</summary>
        public Property<IReadOnlyList<int>> SeriesIndexes => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Enables the stock events to be render on series.</summary>
        public Property<bool> ShowOnSeries => Property<bool>(optional: true);

        /// <summary>Specifies the text for the stock chart text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Options to customize the styles for stock events text.</summary>
        public StockChartFontModel TextStyle => LiveObject<StockChartFontModel>(optional: true);

        /// <summary>Specifies type of stock events Circle Square Flag Text Sign Triangle InvertedTriangle ArrowUp ArrowDown ArrowLeft ArrowRight.</summary>
        public Property<FusionStockChartFlagType> Type => Property<FusionStockChartFlagType>(optional: true);
    }

    /// <summary>Legend module is used to render legend for the stockchart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockLegend")]
    public sealed class StockLegend : JsObject
    {
        /// <summary>Mirrors EJ2's chartRowCount.</summary>
        public Property<int> ChartRowCount => Property<int>();

        /// <summary>To show the tooltip for the trimmed text in legend.</summary>
        public void Click(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Mirrors EJ2's maxWidth.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Mirrors EJ2's totalPages.</summary>
        public Property<double> TotalPages => Property<double>();
    }

    /// <summary>Interface for a class StockChartFont.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartFontModel")]
    public sealed class StockChartFontModel : JsObject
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

        /// <summary>text alignment.</summary>
        public Property<FusionStockChartAlignment> TextAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>Specifies the chart title text overflow.</summary>
        public Property<FusionStockChartTextOverflow> TextOverflow => Property<FusionStockChartTextOverflow>(optional: true);
    }

    /// <summary>Interface for a class StockTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockTooltipSettingsModel")]
    public sealed class StockTooltipSettingsModel : JsObject
    {
        /// <summary>Options to customize tooltip borders.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Duration for the ToolTip animation.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Enables / Disables the visibility of the tooltip.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>If set to true, ToolTip will animate while moving from one point to another.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Enables / Disables the visibility of the marker.</summary>
        public Property<bool> EnableMarker => Property<bool>(optional: true);

        /// <summary>To wrap the tooltip long text based on available space.</summary>
        public Property<bool> EnableTextWrap => Property<bool>(optional: true);

        /// <summary>Fade Out duration for the ToolTip hide.</summary>
        public Property<double> FadeOutDuration => Property<double>(optional: true);

        /// <summary>Fade Out duration for the Tooltip hide.</summary>
        public Property<FusionStockChartChart3DFadeOutMode> FadeOutMode => Property<FusionStockChartChart3DFadeOutMode>(optional: true);

        /// <summary>The fill color of the tooltip that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Format the ToolTip content.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Header for tooltip.</summary>
        public Property<string?> Header => Property<string?>(optional: true);

        /// <summary>The fill color of the tooltip that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the tooltip position.</summary>
        public Property<FusionStockChartTooltipPosition> Position => Property<FusionStockChartTooltipPosition>(optional: true);

        /// <summary>If set to true, a single ToolTip will be displayed for every index.</summary>
        public Property<bool> Shared => Property<bool>(optional: true);

        /// <summary>Specifies whether to display the header line in the tooltip.</summary>
        public Property<bool> ShowHeaderLine => Property<bool>(optional: true);

        /// <summary>By default, the nearest points will be included in the shared tooltip; however, you can set it to false to exclude the nearest value from the tooltip.</summary>
        public Property<bool> ShowNearestPoint => Property<bool>(optional: true);

        /// <summary>Enables or disables the display of tooltips for the nearest data point to the cursor.</summary>
        public Property<bool> ShowNearestTooltip => Property<bool>(optional: true);

        /// <summary>Custom template to format the ToolTip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Options to customize the ToolTip text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ITooltipRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ITooltipRenderEventArgs")]
    public sealed class ITooltipRenderEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Provides information about the point.</summary>
        public IPointInformation Data => LiveObject<IPointInformation>(optional: true);

        /// <summary>Defines the header text for the tooltip.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets point, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsPoint Point => LiveObject<ITooltipRenderEventArgsPoint>();

        /// <summary>Gets series, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeries Series => LiveObject<ITooltipRenderEventArgsSeries>();

        /// <summary>Defines the template for the tooltip.</summary>
        public ReadOnly<string?> Template => ReadOnly<string?>(optional: true);

        /// <summary>Defines the text to be displayed in the tooltip.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the style of the tooltip text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface for a class ZoomSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ZoomSettingsModel")]
    public sealed class ZoomSettingsModel : JsObject
    {
        /// <summary>Options to improve accessibility for zoom toolkit elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>(optional: true);

        /// <summary>If set to true, the chart will animate when zooming.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>If set to true, zooming will be performed on mouse up.</summary>
        public Property<bool> EnableDeferredZooming => Property<bool>(optional: true);

        /// <summary>If set to true, the chart can be zoomed using the mouse wheel.</summary>
        public Property<bool> EnableMouseWheelZooming => Property<bool>(optional: true);

        /// <summary>If set to true, the chart can be panned without requiring toolbar items.</summary>
        public Property<bool> EnablePan => Property<bool>(optional: true);

        /// <summary>If set to true, the chart can be pinched to zoom in and out.</summary>
        public Property<bool> EnablePinchZooming => Property<bool>(optional: true);

        /// <summary>Specifies whether the axis should have a scrollbar.</summary>
        public Property<bool> EnableScrollbar => Property<bool>(optional: true);

        /// <summary>If set to true, the chart can be zoomed in by selecting a rectangular region on the plot area.</summary>
        public Property<bool> EnableSelectionZooming => Property<bool>(optional: true);

        /// <summary>Specifies whether to allow zooming vertically, horizontally, or in both ways.</summary>
        public Property<FusionStockChartZoomMode> Mode => Property<FusionStockChartZoomMode>(optional: true);

        /// <summary>If set to true, the chart is rendered with a toolbar on initial load.</summary>
        public Property<bool> ShowToolbar => Property<bool>(optional: true);

        /// <summary>Specifies the toolkit options for zooming as follows: Zoom - Enables the zooming tool to select and zoom into a specific region of the chart.</summary>
        public Property<IReadOnlyList<FusionStockChartToolbarItems>> ToolbarItems => Property<IReadOnlyList<FusionStockChartToolbarItems>>(optional: true);

        /// <summary>Allows customization of the zoom toolbar position.</summary>
        public ToolbarPositionModel ToolbarPosition => LiveObject<ToolbarPositionModel>(optional: true);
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
        public Property<FusionStockChartAlignment> TextAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>Specifies how the chart title text should handle overflow.</summary>
        public Property<FusionStockChartTextOverflow> TextOverflow => Property<FusionStockChartTextOverflow>(optional: true);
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

    /// <summary>Interface for a class StockChartStripLineSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartStripLineSettingsModel")]
    public sealed class StockChartStripLineSettingsModel : JsObject
    {
        /// <summary>Border of the strip line.</summary>
        public StockChartBorderModel Border => LiveObject<StockChartBorderModel>(optional: true);

        /// <summary>Color of the strip line.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Dash Array of the strip line.</summary>
        public Property<string?> DashArray => Property<string?>(optional: true);

        /// <summary>Defines the position of the strip line text horizontally.</summary>
        public Property<FusionStockChartAnchor> HorizontalAlignment => Property<FusionStockChartAnchor>(optional: true);

        /// <summary>isRepeat value of the strip line.</summary>
        public Property<bool> IsRepeat => Property<bool>(optional: true);

        /// <summary>isSegmented value of the strip line.</summary>
        public Property<bool> IsSegmented => Property<bool>(optional: true);

        /// <summary>Strip line Opacity.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>The angle to which the strip line text gets rotated.</summary>
        public Property<double?> Rotation => Property<double?>(optional: true);

        /// <summary>segmentAxisName of the strip line.</summary>
        public Property<string?> SegmentAxisName => Property<string?>(optional: true);

        /// <summary>Size of the strip line, when it starts from the origin.</summary>
        public Property<double?> Size => Property<double?>(optional: true);

        /// <summary>Size type of the strip line.</summary>
        public Property<FusionStockChartSizeType> SizeType => Property<FusionStockChartSizeType>(optional: true);

        /// <summary>If set true, strip line get render from axis origin.</summary>
        public Property<bool> StartFromAxis => Property<bool>(optional: true);

        /// <summary>Strip line text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Options to customize the strip line text.</summary>
        public StockChartFontModel TextStyle => LiveObject<StockChartFontModel>(optional: true);

        /// <summary>Defines the position of the strip line text vertically.</summary>
        public Property<FusionStockChartAnchor> VerticalAlignment => Property<FusionStockChartAnchor>(optional: true);

        /// <summary>If set true, strip line for axis renders.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the order of the strip line.</summary>
        public Property<FusionStockChartZIndex> ZIndex => Property<FusionStockChartZIndex>(optional: true);
    }

    /// <summary>The Axis class configures the axes in the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Axis")]
    public sealed class Axis : JsObject
    {
        /// <summary>Configures the appearance of the border around multi-level labels, including the color, width, and type of the border.</summary>
        public LabelBorderModel Border => LiveObject<LabelBorderModel>();

        /// <summary>The coefficient value adjusts the size of the polar radar chart's radius.</summary>
        public Property<double> Coefficient => Property<double>();

        /// <summary>Specifies the index of the column where the axis is associated when the chart area is divided into multiple plot areas using columns.</summary>
        public Property<int> ColumnIndex => Property<int>();

        /// <summary>Specifies the name of the axis with which the axis line should intersect.</summary>
        public Property<string?> CrossesInAxis => Property<string?>();

        /// <summary>Options to customize the appearance and behavior of the crosshair tooltip that appears when hovering over the chart.</summary>
        public CrosshairTooltipModel CrosshairTooltip => LiveObject<CrosshairTooltipModel>();

        /// <summary>A description for the axis that provides additional information about its content for screen readers.</summary>
        public Property<string?> Description => Property<string?>();

        /// <summary>The desiredIntervals property allows the axis to calculate intervals that are roughly equal to the specified number, promoting a more readable and evenly spaced axis.</summary>
        public Property<double?> DesiredIntervals => Property<double?>();

        /// <summary>The edgeLabelPlacement property ensures that labels positioned at the edges of the axis do not overlap with the axis boundaries or other chart elements, offering several options to improve chart readability by managing edge labels effectively.</summary>
        public Property<FusionStockChartEdgeLabelPlacement> EdgeLabelPlacement => Property<FusionStockChartEdgeLabelPlacement>();

        /// <summary>If set to true, the axis interval will be calculated automatically based on the zoomed range.</summary>
        public Property<bool> EnableAutoIntervalOnZooming => Property<bool>();

        /// <summary>If set to true, a scrollbar will appear while zooming to help navigate through the zoomed content.</summary>
        public Property<bool> EnableScrollbarOnZooming => Property<bool>();

        /// <summary>If set to true, axis labels will be trimmed based on the maximumLabelWidth.</summary>
        public Property<bool> EnableTrim => Property<bool>();

        /// <summary>Specifies whether the axis labels should be wrapped based on the specified maximumLabelWidth.</summary>
        public Property<bool> EnableWrap => Property<bool>();

        /// <summary>Specifies the interval for the axis.</summary>
        public Property<double?> Interval => Property<double?>();

        /// <summary>The intervalType property defines how the intervals on a date-time axis are calculated and displayed.</summary>
        public Property<FusionStockChartIntervalType> IntervalType => Property<FusionStockChartIntervalType>();

        /// <summary>If set to true, data points are rendered based on their index.</summary>
        public Property<bool> IsIndexed => Property<bool>();

        /// <summary>If set to true, the axis will be rendered in an inversed manner.</summary>
        public Property<bool> IsInversed => Property<bool>();

        /// <summary>Used to format the axis label.</summary>
        public Property<string> LabelFormat => Property<string>();

        /// <summary>Specifies the action to take when axis labels intersect with each other.</summary>
        public Property<FusionStockChartLabelIntersectAction> LabelIntersectAction => Property<FusionStockChartLabelIntersectAction>();

        /// <summary>The labelPadding property adjusts the distance to ensure a clear space between the axis labels and the axis line.</summary>
        public Property<double> LabelPadding => Property<double>();

        /// <summary>The labelPlacement property controls where the category axis labels are rendered in relation to the axis ticks.</summary>
        public Property<FusionStockChartLabelPlacement> LabelPlacement => Property<FusionStockChartLabelPlacement>();

        /// <summary>The labelPosition property determines where the axis labels are rendered in relation to the axis line.</summary>
        public Property<FusionStockChartAccumulationLabelPosition> LabelPosition => Property<FusionStockChartAccumulationLabelPosition>();

        /// <summary>The angle to which the axis label gets rotated.</summary>
        public Property<double> LabelRotation => Property<double>();

        /// <summary>This property allows defining various font settings to control how the labels are displayed on the axis.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>();

        /// <summary>Specifies the template used to render axis labels, allowing for customized labels with text, images, or other UI elements.</summary>
        public WriteOnly<string> LabelTemplate => WriteOnly<string>();

        /// <summary>Determines the alignment of labels when a line break occurs in the axis labels.</summary>
        public Property<FusionStockChartItemAlign> LineBreakAlignment => Property<FusionStockChartItemAlign>();

        /// <summary>Options for customizing the axis lines.</summary>
        public AxisLineModel LineStyle => LiveObject<AxisLineModel>();

        /// <summary>Specifies the base value for a logarithmic axis.</summary>
        public Property<double> LogBase => Property<double>();

        /// <summary>Options for customizing major grid lines on the axis.</summary>
        public MajorGridLinesModel MajorGridLines => LiveObject<MajorGridLinesModel>();

        /// <summary>Options for customizing major tick lines on the axis.</summary>
        public MajorTickLinesModel MajorTickLines => LiveObject<MajorTickLinesModel>();

        /// <summary>Specifies the maximum width of an axis label.</summary>
        public Property<double> MaximumLabelWidth => Property<double>();

        /// <summary>Specifies the maximum number of labels per 100 pixels relative to the axis length.</summary>
        public Property<double> MaximumLabels => Property<double>();

        /// <summary>Options for customizing minor grid lines on the axis.</summary>
        public MinorGridLinesModel MinorGridLines => LiveObject<MinorGridLinesModel>();

        /// <summary>Options for customizing minor tick lines on the axis.</summary>
        public MinorTickLinesModel MinorTickLines => LiveObject<MinorTickLinesModel>();

        /// <summary>Specifies the number of minor ticks per interval.</summary>
        public Property<double> MinorTicksPerInterval => Property<double>();

        /// <summary>Multi-level labels are used to display hierarchical or grouped labels on the axis, allowing for a more detailed and structured data representation.</summary>
        public LiveObjects<MultiLevelLabelsModel> MultiLevelLabels => LiveObjects<MultiLevelLabelsModel>();

        /// <summary>A unique identifier for an axis.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>If set to true, the axis will render on the opposite side of its default position.</summary>
        public Property<bool> OpposedPosition => Property<bool>();

        /// <summary>Specifies whether axis elements, such as axis labels and the axis title, should be crossed by the axis line.</summary>
        public Property<bool> PlaceNextToAxisLine => Property<bool>();

        /// <summary>Specifies the padding on the top, bottom, left and right sides of the chart area, in pixels.</summary>
        public Property<double> PlotOffset => Property<double>();

        /// <summary>Specifies the bottom padding for the chart area, in pixels.</summary>
        public Property<double?> PlotOffsetBottom => Property<double?>();

        /// <summary>Specifies the left padding for the chart area, in pixels.</summary>
        public Property<double?> PlotOffsetLeft => Property<double?>();

        /// <summary>Specifies the right padding for the chart area, in pixels.</summary>
        public Property<double?> PlotOffsetRight => Property<double?>();

        /// <summary>Specifies the top padding for the chart area, in pixels.</summary>
        public Property<double?> PlotOffsetTop => Property<double?>();

        /// <summary>The rangePadding property determines how padding is applied to the axis range, affecting the appearance of the chart by adjusting the minimum and maximum values of the axis.</summary>
        public Property<FusionStockChartChartRangePadding> RangePadding => Property<FusionStockChartChartRangePadding>();

        /// <summary>Specifies the index of the row where the axis is associated when the chart area is divided into multiple plot areas using rows.</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Configures the scrollbar with options for customization, including appearance, behavior, and lazy loading settings.</summary>
        public ScrollbarSettingsModel ScrollbarSettings => LiveObject<ScrollbarSettingsModel>();

        /// <summary>Specifies the skeleton format used for processing date-time values.</summary>
        public Property<string> Skeleton => Property<string>();

        /// <summary>Specifies the format type to be used in date-time formatting.</summary>
        public Property<FusionStockChartSkeletonType> SkeletonType => Property<FusionStockChartSkeletonType>();

        /// <summary>Specifies the number of columns or rows that an axis spans horizontally or vertically.</summary>
        public Property<double> Span => Property<double>();

        /// <summary>Specifies the start angle for the series in a polar or radar chart, measured in degrees from the horizontal axis, determining the initial angle from which the series begins.</summary>
        public Property<double> StartAngle => Property<double>();

        /// <summary>If set to true, the axis starts from zero.</summary>
        public Property<bool> StartFromZero => Property<bool>();

        /// <summary>Specifies the collection of strip lines for the axis, which are visual elements used to mark or highlight specific ranges.</summary>
        public LiveObjects<StripLineSettingsModel> StripLines => LiveObjects<StripLineSettingsModel>();

        /// <summary>The tabIndex value for the axis, determining its position in the tab order.</summary>
        public Property<int> TabIndex => Property<int>();

        /// <summary>The tickPosition property determines where the axis ticks are rendered in relation to the axis line.</summary>
        public Property<FusionStockChartAccumulationLabelPosition> TickPosition => Property<FusionStockChartAccumulationLabelPosition>();

        /// <summary>Specifies the title of an axis, displayed along the axis to provide context about the represented data.</summary>
        public Property<string> Title => Property<string>();

        /// <summary>Specifies the padding between the axis title and the axis labels.</summary>
        public Property<double> TitlePadding => Property<double>();

        /// <summary>Defines an angle for rotating the axis title.</summary>
        public Property<double?> TitleRotation => Property<double?>();

        /// <summary>Options for customizing the appearance of the axis title, including font family, size, style, weight, and color.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>();

        /// <summary>The valueType property defines the type of data that the axis can manage, ensuring correct rendering based on the data type.</summary>
        public Property<FusionStockChartValueType> ValueType => Property<FusionStockChartValueType>();

        /// <summary>If set to true, axis labels will be visible in the chart.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>The axis is scaled by this factor.</summary>
        public Property<double> ZoomFactor => Property<double>();

        /// <summary>Sets the position of the zoomed axis on the chart, with the zoomPosition property specifying the position within the zoomed range, from 0 (start) to 1 (end).</summary>
        public Property<double> ZoomPosition => Property<double>();

        /// <summary>Mirrors EJ2's zoomingScrollBar.</summary>
        public ScrollBar ZoomingScrollBar => LiveObject<ScrollBar>();
    }

    /// <summary>Defines the properties related to Excel export for the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ExcelProperties")]
    public sealed class ExcelProperties : JsObject
    {
        /// <summary>Specifies the collection of columns to be exported to the Excel sheet.</summary>
        public LiveObjects<ExcelRowAndColumn> Columns => LiveObjects<ExcelRowAndColumn>();

        /// <summary>Specifies the collection of rows to be exported to the Excel sheet.</summary>
        public LiveObjects<ExcelRowAndColumn> Rows => LiveObjects<ExcelRowAndColumn>();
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
        public Property<FusionStockChartConnectorType> Type => Property<FusionStockChartConnectorType>(optional: true);

        /// <summary>Specifies the width of the connector line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class StockChartConnector.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChartConnectorModel")]
    public sealed class StockChartConnectorModel : JsObject
    {
        /// <summary>Color of the connector line.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>dashArray of the connector line.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Length of the connector line in pixels.</summary>
        public Property<string?> Length => Property<string?>(optional: true);

        /// <summary>specifies the type of the connector line.</summary>
        public Property<FusionStockChartConnectorType> Type => Property<FusionStockChartConnectorType>(optional: true);

        /// <summary>Width of the connector line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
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

    /// <summary>The Series class is used to configure individual series in a chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Series")]
    public sealed class SeriesObject : JsObject
    {
        /// <summary>Options to improve accessibility for series elements.</summary>
        public SeriesAccessibilityModel Accessibility => LiveObject<SeriesAccessibilityModel>();

        /// <summary>Options for customizing the animation of the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>();

        /// <summary>This property is used in financial charts to visualize price movements in stocks.</summary>
        public Property<string?> BearFillColor => Property<string?>();

        /// <summary>The binInterval property controls the width of each bin and the interval between bins for histogram points.</summary>
        public Property<double?> BinInterval => Property<double?>();

        /// <summary>Options for customizing the border of the series.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Specifies the box plot mode for the box and whisker chart series.</summary>
        public Property<FusionStockChartBoxPlotMode> BoxPlotMode => Property<FusionStockChartBoxPlotMode>();

        /// <summary>This property is used in financial charts to visualize price movements in stocks.</summary>
        public Property<string?> BullFillColor => Property<string?>();

        /// <summary>Specifies the tension parameter for cardinal splines.</summary>
        public Property<double> CardinalSplineTension => Property<double>();

        /// <summary>The data source field that contains the close value.</summary>
        public Property<string> Close => Property<string>();

        /// <summary>The data source field that contains the color mapping value.</summary>
        public Property<string> ColorName => Property<string>();

        /// <summary>Defines the shape of the data in a column and bar chart.</summary>
        public Property<FusionStockChartShapeType> ColumnFacet => Property<FusionStockChartShapeType>();

        /// <summary>This property determines the space between columns in a column or bar chart.</summary>
        public Property<double> ColumnSpacing => Property<double>();

        /// <summary>The columnWidth property can be used to customize the width of the columns in a column series.</summary>
        public Property<double?> ColumnWidth => Property<double?>();

        /// <summary>To render the column series points with a specific column width in pixels.</summary>
        public Property<double?> ColumnWidthInPixel => Property<double?>();

        /// <summary>Specifies the appearance of the line connecting adjacent points in waterfall charts.</summary>
        public ConnectorModel Connector => LiveObject<ConnectorModel>();

        /// <summary>The cornerRadius property specifies the radius for the corners of the column series points to create a rounded appearance in the chart.</summary>
        public CornerRadiusModel CornerRadius => LiveObject<CornerRadiusModel>();

        /// <summary>Defines the pattern of dashes and gaps used to stroke the lines in Line type series.</summary>
        public Property<string> DashArray => Property<string>();

        /// <summary>Specifies the data source for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Customize the drag settings for the series with this property to configure drag behavior in the chart.</summary>
        public DragSettingsModel DragSettings => LiveObject<DragSettingsModel>();

        /// <summary>Specifies the type of series to be drawn in radar or polar charts.</summary>
        public Property<FusionStockChartChartDrawType> DrawType => Property<FusionStockChartChartDrawType>();

        /// <summary>Customization options for the appearance of empty points in the series.</summary>
        public EmptyPointSettingsModel EmptyPointSettings => LiveObject<EmptyPointSettingsModel>();

        /// <summary>This property is used to improve chart performance through data mapping for the series data source.</summary>
        public Property<bool> EnableComplexProperty => Property<bool>();

        /// <summary>This property is applicable for the candle series.</summary>
        public Property<bool> EnableSolidCandles => Property<bool>();

        /// <summary>Controls whether the tooltip for the chart series is enabled or disabled.</summary>
        public Property<bool> EnableTooltip => Property<bool>();

        /// <summary>Options for displaying and customizing error bars for individual points in a series.</summary>
        public ErrorBarSettingsModel ErrorBar => LiveObject<ErrorBarSettingsModel>();

        /// <summary>The fill color for the series, which accepts values in hex or rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>();

        /// <summary>Formats the accessibility description for a chart series.</summary>
        public MethodResult<string> FormatAccessibilityDescription(TypedSource<Points> point, TypedSource<SeriesObject> series) => Method<string>([(Arg<Points>)point, (Arg<SeriesObject>)series]);

        /// <summary>Defines the name that specifies the chart series are mutually exclusive and can be overlaid.</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>The data source field that contains the high value.</summary>
        public Property<string> High => Property<string>();

        /// <summary>Defines the collection of indexes for the intermediate summary columns in waterfall charts.</summary>
        public Property<IReadOnlyList<int>> IntermediateSumIndexes => Property<IReadOnlyList<int>>();

        /// <summary>Specifies whether to join the start and end points of a line/area series used in a polar/radar chart to form a closed path.</summary>
        public Property<bool> IsClosed => Property<bool>();

        /// <summary>Configures the options for displaying series names as inline labels in the chart.</summary>
        public SeriesLabelSettingsModel LabelSettings => LiveObject<SeriesLabelSettingsModel>();

        /// <summary>Options for customizing and displaying the last value in the series.</summary>
        public LastValueLabelSettingsModel LastValueLabel => LiveObject<LastValueLabelSettingsModel>();

        /// <summary>The URL for the image to be displayed as a legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>();

        /// <summary>Specifies the shape of the legend icon for each series.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>Applies a linear gradient fill to the series.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(nullable: true);

        /// <summary>The data source field that contains the low value.</summary>
        public Property<string> Low => Property<string>();

        /// <summary>Options for displaying and customizing markers for individual points in a series.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>();

        /// <summary>Specifies the maximum radius for the data points in the series.</summary>
        public Property<double> MaxRadius => Property<double>();

        /// <summary>Specifies the minimum radius for the data points in the series.</summary>
        public Property<double> MinRadius => Property<double>();

        /// <summary>The name property allows setting a name for the series, which will be displayed in the legend, identifying different series in the chart, especially when multiple series are present.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the visual representation of negative changes in waterfall charts.</summary>
        public Property<string> NegativeFillColor => Property<string>();

        /// <summary>When set to true, the step series will be rendered without the vertical lines (risers) connecting the horizontal steps.</summary>
        public Property<bool> NoRisers => Property<bool>();

        /// <summary>The nonHighlightStyle property is used to specify custom CSS styles for the non-highlighted series or points.</summary>
        public Property<string?> NonHighlightStyle => Property<string?>();

        /// <summary>Sets the opacity of the series, with a value between 0 and 1 where 0 is fully transparent and 1 is fully opaque.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>The data source field that contains the open value.</summary>
        public Property<string> Open => Property<string>();

        /// <summary>Options for customizing the Pareto line series, including its appearance and behavior in the chart.</summary>
        public ParetoOptionsModel ParetoOptions => LiveObject<ParetoOptionsModel>();

        /// <summary>The data source field that contains the color value of a point.</summary>
        public Property<string> PointColorMapping => Property<string>();

        /// <summary>Specifies a query to select data from the data source.</summary>
        public Query Query => LiveObject<Query>();

        /// <summary>Applies a radial gradient fill to the series.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(nullable: true);

        /// <summary>Mirrors EJ2's rangeColorPoints.</summary>
        public Property<IReadOnlyList<string>> RangeColorPoints => Property<IReadOnlyList<string>>();

        /// <summary>Removes a data point from the series data source at the specified index.</summary>
        public void RemovePoint(Arg<int> index, Arg<double> duration) => Method([index, duration]);

        /// <summary>Removes a data point from the series data source at the specified index.</summary>
        public void RemovePoint(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's removedPointIndex.</summary>
        public Property<int> RemovedPointIndex => Property<int>();

        /// <summary>Defines the axis along which the line series will be split.</summary>
        public Property<FusionStockChartSegment> SegmentAxis => Property<FusionStockChartSegment>();

        /// <summary>Specifies a collection of regions used to differentiate a line series.</summary>
        public LiveObjects<ChartSegmentModel> Segments => LiveObjects<ChartSegmentModel>();

        /// <summary>The selectionStyle property is used to specify custom CSS styles for the selected series or points.</summary>
        public Property<string?> SelectionStyle => Property<string?>();

        /// <summary>Sets the data source with the provided data.</summary>
        public void SetData<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<double> duration) => Method([data, duration]);

        /// <summary>Sets the data source with the provided data.</summary>
        public void SetData<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

        /// <summary>If set to true, the mean value for the box and whisker plot will be visible.</summary>
        public Property<bool> ShowMean => Property<bool>();

        /// <summary>Enables or disables the display of tooltips for the nearest data point to the cursor for series.</summary>
        public Property<bool> ShowNearestTooltip => Property<bool>();

        /// <summary>Specifies whether to display the normal distribution curve for the histogram series.</summary>
        public Property<bool> ShowNormalDistribution => Property<bool>();

        /// <summary>Specifies whether to display outliers in the Box and Whisker chart.</summary>
        public Property<bool> ShowOutliers => Property<bool>();

        /// <summary>The data source field that contains the size value for the y-axis.</summary>
        public Property<string> Size => Property<string>();

        /// <summary>Specifies the type of spline used for rendering.</summary>
        public Property<FusionStockChartSplineType> SplineType => Property<FusionStockChartSplineType>();

        /// <summary>This property allows the grouping of series in stacked column and stacked bar charts.</summary>
        public Property<string> StackingGroup => Property<string>();

        /// <summary>The step property can be used to change the position of the steps in step line, step area, and step range area chart types.</summary>
        public Property<FusionStockChartItemAlign> Step => Property<FusionStockChartItemAlign>();

        /// <summary>Defines the collection of indexes for the overall summary columns in waterfall charts.</summary>
        public Property<IReadOnlyList<int>> SumIndexes => Property<IReadOnlyList<int>>();

        /// <summary>Defines the visual representation of summaries in waterfall charts.</summary>
        public Property<string> SummaryFillColor => Property<string>();

        /// <summary>Use this property to define a custom format for how tooltips are displayed.</summary>
        public Property<string> TooltipFormat => Property<string>();

        /// <summary>The data source field that contains the value to be displayed in the tooltip.</summary>
        public Property<string> TooltipMappingName => Property<string>();

        /// <summary>Defines the collection of trendlines used to predict the trend.</summary>
        public LiveObjects<TrendlineModel> Trendlines => LiveObjects<TrendlineModel>();

        /// <summary>The type of the series determines the visual representation of the data.</summary>
        public Property<FusionStockChartChartSeriesType> Type => Property<FusionStockChartChartSeriesType>();

        /// <summary>The unSelectedStyle property is used to specify custom CSS styles for the deselected series or points.</summary>
        public Property<string?> UnSelectedStyle => Property<string?>();

        /// <summary>Mirrors EJ2's updateSplineValue.</summary>
        public void UpdateSplineValue() => Method();

        /// <summary>If set to true, the series will be visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Mirrors EJ2's visibleSeriesCount.</summary>
        public Property<int> VisibleSeriesCount => Property<int>();

        /// <summary>Defines the data source field that contains the volume value in candle charts.</summary>
        public Property<string> Volume => Property<string>();

        /// <summary>The stroke width for the series, applicable only for Line type series.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>The name of the horizontal axis associated with the series.</summary>
        public Property<string?> XAxisName => Property<string?>();

        /// <summary>The data source field that contains the x value.</summary>
        public Property<string> XName => Property<string>();

        /// <summary>The name of the vertical axis associated with the series.</summary>
        public Property<string?> YAxisName => Property<string?>();

        /// <summary>The data source field that contains the y value.</summary>
        public Property<string> YName => Property<string>();

        /// <summary>The z-order of the series, which controls the stack order of the series.</summary>
        public Property<double> ZOrder => Property<double>();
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

    /// <summary>What EJ2 passes or holds as IAxisData.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAxisData")]
    public sealed class IAxisData : JsObject
    {
        /// <summary>Mirrors EJ2's axisName.</summary>
        public Property<string> AxisName => Property<string>();

        /// <summary>Mirrors EJ2's axisRange.</summary>
        public VisibleRangeModel AxisRange => LiveObject<VisibleRangeModel>();

        /// <summary>Mirrors EJ2's zoomFactor.</summary>
        public Property<double> ZoomFactor => Property<double>();

        /// <summary>Mirrors EJ2's zoomPosition.</summary>
        public Property<double> ZoomPosition => Property<double>();
    }

    /// <summary>Represents the chart control.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart")]
    public sealed class Chart : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Mirrors EJ2's FindXYPointValue.</summary>
        public MethodResult<IReadOnlyDictionary<string, double>?> FindXYPointValue(Arg<double> mouseX, Arg<double> mouseY) => Method<IReadOnlyDictionary<string, double>?>([mouseX, mouseY], name: "FindXYPointValue");

        /// <summary>Options to improve accessibility for chart elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>();

        /// <summary>accumulationDistributionIndicatorModule is used to predict the market trend using Accumulation Distribution approach.</summary>
        public AccumulationDistributionIndicator AccumulationDistributionIndicatorModule => LiveObject<AccumulationDistributionIndicator>();

        /// <summary>Triggers after the export is completed.</summary>
        public Event<IAfterExportEventArgs> AfterExport => Event<IAfterExportEventArgs>();

        /// <summary>To enable export feature in blazor chart.</summary>
        public Property<bool> AllowExport => Property<bool>();

        /// <summary>If set to true, enables multi-drag selection in the chart.</summary>
        public Property<bool> AllowMultiSelection => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Mirrors EJ2's animated.</summary>
        public Property<bool> Animated => Property<bool>();

        /// <summary>Triggers after the animation for the series is completed.</summary>
        public Event<IAnimationCompleteEventArgs> AnimationComplete => Event<IAnimationCompleteEventArgs>();

        /// <summary>annotationModule is used to manipulate and add annotation to the chart.</summary>
        public ChartAnnotation AnnotationModule => LiveObject<ChartAnnotation>();

        /// <summary>Triggers before the annotation gets rendered.</summary>
        public Event<IAnnotationRenderEventArgs> AnnotationRender => Event<IAnnotationRenderEventArgs>();

        /// <summary>Annotations are used to highlight specific data points or areas in the chart, providing additional context and information.</summary>
        public LiveObjects<ChartAnnotationSettingsModel> Annotations => LiveObjects<ChartAnnotationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>areaSeriesModule is used to add area series to the chart.</summary>
        public AreaSeries AreaSeriesModule => LiveObject<AreaSeries>();

        /// <summary>atrIndicatorModule is used to predict the market trend using ATR approach.</summary>
        public AtrIndicator AtrIndicatorModule => LiveObject<AtrIndicator>();

        /// <summary>Configuration options for the secondary axis in the chart.</summary>
        public LiveObjects<AxisModel> Axes => LiveObjects<AxisModel>();

        /// <summary>Triggers when the x-axis label is clicked.</summary>
        public Event<IAxisLabelClickEventArgs> AxisLabelClick => Event<IAxisLabelClickEventArgs>();

        /// <summary>Triggers before each axis label is rendered.</summary>
        public Event<IAxisLabelRenderEventArgs> AxisLabelRender => Event<IAxisLabelRenderEventArgs>();

        /// <summary>Triggers before each axis multi-label is rendered.</summary>
        public Event<IAxisMultiLabelRenderEventArgs> AxisMultiLabelRender => Event<IAxisMultiLabelRenderEventArgs>();

        /// <summary>Triggers before each axis range is rendered.</summary>
        public Event<IAxisRangeCalculatedEventArgs> AxisRangeCalculated => Event<IAxisRangeCalculatedEventArgs>();

        /// <summary>The background color of the chart accepts values in hex and rgba formats as valid CSS color strings.</summary>
        public Property<string?> Background => Property<string?>();

        /// <summary>The background image of the chart accepts a string value as a URL link or the location of an image.</summary>
        public Property<string?> BackgroundImage => Property<string?>();

        /// <summary>barSeriesModule is used to add bar series to the chart.</summary>
        public BarSeries BarSeriesModule => LiveObject<BarSeries>();

        /// <summary>Triggers before the export process begins.</summary>
        public Event<IExportEventArgs> BeforeExport => Event<IExportEventArgs>();

        /// <summary>Triggers before the printing process starts.</summary>
        public Event<IPrintEventArgs> BeforePrint => Event<IPrintEventArgs>();

        /// <summary>Triggers before the chart is resized.</summary>
        public Event<IBeforeResizeEventArgs> BeforeResize => Event<IBeforeResizeEventArgs>();

        /// <summary>bollingerBandsModule is used to predict the market trend using Bollinger approach.</summary>
        public BollingerBands BollingerBandsModule => LiveObject<BollingerBands>();

        /// <summary>Options for customizing the appearance of the border in the chart by using the color and width properties in the border.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>boxAndWhiskerSeriesModule is used to add box and whisker series to the chart.</summary>
        public BoxAndWhiskerSeries BoxAndWhiskerSeriesModule => LiveObject<BoxAndWhiskerSeries>();

        /// <summary>bubbleSeries is used to add bubble series to the chart.</summary>
        public BubbleSeries BubbleSeriesModule => LiveObject<BubbleSeries>();

        /// <summary>'candleSeriesModule' is used to add candle series to the chart.</summary>
        public CandleSeries CandleSeriesModule => LiveObject<CandleSeries>();

        /// <summary>categoryModule is used to manipulate and add category axis to the chart.</summary>
        public Category CategoryModule => LiveObject<Category>();

        /// <summary>Configuration options for the chart area's border and background.</summary>
        public ChartAreaModel ChartArea => LiveObject<ChartAreaModel>();

        /// <summary>Triggers when double-clicking the chart.</summary>
        public Event<IMouseEventArgs> ChartDoubleClick => Event<IMouseEventArgs>();

        /// <summary>Triggers when clicking on the chart.</summary>
        public Event<IMouseEventArgs> ChartMouseClick => Event<IMouseEventArgs>();

        /// <summary>Triggers on mouse down.</summary>
        public Event<IMouseEventArgs> ChartMouseDown => Event<IMouseEventArgs>();

        /// <summary>Triggers when the cursor leaves the chart.</summary>
        public Event<IMouseEventArgs> ChartMouseLeave => Event<IMouseEventArgs>();

        /// <summary>Triggers on hovering over the chart.</summary>
        public Event<IMouseEventArgs> ChartMouseMove => Event<IMouseEventArgs>();

        /// <summary>Triggers on mouse up.</summary>
        public Event<IMouseEventArgs> ChartMouseUp => Event<IMouseEventArgs>();

        /// <summary>Clear all series from the chart.</summary>
        public void ClearSeries() => Method();

        /// <summary>columnSeriesModule is used to add column series to the chart.</summary>
        public ColumnSeries ColumnSeriesModule => LiveObject<ColumnSeries>();

        /// <summary>Options to split the chart into multiple plotting areas vertically.</summary>
        public LiveObjects<ColumnModel> Columns => LiveObjects<ColumnModel>();

        /// <summary>The crosshair displays lines on the chart that follow the mouse cursor and show the axis values of the data points.</summary>
        public CrosshairSettingsModel Crosshair => LiveObject<CrosshairSettingsModel>();

        /// <summary>Triggers before the crosshair for the series is rendered.</summary>
        public Event<ICrosshairLabelRenderEventArgs> CrosshairLabelRender => Event<ICrosshairLabelRenderEventArgs>();

        /// <summary>crosshairModule is used to manipulate and add crosshair to the chart.</summary>
        public CrosshairObject CrosshairModule => LiveObject<CrosshairObject>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>dataEditingModule is used to drag and drop of the point.</summary>
        public DataEditing DataEditingModule => LiveObject<DataEditing>();

        /// <summary>dataLabelModule is used to manipulate and add data label to the series.</summary>
        public DataLabel DataLabelModule => LiveObject<DataLabel>();

        /// <summary>Specifies the data source for the chart.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>dateTimeCategoryModule is used to manipulate date time and category axis to the chart.</summary>
        public DateTimeCategory DateTimeCategoryModule => LiveObject<DateTimeCategory>();

        /// <summary>dateTimeModule is used to manipulate and add date time axis to the chart.</summary>
        public DateTimeObject DateTimeModule => LiveObject<DateTimeObject>();

        /// <summary>A description for the chart that provides additional information about its content for screen readers.</summary>
        public Property<string?> Description => Property<string?>();

        /// <summary>To destroy the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Triggers when the point is being dragged.</summary>
        public Event<IDataEditingEventArgs> Drag => Event<IDataEditingEventArgs>();

        /// <summary>Triggers after the drag selection is completed.</summary>
        public Event<IDragCompleteEventArgs> DragComplete => Event<IDragCompleteEventArgs>();

        /// <summary>Triggers when the point drag operation ends.</summary>
        public Event<IDataEditingEventArgs> DragEnd => Event<IDataEditingEventArgs>();

        /// <summary>Triggers when the drag operation for a point starts.</summary>
        public Event<IDataEditingEventArgs> DragStart => Event<IDataEditingEventArgs>();

        /// <summary>Mirrors EJ2's duration.</summary>
        public Property<double> Duration => Property<double>();

        /// <summary>eMAIndicatorModule is used to predict the market trend using EMA approach.</summary>
        public EmaIndicator EMAIndicatorModule => LiveObject<EmaIndicator>(name: "eMAIndicatorModule");

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>If set to true, animation effects will be enabled for chart elements such as axis labels, gridlines, series, markers, and data labels when the legend is clicked, or the data source is updated.</summary>
        public Property<bool> EnableAnimation => Property<bool>();

        /// <summary>If set to true, the intervals for all the axes will be calculated automatically based on the zoomed range.</summary>
        public Property<bool> EnableAutoIntervalOnBothAxis => Property<bool>();

        /// <summary>When set to true, the chart will render using a canvas.</summary>
        public Property<bool> EnableCanvas => Property<bool>();

        /// <summary>When set to true, it enables exporting the chart to various formats such as JPEG, PNG, SVG, PDF, XLSX, or CSV.</summary>
        public Property<bool> EnableExport => Property<bool>();

        /// <summary>Specifies whether to display or remove the untrusted HTML values in the Chart component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>This property controls whether columns for different series appear next to each other in a column chart.</summary>
        public Property<bool> EnableSideBySidePlacement => Property<bool>();

        /// <summary>errorBarModule is used to manipulate and add errorBar for series.</summary>
        public ErrorBar ErrorBarModule => LiveObject<ErrorBar>();

        /// <summary>Exports the chart in the specified format.</summary>
        public void Export(Arg<FusionStockChartExportType> type, Arg<string> fileName) => Method([type, fileName]);

        /// <summary>exportModule is used to export the chart in JPEG, PNG, SVG, PDF, XLSX, or CSV format.</summary>
        public Export ExportModule => LiveObject<Export>();

        /// <summary>Customize the focus border color.</summary>
        public Property<string?> FocusBorderColor => Property<string?>();

        /// <summary>Customize the focus border margin.</summary>
        public Property<double> FocusBorderMargin => Property<double>();

        /// <summary>Customize the focus border width.</summary>
        public Property<double> FocusBorderWidth => Property<double>();

        /// <summary>Gets the localized label by locale keyword.</summary>
        public MethodResult<string> GetLocalizedLabel(Arg<string> key) => Method<string>([key]);

        /// <summary>Get component name.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>The height of the chart as a string, accepting input such as '100px' or '100%'.</summary>
        public Property<string?> Height => Property<string?>();

        /// <summary>Hides a tooltip in the chart.</summary>
        public void HideCrosshair() => Method();

        /// <summary>Hides a tooltip in the chart.</summary>
        public void HideTooltip() => Method();

        /// <summary>Defines the color used to highlight a data point on mouse hover.</summary>
        public Property<string> HighlightColor => Property<string>();

        /// <summary>The highlightMode property determines how a series or individual data points are highlighted in the chart.</summary>
        public Property<FusionStockChartChart3DSelectionMode> HighlightMode => Property<FusionStockChartChart3DSelectionMode>();

        /// <summary>highlightModule is used to manipulate and add highlight to the chart.</summary>
        public Highlight HighlightModule => LiveObject<Highlight>();

        /// <summary>The highlightPattern property determines how the data points or series are visually highlighted.</summary>
        public Property<FusionStockChartSelectionPattern> HighlightPattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>hiloOpenCloseSeriesModule is used to add hilo open close series to the chart.</summary>
        public HiloOpenCloseSeries HiloOpenCloseSeriesModule => LiveObject<HiloOpenCloseSeries>();

        /// <summary>hiloSeriesModule is used to add hilo series to the chart.</summary>
        public HiloSeries HiloSeriesModule => LiveObject<HiloSeries>();

        /// <summary>histogramSeriesModule is used to add histogram series to the chart.</summary>
        public HistogramSeries HistogramSeriesModule => LiveObject<HistogramSeries>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Technical indicators assist in evaluating market conditions and identifying trends for making trading decisions.</summary>
        public LiveObjects<TechnicalIndicatorModel> Indicators => LiveObjects<TechnicalIndicatorModel>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isCrosshair.</summary>
        public Property<bool> IsCrosshair => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>When set to true, it allows selecting multiple data points, series, or clusters.</summary>
        public Property<bool> IsMultiSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isSecondaryAxis.</summary>
        public MethodResult<bool> IsSecondaryAxis(TypedSource<Axis> axis) => Method<bool>([(Arg<Axis>)axis]);

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>When set to true, the chart will render in a transposed manner, where the X and Y axes are interchanged.</summary>
        public Property<bool> IsTransposed => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Mirrors EJ2's isZoomed.</summary>
        public Property<bool> IsZoomed => Property<bool>();

        /// <summary>Mirrors EJ2's lastValueLabelElements.</summary>
        public ElementObject LastValueLabelElements => LiveObject<ElementObject>();

        /// <summary>'lastValueLabelModule' is used to manipulate and add last value indicator to the series.</summary>
        public LastValueLabel LastValueLabelModule => LiveObject<LastValueLabel>();

        /// <summary>Triggers after clicking on a legend item.</summary>
        public Event<ILegendClickEventArgs> LegendClick => Event<ILegendClickEventArgs>();

        /// <summary>legendModule is used to manipulate and add legend to the chart.</summary>
        public Legend LegendModule => LiveObject<Legend>();

        /// <summary>Triggers before the legend is rendered.</summary>
        public Event<ILegendRenderEventArgs> LegendRender => Event<ILegendRenderEventArgs>();

        /// <summary>The legend provides descriptive information about the data series displayed in the chart, helping to understand what each series represents.</summary>
        public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>();

        /// <summary>lineSeriesModule is used to add line series to the chart.</summary>
        public LineSeries LineSeriesModule => LiveObject<LineSeries>();

        /// <summary>Triggers before the chart loads.</summary>
        public Event<ILoadedEventArgs> Load => Event<ILoadedEventArgs>();

        /// <summary>Triggers after the chart has fully loaded.</summary>
        public Event<ILoadedEventArgs> Loaded => Event<ILoadedEventArgs>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>logarithmicModule is used to manipulate and add log axis to the chart.</summary>
        public Logarithmic LogarithmicModule => LiveObject<Logarithmic>();

        /// <summary>macdIndicatorModule is used to predict the market trend using Macd approach.</summary>
        public MacdIndicator MacdIndicatorModule => LiveObject<MacdIndicator>();

        /// <summary>Options to customize the margins around the chart, including the left, right, top, and bottom margins.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Mirrors EJ2's markerIndex.</summary>
        public Property<int> MarkerIndex => Property<int>();

        /// <summary>momentumIndicatorModule is used to predict the market trend using Momentum approach.</summary>
        public MomentumIndicator MomentumIndicatorModule => LiveObject<MomentumIndicator>();

        /// <summary>multiColoredAreaSeriesModule is used to add multi colored area series to the chart.</summary>
        public MultiColoredAreaSeries MultiColoredAreaSeriesModule => LiveObject<MultiColoredAreaSeries>();

        /// <summary>multiColoredLineSeriesModule is used to add multi colored line series to the chart.</summary>
        public MultiColoredLineSeries MultiColoredLineSeriesModule => LiveObject<MultiColoredLineSeries>();

        /// <summary>Triggers after clicking on a multi-level label.</summary>
        public Event<IMultiLevelLabelClickEventArgs> MultiLevelLabelClick => Event<IMultiLevelLabelClickEventArgs>();

        /// <summary>multiLevelLabelModule is used to manipulate and add multi-level labels to the chart.</summary>
        public MultiLevelLabel MultiLevelLabelModule => LiveObject<MultiLevelLabel>();

        /// <summary>Specifies the template to be displayed when the chart has no data.</summary>
        public WriteOnly<string> NoDataTemplate => WriteOnly<string>();

        /// <summary>Triggers when the zoom selection started.</summary>
        public Event<IZoomingEventArgs> OnZooming => Event<IZoomingEventArgs>();

        /// <summary>The palettes array defines a set of colors used for rendering the chart's series.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>();

        /// <summary>paretoSeriesModule is used to add pareto series to the chart.</summary>
        public ParetoSeries ParetoSeriesModule => LiveObject<ParetoSeries>();

        /// <summary>Triggers on point click.</summary>
        public Event<IPointEventArgs> PointClick => Event<IPointEventArgs>();

        /// <summary>Triggers on point double-click.</summary>
        public Event<IPointEventArgs> PointDoubleClick => Event<IPointEventArgs>();

        /// <summary>Triggers when a data point is hovered.</summary>
        public Event<IPointEventArgs> PointMove => Event<IPointEventArgs>();

        /// <summary>Triggers before each point in the series is rendered.</summary>
        public Event<IPointRenderEventArgs> PointRender => Event<IPointRenderEventArgs>();

        /// <summary>polarSeriesModule is used to add polar series to the chart.</summary>
        public PolarSeries PolarSeriesModule => LiveObject<PolarSeries>();

        /// <summary>The primaryXAxis property configures the horizontal axis of the chart, including settings for axis labels, tick marks, grid lines, and axis ranges.</summary>
        public AxisModel PrimaryXAxis => LiveObject<AxisModel>();

        /// <summary>The primaryYAxis property configures the vertical axis of the chart, including settings for axis labels, tick marks, grid lines, and axis ranges.</summary>
        public AxisModel PrimaryYAxis => LiveObject<AxisModel>();

        /// <summary>Prints the chart or specified element.</summary>
        public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

        /// <summary>Prints the chart or specified element.</summary>
        public void Print(Arg<string> id) => Method([id]);

        /// <summary>Prints the chart or specified element.</summary>
        public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

        /// <summary>Prints the chart or specified element.</summary>
        public void Print() => Method();

        /// <summary>Mirrors EJ2's processData.</summary>
        public void ProcessData(Arg<bool> render) => Method([render]);

        /// <summary>Mirrors EJ2's processData.</summary>
        public void ProcessData() => Method();

        /// <summary>radarSeriesModule is used to add radar series to the chart.</summary>
        public RadarSeries RadarSeriesModule => LiveObject<RadarSeries>();

        /// <summary>rangeAreaSeriesModule is used to add range area series to the chart.</summary>
        public RangeAreaSeries RangeAreaSeriesModule => LiveObject<RangeAreaSeries>();

        /// <summary>The rangeColorSettings property specifies a set of rules for applying different colors to points based on their value ranges.</summary>
        public LiveObjects<RangeColorSettingModel> RangeColorSettings => LiveObjects<RangeColorSettingModel>();

        /// <summary>rangeColumnSeriesModule is used to add range column series to the chart.</summary>
        public RangeColumnSeries RangeColumnSeriesModule => LiveObject<RangeColumnSeries>();

        /// <summary>rangeStepAreaSeriesModule is used to add range step area series to the chart.</summary>
        public RangeStepAreaSeries RangeStepAreaSeriesModule => LiveObject<RangeStepAreaSeries>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Refresh the chart for live data updates.</summary>
        public void RefreshLiveData() => Method();

        /// <summary>To Remove series for the chart.</summary>
        public void RemoveSeries(Arg<int> index) => Method([index]);

        /// <summary>Triggers after the chart is resized.</summary>
        public Event<IResizeEventArgs> Resized => Event<IResizeEventArgs>();

        /// <summary>Options to split the chart into multiple plotting areas horizontally.</summary>
        public LiveObjects<RowModel> Rows => LiveObjects<RowModel>();

        /// <summary>rSIIndicatorModule is used to predict the market trend using RSI approach.</summary>
        public RsiIndicator RsiIndicatorModule => LiveObject<RsiIndicator>();

        /// <summary>sMAIndicatorModule is used to predict the market trend using SMA approach.</summary>
        public SmaIndicator SMAIndicatorModule => LiveObject<SmaIndicator>(name: "sMAIndicatorModule");

        /// <summary>scatterSeriesModule is used to add scatter series to the chart.</summary>
        public ScatterSeries ScatterSeriesModule => LiveObject<ScatterSeries>();

        /// <summary>scrollBarModule is used to render a scrollbar in the chart while zooming.</summary>
        public ScrollBar ScrollBarModule => LiveObject<ScrollBar>();

        /// <summary>Triggers when the scroll position changes.</summary>
        public Event<IScrollEventArgs> ScrollChanged => Event<IScrollEventArgs>();

        /// <summary>Triggers after the scroll action ends.</summary>
        public Event<IScrollEventArgs> ScrollEnd => Event<IScrollEventArgs>();

        /// <summary>Triggers when the scroll action starts.</summary>
        public Event<IScrollEventArgs> ScrollStart => Event<IScrollEventArgs>();

        /// <summary>Specifies the point indexes to be selected when a chart is initially loaded.</summary>
        public LiveObjects<IndexesModel> SelectedDataIndexes => LiveObjects<IndexesModel>();

        /// <summary>Triggers after the selection is completed.</summary>
        public Event<ISelectionCompleteEventArgs> SelectionComplete => Event<ISelectionCompleteEventArgs>();

        /// <summary>The selectionMode property determines how data points or series can be highlighted or selected.</summary>
        public Property<FusionStockChartSelectionMode> SelectionMode => Property<FusionStockChartSelectionMode>();

        /// <summary>selectionModule is used to manipulate and add selection to the chart.</summary>
        public Selection SelectionModule => LiveObject<Selection>();

        /// <summary>The selectionPattern property determines how the selected data points or series are visually represented.</summary>
        public Property<FusionStockChartSelectionPattern> SelectionPattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>Configuration options for the chart's series.</summary>
        public LiveObjects<SeriesModel> Series => LiveObjects<SeriesModel>();

        /// <summary>seriesLabelModule is used to manipulate and add series label to the series.</summary>
        public SeriesLabel SeriesLabelModule => LiveObject<SeriesLabel>();

        /// <summary>Triggers before the series is rendered.</summary>
        public Event<ISeriesRenderEventArgs> SeriesRender => Event<ISeriesRenderEventArgs>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Sets the content of the annotation dynamically for the chart.</summary>
        public void SetAnnotationValue(Arg<int> annotationIndex, Arg<string> content) => Method([annotationIndex, content]);

        /// <summary>Triggers before the shared tooltip for the series is rendered.</summary>
        public Event<ISharedTooltipRenderEventArgs> SharedTooltipRender => Event<ISharedTooltipRenderEventArgs>();

        /// <summary>Displays a crosshair for the chart.</summary>
        public void ShowCrosshair(Arg<double> x, Arg<double> y) => Method([x, y]);

        /// <summary>Displays a tooltip for the data points.</summary>
        public void ShowTooltip(Arg<DateTime> x, Arg<double> y, Arg<bool> isPoint) => Method([x, y, isPoint]);

        /// <summary>Displays a tooltip for the data points.</summary>
        public void ShowTooltip(Arg<double> x, Arg<double> y, Arg<bool> isPoint) => Method([x, y, isPoint]);

        /// <summary>Displays a tooltip for the data points.</summary>
        public void ShowTooltip(Arg<string> x, Arg<double> y, Arg<bool> isPoint) => Method([x, y, isPoint]);

        /// <summary>Displays a tooltip for the data points.</summary>
        public void ShowTooltip(Arg<DateTime> x, Arg<double> y) => Method([x, y]);

        /// <summary>Displays a tooltip for the data points.</summary>
        public void ShowTooltip(Arg<double> x, Arg<double> y) => Method([x, y]);

        /// <summary>Displays a tooltip for the data points.</summary>
        public void ShowTooltip(Arg<string> x, Arg<double> y) => Method([x, y]);

        /// <summary>splineAreaSeriesModule is used to add spline area series to the chart.</summary>
        public SplineAreaSeries SplineAreaSeriesModule => LiveObject<SplineAreaSeries>();

        /// <summary>splineRangeAreaSeriesModule is used to add spline range area series to the chart.</summary>
        public SplineRangeAreaSeries SplineRangeAreaSeriesModule => LiveObject<SplineRangeAreaSeries>();

        /// <summary>splineSeriesModule is used to add spline series to the chart.</summary>
        public SplineSeries SplineSeriesModule => LiveObject<SplineSeries>();

        /// <summary>Configuration options for stack labels in the chart.</summary>
        public StackLabelSettingsModel StackLabels => LiveObject<StackLabelSettingsModel>();

        /// <summary>stackingAreaSeriesModule is used to add stacking area series to the chart.</summary>
        public StackingAreaSeries StackingAreaSeriesModule => LiveObject<StackingAreaSeries>();

        /// <summary>stackingBarSeriesModule is used to add stacking bar series to the chart.</summary>
        public StackingBarSeries StackingBarSeriesModule => LiveObject<StackingBarSeries>();

        /// <summary>stackingColumnSeriesModule is used to add stacking column series to the chart.</summary>
        public StackingColumnSeries StackingColumnSeriesModule => LiveObject<StackingColumnSeries>();

        /// <summary>stackingLineSeriesModule is used to add stacking line series to the chart.</summary>
        public StackingLineSeries StackingLineSeriesModule => LiveObject<StackingLineSeries>();

        /// <summary>stackingStepAreaSeriesModule is used to add stacking step area series to the chart.</summary>
        public StackingStepAreaSeries StackingStepAreaSeriesModule => LiveObject<StackingStepAreaSeries>();

        /// <summary>stepAreaSeriesModule is used to add step area series to the chart.</summary>
        public StepAreaSeries StepAreaSeriesModule => LiveObject<StepAreaSeries>();

        /// <summary>stepLineSeriesModule is used to add step line series to the chart.</summary>
        public StepLineSeries StepLineSeriesModule => LiveObject<StepLineSeries>();

        /// <summary>stochasticIndicatorModule is used to predict the market trend using Stochastic approach.</summary>
        public StochasticIndicator StochasticIndicatorModule => LiveObject<StochasticIndicator>();

        /// <summary>stripLineModule is used to manipulate and add strip line to the chart.</summary>
        public StripLine StripLineModule => LiveObject<StripLine>();

        /// <summary>The subtitle is positioned below the main title and provides additional details about the data represented in the chart.</summary>
        public Property<string> SubTitle => Property<string>();

        /// <summary>Options for customizing the appearance of the subtitle, which displays information about the plotted data below the main title.</summary>
        public TitleSettingsModel SubTitleStyle => LiveObject<TitleSettingsModel>();

        /// <summary>tMAIndicatorModule is used to predict the market trend using TMA approach.</summary>
        public TmaIndicator TMAIndicatorModule => LiveObject<TmaIndicator>(name: "tMAIndicatorModule");

        /// <summary>The tabIndex value determines the order in which the chart container receives focus during keyboard navigation.</summary>
        public Property<int> TabIndex => Property<int>();

        /// <summary>Triggers before the data label for the series is rendered.</summary>
        public Event<ITextRenderEventArgs> TextRender => Event<ITextRenderEventArgs>();

        /// <summary>The theme applied to the chart for visual styling.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>();

        /// <summary>The title is displayed at the top of the chart to provide information about the plotted data.</summary>
        public Property<string> Title => Property<string>();

        /// <summary>Options for customizing the appearance of the title, which displays information about the plotted data.</summary>
        public TitleSettingsModel TitleStyle => LiveObject<TitleSettingsModel>();

        /// <summary>Configuration options for the chart's tooltip, which displays details about the points when hovering over them.</summary>
        public TooltipSettingsModel Tooltip => LiveObject<TooltipSettingsModel>();

        /// <summary>tooltipModule is used to manipulate and add tooltip to the series.</summary>
        public TooltipObject TooltipModule => LiveObject<TooltipObject>();

        /// <summary>Triggers before the tooltip for the series is rendered.</summary>
        public Event<ITooltipRenderEventArgs> TooltipRender => Event<ITooltipRenderEventArgs>();

        /// <summary>'trendlineModule' is used to predict the market trend using trendlines.</summary>
        public Trendlines TrendLineModule => LiveObject<Trendlines>();

        /// <summary>When set to true, a grouping separator will be used for numbers to separate groups of thousands in the chart.</summary>
        public Property<bool> UseGroupingSeparator => Property<bool>();

        /// <summary>waterfallSeries is used to add waterfall series to the chart.</summary>
        public WaterfallSeries WaterfallSeriesModule => LiveObject<WaterfallSeries>();

        /// <summary>The width of the chart as a string, accepting input such as '100px' or '100%'.</summary>
        public Property<string?> Width => Property<string?>();

        /// <summary>Triggers after the zoom selection is completed.</summary>
        public Event<IZoomCompleteEventArgs> ZoomComplete => Event<IZoomCompleteEventArgs>();

        /// <summary>zoomModule is used to manipulate and add zooming to the chart.</summary>
        public Zoom ZoomModule => LiveObject<Zoom>();

        /// <summary>Options to enable and configure the zooming feature in the chart.</summary>
        public ZoomSettingsModel ZoomSettings => LiveObject<ZoomSettingsModel>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's lastValueLabelElements.</summary>
        public ReadOnly<ElementObject> LastValueLabelElementsSource => ReadOnly<ElementObject>(name: "lastValueLabelElements");
    }

    /// <summary>The model that represents how the points in a series are configured and displayed.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Points")]
    public sealed class Points : JsObject
    {
        /// <summary>Specifies the average value of the point.</summary>
        public Property<double> Average => Property<double>();

        /// <summary>Specifies the color of the point.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Specifies the color mapping column for the point.</summary>
        public Property<double> ColorValue => Property<double>();

        /// <summary>Specifies the error value of the point.</summary>
        public WriteOnly<double> ErrorNumber => WriteOnly<double>(name: "error");

        /// <summary>Specifies the error value of the point.</summary>
        public WriteOnly<string> Error => WriteOnly<string>();

        /// <summary>Specifies the color of the error bar for the point.</summary>
        public Property<string> ErrorBarColor => Property<string>();

        /// <summary>Specifies the horizontal error value for the point.</summary>
        public Property<double> HorizontalError => Property<double>();

        /// <summary>Specifies the horizontal negative error value for the point.</summary>
        public Property<double> HorizontalNegativeError => Property<double>();

        /// <summary>Specifies the horizontal positive error value for the point.</summary>
        public Property<double> HorizontalPositiveError => Property<double>();

        /// <summary>Specifies the index of the point in the series.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Specifies the interior color of the point.</summary>
        public Property<string> Interior => Property<string>();

        /// <summary>Indicates whether the point is empty.</summary>
        public Property<bool> IsEmpty => Property<bool>();

        /// <summary>Indicates whether the point is selected.</summary>
        public Property<bool> IsSelect => Property<bool>();

        /// <summary>Specifies the lower quartile value of the point.</summary>
        public Property<double> LowerQuartile => Property<double>();

        /// <summary>Specifies the marker settings for the point.</summary>
        public MarkerSettingsModel Marker => LiveObject<MarkerSettingsModel>();

        /// <summary>Specifies the maximum value of the point.</summary>
        public Property<double> Maximum => Property<double>();

        /// <summary>Specifies the median value of the point.</summary>
        public Property<double> Median => Property<double>();

        /// <summary>Specifies the minimum value of the point.</summary>
        public Property<double> Minimum => Property<double>();

        /// <summary>Specifies the outliers value of the point.</summary>
        public Property<IReadOnlyList<double>> Outliers => Property<IReadOnlyList<double>>();

        /// <summary>Specifies the percentage value of the point.</summary>
        public Property<double> Percentage => Property<double>();

        /// <summary>Specifies the region data of the point.</summary>
        public PolarArc RegionData => LiveObject<PolarArc>();

        /// <summary>Specifies the regions associated with the point.</summary>
        public LiveObjects<Rect> Regions => LiveObjects<Rect>();

        /// <summary>Specifies the locations of symbols associated with the point.</summary>
        public LiveObjects<ChartLocation> SymbolLocations => LiveObjects<ChartLocation>();

        /// <summary>Specifies the text associated with the point.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies the tooltip content for the point.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Specifies the upper quartile value of the point.</summary>
        public Property<double> UpperQuartile => Property<double>();

        /// <summary>Specifies the vertical error value for the point.</summary>
        public Property<double> VerticalError => Property<double>();

        /// <summary>Specifies the vertical negative error value for the point.</summary>
        public Property<double> VerticalNegativeError => Property<double>();

        /// <summary>Specifies the vertical positive error value for the point.</summary>
        public Property<double> VerticalPositiveError => Property<double>();

        /// <summary>Indicates whether the point is visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Specifies the x-value of the point.</summary>
        public Property<double> XValue => Property<double>();

        /// <summary>Specifies the y-value of the point.</summary>
        public Property<double> YValue => Property<double>();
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
        public Property<FusionStockChartBoxPlotMode> BoxPlotMode => Property<FusionStockChartBoxPlotMode>(optional: true);

        /// <summary>This property is used in financial charts to visualize price movements in stocks.</summary>
        public Property<string?> BullFillColor => Property<string?>(optional: true);

        /// <summary>Specifies the tension parameter for cardinal splines.</summary>
        public Property<double> CardinalSplineTension => Property<double>(optional: true);

        /// <summary>The data source field that contains the close value.</summary>
        public Property<string> Close => Property<string>(optional: true);

        /// <summary>The data source field that contains the color mapping value.</summary>
        public Property<string> ColorName => Property<string>(optional: true);

        /// <summary>Defines the shape of the data in a column and bar chart.</summary>
        public Property<FusionStockChartShapeType> ColumnFacet => Property<FusionStockChartShapeType>(optional: true);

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
        public Property<FusionStockChartChartDrawType> DrawType => Property<FusionStockChartChartDrawType>(optional: true);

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
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>(optional: true);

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
        public Property<FusionStockChartSegment> SegmentAxis => Property<FusionStockChartSegment>(optional: true);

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
        public Property<FusionStockChartSplineType> SplineType => Property<FusionStockChartSplineType>(optional: true);

        /// <summary>This property allows the grouping of series in stacked column and stacked bar charts.</summary>
        public Property<string> StackingGroup => Property<string>(optional: true);

        /// <summary>The step property can be used to change the position of the steps in step line, step area, and step range area chart types.</summary>
        public Property<FusionStockChartItemAlign> Step => Property<FusionStockChartItemAlign>(optional: true);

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
        public Property<FusionStockChartChartSeriesType> Type => Property<FusionStockChartChartSeriesType>(optional: true);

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

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionStockChartItemAlign> Align => Property<FusionStockChartItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionStockChartOverflowOption> Overflow => Property<FusionStockChartOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionStockChartDisplayMode> ShowTextOn => Property<FusionStockChartDisplayMode>(optional: true);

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
        public Property<FusionStockChartItemType> Type => Property<FusionStockChartItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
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

    /// <summary>Interface for a class EmptyPointSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "EmptyPointSettingsModel")]
    public sealed class EmptyPointSettingsModel : JsObject
    {
        /// <summary>Options to customize the border for empty points in the series, including color and width.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Customizes the fill color for empty points in the series.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Defines the mode for handling empty or missing data points in the series.</summary>
        public Property<FusionStockChartEmptyPointMode> Mode => Property<FusionStockChartEmptyPointMode>(optional: true);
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
        public Property<FusionStockChartChartShape?> Shape => Property<FusionStockChartChartShape?>(optional: true);

        /// <summary>If set to true, this enables the marker for the series.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the marker in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>The dataLabel property can be used to show the data label and customize its position and styling.</summary>
        public ReadOnly<DataLabelSettingsModel?> DataLabelSource => ReadOnly<DataLabelSettingsModel?>(name: "dataLabel", optional: true);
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
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>(optional: true);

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
        public Property<FusionStockChartTrendlineTypes> Type => Property<FusionStockChartTrendlineTypes>(optional: true);

        /// <summary>The visible property controls the display of the trendline.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the width of the trendline.</summary>
        public Property<double> Width => Property<double>(optional: true);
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

    /// <summary>What EJ2 passes or holds as IPointInformation.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IPointInformation")]
    public sealed class IPointInformation : JsObject
    {
        /// <summary>Point index.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>Point text.</summary>
        public Property<string> PointText => Property<string>();

        /// <summary>Series index.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Series name.</summary>
        public Property<string> SeriesName => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.point.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.point")]
    public sealed class ITooltipRenderEventArgsPoint : JsObject
    {
        /// <summary>Gets close, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Close => Property<double>();

        /// <summary>Gets color, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Gets high, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> High => Property<double>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets isSelect, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSelect => Property<bool>();

        /// <summary>Gets low, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Low => Property<double>();

        /// <summary>Gets marker, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsPointMarker Marker => LiveObject<ITooltipRenderEventArgsPointMarker>();

        /// <summary>Gets open, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Open => Property<double>();

        /// <summary>Gets series, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsPointSeries Series => LiveObject<ITooltipRenderEventArgsPointSeries>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets xValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> XValue => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Gets yValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> YValue => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series")]
    public sealed class ITooltipRenderEventArgsSeries : JsObject
    {
        /// <summary>Gets accessibility, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesAccessibility Accessibility => LiveObject<ITooltipRenderEventArgsSeriesAccessibility>();

        /// <summary>Gets animation, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesAnimation Animation => LiveObject<ITooltipRenderEventArgsSeriesAnimation>();

        /// <summary>Gets border, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesBorder Border => LiveObject<ITooltipRenderEventArgsSeriesBorder>();

        /// <summary>Gets boxPlotMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BoxPlotMode => Property<string>();

        /// <summary>Gets cardinalSplineTension, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CardinalSplineTension => Property<double>();

        /// <summary>Gets close, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Close => Property<string>();

        /// <summary>Gets columnFacet, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ColumnFacet => Property<string>();

        /// <summary>Gets columnSpacing, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ColumnSpacing => Property<double>();

        /// <summary>Gets connector, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesConnector Connector => LiveObject<ITooltipRenderEventArgsSeriesConnector>();

        /// <summary>Gets cornerRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesCornerRadius CornerRadius => LiveObject<ITooltipRenderEventArgsSeriesCornerRadius>();

        /// <summary>Gets dashArray, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DashArray => Property<string>();

        /// <summary>Gets dragSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesDragSettings DragSettings => LiveObject<ITooltipRenderEventArgsSeriesDragSettings>();

        /// <summary>Gets drawType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DrawType => Property<string>();

        /// <summary>Gets emptyPointSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesEmptyPointSettings EmptyPointSettings => LiveObject<ITooltipRenderEventArgsSeriesEmptyPointSettings>();

        /// <summary>Gets enableComplexProperty, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableComplexProperty => Property<bool>();

        /// <summary>Gets enableSolidCandles, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableSolidCandles => Property<bool>();

        /// <summary>Gets enableTooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableTooltip => Property<bool>();

        /// <summary>Gets errorBar, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesErrorBar ErrorBar => LiveObject<ITooltipRenderEventArgsSeriesErrorBar>();

        /// <summary>Gets groupName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>Gets high, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> High => Property<string>();

        /// <summary>Gets isClosed, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsClosed => Property<bool>();

        /// <summary>Gets labelSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesLabelSettings LabelSettings => LiveObject<ITooltipRenderEventArgsSeriesLabelSettings>();

        /// <summary>Gets lastValueLabel, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesLastValueLabel LastValueLabel => LiveObject<ITooltipRenderEventArgsSeriesLastValueLabel>();

        /// <summary>Gets legendImageUrl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LegendImageUrl => Property<string>();

        /// <summary>Gets legendShape, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LegendShape => Property<string>();

        /// <summary>Gets linearGradient, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesLinearGradient LinearGradient => LiveObject<ITooltipRenderEventArgsSeriesLinearGradient>();

        /// <summary>Gets low, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Low => Property<string>();

        /// <summary>Gets marker, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesMarker Marker => LiveObject<ITooltipRenderEventArgsSeriesMarker>();

        /// <summary>Gets maxRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> MaxRadius => Property<double>();

        /// <summary>Gets minRadius, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> MinRadius => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets negativeFillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> NegativeFillColor => Property<string>();

        /// <summary>Gets noRisers, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> NoRisers => Property<bool>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets open, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Open => Property<string>();

        /// <summary>Gets paretoOptions, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesParetoOptions ParetoOptions => LiveObject<ITooltipRenderEventArgsSeriesParetoOptions>();

        /// <summary>Gets pointColorMapping, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PointColorMapping => Property<string>();

        /// <summary>Gets radialGradient, which EJ2 passes here at run time (seen by the probe).</summary>
        public ITooltipRenderEventArgsSeriesRadialGradient RadialGradient => LiveObject<ITooltipRenderEventArgsSeriesRadialGradient>();

        /// <summary>Gets showMean, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowMean => Property<bool>();

        /// <summary>Gets showNearestTooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowNearestTooltip => Property<bool>();

        /// <summary>Gets showNormalDistribution, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowNormalDistribution => Property<bool>();

        /// <summary>Gets showOutliers, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowOutliers => Property<bool>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Size => Property<string>();

        /// <summary>Gets splineType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SplineType => Property<string>();

        /// <summary>Gets stackingGroup, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StackingGroup => Property<string>();

        /// <summary>Gets step, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Step => Property<string>();

        /// <summary>Gets summaryFillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SummaryFillColor => Property<string>();

        /// <summary>Gets tooltipFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TooltipFormat => Property<string>();

        /// <summary>Gets tooltipMappingName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TooltipMappingName => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets volume, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Volume => Property<string>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets xName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> XName => Property<string>();

        /// <summary>Gets yName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> YName => Property<string>();

        /// <summary>Gets zOrder, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ZOrder => Property<double>();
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

    /// <summary>Interface for a class ToolbarPosition.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ToolbarPositionModel")]
    public sealed class ToolbarPositionModel : JsObject
    {
        /// <summary>When set to true, allows dragging the zoom toolbar in the chart.</summary>
        public Property<bool> Draggable => Property<bool>(optional: true);

        /// <summary>Specifies the horizontal alignment of the toolbar.</summary>
        public Property<FusionStockChartAlignment> HorizontalAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>Specifies the vertical alignment of the toolbar.</summary>
        public Property<FusionStockChartChart3DDataLabelPosition> VerticalAlignment => Property<FusionStockChartChart3DDataLabelPosition>(optional: true);

        /// <summary>Specifies the horizontal offset of the toolbar in the chart.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Specifies the vertical offset of the toolbar in the chart.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class LabelBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LabelBorderModel")]
    public sealed class LabelBorderModel : JsObject
    {
        /// <summary>The color of the border, which accepts values in hex and rgba as valid CSS color strings.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the border type for the labels.</summary>
        public Property<FusionStockChartBorderType> Type => Property<FusionStockChartBorderType>(optional: true);

        /// <summary>The width property specifies the thickness of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class MultiLevelLabels.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MultiLevelLabelsModel")]
    public sealed class MultiLevelLabelsModel : JsObject
    {
        /// <summary>Defines the position of the multi-level labels.</summary>
        public Property<FusionStockChartAlignment> Alignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>The border property allows customization of the border for multi-level labels.</summary>
        public LabelBorderModel Border => LiveObject<LabelBorderModel>(optional: true);

        /// <summary>Configures multi-level categories for multi-level labels.</summary>
        public LiveObjects<MultiLevelCategoriesModel> Categories => LiveObjects<MultiLevelCategoriesModel>(optional: true);

        /// <summary>Defines the text overflow behavior for multi-level labels.</summary>
        public Property<FusionStockChartTextOverflow> Overflow => Property<FusionStockChartTextOverflow>(optional: true);

        /// <summary>Options to customize the multi-level labels.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface for a class ScrollbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ScrollbarSettingsModel")]
    public sealed class ScrollbarSettingsModel : JsObject
    {
        /// <summary>If set to true, activates the scrollbar for lazy loading in charts.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies whether zooming by scrollbar is enabled or disabled.</summary>
        public Property<bool> EnableZoom => Property<bool>(optional: true);

        /// <summary>The gripColor property specifies the color of the thumb grip of the scrollbar.</summary>
        public Property<string?> GripColor => Property<string?>(optional: true);

        /// <summary>Defines the height of the scrollbar.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the length of the points for numeric and logarithmic values.</summary>
        public Property<double?> PointsLength => Property<double?>(optional: true);

        /// <summary>Specifies the position of the scrollbar in the chart.</summary>
        public Property<FusionStockChartScrollbarPosition> Position => Property<FusionStockChartScrollbarPosition>(optional: true);

        /// <summary>Specifies the range for date-time values only.</summary>
        public ScrollbarSettingsRangeModel Range => LiveObject<ScrollbarSettingsRangeModel>(optional: true);

        /// <summary>Defines the color for the scrollbar.</summary>
        public Property<string?> ScrollbarColor => Property<string?>(optional: true);

        /// <summary>Defines the border radius for the scrollbar.</summary>
        public Property<double> ScrollbarRadius => Property<double>(optional: true);

        /// <summary>Specifies the color used for the background of the track area in the scrollbar.</summary>
        public Property<string?> TrackColor => Property<string?>(optional: true);

        /// <summary>Defines the border radius for back rect.</summary>
        public Property<double> TrackRadius => Property<double>(optional: true);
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
        public Property<FusionStockChartAnchor> HorizontalAlignment => Property<FusionStockChartAnchor>(optional: true);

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
        public Property<FusionStockChartSizeType> SizeType => Property<FusionStockChartSizeType>(optional: true);

        /// <summary>If set to true, the strip line is rendered from the axis origin.</summary>
        public Property<bool> StartFromAxis => Property<bool>(optional: true);

        /// <summary>Defines the text to be displayed on the strip line.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>The textStyle property enables customization of the text appearance on the strip line.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the position of the strip line text vertically.</summary>
        public Property<FusionStockChartAnchor> VerticalAlignment => Property<FusionStockChartAnchor>(optional: true);

        /// <summary>If set to true, the strip line on the axis will render.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the order of the strip line.</summary>
        public Property<FusionStockChartZIndex> ZIndex => Property<FusionStockChartZIndex>(optional: true);
    }

    /// <summary>Configures the scrollbar base.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ScrollBar")]
    public sealed class ScrollBar : JsObject
    {
        /// <summary>Mirrors EJ2's axes.</summary>
        public LiveObjects<Axis> Axes => LiveObjects<Axis>();

        /// <summary>Mirrors EJ2's axis.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Range calculation for lazy loading.</summary>
        public MethodResult<FusionStockChartScrollEventArgs> CalculateLazyRange(Arg<double> scrollThumbX, Arg<double> scrollThumbWidth, Arg<string> thumbMove) => Method<FusionStockChartScrollEventArgs>([scrollThumbX, scrollThumbWidth, thumbMove]);

        /// <summary>Range calculation for lazy loading.</summary>
        public MethodResult<FusionStockChartScrollEventArgs> CalculateLazyRange(Arg<double> scrollThumbX, Arg<double> scrollThumbWidth) => Method<FusionStockChartScrollEventArgs>([scrollThumbX, scrollThumbWidth]);

        /// <summary>Mirrors EJ2's calculateMouseWheelRange.</summary>
        public MethodResult<FusionStockChartScrollEventArgs> CalculateMouseWheelRange(Arg<double> scrollThumbX, Arg<double> scrollThumbWidth) => Method<FusionStockChartScrollEventArgs>([scrollThumbX, scrollThumbWidth]);

        /// <summary>Mirrors EJ2's component.</summary>
        public Chart Component => LiveObject<Chart>();

        /// <summary>Method to destroy scrollbar.</summary>
        public void Destroy() => Method();

        /// <summary>Lazy load default values.</summary>
        public void GetLazyDefaults(TypedSource<Axis> axis) => Method([(Arg<Axis>)axis]);

        /// <summary>Method to get log range.</summary>
        public ScrollbarSettingsRangeModel GetLogRange(TypedSource<Axis> axis) => ReturnedObject<ScrollbarSettingsRangeModel>([(Arg<Axis>)axis]);

        /// <summary>Method to get scrollbar module name.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Method for injecting scrollbar module.</summary>
        public void InjectTo(TypedSource<Axis> axis, TypedSource<Chart> component) => Method([(Arg<Axis>)axis, (Arg<Chart>)component]);

        /// <summary>Method to remove existing scrollbar.</summary>
        public void RemoveScrollSvg() => Method();

        /// <summary>Handles the mouse down on scrollbar.</summary>
        public void ScrollMouseDown(TypedSource<PointerEvent> e) => Method([(Arg<PointerEvent>)e]);

        /// <summary>Handles the mouse move on scrollbar.</summary>
        public void ScrollMouseMove(TypedSource<PointerEvent> e) => Method([(Arg<PointerEvent>)e]);

        /// <summary>Handles the mouse up on scrollbar.</summary>
        public void ScrollMouseUp() => Method();

        /// <summary>Handles the mouse wheel on scrollbar.</summary>
        public void ScrollMouseWheel(TypedSource<WheelEvent> e) => Method([(Arg<WheelEvent>)e]);

        /// <summary>Mirrors EJ2's svgExtraWidth.</summary>
        public Property<double> SvgExtraWidth => Property<double>();

        /// <summary>Mirrors EJ2's svgObject.</summary>
        public ElementObject SvgObject => LiveObject<ElementObject>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Mirrors EJ2's zoomFactor.</summary>
        public Property<double> ZoomFactor => Property<double>();

        /// <summary>Mirrors EJ2's zoomPosition.</summary>
        public Property<double> ZoomPosition => Property<double>();

        /// <summary>Mirrors EJ2's axis.</summary>
        public ReadOnly<Axis> AxisSource => ReadOnly<Axis>(name: "axis");

        /// <summary>Mirrors EJ2's component.</summary>
        public ReadOnly<Chart> ComponentSource => ReadOnly<Chart>(name: "component");

        /// <summary>Mirrors EJ2's svgObject.</summary>
        public ReadOnly<ElementObject> SvgObjectSource => ReadOnly<ElementObject>(name: "svgObject");
    }

    /// <summary>Defines the row and column position in an Excel export.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ExcelRowAndColumn")]
    public sealed class ExcelRowAndColumn : JsObject
    {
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

    /// <summary>Interface for a class ErrorBarSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ErrorBarSettingsModel")]
    public sealed class ErrorBarSettingsModel : JsObject
    {
        /// <summary>The color of the error bar's stroke, which accepts values in hex, rgba, or as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the direction of the error bar.</summary>
        public Property<FusionStockChartErrorBarDirection> Direction => Property<FusionStockChartErrorBarDirection>(optional: true);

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
        public Property<FusionStockChartErrorBarMode> Mode => Property<FusionStockChartErrorBarMode>(optional: true);

        /// <summary>Specifies the type of error bar.</summary>
        public Property<FusionStockChartErrorBarType> Type => Property<FusionStockChartErrorBarType>(optional: true);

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

    /// <summary>Interface for a class ChartSegment.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ChartSegmentModel")]
    public sealed class ChartSegmentModel : JsObject
    {
        /// <summary>Defines the fill color for the region using a color name, hex code, or rgba value.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the dash pattern for the stroke of the series.</summary>
        public Property<string> DashArray => Property<string>(optional: true);
    }

    /// <summary>Axis visible range.</summary>
    [Mirrors("@syncfusion/ej2-charts", "VisibleRangeModel")]
    public sealed class VisibleRangeModel : JsObject
    {
        /// <summary>Axis delta value.</summary>
        public Property<double> Delta => Property<double>(optional: true);

        /// <summary>Axis interval value.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>Axis maximum value.</summary>
        public Property<double> Max => Property<double>(optional: true);

        /// <summary>Axis minimum value.</summary>
        public Property<double> Min => Property<double>(optional: true);
    }

    /// <summary>The AccumulationDistributionIndicator module is used to render the accumulation distribution indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationDistributionIndicator")]
    public sealed class AccumulationDistributionIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>Interface representing the arguments passed to an event that occurs after exporting data.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAfterExportEventArgs")]
    public sealed class IAfterExportEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Provides the data URL generated after exporting.</summary>
        public Property<string> DataUrl => Property<string>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as IAnimationCompleteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAnimationCompleteEventArgs")]
    public sealed class IAnimationCompleteEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the series that has completed animation.</summary>
        public SeriesObject Series => LiveObject<SeriesObject>();

        /// <summary>Defines the series that has completed animation.</summary>
        public ReadOnly<SeriesObject> SeriesSource => ReadOnly<SeriesObject>(name: "series");
    }

    /// <summary>The ChartAnnotation module handles annotations for the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ChartAnnotation")]
    public sealed class ChartAnnotation : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as IAnnotationRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAnnotationRenderEventArgs")]
    public sealed class IAnnotationRenderEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the content of the annotation.</summary>
        public HTMLElement Content => LiveObject<HTMLElement>();

        /// <summary>Defines the location of the annotation on the chart.</summary>
        public ChartLocation Location => LiveObject<ChartLocation>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the content of the annotation.</summary>
        public ReadOnly<HTMLElement> ContentSource => ReadOnly<HTMLElement>(name: "content");

        /// <summary>Defines the location of the annotation on the chart.</summary>
        public ReadOnly<ChartLocation> LocationSource => ReadOnly<ChartLocation>(name: "location");
    }

    /// <summary>Interface for a class ChartAnnotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ChartAnnotationSettingsModel")]
    public sealed class ChartAnnotationSettingsModel : JsObject
    {
        /// <summary>Options to improve accessibility for chart annotation elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>(optional: true);

        /// <summary>The content of the annotation, which also accepts the ID of the custom element.</summary>
        public Property<string?> Content => Property<string?>(optional: true);

        /// <summary>Specifies the coordinate units of the annotation.</summary>
        public Property<FusionStockChartUnits> CoordinateUnits => Property<FusionStockChartUnits>(optional: true);

        /// <summary>A description for the annotation that provides additional information about its content for screen readers.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>Specifies the alignment of the annotation.</summary>
        public Property<FusionStockChartAlignment> HorizontalAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>Specifies the regions of the annotation.</summary>
        public Property<FusionStockChartRegions> Region => Property<FusionStockChartRegions>(optional: true);

        /// <summary>Specifies the position of the annotation.</summary>
        public Property<FusionStockChartChart3DDataLabelPosition> VerticalAlignment => Property<FusionStockChartChart3DDataLabelPosition>(optional: true);

        /// <summary>If coordinateUnit is set to Pixel, x specifies the pixel value.</summary>
        public WriteOnly<DateTime> XDate => WriteOnly<DateTime>(name: "x", optional: true);

        /// <summary>If coordinateUnit is set to Pixel, x specifies the pixel value.</summary>
        public WriteOnly<double> XNumber => WriteOnly<double>(name: "x", optional: true);

        /// <summary>If coordinateUnit is set to Pixel, x specifies the pixel value.</summary>
        public WriteOnly<string> X => WriteOnly<string>(optional: true);

        /// <summary>The name of the horizontal axis associated with the annotation.</summary>
        public Property<string?> XAxisName => Property<string?>(optional: true);

        /// <summary>If coordinateUnit is set to Pixel, y specifies the pixel value.</summary>
        public WriteOnly<double> YNumber => WriteOnly<double>(name: "y", optional: true);

        /// <summary>If coordinateUnit is set to Pixel, y specifies the pixel value.</summary>
        public WriteOnly<string> Y => WriteOnly<string>(optional: true);

        /// <summary>The name of the vertical axis associated with the annotation.</summary>
        public Property<string?> YAxisName => Property<string?>(optional: true);
    }

    /// <summary>The AreaSeries module is used to render the area series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AreaSeries")]
    public sealed class AreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's sortSegments.</summary>
        public MethodResult<IReadOnlyList<FusionStockChartChartSegmentModel>> SortSegments(TypedSource<SeriesObject> series, Arg<IReadOnlyList<FusionStockChartChartSegmentModel>> chartSegments) => Method<IReadOnlyList<FusionStockChartChartSegmentModel>>([(Arg<SeriesObject>)series, chartSegments]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The AtrIndicator module is used to render the Average True Range indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AtrIndicator")]
    public sealed class AtrIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>Interface for a class Axis.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AxisModel")]
    public sealed class AxisModel : JsObject
    {
        /// <summary>Configures the appearance of the border around multi-level labels, including the color, width, and type of the border.</summary>
        public LabelBorderModel Border => LiveObject<LabelBorderModel>(optional: true);

        /// <summary>The coefficient value adjusts the size of the polar radar chart's radius.</summary>
        public Property<double> Coefficient => Property<double>(optional: true);

        /// <summary>Specifies the index of the column where the axis is associated when the chart area is divided into multiple plot areas using columns.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>Specifies the name of the axis with which the axis line should intersect.</summary>
        public Property<string?> CrossesInAxis => Property<string?>(optional: true);

        /// <summary>Options to customize the appearance and behavior of the crosshair tooltip that appears when hovering over the chart.</summary>
        public CrosshairTooltipModel CrosshairTooltip => LiveObject<CrosshairTooltipModel>(optional: true);

        /// <summary>A description for the axis that provides additional information about its content for screen readers.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>The desiredIntervals property allows the axis to calculate intervals that are roughly equal to the specified number, promoting a more readable and evenly spaced axis.</summary>
        public Property<double?> DesiredIntervals => Property<double?>(optional: true);

        /// <summary>The edgeLabelPlacement property ensures that labels positioned at the edges of the axis do not overlap with the axis boundaries or other chart elements, offering several options to improve chart readability by managing edge labels effectively.</summary>
        public Property<FusionStockChartEdgeLabelPlacement> EdgeLabelPlacement => Property<FusionStockChartEdgeLabelPlacement>(optional: true);

        /// <summary>If set to true, the axis interval will be calculated automatically based on the zoomed range.</summary>
        public Property<bool> EnableAutoIntervalOnZooming => Property<bool>(optional: true);

        /// <summary>If set to true, a scrollbar will appear while zooming to help navigate through the zoomed content.</summary>
        public Property<bool> EnableScrollbarOnZooming => Property<bool>(optional: true);

        /// <summary>If set to true, axis labels will be trimmed based on the maximumLabelWidth.</summary>
        public Property<bool> EnableTrim => Property<bool>(optional: true);

        /// <summary>Specifies whether the axis labels should be wrapped based on the specified maximumLabelWidth.</summary>
        public Property<bool> EnableWrap => Property<bool>(optional: true);

        /// <summary>Specifies the interval for the axis.</summary>
        public Property<double?> Interval => Property<double?>(optional: true);

        /// <summary>The intervalType property defines how the intervals on a date-time axis are calculated and displayed.</summary>
        public Property<FusionStockChartIntervalType> IntervalType => Property<FusionStockChartIntervalType>(optional: true);

        /// <summary>If set to true, data points are rendered based on their index.</summary>
        public Property<bool> IsIndexed => Property<bool>(optional: true);

        /// <summary>If set to true, the axis will be rendered in an inversed manner.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Used to format the axis label.</summary>
        public Property<string> LabelFormat => Property<string>(optional: true);

        /// <summary>Specifies the action to take when axis labels intersect with each other.</summary>
        public Property<FusionStockChartLabelIntersectAction> LabelIntersectAction => Property<FusionStockChartLabelIntersectAction>(optional: true);

        /// <summary>The labelPadding property adjusts the distance to ensure a clear space between the axis labels and the axis line.</summary>
        public Property<double> LabelPadding => Property<double>(optional: true);

        /// <summary>The labelPlacement property controls where the category axis labels are rendered in relation to the axis ticks.</summary>
        public Property<FusionStockChartLabelPlacement> LabelPlacement => Property<FusionStockChartLabelPlacement>(optional: true);

        /// <summary>The labelPosition property determines where the axis labels are rendered in relation to the axis line.</summary>
        public Property<FusionStockChartAccumulationLabelPosition> LabelPosition => Property<FusionStockChartAccumulationLabelPosition>(optional: true);

        /// <summary>The angle to which the axis label gets rotated.</summary>
        public Property<double> LabelRotation => Property<double>(optional: true);

        /// <summary>This property allows defining various font settings to control how the labels are displayed on the axis.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Specifies the template used to render axis labels, allowing for customized labels with text, images, or other UI elements.</summary>
        public WriteOnly<string> LabelTemplate => WriteOnly<string>(optional: true);

        /// <summary>Determines the alignment of labels when a line break occurs in the axis labels.</summary>
        public Property<FusionStockChartItemAlign> LineBreakAlignment => Property<FusionStockChartItemAlign>(optional: true);

        /// <summary>Options for customizing the axis lines.</summary>
        public AxisLineModel LineStyle => LiveObject<AxisLineModel>(optional: true);

        /// <summary>Specifies the base value for a logarithmic axis.</summary>
        public Property<double> LogBase => Property<double>(optional: true);

        /// <summary>Options for customizing major grid lines on the axis.</summary>
        public MajorGridLinesModel MajorGridLines => LiveObject<MajorGridLinesModel>(optional: true);

        /// <summary>Options for customizing major tick lines on the axis.</summary>
        public MajorTickLinesModel MajorTickLines => LiveObject<MajorTickLinesModel>(optional: true);

        /// <summary>Specifies the maximum width of an axis label.</summary>
        public Property<double> MaximumLabelWidth => Property<double>(optional: true);

        /// <summary>Specifies the maximum number of labels per 100 pixels relative to the axis length.</summary>
        public Property<double> MaximumLabels => Property<double>(optional: true);

        /// <summary>Options for customizing minor grid lines on the axis.</summary>
        public MinorGridLinesModel MinorGridLines => LiveObject<MinorGridLinesModel>(optional: true);

        /// <summary>Options for customizing minor tick lines on the axis.</summary>
        public MinorTickLinesModel MinorTickLines => LiveObject<MinorTickLinesModel>(optional: true);

        /// <summary>Specifies the number of minor ticks per interval.</summary>
        public Property<double> MinorTicksPerInterval => Property<double>(optional: true);

        /// <summary>Multi-level labels are used to display hierarchical or grouped labels on the axis, allowing for a more detailed and structured data representation.</summary>
        public LiveObjects<MultiLevelLabelsModel> MultiLevelLabels => LiveObjects<MultiLevelLabelsModel>(optional: true);

        /// <summary>A unique identifier for an axis.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>If set to true, the axis will render on the opposite side of its default position.</summary>
        public Property<bool> OpposedPosition => Property<bool>(optional: true);

        /// <summary>Specifies whether axis elements, such as axis labels and the axis title, should be crossed by the axis line.</summary>
        public Property<bool> PlaceNextToAxisLine => Property<bool>(optional: true);

        /// <summary>Specifies the padding on the top, bottom, left and right sides of the chart area, in pixels.</summary>
        public Property<double> PlotOffset => Property<double>(optional: true);

        /// <summary>Specifies the bottom padding for the chart area, in pixels.</summary>
        public Property<double?> PlotOffsetBottom => Property<double?>(optional: true);

        /// <summary>Specifies the left padding for the chart area, in pixels.</summary>
        public Property<double?> PlotOffsetLeft => Property<double?>(optional: true);

        /// <summary>Specifies the right padding for the chart area, in pixels.</summary>
        public Property<double?> PlotOffsetRight => Property<double?>(optional: true);

        /// <summary>Specifies the top padding for the chart area, in pixels.</summary>
        public Property<double?> PlotOffsetTop => Property<double?>(optional: true);

        /// <summary>The rangePadding property determines how padding is applied to the axis range, affecting the appearance of the chart by adjusting the minimum and maximum values of the axis.</summary>
        public Property<FusionStockChartChartRangePadding> RangePadding => Property<FusionStockChartChartRangePadding>(optional: true);

        /// <summary>Specifies the index of the row where the axis is associated when the chart area is divided into multiple plot areas using rows.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Configures the scrollbar with options for customization, including appearance, behavior, and lazy loading settings.</summary>
        public ScrollbarSettingsModel ScrollbarSettings => LiveObject<ScrollbarSettingsModel>(optional: true);

        /// <summary>Specifies the skeleton format used for processing date-time values.</summary>
        public Property<string> Skeleton => Property<string>(optional: true);

        /// <summary>Specifies the format type to be used in date-time formatting.</summary>
        public Property<FusionStockChartSkeletonType> SkeletonType => Property<FusionStockChartSkeletonType>(optional: true);

        /// <summary>Specifies the number of columns or rows that an axis spans horizontally or vertically.</summary>
        public Property<double> Span => Property<double>(optional: true);

        /// <summary>Specifies the start angle for the series in a polar or radar chart, measured in degrees from the horizontal axis, determining the initial angle from which the series begins.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);

        /// <summary>If set to true, the axis starts from zero.</summary>
        public Property<bool> StartFromZero => Property<bool>(optional: true);

        /// <summary>Specifies the collection of strip lines for the axis, which are visual elements used to mark or highlight specific ranges.</summary>
        public LiveObjects<StripLineSettingsModel> StripLines => LiveObjects<StripLineSettingsModel>(optional: true);

        /// <summary>The tabIndex value for the axis, determining its position in the tab order.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>The tickPosition property determines where the axis ticks are rendered in relation to the axis line.</summary>
        public Property<FusionStockChartAccumulationLabelPosition> TickPosition => Property<FusionStockChartAccumulationLabelPosition>(optional: true);

        /// <summary>Specifies the title of an axis, displayed along the axis to provide context about the represented data.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Specifies the padding between the axis title and the axis labels.</summary>
        public Property<double> TitlePadding => Property<double>(optional: true);

        /// <summary>Defines an angle for rotating the axis title.</summary>
        public Property<double?> TitleRotation => Property<double?>(optional: true);

        /// <summary>Options for customizing the appearance of the axis title, including font family, size, style, weight, and color.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>The valueType property defines the type of data that the axis can manage, ensuring correct rendering based on the data type.</summary>
        public Property<FusionStockChartValueType> ValueType => Property<FusionStockChartValueType>(optional: true);

        /// <summary>If set to true, axis labels will be visible in the chart.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>The axis is scaled by this factor.</summary>
        public Property<double> ZoomFactor => Property<double>(optional: true);

        /// <summary>Sets the position of the zoomed axis on the chart, with the zoomPosition property specifying the position within the zoomed range, from 0 (start) to 1 (end).</summary>
        public Property<double> ZoomPosition => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IAxisLabelClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAxisLabelClickEventArgs")]
    public sealed class IAxisLabelClickEventArgs : JsObject
    {
        /// <summary>Defines the axis to which the clicked label belongs.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the chart instance where the label was clicked.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Defines the index of the clicked axis label.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Defines the ID of the clicked axis label element.</summary>
        public Property<string> LabelID => Property<string>();

        /// <summary>Defines the location of the clicked axis label on the chart.</summary>
        public ChartLocation Location => LiveObject<ChartLocation>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the text of the clicked axis label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the value associated with the clicked axis label.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Defines the axis to which the clicked label belongs.</summary>
        public ReadOnly<Axis> AxisSource => ReadOnly<Axis>(name: "axis");

        /// <summary>Defines the chart instance where the label was clicked.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");

        /// <summary>Defines the location of the clicked axis label on the chart.</summary>
        public ReadOnly<ChartLocation> LocationSource => ReadOnly<ChartLocation>(name: "location");
    }

    /// <summary>What EJ2 passes or holds as IAxisMultiLabelRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAxisMultiLabelRenderEventArgs")]
    public sealed class IAxisMultiLabelRenderEventArgs : JsObject
    {
        /// <summary>Defines the text alignment for the multi-labels.</summary>
        public Property<FusionStockChartAlignment> Alignment => Property<FusionStockChartAlignment>();

        /// <summary>Defines the axis.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the text of the multi-label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the font style for the multi-labels.</summary>
        public FontModel TextStyle => LiveObject<FontModel>();

        /// <summary>Defines the axis.</summary>
        public ReadOnly<Axis> AxisSource => ReadOnly<Axis>(name: "axis");
    }

    /// <summary>What EJ2 passes or holds as IAxisRangeCalculatedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAxisRangeCalculatedEventArgs")]
    public sealed class IAxisRangeCalculatedEventArgs : JsObject
    {
        /// <summary>Defines the axis.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the interval of the axis range.</summary>
        public Property<double> Interval => Property<double>();

        /// <summary>Defines the maximum value of the axis range.</summary>
        public Property<double> Maximum => Property<double>();

        /// <summary>Defines the minimum value of the axis range.</summary>
        public Property<double> Minimum => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the axis.</summary>
        public ReadOnly<Axis> AxisSource => ReadOnly<Axis>(name: "axis");
    }

    /// <summary>The BarSeries module is used to render the bar series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BarSeries")]
    public sealed class BarSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's rect.</summary>
        public Rect Rect => LiveObject<Rect>();

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's rect.</summary>
        public ReadOnly<Rect> RectSource => ReadOnly<Rect>(name: "rect");
    }

    /// <summary>What EJ2 passes or holds as IPrintEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IPrintEventArgs")]
    public sealed class IPrintEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the HTML content of the chart that will be printed.</summary>
        public ElementObject HtmlContent => LiveObject<ElementObject>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the HTML content of the chart that will be printed.</summary>
        public ReadOnly<ElementObject> HtmlContentSource => ReadOnly<ElementObject>(name: "htmlContent");
    }

    /// <summary>What EJ2 passes or holds as IBeforeResizeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IBeforeResizeEventArgs")]
    public sealed class IBeforeResizeEventArgs : JsObject
    {
        /// <summary>Indicates whether the resizing event should be canceled.</summary>
        public Property<bool> CancelResizedEvent => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The BollingerBands module is used to render the Bollinger Band indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BollingerBands")]
    public sealed class BollingerBands : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The BoxAndWhiskerSeries module is used to render the box and whisker series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BoxAndWhiskerSeries")]
    public sealed class BoxAndWhiskerSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The BubbleSeries module is used to render the bubble series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BubbleSeries")]
    public sealed class BubbleSeries : JsObject
    {
        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point, Arg<bool> isInverted) => Method([(Arg<SeriesObject>)series, point, isInverted]);
    }

    /// <summary>The CandleSeries module is used to render the candle series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CandleSeries")]
    public sealed class CandleSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The Category module is used to render the category axis in charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Category")]
    public sealed class Category : JsObject
    {
        /// <summary>Method to calculate numeric datetime interval.</summary>
        public MethodResult<double> CalculateDateTimeNiceInterval(TypedSource<Axis> axis, TypedSource<Size> size, Arg<double> start, Arg<double> end, Arg<bool> isChart) => Method<double>([(Arg<Axis>)axis, (Arg<Size>)size, start, end, isChart]);

        /// <summary>Method to calculate numeric datetime interval.</summary>
        public MethodResult<double> CalculateDateTimeNiceInterval(TypedSource<Axis> axis, TypedSource<Size> size, Arg<double> start, Arg<double> end) => Method<double>([(Arg<Axis>)axis, (Arg<Size>)size, start, end]);

        /// <summary>Mirrors EJ2's updateActualRange.</summary>
        public void UpdateActualRange(TypedSource<Axis> axis, Arg<double> minimum, Arg<double> maximum, Arg<double> interval) => Method([(Arg<Axis>)axis, minimum, maximum, interval]);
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

    /// <summary>The ColumnSeries module is used to render the column series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ColumnSeries")]
    public sealed class ColumnSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's render.</summary>
        public void Render(TypedSource<SeriesObject> series) => Method([(Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for a class Column.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ColumnModel")]
    public sealed class ColumnModel : JsObject
    {
        /// <summary>Options to customize the border of the columns.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>The width of the column as a string accepts input both as '100px' and '100%'.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>The Crosshair module is used to render the crosshair for the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Crosshair")]
    public sealed class CrosshairObject : JsObject
    {
        /// <summary>Converts a specified color into a semi-transparent RGB string format.</summary>
        public MethodResult<string> CrosshairLightenColor(Arg<string> color) => Method<string>([color]);

        /// <summary>Mirrors EJ2's mouseMoveHandler.</summary>
        public void MouseMoveHandler(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);
    }

    /// <summary>The DataEditing module handles data editing functionalities for chart series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DataEditing")]
    public sealed class DataEditing : JsObject
    {
    }

    /// <summary>The DataLabel module is used to render data labels for data points.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DataLabel")]
    public sealed class DataLabel : JsObject
    {
        /// <summary>Mirrors EJ2's calculateTemplateLabelSize.</summary>
        public void CalculateTemplateLabelSize(TypedSource<HTMLElement> parentElement, TypedSource<HTMLElement> childElement, TypedSource<Points> point, TypedSource<SeriesObject> series, TypedSource<DataLabelSettingsModel> dataLabel, Arg<int> labelIndex, TypedSource<Rect> clip, Arg<bool> redraw, Arg<bool> isReactCallback, Arg<double> angle) => Method([(Arg<HTMLElement>)parentElement, (Arg<HTMLElement>)childElement, (Arg<Points>)point, (Arg<SeriesObject>)series, (Arg<DataLabelSettingsModel>)dataLabel, labelIndex, (Arg<Rect>)clip, redraw, isReactCallback, angle]);

        /// <summary>Mirrors EJ2's calculateTemplateLabelSize.</summary>
        public void CalculateTemplateLabelSize(TypedSource<HTMLElement> parentElement, TypedSource<HTMLElement> childElement, TypedSource<Points> point, TypedSource<SeriesObject> series, TypedSource<DataLabelSettingsModel> dataLabel, Arg<int> labelIndex, TypedSource<Rect> clip, Arg<bool> redraw, Arg<bool> isReactCallback) => Method([(Arg<HTMLElement>)parentElement, (Arg<HTMLElement>)childElement, (Arg<Points>)point, (Arg<SeriesObject>)series, (Arg<DataLabelSettingsModel>)dataLabel, labelIndex, (Arg<Rect>)clip, redraw, isReactCallback]);

        /// <summary>Mirrors EJ2's calculateTemplateLabelSize.</summary>
        public void CalculateTemplateLabelSize(TypedSource<HTMLElement> parentElement, TypedSource<HTMLElement> childElement, TypedSource<Points> point, TypedSource<SeriesObject> series, TypedSource<DataLabelSettingsModel> dataLabel, Arg<int> labelIndex, TypedSource<Rect> clip, Arg<bool> redraw) => Method([(Arg<HTMLElement>)parentElement, (Arg<HTMLElement>)childElement, (Arg<Points>)point, (Arg<SeriesObject>)series, (Arg<DataLabelSettingsModel>)dataLabel, labelIndex, (Arg<Rect>)clip, redraw]);

        /// <summary>Mirrors EJ2's commonId.</summary>
        public Property<string> CommonId => Property<string>();

        /// <summary>Mirrors EJ2's renderDataLabel.</summary>
        public LiveObjects<ElementObject> RenderDataLabel(TypedSource<SeriesObject> series, TypedSource<Points> point, TypedSource<HTMLElement> element, TypedSource<DataLabelSettingsModel> dataLabel) => ReturnedObjects<ElementObject>([(Arg<SeriesObject>)series, (Arg<Points>)point, (Arg<HTMLElement>)element, (Arg<DataLabelSettingsModel>)dataLabel]);

        /// <summary>Renders the stack labels for the chart.</summary>
        public void RenderStackLabels() => Method();
    }

    /// <summary>The DateTimeCategory module is used to render the datetime category axis in charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DateTimeCategory")]
    public sealed class DateTimeCategory : JsObject
    {
        /// <summary>Method to calculate numeric datetime interval.</summary>
        public MethodResult<double> CalculateDateTimeNiceInterval(TypedSource<Axis> axis, TypedSource<Size> size, Arg<double> start, Arg<double> end, Arg<bool> isChart) => Method<double>([(Arg<Axis>)axis, (Arg<Size>)size, start, end, isChart]);

        /// <summary>Method to calculate numeric datetime interval.</summary>
        public MethodResult<double> CalculateDateTimeNiceInterval(TypedSource<Axis> axis, TypedSource<Size> size, Arg<double> start, Arg<double> end) => Method<double>([(Arg<Axis>)axis, (Arg<Size>)size, start, end]);

        /// <summary>Mirrors EJ2's updateActualRange.</summary>
        public void UpdateActualRange(TypedSource<Axis> axis, Arg<double> minimum, Arg<double> maximum, Arg<double> interval) => Method([(Arg<Axis>)axis, minimum, maximum, interval]);
    }

    /// <summary>The DateTime module is used to render the datetime axis in charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DateTime")]
    public sealed class DateTimeObject : JsObject
    {
        /// <summary>Method to calculate numeric datetime interval.</summary>
        public MethodResult<double> CalculateDateTimeNiceInterval(TypedSource<Axis> axis, TypedSource<Size> size, Arg<double> start, Arg<double> end, Arg<bool> isChart) => Method<double>([(Arg<Axis>)axis, (Arg<Size>)size, start, end, isChart]);

        /// <summary>Method to calculate numeric datetime interval.</summary>
        public MethodResult<double> CalculateDateTimeNiceInterval(TypedSource<Axis> axis, TypedSource<Size> size, Arg<double> start, Arg<double> end) => Method<double>([(Arg<Axis>)axis, (Arg<Size>)size, start, end]);

        /// <summary>Mirrors EJ2's max.</summary>
        public Property<double> Max => Property<double>();

        /// <summary>Mirrors EJ2's min.</summary>
        public Property<double> Min => Property<double>();

        /// <summary>Mirrors EJ2's startValue.</summary>
        public Property<double> StartValue => Property<double>();

        /// <summary>Mirrors EJ2's updateActualRange.</summary>
        public void UpdateActualRange(TypedSource<Axis> axis, Arg<double> minimum, Arg<double> maximum, Arg<double> interval) => Method([(Arg<Axis>)axis, minimum, maximum, interval]);
    }

    /// <summary>What EJ2 passes or holds as IDataEditingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IDataEditingEventArgs")]
    public sealed class IDataEditingEventArgs : JsObject
    {
        /// <summary>Defines the new value of the point after the drag operation has started.</summary>
        public Property<double> NewValue => Property<double>();

        /// <summary>Defines the old value of the point before the drag operation started.</summary>
        public Property<double> OldValue => Property<double>();

        /// <summary>Defines the point being dragged.</summary>
        public Points Point => LiveObject<Points>();

        /// <summary>Defines the index of the point within the series.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>Defines the series to which the point belongs.</summary>
        public SeriesObject Series => LiveObject<SeriesObject>();

        /// <summary>Defines the index of the series containing the point.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Defines the point being dragged.</summary>
        public ReadOnly<Points> PointSource => ReadOnly<Points>(name: "point");

        /// <summary>Defines the series to which the point belongs.</summary>
        public ReadOnly<SeriesObject> SeriesSource => ReadOnly<SeriesObject>(name: "series");
    }

    /// <summary>What EJ2 passes or holds as IDragCompleteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IDragCompleteEventArgs")]
    public sealed class IDragCompleteEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The EmaIndicator module is used to render the Exponential Moving Average indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "EmaIndicator")]
    public sealed class EmaIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The ErrorBar module is used to render the error bar for series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ErrorBar")]
    public sealed class ErrorBar : JsObject
    {
        /// <summary>Mirrors EJ2's error.</summary>
        public Property<double> Error => Property<double>();

        /// <summary>Mirrors EJ2's errorHeight.</summary>
        public Property<double> ErrorHeight => Property<double>();

        /// <summary>Mirrors EJ2's meanCalculation.</summary>
        public Mean MeanCalculation(TypedSource<SeriesObject> series, Arg<FusionStockChartErrorBarMode> mode) => ReturnedObject<Mean>([(Arg<SeriesObject>)series, mode]);

        /// <summary>Mirrors EJ2's negativeHeight.</summary>
        public Property<double> NegativeHeight => Property<double>();

        /// <summary>Mirrors EJ2's positiveHeight.</summary>
        public Property<double> PositiveHeight => Property<double>();
    }

    /// <summary>The Export module is used to print and export the rendered chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Export")]
    public sealed class Export : JsObject
    {
        /// <summary>Exports the chart or charts to the specified file format.</summary>
        public void ExportValue(Arg<FusionStockChartExportType> type, Arg<string> fileName, Arg<FusionStockChartPdfPageOrientation> orientation) => Method([type, fileName, orientation], name: "export");

        /// <summary>Exports the chart or charts to the specified file format.</summary>
        public void ExportValue(Arg<FusionStockChartExportType> type, Arg<string> fileName) => Method([type, fileName], name: "export");

        /// <summary>Gets the data URL of the chart or accumulation chart.</summary>
        public void GetDataUrl(TypedSource<AccumulationChart> chart) => Method([(Arg<AccumulationChart>)chart]);

        /// <summary>Gets the data URL of the chart or accumulation chart.</summary>
        public void GetDataUrl(TypedSource<Chart> chart) => Method([(Arg<Chart>)chart]);
    }

    /// <summary>The Highlight module manages the highlighting of chart elements.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Highlight")]
    public sealed class Highlight : JsObject
    {
        /// <summary>Calculates the elements selected by dragging a rectangle on the chart.</summary>
        public void CalculateDragSelectedElements(TypedSource<Chart> chart, TypedSource<Rect> dragRect, Arg<bool> isClose) => Method([(Arg<Chart>)chart, (Arg<Rect>)dragRect, isClose]);

        /// <summary>Calculates the elements selected by dragging a rectangle on the chart.</summary>
        public void CalculateDragSelectedElements(TypedSource<Chart> chart, TypedSource<Rect> dragRect) => Method([(Arg<Chart>)chart, (Arg<Rect>)dragRect]);

        /// <summary>Calculates the selected elements based on the target element and event type.</summary>
        public void CalculateSelectedElements(TypedSource<HTMLElement> targetElement, Arg<string> eventType, Arg<bool> pointClick) => Method([(Arg<HTMLElement>)targetElement, eventType, pointClick]);

        /// <summary>Calculates the selected elements based on the target element and event type.</summary>
        public void CalculateSelectedElements(TypedSource<HTMLElement> targetElement, Arg<string> eventType) => Method([(Arg<HTMLElement>)targetElement, eventType]);

        /// <summary>Checks and updates the selection state of elements based on the provided criteria.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<bool> isLegend, Arg<double> series, Arg<string> legendStrokeColor) => Method([(Arg<ElementObject>)element, className, visibility, isLegend, series, legendStrokeColor]);

        /// <summary>Checks and updates the selection state of elements based on the provided criteria.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<bool> isLegend, Arg<double> series) => Method([(Arg<ElementObject>)element, className, visibility, isLegend, series]);

        /// <summary>Checks and updates the selection state of elements based on the provided criteria.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<bool> isLegend) => Method([(Arg<ElementObject>)element, className, visibility, isLegend]);

        /// <summary>Checks and updates the selection state of elements based on the provided criteria.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility) => Method([(Arg<ElementObject>)element, className, visibility]);

        /// <summary>Handles the selection logic for clustered data points in the chart.</summary>
        public void ClusterSelection(TypedSource<Chart> chart, TypedSource<Index> index) => Method([(Arg<Chart>)chart, (Arg<Index>)index]);

        /// <summary>Completes the selection process.</summary>
        public void CompleteSelection(TypedSource<HTMLElement> target, Arg<string> eventType) => Method([(Arg<HTMLElement>)target, eventType]);

        /// <summary>Initiates the drag operation.</summary>
        public void DragStart(TypedSource<Chart> chart, TypedSource<Rect> seriesClipRect, Arg<double> mouseDownX, Arg<double> mouseDownY, TypedSource<EventObject> @event) => Method([(Arg<Chart>)chart, (Arg<Rect>)seriesClipRect, mouseDownX, mouseDownY, (Arg<EventObject>)@event]);

        /// <summary>Updates the position of the dragged rectangle.</summary>
        public void DraggedRectMoved(TypedSource<Chart> chart, TypedSource<Rect> grabbedPoint, Arg<bool> doDrawing) => Method([(Arg<Chart>)chart, (Arg<Rect>)grabbedPoint, doDrawing]);

        /// <summary>Updates the position of the dragged rectangle.</summary>
        public void DraggedRectMoved(TypedSource<Chart> chart, TypedSource<Rect> grabbedPoint) => Method([(Arg<Chart>)chart, (Arg<Rect>)grabbedPoint]);

        /// <summary>Draws the dragging rectangle on the chart.</summary>
        public void DrawDraggingRect(TypedSource<Chart> chart, TypedSource<Rect> dragRect) => Method([(Arg<Chart>)chart, (Arg<Rect>)dragRect]);

        /// <summary>Mirrors EJ2's filterArray.</summary>
        public LiveObjects<Rect> FilterArray => LiveObjects<Rect>();

        /// <summary>Finds the elements in the chart corresponding to the specified series and data point index.</summary>
        public LiveObjects<ElementObject> FindElements(TypedSource<Chart> chart, TypedSource<SeriesModel> series, TypedSource<Index> index, Arg<string> suffix, Arg<bool> marker, Arg<bool> dataLabel) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<SeriesModel>)series, (Arg<Index>)index, suffix, marker, dataLabel]);

        /// <summary>Finds the elements in the chart corresponding to the specified series and data point index.</summary>
        public LiveObjects<ElementObject> FindElements(TypedSource<Chart> chart, TypedSource<SeriesModel> series, TypedSource<Index> index, Arg<string> suffix, Arg<bool> marker) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<SeriesModel>)series, (Arg<Index>)index, suffix, marker]);

        /// <summary>Finds the elements in the chart corresponding to the specified series and data point index.</summary>
        public LiveObjects<ElementObject> FindElements(TypedSource<Chart> chart, TypedSource<SeriesModel> series, TypedSource<Index> index, Arg<string> suffix) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<SeriesModel>)series, (Arg<Index>)index, suffix]);

        /// <summary>Finds the elements in the chart corresponding to the specified series and data point index.</summary>
        public LiveObjects<ElementObject> FindElements(TypedSource<Chart> chart, TypedSource<SeriesModel> series, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<SeriesModel>)series, (Arg<Index>)index]);

        /// <summary>Mirrors EJ2's generateStyle.</summary>
        public MethodResult<string> GenerateStyle(TypedSource<SeriesModel> series) => Method<string>([(Arg<SeriesModel>)series]);

        /// <summary>Retrieves the DOM elements corresponding to the cluster of data points at the specified index.</summary>
        public LiveObjects<ElementObject> GetClusterElements(TypedSource<Chart> chart, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index]);

        /// <summary>Retrieves the DOM elements corresponding to the specified data point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart> chart, TypedSource<Index> index, Arg<string> suffix, Arg<bool> marker, Arg<bool> dataLabel) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index, suffix, marker, dataLabel]);

        /// <summary>Retrieves the DOM elements corresponding to the specified data point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart> chart, TypedSource<Index> index, Arg<string> suffix, Arg<bool> marker) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index, suffix, marker]);

        /// <summary>Retrieves the DOM elements corresponding to the specified data point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart> chart, TypedSource<Index> index, Arg<string> suffix) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index, suffix]);

        /// <summary>Retrieves the DOM elements corresponding to the specified data point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart> chart, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index]);

        /// <summary>Gets the CSS class for selection based on the provided identifier.</summary>
        public MethodResult<string> GetSelectionClass(Arg<string> id) => Method<string>([id]);

        /// <summary>Retrieves the SVG elements associated with a particular series in the chart.</summary>
        public LiveObjects<ElementObject> GetSeriesElements(TypedSource<SeriesModel> series) => ReturnedObjects<ElementObject>([(Arg<SeriesModel>)series]);

        /// <summary>Highlights the specified chart element.</summary>
        public void HighlightChart(TypedSource<ElementObject> target, Arg<string> eventType) => Method([(Arg<ElementObject>)target, eventType]);

        /// <summary>Finds the index associated with a particular element ID.</summary>
        public Index IndexFinder(Arg<string> id) => ReturnedObject<Index>([id]);

        /// <summary>Method to select the point and series.</summary>
        public void InvokeHighlight(TypedSource<Chart> chart) => Method([(Arg<Chart>)chart]);

        /// <summary>Method to select the point and series.</summary>
        public void InvokeSelection(TypedSource<Chart> chart) => Method([(Arg<Chart>)chart]);

        /// <summary>Checks if the target element is already selected for the specified event type.</summary>
        public MethodResult<bool> IsAlreadySelected(TypedSource<ElementObject> targetElem, Arg<string> eventType) => Method<bool>([(Arg<ElementObject>)targetElem, eventType]);

        /// <summary>Handles selection on legend item click.</summary>
        public void LegendSelection(TypedSource<Chart> chart, Arg<double> series, TypedSource<ElementObject> targetElement, Arg<string> eventType) => Method([(Arg<Chart>)chart, series, (Arg<ElementObject>)targetElement, eventType]);

        /// <summary>Handles the mouse move event.</summary>
        public void MouseMove(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Mirrors EJ2's pathIndex.</summary>
        public Property<int> PathIndex => Property<int>();

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<AccumulationChart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<AccumulationChart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart3D>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<CircularChart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<CircularChart3D>)chart, color, index, patternName, opacity]);

        /// <summary>Performs selection based on the provided index and chart.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart> chart, TypedSource<ElementObject?> element, Arg<bool> pointClick) => Method([(Arg<Index>)index, (Arg<Chart>)chart, (Arg<ElementObject?>)element, pointClick]);

        /// <summary>Performs selection based on the provided index and chart.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart> chart, TypedSource<ElementObject?> element) => Method([(Arg<Index>)index, (Arg<Chart>)chart, (Arg<ElementObject?>)element]);

        /// <summary>Performs selection based on the provided index and chart.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart> chart) => Method([(Arg<Index>)index, (Arg<Chart>)chart]);

        /// <summary>Checks if range color mapping is enabled for the chart.</summary>
        public MethodResult<bool> RangeColorMappingEnabled() => Method<bool>();

        /// <summary>Redraws the selection or highlight on the chart.</summary>
        public void RedrawSelection(TypedSource<Chart> chart, Arg<FusionStockChartSelectionMode> oldMode, Arg<bool> chartRedraw) => Method([(Arg<Chart>)chart, oldMode, chartRedraw]);

        /// <summary>Redraws the selection or highlight on the chart.</summary>
        public void RedrawSelection(TypedSource<Chart> chart, Arg<FusionStockChartSelectionMode> oldMode) => Method([(Arg<Chart>)chart, oldMode]);

        /// <summary>Updates the selection rectangle during resizing.</summary>
        public void ResizingSelectionRect(TypedSource<Chart> chart, TypedSource<ChartLocation> location, Arg<bool> tapped, TypedSource<ElementObject?> target) => Method([(Arg<Chart>)chart, (Arg<ChartLocation>)location, tapped, (Arg<ElementObject?>)target]);

        /// <summary>Updates the selection rectangle during resizing.</summary>
        public void ResizingSelectionRect(TypedSource<Chart> chart, TypedSource<ChartLocation> location, Arg<bool> tapped) => Method([(Arg<Chart>)chart, (Arg<ChartLocation>)location, tapped]);

        /// <summary>Updates the selection rectangle during resizing.</summary>
        public void ResizingSelectionRect(TypedSource<Chart> chart, TypedSource<ChartLocation> location) => Method([(Arg<Chart>)chart, (Arg<ChartLocation>)location]);

        /// <summary>Handles the selection and dragging functionality for the chart.</summary>
        public void SelectionAndDrag(TypedSource<Chart> chart, TypedSource<ElementObject> target, Arg<string> eventType) => Method([(Arg<Chart>)chart, (Arg<ElementObject>)target, eventType]);

        /// <summary>Completes the selection process based on the provided index and selection mode.</summary>
        public void SelectionComplete(TypedSource<Chart> chart, TypedSource<Index> index, Arg<FusionStockChartSelectionMode> selectionMode) => Method([(Arg<Chart>)chart, (Arg<Index>)index, selectionMode]);

        /// <summary>Mirrors EJ2's seriesIndex.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Checks if two Index objects are equal.</summary>
        public MethodResult<bool> ToEquals(TypedSource<Index> first, TypedSource<Index> second, Arg<bool> checkSeriesOnly) => Method<bool>([(Arg<Index>)first, (Arg<Index>)second, checkSeriesOnly]);
    }

    /// <summary>The HiloOpenCloseSeries module is used to render the hilo open close series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "HiloOpenCloseSeries")]
    public sealed class HiloOpenCloseSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The HiloSeries module is used to render the hilo series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "HiloSeries")]
    public sealed class HiloSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The HistogramSeries module is used to render the histogram series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "HistogramSeries")]
    public sealed class HistogramSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for a class TechnicalIndicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TechnicalIndicatorModel")]
    public sealed class TechnicalIndicatorModel : JsObject
    {
        /// <summary>Options to improve accessibility for technical indicator elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>(optional: true);

        /// <summary>Options for customizing the animation of the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>Configures the settings for customizing the Bollinger Bands in the indicator.</summary>
        public Property<string> BandColor => Property<string>(optional: true);

        /// <summary>The data source field that contains the close value.</summary>
        public Property<string> Close => Property<string>(optional: true);

        /// <summary>The data source field that contains the color mapping value.</summary>
        public Property<string> ColorName => Property<string>(optional: true);

        /// <summary>Defines the period over which price changes determine the %D value in stochastic indicators.</summary>
        public Property<double> DPeriod => Property<double>(optional: true);

        /// <summary>Defines the pattern of dashes and gaps used to stroke the lines in Line type series.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Specifies the data source for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>This property is used to improve chart performance through data mapping for the series data source.</summary>
        public Property<bool> EnableComplexProperty => Property<bool>(optional: true);

        /// <summary>Sets the fast period to define the MACD line.</summary>
        public Property<double> FastPeriod => Property<double>(optional: true);

        /// <summary>Defines the field used to compare the current value with previous values.</summary>
        public Property<FusionStockChartFinancialDataFields> Field => Property<FusionStockChartFinancialDataFields>(optional: true);

        /// <summary>The fill color for the series, which accepts values in hex or rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>The data source field that contains the high value.</summary>
        public Property<string> High => Property<string>(optional: true);

        /// <summary>Defines the look-back period for price changes used to calculate the %K value in stochastic indicators.</summary>
        public Property<double> KPeriod => Property<double>(optional: true);

        /// <summary>Applies a linear gradient fill to the indicator.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>The data source field that contains the low value.</summary>
        public Property<string> Low => Property<string>(optional: true);

        /// <summary>Defines the appearance of the lower line in technical indicators.</summary>
        public ConnectorModel LowerLine => LiveObject<ConnectorModel>(optional: true);

        /// <summary>Defines the appearance of the MACD line in the MACD indicator.</summary>
        public ConnectorModel MacdLine => LiveObject<ConnectorModel>(optional: true);

        /// <summary>Specifies the color for negative bars in the MACD indicator.</summary>
        public Property<string> MacdNegativeColor => Property<string>(optional: true);

        /// <summary>Specifies the color for positive bars in the MACD indicator.</summary>
        public Property<string> MacdPositiveColor => Property<string>(optional: true);

        /// <summary>Defines the type of the MACD (Moving Average Convergence Divergence) indicator.</summary>
        public Property<FusionStockChartMacdType> MacdType => Property<FusionStockChartMacdType>(optional: true);

        /// <summary>The data source field that contains the open value.</summary>
        public Property<string> Open => Property<string>(optional: true);

        /// <summary>Specifies the over-bought (threshold) values applicable for RSI and stochastic indicators.</summary>
        public Property<double> OverBought => Property<double>(optional: true);

        /// <summary>Defines the over-sold (threshold) values for RSI and stochastic indicators.</summary>
        public Property<double> OverSold => Property<double>(optional: true);

        /// <summary>Defines the period over which price changes are considered for trend prediction.</summary>
        public Property<double> Period => Property<double>(optional: true);

        /// <summary>Defines the appearance of the period line in technical indicators.</summary>
        public ConnectorModel PeriodLine => LiveObject<ConnectorModel>(optional: true);

        /// <summary>The data source field that contains the color value of a point.</summary>
        public Property<string> PointColorMapping => Property<string>(optional: true);

        /// <summary>Specifies a query to select data from the data source.</summary>
        public Query Query => LiveObject<Query>(optional: true);

        /// <summary>Applies a radial gradient fill to the indicator.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Defines the axis along which the line series will be split.</summary>
        public Property<FusionStockChartSegment> SegmentAxis => Property<FusionStockChartSegment>(optional: true);

        /// <summary>Specifies a collection of regions used to differentiate a line series.</summary>
        public LiveObjects<ChartSegmentModel> Segments => LiveObjects<ChartSegmentModel>(optional: true);

        /// <summary>Specifies the name of the series to be used for displaying the indicator data.</summary>
        public Property<string> SeriesName => Property<string>(optional: true);

        /// <summary>Specifies whether to enable or disable the over-bought and over-sold regions.</summary>
        public Property<bool> ShowZones => Property<bool>(optional: true);

        /// <summary>Sets the slow period for defining the MACD line.</summary>
        public Property<double> SlowPeriod => Property<double>(optional: true);

        /// <summary>Sets the standard deviation values used to define the upper and lower Bollinger Bands.</summary>
        public Property<double> StandardDeviation => Property<double>(optional: true);

        /// <summary>Defines the types of technical indicators.</summary>
        public Property<FusionStockChartTechnicalIndicators> Type => Property<FusionStockChartTechnicalIndicators>(optional: true);

        /// <summary>Defines the appearance of the upper line in technical indicators.</summary>
        public ConnectorModel UpperLine => LiveObject<ConnectorModel>(optional: true);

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
    }

    /// <summary>What EJ2 passes or holds as LastValueLabel.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LastValueLabel")]
    public sealed class LastValueLabel : JsObject
    {
        /// <summary>Mirrors EJ2's commonId.</summary>
        public Property<string> CommonId => Property<string>();

        /// <summary>Mirrors EJ2's initPrivateVariables.</summary>
        public void InitPrivateVariables(TypedSource<Chart> chart) => Method([(Arg<Chart>)chart]);

        /// <summary>Mirrors EJ2's locationX.</summary>
        public Property<double> LocationX => Property<double>();

        /// <summary>Mirrors EJ2's locationY.</summary>
        public Property<double> LocationY => Property<double>();

        /// <summary>Mirrors EJ2's render.</summary>
        public void Render(TypedSource<SeriesObject> series, TypedSource<Chart> chart, Arg<FusionStockChartLastValueLabelSettingsModel> lastValueLabel, Arg<bool> isExisting) => Method([(Arg<SeriesObject>)series, (Arg<Chart>)chart, lastValueLabel, isExisting]);

        /// <summary>Mirrors EJ2's render.</summary>
        public void Render(TypedSource<SeriesObject> series, TypedSource<Chart> chart, Arg<FusionStockChartLastValueLabelSettingsModel> lastValueLabel) => Method([(Arg<SeriesObject>)series, (Arg<Chart>)chart, lastValueLabel]);
    }

    /// <summary>What EJ2 passes or holds as ILegendClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ILegendClickEventArgs")]
    public sealed class ILegendClickEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the chart instance when the legend is clicked.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Defines the shape of the clicked legend item.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>Defines the text of the clicked legend item.</summary>
        public Property<string> LegendText => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the list of points mapped to the legend item.</summary>
        public LiveObjects<Points> Points => LiveObjects<Points>();

        /// <summary>Defines the series associated with the clicked legend item.</summary>
        public SeriesObject Series => LiveObject<SeriesObject>();

        /// <summary>Defines the chart instance when the legend is clicked.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");

        /// <summary>Defines the series associated with the clicked legend item.</summary>
        public ReadOnly<SeriesObject> SeriesSource => ReadOnly<SeriesObject>(name: "series");
    }

    /// <summary>The Legend module is used to render the legend for the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Legend")]
    public sealed class Legend : JsObject
    {
        /// <summary>Mirrors EJ2's chartRowCount.</summary>
        public Property<int> ChartRowCount => Property<int>();

        /// <summary>Mirrors EJ2's maxWidth.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Mirrors EJ2's totalPages.</summary>
        public Property<double> TotalPages => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as ILegendRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ILegendRenderEventArgs")]
    public sealed class ILegendRenderEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the legend fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the legend marker shape.</summary>
        public Property<FusionStockChartChartShape> MarkerShape => Property<FusionStockChartChartShape>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the legend shape.</summary>
        public Property<FusionStockChartLegendShape> Shape => Property<FusionStockChartLegendShape>();

        /// <summary>Defined the legend template.</summary>
        public Property<string> Template => Property<string>(optional: true);

        /// <summary>Defines the legend text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class LegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LegendSettingsModel")]
    public sealed class LegendSettingsModel : JsObject
    {
        /// <summary>Options to improve accessibility for legend elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>(optional: true);

        /// <summary>Defines the alignment of the legend in the chart.</summary>
        public Property<FusionStockChartAlignment> Alignment => Property<FusionStockChartAlignment>(optional: true);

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
        public Property<FusionStockChartLegendLayout> Layout => Property<FusionStockChartLegendLayout>(optional: true);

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
        public Property<FusionStockChartLegendMode> Mode => Property<FusionStockChartLegendMode>(optional: true);

        /// <summary>Customizes the opacity of the legend.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Option to customize the padding around the legend items.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Sets the position of the legend in the chart.</summary>
        public Property<FusionStockChartLegendPosition> Position => Property<FusionStockChartLegendPosition>(optional: true);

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
        public Property<FusionStockChartLabelOverflow> TextOverflow => Property<FusionStockChartLabelOverflow>(optional: true);

        /// <summary>The textStyle property provides options to customize the appearance of the text in the legend, including the font family, size, style, weight, and color.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the text wrap behavior for the legend text when it overflows.</summary>
        public Property<FusionStockChartTextWrap> TextWrap => Property<FusionStockChartTextWrap>(optional: true);

        /// <summary>Specifies the title of the legend.</summary>
        public Property<string?> Title => Property<string?>(optional: true);

        /// <summary>The titlePosition property specifies the position of the legend title.</summary>
        public Property<FusionStockChartLegendTitlePosition> TitlePosition => Property<FusionStockChartLegendTitlePosition>(optional: true);

        /// <summary>The titleStyle property configures the font settings for the legend title, including font family, size, style, weight, and color.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>If set to true, the series visibility will collapse based on the legend's visibility.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>If set to true, the legend will be displayed for the chart.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the legend in pixels.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>The LineSeries module is used to render the line series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LineSeries")]
    public sealed class LineSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>What EJ2 passes or holds as ILoadedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ILoadedEventArgs")]
    public sealed class ILoadedEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the instance of the chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the theme applied to the chart, if available.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>(optional: true);

        /// <summary>Defines the instance of the chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The Logarithmic module is used to render the logarithmic axis in charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Logarithmic")]
    public sealed class Logarithmic : JsObject
    {
        /// <summary>Mirrors EJ2's updateActualRange.</summary>
        public void UpdateActualRange(TypedSource<Axis> axis, Arg<double> minimum, Arg<double> maximum, Arg<double> interval) => Method([(Arg<Axis>)axis, minimum, maximum, interval]);
    }

    /// <summary>The MacdIndicator module is used to render the Moving Average Convergence Divergence indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MacdIndicator")]
    public sealed class MacdIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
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

    /// <summary>The MomentumIndicator module is used to render the Momentum indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MomentumIndicator")]
    public sealed class MomentumIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The MultiColoredAreaSeries module is used to render area series with multiple colors.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MultiColoredAreaSeries")]
    public sealed class MultiColoredAreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's sortSegments.</summary>
        public MethodResult<IReadOnlyList<FusionStockChartChartSegmentModel>> SortSegments(TypedSource<SeriesObject> series, Arg<IReadOnlyList<FusionStockChartChartSegmentModel>> chartSegments) => Method<IReadOnlyList<FusionStockChartChartSegmentModel>>([(Arg<SeriesObject>)series, chartSegments]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The MultiColoredLineSeries module is used to render line series with multiple colors.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MultiColoredLineSeries")]
    public sealed class MultiColoredLineSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's sortSegments.</summary>
        public MethodResult<IReadOnlyList<FusionStockChartChartSegmentModel>> SortSegments(TypedSource<SeriesObject> series, Arg<IReadOnlyList<FusionStockChartChartSegmentModel>> chartSegments) => Method<IReadOnlyList<FusionStockChartChartSegmentModel>>([(Arg<SeriesObject>)series, chartSegments]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>What EJ2 passes or holds as IMultiLevelLabelClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IMultiLevelLabelClickEventArgs")]
    public sealed class IMultiLevelLabelClickEventArgs : JsObject
    {
        /// <summary>Defines the axis associated with the clicked label.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the end value of the clicked multi-level label.</summary>
        public WriteOnly<DateTime> EndDate => WriteOnly<DateTime>(name: "end");

        /// <summary>Defines the end value of the clicked multi-level label.</summary>
        public WriteOnly<double> EndNumber => WriteOnly<double>(name: "end");

        /// <summary>Defines the end value of the clicked multi-level label.</summary>
        public WriteOnly<string> End => WriteOnly<string>();

        /// <summary>Defines the level of the clicked multi-level label.</summary>
        public Property<double> Level => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the start value of the clicked multi-level label.</summary>
        public WriteOnly<DateTime> StartDate => WriteOnly<DateTime>(name: "start");

        /// <summary>Defines the start value of the clicked multi-level label.</summary>
        public WriteOnly<double> StartNumber => WriteOnly<double>(name: "start");

        /// <summary>Defines the start value of the clicked multi-level label.</summary>
        public WriteOnly<string> Start => WriteOnly<string>();

        /// <summary>Defines the text of the clicked multi-level label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the axis associated with the clicked label.</summary>
        public ReadOnly<Axis> AxisSource => ReadOnly<Axis>(name: "axis");
    }

    /// <summary>The MultiLevelLabel module is used to render multi-level labels in charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MultiLevelLabel")]
    public sealed class MultiLevelLabel : JsObject
    {
    }

    /// <summary>The ParetoSeries module is used to render the pareto series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ParetoSeries")]
    public sealed class ParetoSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's paretoAxes.</summary>
        public LiveObjects<Axis> ParetoAxes => LiveObjects<Axis>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as IPointRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IPointRenderEventArgs")]
    public sealed class IPointRenderEventArgs : JsObject
    {
        /// <summary>Defines the point border.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the corner radius of the point.</summary>
        public CornerRadiusModel CornerRadius => LiveObject<CornerRadiusModel>(optional: true);

        /// <summary>Defines the point fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the point height.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the point.</summary>
        public Points Point => LiveObject<Points>();

        /// <summary>Defines the series of the point.</summary>
        public SeriesObject Series => LiveObject<SeriesObject>();

        /// <summary>Defines the point marker shape.</summary>
        public Property<FusionStockChartChartShape> Shape => Property<FusionStockChartChartShape>(optional: true);

        /// <summary>Defines the point width.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Defines the point.</summary>
        public ReadOnly<Points> PointSource => ReadOnly<Points>(name: "point");

        /// <summary>Defines the series of the point.</summary>
        public ReadOnly<SeriesObject> SeriesSource => ReadOnly<SeriesObject>(name: "series");
    }

    /// <summary>The PolarSeries module is used to render the polar series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "PolarSeries")]
    public sealed class PolarSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's centerX.</summary>
        public Property<double> CenterX => Property<double>();

        /// <summary>Mirrors EJ2's centerY.</summary>
        public Property<double> CenterY => Property<double>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's drawYAxisLabels.</summary>
        public void DrawYAxisLabels(TypedSource<Axis> axis, Arg<int> index) => Method([(Arg<Axis>)axis, index]);

        /// <summary>Mirrors EJ2's getPolarIsInversedPath.</summary>
        public MethodResult<string> GetPolarIsInversedPath(TypedSource<Axis> xAxis, Arg<string> endPoint) => Method<string>([(Arg<Axis>)xAxis, endPoint]);

        /// <summary>Mirrors EJ2's startAngle.</summary>
        public Property<double> StartAngle => Property<double>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The RadarSeries module is used to render the radar series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RadarSeries")]
    public sealed class RadarSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's centerX.</summary>
        public Property<double> CenterX => Property<double>();

        /// <summary>Mirrors EJ2's centerY.</summary>
        public Property<double> CenterY => Property<double>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's drawYAxisLabels.</summary>
        public void DrawYAxisLabels(TypedSource<Axis> axis, Arg<int> index) => Method([(Arg<Axis>)axis, index]);

        /// <summary>Mirrors EJ2's getPolarIsInversedPath.</summary>
        public MethodResult<string> GetPolarIsInversedPath(TypedSource<Axis> xAxis, Arg<string> endPoint) => Method<string>([(Arg<Axis>)xAxis, endPoint]);

        /// <summary>Mirrors EJ2's getRadarIsInversedPath.</summary>
        public MethodResult<string> GetRadarIsInversedPath(TypedSource<Axis> xAxis, Arg<string> endPoint) => Method<string>([(Arg<Axis>)xAxis, endPoint]);

        /// <summary>Mirrors EJ2's startAngle.</summary>
        public Property<double> StartAngle => Property<double>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The RangeAreaSeries module is used to render the range area series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RangeAreaSeries")]
    public sealed class RangeAreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Adds a line path to equate the start and end paths.</summary>
        public void AddPath(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's borderDirection.</summary>
        public Property<string> BorderDirection => Property<string>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>Interface for a class RangeColorSetting.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RangeColorSettingModel")]
    public sealed class RangeColorSettingModel : JsObject
    {
        /// <summary>Specifies the fill colors for points that lie within the given range.</summary>
        public Property<IReadOnlyList<string>> Colors => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the end value of the color mapping range.</summary>
        public Property<double> End => Property<double>(optional: true);

        /// <summary>Specifies the name or label for the range mapping item.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Specifies the start value of the color mapping range.</summary>
        public Property<double> Start => Property<double>(optional: true);
    }

    /// <summary>The RangeColumnSeries module is used to render the range column series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RangeColumnSeries")]
    public sealed class RangeColumnSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The RangeStepAreaSeries module is used to render the range step area series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RangeStepAreaSeries")]
    public sealed class RangeStepAreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Adds a line path to equate the start and end paths.</summary>
        public void AddPath(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>What EJ2 passes or holds as IResizeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IResizeEventArgs")]
    public sealed class IResizeEventArgs : JsObject
    {
        /// <summary>Defines the size of the chart after resizing.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the previous size of the chart before resizing.</summary>
        public Size PreviousSize => LiveObject<Size>();

        /// <summary>Defines the size of the chart after resizing.</summary>
        public ReadOnly<Size> CurrentSizeSource => ReadOnly<Size>(name: "currentSize");

        /// <summary>Defines the previous size of the chart before resizing.</summary>
        public ReadOnly<Size> PreviousSizeSource => ReadOnly<Size>(name: "previousSize");
    }

    /// <summary>Interface for a class Row.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RowModel")]
    public sealed class RowModel : JsObject
    {
        /// <summary>Options to customize the border of the rows.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>The height of the row as a string accepts input both as '100px' and '100%'.</summary>
        public Property<string> Height => Property<string>(optional: true);
    }

    /// <summary>The RsiIndicator module is used to render the Relative Strength Index indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RsiIndicator")]
    public sealed class RsiIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The SmaIndicator module is used to render the Simple Moving Average indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmaIndicator")]
    public sealed class SmaIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The ScatterSeries module is used to render the scatter series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ScatterSeries")]
    public sealed class ScatterSeries : JsObject
    {
        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point, Arg<bool> isInverted) => Method([(Arg<SeriesObject>)series, point, isInverted]);
    }

    /// <summary>What EJ2 passes or holds as IScrollEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IScrollEventArgs")]
    public sealed class IScrollEventArgs : JsObject
    {
        /// <summary>Defines the scroll axis.</summary>
        public Axis Axis => LiveObject<Axis>(optional: true);

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the range of the axis.</summary>
        public ScrollbarSettingsRangeModel CurrentRange => LiveObject<ScrollbarSettingsRangeModel>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the previous range of the axis.</summary>
        public ScrollbarSettingsRangeModel PreviousAxisRange => LiveObject<ScrollbarSettingsRangeModel>(optional: true);

        /// <summary>Defines the previous visible range.</summary>
        public VisibleRangeModel PreviousRange => LiveObject<VisibleRangeModel>(optional: true);

        /// <summary>Defines the previous zoom factor.</summary>
        public Property<double> PreviousZoomFactor => Property<double>(optional: true);

        /// <summary>Defines the previous zoom position.</summary>
        public Property<double> PreviousZoomPosition => Property<double>(optional: true);

        /// <summary>Defines the visible range.</summary>
        public VisibleRangeModel Range => LiveObject<VisibleRangeModel>(optional: true);

        /// <summary>Defines the zoom factor.</summary>
        public Property<double> ZoomFactor => Property<double>(optional: true);

        /// <summary>Defines the zoom position.</summary>
        public Property<double> ZoomPosition => Property<double>(optional: true);

        /// <summary>Defines the scroll axis.</summary>
        public ReadOnly<Axis?> AxisSource => ReadOnly<Axis?>(name: "axis", optional: true);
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

    /// <summary>What EJ2 passes or holds as ISelectionCompleteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISelectionCompleteEventArgs")]
    public sealed class ISelectionCompleteEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the chart instance where the selection was completed.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the chart instance where the selection was completed.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The Selection module handles the selection of chart elements.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Selection")]
    public sealed class Selection : JsObject
    {
        /// <summary>Calculates the elements selected by dragging a rectangle on the chart.</summary>
        public void CalculateDragSelectedElements(TypedSource<Chart> chart, TypedSource<Rect> dragRect, Arg<bool> isClose) => Method([(Arg<Chart>)chart, (Arg<Rect>)dragRect, isClose]);

        /// <summary>Calculates the elements selected by dragging a rectangle on the chart.</summary>
        public void CalculateDragSelectedElements(TypedSource<Chart> chart, TypedSource<Rect> dragRect) => Method([(Arg<Chart>)chart, (Arg<Rect>)dragRect]);

        /// <summary>Calculates the selected elements based on the target element and event type.</summary>
        public void CalculateSelectedElements(TypedSource<HTMLElement> targetElement, Arg<string> eventType, Arg<bool> pointClick) => Method([(Arg<HTMLElement>)targetElement, eventType, pointClick]);

        /// <summary>Calculates the selected elements based on the target element and event type.</summary>
        public void CalculateSelectedElements(TypedSource<HTMLElement> targetElement, Arg<string> eventType) => Method([(Arg<HTMLElement>)targetElement, eventType]);

        /// <summary>Checks and updates the selection state of elements based on the provided criteria.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<bool> isLegend, Arg<double> series, Arg<string> legendStrokeColor) => Method([(Arg<ElementObject>)element, className, visibility, isLegend, series, legendStrokeColor]);

        /// <summary>Checks and updates the selection state of elements based on the provided criteria.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<bool> isLegend, Arg<double> series) => Method([(Arg<ElementObject>)element, className, visibility, isLegend, series]);

        /// <summary>Checks and updates the selection state of elements based on the provided criteria.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<bool> isLegend) => Method([(Arg<ElementObject>)element, className, visibility, isLegend]);

        /// <summary>Checks and updates the selection state of elements based on the provided criteria.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility) => Method([(Arg<ElementObject>)element, className, visibility]);

        /// <summary>Handles the selection logic for clustered data points in the chart.</summary>
        public void ClusterSelection(TypedSource<Chart> chart, TypedSource<Index> index) => Method([(Arg<Chart>)chart, (Arg<Index>)index]);

        /// <summary>Completes the selection process.</summary>
        public void CompleteSelection(TypedSource<HTMLElement> target, Arg<string> eventType) => Method([(Arg<HTMLElement>)target, eventType]);

        /// <summary>Initiates the drag operation.</summary>
        public void DragStart(TypedSource<Chart> chart, TypedSource<Rect> seriesClipRect, Arg<double> mouseDownX, Arg<double> mouseDownY, TypedSource<EventObject> @event) => Method([(Arg<Chart>)chart, (Arg<Rect>)seriesClipRect, mouseDownX, mouseDownY, (Arg<EventObject>)@event]);

        /// <summary>Updates the position of the dragged rectangle.</summary>
        public void DraggedRectMoved(TypedSource<Chart> chart, TypedSource<Rect> grabbedPoint, Arg<bool> doDrawing) => Method([(Arg<Chart>)chart, (Arg<Rect>)grabbedPoint, doDrawing]);

        /// <summary>Updates the position of the dragged rectangle.</summary>
        public void DraggedRectMoved(TypedSource<Chart> chart, TypedSource<Rect> grabbedPoint) => Method([(Arg<Chart>)chart, (Arg<Rect>)grabbedPoint]);

        /// <summary>Draws the dragging rectangle on the chart.</summary>
        public void DrawDraggingRect(TypedSource<Chart> chart, TypedSource<Rect> dragRect) => Method([(Arg<Chart>)chart, (Arg<Rect>)dragRect]);

        /// <summary>Mirrors EJ2's filterArray.</summary>
        public LiveObjects<Rect> FilterArray => LiveObjects<Rect>();

        /// <summary>Finds the elements in the chart corresponding to the specified series and data point index.</summary>
        public LiveObjects<ElementObject> FindElements(TypedSource<Chart> chart, TypedSource<SeriesModel> series, TypedSource<Index> index, Arg<string> suffix, Arg<bool> marker, Arg<bool> dataLabel) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<SeriesModel>)series, (Arg<Index>)index, suffix, marker, dataLabel]);

        /// <summary>Finds the elements in the chart corresponding to the specified series and data point index.</summary>
        public LiveObjects<ElementObject> FindElements(TypedSource<Chart> chart, TypedSource<SeriesModel> series, TypedSource<Index> index, Arg<string> suffix, Arg<bool> marker) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<SeriesModel>)series, (Arg<Index>)index, suffix, marker]);

        /// <summary>Finds the elements in the chart corresponding to the specified series and data point index.</summary>
        public LiveObjects<ElementObject> FindElements(TypedSource<Chart> chart, TypedSource<SeriesModel> series, TypedSource<Index> index, Arg<string> suffix) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<SeriesModel>)series, (Arg<Index>)index, suffix]);

        /// <summary>Finds the elements in the chart corresponding to the specified series and data point index.</summary>
        public LiveObjects<ElementObject> FindElements(TypedSource<Chart> chart, TypedSource<SeriesModel> series, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<SeriesModel>)series, (Arg<Index>)index]);

        /// <summary>Mirrors EJ2's generateStyle.</summary>
        public MethodResult<string> GenerateStyle(TypedSource<SeriesModel> series) => Method<string>([(Arg<SeriesModel>)series]);

        /// <summary>Retrieves the DOM elements corresponding to the cluster of data points at the specified index.</summary>
        public LiveObjects<ElementObject> GetClusterElements(TypedSource<Chart> chart, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index]);

        /// <summary>Retrieves the DOM elements corresponding to the specified data point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart> chart, TypedSource<Index> index, Arg<string> suffix, Arg<bool> marker, Arg<bool> dataLabel) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index, suffix, marker, dataLabel]);

        /// <summary>Retrieves the DOM elements corresponding to the specified data point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart> chart, TypedSource<Index> index, Arg<string> suffix, Arg<bool> marker) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index, suffix, marker]);

        /// <summary>Retrieves the DOM elements corresponding to the specified data point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart> chart, TypedSource<Index> index, Arg<string> suffix) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index, suffix]);

        /// <summary>Retrieves the DOM elements corresponding to the specified data point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart> chart, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart>)chart, (Arg<Index>)index]);

        /// <summary>Gets the CSS class for selection based on the provided identifier.</summary>
        public MethodResult<string> GetSelectionClass(Arg<string> id) => Method<string>([id]);

        /// <summary>Retrieves the SVG elements associated with a particular series in the chart.</summary>
        public LiveObjects<ElementObject> GetSeriesElements(TypedSource<SeriesModel> series) => ReturnedObjects<ElementObject>([(Arg<SeriesModel>)series]);

        /// <summary>Highlights the specified chart element.</summary>
        public void HighlightChart(TypedSource<ElementObject> target, Arg<string> eventType) => Method([(Arg<ElementObject>)target, eventType]);

        /// <summary>Finds the index associated with a particular element ID.</summary>
        public Index IndexFinder(Arg<string> id) => ReturnedObject<Index>([id]);

        /// <summary>Method to select the point and series.</summary>
        public void InvokeSelection(TypedSource<Chart> chart) => Method([(Arg<Chart>)chart]);

        /// <summary>Checks if the target element is already selected for the specified event type.</summary>
        public MethodResult<bool> IsAlreadySelected(TypedSource<ElementObject> targetElem, Arg<string> eventType) => Method<bool>([(Arg<ElementObject>)targetElem, eventType]);

        /// <summary>Handles selection on legend item click.</summary>
        public void LegendSelection(TypedSource<Chart> chart, Arg<double> series, TypedSource<ElementObject> targetElement, Arg<string> eventType) => Method([(Arg<Chart>)chart, series, (Arg<ElementObject>)targetElement, eventType]);

        /// <summary>Handles the mouse move event.</summary>
        public void MouseMove(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Mirrors EJ2's pathIndex.</summary>
        public Property<int> PathIndex => Property<int>();

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<AccumulationChart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<AccumulationChart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart3D>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<CircularChart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<CircularChart3D>)chart, color, index, patternName, opacity]);

        /// <summary>Performs selection based on the provided index and chart.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart> chart, TypedSource<ElementObject?> element, Arg<bool> pointClick) => Method([(Arg<Index>)index, (Arg<Chart>)chart, (Arg<ElementObject?>)element, pointClick]);

        /// <summary>Performs selection based on the provided index and chart.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart> chart, TypedSource<ElementObject?> element) => Method([(Arg<Index>)index, (Arg<Chart>)chart, (Arg<ElementObject?>)element]);

        /// <summary>Performs selection based on the provided index and chart.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart> chart) => Method([(Arg<Index>)index, (Arg<Chart>)chart]);

        /// <summary>Checks if range color mapping is enabled for the chart.</summary>
        public MethodResult<bool> RangeColorMappingEnabled() => Method<bool>();

        /// <summary>Redraws the selection or highlight on the chart.</summary>
        public void RedrawSelection(TypedSource<Chart> chart, Arg<FusionStockChartSelectionMode> oldMode, Arg<bool> chartRedraw) => Method([(Arg<Chart>)chart, oldMode, chartRedraw]);

        /// <summary>Redraws the selection or highlight on the chart.</summary>
        public void RedrawSelection(TypedSource<Chart> chart, Arg<FusionStockChartSelectionMode> oldMode) => Method([(Arg<Chart>)chart, oldMode]);

        /// <summary>Updates the selection rectangle during resizing.</summary>
        public void ResizingSelectionRect(TypedSource<Chart> chart, TypedSource<ChartLocation> location, Arg<bool> tapped, TypedSource<ElementObject?> target) => Method([(Arg<Chart>)chart, (Arg<ChartLocation>)location, tapped, (Arg<ElementObject?>)target]);

        /// <summary>Updates the selection rectangle during resizing.</summary>
        public void ResizingSelectionRect(TypedSource<Chart> chart, TypedSource<ChartLocation> location, Arg<bool> tapped) => Method([(Arg<Chart>)chart, (Arg<ChartLocation>)location, tapped]);

        /// <summary>Updates the selection rectangle during resizing.</summary>
        public void ResizingSelectionRect(TypedSource<Chart> chart, TypedSource<ChartLocation> location) => Method([(Arg<Chart>)chart, (Arg<ChartLocation>)location]);

        /// <summary>Handles the selection and dragging functionality for the chart.</summary>
        public void SelectionAndDrag(TypedSource<Chart> chart, TypedSource<ElementObject> target, Arg<string> eventType) => Method([(Arg<Chart>)chart, (Arg<ElementObject>)target, eventType]);

        /// <summary>Completes the selection process based on the provided index and selection mode.</summary>
        public void SelectionComplete(TypedSource<Chart> chart, TypedSource<Index> index, Arg<FusionStockChartSelectionMode> selectionMode) => Method([(Arg<Chart>)chart, (Arg<Index>)index, selectionMode]);

        /// <summary>Mirrors EJ2's seriesIndex.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Checks if two Index objects are equal.</summary>
        public MethodResult<bool> ToEquals(TypedSource<Index> first, TypedSource<Index> second, Arg<bool> checkSeriesOnly) => Method<bool>([(Arg<Index>)first, (Arg<Index>)second, checkSeriesOnly]);
    }

    /// <summary>The 'SeriesLabel' module is used to render the series name near the series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesLabel")]
    public sealed class SeriesLabel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ISharedTooltipRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISharedTooltipRenderEventArgs")]
    public sealed class ISharedTooltipRenderEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Provides information about the points.</summary>
        public LiveObjects<IPointInformation> Data => LiveObjects<IPointInformation>(optional: true);

        /// <summary>Defines the header text for the tooltip.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the points associated with the tooltip.</summary>
        public LiveObjects<Points> Point => LiveObjects<Points>();

        /// <summary>Defines the series associated with the tooltip.</summary>
        public LiveObjects<SeriesObject> Series => LiveObjects<SeriesObject>();

        /// <summary>Defines the templates for the tooltip.</summary>
        public Property<IReadOnlyList<string>> Template => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the text collections to be displayed in the tooltip.</summary>
        public Property<IReadOnlyList<string>> Text => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the style of the tooltip text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>The SplineAreaSeries module is used to render the spline area series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SplineAreaSeries")]
    public sealed class SplineAreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's filterEmptyPoints.</summary>
        public LiveObjects<Points> FilterEmptyPoints(TypedSource<SeriesObject> series) => ReturnedObjects<Points>([(Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The SplineRangeAreaSeries module is used to render the spline range area series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SplineRangeAreaSeries")]
    public sealed class SplineRangeAreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's borderDirection.</summary>
        public Property<string> BorderDirection => Property<string>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's filterEmptyPoints.</summary>
        public LiveObjects<Points> FilterEmptyPoints(TypedSource<SeriesObject> series) => ReturnedObjects<Points>([(Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The SplineSeries module is used to render the spline series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SplineSeries")]
    public sealed class SplineSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's filterEmptyPoints.</summary>
        public LiveObjects<Points> FilterEmptyPoints(TypedSource<SeriesObject> series) => ReturnedObjects<Points>([(Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>Interface for a class StackLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StackLabelSettingsModel")]
    public sealed class StackLabelSettingsModel : JsObject
    {
        /// <summary>Specifies the rotation angle for the stack labels.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Configures the border appearance for the stack labels.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>The background color of the stack labels.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Customizes the appearance of the stack label text.</summary>
        public StackLabelsFontModel Font => LiveObject<StackLabelsFontModel>(optional: true);

        /// <summary>Used to format the stack label text.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Configures the margin for the stack label.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the rounded corner radius along the X-axis for the stack label background.</summary>
        public Property<double> Rx => Property<double>(optional: true);

        /// <summary>Specifies the rounded corner radius along the Y-axis for the stack label background.</summary>
        public Property<double> Ry => Property<double>(optional: true);

        /// <summary>Specifies whether the stack labels are visible or not in the chart.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>The StackingAreaSeries module is used to render the stacking area series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StackingAreaSeries")]
    public sealed class StackingAreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The StackingBarSeries module is used to render the stacking bar series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StackingBarSeries")]
    public sealed class StackingBarSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's render.</summary>
        public void Render(TypedSource<SeriesObject> series) => Method([(Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The StackingColumnSeries module is used to render the stacking column series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StackingColumnSeries")]
    public sealed class StackingColumnSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's render.</summary>
        public void Render(TypedSource<SeriesObject> series) => Method([(Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's updateDirection.</summary>
        public void UpdateDirection(TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> point) => Method([(Arg<SeriesObject>)series, point]);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The StackingLineSeries module is used to render the stacking line series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StackingLineSeries")]
    public sealed class StackingLineSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The StackingStepAreaSeries module is used to render the stacking step area series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StackingStepAreaSeries")]
    public sealed class StackingStepAreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The StepAreaSeries module is used to render the step area series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StepAreaSeries")]
    public sealed class StepAreaSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The StepLineSeries module is used to render the step line series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StepLineSeries")]
    public sealed class StepLineSeries : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The StochasticIndicator module is used to render the Stochastic indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StochasticIndicator")]
    public sealed class StochasticIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>The StripLine module is used to render strip lines in charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StripLine")]
    public sealed class StripLine : JsObject
    {
        /// <summary>To destroy the StripLine module.</summary>
        public void Destroy() => Method();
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
        public Property<FusionStockChartTitlePosition> Position => Property<FusionStockChartTitlePosition>(optional: true);

        /// <summary>Specifies the font size for the chart title and subtitle.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>The textAlignment property determines how the text is aligned within the specified area.</summary>
        public Property<FusionStockChartAlignment> TextAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>The textOverflow property determines how the text in the chart title and subtitle behaves when it exceeds the available space.</summary>
        public Property<FusionStockChartTextOverflow> TextOverflow => Property<FusionStockChartTextOverflow>(optional: true);

        /// <summary>Defines the X coordinate for the chart title and subtitle.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Defines the Y coordinate for the chart title and subtitle.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>The TmaIndicator module is used to render the Triangular Moving Average indicator.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TmaIndicator")]
    public sealed class TmaIndicator : JsObject
    {
        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series, Arg<bool> isBorder) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series, isBorder], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's GetStepLineDirection.</summary>
        public MethodResult<string> GetStepLineDirection(TypedSource<ChartLocation> currentPoint, TypedSource<ChartLocation> previousPoint, Arg<FusionStockChartItemAlign> stepLineType, Arg<string> command, TypedSource<SeriesObject> series) => Method<string>([(Arg<ChartLocation>)currentPoint, (Arg<ChartLocation>)previousPoint, stepLineType, command, (Arg<SeriesObject>)series], name: "GetStepLineDirection");

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(Arg<FusionStockChartPathAttributes> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's appendPathElement.</summary>
        public void AppendPathElement(TypedSource<PathOption> options, TypedSource<SeriesObject> series, Arg<string> clipRect) => Method([(Arg<PathOption>)options, (Arg<SeriesObject>)series, clipRect]);

        /// <summary>Mirrors EJ2's chart.</summary>
        public Chart Chart => LiveObject<Chart>();

        /// <summary>Mirrors EJ2's chart.</summary>
        public ReadOnly<Chart> ChartSource => ReadOnly<Chart>(name: "chart");
    }

    /// <summary>What EJ2 passes or holds as ITextRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ITextRenderEventArgs")]
    public sealed class ITextRenderEventArgs : JsObject
    {
        /// <summary>Defines the border of the label.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the fill color of the label.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Defines the font used for the label.</summary>
        public FontModel Font => LiveObject<FontModel>();

        /// <summary>Defines whether the data label position alone can change, not applicable for stack label.</summary>
        public LabelLocation Location => LiveObject<LabelLocation>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the point of the data label only not applicable for stack label.</summary>
        public Points Point => LiveObject<Points>();

        /// <summary>Defines the series of the label.</summary>
        public SeriesModel Series => LiveObject<SeriesModel>();

        /// <summary>Defines the template for the data label only not applicable for stack label.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Defines the text of the label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the width and height of the text.</summary>
        public Size TextSize => LiveObject<Size>();

        /// <summary>Defines the point of the data label only not applicable for stack label.</summary>
        public ReadOnly<Points> PointSource => ReadOnly<Points>(name: "point");

        /// <summary>Defines the series of the label.</summary>
        public ReadOnly<SeriesModel> SeriesSource => ReadOnly<SeriesModel>(name: "series");

        /// <summary>Defines the width and height of the text.</summary>
        public ReadOnly<Size> TextSizeSource => ReadOnly<Size>(name: "textSize");
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>Options for customizing the tooltip borders, including the color and width of the tooltip's border.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the gap (in pixels) between the tooltip and its pointer or target element.</summary>
        public Property<double> Distance => Property<double>(optional: true);

        /// <summary>Duration of the tooltip animation, specified in milliseconds.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>If set to true, enables tooltips for the data points.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>If set to true, the tooltip will animate as it moves from one point to another.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>When set to true, highlights all points in the hovered series while dimming points in other series for better focus and clarity.</summary>
        public Property<bool> EnableHighlight => Property<bool>(optional: true);

        /// <summary>If set to true, enables the marker in the chart tooltip.</summary>
        public Property<bool> EnableMarker => Property<bool>(optional: true);

        /// <summary>Wraps the tooltip's long text based on the available space.</summary>
        public Property<bool> EnableTextWrap => Property<bool>(optional: true);

        /// <summary>Duration of the fade-out animation for hiding the tooltip, in milliseconds.</summary>
        public Property<double> FadeOutDuration => Property<double>(optional: true);

        /// <summary>Specifies the mode for the fade-out animation when hiding the tooltip.</summary>
        public Property<FusionStockChartChart3DFadeOutMode> FadeOutMode => Property<FusionStockChartChart3DFadeOutMode>(optional: true);

        /// <summary>The fill color of the tooltip, specified as a valid CSS color string in hex or rgba format.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>If true, the chart displays a tooltip for the data point nearest the cursor;.</summary>
        public Property<bool> FollowPointer => Property<bool>(optional: true);

        /// <summary>Specifies the format for customizing the content of the tooltip.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Customizes the header text for the tooltip.</summary>
        public Property<string?> Header => Property<string?>(optional: true);

        /// <summary>Specifies the location of the tooltip relative to the chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>The opacity of the tooltip, expressed as a numerical value.</summary>
        public Property<double?> Opacity => Property<double?>(optional: true);

        /// <summary>If set to true, a single tooltip will be displayed for each index.</summary>
        public Property<bool> Shared => Property<bool>(optional: true);

        /// <summary>Specifies whether to display the header line in the tooltip.</summary>
        public Property<bool> ShowHeaderLine => Property<bool>(optional: true);

        /// <summary>Specifies whether the nearest points should be included in the shared tooltip.</summary>
        public Property<bool> ShowNearestPoint => Property<bool>(optional: true);

        /// <summary>Enables or disables the display of tooltips for the nearest data point to the cursor.</summary>
        public Property<bool> ShowNearestTooltip => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable split tooltip support.</summary>
        public Property<bool> Split => Property<bool>(optional: true);

        /// <summary>A custom template used to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>This property defines the font family, size, style, weight, and color for the tooltip text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>The Tooltip module is used to render tooltips for chart series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Tooltip")]
    public sealed class TooltipObject : JsObject
    {
        /// <summary>Mirrors EJ2's commonXvalues.</summary>
        public Property<IReadOnlyList<double>> CommonXvalues => Property<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's createElement.</summary>
        public HTMLDivElement CreateElement() => ReturnedObject<HTMLDivElement>();

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's elementSize.</summary>
        public Size ElementSize => LiveObject<Size>();

        /// <summary>Mirrors EJ2's formattedText.</summary>
        public Property<IReadOnlyList<string>> FormattedText => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's getClosestX.</summary>
        public PointData GetClosestX(TypedSource<Chart> chart, TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> xvalues) => ReturnedObject<PointData>([(Arg<Chart>)chart, (Arg<SeriesObject>)series, xvalues]);

        /// <summary>Mirrors EJ2's getClosestX.</summary>
        public PointData GetClosestX(TypedSource<Chart> chart, TypedSource<SeriesObject> series) => ReturnedObject<PointData>([(Arg<Chart>)chart, (Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's getElement.</summary>
        public HTMLElement GetElement(Arg<string> id) => ReturnedObject<HTMLElement>([id]);

        /// <summary>Mirrors EJ2's header.</summary>
        public Property<string> Header => Property<string>();

        /// <summary>Mirrors EJ2's headerText.</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<AccumulationSeries> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<AccumulationSeries>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<Chart3DSeries> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<Chart3DSeries>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<SeriesObject> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<SeriesObject>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoints.</summary>
        public void HighlightPoints() => Method();

        /// <summary>Mirrors EJ2's insideRegion.</summary>
        public Property<bool> InsideRegion => Property<bool>();

        /// <summary>Mirrors EJ2's inverted.</summary>
        public Property<bool> Inverted => Property<bool>();

        /// <summary>Mirrors EJ2's isRemove.</summary>
        public Property<bool> IsRemove => Property<bool>();

        /// <summary>Mirrors EJ2's isSelected.</summary>
        public MethodResult<bool> IsSelected(TypedSource<Chart> chart) => Method<bool>([(Arg<Chart>)chart]);

        /// <summary>Mirrors EJ2's lierIndex.</summary>
        public Property<int> LierIndex => Property<int>();

        /// <summary>Mirrors EJ2's mouseMoveHandler.</summary>
        public void MouseMoveHandler() => Method();

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<AccPointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<AccPointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<Point3D> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<Point3D>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<PointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<PointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<AccPointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<AccPointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<Point3D> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<Point3D>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<PointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<PointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's removeHighlight.</summary>
        public void RemoveHighlight() => Method();

        /// <summary>Mirrors EJ2's removeText.</summary>
        public void RemoveText() => Method();

        /// <summary>Mirrors EJ2's stopAnimation.</summary>
        public void StopAnimation() => Method();

        /// <summary>Mirrors EJ2's svgTooltip.</summary>
        public SvgBaseTooltip SvgTooltip => LiveObject<SvgBaseTooltip>();

        /// <summary>Mirrors EJ2's text.</summary>
        public Property<IReadOnlyList<string>> Text => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's textElements.</summary>
        public LiveObjects<ElementObject> TextElements => LiveObjects<ElementObject>();

        /// <summary>Mirrors EJ2's textStyle.</summary>
        public FontModel TextStyle => LiveObject<FontModel>();

        /// <summary>Mirrors EJ2's toolTipInterval.</summary>
        public Property<double> ToolTipInterval => Property<double>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's elementSize.</summary>
        public ReadOnly<Size> ElementSizeSource => ReadOnly<Size>(name: "elementSize");
    }

    /// <summary>The Trendlines module is used to render six types of trendlines in the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Trendlines")]
    public sealed class Trendlines : JsObject
    {
    }

    /// <summary>The WaterfallSeries module is used to render the waterfall series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "WaterfallSeries")]
    public sealed class WaterfallSeries : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as IZoomCompleteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IZoomCompleteEventArgs")]
    public sealed class IZoomCompleteEventArgs : JsObject
    {
        /// <summary>Defines the axis that was zoomed.</summary>
        public AxisModel Axis => LiveObject<AxisModel>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the visible range of the axis after the zoom operation.</summary>
        public VisibleRangeModel CurrentVisibleRange => LiveObject<VisibleRangeModel>();

        /// <summary>Defines the zoom factor after the zoom operation.</summary>
        public Property<double> CurrentZoomFactor => Property<double>();

        /// <summary>Defines the zoom position after the zoom operation.</summary>
        public Property<double> CurrentZoomPosition => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the visible range of the axis before the zoom operation.</summary>
        public VisibleRangeModel PreviousVisibleRange => LiveObject<VisibleRangeModel>();

        /// <summary>Defines the zoom factor before the zoom operation.</summary>
        public Property<double> PreviousZoomFactor => Property<double>();

        /// <summary>Defines the zoom position before the zoom operation.</summary>
        public Property<double> PreviousZoomPosition => Property<double>();
    }

    /// <summary>The Zooming module handles zooming functionality for charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Zoom")]
    public sealed class Zoom : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PolarArc.</summary>
    [Mirrors("@syncfusion/ej2-charts", "PolarArc")]
    public sealed class PolarArc : JsObject
    {
        /// <summary>Mirrors EJ2's currentXPosition.</summary>
        public Property<double> CurrentXPosition => Property<double>();

        /// <summary>Mirrors EJ2's endAngle.</summary>
        public Property<double> EndAngle => Property<double>();

        /// <summary>Mirrors EJ2's innerRadius.</summary>
        public Property<double> InnerRadius => Property<double>();

        /// <summary>Mirrors EJ2's radius.</summary>
        public Property<double> Radius => Property<double>();

        /// <summary>Mirrors EJ2's startAngle.</summary>
        public Property<double> StartAngle => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Rect.</summary>
    [Mirrors("@syncfusion/ej2-svg-base", "Rect")]
    public sealed class Rect : JsObject
    {
        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as ChartLocation.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ChartLocation")]
    public sealed class ChartLocation : JsObject
    {
        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Interface for a class DataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DataLabelSettingsModel")]
    public sealed class DataLabelSettingsModel : JsObject
    {
        /// <summary>Specifies the alignment of the data label relative to the data point.</summary>
        public Property<FusionStockChartAlignment> Alignment => Property<FusionStockChartAlignment>(optional: true);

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
        public Property<FusionStockChartDataLabelIntersectAction> LabelIntersectAction => Property<FusionStockChartDataLabelIntersectAction>(optional: true);

        /// <summary>Configures the margin for the data label.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Specifies the data source field that contains the data label value.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Specifies the opacity level for the data label background, which controls its transparency.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the position of the data label relative to the data point.</summary>
        public Property<FusionStockChartLabelPosition> Position => Property<FusionStockChartLabelPosition>(optional: true);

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

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.point.marker.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.point.marker")]
    public sealed class ITooltipRenderEventArgsPointMarker : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.point.series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.point.series")]
    public sealed class ITooltipRenderEventArgsPointSeries : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.accessibility.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.accessibility")]
    public sealed class ITooltipRenderEventArgsSeriesAccessibility : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.animation.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.animation")]
    public sealed class ITooltipRenderEventArgsSeriesAnimation : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.border.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.border")]
    public sealed class ITooltipRenderEventArgsSeriesBorder : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.connector.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.connector")]
    public sealed class ITooltipRenderEventArgsSeriesConnector : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.cornerRadius.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.cornerRadius")]
    public sealed class ITooltipRenderEventArgsSeriesCornerRadius : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.dragSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.dragSettings")]
    public sealed class ITooltipRenderEventArgsSeriesDragSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.emptyPointSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.emptyPointSettings")]
    public sealed class ITooltipRenderEventArgsSeriesEmptyPointSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.errorBar.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.errorBar")]
    public sealed class ITooltipRenderEventArgsSeriesErrorBar : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.labelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.labelSettings")]
    public sealed class ITooltipRenderEventArgsSeriesLabelSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.lastValueLabel.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.lastValueLabel")]
    public sealed class ITooltipRenderEventArgsSeriesLastValueLabel : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.linearGradient.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.linearGradient")]
    public sealed class ITooltipRenderEventArgsSeriesLinearGradient : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.marker.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.marker")]
    public sealed class ITooltipRenderEventArgsSeriesMarker : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.paretoOptions.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.paretoOptions")]
    public sealed class ITooltipRenderEventArgsSeriesParetoOptions : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as StockChart.ITooltipRenderEventArgs.series.radialGradient.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StockChart.ITooltipRenderEventArgs.series.radialGradient")]
    public sealed class ITooltipRenderEventArgsSeriesRadialGradient : JsObject
    {
    }

    /// <summary>Interface for a class MultiLevelCategories.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MultiLevelCategoriesModel")]
    public sealed class MultiLevelCategoriesModel : JsObject
    {
        /// <summary>Specifies the end value for the multi-level labels.</summary>
        public WriteOnly<DateTime> EndDate => WriteOnly<DateTime>(name: "end", optional: true);

        /// <summary>Specifies the end value for the multi-level labels.</summary>
        public WriteOnly<double> EndNumber => WriteOnly<double>(name: "end", optional: true);

        /// <summary>Specifies the end value for the multi-level labels.</summary>
        public WriteOnly<string> End => WriteOnly<string>(optional: true);

        /// <summary>Specifies the maximum width of the text for multi-level labels.</summary>
        public Property<double?> MaximumTextWidth => Property<double?>(optional: true);

        /// <summary>Specifies the starting value for the multi-level labels.</summary>
        public WriteOnly<DateTime> StartDate => WriteOnly<DateTime>(name: "start", optional: true);

        /// <summary>Specifies the starting value for the multi-level labels.</summary>
        public WriteOnly<double> StartNumber => WriteOnly<double>(name: "start", optional: true);

        /// <summary>Specifies the starting value for the multi-level labels.</summary>
        public WriteOnly<string> Start => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text to be displayed for the multi-level labels.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the type of border for labels.</summary>
        public Property<FusionStockChartBorderType> Type => Property<FusionStockChartBorderType>(optional: true);
    }

    /// <summary>Interface for a class ScrollbarSettingsRange.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ScrollbarSettingsRangeModel")]
    public sealed class ScrollbarSettingsRangeModel : JsObject
    {
        /// <summary>Specifies the maximum range of a scrollbar.</summary>
        public WriteOnly<DateTime> MaximumDate => WriteOnly<DateTime>(name: "maximum", optional: true);

        /// <summary>Specifies the maximum range of a scrollbar.</summary>
        public WriteOnly<double> MaximumNumber => WriteOnly<double>(name: "maximum", optional: true);

        /// <summary>Specifies the maximum range of a scrollbar.</summary>
        public WriteOnly<string> Maximum => WriteOnly<string>(optional: true);

        /// <summary>Specifies the minimum range of a scrollbar.</summary>
        public WriteOnly<DateTime> MinimumDate => WriteOnly<DateTime>(name: "minimum", optional: true);

        /// <summary>Specifies the minimum range of a scrollbar.</summary>
        public WriteOnly<double> MinimumNumber => WriteOnly<double>(name: "minimum", optional: true);

        /// <summary>Specifies the minimum range of a scrollbar.</summary>
        public WriteOnly<string> Minimum => WriteOnly<string>(optional: true);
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

    /// <summary>The WheelEvent interface represents events that occur due to the user moving a mouse wheel or similar input device.</summary>
    [Mirrors("lib.dom", "WheelEvent")]
    public sealed class WheelEvent : JsObject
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

    /// <summary>What EJ2 passes or holds as PathOption.</summary>
    [Mirrors("@syncfusion/ej2-svg-base", "PathOption")]
    public sealed class PathOption : JsObject
    {
        /// <summary>Mirrors EJ2's d.</summary>
        public Property<string> D => Property<string>();

        /// <summary>Mirrors EJ2's fill.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Mirrors EJ2's opacity.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Mirrors EJ2's stroke.</summary>
        public Property<string> Stroke => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Size.</summary>
    [Mirrors("@syncfusion/ej2-svg-base", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Mean.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Mean")]
    public sealed class Mean : JsObject
    {
        /// <summary>Mirrors EJ2's horizontalMean.</summary>
        public Property<double> HorizontalMean => Property<double>();

        /// <summary>Mirrors EJ2's horizontalSquareRoot.</summary>
        public Property<double> HorizontalSquareRoot => Property<double>();

        /// <summary>Mirrors EJ2's horizontalStandardMean.</summary>
        public Property<double> HorizontalStandardMean => Property<double>();

        /// <summary>Mirrors EJ2's verticalMean.</summary>
        public Property<double> VerticalMean => Property<double>();

        /// <summary>Mirrors EJ2's verticalSquareRoot.</summary>
        public Property<double> VerticalSquareRoot => Property<double>();

        /// <summary>Mirrors EJ2's verticalStandardMean.</summary>
        public Property<double> VerticalStandardMean => Property<double>();
    }

    /// <summary>Represents the AccumulationChart control.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationChart")]
    public sealed class AccumulationChart : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Options to improve accessibility for accumulation chart elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>();

        /// <summary>The accumulationDataLabelModule is used to manipulate and add data labels in an accumulation chart.</summary>
        public AccumulationDataLabel AccumulationDataLabelModule => LiveObject<AccumulationDataLabel>();

        /// <summary>The accumulationHighlightModule is used to manipulate and add highlights to the accumulation chart.</summary>
        public AccumulationHighlight AccumulationHighlightModule => LiveObject<AccumulationHighlight>();

        /// <summary>The accumulationLegendModule is used to manipulate and add a legend in an accumulation chart.</summary>
        public AccumulationLegend AccumulationLegendModule => LiveObject<AccumulationLegend>();

        /// <summary>The accumulationSelectionModule is used to manipulate and add selection in accumulation chart.</summary>
        public AccumulationSelection AccumulationSelectionModule => LiveObject<AccumulationSelection>();

        /// <summary>The accumulationTooltipModule is used to manipulate and add tooltips to an accumulation chart.</summary>
        public AccumulationTooltip AccumulationTooltipModule => LiveObject<AccumulationTooltip>();

        /// <summary>Triggers after the export is completed.</summary>
        public Event<IAfterExportEventArgs> AfterExport => Event<IAfterExportEventArgs>();

        /// <summary>To enable export feature in blazor chart.</summary>
        public Property<bool> AllowExport => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Triggers after the animation for the series is completed.</summary>
        public Event<IAccAnimationCompleteEventArgs> AnimationComplete => Event<IAccAnimationCompleteEventArgs>();

        /// <summary>The annotationModule is used to manipulate and add annotations in the chart.</summary>
        public AccumulationAnnotation AnnotationModule => LiveObject<AccumulationAnnotation>();

        /// <summary>Triggers before the annotation gets rendered.</summary>
        public Event<IAnnotationRenderEventArgs> AnnotationRender => Event<IAnnotationRenderEventArgs>();

        /// <summary>Annotations are used to highlight specific data points or areas in the chart, providing additional context and information.</summary>
        public LiveObjects<AccumulationAnnotationSettingsModel> Annotations => LiveObjects<AccumulationAnnotationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>The background color of the chart, which accepts values in hex or rgba formats as valid CSS color strings.</summary>
        public Property<string?> Background => Property<string?>();

        /// <summary>The background image of the chart accepts a string value as a URL link or the location of an image.</summary>
        public Property<string?> BackgroundImage => Property<string?>();

        /// <summary>Triggers before the export process begins.</summary>
        public Event<IExportEventArgs> BeforeExport => Event<IExportEventArgs>();

        /// <summary>Triggers before the print process starts.</summary>
        public Event<IPrintEventArgs> BeforePrint => Event<IPrintEventArgs>();

        /// <summary>Triggers before the window resize event occurs.</summary>
        public Event<IAccBeforeResizeEventArgs> BeforeResize => Event<IAccBeforeResizeEventArgs>();

        /// <summary>Options for customizing the appearance of the border in the chart by using the color and width properties in the border.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Method to calculate bounds for accumulation chart.</summary>
        public void CalculateBounds() => Method();

        /// <summary>The center property allows changing the center position of the pie chart using the x and y properties.</summary>
        public PieCenterModel Center => LiveObject<PieCenterModel>();

        /// <summary>Options to customize the label that appears at the center of the accumulation chart.</summary>
        public CenterLabelModel CenterLabel => LiveObject<CenterLabelModel>();

        /// <summary>Triggers when double-clicking the accumulation chart.</summary>
        public Event<IMouseEventArgs> ChartDoubleClick => Event<IMouseEventArgs>();

        /// <summary>Triggers when clicking on the accumulation chart.</summary>
        public Event<IMouseEventArgs> ChartMouseClick => Event<IMouseEventArgs>();

        /// <summary>Triggers on the mouse down event within the accumulation chart.</summary>
        public Event<IMouseEventArgs> ChartMouseDown => Event<IMouseEventArgs>();

        /// <summary>Triggers when the cursor leaves the accumulation chart.</summary>
        public Event<IMouseEventArgs> ChartMouseLeave => Event<IMouseEventArgs>();

        /// <summary>Triggers when hovering over the accumulation chart.</summary>
        public Event<IMouseEventArgs> ChartMouseMove => Event<IMouseEventArgs>();

        /// <summary>Triggers on the mouse up event within the accumulation chart.</summary>
        public Event<IMouseEventArgs> ChartMouseUp => Event<IMouseEventArgs>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Specifies the data source for the accumulation chart.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's duration.</summary>
        public Property<double> Duration => Property<double>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>If set to true, enables animation for the accumulation chart.</summary>
        public Property<bool> EnableAnimation => Property<bool>();

        /// <summary>If set to true, enables the border in pie and accumulation charts when the mouse moves over a data point.</summary>
        public Property<bool> EnableBorderOnMouseMove => Property<bool>();

        /// <summary>When set to true, it enables exporting the accumulation chart to various formats such as JPEG, PNG, SVG, PDF, XLSX, or CSV.</summary>
        public Property<bool> EnableExport => Property<bool>();

        /// <summary>Specifies whether to display or remove the untrusted HTML values in the Accumulation Chart component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>If set to true, labels for the points will be placed smartly to avoid overlapping.</summary>
        public Property<bool> EnableSmartLabels => Property<bool>();

        /// <summary>Export method for the chart.</summary>
        public void Export(Arg<FusionStockChartExportType> type, Arg<string> fileName) => Method([type, fileName]);

        /// <summary>The exportModule is used to export the accumulation chart.</summary>
        public Export ExportModule => LiveObject<Export>();

        /// <summary>Customize the focus border color.</summary>
        public Property<string?> FocusBorderColor => Property<string?>();

        /// <summary>Customize the focus border margin.</summary>
        public Property<double> FocusBorderMargin => Property<double>();

        /// <summary>Customize the focus border width.</summary>
        public Property<double> FocusBorderWidth => Property<double>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>The height of the chart as a string, allowing input in formats such as '100px' or '100%'.</summary>
        public Property<string?> Height => Property<string?>();

        /// <summary>Defines the color used to highlight a data point on mouse hover.</summary>
        public Property<string> HighlightColor => Property<string>();

        /// <summary>Specifies whether points in the accumulation chart should be highlighted.</summary>
        public Property<FusionStockChartAccumulationHighlightMode> HighlightMode => Property<FusionStockChartAccumulationHighlightMode>();

        /// <summary>Specifies the pattern used for highlighting series or data points.</summary>
        public Property<FusionStockChartSelectionPattern> HighlightPattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>When set to true, allows for the selection of multiple data points.</summary>
        public Property<bool> IsMultiSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Triggers after the legend is clicked.</summary>
        public Event<IAccLegendClickEventArgs> LegendClick => Event<IAccLegendClickEventArgs>();

        /// <summary>Triggers before the legend gets rendered.</summary>
        public Event<ILegendRenderEventArgs> LegendRender => Event<ILegendRenderEventArgs>();

        /// <summary>The legend provides descriptive information about the data points displayed in the accumulation chart, helping to understand what each point represents.</summary>
        public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>();

        /// <summary>Triggers before the accumulation chart loads.</summary>
        public Event<IAccLoadedEventArgs> Load => Event<IAccLoadedEventArgs>();

        /// <summary>Triggers after the accumulation chart has been loaded.</summary>
        public Event<IAccLoadedEventArgs> Loaded => Event<IAccLoadedEventArgs>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Options to customize the margins around the accumulation chart, including the left, right, top, and bottom margins.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Specifies the template to be displayed when the chart has no data.</summary>
        public WriteOnly<string> NoDataTemplate => WriteOnly<string>();

        /// <summary>Triggers when a point in the accumulation chart is clicked.</summary>
        public Event<IPointEventArgs> PointClick => Event<IPointEventArgs>();

        /// <summary>Triggers when a point in the accumulation chart is moved.</summary>
        public Event<IPointEventArgs> PointMove => Event<IPointEventArgs>();

        /// <summary>Triggers before each point in the series gets rendered.</summary>
        public Event<IAccPointRenderEventArgs> PointRender => Event<IAccPointRenderEventArgs>();

        /// <summary>Handles the print method for accumulation chart control.</summary>
        public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

        /// <summary>Handles the print method for accumulation chart control.</summary>
        public void Print(Arg<string> id) => Method([id]);

        /// <summary>Handles the print method for accumulation chart control.</summary>
        public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

        /// <summary>Handles the print method for accumulation chart control.</summary>
        public void Print() => Method();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Triggers after the window resize event completes.</summary>
        public Event<IAccResizeEventArgs> Resized => Event<IAccResizeEventArgs>();

        /// <summary>Specifies the point indexes to be selected when the accumulation chart is initially loaded.</summary>
        public LiveObjects<IndexesModel> SelectedDataIndexes => LiveObjects<IndexesModel>();

        /// <summary>Triggers after the selection is completed.</summary>
        public Event<IAccSelectionCompleteEventArgs> SelectionComplete => Event<IAccSelectionCompleteEventArgs>();

        /// <summary>Specifies whether points in the accumulation chart can be selected.</summary>
        public Property<FusionStockChartAccumulationHighlightMode> SelectionMode => Property<FusionStockChartAccumulationHighlightMode>();

        /// <summary>Specifies the selection pattern for series or data points.</summary>
        public Property<FusionStockChartSelectionPattern> SelectionPattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>The configuration for series in the accumulation chart.</summary>
        public LiveObjects<AccumulationSeriesModel> Series => LiveObjects<AccumulationSeriesModel>();

        /// <summary>Triggers before the series gets rendered.</summary>
        public Event<IAccSeriesRenderEventArgs> SeriesRender => Event<IAccSeriesRenderEventArgs>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Method to set the annotation content dynamically for accumulation.</summary>
        public void SetAnnotationValue(Arg<int> annotationIndex, Arg<string> content) => Method([annotationIndex, content]);

        /// <summary>The subtitle is positioned below the main title and provides further details about the data represented in the accumulation chart.</summary>
        public Property<string?> SubTitle => Property<string?>();

        /// <summary>Options for customizing the appearance of the subtitle, which displays information about the plotted data below the main title.</summary>
        public TitleStyleSettingsModel SubTitleStyle => LiveObject<TitleStyleSettingsModel>();

        /// <summary>Triggers before the data label for the series gets rendered.</summary>
        public Event<IAccTextRenderEventArgs> TextRender => Event<IAccTextRenderEventArgs>();

        /// <summary>The theme applied to the accumulation chart for visual styling.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>();

        /// <summary>The title is displayed at the top of the chart to provide information about the plotted data.</summary>
        public Property<string?> Title => Property<string?>();

        /// <summary>Options for customizing the appearance of the title, which displays information about the plotted data.</summary>
        public TitleStyleSettingsModel TitleStyle => LiveObject<TitleStyleSettingsModel>();

        /// <summary>Mirrors EJ2's titleTooltip.</summary>
        public void TitleTooltip(TypedSource<EventObject> @event, Arg<double> x, Arg<double> y, Arg<bool> isTouch) => Method([(Arg<EventObject>)@event, x, y, isTouch]);

        /// <summary>Mirrors EJ2's titleTooltip.</summary>
        public void TitleTooltip(TypedSource<EventObject> @event, Arg<double> x, Arg<double> y) => Method([(Arg<EventObject>)@event, x, y]);

        /// <summary>Tooltips display information about the data points when the mouse hovers over a point.</summary>
        public TooltipSettingsModel Tooltip => LiveObject<TooltipSettingsModel>();

        /// <summary>Triggers before the tooltip for the series gets rendered.</summary>
        public Event<ITooltipRenderEventArgs> TooltipRender => Event<ITooltipRenderEventArgs>();

        /// <summary>When set to true, a grouping separator will be used for numbers to separate groups of thousands in the accumulation chart.</summary>
        public Property<bool> UseGroupingSeparator => Property<bool>();

        /// <summary>The width of the chart as a string, allowing input in formats such as '100px' or '100%'.</summary>
        public Property<string?> Width => Property<string?>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as Index.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Index")]
    public sealed class Index : JsObject
    {
        /// <summary>Mirrors EJ2's point.</summary>
        public Property<double> Point => Property<double>();

        /// <summary>Mirrors EJ2's series.</summary>
        public Property<double> Series => Property<double>();
    }

    /// <summary>The Chart3D class represents a 3D chart component that extends the Component class and implements the INotifyPropertyChanged interface.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3D")]
    public sealed class Chart3D : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Adds new series to the chart.</summary>
        public void AddSeries<TRow>(Arg<IReadOnlyList<FusionStockChartChart3DSeriesModel<TRow>>> seriesCollection) => Method([seriesCollection]);

        /// <summary>Triggers after the export completed.</summary>
        public Event<IAfterExportEventArgs> AfterExport => Event<IAfterExportEventArgs>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Mirrors EJ2's animated.</summary>
        public Property<bool> Animated => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Secondary axis collection for the chart.</summary>
        public LiveObjects<Chart3DAxisModel> Axes => LiveObjects<Chart3DAxisModel>();

        /// <summary>Triggers before each axis label is rendered.</summary>
        public Event<Chart3DAxisLabelRenderEventArgs> AxisLabelRender => Event<Chart3DAxisLabelRenderEventArgs>();

        /// <summary>The background color of the chart that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Background => Property<string?>();

        /// <summary>The background image of the chart that accepts value in string as url link or location of an image.</summary>
        public Property<string?> BackgroundImage => Property<string?>();

        /// <summary>Triggers before the export gets started.</summary>
        public Event<Chart3DExportEventArgs> BeforeExport => Event<Chart3DExportEventArgs>();

        /// <summary>Triggers before the prints gets started.</summary>
        public Event<Chart3DPrintEventArgs> BeforePrint => Event<Chart3DPrintEventArgs>();

        /// <summary>Triggers before resizing of chart.</summary>
        public Event<Chart3DBeforeResizeEventArgs> BeforeResize => Event<Chart3DBeforeResizeEventArgs>();

        /// <summary>Options for customizing the color and width of the chart border.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Triggered when the user clicks on a 3D chart.</summary>
        public Event<Chart3DMouseEventArgs> Chart3DMouseClick => Event<Chart3DMouseEventArgs>();

        /// <summary>Triggered when the mouse is pressed down on a 3D chart.</summary>
        public Event<Chart3DMouseEventArgs> Chart3DMouseDown => Event<Chart3DMouseEventArgs>();

        /// <summary>Triggered when the cursor leaves a 3D chart.</summary>
        public Event<Chart3DMouseEventArgs> Chart3DMouseLeave => Event<Chart3DMouseEventArgs>();

        /// <summary>Triggered when the user hovers over a 3D chart.</summary>
        public Event<Chart3DMouseEventArgs> Chart3DMouseMove => Event<Chart3DMouseEventArgs>();

        /// <summary>Triggered when the mouse button is released on a 3D chart.</summary>
        public Event<Chart3DMouseEventArgs> Chart3DMouseUp => Event<Chart3DMouseEventArgs>();

        /// <summary>Options to split chart into multiple plotting areas vertically.</summary>
        public LiveObjects<Chart3DColumnModel> Columns => LiveObjects<Chart3DColumnModel>();

        /// <summary>Method to create SVG element.</summary>
        public void CreateChartSvg() => Method();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>The dataLabel3DModule is used to manipulate and add data label to the series.</summary>
        public DataLabel3D DataLabel3DModule => LiveObject<DataLabel3D>();

        /// <summary>Specifies the DataSource for the chart.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Depth of the 3D Chart from front view of the series to the background wall.</summary>
        public Property<double> Depth => Property<double>();

        /// <summary>Description for chart.</summary>
        public Property<string?> Description => Property<string?>();

        /// <summary>To destroy the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's duration.</summary>
        public Property<double> Duration => Property<double>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Enables or disables the export feature in the 3D chart.</summary>
        public Property<bool> EnableExport => Property<bool>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>If set true, enables the rotation in the 3D chart.</summary>
        public Property<bool> EnableRotation => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>To enable the side by side placing the points for column type series.</summary>
        public Property<bool> EnableSideBySidePlacement => Property<bool>();

        /// <summary>Export method for the chart.</summary>
        public void Export(Arg<FusionStockChartExportType> type, Arg<string> fileName) => Method([type, fileName]);

        /// <summary>The Export Module is used to export chart.</summary>
        public Export3D Export3DModule => LiveObject<Export3D>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>The height of the chart as a string accepts input both as '100px' or '100%'.</summary>
        public Property<string?> Height => Property<string?>();

        /// <summary>The highlight3DModule is used to manipulate and add highlight to the chart.</summary>
        public Highlight3D Highlight3DModule => LiveObject<Highlight3D>();

        /// <summary>Mirrors EJ2's highlightAnimation.</summary>
        public void HighlightAnimation(TypedSource<HTMLElement> element, Arg<int> index, Arg<double> duration, Arg<double> startOpacity) => Method([(Arg<HTMLElement>)element, index, duration, startOpacity]);

        /// <summary>Defines the color for the highlighted data point.</summary>
        public Property<string> HighlightColor => Property<string>();

        /// <summary>Specifies whether a series or data point should be highlighted.</summary>
        public Property<FusionStockChartChart3DSelectionMode> HighlightMode => Property<FusionStockChartChart3DSelectionMode>();

        /// <summary>Specifies whether series or data point has to be selected.</summary>
        public Property<FusionStockChartSelectionPattern> HighlightPattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>If set true, enables the multi selection in chart.</summary>
        public Property<bool> IsMultiSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>It specifies whether the chart should be render in transposed manner or not.</summary>
        public Property<bool> IsTransposed => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Triggered when the user clicks on the legend.</summary>
        public Event<Chart3DLegendClickEventArgs> LegendClick => Event<Chart3DLegendClickEventArgs>();

        /// <summary>Triggered when the legend is ready to render on the screen.</summary>
        public Event<Chart3DLegendRenderEventArgs> LegendRender => Event<Chart3DLegendRenderEventArgs>();

        /// <summary>The chart legend configuration options.</summary>
        public Chart3DLegendSettingsModel LegendSettings => LiveObject<Chart3DLegendSettingsModel>();

        /// <summary>Triggered before the chart is loaded.</summary>
        public Event<Chart3DLoadedEventArgs> Load => Event<Chart3DLoadedEventArgs>();

        /// <summary>Triggered after the chart is loaded.</summary>
        public Event<Chart3DLoadedEventArgs> Loaded => Event<Chart3DLoadedEventArgs>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Options to customize left, right, top and bottom margins of the chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Palette for the chart series.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>();

        /// <summary>Defines the perspective angle for the 3D chart.</summary>
        public Property<double> PerspectiveAngle => Property<double>();

        /// <summary>Triggered when the user clicks on data points.</summary>
        public Event<Chart3DPointEventArgs> PointClick => Event<Chart3DPointEventArgs>();

        /// <summary>Triggered when the user hovers over data points.</summary>
        public Event<Chart3DPointEventArgs> PointMove => Event<Chart3DPointEventArgs>();

        /// <summary>Triggered when the data point is ready to render on the screen.</summary>
        public Event<Chart3DPointRenderEventArgs> PointRender => Event<Chart3DPointRenderEventArgs>();

        /// <summary>Options to configure the horizontal axis.</summary>
        public Chart3DAxisModel PrimaryXAxis => LiveObject<Chart3DAxisModel>();

        /// <summary>Options to configure the vertical axis.</summary>
        public Chart3DAxisModel PrimaryYAxis => LiveObject<Chart3DAxisModel>();

        /// <summary>Prints the chart in the page.</summary>
        public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

        /// <summary>Prints the chart in the page.</summary>
        public void Print(Arg<string> id) => Method([id]);

        /// <summary>Prints the chart in the page.</summary>
        public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

        /// <summary>Prints the chart in the page.</summary>
        public void Print() => Method();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Removes a series from the chart.</summary>
        public void RemoveSeries(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's requireInvertedAxis.</summary>
        public Property<bool> RequireInvertedAxis => Property<bool>();

        /// <summary>Triggers after resizing of chart.</summary>
        public Event<Chart3DResizeEventArgs> Resized => Event<Chart3DResizeEventArgs>();

        /// <summary>Defines the rotating angle for the 3D chart.</summary>
        public Property<double> Rotation => Property<double>();

        /// <summary>Options to split Chart into multiple plotting areas horizontally.</summary>
        public LiveObjects<Chart3DRowModel> Rows => LiveObjects<Chart3DRowModel>();

        /// <summary>Specifies the point indexes to be selected while loading a chart.</summary>
        public LiveObjects<IndexesModel> SelectedDataIndexes => LiveObjects<IndexesModel>();

        /// <summary>The selection3DModule is used to manipulate and add selection to the chart.</summary>
        public Selection3D Selection3DModule => LiveObject<Selection3D>();

        /// <summary>Triggers after the selection is completed.</summary>
        public Event<Chart3DSelectionCompleteEventArgs> SelectionComplete => Event<Chart3DSelectionCompleteEventArgs>();

        /// <summary>Specifies whether a series or data point should be highlighted.</summary>
        public Property<FusionStockChartChart3DSelectionMode> SelectionMode => Property<FusionStockChartChart3DSelectionMode>();

        /// <summary>Specifies whether series or data point has to be selected.</summary>
        public Property<FusionStockChartSelectionPattern> SelectionPattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>The configuration for series in the chart.</summary>
        public LiveObjects<Chart3DSeriesModel> Series => LiveObjects<Chart3DSeriesModel>();

        /// <summary>Triggered when the series is ready to render on the screen.</summary>
        public Event<Chart3DSeriesRenderEventArgs> SeriesRender => Event<Chart3DSeriesRenderEventArgs>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Mirrors EJ2's stopElementAnimation.</summary>
        public void StopElementAnimation(TypedSource<HTMLElement> element, Arg<int> index) => Method([(Arg<HTMLElement>)element, index]);

        /// <summary>SubTitle of the chart.</summary>
        public Property<string> SubTitle => Property<string>();

        /// <summary>Options for customizing the Subtitle of the Chart.</summary>
        public TitleSettingsModelObject SubTitleStyle => LiveObject<TitleSettingsModelObject>();

        /// <summary>Triggered when the data label is ready to render on the screen.</summary>
        public Event<Chart3DTextRenderEventArgs> TextRender => Event<Chart3DTextRenderEventArgs>();

        /// <summary>Specifies the theme for the chart.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>();

        /// <summary>Defines the slope angle for the 3D chart.</summary>
        public Property<double> Tilt => Property<double>();

        /// <summary>Title of the chart.</summary>
        public Property<string> Title => Property<string>();

        /// <summary>Options for customizing the title of the Chart.</summary>
        public TitleSettingsModelObject TitleStyle => LiveObject<TitleSettingsModelObject>();

        /// <summary>The chart tooltip configuration options.</summary>
        public Chart3DTooltipSettingsModel Tooltip => LiveObject<Chart3DTooltipSettingsModel>();

        /// <summary>The tooltip3DModule is used to manipulate and add tooltip to the series.</summary>
        public Tooltip3D Tooltip3DModule => LiveObject<Tooltip3D>();

        /// <summary>Triggered when the tooltip is ready to render on the screen.</summary>
        public Event<Chart3DTooltipRenderEventArgs> TooltipRender => Event<Chart3DTooltipRenderEventArgs>();

        /// <summary>Specifies whether a grouping separator should be used for a number.</summary>
        public Property<bool> UseGroupingSeparator => Property<bool>();

        /// <summary>Represents the color of the 3D wall.</summary>
        public Property<string?> WallColor => Property<string?>();

        /// <summary>Defines the width of the 3D chart wall.</summary>
        public Property<double> WallSize => Property<double>();

        /// <summary>The width of the chart as a string accepts input as both like '100px' or '100%'.</summary>
        public Property<string?> Width => Property<string?>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Represents the circular 3D chart control.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3D")]
    public sealed class CircularChart3D : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Triggers after the export is completed.</summary>
        public Event<CircularChart3DAfterExportEventArgs> AfterExport => Event<CircularChart3DAfterExportEventArgs>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>The background color of the circular 3D chart, which accepts a value in hex, rgba as a valid CSS color string.</summary>
        public Property<string?> Background => Property<string?>();

        /// <summary>The background image of the chart, specified as a URL link or the location of an image.</summary>
        public Property<string?> BackgroundImage => Property<string?>();

        /// <summary>Triggers before the export starts.</summary>
        public Event<CircularChart3DExportEventArgs> BeforeExport => Event<CircularChart3DExportEventArgs>();

        /// <summary>Triggers before printing starts.</summary>
        public Event<CircularChart3DPrintEventArgs> BeforePrint => Event<CircularChart3DPrintEventArgs>();

        /// <summary>Triggered before resizing the chart.</summary>
        public Event<CircularChart3DBeforeResizeEventArgs> BeforeResize => Event<CircularChart3DBeforeResizeEventArgs>();

        /// <summary>Options for customizing the color and width of the circular 3D chart border.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Triggered when the user clicks on a circular 3D chart.</summary>
        public Event<CircularChart3DMouseEventArgs> CircularChart3DMouseClick => Event<CircularChart3DMouseEventArgs>();

        /// <summary>Triggered when the mouse is pressed down on a circular 3D chart.</summary>
        public Event<CircularChart3DMouseEventArgs> CircularChart3DMouseDown => Event<CircularChart3DMouseEventArgs>();

        /// <summary>Triggered when the cursor leaves a circular 3D chart.</summary>
        public Event<CircularChart3DMouseEventArgs> CircularChart3DMouseLeave => Event<CircularChart3DMouseEventArgs>();

        /// <summary>Triggered when the user hovers over a circular 3D chart.</summary>
        public Event<CircularChart3DMouseEventArgs> CircularChart3DMouseMove => Event<CircularChart3DMouseEventArgs>();

        /// <summary>Triggered when the mouse button is released on a circular 3D chart.</summary>
        public Event<CircularChart3DMouseEventArgs> CircularChart3DMouseUp => Event<CircularChart3DMouseEventArgs>();

        /// <summary>The circularChartDataLabel3DModule is used to manipulate and add data labels in the circular 3D chart.</summary>
        public CircularChartDataLabel3D CircularChartDataLabel3DModule => LiveObject<CircularChartDataLabel3D>();

        /// <summary>The circularChartExport3DModule Module is used to facilitate the export of the circular 3D chart.</summary>
        public CircularChartExport3D CircularChartExport3DModule => LiveObject<CircularChartExport3D>();

        /// <summary>The circularHighlight3DModule is used to manipulate and add highlights to the circular 3D chart.</summary>
        public CircularChartHighlight3D CircularChartHighlight3DModule => LiveObject<CircularChartHighlight3D>();

        /// <summary>The circularChartLegend3DModule is used to manipulate and add legend in the circular 3D chart.</summary>
        public CircularChartLegend3D CircularChartLegend3DModule => LiveObject<CircularChartLegend3D>();

        /// <summary>The circularChartSelection3DModule is used to manipulate and add selection in the circular 3D chart.</summary>
        public CircularChartSelection3D CircularChartSelection3DModule => LiveObject<CircularChartSelection3D>();

        /// <summary>The circularChartTooltip3DModule is used to manipulate and add tooltips in the circular 3D chart.</summary>
        public CircularChartTooltip3D CircularChartTooltip3DModule => LiveObject<CircularChartTooltip3D>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Specifies the dataSource for the circular 3D chart.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Specifies the depth of the circular 3D chart.</summary>
        public Property<double> Depth => Property<double>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>If set true, enables the animation for circular 3D chart.</summary>
        public Property<bool> EnableAnimation => Property<bool>();

        /// <summary>Enables or disables the export feature in the circular 3D chart.</summary>
        public Property<bool> EnableExport => Property<bool>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enables or disables rotation in the circular 3D chart.</summary>
        public Property<bool> EnableRotation => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Export method for the circular 3D chart.</summary>
        public void Export(Arg<FusionStockChartExportType> type, Arg<string> fileName) => Method([type, fileName]);

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>The height of the chart as a string, accepting input as both '100px' or '100%'.</summary>
        public Property<string?> Height => Property<string?>();

        /// <summary>Defines the color for the highlighted data point.</summary>
        public Property<string> HighlightColor => Property<string>();

        /// <summary>Specifies whether a point has to be highlighted or not.</summary>
        public Property<FusionStockChartAccumulationHighlightMode> HighlightMode => Property<FusionStockChartAccumulationHighlightMode>();

        /// <summary>Specifies the highlight pattern for series or data points in the circular 3D chart.</summary>
        public Property<FusionStockChartSelectionPattern> HighlightPattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Enables or disables multi-selection in the circular 3D chart.</summary>
        public Property<bool> IsMultiSelect => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Triggers after a legend is clicked.</summary>
        public Event<CircularChart3DLegendClickEventArgs> LegendClick => Event<CircularChart3DLegendClickEventArgs>();

        /// <summary>Triggers before the legend is rendered.</summary>
        public Event<CircularChart3DLegendRenderEventArgs> LegendRender => Event<CircularChart3DLegendRenderEventArgs>();

        /// <summary>Options for customizing the legend of the circular 3D chart.</summary>
        public CircularChart3DLegendSettingsModel LegendSettings => LiveObject<CircularChart3DLegendSettingsModel>();

        /// <summary>Triggered before the circular 3D is loaded.</summary>
        public Event<CircularChart3DLoadedEventArgs> Load => Event<CircularChart3DLoadedEventArgs>();

        /// <summary>Triggers after the circular 3D chart is loaded.</summary>
        public Event<CircularChart3DLoadedEventArgs> Loaded => Event<CircularChart3DLoadedEventArgs>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Options to customize the left, right, top, and bottom margins of the circular 3D chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Export the chart on the page to a PDF document.</summary>
        public void PdfExport(Arg<string> fileName, Arg<FusionStockChartPdfPageOrientation> orientation) => Method([fileName, orientation]);

        /// <summary>Export the chart on the page to a PDF document.</summary>
        public void PdfExport(Arg<string> fileName) => Method([fileName]);

        /// <summary>Triggered when the user clicks on data points.</summary>
        public Event<CircularChart3DPointEventArgs> PointClick => Event<CircularChart3DPointEventArgs>();

        /// <summary>Triggered when the user hovers over data points.</summary>
        public Event<CircularChart3DPointEventArgs> PointMove => Event<CircularChart3DPointEventArgs>();

        /// <summary>Triggers before each point for a series is rendered.</summary>
        public Event<CircularChart3DPointRenderEventArgs> PointRender => Event<CircularChart3DPointRenderEventArgs>();

        /// <summary>Handles the print method for the circular 3D chart control.</summary>
        public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

        /// <summary>Handles the print method for the circular 3D chart control.</summary>
        public void Print(Arg<string> id) => Method([id]);

        /// <summary>Handles the print method for the circular 3D chart control.</summary>
        public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

        /// <summary>Handles the print method for the circular 3D chart control.</summary>
        public void Print() => Method();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Triggered after the chart is resized.</summary>
        public Event<CircularChart3DResizeEventArgs> Resized => Event<CircularChart3DResizeEventArgs>();

        /// <summary>Defines the rotation angle for the circular 3D chart.</summary>
        public Property<double> Rotation => Property<double>();

        /// <summary>Specifies the point indexes to be selected while loading a circular 3D chart.</summary>
        public LiveObjects<IndexesModel> SelectedDataIndexes => LiveObjects<IndexesModel>();

        /// <summary>Triggers after the selection is completed.</summary>
        public Event<CircularChart3DSelectionCompleteEventArgs> SelectionComplete => Event<CircularChart3DSelectionCompleteEventArgs>();

        /// <summary>Specifies whether a point has to be selected or not.</summary>
        public Property<FusionStockChartAccumulationHighlightMode> SelectionMode => Property<FusionStockChartAccumulationHighlightMode>();

        /// <summary>Specifies the selection pattern for series or data points in the circular 3D chart.</summary>
        public Property<FusionStockChartSelectionPattern> SelectionPattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>The configuration for series in circular 3D chart.</summary>
        public LiveObjects<CircularChart3DSeriesModel> Series => LiveObjects<CircularChart3DSeriesModel>();

        /// <summary>Triggers before a series is rendered.</summary>
        public Event<CircularChart3DSeriesRenderEventArgs> SeriesRender => Event<CircularChart3DSeriesRenderEventArgs>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Represents the subtitle for the circular 3D chart.</summary>
        public Property<string?> SubTitle => Property<string?>();

        /// <summary>Options for customizing the subtitle of the circular 3D Chart.</summary>
        public FontModel SubTitleStyle => LiveObject<FontModel>();

        /// <summary>Triggers before the data label for a series is rendered.</summary>
        public Event<CircularChart3DTextRenderEventArgs> TextRender => Event<CircularChart3DTextRenderEventArgs>();

        /// <summary>Specifies the theme for the circular 3D chart.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>();

        /// <summary>Defines the slope angle for the circular 3D chart.</summary>
        public Property<double> Tilt => Property<double>();

        /// <summary>Represents the title for the circular 3D chart.</summary>
        public Property<string?> Title => Property<string?>();

        /// <summary>Options for customizing the title of the circular 3D chart.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>();

        /// <summary>Options for customizing the tooltip of the circular 3D chart.</summary>
        public CircularChart3DTooltipSettingsModel Tooltip => LiveObject<CircularChart3DTooltipSettingsModel>();

        /// <summary>Triggered when the tooltip is ready to render on the screen.</summary>
        public Event<CircularChart3DTooltipRenderEventArgs> TooltipRender => Event<CircularChart3DTooltipRenderEventArgs>();

        /// <summary>Mirrors EJ2's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();

        /// <summary>Specifies whether a grouping separator should be used for numbers.</summary>
        public Property<bool> UseGroupingSeparator => Property<bool>();

        /// <summary>The width of the chart as a string, accepting input as both '100px' or '100%' If specified as '100%', the chart renders to the full width of its parent element.</summary>
        public Property<string?> Width => Property<string?>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for a class StackLabelsFont.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StackLabelsFontModel")]
    public sealed class StackLabelsFontModel : JsObject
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
        public Property<FusionStockChartAlignment> TextAlignment => Property<FusionStockChartAlignment>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as StackValues.</summary>
    [Mirrors("@syncfusion/ej2-charts", "StackValues")]
    public sealed class StackValues : JsObject
    {
        /// <summary>Mirrors EJ2's endValues.</summary>
        public Property<IReadOnlyList<double>> EndValues => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Mirrors EJ2's startValues.</summary>
        public Property<IReadOnlyList<double>> StartValues => Property<IReadOnlyList<double>>(optional: true);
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

    /// <summary>What EJ2 passes or holds as LabelLocation.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LabelLocation")]
    public sealed class LabelLocation : JsObject
    {
        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>The HTMLDivElement interface provides special properties (beyond the regular HTMLElement interface it also has available to it by inheritance) for manipulating elements.</summary>
    [Mirrors("lib.dom", "HTMLDivElement")]
    public sealed class HTMLDivElement : JsObject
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

    /// <summary>The AccPoints class is used to define and manage the data points within a series of accumulation charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccPoints")]
    public sealed class AccPoints : JsObject
    {
        /// <summary>Accumulation point color.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Accumulation point index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Accumulation chart point-level linear gradient.</summary>
        public LinearGradient LinearGradient => LiveObject<LinearGradient>(optional: true);

        /// <summary>Accumulation point original text.</summary>
        public Property<string> OriginalText => Property<string>();

        /// <summary>Accumulation point percentage value.</summary>
        public Property<double> Percentage => Property<double>();

        /// <summary>Accumulation chart point-level radial gradient.</summary>
        public RadialGradient RadialGradient => LiveObject<RadialGradient>(optional: true);

        /// <summary>Mirrors EJ2's regions.</summary>
        public LiveObjects<Rect> Regions => LiveObjects<Rect>();

        /// <summary>Accumulation point slice radius.</summary>
        public Property<string> SliceRadius => Property<string>();

        /// <summary>Accumulation point symbol location.</summary>
        public ChartLocation SymbolLocation => LiveObject<ChartLocation>();

        /// <summary>Accumulation point text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Accumulation point tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Accumulation point visibility.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Accumulation point y value.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Accumulation point symbol location.</summary>
        public ReadOnly<ChartLocation> SymbolLocationSource => ReadOnly<ChartLocation>(name: "symbolLocation");
    }

    /// <summary>Points model for the series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DPoint")]
    public sealed class Chart3DPoint : JsObject
    {
        /// <summary>Point bottom value.</summary>
        public Property<double> Bottom => Property<double>();

        /// <summary>Point color.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Point color mapping.</summary>
        public Property<double> ColorValue => Property<double>();

        /// <summary>Point end depth value.</summary>
        public Property<double> EndDepth => Property<double>();

        /// <summary>Point index value.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Point interior value.</summary>
        public Property<string> Interior => Property<string>();

        /// <summary>Point empty checking.</summary>
        public Property<bool> IsEmpty => Property<bool>();

        /// <summary>To know the point is selected.</summary>
        public Property<bool> IsSelect => Property<bool>();

        /// <summary>Point left value.</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Point percentage value.</summary>
        public Property<double> Percentage => Property<double>();

        /// <summary>Point plan values.</summary>
        public Chart3DRangeValues Plans => LiveObject<Chart3DRangeValues>();

        /// <summary>Point right value.</summary>
        public Property<double> Right => Property<double>();

        /// <summary>Point start depth value.</summary>
        public Property<double> StartDepth => Property<double>();

        /// <summary>Point symbol location.</summary>
        public Chart3DLocation SymbolLocations => LiveObject<Chart3DLocation>();

        /// <summary>Point text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Point tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Point top value.</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Point visibility.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Point x range values.</summary>
        public Chart3DRangeValues XRange => LiveObject<Chart3DRangeValues>();

        /// <summary>Point x value.</summary>
        public Property<double> XValue => Property<double>();

        /// <summary>Point y range values.</summary>
        public Chart3DRangeValues YRange => LiveObject<Chart3DRangeValues>();

        /// <summary>Point y value.</summary>
        public Property<double> YValue => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PointData.</summary>
    [Mirrors("@syncfusion/ej2-charts", "PointData")]
    public sealed class PointData : JsObject
    {
        /// <summary>Mirrors EJ2's lierIndex.</summary>
        public Property<int> LierIndex => Property<int>();

        /// <summary>Mirrors EJ2's point.</summary>
        public Points Point => LiveObject<Points>();

        /// <summary>Mirrors EJ2's series.</summary>
        public SeriesObject Series => LiveObject<SeriesObject>();

        /// <summary>Mirrors EJ2's point.</summary>
        public ReadOnly<Points> PointSource => ReadOnly<Points>(name: "point");

        /// <summary>Mirrors EJ2's series.</summary>
        public ReadOnly<SeriesObject> SeriesSource => ReadOnly<SeriesObject>(name: "series");
    }

    /// <summary>Configures the series in the accumulation chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationSeries")]
    public sealed class AccumulationSeries : JsObject
    {
        /// <summary>Options to improve accessibility for series elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>();

        /// <summary>Options for customizing the animation of the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>();

        /// <summary>When set to true, a different pattern is applied to each slice of the pie.</summary>
        public Property<bool> ApplyPattern => Property<bool>();

        /// <summary>Options for customizing the border of the series.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Option for customizing the border radius.</summary>
        public Property<double> BorderRadius => Property<double>();

        /// <summary>Defines the pattern of dashes and gaps for the series border.</summary>
        public Property<string> DashArray => Property<string>();

        /// <summary>The data label property can be used to show the data label and customize its position and styling.</summary>
        public AccumulationDataLabelSettingsModel DataLabel => LiveObject<AccumulationDataLabelSettingsModel>();

        /// <summary>Specifies the data source for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Customization options for the appearance of empty points in the series, where null or undefined values are considered as empty points.</summary>
        public EmptyPointSettingsModel EmptyPointSettings => LiveObject<EmptyPointSettingsModel>();

        /// <summary>Controls whether the tooltip for the accumulation chart series is enabled or disabled.</summary>
        public Property<bool> EnableTooltip => Property<bool>();

        /// <summary>Specifies the ending angle for the series, in degrees.</summary>
        public Property<double?> EndAngle => Property<double?>();

        /// <summary>If set to true, series points will explode on mouse click or touch.</summary>
        public Property<bool> Explode => Property<bool>();

        /// <summary>If set to true, all the points in the series will explode on load.</summary>
        public Property<bool> ExplodeAll => Property<bool>();

        /// <summary>Index of the point in the series to be exploded on initial load.</summary>
        public Property<int?> ExplodeIndex => Property<int?>();

        /// <summary>Specifies the distance of the point from the center, which can be defined in both pixels and percentage.</summary>
        public Property<string> ExplodeOffset => Property<string>();

        /// <summary>Defines the rendering mode for the funnel chart.</summary>
        public Property<FusionStockChartFunnelModes> FunnelMode => Property<FusionStockChartFunnelModes>();

        /// <summary>Defines the distance between the segments of a funnel or pyramid series.</summary>
        public Property<double> GapRatio => Property<double>();

        /// <summary>Mirrors EJ2's generateClubPoint.</summary>
        public AccPoints GenerateClubPoint() => ReturnedObject<AccPoints>();

        /// <summary>In the accumulation series, y-values less than groupMode are combined into a single slice named 'others'.</summary>
        public Property<FusionStockChartGroupModes> GroupMode => Property<FusionStockChartGroupModes>();

        /// <summary>The y-values of the accumulation series that are less than groupTo are combined into a single slice named 'others'.</summary>
        public Property<string?> GroupTo => Property<string?>();

        /// <summary>Defines the height of the funnel or pyramid series relative to the chart area.</summary>
        public Property<string> Height => Property<string>();

        /// <summary>When the innerRadius value is greater than 0%, a donut shape will appear in the pie series.</summary>
        public Property<string> InnerRadius => Property<string>();

        /// <summary>The URL for the image to be displayed as a legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>();

        /// <summary>Specifies the shape of the legend icon for each data point.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>Applies a linear gradient fill to the series.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(nullable: true);

        /// <summary>The name property allows for setting a name for the series.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the height of the funnel neck relative to the chart area.</summary>
        public Property<string> NeckHeight => Property<string>();

        /// <summary>Defines the width of the funnel neck relative to the chart area.</summary>
        public Property<string> NeckWidth => Property<string>();

        /// <summary>Sets the opacity of the series, with a value between 0 and 1 where 0 is fully transparent and 1 is fully opaque.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>The palettes array defines a set of colors used for rendering the accumulation chart's points.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>();

        /// <summary>The data source field that contains the color value of a point.</summary>
        public Property<string> PointColorMapping => Property<string>();

        /// <summary>Defines how the values are represented, either through the height or surface area of the segments.</summary>
        public Property<FusionStockChartPyramidModes> PyramidMode => Property<FusionStockChartPyramidModes>();

        /// <summary>Specifies a query to select data from the data source.</summary>
        public Query Query => LiveObject<Query>(nullable: true);

        /// <summary>Applies a radial gradient fill to the series.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(nullable: true);

        /// <summary>Specifies the radius of the pie series as a percentage of the chart's size.</summary>
        public Property<string?> Radius => Property<string?>();

        /// <summary>Removes a data point from the series data source at the specified index.</summary>
        public void RemovePoint(Arg<int> index, Arg<double> duration) => Method([index, duration]);

        /// <summary>Removes a data point from the series data source at the specified index.</summary>
        public void RemovePoint(Arg<int> index) => Method([index]);

        /// <summary>The selectionStyle property is used to specify custom CSS styles for the selected series or points.</summary>
        public Property<string?> SelectionStyle => Property<string?>();

        /// <summary>Updates the data source for the series.</summary>
        public void SetData<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<double> duration) => Method([data, duration]);

        /// <summary>Updates the data source for the series.</summary>
        public void SetData<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

        /// <summary>Specifies the starting angle for the series, in degrees.</summary>
        public Property<double> StartAngle => Property<double>();

        /// <summary>The data source field that contains the value to be displayed in the tooltip.</summary>
        public Property<string> TooltipMappingName => Property<string>();

        /// <summary>Specifies the type of series in the accumulation chart.</summary>
        public Property<FusionStockChartAccumulationType> Type => Property<FusionStockChartAccumulationType>();

        /// <summary>If set to true, the series will be visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Defines the width of the funnel or pyramid series relative to the chart area.</summary>
        public Property<string> Width => Property<string>();

        /// <summary>The data source field that contains the x value.</summary>
        public Property<string> XName => Property<string>();

        /// <summary>The data source field that contains the y value.</summary>
        public Property<string> YName => Property<string>();
    }

    /// <summary>Configures the series in charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DSeries")]
    public sealed class Chart3DSeries : JsObject
    {
        /// <summary>Options to customizing animation for the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>();

        /// <summary>Defines the shape of the data in a column and bar chart.</summary>
        public Property<FusionStockChartShapeType> ColumnFacet => Property<FusionStockChartShapeType>();

        /// <summary>To render the column series points with particular column spacing.</summary>
        public Property<double> ColumnSpacing => Property<double>();

        /// <summary>Render the column series points with a particular column width.</summary>
        public Property<double?> ColumnWidth => Property<double?>();

        /// <summary>The data label for the series.</summary>
        public Chart3DDataLabelSettingsModel DataLabel => LiveObject<Chart3DDataLabelSettingsModel>();

        /// <summary>Specifies the data source for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>options to customize the empty points in series.</summary>
        public Chart3DEmptyPointSettingsModel EmptyPointSettings => LiveObject<Chart3DEmptyPointSettingsModel>();

        /// <summary>Enable tooltip for the chart series.</summary>
        public Property<bool> EnableTooltip => Property<bool>();

        /// <summary>The fill color for the series, which can accept values in hex or rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>();

        /// <summary>Finds the collection of Chart3DSeries associated with the given Chart3DColumn and Chart3DRow in the 3D chart.</summary>
        public LiveObjects<Chart3DSeries> FindSeriesCollection(TypedSource<Chart3DColumn> column, TypedSource<Chart3DRow> row, Arg<bool> isStack) => ReturnedObjects<Chart3DSeries>([(Arg<Chart3DColumn>)column, (Arg<Chart3DRow>)row, isStack]);

        /// <summary>Gets a range of values between the specified start and end points.</summary>
        public MethodResult<FusionStockChartChart3DRangeValues> GetDoubleRange(Arg<double> start, Arg<double> end) => Method<FusionStockChartChart3DRangeValues>([start, end]);

        /// <summary>Gets the side-by-side positioning information for the specified Chart3DSeries.</summary>
        public MethodResult<FusionStockChartChart3DRangeValues> GetSideBySideInfo(TypedSource<Chart3DSeries> series) => Method<FusionStockChartChart3DRangeValues>([(Arg<Chart3DSeries>)series]);

        /// <summary>Defines the name that specifies the chart series are mutually exclusive and can be overlaid.</summary>
        public Property<string> GroupName => Property<string>();

        /// <summary>The URL for the Image that is to be displayed as a Legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>();

        /// <summary>The shape of the legend.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>The name of the series as displayed in the legend.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>The opacity of the series.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>The DataSource field that contains the point colors.</summary>
        public Property<string> PointColorMapping => Property<string>();

        /// <summary>Specifies a query to select data from the DataSource.</summary>
        public Query Query => LiveObject<Query>();

        /// <summary>Refreshes the axis labels in the chart.</summary>
        public void RefreshAxisLabel() => Method();

        /// <summary>Refreshes the data manager for the 3D chart.</summary>
        public void RefreshDataManager(TypedSource<Chart3D> chart) => Method([(Arg<Chart3D>)chart]);

        /// <summary>Sets values for an empty data point at the specified index.</summary>
        public void SetEmptyPoint(TypedSource<Chart3DPoint> point, Arg<double> i) => Method([(Arg<Chart3DPoint>)point, i]);

        /// <summary>Sets the style options for the specified Chart3DSeries.</summary>
        public MethodResult<FusionStockChartChart3DStyleOptions> SetStyle(TypedSource<Chart3DSeries> series) => Method<FusionStockChartChart3DStyleOptions>([(Arg<Chart3DSeries>)series]);

        /// <summary>The DataSource field that contains the size value of y.</summary>
        public Property<string> Size => Property<string>();

        /// <summary>This property allows grouping series in stacked column / bar charts.</summary>
        public Property<string> StackingGroup => Property<string>();

        /// <summary>Format of the tooltip content.</summary>
        public Property<string> TooltipFormat => Property<string>();

        /// <summary>The data source field that contains the tooltip value.</summary>
        public Property<string> TooltipMappingName => Property<string>();

        /// <summary>Specifies the type of the series in the 3D chart.</summary>
        public Property<FusionStockChartChart3DSeriesType> Type => Property<FusionStockChartChart3DSeriesType>();

        /// <summary>Specifies the visibility of series.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Mirrors EJ2's visibleSeriesCount.</summary>
        public Property<int> VisibleSeriesCount => Property<int>();

        /// <summary>The name of the horizontal axis associated with the series.</summary>
        public Property<string?> XAxisName => Property<string?>();

        /// <summary>The DataSource field that contains the x value.</summary>
        public Property<string> XName => Property<string>();

        /// <summary>The name of the vertical axis associated with the series.</summary>
        public Property<string?> YAxisName => Property<string?>();

        /// <summary>The DataSource field that contains the y value.</summary>
        public Property<string> YName => Property<string>();

        /// <summary>The data label for the series.</summary>
        public ReadOnly<Chart3DDataLabelSettingsModel> DataLabelSource => ReadOnly<Chart3DDataLabelSettingsModel>(name: "dataLabel");
    }

    /// <summary>What EJ2 passes or holds as AccPointData.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccPointData")]
    public sealed class AccPointData : JsObject
    {
        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Mirrors EJ2's point.</summary>
        public AccPoints Point => LiveObject<AccPoints>();

        /// <summary>Mirrors EJ2's series.</summary>
        public AccumulationSeries Series => LiveObject<AccumulationSeries>();

        /// <summary>Mirrors EJ2's point.</summary>
        public ReadOnly<AccPoints> PointSource => ReadOnly<AccPoints>(name: "point");

        /// <summary>Mirrors EJ2's series.</summary>
        public ReadOnly<AccumulationSeries> SeriesSource => ReadOnly<AccumulationSeries>(name: "series");
    }

    /// <summary>What EJ2 passes or holds as Point3D.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Point3D")]
    public sealed class Point3D : JsObject
    {
        /// <summary>Mirrors EJ2's point.</summary>
        public Chart3DPoint Point => LiveObject<Chart3DPoint>();

        /// <summary>Mirrors EJ2's series.</summary>
        public Chart3DSeries Series => LiveObject<Chart3DSeries>();

        /// <summary>Mirrors EJ2's point.</summary>
        public ReadOnly<Chart3DPoint> PointSource => ReadOnly<Chart3DPoint>(name: "point");

        /// <summary>Mirrors EJ2's series.</summary>
        public ReadOnly<Chart3DSeries> SeriesSource => ReadOnly<Chart3DSeries>(name: "series");
    }

    /// <summary>Represents the Tooltip control.</summary>
    [Mirrors("@syncfusion/ej2-svg-base", "Tooltip")]
    public sealed class SvgBaseTooltip : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Blazor templates.</summary>
        public IBlazorTemplate BlazorTemplate => LiveObject<IBlazorTemplate>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Mirrors EJ2's fadeOuted.</summary>
        public Property<bool> FadeOuted => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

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

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Specifies whether to display the header line in the tooltip.</summary>
        public Property<bool> ShowHeaderLine => Property<bool>();

        /// <summary>Enables or disables the display of tooltips for the nearest data point to the cursor.</summary>
        public Property<bool> ShowNearestTooltip => Property<bool>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The AccumulationDataLabel module is used to render data labels for the Accumulation chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationDataLabel")]
    public sealed class AccumulationDataLabel : JsObject
    {
        /// <summary>Mirrors EJ2's marginValue.</summary>
        public Property<double> MarginValue => Property<double>();
    }

    /// <summary>The AccumulationHighlight module handles highlighting for the accumulation chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationHighlight")]
    public sealed class AccumulationHighlight : JsObject
    {
        /// <summary>Method to select the point and series.</summary>
        public void InvokeHighlight(TypedSource<AccumulationChart> accumulation) => Method([(Arg<AccumulationChart>)accumulation]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<AccumulationChart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<AccumulationChart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart3D>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<CircularChart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<CircularChart3D>)chart, color, index, patternName, opacity]);
    }

    /// <summary>The AccumulationLegend module is used to render the Legend for the Accumulation chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationLegend")]
    public sealed class AccumulationLegend : JsObject
    {
        /// <summary>Mirrors EJ2's chartRowCount.</summary>
        public Property<int> ChartRowCount => Property<int>();

        /// <summary>Mirrors EJ2's legendRenderArgFill.</summary>
        public Property<IReadOnlyList<double>> LegendRenderArgFill => Property<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's maxWidth.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Mirrors EJ2's titleRect.</summary>
        public Rect TitleRect => LiveObject<Rect>();

        /// <summary>Mirrors EJ2's totalPages.</summary>
        public Property<double> TotalPages => Property<double>();

        /// <summary>Mirrors EJ2's titleRect.</summary>
        public ReadOnly<Rect> TitleRectSource => ReadOnly<Rect>(name: "titleRect");
    }

    /// <summary>The AccumulationSelection module handles selection for the accumulation chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationSelection")]
    public sealed class AccumulationSelection : JsObject
    {
        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<AccumulationChart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<AccumulationChart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart3D>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<CircularChart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<CircularChart3D>)chart, color, index, patternName, opacity]);
    }

    /// <summary>The AccumulationTooltip module is used to render tooltips for the accumulation chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationTooltip")]
    public sealed class AccumulationTooltip : JsObject
    {
        /// <summary>Mirrors EJ2's accumulation.</summary>
        public AccumulationChart Accumulation => LiveObject<AccumulationChart>();

        /// <summary>Mirrors EJ2's commonXvalues.</summary>
        public Property<IReadOnlyList<double>> CommonXvalues => Property<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's createElement.</summary>
        public HTMLDivElement CreateElement() => ReturnedObject<HTMLDivElement>();

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's elementSize.</summary>
        public Size ElementSize => LiveObject<Size>();

        /// <summary>Mirrors EJ2's formattedText.</summary>
        public Property<IReadOnlyList<string>> FormattedText => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's getClosestX.</summary>
        public PointData GetClosestX(TypedSource<Chart> chart, TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> xvalues) => ReturnedObject<PointData>([(Arg<Chart>)chart, (Arg<SeriesObject>)series, xvalues]);

        /// <summary>Mirrors EJ2's getClosestX.</summary>
        public PointData GetClosestX(TypedSource<Chart> chart, TypedSource<SeriesObject> series) => ReturnedObject<PointData>([(Arg<Chart>)chart, (Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's getElement.</summary>
        public HTMLElement GetElement(Arg<string> id) => ReturnedObject<HTMLElement>([id]);

        /// <summary>Mirrors EJ2's header.</summary>
        public Property<string> Header => Property<string>();

        /// <summary>Mirrors EJ2's headerText.</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<AccumulationSeries> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<AccumulationSeries>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<Chart3DSeries> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<Chart3DSeries>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<SeriesObject> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<SeriesObject>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoints.</summary>
        public void HighlightPoints() => Method();

        /// <summary>Mirrors EJ2's insideRegion.</summary>
        public Property<bool> InsideRegion => Property<bool>();

        /// <summary>Mirrors EJ2's inverted.</summary>
        public Property<bool> Inverted => Property<bool>();

        /// <summary>Mirrors EJ2's isRemove.</summary>
        public Property<bool> IsRemove => Property<bool>();

        /// <summary>Mirrors EJ2's isSelected.</summary>
        public MethodResult<bool> IsSelected(TypedSource<Chart> chart) => Method<bool>([(Arg<Chart>)chart]);

        /// <summary>Mirrors EJ2's lierIndex.</summary>
        public Property<int> LierIndex => Property<int>();

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<AccPointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<AccPointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<Point3D> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<Point3D>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<PointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<PointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<AccPointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<AccPointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<Point3D> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<Point3D>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<PointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<PointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's removeHighlight.</summary>
        public void RemoveHighlight() => Method();

        /// <summary>Mirrors EJ2's removeText.</summary>
        public void RemoveText() => Method();

        /// <summary>Mirrors EJ2's stopAnimation.</summary>
        public void StopAnimation() => Method();

        /// <summary>Mirrors EJ2's svgTooltip.</summary>
        public SvgBaseTooltip SvgTooltip => LiveObject<SvgBaseTooltip>();

        /// <summary>Mirrors EJ2's text.</summary>
        public Property<IReadOnlyList<string>> Text => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's textElements.</summary>
        public LiveObjects<ElementObject> TextElements => LiveObjects<ElementObject>();

        /// <summary>Mirrors EJ2's textStyle.</summary>
        public FontModel TextStyle => LiveObject<FontModel>();

        /// <summary>Mirrors EJ2's toolTipInterval.</summary>
        public Property<double> ToolTipInterval => Property<double>();

        /// <summary>Mirrors EJ2's accumulation.</summary>
        public ReadOnly<AccumulationChart> AccumulationSource => ReadOnly<AccumulationChart>(name: "accumulation");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's elementSize.</summary>
        public ReadOnly<Size> ElementSizeSource => ReadOnly<Size>(name: "elementSize");
    }

    /// <summary>Accumulation Chart AnimationComplete event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccAnimationCompleteEventArgs")]
    public sealed class IAccAnimationCompleteEventArgs : JsObject
    {
        /// <summary>Defines the accumulation chart instance.</summary>
        public AccumulationChart Accumulation => LiveObject<AccumulationChart>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the chart instance.</summary>
        public AccumulationChart Chart => LiveObject<AccumulationChart>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the animation series.</summary>
        public AccumulationSeries Series => LiveObject<AccumulationSeries>();

        /// <summary>Defines the accumulation chart instance.</summary>
        public ReadOnly<AccumulationChart> AccumulationSource => ReadOnly<AccumulationChart>(name: "accumulation");

        /// <summary>Defines the chart instance.</summary>
        public ReadOnly<AccumulationChart> ChartSource => ReadOnly<AccumulationChart>(name: "chart");

        /// <summary>Defines the animation series.</summary>
        public ReadOnly<AccumulationSeries> SeriesSource => ReadOnly<AccumulationSeries>(name: "series");
    }

    /// <summary>AccumulationAnnotation module handles the annotation for accumulation chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationAnnotation")]
    public sealed class AccumulationAnnotation : JsObject
    {
    }

    /// <summary>Interface for a class AccumulationAnnotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationAnnotationSettingsModel")]
    public sealed class AccumulationAnnotationSettingsModel : JsObject
    {
        /// <summary>The content of the annotation, which can also accept the ID of a custom element.</summary>
        public Property<string?> Content => Property<string?>(optional: true);

        /// <summary>Specifies the coordinate units of the annotation.</summary>
        public Property<FusionStockChartUnits> CoordinateUnits => Property<FusionStockChartUnits>(optional: true);

        /// <summary>A description for the annotation that provides additional information about its content for screen readers.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>Specifies the alignment of the annotation.</summary>
        public Property<FusionStockChartAlignment> HorizontalAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>Specifies the regions of the annotation.</summary>
        public Property<FusionStockChartRegions> Region => Property<FusionStockChartRegions>(optional: true);

        /// <summary>Specifies the position of the annotation.</summary>
        public Property<FusionStockChartChart3DDataLabelPosition> VerticalAlignment => Property<FusionStockChartChart3DDataLabelPosition>(optional: true);

        /// <summary>If coordinateUnit is set to Pixel, x specifies the pixel value.</summary>
        public WriteOnly<DateTime> XDate => WriteOnly<DateTime>(name: "x", optional: true);

        /// <summary>If coordinateUnit is set to Pixel, x specifies the pixel value.</summary>
        public WriteOnly<double> XNumber => WriteOnly<double>(name: "x", optional: true);

        /// <summary>If coordinateUnit is set to Pixel, x specifies the pixel value.</summary>
        public WriteOnly<string> X => WriteOnly<string>(optional: true);

        /// <summary>If coordinateUnit is set to Pixel, y specifies the pixel value.</summary>
        public WriteOnly<double> YNumber => WriteOnly<double>(name: "y", optional: true);

        /// <summary>If coordinateUnit is set to Pixel, y specifies the pixel value.</summary>
        public WriteOnly<string> Y => WriteOnly<string>(optional: true);
    }

    /// <summary>Accumulation Chart Before Resize event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccBeforeResizeEventArgs")]
    public sealed class IAccBeforeResizeEventArgs : JsObject
    {
        /// <summary>Indicates whether the resizing event should be canceled.</summary>
        public Property<bool> CancelResizedEvent => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class PieCenter.</summary>
    [Mirrors("@syncfusion/ej2-charts", "PieCenterModel")]
    public sealed class PieCenterModel : JsObject
    {
        /// <summary>Specifies the x-coordinate of the center position for the Pie series in the chart.</summary>
        public Property<string> X => Property<string>(optional: true);

        /// <summary>Specifies the y-coordinate of the center position for the Pie series in the chart.</summary>
        public Property<string> Y => Property<string>(optional: true);
    }

    /// <summary>Interface for a class CenterLabel.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CenterLabelModel")]
    public sealed class CenterLabelModel : JsObject
    {
        /// <summary>Defines the format for the center label when the mouse hovers over the pie data.</summary>
        public Property<string?> HoverTextFormat => Property<string?>(optional: true);

        /// <summary>Defines the text to be placed at the center of the Pie and Donut chart.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Defines the font style for the center label of the Pie and Donut charts.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IAccLegendClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccLegendClickEventArgs")]
    public sealed class IAccLegendClickEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the chart instance when the legend is clicked.</summary>
        public AccumulationChart Chart => LiveObject<AccumulationChart>();

        /// <summary>Defines the shape of the clicked legend item.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>Defines the text of the clicked legend item.</summary>
        public Property<string> LegendText => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the list of points mapped to the legend item.</summary>
        public AccPoints Point => LiveObject<AccPoints>();

        /// <summary>Defines the series associated with the clicked legend item.</summary>
        public AccumulationSeries Series => LiveObject<AccumulationSeries>();

        /// <summary>Defines the chart instance when the legend is clicked.</summary>
        public ReadOnly<AccumulationChart> ChartSource => ReadOnly<AccumulationChart>(name: "chart");

        /// <summary>Defines the list of points mapped to the legend item.</summary>
        public ReadOnly<AccPoints> PointSource => ReadOnly<AccPoints>(name: "point");

        /// <summary>Defines the series associated with the clicked legend item.</summary>
        public ReadOnly<AccumulationSeries> SeriesSource => ReadOnly<AccumulationSeries>(name: "series");
    }

    /// <summary>Accumulation Chart Load or Loaded event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccLoadedEventArgs")]
    public sealed class IAccLoadedEventArgs : JsObject
    {
        /// <summary>Defines the instance of the accumulation chart.</summary>
        public AccumulationChart Accumulation => LiveObject<AccumulationChart>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the instance of the chart.</summary>
        public AccumulationChart Chart => LiveObject<AccumulationChart>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the theme applied to the accumulation chart, if available.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>(optional: true);

        /// <summary>Defines the instance of the accumulation chart.</summary>
        public ReadOnly<AccumulationChart> AccumulationSource => ReadOnly<AccumulationChart>(name: "accumulation");

        /// <summary>Defines the instance of the chart.</summary>
        public ReadOnly<AccumulationChart> ChartSource => ReadOnly<AccumulationChart>(name: "chart");
    }

    /// <summary>Accumulation Chart PointRender event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccPointRenderEventArgs")]
    public sealed class IAccPointRenderEventArgs : JsObject
    {
        /// <summary>Defines the point border.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the point fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the point height.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Defines the linear gradient.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current point fill pattern.</summary>
        public Property<FusionStockChartSelectionPattern> Pattern => Property<FusionStockChartSelectionPattern>();

        /// <summary>Defines the point.</summary>
        public AccPoints Point => LiveObject<AccPoints>();

        /// <summary>Defines the radial gradient.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true);

        /// <summary>Defines the series of the point.</summary>
        public AccumulationSeries Series => LiveObject<AccumulationSeries>();

        /// <summary>Defines the point width.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Defines the point.</summary>
        public ReadOnly<AccPoints> PointSource => ReadOnly<AccPoints>(name: "point");

        /// <summary>Defines the series of the point.</summary>
        public ReadOnly<AccumulationSeries> SeriesSource => ReadOnly<AccumulationSeries>(name: "series");
    }

    /// <summary>Accumulation Chart Resize event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccResizeEventArgs")]
    public sealed class IAccResizeEventArgs : JsObject
    {
        /// <summary>Defines the instance of the accumulation chart that has been resized.</summary>
        public AccumulationChart Accumulation => LiveObject<AccumulationChart>();

        /// <summary>Defines the instance of the chart that has been resized.</summary>
        public AccumulationChart Chart => LiveObject<AccumulationChart>();

        /// <summary>Defines the size of the accumulation chart after resizing.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the previous size of the accumulation chart before resizing.</summary>
        public Size PreviousSize => LiveObject<Size>();

        /// <summary>Defines the instance of the accumulation chart that has been resized.</summary>
        public ReadOnly<AccumulationChart> AccumulationSource => ReadOnly<AccumulationChart>(name: "accumulation");

        /// <summary>Defines the instance of the chart that has been resized.</summary>
        public ReadOnly<AccumulationChart> ChartSource => ReadOnly<AccumulationChart>(name: "chart");

        /// <summary>Defines the size of the accumulation chart after resizing.</summary>
        public ReadOnly<Size> CurrentSizeSource => ReadOnly<Size>(name: "currentSize");

        /// <summary>Defines the previous size of the accumulation chart before resizing.</summary>
        public ReadOnly<Size> PreviousSizeSource => ReadOnly<Size>(name: "previousSize");
    }

    /// <summary>Accumulation Chart SelectionComplete event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccSelectionCompleteEventArgs")]
    public sealed class IAccSelectionCompleteEventArgs : JsObject
    {
        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class AccumulationSeries.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationSeriesModel")]
    public sealed class AccumulationSeriesModel : JsObject
    {
        /// <summary>Options to improve accessibility for series elements.</summary>
        public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>(optional: true);

        /// <summary>Options for customizing the animation of the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>When set to true, a different pattern is applied to each slice of the pie.</summary>
        public Property<bool> ApplyPattern => Property<bool>(optional: true);

        /// <summary>Options for customizing the border of the series.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Option for customizing the border radius.</summary>
        public Property<double> BorderRadius => Property<double>(optional: true);

        /// <summary>Defines the pattern of dashes and gaps for the series border.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>The data label property can be used to show the data label and customize its position and styling.</summary>
        public AccumulationDataLabelSettingsModel DataLabel => LiveObject<AccumulationDataLabelSettingsModel>(optional: true);

        /// <summary>Specifies the data source for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Customization options for the appearance of empty points in the series, where null or undefined values are considered as empty points.</summary>
        public EmptyPointSettingsModel EmptyPointSettings => LiveObject<EmptyPointSettingsModel>(optional: true);

        /// <summary>Controls whether the tooltip for the accumulation chart series is enabled or disabled.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>Specifies the ending angle for the series, in degrees.</summary>
        public Property<double?> EndAngle => Property<double?>(optional: true);

        /// <summary>If set to true, series points will explode on mouse click or touch.</summary>
        public Property<bool> Explode => Property<bool>(optional: true);

        /// <summary>If set to true, all the points in the series will explode on load.</summary>
        public Property<bool> ExplodeAll => Property<bool>(optional: true);

        /// <summary>Index of the point in the series to be exploded on initial load.</summary>
        public Property<int?> ExplodeIndex => Property<int?>(optional: true);

        /// <summary>Specifies the distance of the point from the center, which can be defined in both pixels and percentage.</summary>
        public Property<string> ExplodeOffset => Property<string>(optional: true);

        /// <summary>Defines the rendering mode for the funnel chart.</summary>
        public Property<FusionStockChartFunnelModes> FunnelMode => Property<FusionStockChartFunnelModes>(optional: true);

        /// <summary>Defines the distance between the segments of a funnel or pyramid series.</summary>
        public Property<double> GapRatio => Property<double>(optional: true);

        /// <summary>In the accumulation series, y-values less than groupMode are combined into a single slice named 'others'.</summary>
        public Property<FusionStockChartGroupModes> GroupMode => Property<FusionStockChartGroupModes>(optional: true);

        /// <summary>The y-values of the accumulation series that are less than groupTo are combined into a single slice named 'others'.</summary>
        public Property<string?> GroupTo => Property<string?>(optional: true);

        /// <summary>Defines the height of the funnel or pyramid series relative to the chart area.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>When the innerRadius value is greater than 0%, a donut shape will appear in the pie series.</summary>
        public Property<string> InnerRadius => Property<string>(optional: true);

        /// <summary>The URL for the image to be displayed as a legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>(optional: true);

        /// <summary>Specifies the shape of the legend icon for each data point.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>(optional: true);

        /// <summary>Applies a linear gradient fill to the series.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>The name property allows for setting a name for the series.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the height of the funnel neck relative to the chart area.</summary>
        public Property<string> NeckHeight => Property<string>(optional: true);

        /// <summary>Defines the width of the funnel neck relative to the chart area.</summary>
        public Property<string> NeckWidth => Property<string>(optional: true);

        /// <summary>Sets the opacity of the series, with a value between 0 and 1 where 0 is fully transparent and 1 is fully opaque.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>The palettes array defines a set of colors used for rendering the accumulation chart's points.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>The data source field that contains the color value of a point.</summary>
        public Property<string> PointColorMapping => Property<string>(optional: true);

        /// <summary>Defines how the values are represented, either through the height or surface area of the segments.</summary>
        public Property<FusionStockChartPyramidModes> PyramidMode => Property<FusionStockChartPyramidModes>(optional: true);

        /// <summary>Specifies a query to select data from the data source.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Applies a radial gradient fill to the series.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Specifies the radius of the pie series as a percentage of the chart's size.</summary>
        public Property<string?> Radius => Property<string?>(optional: true);

        /// <summary>Removes a data point from the series data source at the specified index.</summary>
        public void RemovePoint(Arg<int> index, Arg<double> duration) => Method([index, duration], optional: true);

        /// <summary>Removes a data point from the series data source at the specified index.</summary>
        public void RemovePoint(Arg<int> index) => Method([index], optional: true);

        /// <summary>The selectionStyle property is used to specify custom CSS styles for the selected series or points.</summary>
        public Property<string?> SelectionStyle => Property<string?>(optional: true);

        /// <summary>Updates the data source for the series.</summary>
        public void SetData<TRow>(Arg<IReadOnlyList<TRow>> data, Arg<double> duration) => Method([data, duration], optional: true);

        /// <summary>Updates the data source for the series.</summary>
        public void SetData<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data], optional: true);

        /// <summary>Specifies the starting angle for the series, in degrees.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);

        /// <summary>The data source field that contains the value to be displayed in the tooltip.</summary>
        public Property<string> TooltipMappingName => Property<string>(optional: true);

        /// <summary>Specifies the type of series in the accumulation chart.</summary>
        public Property<FusionStockChartAccumulationType> Type => Property<FusionStockChartAccumulationType>(optional: true);

        /// <summary>If set to true, the series will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the width of the funnel or pyramid series relative to the chart area.</summary>
        public Property<string> Width => Property<string>(optional: true);

        /// <summary>The data source field that contains the x value.</summary>
        public Property<string> XName => Property<string>(optional: true);

        /// <summary>The data source field that contains the y value.</summary>
        public Property<string> YName => Property<string>(optional: true);
    }

    /// <summary>Accumulation Chart SeriesRender event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccSeriesRenderEventArgs")]
    public sealed class IAccSeriesRenderEventArgs : JsObject
    {
        /// <summary>Defines the series data object.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the series to be rendered.</summary>
        public AccumulationSeries Series => LiveObject<AccumulationSeries>();

        /// <summary>Defines the series to be rendered.</summary>
        public ReadOnly<AccumulationSeries> SeriesSource => ReadOnly<AccumulationSeries>(name: "series");
    }

    /// <summary>Interface for a class TitleStyleSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TitleStyleSettingsModel")]
    public sealed class TitleStyleSettingsModel : JsObject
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

        /// <summary>Defines the position for the chart title and subtitle.</summary>
        public Property<FusionStockChartTitlePosition> Position => Property<FusionStockChartTitlePosition>(optional: true);

        /// <summary>Specifies the size of the text.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>Specifies the alignment of the text.</summary>
        public Property<FusionStockChartAlignment> TextAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>Specifies how the chart title text should handle overflow.</summary>
        public Property<FusionStockChartTextOverflow> TextOverflow => Property<FusionStockChartTextOverflow>(optional: true);

        /// <summary>Defines the X coordinate for the accumulation chart title and subtitle.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Defines the Y coordinate for the accumulation chart title and subtitle.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Accumulation Chart TextRender event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IAccTextRenderEventArgs")]
    public sealed class IAccTextRenderEventArgs : JsObject
    {
        /// <summary>Defines the border of the label.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Defines the event's cancellation status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the fill color of the label.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Defines the font used for the label.</summary>
        public FontModel Font => LiveObject<FontModel>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the point of the label.</summary>
        public AccPoints Point => LiveObject<AccPoints>();

        /// <summary>Defines the series of the labels.</summary>
        public AccumulationSeriesModel Series => LiveObject<AccumulationSeriesModel>();

        /// <summary>Defines the template for the data label.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Defines the text of the label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the point of the label.</summary>
        public ReadOnly<AccPoints> PointSource => ReadOnly<AccPoints>(name: "point");
    }

    /// <summary>Interface for a class Chart3DAxis.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DAxisModel")]
    public sealed class Chart3DAxisModel : JsObject
    {
        /// <summary>Specifies the index of the column where the axis is associated, when the chart area is divided into multiple plot areas by using columns.</summary>
        public Property<int> ColumnIndex => Property<int>(optional: true);

        /// <summary>With this property, you can request axis to calculate intervals approximately equal to your specified interval.</summary>
        public Property<double?> DesiredIntervals => Property<double?>(optional: true);

        /// <summary>Specifies the position of labels at the edge of the axis.They are, None: No action will be performed.</summary>
        public Property<FusionStockChartEdgeLabelPlacement> EdgeLabelPlacement => Property<FusionStockChartEdgeLabelPlacement>(optional: true);

        /// <summary>Specifies the Trim property for an axis.</summary>
        public Property<bool> EnableTrim => Property<bool>(optional: true);

        /// <summary>Specifies the interval for an axis.</summary>
        public Property<double?> Interval => Property<double?>(optional: true);

        /// <summary>Specifies the types like Years, Months, Days, Hours, Minutes, Seconds in date time axis.They are, Auto: Defines the interval of the axis based on data.</summary>
        public Property<FusionStockChartIntervalType> IntervalType => Property<FusionStockChartIntervalType>(optional: true);

        /// <summary>Specifies indexed category axis.</summary>
        public Property<bool> IsIndexed => Property<bool>(optional: true);

        /// <summary>It specifies whether the axis to be rendered in inversed manner or not.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Used to format the axis label that accepts any global string format like 'C', 'n1', 'P' etc.</summary>
        public Property<string> LabelFormat => Property<string>(optional: true);

        /// <summary>Specifies the actions like None, Hide, Trim, Wrap, MultipleRows, Rotate45, and Rotate90 when the axis labels intersect with each other.They are, None: Shows all the labels.</summary>
        public Property<FusionStockChartLabelIntersectAction> LabelIntersectAction => Property<FusionStockChartLabelIntersectAction>(optional: true);

        /// <summary>Specifies the labelPadding from axis.</summary>
        public Property<double> LabelPadding => Property<double>(optional: true);

        /// <summary>Specifies the placement of a label for category axis.</summary>
        public Property<FusionStockChartLabelPlacement> LabelPlacement => Property<FusionStockChartLabelPlacement>(optional: true);

        /// <summary>The angle to which the axis label gets rotated.</summary>
        public Property<double> LabelRotation => Property<double>(optional: true);

        /// <summary>Options to customize the axis label.</summary>
        public Chart3DTextFontModel LabelStyle => LiveObject<Chart3DTextFontModel>(optional: true);

        /// <summary>The base value for logarithmic axis.</summary>
        public Property<double> LogBase => Property<double>(optional: true);

        /// <summary>Options for customizing major grid lines.</summary>
        public Chart3DMajorGridLinesModel MajorGridLines => LiveObject<Chart3DMajorGridLinesModel>(optional: true);

        /// <summary>Options for customizing major tick lines.</summary>
        public Chart3DMajorTickLinesModel MajorTickLines => LiveObject<Chart3DMajorTickLinesModel>(optional: true);

        /// <summary>Specifies the maximum width of an axis label.</summary>
        public Property<double> MaximumLabelWidth => Property<double>(optional: true);

        /// <summary>The maximum number of label count per 100 pixels with respect to the axis length.</summary>
        public Property<double> MaximumLabels => Property<double>(optional: true);

        /// <summary>Options for customizing minor grid lines.</summary>
        public Chart3DMinorGridLinesModel MinorGridLines => LiveObject<Chart3DMinorGridLinesModel>(optional: true);

        /// <summary>Options for customizing minor tick lines.</summary>
        public Chart3DMinorTickLinesModel MinorTickLines => LiveObject<Chart3DMinorTickLinesModel>(optional: true);

        /// <summary>Specifies the number of minor ticks per interval.</summary>
        public Property<double> MinorTicksPerInterval => Property<double>(optional: true);

        /// <summary>Unique identifier of an axis.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>If set to true, the axis will render at the opposite side of its default position.</summary>
        public Property<bool> OpposedPosition => Property<bool>(optional: true);

        /// <summary>Left and right padding for the plot area in pixels.</summary>
        public Property<double> PlotOffset => Property<double>(optional: true);

        /// <summary>Bottom padding for the plot area in pixels.</summary>
        public Property<double?> PlotOffsetBottom => Property<double?>(optional: true);

        /// <summary>Left padding for the plot area in pixels.</summary>
        public Property<double?> PlotOffsetLeft => Property<double?>(optional: true);

        /// <summary>Right padding for the plot area in pixels.</summary>
        public Property<double?> PlotOffsetRight => Property<double?>(optional: true);

        /// <summary>Top padding for the plot area in pixels.</summary>
        public Property<double?> PlotOffsetTop => Property<double?>(optional: true);

        /// <summary>Specifies the padding for the axis range in terms of interval.They are, none: Padding cannot be applied to the axis.</summary>
        public Property<FusionStockChartChartRangePadding> RangePadding => Property<FusionStockChartChartRangePadding>(optional: true);

        /// <summary>Specifies the index of the row where the axis is associated, when the chart area is divided into multiple plot areas by using rows.</summary>
        public Property<int> RowIndex => Property<int>(optional: true);

        /// <summary>Specifies the skeleton format in which the dateTime format will process.</summary>
        public Property<string> Skeleton => Property<string>(optional: true);

        /// <summary>It specifies the type of format to be used in dateTime format process.</summary>
        public Property<FusionStockChartSkeletonType> SkeletonType => Property<FusionStockChartSkeletonType>(optional: true);

        /// <summary>Specifies the number of columns or rows an axis has to span horizontally or vertically.</summary>
        public Property<double> Span => Property<double>(optional: true);

        /// <summary>It specifies whether the axis to be start from zero.</summary>
        public Property<bool> StartFromZero => Property<bool>(optional: true);

        /// <summary>Specifies the title of an axis.</summary>
        public Property<string> Title => Property<string>(optional: true);

        /// <summary>Specifies the titlePadding from axis label.</summary>
        public Property<double> TitlePadding => Property<double>(optional: true);

        /// <summary>Defines an angle to rotate axis title.</summary>
        public Property<double?> TitleRotation => Property<double?>(optional: true);

        /// <summary>Options for customizing the axis title.</summary>
        public Chart3DTextFontModel TitleStyle => LiveObject<Chart3DTextFontModel>(optional: true);

        /// <summary>Specifies the data types that the axis can handle: Double: This type is used for rendering a numeric axis to accommodate numeric data.</summary>
        public Property<FusionStockChartValueType> ValueType => Property<FusionStockChartValueType>(optional: true);

        /// <summary>If set to true, axis label will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for event argument objects representing the rendering of labels on a 3D axis in a chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DAxisLabelRenderEventArgs")]
    public sealed class Chart3DAxisLabelRenderEventArgs : JsObject
    {
        /// <summary>Defines the current axis.</summary>
        public Chart3DAxis Axis => LiveObject<Chart3DAxis>();

        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines axis current label font style.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>();

        /// <summary>Defines axis current label text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines axis current label value.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Defines the current axis.</summary>
        public ReadOnly<Chart3DAxis> AxisSource => ReadOnly<Chart3DAxis>(name: "axis");
    }

    /// <summary>Represents event arguments for 3D chart export.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DExportEventArgs")]
    public sealed class Chart3DExportEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>The height of the exported chart.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>The width of the exported chart.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Represents the arguments for the 3D print event in a chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DPrintEventArgs")]
    public sealed class Chart3DPrintEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the HTML content to be printed.</summary>
        public ElementObject HtmlContent => LiveObject<ElementObject>();

        /// <summary>Specifies the HTML content to be printed.</summary>
        public ReadOnly<ElementObject> HtmlContentSource => ReadOnly<ElementObject>(name: "htmlContent");
    }

    /// <summary>Represents event arguments before 3D chart resize.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DBeforeResizeEventArgs")]
    public sealed class Chart3DBeforeResizeEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the resize event.</summary>
        public Property<bool> Cancel => Property<bool>();
    }

    /// <summary>Represents event arguments for 3D mouse interaction.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DMouseEventArgs")]
    public sealed class Chart3DMouseEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines current mouse x location.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines current mouse y location.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Interface for a class Chart3DColumn.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DColumnModel")]
    public sealed class Chart3DColumnModel : JsObject
    {
        /// <summary>The width of the column as a string accepts input both as like '100px' or '100%'.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>The DataLabel module is used to render data label for the data point.</summary>
    [Mirrors("@syncfusion/ej2-charts", "DataLabel3D")]
    public sealed class DataLabel3D : JsObject
    {
        /// <summary>Renders a 3D series on a 3D chart with data labels.</summary>
        public void Render(TypedSource<Chart3DSeries> series, TypedSource<Chart3D> chart, TypedSource<Chart3DDataLabelSettingsModel> dataLabel) => Method([(Arg<Chart3DSeries>)series, (Arg<Chart3D>)chart, (Arg<Chart3DDataLabelSettingsModel>)dataLabel]);
    }

    /// <summary>The Export3DModule module is used to print and export the rendered chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Export3D")]
    public sealed class Export3D : JsObject
    {
        /// <summary>Export the chart on the page to PNG, JPEG, or SVG format.</summary>
        public void Export(Arg<FusionStockChartExportType> type, Arg<string> fileName) => Method([type, fileName]);

        /// <summary>Gets a data URL for the rendered 3D chart as an HTML canvas element, including data URL and blob URL if available.</summary>
        public void GetDataUrl(TypedSource<Chart3D> chart) => Method([(Arg<Chart3D>)chart]);

        /// <summary>Export the chart on the page to a PDF document.</summary>
        public void PdfExport(Arg<string> fileName, Arg<FusionStockChartPdfPageOrientation> orientation) => Method([fileName, orientation]);

        /// <summary>Export the chart on the page to a PDF document.</summary>
        public void PdfExport(Arg<string> fileName) => Method([fileName]);
    }

    /// <summary>The Highlight module handles the highlight for chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Highlight3D")]
    public sealed class Highlight3D : JsObject
    {
        /// <summary>Calculates the selected elements based on the provided target element and event type.</summary>
        public void CalculateSelectedElements(TypedSource<HTMLElement> targetElement, Arg<string> eventType) => Method([(Arg<HTMLElement>)targetElement, eventType]);

        /// <summary>Checks the selection status of specified chart elements and updates their appearance.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<double> series, Arg<string> legendStrokeColor) => Method([(Arg<ElementObject>)element, className, visibility, series, legendStrokeColor]);

        /// <summary>Checks the selection status of specified chart elements and updates their appearance.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<double> series) => Method([(Arg<ElementObject>)element, className, visibility, series]);

        /// <summary>Checks the selection status of specified chart elements and updates their appearance.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility) => Method([(Arg<ElementObject>)element, className, visibility]);

        /// <summary>Handles the cluster selection process in the Chart3D.</summary>
        public void ClusterSelection(TypedSource<Chart3D> chart, TypedSource<Index> index) => Method([(Arg<Chart3D>)chart, (Arg<Index>)index]);

        /// <summary>Generates the style for the series.</summary>
        public MethodResult<string> GenerateStyle<TRow>(Arg<FusionStockChartChart3DSeriesModel<TRow>> series) => Method<string>([series]);

        /// <summary>This method is responsible for obtaining the clustered elements in the Chart3D related to the specified data index.</summary>
        public LiveObjects<ElementObject> GetClusterElements(TypedSource<Chart3D> chart, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart3D>)chart, (Arg<Index>)index]);

        /// <summary>Retrieves the elements in the Chart3D associated with the specified data index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart3D> chart, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart3D>)chart, (Arg<Index>)index]);

        /// <summary>Gets the module name for the highlighting functionality.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Gets the CSS class name associated with the selection for a specific chart element.</summary>
        public MethodResult<string> GetSelectionClass(Arg<string> id) => Method<string>([id]);

        /// <summary>Highlights the series elements based on the specified target element and event type.</summary>
        public void HighlightChart(TypedSource<ElementObject> target, Arg<string> eventType) => Method([(Arg<ElementObject>)target, eventType]);

        /// <summary>Invokes the highlighting functionality on a 3D chart.</summary>
        public void InvokeHighlight(TypedSource<Chart3D> chart) => Method([(Arg<Chart3D>)chart]);

        /// <summary>Method to select the point and series.</summary>
        public void InvokeSelection(TypedSource<Chart3D> chart) => Method([(Arg<Chart3D>)chart]);

        /// <summary>Checks whether the specified element is already selected in the Chart3D.</summary>
        public MethodResult<bool> IsAlreadySelected(TypedSource<ElementObject> targetElem, Arg<string> eventType, TypedSource<Index?> index) => Method<bool>([(Arg<ElementObject>)targetElem, eventType, (Arg<Index?>)index]);

        /// <summary>Checks whether the specified element is already selected in the Chart3D.</summary>
        public MethodResult<bool> IsAlreadySelected(TypedSource<ElementObject> targetElem, Arg<string> eventType) => Method<bool>([(Arg<ElementObject>)targetElem, eventType]);

        /// <summary>Handles the selection in the legend for the 3D chart.</summary>
        public void LegendSelection(TypedSource<Chart3D> chart, Arg<double> series, TypedSource<ElementObject> targetElement, Arg<string> eventType) => Method([(Arg<Chart3D>)chart, series, (Arg<ElementObject>)targetElement, eventType]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<AccumulationChart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<AccumulationChart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart3D>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<CircularChart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<CircularChart3D>)chart, color, index, patternName, opacity]);

        /// <summary>Performs selection based on the provided index, chart, and optional element.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart3D> chart, TypedSource<ElementObject?> element) => Method([(Arg<Index>)index, (Arg<Chart3D>)chart, (Arg<ElementObject?>)element]);

        /// <summary>Performs selection based on the provided index, chart, and optional element.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart3D> chart) => Method([(Arg<Index>)index, (Arg<Chart3D>)chart]);

        /// <summary>Redraws the selection in the 3D chart.</summary>
        public void RedrawSelection(TypedSource<Chart3D> chart, Arg<FusionStockChartChart3DSelectionMode> oldMode, Arg<bool> chartRedraw) => Method([(Arg<Chart3D>)chart, oldMode, chartRedraw]);

        /// <summary>Redraws the selection in the 3D chart.</summary>
        public void RedrawSelection(TypedSource<Chart3D> chart, Arg<FusionStockChartChart3DSelectionMode> oldMode) => Method([(Arg<Chart3D>)chart, oldMode]);

        /// <summary>Handles the completion of a selection process in the Chart3D.</summary>
        public void SelectionComplete(TypedSource<Chart3D> chart, TypedSource<Index> index, Arg<FusionStockChartChart3DSelectionMode> selectionMode) => Method([(Arg<Chart3D>)chart, (Arg<Index>)index, selectionMode]);

        /// <summary>Mirrors EJ2's seriesIndex.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Compares two Index objects for equality.</summary>
        public MethodResult<bool> ToEquals(TypedSource<Index> first, TypedSource<Index> second, Arg<bool> checkSeriesOnly) => Method<bool>([(Arg<Index>)first, (Arg<Index>)second, checkSeriesOnly]);
    }

    /// <summary>Represents event arguments for 3D chart legend click.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DLegendClickEventArgs")]
    public sealed class Chart3DLegendClickEventArgs : JsObject
    {
        /// <summary>Defines the legend fill color.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the shape of the legend clicked.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>Defines the legend text.</summary>
        public Property<string> LegendText => Property<string>();

        /// <summary>Defines the series for the legend clicked.</summary>
        public Chart3DSeries Series => LiveObject<Chart3DSeries>();

        /// <summary>Defines the series for the legend clicked.</summary>
        public ReadOnly<Chart3DSeries> SeriesSource => ReadOnly<Chart3DSeries>(name: "series");
    }

    /// <summary>Represents event arguments for 3D legend rendering.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DLegendRenderEventArgs")]
    public sealed class Chart3DLegendRenderEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the legend render.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the legend fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the legend shape.</summary>
        public Property<FusionStockChartLegendShape> Shape => Property<FusionStockChartLegendShape>();

        /// <summary>Defines the legend text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class Chart3DLegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DLegendSettingsModel")]
    public sealed class Chart3DLegendSettingsModel : JsObject
    {
        /// <summary>Legend in chart can be aligned as follows: Near: Aligns the legend to the left of the chart.</summary>
        public Property<FusionStockChartAlignment> Alignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>The background color of the legend that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options to customize the border of the legend.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Options to customize left, right, top and bottom padding for legend container of the chart.</summary>
        public ContainerPaddingModel ContainerPadding => LiveObject<ContainerPaddingModel>(optional: true);

        /// <summary>Description for legends.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>If set to true, the series get highlighted, while hovering the legend.</summary>
        public Property<bool> EnableHighlight => Property<bool>(optional: true);

        /// <summary>If set to true, legend will be visible using pages.</summary>
        public Property<bool> EnablePages => Property<bool>(optional: true);

        /// <summary>The height of the legend in pixels.</summary>
        public Property<string?> Height => Property<string?>(optional: true);

        /// <summary>If isInversed set to true, then it inverses legend item content (image and text).</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Option to customize the padding between legend items.</summary>
        public Property<double?> ItemPadding => Property<double?>(optional: true);

        /// <summary>Specifies the location of the legend, relative to the chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>Options to customize left, right, top and bottom margins of the chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Maximum label width for the legend text.</summary>
        public Property<double?> MaximumLabelWidth => Property<double?>(optional: true);

        /// <summary>maximum width for the legend title.</summary>
        public Property<double> MaximumTitleWidth => Property<double>(optional: true);

        /// <summary>Mode of legend items.</summary>
        public Property<FusionStockChartChart3DLegendMode> Mode => Property<FusionStockChartChart3DLegendMode>(optional: true);

        /// <summary>Opacity of the legend.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Option to customize the padding around the legend items.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Position of the legend in the chart.</summary>
        public Property<FusionStockChartLegendPosition> Position => Property<FusionStockChartLegendPosition>(optional: true);

        /// <summary>If reverse is set to true, it reverses the order of legend items.</summary>
        public Property<bool> Reverse => Property<bool>(optional: true);

        /// <summary>Shape height of the legend in pixels.</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Padding between the legend shape and text.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Shape width of the legend in pixels.</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>TabIndex value for the legend.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Defines the text overflow behavior to employ when the individual legend text overflows Clip - Specifies the text is clipped and not accessible.</summary>
        public Property<FusionStockChartLabelOverflow> TextOverflow => Property<FusionStockChartLabelOverflow>(optional: true);

        /// <summary>Options to customize the legend text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the text wrap behavior to employ when the individual legend text overflows Normal - Specifies to break words only at allowed break points.</summary>
        public Property<FusionStockChartTextWrap> TextWrap => Property<FusionStockChartTextWrap>(optional: true);

        /// <summary>Title for legends.</summary>
        public Property<string?> Title => Property<string?>(optional: true);

        /// <summary>legend title position.</summary>
        public Property<FusionStockChartLegendTitlePosition> TitlePosition => Property<FusionStockChartLegendTitlePosition>(optional: true);

        /// <summary>Options to customize the legend title.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>If set to true, series visibility collapses based on the legend visibility.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>If set to true, the legend will be displayed for the chart.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>The width of the legend in pixels.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>Interface for event argument objects representing the "3D loaded" event in a 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DLoadedEventArgs")]
    public sealed class Chart3DLoadedEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the chart instance.</summary>
        public Chart3D Chart => LiveObject<Chart3D>();

        /// <summary>Defines the theme in which the chart renders.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>(optional: true);

        /// <summary>Defines the chart instance.</summary>
        public ReadOnly<Chart3D> ChartSource => ReadOnly<Chart3D>(name: "chart");
    }

    /// <summary>Represents event arguments for 3D point interactions.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DPointEventArgs")]
    public sealed class Chart3DPointEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the point where the mouse hovered or clicked.</summary>
        public Chart3DPoint Point => LiveObject<Chart3DPoint>();

        /// <summary>Defines the point index where the mouse hovered or clicked.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>Defines the series where the mouse hovered or clicked.</summary>
        public Chart3DSeriesModel Series => LiveObject<Chart3DSeriesModel>();

        /// <summary>Defines the series index where the mouse hovered or clicked.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Specifies the current mouse X-coordinate.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Specifies the current mouse Y-coordinate.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Defines the point where the mouse hovered or clicked.</summary>
        public ReadOnly<Chart3DPoint> PointSource => ReadOnly<Chart3DPoint>(name: "point");
    }

    /// <summary>Represents event arguments for 3D chart printing.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DPointRenderEventArgs")]
    public sealed class Chart3DPointRenderEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the point render.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the point fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the point.</summary>
        public Chart3DPoint Point => LiveObject<Chart3DPoint>();

        /// <summary>Defines the series for the point.</summary>
        public Chart3DSeries Series => LiveObject<Chart3DSeries>();

        /// <summary>Defines the point.</summary>
        public ReadOnly<Chart3DPoint> PointSource => ReadOnly<Chart3DPoint>(name: "point");

        /// <summary>Defines the series for the point.</summary>
        public ReadOnly<Chart3DSeries> SeriesSource => ReadOnly<Chart3DSeries>(name: "series");
    }

    /// <summary>Represents event arguments for 3D chart resize.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DResizeEventArgs")]
    public sealed class Chart3DResizeEventArgs : JsObject
    {
        /// <summary>Defines the 3D chart instance.</summary>
        public Chart3D Chart => LiveObject<Chart3D>();

        /// <summary>Specifies the current size of the 3D chart.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Specifies the previous size of the 3D chart.</summary>
        public Size PreviousSize => LiveObject<Size>();

        /// <summary>Defines the 3D chart instance.</summary>
        public ReadOnly<Chart3D> ChartSource => ReadOnly<Chart3D>(name: "chart");

        /// <summary>Specifies the current size of the 3D chart.</summary>
        public ReadOnly<Size> CurrentSizeSource => ReadOnly<Size>(name: "currentSize");

        /// <summary>Specifies the previous size of the 3D chart.</summary>
        public ReadOnly<Size> PreviousSizeSource => ReadOnly<Size>(name: "previousSize");
    }

    /// <summary>Interface for a class Chart3DRow.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DRowModel")]
    public sealed class Chart3DRowModel : JsObject
    {
        /// <summary>The height of the row as a string accept input both as '100px' and '100%'.</summary>
        public Property<string> Height => Property<string>(optional: true);
    }

    /// <summary>The Selection module handles the selection for chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Selection3D")]
    public sealed class Selection3D : JsObject
    {
        /// <summary>Calculates the selected elements based on the provided target element and event type.</summary>
        public void CalculateSelectedElements(TypedSource<HTMLElement> targetElement, Arg<string> eventType) => Method([(Arg<HTMLElement>)targetElement, eventType]);

        /// <summary>Checks the selection status of specified chart elements and updates their appearance.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<double> series, Arg<string> legendStrokeColor) => Method([(Arg<ElementObject>)element, className, visibility, series, legendStrokeColor]);

        /// <summary>Checks the selection status of specified chart elements and updates their appearance.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<double> series) => Method([(Arg<ElementObject>)element, className, visibility, series]);

        /// <summary>Checks the selection status of specified chart elements and updates their appearance.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility) => Method([(Arg<ElementObject>)element, className, visibility]);

        /// <summary>Handles the cluster selection process in the Chart3D.</summary>
        public void ClusterSelection(TypedSource<Chart3D> chart, TypedSource<Index> index) => Method([(Arg<Chart3D>)chart, (Arg<Index>)index]);

        /// <summary>Generates the style for the series.</summary>
        public MethodResult<string> GenerateStyle<TRow>(Arg<FusionStockChartChart3DSeriesModel<TRow>> series) => Method<string>([series]);

        /// <summary>This method is responsible for obtaining the clustered elements in the Chart3D related to the specified data index.</summary>
        public LiveObjects<ElementObject> GetClusterElements(TypedSource<Chart3D> chart, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart3D>)chart, (Arg<Index>)index]);

        /// <summary>Retrieves the elements in the Chart3D associated with the specified data index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Chart3D> chart, TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Chart3D>)chart, (Arg<Index>)index]);

        /// <summary>Gets the CSS class name associated with the selection for a specific chart element.</summary>
        public MethodResult<string> GetSelectionClass(Arg<string> id) => Method<string>([id]);

        /// <summary>Highlights the series elements based on the specified target element and event type.</summary>
        public void HighlightChart(TypedSource<ElementObject> target, Arg<string> eventType) => Method([(Arg<ElementObject>)target, eventType]);

        /// <summary>Method to select the point and series.</summary>
        public void InvokeSelection(TypedSource<Chart3D> chart) => Method([(Arg<Chart3D>)chart]);

        /// <summary>Checks whether the specified element is already selected in the Chart3D.</summary>
        public MethodResult<bool> IsAlreadySelected(TypedSource<ElementObject> targetElem, Arg<string> eventType, TypedSource<Index?> index) => Method<bool>([(Arg<ElementObject>)targetElem, eventType, (Arg<Index?>)index]);

        /// <summary>Checks whether the specified element is already selected in the Chart3D.</summary>
        public MethodResult<bool> IsAlreadySelected(TypedSource<ElementObject> targetElem, Arg<string> eventType) => Method<bool>([(Arg<ElementObject>)targetElem, eventType]);

        /// <summary>Handles the selection in the legend for the 3D chart.</summary>
        public void LegendSelection(TypedSource<Chart3D> chart, Arg<double> series, TypedSource<ElementObject> targetElement, Arg<string> eventType) => Method([(Arg<Chart3D>)chart, series, (Arg<ElementObject>)targetElement, eventType]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<AccumulationChart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<AccumulationChart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart3D>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<CircularChart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<CircularChart3D>)chart, color, index, patternName, opacity]);

        /// <summary>Performs selection based on the provided index, chart, and optional element.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart3D> chart, TypedSource<ElementObject?> element) => Method([(Arg<Index>)index, (Arg<Chart3D>)chart, (Arg<ElementObject?>)element]);

        /// <summary>Performs selection based on the provided index, chart, and optional element.</summary>
        public void PerformSelection(TypedSource<Index> index, TypedSource<Chart3D> chart) => Method([(Arg<Index>)index, (Arg<Chart3D>)chart]);

        /// <summary>Redraws the selection in the 3D chart.</summary>
        public void RedrawSelection(TypedSource<Chart3D> chart, Arg<FusionStockChartChart3DSelectionMode> oldMode, Arg<bool> chartRedraw) => Method([(Arg<Chart3D>)chart, oldMode, chartRedraw]);

        /// <summary>Redraws the selection in the 3D chart.</summary>
        public void RedrawSelection(TypedSource<Chart3D> chart, Arg<FusionStockChartChart3DSelectionMode> oldMode) => Method([(Arg<Chart3D>)chart, oldMode]);

        /// <summary>Handles the completion of a selection process in the Chart3D.</summary>
        public void SelectionComplete(TypedSource<Chart3D> chart, TypedSource<Index> index, Arg<FusionStockChartChart3DSelectionMode> selectionMode) => Method([(Arg<Chart3D>)chart, (Arg<Index>)index, selectionMode]);

        /// <summary>Mirrors EJ2's seriesIndex.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Compares two Index objects for equality.</summary>
        public MethodResult<bool> ToEquals(TypedSource<Index> first, TypedSource<Index> second, Arg<bool> checkSeriesOnly) => Method<bool>([(Arg<Index>)first, (Arg<Index>)second, checkSeriesOnly]);
    }

    /// <summary>Represents event arguments for the completion of 3D selection.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DSelectionCompleteEventArgs")]
    public sealed class Chart3DSelectionCompleteEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Reference to the 3D chart instance.</summary>
        public Chart3D Chart => LiveObject<Chart3D>();

        /// <summary>Reference to the 3D chart instance.</summary>
        public ReadOnly<Chart3D> ChartSource => ReadOnly<Chart3D>(name: "chart");
    }

    /// <summary>Interface for a class Chart3DSeries.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DSeriesModel")]
    public sealed class Chart3DSeriesModel : JsObject
    {
        /// <summary>Options to customizing animation for the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>Defines the shape of the data in a column and bar chart.</summary>
        public Property<FusionStockChartShapeType> ColumnFacet => Property<FusionStockChartShapeType>(optional: true);

        /// <summary>To render the column series points with particular column spacing.</summary>
        public Property<double> ColumnSpacing => Property<double>(optional: true);

        /// <summary>Render the column series points with a particular column width.</summary>
        public Property<double?> ColumnWidth => Property<double?>(optional: true);

        /// <summary>The data label for the series.</summary>
        public Chart3DDataLabelSettingsModel DataLabel => LiveObject<Chart3DDataLabelSettingsModel>(optional: true);

        /// <summary>Specifies the data source for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>options to customize the empty points in series.</summary>
        public Chart3DEmptyPointSettingsModel EmptyPointSettings => LiveObject<Chart3DEmptyPointSettingsModel>(optional: true);

        /// <summary>Enable tooltip for the chart series.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>The fill color for the series, which can accept values in hex or rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Defines the name that specifies the chart series are mutually exclusive and can be overlaid.</summary>
        public Property<string> GroupName => Property<string>(optional: true);

        /// <summary>The URL for the Image that is to be displayed as a Legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>(optional: true);

        /// <summary>The shape of the legend.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>(optional: true);

        /// <summary>The name of the series as displayed in the legend.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>The opacity of the series.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>The DataSource field that contains the point colors.</summary>
        public Property<string> PointColorMapping => Property<string>(optional: true);

        /// <summary>Specifies a query to select data from the DataSource.</summary>
        public Query Query => LiveObject<Query>(optional: true);

        /// <summary>The DataSource field that contains the size value of y.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>This property allows grouping series in stacked column / bar charts.</summary>
        public Property<string> StackingGroup => Property<string>(optional: true);

        /// <summary>Format of the tooltip content.</summary>
        public Property<string> TooltipFormat => Property<string>(optional: true);

        /// <summary>The data source field that contains the tooltip value.</summary>
        public Property<string> TooltipMappingName => Property<string>(optional: true);

        /// <summary>Specifies the type of the series in the 3D chart.</summary>
        public Property<FusionStockChartChart3DSeriesType> Type => Property<FusionStockChartChart3DSeriesType>(optional: true);

        /// <summary>Specifies the visibility of series.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>The name of the horizontal axis associated with the series.</summary>
        public Property<string?> XAxisName => Property<string?>(optional: true);

        /// <summary>The DataSource field that contains the x value.</summary>
        public Property<string> XName => Property<string>(optional: true);

        /// <summary>The name of the vertical axis associated with the series.</summary>
        public Property<string?> YAxisName => Property<string?>(optional: true);

        /// <summary>The DataSource field that contains the y value.</summary>
        public Property<string> YName => Property<string>(optional: true);

        /// <summary>The data label for the series.</summary>
        public ReadOnly<Chart3DDataLabelSettingsModel?> DataLabelSource => ReadOnly<Chart3DDataLabelSettingsModel?>(name: "dataLabel", optional: true);
    }

    /// <summary>Interface for event argument objects representing the rendering of a 3D series in a chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DSeriesRenderEventArgs")]
    public sealed class Chart3DSeriesRenderEventArgs : JsObject
    {
        /// <summary>Defines the current series data source.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Defines the current series fill.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the series that is getting rendered.</summary>
        public Chart3DSeries Series => LiveObject<Chart3DSeries>();

        /// <summary>Defines the series that is getting rendered.</summary>
        public ReadOnly<Chart3DSeries> SeriesSource => ReadOnly<Chart3DSeries>(name: "series");
    }

    /// <summary>Interface for a class TitleSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TitleSettingsModel")]
    public sealed class TitleSettingsModelObject : JsObject
    {
        /// <summary>Background of the title border.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options to customize the border of the chart title.</summary>
        public TitleBorderModelObject Border => LiveObject<TitleBorderModelObject>(optional: true);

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

        /// <summary>Defines the position for the chart title.</summary>
        public Property<FusionStockChartTitlePosition> Position => Property<FusionStockChartTitlePosition>(optional: true);

        /// <summary>Font size for the text.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>text alignment.</summary>
        public Property<FusionStockChartAlignment> TextAlignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>Specifies the chart title text overflow.</summary>
        public Property<FusionStockChartTextOverflow> TextOverflow => Property<FusionStockChartTextOverflow>(optional: true);

        /// <summary>Defines the X coordinate for the chart title.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Defines the Y coordinate for the chart title.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Represents the arguments for the 3D text rendering event in a chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DTextRenderEventArgs")]
    public sealed class Chart3DTextRenderEventArgs : JsObject
    {
        /// <summary>Defines the data label border.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Specifies whether to cancel the text render.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the data label color.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Defines the point information for the data label.</summary>
        public Chart3DPoint Point => LiveObject<Chart3DPoint>();

        /// <summary>Defines the series information for the data label.</summary>
        public Chart3DSeriesModel Series => LiveObject<Chart3DSeriesModel>();

        /// <summary>Defines the data label template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Defines the text for the data label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines data label text style.</summary>
        public Chart3DTextFontModel TextStyle => LiveObject<Chart3DTextFontModel>();

        /// <summary>Defines the point information for the data label.</summary>
        public ReadOnly<Chart3DPoint> PointSource => ReadOnly<Chart3DPoint>(name: "point");
    }

    /// <summary>Interface for a class Chart3DTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DTooltipSettingsModel")]
    public sealed class Chart3DTooltipSettingsModel : JsObject
    {
        /// <summary>Options for customizing the tooltip borders.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Duration for the Tooltip animation.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>If set to true, enables the tooltip for the data points.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>If set to true, tooltip will animate while moving from one point to another.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>If set to true, enables the marker in the chart tooltip.</summary>
        public Property<bool> EnableMarker => Property<bool>(optional: true);

        /// <summary>To wrap the tooltip long text based on available space.</summary>
        public Property<bool> EnableTextWrap => Property<bool>(optional: true);

        /// <summary>Duration of the fade-out animation for hiding the Tooltip.</summary>
        public Property<double> FadeOutDuration => Property<double>(optional: true);

        /// <summary>Fade Out duration for the Tooltip hide.</summary>
        public Property<FusionStockChartChart3DFadeOutMode> FadeOutMode => Property<FusionStockChartChart3DFadeOutMode>(optional: true);

        /// <summary>The fill color of the tooltip, specified as a valid CSS color string in hex or rgba format.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>The format for customizing the tooltip content.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>The header text for the tooltip.</summary>
        public Property<string?> Header => Property<string?>(optional: true);

        /// <summary>Specifies the location of the tooltip, relative to the chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>The opacity of the tooltip, expressed as a numerical value.</summary>
        public Property<double?> Opacity => Property<double?>(optional: true);

        /// <summary>A custom template used to format the Tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Options for customizing the tooltip text appearance.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>The Tooltip module is used to render the tooltip for chart series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Tooltip3D")]
    public sealed class Tooltip3D : JsObject
    {
        /// <summary>Mirrors EJ2's chart3D.</summary>
        public Chart3D Chart3D => LiveObject<Chart3D>();

        /// <summary>Mirrors EJ2's commonXvalues.</summary>
        public Property<IReadOnlyList<double>> CommonXvalues => Property<IReadOnlyList<double>>();

        /// <summary>Mirrors EJ2's createElement.</summary>
        public HTMLDivElement CreateElement() => ReturnedObject<HTMLDivElement>();

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds, Arg<bool> crosshairEnabled) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds, crosshairEnabled]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<AccumulationChart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<AccumulationChart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<AccPoints> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<AccPoints>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Chart3DPoint> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Chart3DPoint>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's createTooltip.</summary>
        public void CreateTooltip(TypedSource<Chart3D> chart, Arg<bool> isFirst, TypedSource<ChartLocation> location, TypedSource<ChartLocation> clipLocation, TypedSource<Points> point, Arg<IReadOnlyList<FusionStockChartChartShape>> shapes, Arg<double> offset, TypedSource<Rect> bounds) => Method([(Arg<Chart3D>)chart, isFirst, (Arg<ChartLocation>)location, (Arg<ChartLocation>)clipLocation, (Arg<Points>)point, shapes, offset, (Arg<Rect>)bounds]);

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's elementSize.</summary>
        public Size ElementSize => LiveObject<Size>();

        /// <summary>Mirrors EJ2's formattedText.</summary>
        public Property<IReadOnlyList<string>> FormattedText => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's getClosestX.</summary>
        public PointData GetClosestX(TypedSource<Chart> chart, TypedSource<SeriesObject> series, Arg<IReadOnlyList<double>> xvalues) => ReturnedObject<PointData>([(Arg<Chart>)chart, (Arg<SeriesObject>)series, xvalues]);

        /// <summary>Mirrors EJ2's getClosestX.</summary>
        public PointData GetClosestX(TypedSource<Chart> chart, TypedSource<SeriesObject> series) => ReturnedObject<PointData>([(Arg<Chart>)chart, (Arg<SeriesObject>)series]);

        /// <summary>Mirrors EJ2's getElement.</summary>
        public HTMLElement GetElement(Arg<string> id) => ReturnedObject<HTMLElement>([id]);

        /// <summary>Mirrors EJ2's header.</summary>
        public Property<string> Header => Property<string>();

        /// <summary>Mirrors EJ2's headerText.</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<AccumulationSeries> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<AccumulationSeries>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<Chart3DSeries> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<Chart3DSeries>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoint.</summary>
        public void HighlightPoint(TypedSource<SeriesObject> series, Arg<int> pointIndex, Arg<bool> highlight) => Method([(Arg<SeriesObject>)series, pointIndex, highlight]);

        /// <summary>Mirrors EJ2's highlightPoints.</summary>
        public void HighlightPoints() => Method();

        /// <summary>Mirrors EJ2's insideRegion.</summary>
        public Property<bool> InsideRegion => Property<bool>();

        /// <summary>Mirrors EJ2's inverted.</summary>
        public Property<bool> Inverted => Property<bool>();

        /// <summary>Mirrors EJ2's isRemove.</summary>
        public Property<bool> IsRemove => Property<bool>();

        /// <summary>Mirrors EJ2's isSelected.</summary>
        public MethodResult<bool> IsSelected(TypedSource<Chart> chart) => Method<bool>([(Arg<Chart>)chart]);

        /// <summary>Mirrors EJ2's lierIndex.</summary>
        public Property<int> LierIndex => Property<int>();

        /// <summary>Handles the mouse move event for the 3D chart.</summary>
        public void MouseMoveHandler(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<AccPointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<AccPointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<Point3D> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<Point3D>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<PointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart, Arg<bool> enable3D) => Method<bool>([(Arg<PointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart, enable3D]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<AccPointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<AccPointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<Point3D> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<Point3D>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's pushData.</summary>
        public MethodResult<bool> PushData(TypedSource<PointData> data, Arg<bool> isFirst, TypedSource<HTMLDivElement> tooltipDiv, Arg<bool> isChart) => Method<bool>([(Arg<PointData>)data, isFirst, (Arg<HTMLDivElement>)tooltipDiv, isChart]);

        /// <summary>Mirrors EJ2's removeHighlight.</summary>
        public void RemoveHighlight() => Method();

        /// <summary>Mirrors EJ2's removeText.</summary>
        public void RemoveText() => Method();

        /// <summary>To create Tooltip styles for series.</summary>
        public void SeriesStyles() => Method();

        /// <summary>Mirrors EJ2's stopAnimation.</summary>
        public void StopAnimation() => Method();

        /// <summary>Mirrors EJ2's svgTooltip.</summary>
        public SvgBaseTooltip SvgTooltip => LiveObject<SvgBaseTooltip>();

        /// <summary>Mirrors EJ2's text.</summary>
        public Property<IReadOnlyList<string>> Text => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's textElements.</summary>
        public LiveObjects<ElementObject> TextElements => LiveObjects<ElementObject>();

        /// <summary>Mirrors EJ2's textStyle.</summary>
        public FontModel TextStyle => LiveObject<FontModel>();

        /// <summary>Mirrors EJ2's toolTipInterval.</summary>
        public Property<double> ToolTipInterval => Property<double>();

        /// <summary>Handles the tooltip display for the 3D chart.</summary>
        public void Tooltip(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

        /// <summary>Mirrors EJ2's chart3D.</summary>
        public ReadOnly<Chart3D> Chart3DSource => ReadOnly<Chart3D>(name: "chart3D");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's elementSize.</summary>
        public ReadOnly<Size> ElementSizeSource => ReadOnly<Size>(name: "elementSize");
    }

    /// <summary>Represents the arguments for 3D tooltip rendering event.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DTooltipRenderEventArgs")]
    public sealed class Chart3DTooltipRenderEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the tooltip render.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the point information for the tooltip.</summary>
        public Chart3DPointInformation Data => LiveObject<Chart3DPointInformation>(optional: true);

        /// <summary>Defines the header text for the tooltip.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>Defines the tooltip template.</summary>
        public Property<string> Template => Property<string>(optional: true);

        /// <summary>Specifies collections of tooltip text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines tooltip text style.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface representing the arguments passed to an event that occurs after exporting data.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DAfterExportEventArgs")]
    public sealed class CircularChart3DAfterExportEventArgs : JsObject
    {
        /// <summary>Specifies the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>The data URL generated after exporting.</summary>
        public Property<string> DataUrl => Property<string>();
    }

    /// <summary>Represents event arguments for circular 3D chart export.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DExportEventArgs")]
    public sealed class CircularChart3DExportEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>The height of the exported chart.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>The width of the exported chart.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Represents the arguments for the circular 3D print event in a chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DPrintEventArgs")]
    public sealed class CircularChart3DPrintEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the HTML content to be printed.</summary>
        public ElementObject HtmlContent => LiveObject<ElementObject>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the HTML content to be printed.</summary>
        public ReadOnly<ElementObject> HtmlContentSource => ReadOnly<ElementObject>(name: "htmlContent");
    }

    /// <summary>Represents event arguments for the before resize event in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DBeforeResizeEventArgs")]
    public sealed class CircularChart3DBeforeResizeEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the resize event.</summary>
        public Property<bool> Cancel => Property<bool>();
    }

    /// <summary>Represents event arguments for mouse interactions in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DMouseEventArgs")]
    public sealed class CircularChart3DMouseEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the target element ID related to the mouse event.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines the x-coordinate of the mouse pointer during the event.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the y-coordinate of the mouse pointer during the event.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>The 'CircularChartDataLabel3D' module used to render dataLabel in circular 3D charts.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChartDataLabel3D")]
    public sealed class CircularChartDataLabel3D : JsObject
    {
    }

    /// <summary>The CircularChartExport3DModule module is used to print and export the rendered chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChartExport3D")]
    public sealed class CircularChartExport3D : JsObject
    {
        /// <summary>Export the circular 3D chart on the page to PNG, JPEG, or SVG format.</summary>
        public void Export(Arg<FusionStockChartExportType> type, Arg<string> fileName) => Method([type, fileName]);

        /// <summary>Export the circular 3D chart on the page to a PDF document.</summary>
        public void PdfExport(Arg<string> fileName, Arg<FusionStockChartPdfPageOrientation> orientation) => Method([fileName, orientation]);

        /// <summary>Export the circular 3D chart on the page to a PDF document.</summary>
        public void PdfExport(Arg<string> fileName) => Method([fileName]);
    }

    /// <summary>The CircularChart3DHighlight module handles highlighting for the Circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChartHighlight3D")]
    public sealed class CircularChartHighlight3D : JsObject
    {
        /// <summary>Calculates and processes selected elements based on the specified circular 3D chart instance, target element, and event type.</summary>
        public void CalculateSelectedElements(TypedSource<CircularChart3D> circular3D, TypedSource<ElementObject> targetElement, Arg<string> eventType) => Method([(Arg<CircularChart3D>)circular3D, (Arg<ElementObject>)targetElement, eventType]);

        /// <summary>Checks for selection elements based on the specified style class name, visibility, and other parameters.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<double> point) => Method([(Arg<ElementObject>)element, className, visibility, point]);

        /// <summary>Checks for selection elements based on the specified style class name, visibility, and other parameters.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility) => Method([(Arg<ElementObject>)element, className, visibility]);

        /// <summary>Gets series point elements based on the specified series and point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Index>)index]);

        /// <summary>Invokes the highlight style to highlight the point and series in the circular 3D chart.</summary>
        public void InvokeHighlight(TypedSource<CircularChart3D> circular3D) => Method([(Arg<CircularChart3D>)circular3D]);

        /// <summary>Invoke selection by creating selection style for rendered chart.</summary>
        public void InvokeSelection(TypedSource<CircularChart3D> circular3D) => Method([(Arg<CircularChart3D>)circular3D]);

        /// <summary>Handles legend item selection in the specified circular 3D chart based on the target element and event type.</summary>
        public void LegendSelection(TypedSource<CircularChart3D> chart, TypedSource<ElementObject> targetElement, Arg<string> eventType) => Method([(Arg<CircularChart3D>)chart, (Arg<ElementObject>)targetElement, eventType]);

        /// <summary>Handles mouse click events on the specified circular 3D instance instance.</summary>
        public void MouseClick(TypedSource<CircularChart3D> circular3D, TypedSource<EventObject> @event) => Method([(Arg<CircularChart3D>)circular3D, (Arg<EventObject>)@event]);

        /// <summary>Handles the mouse move event in the context of the circular 3D chart.</summary>
        public void MouseMove(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<AccumulationChart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<AccumulationChart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart3D>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<CircularChart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<CircularChart3D>)chart, color, index, patternName, opacity]);

        /// <summary>Redraws the selection in the specified circular 3D chart instance based on the selected data indexes.</summary>
        public void RedrawSelection(TypedSource<CircularChart3D> circular3D) => Method([(Arg<CircularChart3D>)circular3D]);
    }

    /// <summary>The CircularChartLegend3D module used to render the legend for a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChartLegend3D")]
    public sealed class CircularChartLegend3D : JsObject
    {
        /// <summary>Mirrors EJ2's chartRowCount.</summary>
        public Property<int> ChartRowCount => Property<int>();

        /// <summary>Mirrors EJ2's maxWidth.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Mirrors EJ2's totalPages.</summary>
        public Property<double> TotalPages => Property<double>();
    }

    /// <summary>The CircularChart3DSelection module handles the selection for circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChartSelection3D")]
    public sealed class CircularChartSelection3D : JsObject
    {
        /// <summary>Calculates and processes selected elements based on the specified circular 3D chart instance, target element, and event type.</summary>
        public void CalculateSelectedElements(TypedSource<CircularChart3D> circular3D, TypedSource<ElementObject> targetElement, Arg<string> eventType) => Method([(Arg<CircularChart3D>)circular3D, (Arg<ElementObject>)targetElement, eventType]);

        /// <summary>Checks for selection elements based on the specified style class name, visibility, and other parameters.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility, Arg<double> point) => Method([(Arg<ElementObject>)element, className, visibility, point]);

        /// <summary>Checks for selection elements based on the specified style class name, visibility, and other parameters.</summary>
        public void CheckSelectionElements(TypedSource<ElementObject> element, Arg<string> className, Arg<bool> visibility) => Method([(Arg<ElementObject>)element, className, visibility]);

        /// <summary>Gets series point elements based on the specified series and point index.</summary>
        public LiveObjects<ElementObject> GetElementByIndex(TypedSource<Index> index) => ReturnedObjects<ElementObject>([(Arg<Index>)index]);

        /// <summary>Gets the module name for circular 3D chart selection.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Invoke selection by creating selection style for rendered chart.</summary>
        public void InvokeSelection(TypedSource<CircularChart3D> circular3D) => Method([(Arg<CircularChart3D>)circular3D]);

        /// <summary>Handles legend item selection in the specified circular 3D chart based on the target element and event type.</summary>
        public void LegendSelection(TypedSource<CircularChart3D> chart, TypedSource<ElementObject> targetElement, Arg<string> eventType) => Method([(Arg<CircularChart3D>)chart, (Arg<ElementObject>)targetElement, eventType]);

        /// <summary>Handles mouse click events on the specified circular 3D instance instance.</summary>
        public void MouseClick(TypedSource<CircularChart3D> circular3D, TypedSource<EventObject> @event) => Method([(Arg<CircularChart3D>)circular3D, (Arg<EventObject>)@event]);

        /// <summary>Handles the mouse move event in the context of the circular 3D chart.</summary>
        public void MouseMove(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<AccumulationChart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<AccumulationChart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<Chart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<Chart3D>)chart, color, index, patternName, opacity]);

        /// <summary>To create the pattern for series/points.</summary>
        public MethodResult<string> Pattern(TypedSource<CircularChart3D> chart, Arg<string> color, Arg<int> index, Arg<FusionStockChartSelectionPattern> patternName, Arg<double> opacity) => Method<string>([(Arg<CircularChart3D>)chart, color, index, patternName, opacity]);

        /// <summary>Redraws the selection in the specified circular 3D chart instance based on the selected data indexes.</summary>
        public void RedrawSelection(TypedSource<CircularChart3D> circular3D) => Method([(Arg<CircularChart3D>)circular3D]);
    }

    /// <summary>The CircularChart3DTooltip module is used to render tooltips for a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChartTooltip3D")]
    public sealed class CircularChartTooltip3D : JsObject
    {
        /// <summary>Handles the mouse leave event for the circular 3D chart.</summary>
        public void MouseLeaveHandler() => Method();

        /// <summary>Handles the mouse move event for the circular 3D chart.</summary>
        public void MouseMoveHandler(TypedSource<EventObject> @event, TypedSource<CircularChart3D> chart) => Method([(Arg<EventObject>)@event, (Arg<CircularChart3D>)chart]);

        /// <summary>Handles the mouse up event for the circular 3D chart.</summary>
        public void MouseUpHandler(TypedSource<EventObject> @event, TypedSource<CircularChart3D> chart) => Method([(Arg<EventObject>)@event, (Arg<CircularChart3D>)chart]);
    }

    /// <summary>Represents the arguments for handling a legend click event in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DLegendClickEventArgs")]
    public sealed class CircularChart3DLegendClickEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the chart when legendClick.</summary>
        public CircularChart3D Chart => LiveObject<CircularChart3D>();

        /// <summary>Defines the current legend shape.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>Defines the current legend text.</summary>
        public Property<string> LegendText => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the list of points mapped to a legend.</summary>
        public CircularChart3DPoints Point => LiveObject<CircularChart3DPoints>();

        /// <summary>Defines the current series.</summary>
        public CircularChart3DSeries Series => LiveObject<CircularChart3DSeries>();

        /// <summary>Defines the chart when legendClick.</summary>
        public ReadOnly<CircularChart3D> ChartSource => ReadOnly<CircularChart3D>(name: "chart");
    }

    /// <summary>Represents the arguments for rendering the legend in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DLegendRenderEventArgs")]
    public sealed class CircularChart3DLegendRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current legend fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current legend shape.</summary>
        public Property<FusionStockChartLegendShape> Shape => Property<FusionStockChartLegendShape>();

        /// <summary>Defines the current legend text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class CircularChart3DLegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DLegendSettingsModel")]
    public sealed class CircularChart3DLegendSettingsModel : JsObject
    {
        /// <summary>Legend in chart can be aligned as follows: Near: Aligns the legend to the left of the chart.</summary>
        public Property<FusionStockChartAlignment> Alignment => Property<FusionStockChartAlignment>(optional: true);

        /// <summary>The background color of the legend that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options to customize the border of the legend.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Options to customize left, right, top and bottom padding for legend container of the chart.</summary>
        public ContainerPaddingModel ContainerPadding => LiveObject<ContainerPaddingModel>(optional: true);

        /// <summary>Description for legends.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>If set to true, the series get highlighted, while hovering the legend.</summary>
        public Property<bool> EnableHighlight => Property<bool>(optional: true);

        /// <summary>If set to true, legend will be visible using pages.</summary>
        public Property<bool> EnablePages => Property<bool>(optional: true);

        /// <summary>The height of the legend in pixels.</summary>
        public Property<string?> Height => Property<string?>(optional: true);

        /// <summary>If isInversed set to true, then it inverses legend item content (image and text).</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Option to customize the padding between legend items.</summary>
        public Property<double?> ItemPadding => Property<double?>(optional: true);

        /// <summary>Specifies the location of the legend, relative to the chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>Options to customize left, right, top and bottom margins of the chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Minimum label width for the legend text.</summary>
        public Property<double?> MaximumLabelWidth => Property<double?>(optional: true);

        /// <summary>Maximum width for the legend title.</summary>
        public Property<double> MaximumTitleWidth => Property<double>(optional: true);

        /// <summary>Opacity of the legend.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Option to customize the padding around the legend items.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Position of the legend in the chart.</summary>
        public Property<FusionStockChartLegendPosition> Position => Property<FusionStockChartLegendPosition>(optional: true);

        /// <summary>If reverse is set to true, it reverses the order of legend items.</summary>
        public Property<bool> Reverse => Property<bool>(optional: true);

        /// <summary>Shape height of the legend in pixels.</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Padding between the legend shape and text.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Shape width of the legend in pixels.</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>TabIndex value for the legend.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Defines the text overflow behavior to employ when the individual legend text overflows Clip: Specifies the text is clipped and not accessible.</summary>
        public Property<FusionStockChartLabelOverflow> TextOverflow => Property<FusionStockChartLabelOverflow>(optional: true);

        /// <summary>Options to customize the legend text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Defines the text wrap behavior to employ when the individual legend text overflows.</summary>
        public Property<FusionStockChartTextWrap> TextWrap => Property<FusionStockChartTextWrap>(optional: true);

        /// <summary>Title for legends.</summary>
        public Property<string?> Title => Property<string?>(optional: true);

        /// <summary>Legend title position.</summary>
        public Property<FusionStockChartLegendTitlePosition> TitlePosition => Property<FusionStockChartLegendTitlePosition>(optional: true);

        /// <summary>Options to customize the legend title.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>If set to true, series visibility collapses based on the legend visibility.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>If set to true, the legend will be displayed for the chart.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>The width of the legend in pixels.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>Circular 3D chart load or loaded event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DLoadedEventArgs")]
    public sealed class CircularChart3DLoadedEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the circular 3D chart instance.</summary>
        public CircularChart3D Chart => LiveObject<CircularChart3D>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Theme for the circular 3D chart.</summary>
        public Property<FusionStockChartAccumulationTheme> Theme => Property<FusionStockChartAccumulationTheme>(optional: true);

        /// <summary>Defines the circular 3D chart instance.</summary>
        public ReadOnly<CircularChart3D> ChartSource => ReadOnly<CircularChart3D>(name: "chart");
    }

    /// <summary>Represents event arguments for points in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DPointEventArgs")]
    public sealed class CircularChart3DPointEventArgs : JsObject
    {
        /// <summary>Defines the current instance of the circular 3D chart.</summary>
        public CircularChart3D Chart => LiveObject<CircularChart3D>();

        /// <summary>Defines the x-coordinate of the mouse pointer in the window's page coordinates.</summary>
        public Property<double> PageX => Property<double>(optional: true);

        /// <summary>Defines the y-coordinate of the mouse pointer in the window's page coordinates.</summary>
        public Property<double> PageY => Property<double>(optional: true);

        /// <summary>Defines the current data point.</summary>
        public CircularChart3DPoints Point => LiveObject<CircularChart3DPoints>();

        /// <summary>Defines the index of the data point.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>Defines the current series associated with the point.</summary>
        public CircularChart3DSeriesModel Series => LiveObject<CircularChart3DSeriesModel>();

        /// <summary>Defines the index of the series.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Defines the x-coordinate of the mouse pointer during the event.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the x-coordinate of the mouse pointer during the event.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Defines the current instance of the circular 3D chart.</summary>
        public ReadOnly<CircularChart3D> ChartSource => ReadOnly<CircularChart3D>(name: "chart");
    }

    /// <summary>Circular 3D chart PointRender event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DPointRenderEventArgs")]
    public sealed class CircularChart3DPointRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current point fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current point.</summary>
        public CircularChart3DPoints Point => LiveObject<CircularChart3DPoints>();

        /// <summary>Defines the current series of the point.</summary>
        public CircularChart3DSeries Series => LiveObject<CircularChart3DSeries>();
    }

    /// <summary>Represents event arguments for the resize event in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DResizeEventArgs")]
    public sealed class CircularChart3DResizeEventArgs : JsObject
    {
        /// <summary>Defines the circular 3D chart instance.</summary>
        public CircularChart3D Chart => LiveObject<CircularChart3D>();

        /// <summary>Defines the current size of the circular 3D chart.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Defines the previous size of the circular 3D chart.</summary>
        public Size PreviousSize => LiveObject<Size>();

        /// <summary>Defines the circular 3D chart instance.</summary>
        public ReadOnly<CircularChart3D> ChartSource => ReadOnly<CircularChart3D>(name: "chart");

        /// <summary>Defines the current size of the circular 3D chart.</summary>
        public ReadOnly<Size> CurrentSizeSource => ReadOnly<Size>(name: "currentSize");

        /// <summary>Defines the previous size of the circular 3D chart.</summary>
        public ReadOnly<Size> PreviousSizeSource => ReadOnly<Size>(name: "previousSize");
    }

    /// <summary>Represents the arguments for the completion of a selection in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DSelectionCompleteEventArgs")]
    public sealed class CircularChart3DSelectionCompleteEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class CircularChart3DSeries.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DSeriesModel")]
    public sealed class CircularChart3DSeriesModel : JsObject
    {
        /// <summary>Options for customizing the animation of the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>The data label settings for the circular 3D series.</summary>
        public CircularChart3DDataLabelSettingsModel DataLabel => LiveObject<CircularChart3DDataLabelSettingsModel>(optional: true);

        /// <summary>Specifies the dataSource for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Options to customize the appearance of empty points in the circular 3D series.</summary>
        public CircularChart3DEmptyPointSettingsModel EmptyPointSettings => LiveObject<CircularChart3DEmptyPointSettingsModel>(optional: true);

        /// <summary>Specifies whether the tooltip is enabled or disabled for the circular 3D series.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>If set true, series points will be exploded on mouse click or touch.</summary>
        public Property<bool> Explode => Property<bool>(optional: true);

        /// <summary>If set true, all the points in the series will get exploded on load.</summary>
        public Property<bool> ExplodeAll => Property<bool>(optional: true);

        /// <summary>Index of the point to be exploded on load.</summary>
        public Property<int?> ExplodeIndex => Property<int?>(optional: true);

        /// <summary>Distance of the point from the center, which takes values in both pixels and percentage.</summary>
        public Property<string> ExplodeOffset => Property<string>(optional: true);

        /// <summary>When the innerRadius value is greater than 0 percentage, a donut will appear in the pie series.</summary>
        public Property<string> InnerRadius => Property<string>(optional: true);

        /// <summary>The URL for the image that is to be displayed as a legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>(optional: true);

        /// <summary>The shape of the legend.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>(optional: true);

        /// <summary>The name of the series as displayed in the legend.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>The opacity of the series.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Palette configuration for the points in the circular 3D series.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>The DataSource field that contains the point colors.</summary>
        public Property<string> PointColorMapping => Property<string>(optional: true);

        /// <summary>Specifies the query to select data from the dataSource.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Specifies the radius of the pie series in percentage.</summary>
        public Property<string?> Radius => Property<string?>(optional: true);

        /// <summary>The data source field that contains the tooltip value.</summary>
        public Property<string> TooltipMappingName => Property<string>(optional: true);

        /// <summary>Specifies the visibility of the series.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>The DataSource field that contains the x value.</summary>
        public Property<string> XName => Property<string>(optional: true);

        /// <summary>The DataSource field that contains the y value.</summary>
        public Property<string> YName => Property<string>(optional: true);
    }

    /// <summary>Circular 3D chart series render event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DSeriesRenderEventArgs")]
    public sealed class CircularChart3DSeriesRenderEventArgs : JsObject
    {
        /// <summary>Defines the current data object.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Defines the current series name.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current circular 3D series.</summary>
        public CircularChart3DSeries Series => LiveObject<CircularChart3DSeries>();
    }

    /// <summary>Circular 3D chart TextRender event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DTextRenderEventArgs")]
    public sealed class CircularChart3DTextRenderEventArgs : JsObject
    {
        /// <summary>Defines the current label border.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current fill color.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Defines the current font.</summary>
        public FontModel Font => LiveObject<FontModel>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current point.</summary>
        public CircularChart3DPoints Point => LiveObject<CircularChart3DPoints>();

        /// <summary>Defines the current series.</summary>
        public CircularChart3DSeriesModel Series => LiveObject<CircularChart3DSeriesModel>();

        /// <summary>Defines the current text template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Defines the current text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class CircularChart3DTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DTooltipSettingsModel")]
    public sealed class CircularChart3DTooltipSettingsModel : JsObject
    {
        /// <summary>Options for customizing the tooltip borders.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Duration for the tooltip animation.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>If set to true, enables the tooltip for the data points.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>If set to true, tooltip will animate while moving from one point to another.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>If set to true, enables the marker in the chart tooltip.</summary>
        public Property<bool> EnableMarker => Property<bool>(optional: true);

        /// <summary>To wrap the tooltip long text based on available space.</summary>
        public Property<bool> EnableTextWrap => Property<bool>(optional: true);

        /// <summary>Duration of the fade-out animation for hiding the tooltip.</summary>
        public Property<double> FadeOutDuration => Property<double>(optional: true);

        /// <summary>The fill color of the tooltip, specified as a valid CSS color string in hex or rgba format.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>The format for customizing the tooltip content.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>The header text for the tooltip.</summary>
        public Property<string?> Header => Property<string?>(optional: true);

        /// <summary>Specifies the location of the tooltip, relative to the chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>The opacity of the tooltip, expressed as a numerical value.</summary>
        public Property<double?> Opacity => Property<double?>(optional: true);

        /// <summary>A custom template used to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Options for customizing the tooltip text appearance.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Represents the arguments for rendering a tooltip in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DTooltipRenderEventArgs")]
    public sealed class CircularChart3DTooltipRenderEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the tooltip render.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the point information for the tooltip.</summary>
        public CircularChart3DPointInformation Data => LiveObject<CircularChart3DPointInformation>(optional: true);

        /// <summary>Defines the header text for the tooltip.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>Defines the current tooltip point.</summary>
        public CircularChart3DPoints Point => LiveObject<CircularChart3DPoints>();

        /// <summary>Defines the current tooltip series.</summary>
        public CircularChart3DSeries Series => LiveObject<CircularChart3DSeries>();

        /// <summary>Defines the tooltip template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Specifies a collection of tooltip text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the style for tooltip text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Represents a linear gradient configuration.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LinearGradient")]
    public sealed class LinearGradient : JsObject
    {
        /// <summary>The collection of color stops in the gradient.</summary>
        public LiveObjects<GradientColorStopModel> GradientColorStop => LiveObjects<GradientColorStopModel>();

        /// <summary>The x-coordinate of the gradient start point.</summary>
        public Property<double> X1 => Property<double>();

        /// <summary>The x-coordinate of the gradient end point.</summary>
        public Property<double> X2 => Property<double>();

        /// <summary>The y-coordinate of the gradient start point.</summary>
        public Property<double> Y1 => Property<double>();

        /// <summary>The y-coordinate of the gradient end point.</summary>
        public Property<double> Y2 => Property<double>();
    }

    /// <summary>Represents a radial gradient configuration.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RadialGradient")]
    public sealed class RadialGradient : JsObject
    {
        /// <summary>The x-coordinate of the radial gradient center.</summary>
        public Property<double> Cx => Property<double>();

        /// <summary>The y-coordinate of the radial gradient center.</summary>
        public Property<double> Cy => Property<double>();

        /// <summary>The focal x-coordinate for the radial gradient.</summary>
        public Property<double?> Fx => Property<double?>();

        /// <summary>The focal y-coordinate for the radial gradient.</summary>
        public Property<double?> Fy => Property<double?>();

        /// <summary>The collection of color stops in the gradient.</summary>
        public LiveObjects<GradientColorStopModel> GradientColorStop => LiveObjects<GradientColorStopModel>();

        /// <summary>The radius of the radial gradient.</summary>
        public Property<double> R => Property<double>();
    }

    /// <summary>Represents values related to a range.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DRangeValues")]
    public sealed class Chart3DRangeValues : JsObject
    {
        /// <summary>The change in value within the range.</summary>
        public Property<double> Delta => Property<double>();

        /// <summary>The ending value of the range.</summary>
        public Property<double> End => Property<double>();

        /// <summary>Indicates whether the range is empty.</summary>
        public Property<bool> IsEmpty => Property<bool>();

        /// <summary>The median value within the range.</summary>
        public Property<double> Median => Property<double>();

        /// <summary>The starting value of the range.</summary>
        public Property<double> Start => Property<double>();
    }

    /// <summary>Represents a 3D location with coordinates in a 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DLocation")]
    public sealed class Chart3DLocation : JsObject
    {
        /// <summary>The x-coordinate of the 3D location.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>The x-coordinate of the 3D location.</summary>
        public Property<double> Y => Property<double>(optional: true);

        /// <summary>The z-coordinate of the 3D location.</summary>
        public Property<double> Z => Property<double>(optional: true);
    }

    /// <summary>Interface for a class AccumulationDataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "AccumulationDataLabelSettingsModel")]
    public sealed class AccumulationDataLabelSettingsModel : JsObject
    {
        /// <summary>Specifies the rotation angle of the data label.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Configures the appearance of the border lines with options for width and color properties.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Options to customize the connector line in the series.</summary>
        public ConnectorModel ConnectorStyle => LiveObject<ConnectorModel>(optional: true);

        /// <summary>If set to true, the data label will be rotated according to the specified angle.</summary>
        public Property<bool> EnableRotation => Property<bool>(optional: true);

        /// <summary>The background color of the data label accepts hex and rgba values as valid CSS color strings.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Customizes the appearance of the data label text with options for font size, color, style, weight, and family.</summary>
        public FontModel Font => LiveObject<FontModel>(optional: true);

        /// <summary>Used to format the data label, accepting global string formats like C, n1, P, etc.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Use this property to limit the label width and apply wrapping or trimming.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>Specifies the data source field that contains the data label value.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Specifies the position of the data label relative to the data point.</summary>
        public Property<FusionStockChartAccumulationLabelPosition> Position => Property<FusionStockChartAccumulationLabelPosition>(optional: true);

        /// <summary>Specifies the X-axis rounded corner radius for the data label.</summary>
        public Property<double> Rx => Property<double>(optional: true);

        /// <summary>Specifies the Y-axis rounded corner radius for the data label.</summary>
        public Property<double> Ry => Property<double>(optional: true);

        /// <summary>If set to true, the data label for zero values in the series will be rendered.</summary>
        public Property<bool> ShowZero => Property<bool>(optional: true);

        /// <summary>Custom template to format the content of the data label.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the text overflow behavior for the data label when the text exceeds the bounds.</summary>
        public Property<FusionStockChartLabelOverflow> TextOverflow => Property<FusionStockChartLabelOverflow>(optional: true);

        /// <summary>Defines the text wrap behavior for the data label when it overflows the bounds.</summary>
        public Property<FusionStockChartTextWrap> TextWrap => Property<FusionStockChartTextWrap>(optional: true);

        /// <summary>If set to true, data labels for the series are render.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Chart3DDataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DDataLabelSettingsModel")]
    public sealed class Chart3DDataLabelSettingsModel : JsObject
    {
        /// <summary>Specifies angle for data label.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Option for customizing the border lines.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables rotation for data label.</summary>
        public Property<bool> EnableRotation => Property<bool>(optional: true);

        /// <summary>The background color of the data label accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Option for customizing the data label text.</summary>
        public Chart3DTextFontModel Font => LiveObject<Chart3DTextFontModel>(optional: true);

        /// <summary>Used to format the point data label that accepts any global string format like 'C', 'n1', 'P' etc.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Margin configuration for the data label.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>The DataSource field that contains the data label value.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>The opacity for the background.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the position of the data label.</summary>
        public Property<FusionStockChartChart3DDataLabelPosition> Position => Property<FusionStockChartChart3DDataLabelPosition>(optional: true);

        /// <summary>Custom template to show the data label.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>If set true, data label for series renders.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Chart3DEmptyPointSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DEmptyPointSettingsModel")]
    public sealed class Chart3DEmptyPointSettingsModel : JsObject
    {
        /// <summary>To customize the fill color of empty points.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>To customize the mode of empty points.</summary>
        public Property<FusionStockChartEmptyPointMode> Mode => Property<FusionStockChartEmptyPointMode>(optional: true);
    }

    /// <summary>Configures the columns of the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DColumn")]
    public sealed class Chart3DColumn : JsObject
    {
        /// <summary>Computes the size for a three-dimensional axis, row, or column within the 3D chart.</summary>
        public void ComputeSize(TypedSource<Chart3DAxis> axis, TypedSource<Chart3D> chart) => Method([(Arg<Chart3DAxis>)axis, (Arg<Chart3D>)chart]);

        /// <summary>The width of the column as a string accepts input both as like '100px' or '100%'.</summary>
        public Property<string> Width => Property<string>();
    }

    /// <summary>Configures the rows of the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DRow")]
    public sealed class Chart3DRow : JsObject
    {
        /// <summary>Computes the size for a three-dimensional axis, row, or column within the 3D chart.</summary>
        public void ComputeSize(TypedSource<Chart3DAxis> axis, TypedSource<Chart3D> chart) => Method([(Arg<Chart3DAxis>)axis, (Arg<Chart3D>)chart]);

        /// <summary>The height of the row as a string accept input both as '100px' and '100%'.</summary>
        public Property<string> Height => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as IBlazorTemplate.</summary>
    [Mirrors("@syncfusion/ej2-svg-base", "IBlazorTemplate")]
    public sealed class IBlazorTemplate : JsObject
    {
        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Chart3DTextFont.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DTextFontModel")]
    public sealed class Chart3DTextFontModel : JsObject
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

    /// <summary>Interface for a class Chart3DMajorGridLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DMajorGridLinesModel")]
    public sealed class Chart3DMajorGridLinesModel : JsObject
    {
        /// <summary>The color of the major grid line that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The width of the line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Chart3DMajorTickLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DMajorTickLinesModel")]
    public sealed class Chart3DMajorTickLinesModel : JsObject
    {
        /// <summary>The color of the major tick line that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The height of the ticks in pixels.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>The width of the tick lines in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Chart3DMinorGridLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DMinorGridLinesModel")]
    public sealed class Chart3DMinorGridLinesModel : JsObject
    {
        /// <summary>The color of the minor grid line that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The width of the line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Chart3DMinorTickLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DMinorTickLinesModel")]
    public sealed class Chart3DMinorTickLinesModel : JsObject
    {
        /// <summary>The color of the minor tick line that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The height of the ticks in pixels.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>The width of the tick line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Configures the axes in the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DAxis")]
    public sealed class Chart3DAxis : JsObject
    {
        /// <summary>Specifies the index of the column where the axis is associated, when the chart area is divided into multiple plot areas by using columns.</summary>
        public Property<int> ColumnIndex => Property<int>();

        /// <summary>With this property, you can request axis to calculate intervals approximately equal to your specified interval.</summary>
        public Property<double?> DesiredIntervals => Property<double?>();

        /// <summary>Specifies the position of labels at the edge of the axis.They are, None: No action will be performed.</summary>
        public Property<FusionStockChartEdgeLabelPlacement> EdgeLabelPlacement => Property<FusionStockChartEdgeLabelPlacement>();

        /// <summary>Specifies the Trim property for an axis.</summary>
        public Property<bool> EnableTrim => Property<bool>();

        /// <summary>Finds the size of labels with specified inner padding within the 3D chart.</summary>
        public MethodResult<double> FindLabelSize(Arg<double> innerPadding, TypedSource<Chart3D> chart) => Method<double>([innerPadding, (Arg<Chart3D>)chart]);

        /// <summary>Specifies the interval for an axis.</summary>
        public Property<double?> Interval => Property<double?>();

        /// <summary>Specifies the types like Years, Months, Days, Hours, Minutes, Seconds in date time axis.They are, Auto: Defines the interval of the axis based on data.</summary>
        public Property<FusionStockChartIntervalType> IntervalType => Property<FusionStockChartIntervalType>();

        /// <summary>Specifies indexed category axis.</summary>
        public Property<bool> IsIndexed => Property<bool>();

        /// <summary>It specifies whether the axis to be rendered in inversed manner or not.</summary>
        public Property<bool> IsInversed => Property<bool>();

        /// <summary>Used to format the axis label that accepts any global string format like 'C', 'n1', 'P' etc.</summary>
        public Property<string> LabelFormat => Property<string>();

        /// <summary>Specifies the actions like None, Hide, Trim, Wrap, MultipleRows, Rotate45, and Rotate90 when the axis labels intersect with each other.They are, None: Shows all the labels.</summary>
        public Property<FusionStockChartLabelIntersectAction> LabelIntersectAction => Property<FusionStockChartLabelIntersectAction>();

        /// <summary>Specifies the labelPadding from axis.</summary>
        public Property<double> LabelPadding => Property<double>();

        /// <summary>Specifies the placement of a label for category axis.</summary>
        public Property<FusionStockChartLabelPlacement> LabelPlacement => Property<FusionStockChartLabelPlacement>();

        /// <summary>The angle to which the axis label gets rotated.</summary>
        public Property<double> LabelRotation => Property<double>();

        /// <summary>Options to customize the axis label.</summary>
        public Chart3DTextFontModel LabelStyle => LiveObject<Chart3DTextFontModel>();

        /// <summary>The base value for logarithmic axis.</summary>
        public Property<double> LogBase => Property<double>();

        /// <summary>Options for customizing major grid lines.</summary>
        public Chart3DMajorGridLinesModel MajorGridLines => LiveObject<Chart3DMajorGridLinesModel>();

        /// <summary>Options for customizing major tick lines.</summary>
        public Chart3DMajorTickLinesModel MajorTickLines => LiveObject<Chart3DMajorTickLinesModel>();

        /// <summary>Specifies the maximum width of an axis label.</summary>
        public Property<double> MaximumLabelWidth => Property<double>();

        /// <summary>The maximum number of label count per 100 pixels with respect to the axis length.</summary>
        public Property<double> MaximumLabels => Property<double>();

        /// <summary>Options for customizing minor grid lines.</summary>
        public Chart3DMinorGridLinesModel MinorGridLines => LiveObject<Chart3DMinorGridLinesModel>();

        /// <summary>Options for customizing minor tick lines.</summary>
        public Chart3DMinorTickLinesModel MinorTickLines => LiveObject<Chart3DMinorTickLinesModel>();

        /// <summary>Specifies the number of minor ticks per interval.</summary>
        public Property<double> MinorTicksPerInterval => Property<double>();

        /// <summary>Unique identifier of an axis.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>If set to true, the axis will render at the opposite side of its default position.</summary>
        public Property<bool> OpposedPosition => Property<bool>();

        /// <summary>Left and right padding for the plot area in pixels.</summary>
        public Property<double> PlotOffset => Property<double>();

        /// <summary>Bottom padding for the plot area in pixels.</summary>
        public Property<double?> PlotOffsetBottom => Property<double?>();

        /// <summary>Left padding for the plot area in pixels.</summary>
        public Property<double?> PlotOffsetLeft => Property<double?>();

        /// <summary>Right padding for the plot area in pixels.</summary>
        public Property<double?> PlotOffsetRight => Property<double?>();

        /// <summary>Top padding for the plot area in pixels.</summary>
        public Property<double?> PlotOffsetTop => Property<double?>();

        /// <summary>Specifies the padding for the axis range in terms of interval.They are, none: Padding cannot be applied to the axis.</summary>
        public Property<FusionStockChartChartRangePadding> RangePadding => Property<FusionStockChartChartRangePadding>();

        /// <summary>Specifies the index of the row where the axis is associated, when the chart area is divided into multiple plot areas by using rows.</summary>
        public Property<int> RowIndex => Property<int>();

        /// <summary>Specifies the skeleton format in which the dateTime format will process.</summary>
        public Property<string> Skeleton => Property<string>();

        /// <summary>It specifies the type of format to be used in dateTime format process.</summary>
        public Property<FusionStockChartSkeletonType> SkeletonType => Property<FusionStockChartSkeletonType>();

        /// <summary>Specifies the number of columns or rows an axis has to span horizontally or vertically.</summary>
        public Property<double> Span => Property<double>();

        /// <summary>It specifies whether the axis to be start from zero.</summary>
        public Property<bool> StartFromZero => Property<bool>();

        /// <summary>Specifies the title of an axis.</summary>
        public Property<string> Title => Property<string>();

        /// <summary>Specifies the titlePadding from axis label.</summary>
        public Property<double> TitlePadding => Property<double>();

        /// <summary>Defines an angle to rotate axis title.</summary>
        public Property<double?> TitleRotation => Property<double?>();

        /// <summary>Options for customizing the axis title.</summary>
        public Chart3DTextFontModel TitleStyle => LiveObject<Chart3DTextFontModel>();

        /// <summary>Triggers the axis range calculated event with specified minimum, maximum, and interval values.</summary>
        public void TriggerRangeRender(TypedSource<Chart3D> chart, Arg<double> minimum, Arg<double> maximum, Arg<double> interval) => Method([(Arg<Chart3D>)chart, minimum, maximum, interval]);

        /// <summary>Specifies the data types that the axis can handle: Double: This type is used for rendering a numeric axis to accommodate numeric data.</summary>
        public Property<FusionStockChartValueType> ValueType => Property<FusionStockChartValueType>();

        /// <summary>If set to true, axis label will be visible.</summary>
        public Property<bool> Visible => Property<bool>();
    }

    /// <summary>Interface for a class TitleBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TitleBorderModel")]
    public sealed class TitleBorderModelObject : JsObject
    {
        /// <summary>The color of the border that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>corder radius for the border.</summary>
        public Property<double> CornerRadius => Property<double>(optional: true);

        /// <summary>The width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Represents information about a 3D point.</summary>
    [Mirrors("@syncfusion/ej2-charts", "Chart3DPointInformation")]
    public sealed class Chart3DPointInformation : JsObject
    {
        /// <summary>point index.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>point text.</summary>
        public Property<string> PointText => Property<string>();

        /// <summary>series index.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>series name.</summary>
        public Property<string> SeriesName => Property<string>();
    }

    /// <summary>Model representing data points for the circular 3D series.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DPoints")]
    public sealed class CircularChart3DPoints : JsObject
    {
        /// <summary>Circular 3D point color.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Circular 3D point index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Circular 3D point percentage value.</summary>
        public Property<double> Percentage => Property<double>();

        /// <summary>Circular 3D point slice radius.</summary>
        public Property<double> Radius => Property<double>();

        /// <summary>accumulation point slice radius.</summary>
        public Property<string> SliceRadius => Property<string>();

        /// <summary>Circular 3D point text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Circular 3D point tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Circular 3D point visibility.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Circular 3D point y value.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Configures the series in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DSeries")]
    public sealed class CircularChart3DSeries : JsObject
    {
        /// <summary>Options for customizing the animation of the series.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>();

        /// <summary>The data label settings for the circular 3D series.</summary>
        public CircularChart3DDataLabelSettingsModel DataLabel => LiveObject<CircularChart3DDataLabelSettingsModel>();

        /// <summary>Specifies the dataSource for the series.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Options to customize the appearance of empty points in the circular 3D series.</summary>
        public CircularChart3DEmptyPointSettingsModel EmptyPointSettings => LiveObject<CircularChart3DEmptyPointSettingsModel>();

        /// <summary>Specifies whether the tooltip is enabled or disabled for the circular 3D series.</summary>
        public Property<bool> EnableTooltip => Property<bool>();

        /// <summary>If set true, series points will be exploded on mouse click or touch.</summary>
        public Property<bool> Explode => Property<bool>();

        /// <summary>If set true, all the points in the series will get exploded on load.</summary>
        public Property<bool> ExplodeAll => Property<bool>();

        /// <summary>Index of the point to be exploded on load.</summary>
        public Property<int?> ExplodeIndex => Property<int?>();

        /// <summary>Distance of the point from the center, which takes values in both pixels and percentage.</summary>
        public Property<string> ExplodeOffset => Property<string>();

        /// <summary>When the innerRadius value is greater than 0 percentage, a donut will appear in the pie series.</summary>
        public Property<string> InnerRadius => Property<string>();

        /// <summary>The URL for the image that is to be displayed as a legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>();

        /// <summary>The shape of the legend.</summary>
        public Property<FusionStockChartLegendShape> LegendShape => Property<FusionStockChartLegendShape>();

        /// <summary>The name of the series as displayed in the legend.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>The opacity of the series.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Palette configuration for the points in the circular 3D series.</summary>
        public Property<IReadOnlyList<string>> Palettes => Property<IReadOnlyList<string>>();

        /// <summary>The DataSource field that contains the point colors.</summary>
        public Property<string> PointColorMapping => Property<string>();

        /// <summary>Specifies the query to select data from the dataSource.</summary>
        public Query Query => LiveObject<Query>(nullable: true);

        /// <summary>Specifies the radius of the pie series in percentage.</summary>
        public Property<string?> Radius => Property<string?>();

        /// <summary>The data source field that contains the tooltip value.</summary>
        public Property<string> TooltipMappingName => Property<string>();

        /// <summary>Specifies the visibility of the series.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>The DataSource field that contains the x value.</summary>
        public Property<string> XName => Property<string>();

        /// <summary>The DataSource field that contains the y value.</summary>
        public Property<string> YName => Property<string>();
    }

    /// <summary>Interface for a class CircularChart3DDataLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DDataLabelSettingsModel")]
    public sealed class CircularChart3DDataLabelSettingsModel : JsObject
    {
        /// <summary>Specifies angle for data label.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Options for customizing the border lines.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Options for customize the connector line in series.</summary>
        public CircularChart3DConnectorModel ConnectorStyle => LiveObject<CircularChart3DConnectorModel>(optional: true);

        /// <summary>Specifies whether rotation is enabled for data labels.</summary>
        public Property<bool> EnableRotation => Property<bool>(optional: true);

        /// <summary>The background color of the data label, which accepts value in hex, rgba as a valid CSS color string.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Options for customizing the data label text.</summary>
        public CircularChart3DDataLabelFontModel Font => LiveObject<CircularChart3DDataLabelFontModel>(optional: true);

        /// <summary>Used to format the data label that accepts any global string format like 'C', 'n1', 'P' etc.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>The DataSource field which contains the data label value.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Specifies the position of data label.</summary>
        public Property<FusionStockChartAccumulationLabelPosition> Position => Property<FusionStockChartAccumulationLabelPosition>(optional: true);

        /// <summary>Custom template to format the data label content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>If set true, data label for series gets render.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class CircularChart3DEmptyPointSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DEmptyPointSettingsModel")]
    public sealed class CircularChart3DEmptyPointSettingsModel : JsObject
    {
        /// <summary>Customize the fill color of empty points.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Customize the mode of empty points.</summary>
        public Property<FusionStockChartEmptyPointMode> Mode => Property<FusionStockChartEmptyPointMode>(optional: true);
    }

    /// <summary>Represents information about a point in a circular 3D chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DPointInformation")]
    public sealed class CircularChart3DPointInformation : JsObject
    {
        /// <summary>The index of the point.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>The text associated with the point.</summary>
        public Property<string> PointText => Property<string>();

        /// <summary>The index of the point.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>The name of the series.</summary>
        public Property<string> SeriesName => Property<string>();
    }

    /// <summary>Interface for a class CircularChart3DConnector.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DConnectorModel")]
    public sealed class CircularChart3DConnectorModel : JsObject
    {
        /// <summary>Specifies the color of the connector line.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the dash array pattern for the connector line.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Specifies the length of the connector line in pixels.</summary>
        public Property<string?> Length => Property<string?>(optional: true);

        /// <summary>Specifies the width of the connector line in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class CircularChart3DDataLabelFont.</summary>
    [Mirrors("@syncfusion/ej2-charts", "CircularChart3DDataLabelFontModel")]
    public sealed class CircularChart3DDataLabelFontModel : JsObject
    {
        /// <summary>Specifies the color for the text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the font family for the text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Specifies the font style for the text.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Specifies the font weight for the text.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Specifies the opacity for the text.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the font size for the text.</summary>
        public Property<string> Size => Property<string>(optional: true);
    }
}

/// <summary>Interface for a class Animation.</summary>
[Mirrors("@syncfusion/ej2-charts", "AnimationModel")]
public sealed class FusionStockChartAnimationModel
{
    /// <summary>The option to delay the animation of the series, specified in milliseconds.</summary>
    [JsonPropertyName("delay")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Delay { get; init; }

    /// <summary>The duration of the animation in milliseconds.</summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Duration { get; init; }

    /// <summary>If set to true, the series will be animated on initial loading.</summary>
    [JsonPropertyName("enable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enable { get; init; }
}

/// <summary>Interface for a class Border.</summary>
[Mirrors("@syncfusion/ej2-charts", "BorderModel")]
public sealed class FusionStockChartBorderModel
{
    /// <summary>Specifies the color of the border, accepting values in hex or RGBA as valid CSS color strings.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Sets the length of dashes in the stroke of border.</summary>
    [JsonPropertyName("dashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DashArray { get; init; }

    /// <summary>The width of the border in pixels.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class Chart3DEmptyPointSettings.</summary>
[Mirrors("@syncfusion/ej2-charts", "Chart3DEmptyPointSettingsModel")]
public sealed class FusionStockChartChart3DEmptyPointSettingsModel
{
    /// <summary>To customize the fill color of empty points.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>To customize the mode of empty points.</summary>
    [JsonPropertyName("mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartEmptyPointMode? Mode { get; init; }
}

/// <summary>Represents values related to a range.</summary>
[Mirrors("@syncfusion/ej2-charts", "Chart3DRangeValues")]
public sealed class FusionStockChartChart3DRangeValues
{
    /// <summary>The change in value within the range.</summary>
    [JsonPropertyName("delta")]
    public required double Delta { get; init; }

    /// <summary>The ending value of the range.</summary>
    [JsonPropertyName("end")]
    public required double End { get; init; }

    /// <summary>Indicates whether the range is empty.</summary>
    [JsonPropertyName("isEmpty")]
    public required bool IsEmpty { get; init; }

    /// <summary>The median value within the range.</summary>
    [JsonPropertyName("median")]
    public required double Median { get; init; }

    /// <summary>The starting value of the range.</summary>
    [JsonPropertyName("start")]
    public required double Start { get; init; }
}

/// <summary>Interface for a class Chart3DSeries.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-charts", "Chart3DSeriesModel")]
public sealed class FusionStockChartChart3DSeriesModel<TRow>
{
    /// <summary>Options to customizing animation for the series.</summary>
    [JsonPropertyName("animation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartAnimationModel? Animation { get; init; }

    /// <summary>Defines the shape of the data in a column and bar chart.</summary>
    [JsonPropertyName("columnFacet")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartShapeType? ColumnFacet { get; init; }

    /// <summary>To render the column series points with particular column spacing.</summary>
    [JsonPropertyName("columnSpacing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColumnSpacing { get; init; }

    /// <summary>Render the column series points with a particular column width.</summary>
    [JsonPropertyName("columnWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ColumnWidth { get; init; }

    /// <summary>Specifies the data source for the series.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>options to customize the empty points in series.</summary>
    [JsonPropertyName("emptyPointSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartChart3DEmptyPointSettingsModel? EmptyPointSettings { get; init; }

    /// <summary>Enable tooltip for the chart series.</summary>
    [JsonPropertyName("enableTooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableTooltip { get; init; }

    /// <summary>The fill color for the series, which can accept values in hex or rgba as a valid CSS color string.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Defines the name that specifies the chart series are mutually exclusive and can be overlaid.</summary>
    [JsonPropertyName("groupName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GroupName { get; init; }

    /// <summary>The URL for the Image that is to be displayed as a Legend icon.</summary>
    [JsonPropertyName("legendImageUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LegendImageUrl { get; init; }

    /// <summary>The shape of the legend.</summary>
    [JsonPropertyName("legendShape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartLegendShape? LegendShape { get; init; }

    /// <summary>The name of the series as displayed in the legend.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>The opacity of the series.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>The DataSource field that contains the point colors.</summary>
    [JsonPropertyName("pointColorMapping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PointColorMapping { get; init; }

    /// <summary>The DataSource field that contains the size value of y.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Size { get; init; }

    /// <summary>This property allows grouping series in stacked column / bar charts.</summary>
    [JsonPropertyName("stackingGroup")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StackingGroup { get; init; }

    /// <summary>Format of the tooltip content.</summary>
    [JsonPropertyName("tooltipFormat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TooltipFormat { get; init; }

    /// <summary>The data source field that contains the tooltip value.</summary>
    [JsonPropertyName("tooltipMappingName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TooltipMappingName { get; init; }

    /// <summary>Specifies the type of the series in the 3D chart.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartChart3DSeriesType? Type { get; init; }

    /// <summary>Specifies the visibility of series.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }

    /// <summary>The name of the horizontal axis associated with the series.</summary>
    [JsonPropertyName("xAxisName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? XAxisName { get; init; }

    /// <summary>The DataSource field that contains the x value.</summary>
    [JsonPropertyName("xName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? XName { get; init; }

    /// <summary>The name of the vertical axis associated with the series.</summary>
    [JsonPropertyName("yAxisName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? YAxisName { get; init; }

    /// <summary>The DataSource field that contains the y value.</summary>
    [JsonPropertyName("yName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? YName { get; init; }
}

/// <summary>Interface representing style options for a three-dimensional chart element.</summary>
[Mirrors("@syncfusion/ej2-charts", "Chart3DStyleOptions")]
public sealed class FusionStockChartChart3DStyleOptions
{
    /// <summary>The dash array property of the element.</summary>
    [JsonPropertyName("dashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DashArray { get; init; }

    /// <summary>The interior color of the element.</summary>
    [JsonPropertyName("interior")]
    public required string Interior { get; init; }

    /// <summary>The opacity of the element.</summary>
    [JsonPropertyName("opacity")]
    public required double Opacity { get; init; }
}

/// <summary>Interface for a class Chart3DTextFont.</summary>
[Mirrors("@syncfusion/ej2-charts", "Chart3DTextFontModel")]
public sealed class FusionStockChartChart3DTextFontModel
{
    /// <summary>Color for the text.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>FontFamily for the text.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>FontStyle for the text.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontStyle { get; init; }

    /// <summary>FontWeight for the text.</summary>
    [JsonPropertyName("fontWeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontWeight { get; init; }

    /// <summary>Opacity for the text.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Font size for the text.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Size { get; init; }
}

/// <summary>Interface for a class ChartSegment.</summary>
[Mirrors("@syncfusion/ej2-charts", "ChartSegmentModel")]
public sealed class FusionStockChartChartSegmentModel
{
    /// <summary>Defines the fill color for the region using a color name, hex code, or rgba value.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Specifies the dash pattern for the stroke of the series.</summary>
    [JsonPropertyName("dashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DashArray { get; init; }
}

/// <summary>Interface for a class CrosshairTooltip.</summary>
[Mirrors("@syncfusion/ej2-charts", "CrosshairTooltipModel")]
public sealed class FusionStockChartCrosshairTooltipModel
{
    /// <summary>If set to true, the crosshair tooltip will be visible on the chart when interacting with the crosshair.</summary>
    [JsonPropertyName("enable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enable { get; init; }

    /// <summary>The fill color of the tooltip accepts values in hex and rgba as valid CSS color string.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Options for customizing the crosshair tooltip text, including font settings such as family, size, style, weight, and color.</summary>
    [JsonPropertyName("textStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartFontModel? TextStyle { get; init; }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionStockChartDateFormatOptions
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

/// <summary>Interface for a class Font.</summary>
[Mirrors("@syncfusion/ej2-charts", "FontModel")]
public sealed class FusionStockChartFontModel
{
    /// <summary>Specifies the color of the text.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Specifies the font family for the text.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Specifies the style of the text.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontStyle { get; init; }

    /// <summary>Specifies the font weight of the text.</summary>
    [JsonPropertyName("fontWeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontWeight { get; init; }

    /// <summary>Specifies the opacity level for the text.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Specifies the size of the text.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Size { get; init; }

    /// <summary>Specifies the alignment of the text.</summary>
    [JsonPropertyName("textAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartAlignment? TextAlignment { get; init; }

    /// <summary>Specifies how the chart title text should handle overflow.</summary>
    [JsonPropertyName("textOverflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartTextOverflow? TextOverflow { get; init; }
}

/// <summary>Interface for a class LabelBorder.</summary>
[Mirrors("@syncfusion/ej2-charts", "LabelBorderModel")]
public sealed class FusionStockChartLabelBorderModel
{
    /// <summary>The color of the border, which accepts values in hex and rgba as valid CSS color strings.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Specifies the border type for the labels.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartBorderType? Type { get; init; }

    /// <summary>The width property specifies the thickness of the border in pixels.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class LastValueLabelSettings.</summary>
[Mirrors("@syncfusion/ej2-charts", "LastValueLabelSettingsModel")]
public sealed class FusionStockChartLastValueLabelSettingsModel
{
    /// <summary>The background color for the label.</summary>
    [JsonPropertyName("background")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Background { get; init; }

    /// <summary>The border properties for the label.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartBorderModel? Border { get; init; }

    /// <summary>The dash array of the grid lines behind the labels.</summary>
    [JsonPropertyName("dashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DashArray { get; init; }

    /// <summary>Enables or disables the display of the last value labels.</summary>
    [JsonPropertyName("enable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enable { get; init; }

    /// <summary>The font proerties of the last value labels.</summary>
    [JsonPropertyName("font")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartFontModel? Font { get; init; }

    /// <summary>The line color for grid lines behind the labels.</summary>
    [JsonPropertyName("lineColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LineColor { get; init; }

    /// <summary>The width of the grid lines behind the labels.</summary>
    [JsonPropertyName("lineWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LineWidth { get; init; }

    /// <summary>Specifies the X-axis rounded corner radius for the last value label.</summary>
    [JsonPropertyName("rx")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Rx { get; init; }

    /// <summary>Specifies the Y-axis rounded corner radius for the last value label.</summary>
    [JsonPropertyName("ry")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Ry { get; init; }
}

/// <summary>Interface for a class Margin.</summary>
[Mirrors("@syncfusion/ej2-charts", "MarginModel")]
public sealed class FusionStockChartMarginModel
{
    /// <summary>The bottom margin of the chart, specified in pixels.</summary>
    [JsonPropertyName("bottom")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Bottom { get; init; }

    /// <summary>The left margin of the chart, specified in pixels.</summary>
    [JsonPropertyName("left")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Left { get; init; }

    /// <summary>The right margin of the chart, specified in pixels.</summary>
    [JsonPropertyName("right")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Right { get; init; }

    /// <summary>The top margin of the chart, specified in pixels.</summary>
    [JsonPropertyName("top")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Top { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionStockChartNumberFormatOptions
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

/// <summary>Header Footer Content.</summary>
[Mirrors("@syncfusion/ej2-charts", "IPDFArgs")]
public sealed class FusionStockChartPDFArgs
{
    /// <summary>Content of the header.</summary>
    [JsonPropertyName("content")]
    public required string Content { get; init; }

    /// <summary>FontSize of the content.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>x position for the content.</summary>
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>y position for the content.</summary>
    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }
}

/// <summary>Properties required to render path.</summary>
[Mirrors("@syncfusion/ej2-svg-base", "PathAttributes")]
public sealed class FusionStockChartPathAttributes
{
    /// <summary>Specifies the name of the class.</summary>
    [JsonPropertyName("class")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Class { get; init; }

    /// <summary>Color of the element.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Specifies the direction of path.</summary>
    [JsonPropertyName("counterClockWise")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CounterClockWise { get; init; }

    /// <summary>Value of cx in path.</summary>
    [JsonPropertyName("cx")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Cx { get; init; }

    /// <summary>Value of cy in path.</summary>
    [JsonPropertyName("cy")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Cy { get; init; }

    /// <summary>Specifies the d value of a path.</summary>
    [JsonPropertyName("d")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? D { get; init; }

    /// <summary>Specifies the end value.</summary>
    [JsonPropertyName("end")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? End { get; init; }

    /// <summary>Specifies the fill color value.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>Height of the element.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Specifies the ID of an element.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Inner radius value of a path.</summary>
    [JsonPropertyName("innerR")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? InnerR { get; init; }

    /// <summary>Specifies the opacity value of an element.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Specifies the plot value.</summary>
    [JsonPropertyName("plot")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Plot { get; init; }

    /// <summary>Type of pointer for an element.</summary>
    [JsonPropertyName("pointer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Pointer { get; init; }

    /// <summary>Radius value of a path.</summary>
    [JsonPropertyName("r")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? R { get; init; }

    /// <summary>Specifies the radius value.</summary>
    [JsonPropertyName("radius")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Radius { get; init; }

    /// <summary>Specifies the start value.</summary>
    [JsonPropertyName("start")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Start { get; init; }

    /// <summary>Specifies the border color value.</summary>
    [JsonPropertyName("stroke")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Stroke { get; init; }

    /// <summary>Property to specify CSS styles for the elements.</summary>
    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Style { get; init; }

    /// <summary>Specifies the transformation value.</summary>
    [JsonPropertyName("transform")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Transform { get; init; }

    /// <summary>Visibility of an element.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Visibility { get; init; }

    /// <summary>Width of the element.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>X value of the element.</summary>
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>Y value of the element.</summary>
    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }
}

/// <summary>A value EJ2 takes or answers as IScrollEventArgs, built in C#.</summary>
[Mirrors("@syncfusion/ej2-charts", "IScrollEventArgs")]
public sealed class FusionStockChartScrollEventArgs
{
    /// <summary>Defines the event's cancellation status.</summary>
    [JsonPropertyName("cancel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Cancel { get; init; }

    /// <summary>Defines the name of the event.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Defines the previous visible range.</summary>
    [JsonPropertyName("previousRange")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartVisibleRangeModel? PreviousRange { get; init; }

    /// <summary>Defines the previous zoom factor.</summary>
    [JsonPropertyName("previousZoomFactor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PreviousZoomFactor { get; init; }

    /// <summary>Defines the previous zoom position.</summary>
    [JsonPropertyName("previousZoomPosition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PreviousZoomPosition { get; init; }

    /// <summary>Defines the visible range.</summary>
    [JsonPropertyName("range")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionStockChartVisibleRangeModel? Range { get; init; }

    /// <summary>Defines the zoom factor.</summary>
    [JsonPropertyName("zoomFactor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ZoomFactor { get; init; }

    /// <summary>Defines the zoom position.</summary>
    [JsonPropertyName("zoomPosition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ZoomPosition { get; init; }
}

/// <summary>Interface for a class SeriesAccessibility.</summary>
[Mirrors("@syncfusion/ej2-charts", "SeriesAccessibilityModel")]
public sealed class FusionStockChartSeriesAccessibilityModel
{
    /// <summary>Specifies the accessibility description of the chart element.</summary>
    [JsonPropertyName("accessibilityDescription")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccessibilityDescription { get; init; }

    /// <summary>Accessibility description format for the chart element.</summary>
    [JsonPropertyName("accessibilityDescriptionFormat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccessibilityDescriptionFormat { get; init; }

    /// <summary>Defines the accessibility role of the UI element, which helps screen readers understand the purpose of the element.</summary>
    [JsonPropertyName("accessibilityRole")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccessibilityRole { get; init; }

    /// <summary>Determines whether the chart elements can receive focus.</summary>
    [JsonPropertyName("focusable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Focusable { get; init; }

    /// <summary>Specifies the tab index for the chart elements.</summary>
    [JsonPropertyName("tabIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TabIndex { get; init; }
}

/// <summary>Axis visible range.</summary>
[Mirrors("@syncfusion/ej2-charts", "VisibleRangeModel")]
public sealed class FusionStockChartVisibleRangeModel
{
    /// <summary>Axis delta value.</summary>
    [JsonPropertyName("delta")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Delta { get; init; }

    /// <summary>Axis interval value.</summary>
    [JsonPropertyName("interval")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Interval { get; init; }

    /// <summary>Axis maximum value.</summary>
    [JsonPropertyName("max")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Max { get; init; }

    /// <summary>Axis minimum value.</summary>
    [JsonPropertyName("min")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Min { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartAccumulationHighlightMode>))]
public enum FusionStockChartAccumulationHighlightMode
{
    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartAccumulationLabelPosition>))]
public enum FusionStockChartAccumulationLabelPosition
{
    /// <summary>EJ2's Inside.</summary>
    [JsonStringEnumMemberName("Inside")]
    Inside,

    /// <summary>EJ2's Outside.</summary>
    [JsonStringEnumMemberName("Outside")]
    Outside,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartAccumulationTheme>))]
public enum FusionStockChartAccumulationTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartAccumulationType>))]
public enum FusionStockChartAccumulationType
{
    /// <summary>EJ2's Funnel.</summary>
    [JsonStringEnumMemberName("Funnel")]
    Funnel,

    /// <summary>EJ2's Pie.</summary>
    [JsonStringEnumMemberName("Pie")]
    Pie,

    /// <summary>EJ2's Pyramid.</summary>
    [JsonStringEnumMemberName("Pyramid")]
    Pyramid,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartAlignment>))]
public enum FusionStockChartAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartAnchor>))]
public enum FusionStockChartAnchor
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartAxisOrientation>))]
public enum FusionStockChartAxisOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartBorderType>))]
public enum FusionStockChartBorderType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartBoxPlotMode>))]
public enum FusionStockChartBoxPlotMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChart3DDataLabelPosition>))]
public enum FusionStockChartChart3DDataLabelPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChart3DFadeOutMode>))]
public enum FusionStockChartChart3DFadeOutMode
{
    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's Move.</summary>
    [JsonStringEnumMemberName("Move")]
    Move,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChart3DLegendMode>))]
public enum FusionStockChartChart3DLegendMode
{
    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,

    /// <summary>EJ2's Series.</summary>
    [JsonStringEnumMemberName("Series")]
    Series,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChart3DSelectionMode>))]
public enum FusionStockChartChart3DSelectionMode
{
    /// <summary>EJ2's Cluster.</summary>
    [JsonStringEnumMemberName("Cluster")]
    Cluster,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChart3DSeriesType>))]
public enum FusionStockChartChart3DSeriesType
{
    /// <summary>EJ2's Bar.</summary>
    [JsonStringEnumMemberName("Bar")]
    Bar,

    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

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
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChartDrawType>))]
public enum FusionStockChartChartDrawType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChartRangePadding>))]
public enum FusionStockChartChartRangePadding
{
    /// <summary>EJ2's Additional.</summary>
    [JsonStringEnumMemberName("Additional")]
    Additional,

    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,

    /// <summary>EJ2's Round.</summary>
    [JsonStringEnumMemberName("Round")]
    Round,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChartSeriesType>))]
public enum FusionStockChartChartSeriesType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartChartShape>))]
public enum FusionStockChartChartShape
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartConnectorType>))]
public enum FusionStockChartConnectorType
{
    /// <summary>EJ2's Curve.</summary>
    [JsonStringEnumMemberName("Curve")]
    Curve,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartDataLabelIntersectAction>))]
public enum FusionStockChartDataLabelIntersectAction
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartDisplayMode>))]
public enum FusionStockChartDisplayMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartEdgeLabelPlacement>))]
public enum FusionStockChartEdgeLabelPlacement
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartEmptyPointMode>))]
public enum FusionStockChartEmptyPointMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartErrorBarDirection>))]
public enum FusionStockChartErrorBarDirection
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartErrorBarMode>))]
public enum FusionStockChartErrorBarMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartErrorBarType>))]
public enum FusionStockChartErrorBarType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartExportType>))]
public enum FusionStockChartExportType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartFinancialDataFields>))]
public enum FusionStockChartFinancialDataFields
{
    /// <summary>EJ2's Close.</summary>
    [JsonStringEnumMemberName("Close")]
    Close,

    /// <summary>EJ2's High.</summary>
    [JsonStringEnumMemberName("High")]
    High,

    /// <summary>EJ2's Low.</summary>
    [JsonStringEnumMemberName("Low")]
    Low,

    /// <summary>EJ2's Open.</summary>
    [JsonStringEnumMemberName("Open")]
    Open,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartFlagType>))]
public enum FusionStockChartFlagType
{
    /// <summary>EJ2's ArrowDown.</summary>
    [JsonStringEnumMemberName("ArrowDown")]
    ArrowDown,

    /// <summary>EJ2's ArrowLeft.</summary>
    [JsonStringEnumMemberName("ArrowLeft")]
    ArrowLeft,

    /// <summary>EJ2's ArrowRight.</summary>
    [JsonStringEnumMemberName("ArrowRight")]
    ArrowRight,

    /// <summary>EJ2's ArrowUp.</summary>
    [JsonStringEnumMemberName("ArrowUp")]
    ArrowUp,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Flag.</summary>
    [JsonStringEnumMemberName("Flag")]
    Flag,

    /// <summary>EJ2's InvertedTriangle.</summary>
    [JsonStringEnumMemberName("InvertedTriangle")]
    InvertedTriangle,

    /// <summary>EJ2's Pin.</summary>
    [JsonStringEnumMemberName("Pin")]
    Pin,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,

    /// <summary>EJ2's Triangle.</summary>
    [JsonStringEnumMemberName("Triangle")]
    Triangle,

    /// <summary>EJ2's TriangleLeft.</summary>
    [JsonStringEnumMemberName("TriangleLeft")]
    TriangleLeft,

    /// <summary>EJ2's TriangleRight.</summary>
    [JsonStringEnumMemberName("TriangleRight")]
    TriangleRight,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartFunnelModes>))]
public enum FusionStockChartFunnelModes
{
    /// <summary>EJ2's Standard.</summary>
    [JsonStringEnumMemberName("Standard")]
    Standard,

    /// <summary>EJ2's Trapezoidal.</summary>
    [JsonStringEnumMemberName("Trapezoidal")]
    Trapezoidal,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartGroupModes>))]
public enum FusionStockChartGroupModes
{
    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,

    /// <summary>EJ2's Value.</summary>
    [JsonStringEnumMemberName("Value")]
    Value,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartIntervalType>))]
public enum FusionStockChartIntervalType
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

    /// <summary>EJ2's Seconds.</summary>
    [JsonStringEnumMemberName("Seconds")]
    Seconds,

    /// <summary>EJ2's Years.</summary>
    [JsonStringEnumMemberName("Years")]
    Years,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartItemAlign>))]
public enum FusionStockChartItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartItemType>))]
public enum FusionStockChartItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLabelIntersectAction>))]
public enum FusionStockChartLabelIntersectAction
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLabelOverflow>))]
public enum FusionStockChartLabelOverflow
{
    /// <summary>EJ2's Clip.</summary>
    [JsonStringEnumMemberName("Clip")]
    Clip,

    /// <summary>EJ2's Ellipsis.</summary>
    [JsonStringEnumMemberName("Ellipsis")]
    Ellipsis,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLabelPlacement>))]
public enum FusionStockChartLabelPlacement
{
    /// <summary>EJ2's BetweenTicks.</summary>
    [JsonStringEnumMemberName("BetweenTicks")]
    BetweenTicks,

    /// <summary>EJ2's OnTicks.</summary>
    [JsonStringEnumMemberName("OnTicks")]
    OnTicks,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLabelPosition>))]
public enum FusionStockChartLabelPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLegendLayout>))]
public enum FusionStockChartLegendLayout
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLegendMode>))]
public enum FusionStockChartLegendMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLegendPosition>))]
public enum FusionStockChartLegendPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLegendShape>))]
public enum FusionStockChartLegendShape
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLegendTitlePosition>))]
public enum FusionStockChartLegendTitlePosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartLineType>))]
public enum FusionStockChartLineType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartMacdType>))]
public enum FusionStockChartMacdType
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Histogram.</summary>
    [JsonStringEnumMemberName("Histogram")]
    Histogram,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartOverflowOption>))]
public enum FusionStockChartOverflowOption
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

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionStockChartPdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartPyramidModes>))]
public enum FusionStockChartPyramidModes
{
    /// <summary>EJ2's Linear.</summary>
    [JsonStringEnumMemberName("Linear")]
    Linear,

    /// <summary>EJ2's Surface.</summary>
    [JsonStringEnumMemberName("Surface")]
    Surface,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartRangeIntervalType>))]
public enum FusionStockChartRangeIntervalType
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

    /// <summary>EJ2's Quarter.</summary>
    [JsonStringEnumMemberName("Quarter")]
    Quarter,

    /// <summary>EJ2's Seconds.</summary>
    [JsonStringEnumMemberName("Seconds")]
    Seconds,

    /// <summary>EJ2's Weeks.</summary>
    [JsonStringEnumMemberName("Weeks")]
    Weeks,

    /// <summary>EJ2's Years.</summary>
    [JsonStringEnumMemberName("Years")]
    Years,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartRegions>))]
public enum FusionStockChartRegions
{
    /// <summary>EJ2's Chart.</summary>
    [JsonStringEnumMemberName("Chart")]
    Chart,

    /// <summary>EJ2's Series.</summary>
    [JsonStringEnumMemberName("Series")]
    Series,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartScrollbarPosition>))]
public enum FusionStockChartScrollbarPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's PlaceNextToAxisLine.</summary>
    [JsonStringEnumMemberName("PlaceNextToAxisLine")]
    PlaceNextToAxisLine,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartSegment>))]
public enum FusionStockChartSegment
{
    /// <summary>EJ2's X.</summary>
    [JsonStringEnumMemberName("X")]
    X,

    /// <summary>EJ2's Y.</summary>
    [JsonStringEnumMemberName("Y")]
    Y,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartSelectionMode>))]
public enum FusionStockChartSelectionMode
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

    /// <summary>EJ2's Lasso.</summary>
    [JsonStringEnumMemberName("Lasso")]
    Lasso,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartSelectionPattern>))]
public enum FusionStockChartSelectionPattern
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartShapeType>))]
public enum FusionStockChartShapeType
{
    /// <summary>EJ2's Cylinder.</summary>
    [JsonStringEnumMemberName("Cylinder")]
    Cylinder,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartSizeType>))]
public enum FusionStockChartSizeType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartSkeletonType>))]
public enum FusionStockChartSkeletonType
{
    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's DateTime.</summary>
    [JsonStringEnumMemberName("DateTime")]
    DateTime,

    /// <summary>EJ2's Time.</summary>
    [JsonStringEnumMemberName("Time")]
    Time,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartSplineType>))]
public enum FusionStockChartSplineType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartTechnicalIndicators>))]
public enum FusionStockChartTechnicalIndicators
{
    /// <summary>EJ2's AccumulationDistribution.</summary>
    [JsonStringEnumMemberName("AccumulationDistribution")]
    AccumulationDistribution,

    /// <summary>EJ2's Atr.</summary>
    [JsonStringEnumMemberName("Atr")]
    Atr,

    /// <summary>EJ2's BollingerBands.</summary>
    [JsonStringEnumMemberName("BollingerBands")]
    BollingerBands,

    /// <summary>EJ2's Ema.</summary>
    [JsonStringEnumMemberName("Ema")]
    Ema,

    /// <summary>EJ2's Macd.</summary>
    [JsonStringEnumMemberName("Macd")]
    Macd,

    /// <summary>EJ2's Momentum.</summary>
    [JsonStringEnumMemberName("Momentum")]
    Momentum,

    /// <summary>EJ2's Rsi.</summary>
    [JsonStringEnumMemberName("Rsi")]
    Rsi,

    /// <summary>EJ2's Sma.</summary>
    [JsonStringEnumMemberName("Sma")]
    Sma,

    /// <summary>EJ2's Stochastic.</summary>
    [JsonStringEnumMemberName("Stochastic")]
    Stochastic,

    /// <summary>EJ2's Tma.</summary>
    [JsonStringEnumMemberName("Tma")]
    Tma,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartTextOverflow>))]
public enum FusionStockChartTextOverflow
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartTextWrap>))]
public enum FusionStockChartTextWrap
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartTitlePosition>))]
public enum FusionStockChartTitlePosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartToolbarItems>))]
public enum FusionStockChartToolbarItems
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartTooltipPosition>))]
public enum FusionStockChartTooltipPosition
{
    /// <summary>EJ2's Fixed.</summary>
    [JsonStringEnumMemberName("Fixed")]
    Fixed,

    /// <summary>EJ2's Nearest.</summary>
    [JsonStringEnumMemberName("Nearest")]
    Nearest,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartTrendlineTypes>))]
public enum FusionStockChartTrendlineTypes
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartUnits>))]
public enum FusionStockChartUnits
{
    /// <summary>EJ2's Pixel.</summary>
    [JsonStringEnumMemberName("Pixel")]
    Pixel,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartValueType>))]
public enum FusionStockChartValueType
{
    /// <summary>EJ2's Category.</summary>
    [JsonStringEnumMemberName("Category")]
    Category,

    /// <summary>EJ2's DateTime.</summary>
    [JsonStringEnumMemberName("DateTime")]
    DateTime,

    /// <summary>EJ2's DateTimeCategory.</summary>
    [JsonStringEnumMemberName("DateTimeCategory")]
    DateTimeCategory,

    /// <summary>EJ2's Double.</summary>
    [JsonStringEnumMemberName("Double")]
    Double,

    /// <summary>EJ2's Logarithmic.</summary>
    [JsonStringEnumMemberName("Logarithmic")]
    Logarithmic,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartZIndex>))]
public enum FusionStockChartZIndex
{
    /// <summary>EJ2's Behind.</summary>
    [JsonStringEnumMemberName("Behind")]
    Behind,

    /// <summary>EJ2's Over.</summary>
    [JsonStringEnumMemberName("Over")]
    Over,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionStockChartZoomMode>))]
public enum FusionStockChartZoomMode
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
