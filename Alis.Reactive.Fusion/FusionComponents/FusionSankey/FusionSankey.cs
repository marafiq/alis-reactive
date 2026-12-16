using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A Sankey diagram: EJ2's Sankey, nodes joined by links whose width is the flow between them, that a person hovers and clicks.
/// </summary>
[Mirrors("@syncfusion/ej2-charts", "Sankey")]
public sealed class FusionSankey : FusionComponent
{
    /// <summary>Accessibility options for the component.</summary>
    public AccessibilityModel Accessibility => LiveObject<AccessibilityModel>();

    /// <summary>Triggers after the export completed.</summary>
    public Event<IAfterExportEventArgs> AfterExport => Event<IAfterExportEventArgs>();

    /// <summary>Enables export in specific scenarios.</summary>
    public Property<bool> AllowExport => Property<bool>();

    /// <summary>Options for customizing the animation.</summary>
    public AnimationModel Animation => LiveObject<AnimationModel>();

    /// <summary>Background color of the sankey diagram.</summary>
    public Property<string?> Background => Property<string?>();

    /// <summary>Background image URL of the sankey diagram.</summary>
    public Property<string?> BackgroundImage => Property<string?>();

    /// <summary>Triggers before the export gets started.</summary>
    public Event<SankeyExportEventArgs> BeforeExport => Event<SankeyExportEventArgs>();

    /// <summary>Triggers before the prints gets started.</summary>
    public Event<SankeyPrintEventArgs> BeforePrint => Event<SankeyPrintEventArgs>();

    /// <summary>Options to configure the outer border of the component.</summary>
    public BorderModel Border => LiveObject<BorderModel>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>When set to true, enables export of the diagram into supported formats.</summary>
    public Property<bool> EnableExport => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Triggers after the chart export is completed.</summary>
    public Event<SankeyExportedEventArgs> ExportCompleted => Event<SankeyExportedEventArgs>();

    /// <summary>Customize the focus border color.</summary>
    public Property<string?> FocusBorderColor => Property<string?>();

    /// <summary>Customize the focus border margin.</summary>
    public Property<double> FocusBorderMargin => Property<double>();

    /// <summary>Customize the focus border width.</summary>
    public Property<double> FocusBorderWidth => Property<double>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>The height of the sankey diagram as a string, accepting values like '100px' or '100%'.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Triggers before a label is rendered.</summary>
    public Event<SankeyLabelRenderEventArgs> LabelRendering => Event<SankeyLabelRenderEventArgs>();

    /// <summary>Customize labels using labelSettings to improve clarity and alignment with application design.</summary>
    public SankeyLabelSettingsModel LabelSettings => LiveObject<SankeyLabelSettingsModel>();

    /// <summary>Triggers when the mouse hovers over a legend item.</summary>
    public Event<SankeyLegendItemHoverEventArgs> LegendItemHover => Event<SankeyLegendItemHoverEventArgs>();

    /// <summary>Triggers before a legend item is rendered.</summary>
    public Event<SankeyLegendRenderEventArgs> LegendItemRendering => Event<SankeyLegendRenderEventArgs>();

    /// <summary>Legend configuration for the sankey diagram.</summary>
    public SankeyLegendSettingsModel LegendSettings => LiveObject<SankeyLegendSettingsModel>();

    /// <summary>Triggers when a link is clicked.</summary>
    public Event<SankeyLinkEventArgs> LinkClick => Event<SankeyLinkEventArgs>();

    /// <summary>Triggers when the mouse enters a link.</summary>
    public Event<SankeyLinkEventArgs> LinkEnter => Event<SankeyLinkEventArgs>();

    /// <summary>Triggers when the mouse leaves a link.</summary>
    public Event<SankeyLinkEventArgs> LinkLeave => Event<SankeyLinkEventArgs>();

    /// <summary>Triggers before a link is rendered.</summary>
    public Event<SankeyLinkRenderEventArgs> LinkRendering => Event<SankeyLinkRenderEventArgs>();

    /// <summary>Link style configuration for the sankey diagram.</summary>
    public SankeyLinkSettingsModel LinkStyle => LiveObject<SankeyLinkSettingsModel>();

    /// <summary>Collection of Sankey links that represent the flow between nodes.</summary>
    public LiveObjects<SankeyLinkModel> Links => LiveObjects<SankeyLinkModel>();

    /// <summary>Triggers before the sankey loads.</summary>
    public Event<SankeyLoadedEventArgs> Load => Event<SankeyLoadedEventArgs>();

