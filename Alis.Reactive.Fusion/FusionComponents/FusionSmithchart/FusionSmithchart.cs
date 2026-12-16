using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A Smith chart: EJ2's Smithchart, impedance points drawn on resistance and reactance circles that a person hovers.
/// </summary>
[Mirrors("@syncfusion/ej2-charts", "Smithchart")]
public sealed class FusionSmithchart : FusionComponent
{
    /// <summary>Triggers after the animation completed.</summary>
    public Event<ISmithchartAnimationCompleteEventArgs> AnimationComplete => Event<ISmithchartAnimationCompleteEventArgs>();

    /// <summary>Triggers before the axis label is rendered.</summary>
    public Event<ISmithchartAxisLabelRenderEventArgs> AxisLabelRender => Event<ISmithchartAxisLabelRenderEventArgs>();

    /// <summary>The background color of the smithchart.</summary>
    public Property<string> Background => Property<string>();

    /// <summary>Triggers before the prints gets started.</summary>
    public Event<ISmithchartPrintEventArgs> BeforePrint => Event<ISmithchartPrintEventArgs>();

    /// <summary>options for customizing border.</summary>
    public SmithchartBorderModel Border => LiveObject<SmithchartBorderModel>();

    /// <summary>area bounds.</summary>
    public SmithchartRect Bounds => LiveObject<SmithchartRect>();

    /// <summary>Mirrors EJ2's chartArea.</summary>
    public SmithchartRect ChartArea => LiveObject<SmithchartRect>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>To destroy the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Spacing between elements.</summary>
    public Property<double> ElementSpacing => Property<double>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Handles the export method for the smith chart control.</summary>
    public void Export(Arg<FusionSmithchartSmithchartExportType> type, Arg<string> fileName, Arg<FusionSmithchartPdfPageOrientation> orientation) => Method([type, fileName, orientation]);

    /// <summary>Handles the export method for the smith chart control.</summary>
    public void Export(Arg<FusionSmithchartSmithchartExportType> type, Arg<string> fileName) => Method([type, fileName]);

    /// <summary>options for customizing margin.</summary>
    public SmithchartFontModel Font => LiveObject<SmithchartFontModel>();

    /// <summary>Get component name.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>height for smithchart.</summary>
    public Property<string> Height => Property<string>();

    /// <summary>Options to configure the horizontal axis.</summary>
    public SmithchartAxisModel HorizontalAxis => LiveObject<SmithchartAxisModel>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>legend bounds.</summary>
    public SmithchartRect LegendBounds => LiveObject<SmithchartRect>();

    /// <summary>Triggers before the legend is rendered.</summary>
    public Event<ISmithchartLegendRenderEventArgs> LegendRender => Event<ISmithchartLegendRenderEventArgs>();

    /// <summary>options for customizing legend.</summary>
    public SmithchartLegendSettingsModel LegendSettings => LiveObject<SmithchartLegendSettingsModel>();

    /// <summary>Triggers before smithchart rendered.</summary>
    public Event<ISmithchartLoadEventArgs> Load => Event<ISmithchartLoadEventArgs>();

    /// <summary>Triggers after smithchart rendered.</summary>
    public Event<ISmithchartLoadedEventArgs> Loaded => Event<ISmithchartLoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>options for customizing margin.</summary>
    public SmithchartMarginModel Margin => LiveObject<SmithchartMarginModel>();

    /// <summary>Mirrors EJ2's mouseEnd.</summary>
    public void MouseEnd(TypedSource<PointerEvent> e) => Method([(Arg<PointerEvent>)e]);

    /// <summary>Mirrors EJ2's mouseMove.</summary>
    public void MouseMove(TypedSource<PointerEvent> e) => Method([(Arg<PointerEvent>)e]);

    /// <summary>Mirrors EJ2's print.</summary>
    public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

    /// <summary>Mirrors EJ2's print.</summary>
    public void Print(Arg<string> id) => Method([id]);

    /// <summary>Mirrors EJ2's print.</summary>
    public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

