using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A bullet chart: EJ2's BulletChart, which draws each item's value against its target.
/// </summary>
[Mirrors("@syncfusion/ej2-charts", "BulletChart")]
public sealed class FusionBulletChart : FusionComponent
{
    /// <summary>Options for customizing animation of the feature bar.</summary>
    public AnimationModel Animation => LiveObject<AnimationModel>();

    /// <summary>Triggers before the prints gets started.</summary>
    public Event<IPrintEventArgs> BeforePrint => Event<IPrintEventArgs>();

    /// <summary>Options for customizing the color and width of the chart border.</summary>
    public BorderModel Border => LiveObject<BorderModel>();

    /// <summary>bulletChartLegendModule is used to manipulate and add legend in accumulation chart.</summary>
    public BulletChartLegend BulletChartLegendModule => LiveObject<BulletChartLegend>();

    /// <summary>Triggers on clicking the chart.</summary>
    public Event<IBulletMouseEventArgs> BulletChartMouseClick => Event<IBulletMouseEventArgs>();

    /// <summary>bulletTooltipModule is used to manipulate and add tooltip to the feature bar.</summary>
    public BulletTooltip BulletTooltipModule => LiveObject<BulletTooltip>();

    /// <summary>It defines the category for the data source.</summary>
    public Property<string?> CategoryField => Property<string?>();

    /// <summary>Options for customizing values labels.</summary>
    public BulletLabelStyleModel CategoryLabelStyle => LiveObject<BulletLabelStyleModel>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Options for customizing data label of the feature bar.</summary>
    public BulletDataLabelModel DataLabel => LiveObject<BulletDataLabelModel>();

    /// <summary>default value of multiple data bullet chart.</summary>
    public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>();

    /// <summary>To destroy the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>default value for enableGroupSeparator.</summary>
    public Property<bool> EnableGroupSeparator => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Handles the export method for bullet chart control.</summary>
    public void Export(Arg<FusionBulletChartExportType> type, Arg<string> fileName, Arg<FusionBulletChartPdfPageOrientation> orientation) => Method([type, fileName, orientation]);

    /// <summary>Handles the export method for bullet chart control.</summary>
    public void Export(Arg<FusionBulletChartExportType> type, Arg<string> fileName) => Method([type, fileName]);

    /// <summary>Mirrors EJ2's getModuleName.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>The height of the bullet chart as a string accepts input both as '100px' or '100%'.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>Specifies the interval for an scale.</summary>
    public Property<double?> Interval => Property<double?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the format of the bullet chart axis labels.</summary>
    public Property<string> LabelFormat => Property<string>();

    /// <summary>specifies the axis label position of the bullet chart.</summary>
    public Property<FusionBulletChartLabelsPlacement> LabelPosition => Property<FusionBulletChartLabelsPlacement>();

    /// <summary>Options for customizing labels.</summary>
    public BulletLabelStyleModel LabelStyle => LiveObject<BulletLabelStyleModel>();

    /// <summary>Triggers before the legend is rendered.</summary>
    public Event<IBulletLegendRenderEventArgs> LegendRender => Event<IBulletLegendRenderEventArgs>();

    /// <summary>Options for customizing the legend of the bullet chart.</summary>
    public BulletChartLegendSettingsModel LegendSettings => LiveObject<BulletChartLegendSettingsModel>();

    /// <summary>Triggers before bullet chart load.</summary>
    public Event<IBulletLoadedEventArgs> Load => Event<IBulletLoadedEventArgs>();

    /// <summary>Triggers after the bullet chart rendering.</summary>
    public Event<IBulletLoadedEventArgs> Loaded => Event<IBulletLoadedEventArgs>();

    /// <summary>The locale of the bullet chart as a string.</summary>
    public Property<string?> Locale => Property<string?>();

    /// <summary>Options for customizing major tick lines.</summary>
    public MajorTickLinesSettingsModel MajorTickLines => LiveObject<MajorTickLinesSettingsModel>();

    /// <summary>Options to customize left, right, top and bottom margins of the bullet chart.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Mirrors EJ2's maxTitleSize.</summary>
    public Size MaxTitleSize => LiveObject<Size>();

    /// <summary>Specifies the maximum range of an scale.</summary>
    public Property<double?> Maximum => Property<double?>();

    /// <summary>Specifies the minimum range of an scale.</summary>
    public Property<double?> Minimum => Property<double?>();