    /// <summary>Triggers after the sankey has fully loaded.</summary>
    public Event<SankeyLoadedEventArgs> Loaded => Event<SankeyLoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Options to configure the margins around the component.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Triggers when a node is clicked.</summary>
    public Event<SankeyNodeEventArgs> NodeClick => Event<SankeyNodeEventArgs>();

    /// <summary>Triggers when the mouse enters a node.</summary>
    public Event<SankeyNodeEventArgs> NodeEnter => Event<SankeyNodeEventArgs>();

    /// <summary>Triggers when the mouse leaves a node.</summary>
    public Event<SankeyNodeEventArgs> NodeLeave => Event<SankeyNodeEventArgs>();

    /// <summary>Triggers before a node is rendered.</summary>
    public Event<SankeyNodeRenderEventArgs> NodeRendering => Event<SankeyNodeRenderEventArgs>();

    /// <summary>Node style configuration for the sankey diagram.</summary>
    public SankeyNodeSettingsModel NodeStyle => LiveObject<SankeyNodeSettingsModel>();

    /// <summary>Collection of Sankey nodes that represent entities in the diagram.</summary>
    public LiveObjects<SankeyNodeModel> Nodes => LiveObjects<SankeyNodeModel>();

    /// <summary>Defines the orientation of the Sankey diagram.</summary>
    public Property<FusionSankeyOrientation> Orientation => Property<FusionSankeyOrientation>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Triggers when the chart size changes.</summary>
    public Event<SankeySizeChangedEventArgs> SizeChanged => Event<SankeySizeChangedEventArgs>();

    /// <summary>The subtitle displayed below the main title.</summary>
    public Property<string> SubTitle => Property<string>();

    /// <summary>Options to customize the appearance of the subtitle text.</summary>
    public SankeyTitleStyleModel SubTitleStyle => LiveObject<SankeyTitleStyleModel>();

    /// <summary>Defines the theme of the component.</summary>
    public Property<FusionSankeyChartTheme> Theme => Property<FusionSankeyChartTheme>();

    /// <summary>The title displayed at the top of the sankey diagram.</summary>
    public Property<string> Title => Property<string>();

    /// <summary>Options to customize the appearance of the title text.</summary>
    public SankeyTitleStyleModel TitleStyle => LiveObject<SankeyTitleStyleModel>();

    /// <summary>Tooltip configuration for displaying details on hover.</summary>
    public SankeyTooltipSettingsModel Tooltip => LiveObject<SankeyTooltipSettingsModel>();

    /// <summary>Triggers before a tooltip is rendered.</summary>
    public Event<SankeyTooltipRenderEventArgs> TooltipRendering => Event<SankeyTooltipRenderEventArgs>();

    /// <summary>The width of the sankey diagram as a string, accepting values like '100px' or '100%'.</summary>
    public Property<string?> Width => Property<string?>();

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

    /// <summary>Represents event arguments for sankey chart export.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyExportEventArgs")]
    public sealed class SankeyExportEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>The height of the exported chart.</summary>
        public ReadOnly<double?> Height => ReadOnly<double?>();

        /// <summary>The width of the exported chart.</summary>
        public ReadOnly<double?> Width => ReadOnly<double?>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Represents the arguments for the print event in a sankey chart.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyPrintEventArgs")]
    public sealed class SankeyPrintEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the HTML content to be printed.</summary>
        public ElementObject HtmlContent => LiveObject<ElementObject>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Event arguments for export completion.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyExportedEventArgs")]
    public sealed class SankeyExportedEventArgs : JsObject
    {
        /// <summary>Specifies the exported Base64 string.</summary>
        public Property<string?> Base64 => Property<string?>();

        /// <summary>Specifies the exported data URL.</summary>
        public Property<string?> DataUrl => Property<string?>();
    }

    /// <summary>Event arguments for label rendering.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLabelRenderEventArgs")]
    public sealed class SankeyLabelRenderEventArgs : JsObject
    {
        /// <summary>Defines the text style for the label.</summary>
        public SankeyTextStyle LabelStyle => LiveObject<SankeyTextStyle>();

        /// <summary>The link associated with this label (if you support link labels now or in future).</summary>
        public SankeyLink Link => LiveObject<SankeyLink>(optional: true, nullable: true);

        /// <summary>Represents the node associated with the label.</summary>
        public SankeyNode Node => LiveObject<SankeyNode>();

        /// <summary>The current label text to be rendered.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SankeyLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLabelSettingsModel")]
    public sealed class SankeyLabelSettingsModel : JsObject
    {
        /// <summary>Sets text color for labels.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Applies a specific font family to labels.</summary>
        public Property<string?> FontFamily => Property<string?>(optional: true);