    /// <summary>Mirrors EJ2's print.</summary>
    public void Print() => Method();

    /// <summary>Options to configure the vertical axis.</summary>
    public SmithchartAxisModel RadialAxis => LiveObject<SmithchartAxisModel>();

    /// <summary>Spacing between elements.</summary>
    public Property<double> Radius => Property<double>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>render type of smithchart.</summary>
    public Property<FusionSmithchartRenderType> RenderType => Property<FusionSmithchartRenderType>();

    /// <summary>options for customizing series.</summary>
    public LiveObjects<SmithchartSeriesModel> Series => LiveObjects<SmithchartSeriesModel>();

    /// <summary>Triggers before the series is rendered.</summary>
    public Event<ISmithchartSeriesRenderEventArgs> SeriesRender => Event<ISmithchartSeriesRenderEventArgs>();

    /// <summary>Mirrors EJ2's setTabIndex.</summary>
    public void SetTabIndex(TypedSource<HTMLElement> previousElement, TypedSource<HTMLElement> currentElement) => Method([(Arg<HTMLElement>)previousElement, (Arg<HTMLElement>)currentElement]);

    /// <summary>smithchartLegendModule is used to add legend to the smithchart.</summary>
    public SmithchartLegend SmithchartLegendModule => LiveObject<SmithchartLegend>();

    /// <summary>To handle the click event for the smithchart.</summary>
    public void SmithchartOnClick(TypedSource<EventObject> e) => Method([(Arg<EventObject>)e]);

    /// <summary>To handle the window resize event on smithchart.</summary>
    public MethodResult<bool> SmithchartOnResize() => Method<bool>();

    /// <summary>Triggers before the sub-title is rendered.</summary>
    public Event<ISubTitleRenderEventArgs> SubtitleRender => Event<ISubTitleRenderEventArgs>();

    /// <summary>Triggers before the datalabel text is rendered.</summary>
    public Event<ISmithchartTextRenderEventArgs> TextRender => Event<ISmithchartTextRenderEventArgs>();

    /// <summary>theme for smithchart.</summary>
    public Property<FusionSmithchartSmithchartTheme> Theme => Property<FusionSmithchartSmithchartTheme>();

    /// <summary>options for customizing title.</summary>
    public TitleModel Title => LiveObject<TitleModel>();

    /// <summary>Triggers before the title is rendered.</summary>
    public Event<ITitleRenderEventArgs> TitleRender => Event<ITitleRenderEventArgs>();

    /// <summary>Triggers before the tooltip rendering.</summary>
    public Event<ISmithChartTooltipEventArgs> TooltipRender => Event<ISmithChartTooltipEventArgs>();

    /// <summary>tooltipRenderModule is used to add tooltip to the smithchart.</summary>
    public TooltipRenderObject TooltipRenderModule => LiveObject<TooltipRenderObject>();