    /// <summary>Options for customizing minor tick lines.</summary>
    public MinorTickLinesSettingsModel MinorTickLines => LiveObject<MinorTickLinesSettingsModel>();

    /// <summary>specifies the interval of minor ticks.</summary>
    public Property<double> MinorTicksPerInterval => Property<double>();

    /// <summary>If set to true, the axis will render at the opposite side of its default position.</summary>
    public Property<bool> OpposedPosition => Property<bool>();

    /// <summary>Orientation of the scale.</summary>
    public Property<FusionBulletChartOrientationType> Orientation => Property<FusionBulletChartOrientationType>();

    /// <summary>Handles the print method for bullet chart control.</summary>
    public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

    /// <summary>Handles the print method for bullet chart control.</summary>
    public void Print(Arg<string> id) => Method([id]);

    /// <summary>Handles the print method for bullet chart control.</summary>
    public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

    /// <summary>Handles the print method for bullet chart control.</summary>
    public void Print() => Method();

    /// <summary>It defines the query for the data source.</summary>
    public QueryObject Query => LiveObject<QueryObject>(nullable: true);

    /// <summary>provides Qualitative ranges of the bullet chart.</summary>
    public LiveObjects<RangeModel> Ranges => LiveObjects<RangeModel>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Mirrors EJ2's removeSvg.</summary>
    public void RemoveSvg() => Method();

    /// <summary>Specifies the sub title of the bullet chart.</summary>
    public Property<string> Subtitle => Property<string>();

    /// <summary>Options for customizing the sub title styles of the bullet chart.</summary>
    public BulletLabelStyleModel SubtitleStyle => LiveObject<BulletLabelStyleModel>();

    /// <summary>TabIndex value for the bullet chart.</summary>
    public Property<int> TabIndex => Property<int>();

    /// <summary>The stroke color for the comparative measure, which can accept values in hex and rgba as valid CSS color strings.</summary>
    public Property<string> TargetColor => Property<string>();

    /// <summary>The DataSource field that contains the target value.</summary>
    public Property<string> TargetField => Property<string>();

    /// <summary>The DataSource field that contains the target value.</summary>
    public Property<IReadOnlyList<FusionBulletChartTargetTypes>> TargetTypes => Property<IReadOnlyList<FusionBulletChartTargetTypes>>();

    /// <summary>Options for customizing comparative bar color bullet chart.</summary>
    public Property<double> TargetWidth => Property<double>();

    /// <summary>Specifies the theme for the bullet chart.</summary>
    public Property<FusionBulletChartChartTheme> Theme => Property<FusionBulletChartChartTheme>();

    /// <summary>specifies the tick position of the bullet chart.</summary>
    public Property<FusionBulletChartLabelsPlacement> TickPosition => Property<FusionBulletChartLabelsPlacement>();

    /// <summary>Specifies the title of the bullet chart.</summary>
    public Property<string> Title => Property<string>();

    /// <summary>Sets the title position of bullet chart.</summary>
    public Property<FusionBulletChartTextPosition> TitlePosition => Property<FusionBulletChartTextPosition>();

    /// <summary>Options for customizing the title styles of the bullet chart.</summary>
    public BulletLabelStyleModel TitleStyle => LiveObject<BulletLabelStyleModel>();

    /// <summary>Options for customizing the tooltip of the BulletChart.</summary>
    public BulletTooltipSettingsModel Tooltip => LiveObject<BulletTooltipSettingsModel>();

    /// <summary>Triggers before the bulletchart tooltip is rendered.</summary>
    public Event<IBulletchartTooltipEventArgs> TooltipRender => Event<IBulletchartTooltipEventArgs>();

    /// <summary>Default type on feature measure.</summary>
    public Property<FusionBulletChartFeatureType> Type => Property<FusionBulletChartFeatureType>();

    /// <summary>Options for customizing the color and width of the feature bar border.</summary>
    public BorderModel ValueBorder => LiveObject<BorderModel>();

    /// <summary>The DataSource field that contains the value value.</summary>
    public Property<string> ValueField => Property<string>();

    /// <summary>The stroke color for the feature measure, which can accept values in hex and rgba as valid CSS color strings.</summary>
    public Property<string?> ValueFill => Property<string?>();

    /// <summary>Options for customizing feature bar height of the bullet chart.</summary>
    public Property<double> ValueHeight => Property<double>();