        /// <summary>Controls label size.</summary>
        public WriteOnly<double> FontSizeNumber => WriteOnly<double>(name: "fontSize", optional: true);

        /// <summary>Controls label size.</summary>
        public WriteOnly<string> FontSize => WriteOnly<string>(optional: true);

        /// <summary>Enables text styles such as italic.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Sets text weight (for example, 400 for normal, 700 for bold).</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Adds space around text for better placement.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Shows or hides labels.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Event arguments for legend item hover.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLegendItemHoverEventArgs")]
    public sealed class SankeyLegendItemHoverEventArgs : JsObject
    {
        /// <summary>Represents the node associated with the hovered legend item.</summary>
        public SankeyNode Node => LiveObject<SankeyNode>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Event arguments for legend item rendering.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLegendRenderEventArgs")]
    public sealed class SankeyLegendRenderEventArgs : JsObject
    {
        /// <summary>Specifies the fill color applied to the legend shape.</summary>
        public Property<string?> Fill => Property<string?>();

        /// <summary>Specifies the text displayed for the legend item.</summary>
        public Property<string?> Text => Property<string?>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SankeyLegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLegendSettingsModel")]
    public sealed class SankeyLegendSettingsModel : JsObject
    {
        /// <summary>Background color of the legend.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Options for customizing the border of the legend.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables highlighting of legend items on interaction.</summary>
        public Property<bool> EnableHighlight => Property<bool>(optional: true);

        /// <summary>Specifies the height of the legend.</summary>
        public Property<string?> Height => Property<string?>(optional: true);

        /// <summary>Specifies whether the legend layout should be inverted.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Padding between legend items.</summary>
        public Property<double?> ItemPadding => Property<double?>(optional: true);

        /// <summary>Specifies the location of the legend relative to the Sankey chart.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>Options to configure the margins around the component.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Opacity of the legend container.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Padding around the legend container.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Specifies the position of the legend in the chart.</summary>
        public Property<FusionSankeyLegendPosition> Position => Property<FusionSankeyLegendPosition>(optional: true);

        /// <summary>Specifies whether the legend items should be displayed in reverse order.</summary>
        public Property<bool> Reverse => Property<bool>(optional: true);

        /// <summary>Size of the legend shape (icon).</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Padding between the legend shape and its text.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Size of the legend shape (icon).</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>Defines the text styling options applied to legend labels in the Sankey diagram.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Title text for the legend.</summary>
        public Property<string?> Title => Property<string?>(optional: true);

        /// <summary>Defines the font styling used for rendering the legend title in the Sankey diagram.</summary>
        public FontModel TitleStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Enables or disables the legend display.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the legend.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>Event arguments for link click, enter, and leave events.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLinkEventArgs")]
    public sealed class SankeyLinkEventArgs : JsObject
    {
        /// <summary>Represents the link involved in the event.</summary>
        public SankeyLink Link => LiveObject<SankeyLink>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Event arguments for link rendering.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLinkRenderEventArgs")]
    public sealed class SankeyLinkRenderEventArgs : JsObject
    {
        /// <summary>Specifies the fill color for the link.</summary>
        public Property<string?> Fill => Property<string?>();

        /// <summary>Represents the link being rendered.</summary>
        public SankeyLink Link => LiveObject<SankeyLink>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SankeyLinkSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLinkSettingsModel")]
    public sealed class SankeyLinkSettingsModel : JsObject
    {
        /// <summary>Specifies the color blending type for the links.</summary>
        public Property<FusionSankeyColorType> ColorType => Property<FusionSankeyColorType>(optional: true);

        /// <summary>Link curvature factor (0..1), 0 = straight line, 1 = full curve.</summary>
        public Property<double> Curvature => Property<double>(optional: true);

        /// <summary>Specifies the opacity of the link when highlighted.</summary>
        public Property<double> HighlightOpacity => Property<double>(optional: true);

        /// <summary>Specifies the opacity of the link when inactive.</summary>
        public Property<double> InactiveOpacity => Property<double>(optional: true);

        /// <summary>Specifies the opacity of the link.</summary>
        public Property<double> Opacity => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SankeyLink.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLinkModel")]
    public sealed class SankeyLinkModel : JsObject
    {
        /// <summary>Specifies the unique identifier of the source node for this link.</summary>
        public Property<string?> SourceId => Property<string?>(optional: true);

        /// <summary>Specifies the unique identifier of the target node for this link.</summary>
        public Property<string?> TargetId => Property<string?>(optional: true);