    /// <summary>width for smithchart.</summary>
    public Property<string> Width => Property<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>What EJ2 passes or holds as ISmithchartAnimationCompleteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithchartAnimationCompleteEventArgs")]
    public sealed class ISmithchartAnimationCompleteEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the Axis Label Render Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithchartAxisLabelRenderEventArgs")]
    public sealed class ISmithchartAxisLabelRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current axis label text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the current axis label x location.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current axis label y location.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as ISmithchartPrintEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithchartPrintEventArgs")]
    public sealed class ISmithchartPrintEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's htmlContent.</summary>
        public ElementObject HtmlContent => LiveObject<ElementObject>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Mirrors EJ2's htmlContent.</summary>
        public ReadOnly<ElementObject> HtmlContentSource => ReadOnly<ElementObject>(name: "htmlContent");
    }

    /// <summary>Interface for a class SmithchartBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartBorderModel")]
    public sealed class SmithchartBorderModel : JsObject
    {
        /// <summary>color for smithchart border .</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>opacity for smithchart border.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>width for smithchart border.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Internal use of type rect.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartRect")]
    public sealed class SmithchartRect : JsObject
    {
        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>x value for rect.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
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

    /// <summary>Interface for a class SmithchartFont.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartFontModel")]
    public sealed class SmithchartFontModel : JsObject
    {
        /// <summary>Color for the text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>font family for text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>font style for text.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>font weight for text.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>font opacity for text.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>font size for text.</summary>
        public Property<string> Size => Property<string>(optional: true);
    }

    /// <summary>Interface for a class SmithchartAxis.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartAxisModel")]
    public sealed class SmithchartAxisModel : JsObject
    {
        /// <summary>Options for customizing axis lines.</summary>
        public SmithchartAxisLineModel AxisLine => LiveObject<SmithchartAxisLineModel>(optional: true);

        /// <summary>axis labels will be hide when overlap with each other.</summary>
        public Property<FusionSmithchartSmithchartLabelIntersectAction> LabelIntersectAction => Property<FusionSmithchartSmithchartLabelIntersectAction>(optional: true);

        /// <summary>position of axis line.</summary>
        public Property<FusionSmithchartAxisLabelPosition> LabelPosition => Property<FusionSmithchartAxisLabelPosition>(optional: true);

        /// <summary>Options for customizing font.</summary>
        public SmithchartFontModel LabelStyle => LiveObject<SmithchartFontModel>(optional: true);

        /// <summary>Options for customizing major grid lines.</summary>
        public SmithchartMajorGridLinesModel MajorGridLines => LiveObject<SmithchartMajorGridLinesModel>(optional: true);

        /// <summary>Options for customizing minor grid lines.</summary>
        public SmithchartMinorGridLinesModel MinorGridLines => LiveObject<SmithchartMinorGridLinesModel>(optional: true);

        /// <summary>visibility of axis.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Specifies the Legend Render Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithchartLegendRenderEventArgs")]
    public sealed class ISmithchartLegendRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current legend fill color.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current legend shape.</summary>
        public Property<string> Shape => Property<string>();

        /// <summary>Defines the current legend text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class SmithchartLegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartLegendSettingsModel")]
    public sealed class SmithchartLegendSettingsModel : JsObject
    {
        /// <summary>alignment for legend.</summary>
        public Property<FusionSmithchartSmithchartAlignment> Alignment => Property<FusionSmithchartSmithchartAlignment>(optional: true);

        /// <summary>options for customizing legend border.</summary>
        public LegendBorderModel Border => LiveObject<LegendBorderModel>(optional: true);

        /// <summary>columnCount for legend.</summary>
        public Property<int?> ColumnCount => Property<int?>(optional: true);

        /// <summary>description for legend.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>height for legend.</summary>
        public Property<double?> Height => Property<double?>(optional: true);

        /// <summary>spacing between legend item.</summary>
        public Property<double> ItemPadding => Property<double>(optional: true);

        /// <summary>options for customizing legend item style.</summary>
        public LegendItemStyleModel ItemStyle => LiveObject<LegendItemStyleModel>(optional: true);

        /// <summary>options for customizing legend location.</summary>
        public LegendLocationModel Location => LiveObject<LegendLocationModel>(optional: true);

        /// <summary>position for legend.</summary>
        public Property<string> Position => Property<string>(optional: true);

        /// <summary>rowCount for legend.</summary>
        public Property<int?> RowCount => Property<int?>(optional: true);

        /// <summary>shape for legend.</summary>
        public Property<string> Shape => Property<string>(optional: true);

        /// <summary>Padding between the legend shape and text.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>options for customizing font.</summary>
        public SmithchartFont TextStyle => LiveObject<SmithchartFont>(optional: true);

        /// <summary>options for customizing legend title.</summary>
        public LegendTitleModel Title => LiveObject<LegendTitleModel>(optional: true);

        /// <summary>If set to true, series' visibility collapses based on the legend visibility.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>visibility for legend.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>width for legend.</summary>
        public Property<double?> Width => Property<double?>(optional: true);
    }

    /// <summary>Specifies the Load Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithchartLoadEventArgs")]
    public sealed class ISmithchartLoadEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the Loaded Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithchartLoadedEventArgs")]
    public sealed class ISmithchartLoadedEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SmithchartMargin.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartMarginModel")]
    public sealed class SmithchartMarginModel : JsObject
    {
        /// <summary>bottom margin of chartArea.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>left margin of chartArea.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>right margin of chartArea.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>top margin of chartArea.</summary>
        public Property<double> Top => Property<double>(optional: true);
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

    /// <summary>Interface for a class SmithchartSeries.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartSeriesModel")]
    public sealed class SmithchartSeriesModel : JsObject
    {
        /// <summary>perform animation of series based on animation duration.</summary>
        public Property<string> AnimationDuration => Property<string>(optional: true);

        /// <summary>Specifies the dataSource.</summary>
        public Property<IReadOnlyList<TRow>?> DataSource<TRow>() => Property<IReadOnlyList<TRow>?>(optional: true);

        /// <summary>enable or disable the animation of series.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>avoid the overlap of dataLabels.</summary>
        public Property<bool> EnableSmartLabels => Property<bool>(optional: true);

        /// <summary>color for series.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>options for customizing marker.</summary>
        public SeriesMarkerModel Marker => LiveObject<SeriesMarkerModel>(optional: true);

        /// <summary>The name of the series visible in legend.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>opacity for series.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>points for series.</summary>
        public LiveObjects<ISmithChartPoint> Points => LiveObjects<ISmithChartPoint>(optional: true);

        /// <summary>reactance name for dataSource.</summary>
        public Property<string> Reactance => Property<string>(optional: true);

        /// <summary>resistance name for dataSource.</summary>
        public Property<string> Resistance => Property<string>(optional: true);

        /// <summary>options for customizing tooltip.</summary>
        public SeriesTooltipModel Tooltip => LiveObject<SeriesTooltipModel>(optional: true);

        /// <summary>tooltip mapping name for the series.</summary>
        public Property<string> TooltipMappingName => Property<string>(optional: true);

        /// <summary>visibility for series.</summary>
        public Property<string> Visibility => Property<string>(optional: true);

        /// <summary>width for series.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Specifies the Series Render Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithchartSeriesRenderEventArgs")]
    public sealed class ISmithchartSeriesRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the current series fill.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines name of the event.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as SmithchartLegend.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartLegend")]
    public sealed class SmithchartLegend : JsObject
    {
        /// <summary>Mirrors EJ2's legendActualBounds.</summary>
        public SmithchartRect LegendActualBounds => LiveObject<SmithchartRect>();

        /// <summary>Mirrors EJ2's legendGroup.</summary>
        public ElementObject LegendGroup => LiveObject<ElementObject>();

        /// <summary>legend rendering.</summary>
        public ElementObject LegendItemGroup => LiveObject<ElementObject>();

        /// <summary>Mirrors EJ2's legendSeries.</summary>
        public LiveObjects<LegendSeries> LegendSeries => LiveObjects<LegendSeries>();

        /// <summary>Mirrors EJ2's legendGroup.</summary>
        public ReadOnly<ElementObject> LegendGroupSource => ReadOnly<ElementObject>(name: "legendGroup");

        /// <summary>legend rendering.</summary>
        public ReadOnly<ElementObject> LegendItemGroupSource => ReadOnly<ElementObject>(name: "legendItemGroup");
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

    /// <summary>Specifies the SubTitle Render Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISubTitleRenderEventArgs")]
    public sealed class ISubTitleRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current subtitle text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the current subtitle text x location.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current subtitle text y location.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the Text Render Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithchartTextRenderEventArgs")]
    public sealed class ISmithchartTextRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current datalabel pointIndex.</summary>
        public Property<int> PointIndex => Property<int>();

        /// <summary>Defines the current datalabel seriesIndex.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Defines the current datalabel text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the current datalabel text x location.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current datalabel text y location.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Interface for a class Title.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TitleModel")]
    public sealed class TitleModel : JsObject
    {
        /// <summary>description for title.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>trim the title.</summary>
        public Property<bool> EnableTrim => Property<bool>(optional: true);

        /// <summary>options for customizing title font.</summary>
        public SmithchartFontModel Font => LiveObject<SmithchartFontModel>(optional: true);

        /// <summary>maximum width of the sub title.</summary>
        public Property<double?> MaximumWidth => Property<double?>(optional: true);

        /// <summary>options for customizing sub title.</summary>
        public SubtitleModel Subtitle => LiveObject<SubtitleModel>(optional: true);

        /// <summary>text for title.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>text alignment for title.</summary>
        public Property<FusionSmithchartSmithchartAlignment> TextAlignment => Property<FusionSmithchartSmithchartAlignment>(optional: true);

        /// <summary>options for customizing title text.</summary>
        public SmithchartFontModel TextStyle => LiveObject<SmithchartFontModel>(optional: true);

        /// <summary>visibility for title.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Specifies the Title Render Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ITitleRenderEventArgs")]
    public sealed class ITitleRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the current title text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the current title text x location.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Defines the current title text y location.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as ISmithChartTooltipEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithChartTooltipEventArgs")]
    public sealed class ISmithChartTooltipEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the headerText of tooltip.</summary>
        public Property<string> HeaderText => Property<string>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines point of the tooltip.</summary>
        public ISmithChartPoint Point => LiveObject<ISmithChartPoint>();

        /// <summary>template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Defines the tooltip text.</summary>
        public Property<IReadOnlyList<string>> Text => Property<IReadOnlyList<string>>();
    }

    /// <summary>To render tooltip.</summary>
    [Mirrors("@syncfusion/ej2-charts", "TooltipRender")]
    public sealed class TooltipRenderObject : JsObject
    {
        /// <summary>Mirrors EJ2's mouseX.</summary>
        public Property<double> MouseX => Property<double>();

        /// <summary>Mirrors EJ2's mouseY.</summary>
        public Property<double> MouseY => Property<double>();

        /// <summary>To define the tooltip element.</summary>
        public Tooltip TooltipElement => LiveObject<Tooltip>();
    }

    /// <summary>Interface for a class SmithchartAxisLine.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartAxisLineModel")]
    public sealed class SmithchartAxisLineModel : JsObject
    {
        /// <summary>option for customizing the axisLine color.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The dash array of the axis line.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>visibility of axis line.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>width of the axis lines.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SmithchartMajorGridLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartMajorGridLinesModel")]
    public sealed class SmithchartMajorGridLinesModel : JsObject
    {
        /// <summary>option for customizing the majorGridLine color.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>The dash array of the major grid lines.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>opacity of major grid lines.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>visibility of major grid lines.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>width of the major grid lines.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SmithchartMinorGridLines.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartMinorGridLinesModel")]
    public sealed class SmithchartMinorGridLinesModel : JsObject
    {
        /// <summary>option for customizing the minorGridLine color.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>count of minor grid lines.</summary>
        public Property<int> Count => Property<int>(optional: true);

        /// <summary>The dash array of the minor grid lines.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>visibility of minor grid lines.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>width of the minor grid lines.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class LegendBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LegendBorderModel")]
    public sealed class LegendBorderModel : JsObject
    {
        /// <summary>border color for legend.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>border width for legend.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class LegendItemStyle.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LegendItemStyleModel")]
    public sealed class LegendItemStyleModel : JsObject
    {
        /// <summary>options for customizing legend item style border.</summary>
        public LegendItemStyleBorderModel Border => LiveObject<LegendItemStyleBorderModel>(optional: true);

        /// <summary>specify the height for legend item.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>specify the width for legend item.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class LegendLocation.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LegendLocationModel")]
    public sealed class LegendLocationModel : JsObject
    {
        /// <summary>x location for legend.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>y location for legend.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SmithchartFont.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartFont")]
    public sealed class SmithchartFont : JsObject
    {
        /// <summary>Color for the text.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>font family for text.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>font style for text.</summary>
        public Property<string> FontStyle => Property<string>();

        /// <summary>font weight for text.</summary>
        public Property<string> FontWeight => Property<string>();

        /// <summary>font opacity for text.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>font size for text.</summary>
        public Property<string> Size => Property<string>();
    }

    /// <summary>Interface for a class LegendTitle.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LegendTitleModel")]
    public sealed class LegendTitleModel : JsObject
    {
        /// <summary>description for legend title.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>text for legend title.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>alignment for legend title.</summary>
        public Property<FusionSmithchartSmithchartAlignment> TextAlignment => Property<FusionSmithchartSmithchartAlignment>(optional: true);

        /// <summary>options for customizing font.</summary>
        public SmithchartFont TextStyle => LiveObject<SmithchartFont>(optional: true);

        /// <summary>visibility for legend title.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class SeriesMarker.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesMarkerModel")]
    public sealed class SeriesMarkerModel : JsObject
    {
        /// <summary>options for customizing marker border.</summary>
        public SeriesMarkerBorderModel Border => LiveObject<SeriesMarkerBorderModel>(optional: true);

        /// <summary>options for customizing marker data label.</summary>
        public SeriesMarkerDataLabelModel DataLabel => LiveObject<SeriesMarkerDataLabelModel>(optional: true);

        /// <summary>color for marker.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>height for marker.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Url for the image that is to be displayed as marker.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>opacity for marker.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>shape for marker.</summary>
        public Property<string> Shape => Property<string>(optional: true);

        /// <summary>visibility for marker.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>width for marker.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ISmithChartPoint.</summary>
    [Mirrors("@syncfusion/ej2-charts", "ISmithChartPoint")]
    public sealed class ISmithChartPoint : JsObject
    {
        /// <summary>Mirrors EJ2's reactance.</summary>
        public Property<double> Reactance => Property<double>();

        /// <summary>Mirrors EJ2's resistance.</summary>
        public Property<double> Resistance => Property<double>();

        /// <summary>Mirrors EJ2's tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
    }

    /// <summary>Interface for a class SeriesTooltip.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesTooltipModel")]
    public sealed class SeriesTooltipModel : JsObject
    {
        /// <summary>options for customizing tooltip border.</summary>
        public SeriesTooltipBorderModel Border => LiveObject<SeriesTooltipBorderModel>(optional: true);

        /// <summary>color for tooltip.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>opacity for tooltip.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>template for tooltip.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>visibility of tooltip.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as LegendSeries.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LegendSeries")]
    public sealed class LegendSeries : JsObject
    {
        /// <summary>Mirrors EJ2's bounds.</summary>
        public SmithchartSize Bounds => LiveObject<SmithchartSize>();

        /// <summary>Mirrors EJ2's fill.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Mirrors EJ2's seriesIndex.</summary>
        public Property<int> SeriesIndex => Property<int>();

        /// <summary>Mirrors EJ2's shape.</summary>
        public Property<string> Shape => Property<string>();

        /// <summary>Mirrors EJ2's text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class Subtitle.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SubtitleModel")]
    public sealed class SubtitleModel : JsObject
    {
        /// <summary>description for sub title.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>trim the sub title.</summary>
        public Property<bool> EnableTrim => Property<bool>(optional: true);

        /// <summary>maximum width of the sub title.</summary>
        public Property<double?> MaximumWidth => Property<double?>(optional: true);

        /// <summary>text for sub title.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>text alignment for sub title.</summary>
        public Property<FusionSmithchartSmithchartAlignment> TextAlignment => Property<FusionSmithchartSmithchartAlignment>(optional: true);

        /// <summary>options for customizing sub title font.</summary>
        public SmithchartFontModel TextStyle => LiveObject<SmithchartFontModel>(optional: true);

        /// <summary>visibility for sub title.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Represents the Tooltip control.</summary>
    [Mirrors("@syncfusion/ej2-svg-base", "Tooltip")]
    public sealed class Tooltip : EventedObject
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

    /// <summary>Interface for a class LegendItemStyleBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "LegendItemStyleBorderModel")]
    public sealed class LegendItemStyleBorderModel : JsObject
    {
        /// <summary>border color for legend item.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>border width for legend item.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SeriesMarkerBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesMarkerBorderModel")]
    public sealed class SeriesMarkerBorderModel : JsObject
    {
        /// <summary>border color for marker border.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>border width for marker border.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SeriesMarkerDataLabel.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesMarkerDataLabelModel")]
    public sealed class SeriesMarkerDataLabelModel : JsObject
    {
        /// <summary>options for customizing data label border.</summary>
        public SeriesMarkerDataLabelBorderModel Border => LiveObject<SeriesMarkerDataLabelBorderModel>(optional: true);

        /// <summary>options for customizing data label connector line.</summary>
        public SeriesMarkerDataLabelConnectorLineModel ConnectorLine => LiveObject<SeriesMarkerDataLabelConnectorLineModel>(optional: true);

        /// <summary>color for data label.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>opacity for data label.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>showing template for data label template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>options for customizing font.</summary>
        public SmithchartFontModel TextStyle => LiveObject<SmithchartFontModel>(optional: true);

        /// <summary>visibility for data label.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class SeriesTooltipBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesTooltipBorderModel")]
    public sealed class SeriesTooltipBorderModel : JsObject
    {
        /// <summary>border color for tooltip.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>border width for tooltip.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SmithchartSize.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SmithchartSize")]
    public sealed class SmithchartSize : JsObject
    {
        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as IBlazorTemplate.</summary>
    [Mirrors("@syncfusion/ej2-svg-base", "IBlazorTemplate")]
    public sealed class IBlazorTemplate : JsObject
    {
        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SeriesMarkerDataLabelBorder.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesMarkerDataLabelBorderModel")]
    public sealed class SeriesMarkerDataLabelBorderModel : JsObject
    {
        /// <summary>border color for data label color.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>border width for data label border.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SeriesMarkerDataLabelConnectorLine.</summary>
    [Mirrors("@syncfusion/ej2-charts", "SeriesMarkerDataLabelConnectorLineModel")]
    public sealed class SeriesMarkerDataLabelConnectorLineModel : JsObject
    {
        /// <summary>border color for data label connector line.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>border width for data label connector line.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }
}

/// <summary>Interface for a class SeriesMarkerBorder.</summary>
[Mirrors("@syncfusion/ej2-charts", "SeriesMarkerBorderModel")]
public sealed class FusionSmithchartSeriesMarkerBorderModel
{
    /// <summary>border color for marker border.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>border width for marker border.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class SeriesMarkerDataLabelBorder.</summary>
[Mirrors("@syncfusion/ej2-charts", "SeriesMarkerDataLabelBorderModel")]
public sealed class FusionSmithchartSeriesMarkerDataLabelBorderModel
{
    /// <summary>border color for data label color.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>border width for data label border.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class SeriesMarkerDataLabelConnectorLine.</summary>
[Mirrors("@syncfusion/ej2-charts", "SeriesMarkerDataLabelConnectorLineModel")]
public sealed class FusionSmithchartSeriesMarkerDataLabelConnectorLineModel
{
    /// <summary>border color for data label connector line.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>border width for data label connector line.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class SeriesMarker.</summary>
[Mirrors("@syncfusion/ej2-charts", "SeriesMarkerModel")]
public sealed class FusionSmithchartSeriesMarkerModel
{
    /// <summary>options for customizing marker border.</summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSmithchartSeriesMarkerBorderModel? Border { get; init; }

    /// <summary>color for marker.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>height for marker.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Url for the image that is to be displayed as marker.</summary>
    [JsonPropertyName("imageUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImageUrl { get; init; }

    /// <summary>opacity for marker.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>shape for marker.</summary>
    [JsonPropertyName("shape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Shape { get; init; }

    /// <summary>visibility for marker.</summary>
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; init; }

    /// <summary>width for marker.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class SeriesTooltipBorder.</summary>
[Mirrors("@syncfusion/ej2-charts", "SeriesTooltipBorderModel")]
public sealed class FusionSmithchartSeriesTooltipBorderModel
{
    /// <summary>border color for tooltip.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>border width for tooltip.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as ISmithChartPoint, built in C#.</summary>
[Mirrors("@syncfusion/ej2-charts", "ISmithChartPoint")]
public sealed class FusionSmithchartSmithChartPoint
{
    /// <summary>EJ2's reactance.</summary>
    [JsonPropertyName("reactance")]
    public required double Reactance { get; init; }

    /// <summary>EJ2's resistance.</summary>
    [JsonPropertyName("resistance")]
    public required double Resistance { get; init; }

    /// <summary>EJ2's tooltip.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }
}

/// <summary>Interface for a class SmithchartSeries.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-charts", "SmithchartSeriesModel")]
public sealed class FusionSmithchartSmithchartSeriesModel<TRow>
{
    /// <summary>perform animation of series based on animation duration.</summary>
    [JsonPropertyName("animationDuration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AnimationDuration { get; init; }

    /// <summary>Specifies the dataSource.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>enable or disable the animation of series.</summary>
    [JsonPropertyName("enableAnimation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableAnimation { get; init; }

    /// <summary>avoid the overlap of dataLabels.</summary>
    [JsonPropertyName("enableSmartLabels")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableSmartLabels { get; init; }

    /// <summary>color for series.</summary>
    [JsonPropertyName("fill")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fill { get; init; }

    /// <summary>options for customizing marker.</summary>
    [JsonPropertyName("marker")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionSmithchartSeriesMarkerModel? Marker { get; init; }

    /// <summary>The name of the series visible in legend.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>opacity for series.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>points for series.</summary>
    [JsonPropertyName("points")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionSmithchartSmithChartPoint>? Points { get; init; }

    /// <summary>reactance name for dataSource.</summary>
    [JsonPropertyName("reactance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reactance { get; init; }

    /// <summary>resistance name for dataSource.</summary>
    [JsonPropertyName("resistance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Resistance { get; init; }

    /// <summary>tooltip mapping name for the series.</summary>
    [JsonPropertyName("tooltipMappingName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TooltipMappingName { get; init; }

    /// <summary>visibility for series.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Visibility { get; init; }

    /// <summary>width for series.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmithchartAxisLabelPosition>))]
public enum FusionSmithchartAxisLabelPosition
{
    /// <summary>EJ2's Inside.</summary>
    [JsonStringEnumMemberName("Inside")]
    Inside,

    /// <summary>EJ2's Outside.</summary>
    [JsonStringEnumMemberName("Outside")]
    Outside,
}

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionSmithchartPdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmithchartRenderType>))]
public enum FusionSmithchartRenderType
{
    /// <summary>EJ2's Admittance.</summary>
    [JsonStringEnumMemberName("Admittance")]
    Admittance,

    /// <summary>EJ2's Impedance.</summary>
    [JsonStringEnumMemberName("Impedance")]
    Impedance,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmithchartSmithchartAlignment>))]
public enum FusionSmithchartSmithchartAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmithchartSmithchartExportType>))]
public enum FusionSmithchartSmithchartExportType
{
    /// <summary>EJ2's JPEG.</summary>
    [JsonStringEnumMemberName("JPEG")]
    JPEG,

    /// <summary>EJ2's PDF.</summary>
    [JsonStringEnumMemberName("PDF")]
    PDF,

    /// <summary>EJ2's PNG.</summary>
    [JsonStringEnumMemberName("PNG")]
    PNG,

    /// <summary>EJ2's SVG.</summary>
    [JsonStringEnumMemberName("SVG")]
    SVG,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmithchartSmithchartLabelIntersectAction>))]
public enum FusionSmithchartSmithchartLabelIntersectAction
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmithchartSmithchartTheme>))]
public enum FusionSmithchartSmithchartTheme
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