    /// <summary>The width of the bullet chart as a string accepts input as both like '100px' or '100%'.</summary>
    public Property<string?> Width => Property<string?>();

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

    /// <summary>Legend module is used to render legend for the chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BulletChartLegend")]
    public sealed class BulletChartLegend : JsObject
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

    /// <summary>What EJ2 passes or holds as IBulletMouseEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IBulletMouseEventArgs")]
    public sealed class IBulletMouseEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines current mouse event target id.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Defines current mouse x location.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines current mouse y location.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>BulletTooltip module is used to render the tooltip for bullet chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BulletTooltip")]
    public sealed class BulletTooltip : JsObject
    {
        /// <summary>Mirrors EJ2's toolTipInterval.</summary>
        public Property<double> ToolTipInterval => Property<double>();

        /// <summary>To update template values in the tooltip.</summary>
        public void UpdateTemplateFn() => Method();
    }

    /// <summary>Interface for a class BulletLabelStyle.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BulletLabelStyleModel")]
    public sealed class BulletLabelStyleModel : JsObject
    {
        /// <summary>Color for the text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Default value of enable trim.</summary>
        public Property<bool> EnableTrim => Property<bool>(optional: true);

        /// <summary>FontFamily for the text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>FontStyle for the text.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>FontWeight for the text.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Maximum label width of the bullet chart.</summary>
        public Property<double?> MaximumTitleWidth => Property<double?>(optional: true);

        /// <summary>Opacity for the text.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Font size for the text.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>Text alignment.</summary>
        public Property<FusionBulletChartAlignment> TextAlignment => Property<FusionBulletChartAlignment>(optional: true);

        /// <summary>Specifies the chart title text overflow.</summary>
        public Property<FusionBulletChartTextOverflow> TextOverflow => Property<FusionBulletChartTextOverflow>(optional: true);

        /// <summary>Range color.</summary>
        public Property<bool> UseRangeColor => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class BulletDataLabel.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BulletDataLabelModel")]
    public sealed class BulletDataLabelModel : JsObject
    {
        /// <summary>Enables / Disables the visibility of the data label.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Options to customize the data label text.</summary>
        public BulletLabelStyleModel LabelStyle => LiveObject<BulletLabelStyleModel>(optional: true);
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

    /// <summary>What EJ2 passes or holds as IBulletLegendRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IBulletLegendRenderEventArgs")]
    public sealed class IBulletLegendRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current legend fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current legend shape.</summary>
        public Property<FusionBulletChartLegendShape> Shape => Property<FusionBulletChartLegendShape>();

        /// <summary>Defines the current legend text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class BulletChartLegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BulletChartLegendSettingsModel")]
    public sealed class BulletChartLegendSettingsModel : JsObject
    {
        /// <summary>Legend in chart can be aligned as follows: Near: Aligns the legend to the left of the bullet chart.</summary>
        public Property<FusionBulletChartAlignment> Alignment => Property<FusionBulletChartAlignment>(optional: true);

        /// <summary>The background color of the bullet chart legend that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options to customize the border of the bullet chart legend.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Specifies the location of the legend, relative to the bullet chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>Options to customize left, right, top and bottom margins of the bullet chart.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Opacity of the bullet chart legend.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Option to customize the padding between legend items.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Position of the legend in the bullet chart are, Auto: Places the legend based on area type.</summary>
        public Property<FusionBulletChartLegendPosition> Position => Property<FusionBulletChartLegendPosition>(optional: true);

        /// <summary>Shape height of the bullet chart legend in pixels.</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Padding between the bullet chart legend shape and text.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Shape width of the bullet chart legend in pixels.</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>TabIndex value for the bullet chart legend.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Options to customize the bullet chart legend text.</summary>
        public BulletLabelStyleModel TextStyle => LiveObject<BulletLabelStyleModel>(optional: true);

        /// <summary>If set to true, legend will be visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>interface for loaded event.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IBulletLoadedEventArgs")]
    public sealed class IBulletLoadedEventArgs : JsObject
    {
        /// <summary>name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>theme.</summary>
        public Property<FusionBulletChartChartTheme> Theme => Property<FusionBulletChartChartTheme>(optional: true);
    }

    /// <summary>Interface for a class MajorTickLinesSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MajorTickLinesSettingsModel")]
    public sealed class MajorTickLinesSettingsModel : JsObject
    {
        /// <summary>The stroke of the major tick line that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The height of the tick lines in pixels.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>It uses to apply range color to ticks and labels.</summary>
        public Property<bool> UseRangeColor => Property<bool>(optional: true);