        /// <summary>Defines the weight or value of the link.</summary>
        public Property<double?> Value => Property<double?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SankeyLoadedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLoadedEventArgs")]
    public sealed class SankeyLoadedEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the theme applied to the sankey chart, if available.</summary>
        public Property<FusionSankeyChartTheme> Theme => Property<FusionSankeyChartTheme>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Event arguments for node click, enter, and leave events.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyNodeEventArgs")]
    public sealed class SankeyNodeEventArgs : JsObject
    {
        /// <summary>Represents the node involved in the event.</summary>
        public SankeyNode Node => LiveObject<SankeyNode>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Event arguments for node rendering.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyNodeRenderEventArgs")]
    public sealed class SankeyNodeRenderEventArgs : JsObject
    {
        /// <summary>Specifies the fill color for the node.</summary>
        public Property<string?> Fill => Property<string?>();

        /// <summary>Represents the node being rendered.</summary>
        public SankeyNode Node => LiveObject<SankeyNode>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SankeyNodeSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyNodeSettingsModel")]
    public sealed class SankeyNodeSettingsModel : JsObject
    {
        /// <summary>Specifies the fill color of the node.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Specifies the opacity of the node when highlighted.</summary>
        public Property<double> HighlightOpacity => Property<double>(optional: true);

        /// <summary>Specifies the opacity of the node when inactive.</summary>
        public Property<double> InactiveOpacity => Property<double>(optional: true);

        /// <summary>Specifies the opacity of the node.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the padding around the node content.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Specifies the stroke color of the node.</summary>
        public Property<string> Stroke => Property<string>(optional: true);

        /// <summary>Specifies the stroke width of the node.</summary>
        public Property<double> StrokeWidth => Property<double>(optional: true);

        /// <summary>Specifies the width of the node rectangle in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SankeyNode.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyNodeModel")]
    public sealed class SankeyNodeModel : JsObject
    {
        /// <summary>Specifies the color applied to the node.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>A unique string identifier for the node.</summary>
        public Property<string?> Id => Property<string?>(optional: true);

        /// <summary>Options for customizing the data label of the Sankey node.</summary>
        public SankeyDataLabelModel Label => LiveObject<SankeyDataLabelModel>(optional: true);

        /// <summary>Specifies a custom offset position for the node.</summary>
        public Property<double> Offset => Property<double>(optional: true);
    }

    /// <summary>Event arguments for size change.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeySizeChangedEventArgs")]
    public sealed class SankeySizeChangedEventArgs : JsObject
    {
        /// <summary>Represents the current size of the chart.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Represents the previous size of the chart.</summary>
        public Size PreviousSize => LiveObject<Size>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SankeyTitleStyle.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyTitleStyleModel")]
    public sealed class SankeyTitleStyleModel : JsObject
    {
        /// <summary>Specifies the color of the title text.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Specifies the font family for the title text.</summary>
        public Property<string?> FontFamily => Property<string?>(optional: true);

        /// <summary>Specifies the font style for the title text.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Specifies the weight of the title text.</summary>
        public Property<string?> FontWeight => Property<string?>(optional: true);

        /// <summary>Specifies the opacity of the title text.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the font size for the title text.</summary>
        public Property<string?> Size => Property<string?>(optional: true);

        /// <summary>The textAlignment property determines how the text is aligned within the specified area.</summary>
        public Property<FusionSankeyAlignment> TextAlignment => Property<FusionSankeyAlignment>(optional: true);
    }

    /// <summary>Interface for a class SankeyTooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyTooltipSettingsModel")]
    public sealed class SankeyTooltipSettingsModel : JsObject
    {
        /// <summary>Duration of the tooltip show animation (in ms).</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Enables or disables the tooltip display.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Enables or disables tooltip animation.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Duration of the tooltip fade-out animation (in ms).</summary>
        public Property<double> FadeOutDuration => Property<double>(optional: true);

        /// <summary>Specifies the mode for the fade-out animation when hiding the tooltip.</summary>
        public Property<FusionSankeySankeyTooltipFadeOutMode> FadeOutMode => Property<FusionSankeySankeyTooltipFadeOutMode>(optional: true);

        /// <summary>Background fill color of the tooltip.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Format string for link tooltips.</summary>
        public Property<string> LinkFormat => Property<string>(optional: true);

        /// <summary>Custom template or rendering function for link tooltips.</summary>
        public WriteOnly<string> LinkTemplate => WriteOnly<string>(optional: true);