        /// <summary>The width of the ticks in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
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

    /// <summary>What EJ2 passes or holds as Size.</summary>
    [Mirrors("@syncfusion/ej2-svg-base", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class MinorTickLinesSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "MinorTickLinesSettingsModel")]
    public sealed class MinorTickLinesSettingsModel : JsObject
    {
        /// <summary>The stroke of the major tick line that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The height of the tick lines in pixels.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>It uses to apply range color to ticks and labels.</summary>
        public Property<bool> UseRangeColor => Property<bool>(optional: true);

        /// <summary>The width of the ticks in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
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

    /// <summary>Interface for a class Range.</summary>
    [Mirrors("@syncfusion/ej2-charts", "RangeModel")]
    public sealed class RangeModel : JsObject
    {
        /// <summary>Default value for qualitative range Color.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Default value for qualitative range end value.</summary>
        public Property<double?> End => Property<double?>(optional: true);

        /// <summary>Default value for qualitative range Color.</summary>
        public Property<int?> Index => Property<int?>(optional: true);

        /// <summary>The URL for the Image that is to be displayed as a Legend icon.</summary>
        public Property<string> LegendImageUrl => Property<string>(optional: true);

        /// <summary>Default value for qualitative range name.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Range opacity.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>The shape of the legend.</summary>
        public Property<FusionBulletChartLegendShape> Shape => Property<FusionBulletChartLegendShape>(optional: true);
    }

    /// <summary>Interface for a class BulletTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "BulletTooltipSettingsModel")]
    public sealed class BulletTooltipSettingsModel : JsObject
    {
        /// <summary>Options to customize tooltip borders.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables / Disables the visibility of the tooltip.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>The fill color of the tooltip that accepts value in hex and rgba as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>The default value of tooltip template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Options to customize the ToolTip text.</summary>
        public BulletLabelStyleModel TextStyle => LiveObject<BulletLabelStyleModel>(optional: true);
    }

    /// <summary>Tooltip Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "IBulletchartTooltipEventArgs")]
    public sealed class IBulletchartTooltipEventArgs : JsObject
    {
        /// <summary>Defines the name of the Event - Read Only.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the tooltip template.</summary>
        public Property<string> Template => Property<string>(optional: true);

        /// <summary>Defines the tooltip text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();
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

    /// <summary>Interface for a class Location.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LocationModel")]
    public sealed class LocationModel : JsObject
    {
        /// <summary>Specifies the X coordinate position of the legend or tooltip in pixels.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Specifies the Y coordinate position of the legend or tooltip in pixels.</summary>
        public Property<double> Y => Property<double>(optional: true);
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
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionBulletChartDateFormatOptions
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
public sealed class FusionBulletChartNumberFormatOptions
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartAlignment>))]
public enum FusionBulletChartAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartChartTheme>))]
public enum FusionBulletChartChartTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartExportType>))]
public enum FusionBulletChartExportType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartFeatureType>))]
public enum FusionBulletChartFeatureType
{
    /// <summary>EJ2's Dot.</summary>
    [JsonStringEnumMemberName("Dot")]
    Dot,

    /// <summary>EJ2's Rect.</summary>
    [JsonStringEnumMemberName("Rect")]
    Rect,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartLabelsPlacement>))]
public enum FusionBulletChartLabelsPlacement
{
    /// <summary>EJ2's Inside.</summary>
    [JsonStringEnumMemberName("Inside")]
    Inside,

    /// <summary>EJ2's Outside.</summary>
    [JsonStringEnumMemberName("Outside")]
    Outside,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartLegendPosition>))]
public enum FusionBulletChartLegendPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartLegendShape>))]
public enum FusionBulletChartLegendShape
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartOrientationType>))]
public enum FusionBulletChartOrientationType
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionBulletChartPdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartTargetTypes>))]
public enum FusionBulletChartTargetTypes
{
    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Cross.</summary>
    [JsonStringEnumMemberName("Cross")]
    Cross,

    /// <summary>EJ2's Rect.</summary>
    [JsonStringEnumMemberName("Rect")]
    Rect,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartTextOverflow>))]
public enum FusionBulletChartTextOverflow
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBulletChartTextPosition>))]
public enum FusionBulletChartTextPosition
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