        /// <summary>Format string for node tooltips.</summary>
        public Property<string> NodeFormat => Property<string>(optional: true);

        /// <summary>Custom template or rendering function for node tooltips.</summary>
        public WriteOnly<string> NodeTemplate => WriteOnly<string>(optional: true);

        /// <summary>Opacity of the tooltip container.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Text style used within the tooltip.</summary>
        public SankeyTextStyle TextStyle => LiveObject<SankeyTextStyle>(optional: true, nullable: true);
    }

    /// <summary>Event arguments for tooltip rendering.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyTooltipRenderEventArgs")]
    public sealed class SankeyTooltipRenderEventArgs : JsObject
    {
        /// <summary>Represents the link associated with the tooltip.</summary>
        public SankeyLink Link => LiveObject<SankeyLink>(nullable: true);

        /// <summary>Represents the node associated with the tooltip.</summary>
        public SankeyNode Node => LiveObject<SankeyNode>(nullable: true);

        /// <summary>Specifies the tooltip text.</summary>
        public Property<string?> Text => Property<string?>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Represents a text style configuration used across various Sankey elements.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyTextStyle")]
    public sealed class SankeyTextStyle : JsObject
    {
        /// <summary>Specifies the color of the text.</summary>
        public Property<string?> Color => Property<string?>();

        /// <summary>Specifies the font family for the text.</summary>
        public Property<string?> FontFamily => Property<string?>();

        /// <summary>Specifies the font size for the text.</summary>
        public Property<string?> FontSize => Property<string?>();

        /// <summary>Specifies the font style for the text.</summary>
        public Property<string?> FontStyle => Property<string?>();

        /// <summary>Specifies the weight of the text.</summary>
        public Property<string?> FontWeight => Property<string?>();
    }

    /// <summary>Represents a single link (edge) in a Sankey diagram.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyLink")]
    public sealed class SankeyLink : JsObject
    {
        /// <summary>Specifies the unique identifier of the source node for this link.</summary>
        public Property<string?> SourceId => Property<string?>();

        /// <summary>Specifies the unique identifier of the target node for this link.</summary>
        public Property<string?> TargetId => Property<string?>();

        /// <summary>Defines the weight or value of the link.</summary>
        public Property<double?> Value => Property<double?>();
    }

    /// <summary>Defines a Sankey node item.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyNode")]
    public sealed class SankeyNode : JsObject
    {
        /// <summary>Specifies the color applied to the node.</summary>
        public Property<string?> Color => Property<string?>();

        /// <summary>A unique string identifier for the node.</summary>
        public Property<string?> Id => Property<string?>();

        /// <summary>Options for customizing the data label of the Sankey node.</summary>
        public SankeyDataLabelModel Label => LiveObject<SankeyDataLabelModel>();

        /// <summary>Specifies a custom offset position for the node.</summary>
        public Property<double> Offset => Property<double>();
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
        public Property<FusionSankeyAlignment> TextAlignment => Property<FusionSankeyAlignment>(optional: true);

        /// <summary>Specifies how the chart title text should handle overflow.</summary>
        public Property<FusionSankeyTextOverflow> TextOverflow => Property<FusionSankeyTextOverflow>(optional: true);
    }

    /// <summary>Interface for a class SankeyDataLabel.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SankeyDataLabelModel")]
    public sealed class SankeyDataLabelModel : JsObject
    {
        /// <summary>Adds space around text for better placement.</summary>
        public Property<double?> Padding => Property<double?>(optional: true);

        /// <summary>Options for customizing the data label of the Sankey node.</summary>
        public Property<string> Text => Property<string>(optional: true);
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
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSankeyAlignment>))]
public enum FusionSankeyAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSankeyChartTheme>))]
public enum FusionSankeyChartTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSankeyColorType>))]
public enum FusionSankeyColorType
{
    /// <summary>EJ2's Blend.</summary>
    [JsonStringEnumMemberName("Blend")]
    Blend,

    /// <summary>EJ2's Source.</summary>
    [JsonStringEnumMemberName("Source")]
    Source,

    /// <summary>EJ2's Target.</summary>
    [JsonStringEnumMemberName("Target")]
    Target,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSankeyLegendPosition>))]
public enum FusionSankeyLegendPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSankeyOrientation>))]
public enum FusionSankeyOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSankeySankeyTooltipFadeOutMode>))]
public enum FusionSankeySankeyTooltipFadeOutMode
{
    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's Move.</summary>
    [JsonStringEnumMemberName("Move")]
    Move,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSankeyTextOverflow>))]
public enum FusionSankeyTextOverflow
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
