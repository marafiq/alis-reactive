using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A circular gauge: EJ2's CircularGauge, a value shown by a needle on a round scale that a person hovers and drags.
/// </summary>
[Mirrors("@syncfusion/ej2-circulargauge", "CircularGauge")]
public sealed class FusionCircularGauge : FusionComponent
{
    /// <summary>Enables and disables the export to image functionality in circular gauge.</summary>
    public Property<bool> AllowImageExport => Property<bool>();

    /// <summary>Enables or disables the ability of the gauge to be rendered to the complete width.</summary>
    public Property<bool> AllowMargin => Property<bool>();

    /// <summary>Enables and disables the export to pdf functionality in circular gauge.</summary>
    public Property<bool> AllowPdfExport => Property<bool>();

    /// <summary>Enables and disables the print functionality in circular gauge.</summary>
    public Property<bool> AllowPrint => Property<bool>();

    /// <summary>Allow the range element to be rendered ahead of the axis element, when this property is set to "true".</summary>
    public Property<bool> AllowRangePreRender => Property<bool>();

    /// <summary>Triggers after the animation gets completed for pointers.</summary>
    public Event<IAnimationCompleteEventArgs> AnimationComplete => Event<IAnimationCompleteEventArgs>();

    /// <summary>Sets and gets the duration of animation in milliseconds in circular gauge.</summary>
    public Property<double> AnimationDuration => Property<double>();

    /// <summary>Triggers before each annotation for the circular gauge gets rendered.</summary>
    public Event<IAnnotationRenderEventArgs> AnnotationRender => Event<IAnnotationRenderEventArgs>();

    /// <summary>Sets and gets the options for customizing the axes of circular gauge.</summary>
    public LiveObjects<AxisModel> Axes => LiveObjects<AxisModel>();

    /// <summary>Triggers before each axis label gets rendered.</summary>
    public Event<IAxisLabelRenderEventArgs> AxisLabelRender => Event<IAxisLabelRenderEventArgs>();

    /// <summary>Sets and gets the background color of the gauge.</summary>
    public Property<string?> Background => Property<string?>();

    /// <summary>Triggers before the prints gets started.</summary>
    public Event<IPrintEventArgs> BeforePrint => Event<IPrintEventArgs>();

    /// <summary>Sets and gets the options for customizing the style properties of the gauge border.</summary>
    public BorderModel Border => LiveObject<BorderModel>();

    /// <summary>Sets and gets the X coordinate of the center of the circular gauge.</summary>
    public Property<string?> CenterX => Property<string?>();

    /// <summary>Sets and gets the Y coordinate of the center of the circular gauge.</summary>
    public Property<string?> CenterY => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Sets and gets the information about gauge for assistive technology.</summary>
    public Property<string?> Description => Property<string?>();

    /// <summary>This method destroys the circular gauge.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers after the pointer is dragged.</summary>
    public Event<IPointerDragEventArgs> DragEnd => Event<IPointerDragEventArgs>();

    /// <summary>Triggers while dragging the pointers.</summary>
    public Event<IPointerDragEventArgs> DragMove => Event<IPointerDragEventArgs>();

    /// <summary>Triggers before the pointer is dragged.</summary>
    public Event<IPointerDragEventArgs> DragStart => Event<IPointerDragEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enables and disables drag movement of the pointer in the circular gauge.</summary>
    public Property<bool> EnablePointerDrag => Property<bool>();

    /// <summary>Enables and disables the drag movement of the ranges in the circular gauge.</summary>
    public Property<bool> EnableRangeDrag => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>This method is used to perform the export functionality for the circular gauge.</summary>
    public MethodResult<string> Export(Arg<FusionCircularGaugeExportType> type, Arg<string> fileName, Arg<FusionCircularGaugePdfPageOrientation> orientation, Arg<bool> allowDownload) => MethodAsync<string>([type, fileName, orientation, allowDownload]);

    /// <summary>This method is used to perform the export functionality for the circular gauge.</summary>
    public MethodResult<string> Export(Arg<FusionCircularGaugeExportType> type, Arg<string> fileName, Arg<FusionCircularGaugePdfPageOrientation> orientation) => MethodAsync<string>([type, fileName, orientation]);

    /// <summary>This method is used to perform the export functionality for the circular gauge.</summary>
    public MethodResult<string> Export(Arg<FusionCircularGaugeExportType> type, Arg<string> fileName) => MethodAsync<string>([type, fileName]);

    /// <summary>Triggers on mouse down.</summary>
    public Event<IMouseEventArgs> GaugeMouseDown => Event<IMouseEventArgs>();

    /// <summary>Triggers while cursor leaves the circular gauge.</summary>
    public Event<IMouseEventArgs> GaugeMouseLeave => Event<IMouseEventArgs>();

    /// <summary>Triggers on hovering the circular gauge.</summary>
    public Event<IMouseEventArgs> GaugeMouseMove => Event<IMouseEventArgs>();

    /// <summary>Triggers when mouse up action is performed over the circular gauge.</summary>
    public Event<IMouseEventArgs> GaugeMouseUp => Event<IMouseEventArgs>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Sets and gets the height of the circular gauge as a string in order to provide input as both like '100px' or '100%'.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Triggers before each legend for the circular gauge gets rendered.</summary>
    public Event<ILegendRenderEventArgs> LegendRender => Event<ILegendRenderEventArgs>();

    /// <summary>Sets and gets the options for customizing the legend of the circular gauge.</summary>
    public LegendSettingsModel LegendSettings => LiveObject<LegendSettingsModel>();

    /// <summary>Triggers before the circular gauge gets loaded.</summary>
    public Event<ILoadedEventArgs> Load => Event<ILoadedEventArgs>();

    /// <summary>Triggers after the circular gauge gets loaded.</summary>
    public Event<ILoadedEventArgs> Loaded => Event<ILoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Sets and gets the options to customize the left, right, top and bottom margins of the circular gauge.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Enables and disables placing the half or quarter circle in center, if centerX and centerY properties are not specified.</summary>
    public Property<bool> MoveToCenter => Property<bool>();

    /// <summary>This method is used to print the rendered circular gauge.</summary>
    public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

    /// <summary>This method is used to print the rendered circular gauge.</summary>
    public void Print(Arg<string> id) => Method([id]);

    /// <summary>This method is used to print the rendered circular gauge.</summary>
    public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

    /// <summary>This method is used to print the rendered circular gauge.</summary>
    public void Print() => Method();

    /// <summary>Triggers before the radius for the circular gauge gets calculated.</summary>
    public Event<IRadiusCalculateEventArgs> RadiusCalculate => Event<IRadiusCalculateEventArgs>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Triggers to notify the resize of the circular gauge when the window is resized.</summary>
    public Event<IResizeEventArgs> Resized => Event<IResizeEventArgs>();

    /// <summary>This method is used to set the annotation content dynamically for circular gauge.</summary>
    public void SetAnnotationValue(Arg<int> axisIndex, Arg<int> annotationIndex, Arg<string> content) => Method([axisIndex, annotationIndex, content]);

    /// <summary>This method is used to set the pointer value dynamically for circular gauge.</summary>
    public void SetPointerValue(Arg<int> axisIndex, Arg<int> pointerIndex, Arg<double> value) => Method([axisIndex, pointerIndex, value]);

    /// <summary>This method is used to set the range values dynamically for circular gauge.</summary>
    public void SetRangeValue(Arg<int> axisIndex, Arg<int> rangeIndex, Arg<double> start, Arg<double> end) => Method([axisIndex, rangeIndex, start, end]);

    /// <summary>Sets and gets the tab index value for the circular gauge.</summary>
    public Property<int> TabIndex => Property<int>();

    /// <summary>Sets and gets the theme styles supported for circular gauge.</summary>
    public Property<FusionCircularGaugeGaugeTheme> Theme => Property<FusionCircularGaugeGaugeTheme>();

    /// <summary>Sets and gets the title for circular gauge.</summary>
    public Property<string> Title => Property<string>();

    /// <summary>Sets and gets the options for customizing the title for circular gauge.</summary>
    public FontModel TitleStyle => LiveObject<FontModel>();

    /// <summary>Sets and gets the options for customizing the tooltip of gauge.</summary>
    public TooltipSettingsModel Tooltip => LiveObject<TooltipSettingsModel>();

    /// <summary>Triggers before the tooltip for pointer of the circular gauge gets rendered.</summary>
    public Event<ITooltipRenderEventArgs> TooltipRender => Event<ITooltipRenderEventArgs>();

    /// <summary>Enables and disables the grouping separator should be used for a number.</summary>
    public Property<bool> UseGroupingSeparator => Property<bool>();

    /// <summary>Sets and gets the width of the circular gauge as a string in order to provide input as both like '100px' or '100%'.</summary>
    public Property<string?> Width => Property<string?>();

    /// <summary>Specifies the event arguments for the animation complete event in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "IAnimationCompleteEventArgs")]
    public sealed class IAnimationCompleteEventArgs : JsObject
    {
        /// <summary>Specifies the instance of the axis in the circular gauge.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the instance of pointer in the circular gauge.</summary>
        public Pointer Pointer => LiveObject<Pointer>();
    }

    /// <summary>Specifies the event arguments for the annotation render event in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "IAnnotationRenderEventArgs")]
    public sealed class IAnnotationRenderEventArgs : JsObject
    {
        /// <summary>Specifies the annotation instance of the circular gauge.</summary>
        public Annotation Annotation => LiveObject<Annotation>();

        /// <summary>Specifies the axis instance of the circular gauge.</summary>
        public Axis Axis => LiveObject<Axis>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the content of the annotation in circular gauge.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the style of the text in annotation of circular gauge.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface for a class Axis.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "AxisModel")]
    public sealed class AxisModel : JsObject
    {
        /// <summary>Sets and gets the annotation elements for an axis in circular gauge.</summary>
        public LiveObjects<AnnotationModel> Annotations => LiveObjects<AnnotationModel>(optional: true);

        /// <summary>Sets and gets the background color of an axis.</summary>
        public Property<string?> Background => Property<string?>(optional: true);

        /// <summary>Sets and gets the direction of an axis.</summary>
        public Property<FusionCircularGaugeGaugeDirection> Direction => Property<FusionCircularGaugeGaugeDirection>(optional: true);

        /// <summary>Sets and gets the end angle of an axis in circular gauge.</summary>
        public Property<double> EndAngle => Property<double>(optional: true);

        /// <summary>Enables and disables the intersecting labels to be hidden in axis.</summary>
        public Property<bool> HideIntersectingLabel => Property<bool>(optional: true);

        /// <summary>Sets and gets the style of the axis label in circular gauge.</summary>
        public LabelModel LabelStyle => LiveObject<LabelModel>(optional: true);

        /// <summary>Sets and gets the style of the line in axis of circular gauge.</summary>
        public LineModel LineStyle => LiveObject<LineModel>(optional: true);

        /// <summary>Sets and gets the major tick lines of an axis in circular gauge.</summary>
        public TickModel MajorTicks => LiveObject<TickModel>(optional: true);

        /// <summary>Sets and gets the maximum value of an axis in the circular gauge.</summary>
        public Property<double?> Maximum => Property<double?>(optional: true);

        /// <summary>Sets and gets the minimum value of an axis in the circular gauge.</summary>
        public Property<double?> Minimum => Property<double?>(optional: true);

        /// <summary>Sets and gets the minor tick lines of an axis in circular gauge.</summary>
        public TickModel MinorTicks => LiveObject<TickModel>(optional: true);

        /// <summary>Sets and gets the pointers of an axis in circular gauge.</summary>
        public LiveObjects<PointerModel> Pointers => LiveObjects<PointerModel>(optional: true);

        /// <summary>Sets and gets the radius of an axis in circular gauge.</summary>
        public Property<string?> Radius => Property<string?>(optional: true);

        /// <summary>Sets and gets the gap between the ranges by specified value in circular gauge.</summary>
        public Property<double?> RangeGap => Property<double?>(optional: true);

        /// <summary>Sets and gets the ranges of an axis in circular gauge.</summary>
        public LiveObjects<RangeModel> Ranges => LiveObjects<RangeModel>(optional: true);

        /// <summary>Sets and gets the rounding off value in the an axis label.</summary>
        public Property<double?> RoundingPlaces => Property<double?>(optional: true);

        /// <summary>Enables and disables the last label of axis when it is hidden in circular gauge.</summary>
        public Property<bool> ShowLastLabel => Property<bool>(optional: true);

        /// <summary>Enables and disables the start and end gap between the ranges and axis in circular gauge.</summary>
        public Property<bool> StartAndEndRangeGap => Property<bool>(optional: true);

        /// <summary>Sets and gets the start angle of an axis in circular gauge.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);
    }

    /// <summary>Specifies the event arguments for the axis label render event in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "IAxisLabelRenderEventArgs")]
    public sealed class IAxisLabelRenderEventArgs : JsObject
    {
        /// <summary>Specifies the instance of the axis in circular gauge.</summary>
        public Axis Axis => LiveObject<Axis>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the text of the axis labels in the axis of the circular gauge.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies the value of the axis labels in the axis of the circular gauge.</summary>
        public Property<double> Value => Property<double>();
    }

    /// <summary>Specifies the event arguments of the print event.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "IPrintEventArgs")]
    public sealed class IPrintEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the html content that is printed.</summary>
        public ElementObject HtmlContent => LiveObject<ElementObject>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the html content that is printed.</summary>
        public ReadOnly<ElementObject> HtmlContentSource => ReadOnly<ElementObject>(name: "htmlContent");
    }

    /// <summary>Interface for a class Border.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "BorderModel")]
    public sealed class BorderModel : JsObject
    {
        /// <summary>Gets and sets the color of the border in the circular gauge.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Gets and sets the dash-array of the border.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Gets and sets the width of the border in circular gauge.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Specifies the event arguments for the drag start, drag move and drag end events in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "IPointerDragEventArgs")]
    public sealed class IPointerDragEventArgs : JsObject
    {
        /// <summary>Specifies the axis instance of the circular gauge.</summary>
        public Axis Axis => LiveObject<Axis>(optional: true);

        /// <summary>Specifies the index of the axis in circular gauge.</summary>
        public Property<int> AxisIndex => Property<int>();

        /// <summary>Specifies the value of the pointer before it gets dragged.</summary>
        public Property<double> CurrentValue => Property<double>(optional: true);

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the pointer instance of the circular gauge.</summary>
        public Pointer Pointer => LiveObject<Pointer>(optional: true);

        /// <summary>Specifies the index of the pointer in circular gauge.</summary>
        public Property<int> PointerIndex => Property<int>(optional: true);

        /// <summary>Specifies the value of the pointer after it gets dragged.</summary>
        public Property<double> PreviousValue => Property<double>(optional: true);

        /// <summary>Specifies the range instance of the circular gauge.</summary>
        public Range Range => LiveObject<Range>(optional: true);

        /// <summary>Specifies the index of the range in circular gauge.</summary>
        public Property<int> RangeIndex => Property<int>(optional: true);

        /// <summary>Specifies the type of the pointer in circular gauge.</summary>
        public Property<string> Type => Property<string>(optional: true);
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

    /// <summary>Specifies the event arguments for the mouse events in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "IMouseEventArgs")]
    public sealed class IMouseEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the element on which the mouse operation is performed.</summary>
        public ElementObject Target => LiveObject<ElementObject>();

        /// <summary>Specifies the x position of the target element in circular gauge.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Specifies the y position of the target element in circular gauge.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Specifies the element on which the mouse operation is performed.</summary>
        public ReadOnly<ElementObject> TargetSource => ReadOnly<ElementObject>(name: "target");
    }

    /// <summary>Specifies the event arguments for rendering a legend in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "ILegendRenderEventArgs")]
    public sealed class ILegendRenderEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the fill color of the legend in circular gauge.</summary>
        public ReadOnly<string?> Fill => ReadOnly<string?>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the shape of the legend in circular gauge.</summary>
        public Property<FusionCircularGaugeGaugeShape> Shape => Property<FusionCircularGaugeGaugeShape>();

        /// <summary>Specifies the text of the legend in circular gauge.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class LegendSettings.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "LegendSettingsModel")]
    public sealed class LegendSettingsModel : JsObject
    {
        /// <summary>Sets and gets the alignment of the legend in the circular gauge.</summary>
        public Property<FusionCircularGaugeAlignment> Alignment => Property<FusionCircularGaugeAlignment>(optional: true);

        /// <summary>Sets and gets the background color of the legend in circular gauge.</summary>
        public Property<string> Background => Property<string>(optional: true);

        /// <summary>Sets and gets the options to customize the style properties of the border of the legend.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the height of the legend in the circular gauge.</summary>
        public Property<string?> Height => Property<string?>(optional: true);

        /// <summary>Sets and gets the location of the legend, relative to the circular gauge.</summary>
        public LocationModel Location => LiveObject<LocationModel>(optional: true);

        /// <summary>Sets and gets the options to customize the legend margin.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>Sets and gets the opacity of the legend.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets and gets the options to customize the padding between legend items.</summary>
        public Property<double> Padding => Property<double>(optional: true);

        /// <summary>Sets and gets the position of the legend in the circular gauge.</summary>
        public Property<FusionCircularGaugeLegendPosition> Position => Property<FusionCircularGaugeLegendPosition>(optional: true);

        /// <summary>Sets and gets the shape of the legend in circular gauge.</summary>
        public Property<FusionCircularGaugeGaugeShape> Shape => Property<FusionCircularGaugeGaugeShape>(optional: true);

        /// <summary>Sets and gets the options to customize the style properties of the border for the shape of the legend in the circular gauge.</summary>
        public BorderModel ShapeBorder => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the height of the legend shape in circular gauge.</summary>
        public Property<double> ShapeHeight => Property<double>(optional: true);

        /// <summary>Sets and gets the padding for the legend shape in circular gauge.</summary>
        public Property<double> ShapePadding => Property<double>(optional: true);

        /// <summary>Sets and gets the width of the legend shape in circular gauge.</summary>
        public Property<double> ShapeWidth => Property<double>(optional: true);

        /// <summary>Sets and gets the options to customize the text of the legend item.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Enables and disables the visibility of the ranges.</summary>
        public Property<bool> ToggleVisibility => Property<bool>(optional: true);

        /// <summary>Enable and disables the visibility of the legend in circular gauge.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Sets and gets the width of the legend in the circular gauge.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>Specifies the event arguments of the loaded event in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "ILoadedEventArgs")]
    public sealed class ILoadedEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>Gets and sets the bottom margin value of the gauge.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Gets and sets the left margin value of the gauge.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Gets and sets the right margin value of the gauge.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Gets and sets the top margin value of the gauge.</summary>
        public Property<double> Top => Property<double>(optional: true);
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

    /// <summary>Specifies the event argument for the radius calculate event in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "IRadiusCalculateEventArgs")]
    public sealed class IRadiusCalculateEventArgs : JsObject
    {
        /// <summary>Specifies the axis of the circular gauge.</summary>
        public Axis Axis => LiveObject<Axis>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the current radius of the circular gauge.</summary>
        public Property<double> CurrentRadius => Property<double>();

        /// <summary>Specifies the location of the circular gauge.</summary>
        public GaugeLocation MidPoint => LiveObject<GaugeLocation>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the event arguments for the resize event in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "IResizeEventArgs")]
    public sealed class IResizeEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the size of the circular gauge after it gets resized.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the size of the circular gauge before it gets resized.</summary>
        public Size PreviousSize => LiveObject<Size>();
    }

    /// <summary>Interface for a class Font.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "FontModel")]
    public sealed class FontModel : JsObject
    {
        /// <summary>Gets and sets the font color of the text in annotation, label, tooltip, and so on.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Gets and sets the font family for the text in annotation, label, tooltip, and so on.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Gets and sets the font style for the text in annotation, label, tooltip, and so on.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Gets and sets the font weight for the text in annotation, label, tooltip, and so on.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Sets and gets the font opacity for the text in annotation, label, tooltip, and so on.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets and sets the text font size in an annotation, label, tooltip, and so on.</summary>
        public Property<string> Size => Property<string>(optional: true);
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>Gets and sets the tooltip settings for the annotation in circular gauge.</summary>
        public AnnotationTooltipModel AnnotationSettings => LiveObject<AnnotationTooltipModel>(optional: true);

        /// <summary>Sets and gets the options to customize the style properties of the border for pointer tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables the visibility of tooltip.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Enables and disables the animation of the pointer tooltip in circular gauge.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Sets and gets the fill color of the pointer tooltip.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the format for the pointer tooltip content in circular gauge.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Sets and gets the tooltip settings of the range in circular gauge.</summary>
        public RangeTooltipModel RangeSettings => LiveObject<RangeTooltipModel>(optional: true);

        /// <summary>Enables and disables to show the tooltip of the pointer at mouse position.</summary>
        public Property<bool> ShowAtMousePosition => Property<bool>(optional: true);

        /// <summary>Sets and gets the custom template to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Gets and sets the text style of the pointer tooltip.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the elements such as range, annotation and pointer to which the tooltip must be displayed.</summary>
        public Property<IReadOnlyList<string>> Type => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Specifies the event arguments for the tooltip render event in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "ITooltipRenderEventArgs")]
    public sealed class ITooltipRenderEventArgs : JsObject
    {
        /// <summary>Specifies the instance of annotation of the circular gauge.</summary>
        public Annotation Annotation => LiveObject<Annotation>(optional: true);

        /// <summary>Enables and disables the tooltip element to append in body.</summary>
        public Property<bool> AppendInBodyTag => Property<bool>();

        /// <summary>Specifies the axis of the circular gauge.</summary>
        public Axis Axis => LiveObject<Axis>(optional: true);

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the content for the tooltip in circular gauge.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the pointer event for the tooltip in circular gauge.</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event");

        /// <summary>Specifies the location of the tooltip in circular gauge.</summary>
        public GaugeLocation Location => LiveObject<GaugeLocation>(optional: true);

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the pointer of the circular gauge.</summary>
        public Pointer Pointer => LiveObject<Pointer>(optional: true);

        /// <summary>Specifies the instance of ranges of the circular gauge.</summary>
        public Range Range => LiveObject<Range>(optional: true);

        /// <summary>Specifies the options to customize the tooltip in circular gauge.</summary>
        public TooltipSettings Tooltip => LiveObject<TooltipSettings>(optional: true);

        /// <summary>Specifies the element type in which the tooltip is rendered.</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Sets and gets the options to customize the axis for the circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "Axis")]
    public sealed class Axis : JsObject
    {
        /// <summary>Sets and gets the annotation elements for an axis in circular gauge.</summary>
        public LiveObjects<AnnotationModel> Annotations => LiveObjects<AnnotationModel>();

        /// <summary>Sets and gets the background color of an axis.</summary>
        public Property<string?> Background => Property<string?>();

        /// <summary>Sets and gets the direction of an axis.</summary>
        public Property<FusionCircularGaugeGaugeDirection> Direction => Property<FusionCircularGaugeGaugeDirection>();

        /// <summary>Sets and gets the end angle of an axis in circular gauge.</summary>
        public Property<double> EndAngle => Property<double>();

        /// <summary>Enables and disables the intersecting labels to be hidden in axis.</summary>
        public Property<bool> HideIntersectingLabel => Property<bool>();

        /// <summary>Sets and gets the style of the axis label in circular gauge.</summary>
        public LabelModel LabelStyle => LiveObject<LabelModel>();

        /// <summary>Sets and gets the style of the line in axis of circular gauge.</summary>
        public LineModel LineStyle => LiveObject<LineModel>();

        /// <summary>Sets and gets the major tick lines of an axis in circular gauge.</summary>
        public TickModel MajorTicks => LiveObject<TickModel>();

        /// <summary>Sets and gets the maximum value of an axis in the circular gauge.</summary>
        public Property<double?> Maximum => Property<double?>();

        /// <summary>Sets and gets the minimum value of an axis in the circular gauge.</summary>
        public Property<double?> Minimum => Property<double?>();

        /// <summary>Sets and gets the minor tick lines of an axis in circular gauge.</summary>
        public TickModel MinorTicks => LiveObject<TickModel>();

        /// <summary>Sets and gets the pointers of an axis in circular gauge.</summary>
        public LiveObjects<PointerModel> Pointers => LiveObjects<PointerModel>();

        /// <summary>Sets and gets the radius of an axis in circular gauge.</summary>
        public Property<string?> Radius => Property<string?>();

        /// <summary>Sets and gets the gap between the ranges by specified value in circular gauge.</summary>
        public Property<double?> RangeGap => Property<double?>();

        /// <summary>Sets and gets the ranges of an axis in circular gauge.</summary>
        public LiveObjects<RangeModel> Ranges => LiveObjects<RangeModel>();

        /// <summary>Sets and gets the rounding off value in the an axis label.</summary>
        public Property<double?> RoundingPlaces => Property<double?>();

        /// <summary>Enables and disables the last label of axis when it is hidden in circular gauge.</summary>
        public Property<bool> ShowLastLabel => Property<bool>();

        /// <summary>Enables and disables the start and end gap between the ranges and axis in circular gauge.</summary>
        public Property<bool> StartAndEndRangeGap => Property<bool>();

        /// <summary>Sets and gets the start angle of an axis in circular gauge.</summary>
        public Property<double> StartAngle => Property<double>();
    }

    /// <summary>Sets and gets the options to customize the pointers of an axis in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "Pointer")]
    public sealed class Pointer : JsObject
    {
        /// <summary>Sets and gets the options for the animation of the pointers that propagate while rendering the axis and updating the pointer value in the circular gauge.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>();

        /// <summary>Sets and gets the options to customize the style properties of the border for the needle pointer in an axis.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Sets and gets the options to customize the cap element of the needle pointer in an axis.</summary>
        public CapModel Cap => LiveObject<CapModel>();

        /// <summary>Sets and gets the color of the pointer in an axis.</summary>
        public Property<string?> Color => Property<string?>();

        /// <summary>Sets and gets the information about pointer for assistive technology.</summary>
        public Property<string?> Description => Property<string?>();

        /// <summary>Enables and disables drag movement of the pointer in the circular gauge.</summary>
        public Property<bool> EnableDrag => Property<bool>();

        /// <summary>Sets and gets the URL for the image that is to be displayed as pointer.</summary>
        public Property<string?> ImageUrl => Property<string?>();

        /// <summary>Sets and gets the properties to render a linear gradient for the pointer.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(nullable: true);

        /// <summary>Sets and gets the height of the marker pointer in an axis.</summary>
        public Property<double> MarkerHeight => Property<double>();

        /// <summary>Sets and gets the shape of the marker pointer in an axis.</summary>
        public Property<FusionCircularGaugeGaugeShape> MarkerShape => Property<FusionCircularGaugeGaugeShape>();

        /// <summary>Sets and gets the width of the marker pointer in an axis.</summary>
        public Property<double> MarkerWidth => Property<double>();

        /// <summary>Sets or gets the width at the ending edge of the needle pointer in an axis.</summary>
        public Property<double?> NeedleEndWidth => Property<double?>();

        /// <summary>Sets or gets the width at the starting edge of the needle pointer in an axis.</summary>
        public Property<double?> NeedleStartWidth => Property<double?>();

        /// <summary>Sets and gets the options to customize the tail element of the needle pointer in an axis.</summary>
        public NeedleTailModel NeedleTail => LiveObject<NeedleTailModel>();

        /// <summary>Sets and gets the offset value of pointer from scale.</summary>
        public WriteOnly<double> OffsetNumber => WriteOnly<double>(name: "offset");

        /// <summary>Sets and gets the offset value of pointer from scale.</summary>
        public WriteOnly<string> Offset => WriteOnly<string>();

        /// <summary>Sets and gets the width of the pointer in axis.</summary>
        public Property<double> PointerWidth => Property<double>();

        /// <summary>Sets and gets the position of pointer for an axis.</summary>
        public Property<FusionCircularGaugePointerRangePosition> Position => Property<FusionCircularGaugePointerRangePosition>();

        /// <summary>Sets and gets the properties to render a radial gradient for pointer.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(nullable: true);

        /// <summary>Sets and gets the radius of pointer for marker and range type pointer and fix length of pointer for needle pointer.</summary>
        public Property<string?> Radius => Property<string?>();

        /// <summary>Sets and gets the corner radius for pointer in axis.</summary>
        public Property<double> RoundedCornerRadius => Property<double>();

        /// <summary>Sets and gets the text for the marker pointer.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Sets and gets the style of text in marker pointer of an axis.</summary>
        public FontModel TextStyle => LiveObject<FontModel>();

        /// <summary>Sets and gets the type of pointer for an axis in Circular gauge.</summary>
        public Property<FusionCircularGaugePointerType> Type => Property<FusionCircularGaugePointerType>();

        /// <summary>Sets and gets the value of the pointer in circular gauge.</summary>
        public Property<double?> Value => Property<double?>();
    }

    /// <summary>Sets and gets the annotation elements for an axis in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "Annotation")]
    public sealed class Annotation : JsObject
    {
        /// <summary>Sets and gets the angle for annotation with respect to axis in circular gauge.</summary>
        public Property<double> Angle => Property<double>();

        /// <summary>Enables and disables the rotation of the annotation along the axis.</summary>
        public Property<bool> AutoAngle => Property<bool>();

        /// <summary>Sets and gets the content of the annotation.</summary>
        public WriteOnly<string> Content => WriteOnly<string>();

        /// <summary>Sets and gets the information about annotation for assistive technology.</summary>
        public Property<string?> Description => Property<string?>();

        /// <summary>Sets and gets the radius for annotation with respect to axis in circular gauge.</summary>
        public Property<string> Radius => Property<string>();

        /// <summary>Sets and gets the style of the text in annotation.</summary>
        public FontModel TextStyle => LiveObject<FontModel>();

        /// <summary>Sets and gets the z-index of an annotation in an axis in the circular gauge.</summary>
        public Property<string> ZIndex => Property<string>();
    }

    /// <summary>Interface for a class Annotation.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "AnnotationModel")]
    public sealed class AnnotationModel : JsObject
    {
        /// <summary>Sets and gets the angle for annotation with respect to axis in circular gauge.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>Enables and disables the rotation of the annotation along the axis.</summary>
        public Property<bool> AutoAngle => Property<bool>(optional: true);

        /// <summary>Sets and gets the content of the annotation.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the information about annotation for assistive technology.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>Sets and gets the radius for annotation with respect to axis in circular gauge.</summary>
        public Property<string> Radius => Property<string>(optional: true);

        /// <summary>Sets and gets the style of the text in annotation.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the z-index of an annotation in an axis in the circular gauge.</summary>
        public Property<string> ZIndex => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Label.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "LabelModel")]
    public sealed class LabelModel : JsObject
    {
        /// <summary>Enables and disables the rotation of the labels along the axis in the circular gauge.</summary>
        public Property<bool> AutoAngle => Property<bool>(optional: true);

        /// <summary>Sets and gets the options to customize the style of the text in axis labels in circular gauge.</summary>
        public FontModel Font => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the format for the axis label.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Sets and gets the label of an axis, which gets hidden when an axis makes a complete circle.</summary>
        public Property<FusionCircularGaugeHiddenLabel> HiddenLabel => Property<FusionCircularGaugeHiddenLabel>(optional: true);

        /// <summary>Sets and gets the offset value from where the labels must be placed from the axis in circular gauge.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Sets and gets the position type to place the labels in the axis in the circular gauge.</summary>
        public Property<FusionCircularGaugePosition> Position => Property<FusionCircularGaugePosition>(optional: true);

        /// <summary>Enables and disables the default padding value of axis labels in circular gauge.</summary>
        public Property<bool> ShouldMaintainPadding => Property<bool>(optional: true);

        /// <summary>Enables and disables the applying of the range color to the labels in the axis.</summary>
        public Property<bool> UseRangeColor => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Line.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "LineModel")]
    public sealed class LineModel : JsObject
    {
        /// <summary>Sets and gets the color of the axis line in the circular gauge.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the dash-array of the axis line in circular gauge.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Sets and gets the width of the line in circular gauge.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Tick.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "TickModel")]
    public sealed class TickModel : JsObject
    {
        /// <summary>Sets and gets the color of the tick line.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the dash-array for the ticks in circular gauge.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Sets and gets the height of the ticks in circular gauge.</summary>
        public Property<double?> Height => Property<double?>(optional: true);

        /// <summary>Sets and gets the interval between the tick lines in circular gauge.</summary>
        public Property<double?> Interval => Property<double?>(optional: true);

        /// <summary>Sets and gets the distance of the ticks from axis in circular gauge.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Sets and gets the position of the ticks in circular gauge.</summary>
        public Property<FusionCircularGaugePosition> Position => Property<FusionCircularGaugePosition>(optional: true);

        /// <summary>Enables and disables the tick lines to take the color from the range element that overlaps with the ticks.</summary>
        public Property<bool> UseRangeColor => Property<bool>(optional: true);

        /// <summary>Sets and gets the width of the ticks in circular gauge.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Pointer.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "PointerModel")]
    public sealed class PointerModel : JsObject
    {
        /// <summary>Sets and gets the options for the animation of the pointers that propagate while rendering the axis and updating the pointer value in the circular gauge.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>Sets and gets the options to customize the style properties of the border for the needle pointer in an axis.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the options to customize the cap element of the needle pointer in an axis.</summary>
        public CapModel Cap => LiveObject<CapModel>(optional: true);

        /// <summary>Sets and gets the color of the pointer in an axis.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the information about pointer for assistive technology.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>Enables and disables drag movement of the pointer in the circular gauge.</summary>
        public Property<bool> EnableDrag => Property<bool>(optional: true);

        /// <summary>Sets and gets the URL for the image that is to be displayed as pointer.</summary>
        public Property<string?> ImageUrl => Property<string?>(optional: true);

        /// <summary>Sets and gets the properties to render a linear gradient for the pointer.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the height of the marker pointer in an axis.</summary>
        public Property<double> MarkerHeight => Property<double>(optional: true);

        /// <summary>Sets and gets the shape of the marker pointer in an axis.</summary>
        public Property<FusionCircularGaugeGaugeShape> MarkerShape => Property<FusionCircularGaugeGaugeShape>(optional: true);

        /// <summary>Sets and gets the width of the marker pointer in an axis.</summary>
        public Property<double> MarkerWidth => Property<double>(optional: true);

        /// <summary>Sets or gets the width at the ending edge of the needle pointer in an axis.</summary>
        public Property<double?> NeedleEndWidth => Property<double?>(optional: true);

        /// <summary>Sets or gets the width at the starting edge of the needle pointer in an axis.</summary>
        public Property<double?> NeedleStartWidth => Property<double?>(optional: true);

        /// <summary>Sets and gets the options to customize the tail element of the needle pointer in an axis.</summary>
        public NeedleTailModel NeedleTail => LiveObject<NeedleTailModel>(optional: true);

        /// <summary>Sets and gets the offset value of pointer from scale.</summary>
        public WriteOnly<double> OffsetNumber => WriteOnly<double>(name: "offset", optional: true);

        /// <summary>Sets and gets the offset value of pointer from scale.</summary>
        public WriteOnly<string> Offset => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the width of the pointer in axis.</summary>
        public Property<double> PointerWidth => Property<double>(optional: true);

        /// <summary>Sets and gets the position of pointer for an axis.</summary>
        public Property<FusionCircularGaugePointerRangePosition> Position => Property<FusionCircularGaugePointerRangePosition>(optional: true);

        /// <summary>Sets and gets the properties to render a radial gradient for pointer.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the radius of pointer for marker and range type pointer and fix length of pointer for needle pointer.</summary>
        public Property<string?> Radius => Property<string?>(optional: true);

        /// <summary>Sets and gets the corner radius for pointer in axis.</summary>
        public Property<double> RoundedCornerRadius => Property<double>(optional: true);

        /// <summary>Sets and gets the text for the marker pointer.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Sets and gets the style of text in marker pointer of an axis.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the type of pointer for an axis in Circular gauge.</summary>
        public Property<FusionCircularGaugePointerType> Type => Property<FusionCircularGaugePointerType>(optional: true);

        /// <summary>Sets and gets the value of the pointer in circular gauge.</summary>
        public Property<double?> Value => Property<double?>(optional: true);
    }

    /// <summary>Interface for a class Range.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "RangeModel")]
    public sealed class RangeModel : JsObject
    {
        /// <summary>Sets and gets the color of the ranges in circular gauge.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the end value of the range in circular gauge.</summary>
        public Property<double> End => Property<double>(optional: true);

        /// <summary>Sets and gets the width for the end of the range in the circular gauge.</summary>
        public WriteOnly<double> EndWidthNumber => WriteOnly<double>(name: "endWidth", optional: true);

        /// <summary>Sets and gets the width for the end of the range in the circular gauge.</summary>
        public WriteOnly<string> EndWidth => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the text to be displayed for the corresponding legend item in the legend of the circular gauge.</summary>
        public Property<string> LegendText => Property<string>(optional: true);

        /// <summary>Sets and gets the properties to render a linear gradient for the range.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the offset value for the range from which it is to be placed from the axis in circular gauge.</summary>
        public WriteOnly<double> OffsetNumber => WriteOnly<double>(name: "offset", optional: true);

        /// <summary>Sets and gets the offset value for the range from which it is to be placed from the axis in circular gauge.</summary>
        public WriteOnly<string> Offset => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the opacity for the ranges in circular gauge.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets and gets the position of the range in the axis in circular gauge.</summary>
        public Property<FusionCircularGaugePointerRangePosition> Position => Property<FusionCircularGaugePointerRangePosition>(optional: true);

        /// <summary>Sets and gets the properties to render a radial gradient for the range.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the radius of the range for circular gauge.</summary>
        public Property<string?> Radius => Property<string?>(optional: true);

        /// <summary>Sets and gets the corner radius for ranges in circular gauge.</summary>
        public Property<double> RoundedCornerRadius => Property<double>(optional: true);

        /// <summary>Sets and gets the start value of the range in circular gauge.</summary>
        public Property<double> Start => Property<double>(optional: true);

        /// <summary>Sets and gets the width for the start of the range in the circular gauge.</summary>
        public WriteOnly<double> StartWidthNumber => WriteOnly<double>(name: "startWidth", optional: true);

        /// <summary>Sets and gets the width for the start of the range in the circular gauge.</summary>
        public WriteOnly<string> StartWidth => WriteOnly<string>(optional: true);
    }

    /// <summary>Sets and gets the option to customize the ranges of an axis in circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "Range")]
    public sealed class Range : JsObject
    {
        /// <summary>Sets and gets the color of the ranges in circular gauge.</summary>
        public Property<string?> Color => Property<string?>();

        /// <summary>Sets and gets the end value of the range in circular gauge.</summary>
        public Property<double> End => Property<double>();

        /// <summary>Sets and gets the width for the end of the range in the circular gauge.</summary>
        public WriteOnly<double> EndWidthNumber => WriteOnly<double>(name: "endWidth");

        /// <summary>Sets and gets the width for the end of the range in the circular gauge.</summary>
        public WriteOnly<string> EndWidth => WriteOnly<string>();

        /// <summary>Sets and gets the text to be displayed for the corresponding legend item in the legend of the circular gauge.</summary>
        public Property<string> LegendText => Property<string>();

        /// <summary>Sets and gets the properties to render a linear gradient for the range.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(nullable: true);

        /// <summary>Sets and gets the offset value for the range from which it is to be placed from the axis in circular gauge.</summary>
        public WriteOnly<double> OffsetNumber => WriteOnly<double>(name: "offset");

        /// <summary>Sets and gets the offset value for the range from which it is to be placed from the axis in circular gauge.</summary>
        public WriteOnly<string> Offset => WriteOnly<string>();

        /// <summary>Sets and gets the opacity for the ranges in circular gauge.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Sets and gets the position of the range in the axis in circular gauge.</summary>
        public Property<FusionCircularGaugePointerRangePosition> Position => Property<FusionCircularGaugePointerRangePosition>();

        /// <summary>Sets and gets the properties to render a radial gradient for the range.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(nullable: true);

        /// <summary>Sets and gets the radius of the range for circular gauge.</summary>
        public Property<string?> Radius => Property<string?>();

        /// <summary>Sets and gets the corner radius for ranges in circular gauge.</summary>
        public Property<double> RoundedCornerRadius => Property<double>();

        /// <summary>Sets and gets the start value of the range in circular gauge.</summary>
        public Property<double> Start => Property<double>();

        /// <summary>Sets and gets the width for the start of the range in the circular gauge.</summary>
        public WriteOnly<double> StartWidthNumber => WriteOnly<double>(name: "startWidth");

        /// <summary>Sets and gets the width for the start of the range in the circular gauge.</summary>
        public WriteOnly<string> StartWidth => WriteOnly<string>();
    }

    /// <summary>Interface for a class Location.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "LocationModel")]
    public sealed class LocationModel : JsObject
    {
        /// <summary>Sets and gets the X coordinate of the legend in the circular gauge.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Sets and gets the Y coordinate of the legend in the circular gauge.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Specifies the location of the element in the circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "GaugeLocation")]
    public sealed class GaugeLocation : JsObject
    {
        /// <summary>Specifies the x position of the location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Specifies the y position of the location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Specifies the size information of an element.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Specifies the height of an element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Specifies the width of an element.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class AnnotationTooltip.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "AnnotationTooltipModel")]
    public sealed class AnnotationTooltipModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the style properties of the border for annotation tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables and disables the animation of the annotation tooltip.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Sets and gets the fill color of the annotation tooltip.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the format of annotation in tooltip.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Sets and gets the custom template to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Gets and sets the tooltip text style of annotation.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface for a class RangeTooltip.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "RangeTooltipModel")]
    public sealed class RangeTooltipModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the style properties of the border for range tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables and disables the animation for the range tooltip.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Gets and sets the fill color of the range tooltip.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the format of the range tooltip in circular gauge.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Enables and disables the range tooltip to be shown at mouse position.</summary>
        public Property<bool> ShowAtMousePosition => Property<bool>(optional: true);

        /// <summary>Sets and gets the custom template to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the options for the text style of the tooltip text for ranges in circular gauge.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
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

    /// <summary>Sets and gets the options to customize the tooltip of the circular gauge.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "TooltipSettings")]
    public sealed class TooltipSettings : JsObject
    {
        /// <summary>Gets and sets the tooltip settings for the annotation in circular gauge.</summary>
        public AnnotationTooltipModel AnnotationSettings => LiveObject<AnnotationTooltipModel>();

        /// <summary>Sets and gets the options to customize the style properties of the border for pointer tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Enables or disables the visibility of tooltip.</summary>
        public Property<bool> Enable => Property<bool>();

        /// <summary>Enables and disables the animation of the pointer tooltip in circular gauge.</summary>
        public Property<bool> EnableAnimation => Property<bool>();

        /// <summary>Sets and gets the fill color of the pointer tooltip.</summary>
        public Property<string?> Fill => Property<string?>();

        /// <summary>Sets and gets the format for the pointer tooltip content in circular gauge.</summary>
        public Property<string?> Format => Property<string?>();

        /// <summary>Sets and gets the tooltip settings of the range in circular gauge.</summary>
        public RangeTooltipModel RangeSettings => LiveObject<RangeTooltipModel>();

        /// <summary>Enables and disables to show the tooltip of the pointer at mouse position.</summary>
        public Property<bool> ShowAtMousePosition => Property<bool>();

        /// <summary>Sets and gets the custom template to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Gets and sets the text style of the pointer tooltip.</summary>
        public FontModel TextStyle => LiveObject<FontModel>();

        /// <summary>Sets and gets the elements such as range, annotation and pointer to which the tooltip must be displayed.</summary>
        public Property<IReadOnlyList<string>> Type => Property<IReadOnlyList<string>>();
    }

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "AnimationModel")]
    public sealed class AnimationModel : JsObject
    {
        /// <summary>Sets and gets the duration of animation in milliseconds in circular gauge.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Enables and disables the pointer animation in circular gauge.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Cap.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "CapModel")]
    public sealed class CapModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the style properties of the border of the pointer cap in the circular gauge.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the color for the pointer cap in the circular gauge.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the properties to render a linear gradient for the cap of the needle pointer.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the properties to render a radial gradient for cap of the needle pointer.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the radius of pointer cap in the circular gauge.</summary>
        public Property<double> Radius => Property<double>(optional: true);
    }

    /// <summary>Interface for a class LinearGradient.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "LinearGradientModel")]
    public sealed class LinearGradientModel : JsObject
    {
        /// <summary>Defines the color range properties for the gradient.</summary>
        public LiveObjects<ColorStopModel> ColorStop => LiveObjects<ColorStopModel>(optional: true);

        /// <summary>Defines the end value of the linear gradient.</summary>
        public Property<string> EndValue => Property<string>(optional: true);

        /// <summary>Defines the start value of the linear gradient.</summary>
        public Property<string> StartValue => Property<string>(optional: true);
    }

    /// <summary>Interface for a class NeedleTail.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "NeedleTailModel")]
    public sealed class NeedleTailModel : JsObject
    {
        /// <summary>Sets and gets options to customize the style properties of the border for the pointer needle in the circular gauge.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the color for the needle pointer in the circular gauge.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the length of the needle in pixels or in percentage in circular gauge.</summary>
        public Property<string> Length => Property<string>(optional: true);

        /// <summary>Sets and gets the properties to render a linear gradient for the tail of the needle pointer.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the properties to render a radial gradient for tail of the needle pointer.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);
    }

    /// <summary>Interface for a class RadialGradient.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "RadialGradientModel")]
    public sealed class RadialGradientModel : JsObject
    {
        /// <summary>Defines the color range properties for the gradient.</summary>
        public LiveObjects<ColorStopModel> ColorStop => LiveObjects<ColorStopModel>(optional: true);

        /// <summary>Defines the inner circle of the radial gradient.</summary>
        public GradientPositionModel InnerPosition => LiveObject<GradientPositionModel>(optional: true);

        /// <summary>Defines the outer circle of the radial gradient.</summary>
        public GradientPositionModel OuterPosition => LiveObject<GradientPositionModel>(optional: true);

        /// <summary>Defines the radius of the radial gradient in percentage.</summary>
        public Property<string> Radius => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ColorStop.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "ColorStopModel")]
    public sealed class ColorStopModel : JsObject
    {
        /// <summary>Defines the color to be used in the gradient.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Defines the gradient color begin and end in percentage.</summary>
        public Property<string> Offset => Property<string>(optional: true);

        /// <summary>Defines the opacity to be used in the gradient.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Defines the style of the color stop in the gradient element.</summary>
        public Property<string> Style => Property<string>(optional: true);
    }

    /// <summary>Interface for a class GradientPosition.</summary>
    [Mirrors("@syncfusion/ej2-circulargauge", "GradientPositionModel")]
    public sealed class GradientPositionModel : JsObject
    {
        /// <summary>Defines the horizontal position in percentage.</summary>
        public Property<string> X => Property<string>(optional: true);

        /// <summary>Defines the vertical position in percentage.</summary>
        public Property<string> Y => Property<string>(optional: true);
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugeAlignment>))]
public enum FusionCircularGaugeAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugeExportType>))]
public enum FusionCircularGaugeExportType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugeGaugeDirection>))]
public enum FusionCircularGaugeGaugeDirection
{
    /// <summary>EJ2's AntiClockWise.</summary>
    [JsonStringEnumMemberName("AntiClockWise")]
    AntiClockWise,

    /// <summary>EJ2's ClockWise.</summary>
    [JsonStringEnumMemberName("ClockWise")]
    ClockWise,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugeGaugeShape>))]
public enum FusionCircularGaugeGaugeShape
{
    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's InvertedTriangle.</summary>
    [JsonStringEnumMemberName("InvertedTriangle")]
    InvertedTriangle,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,

    /// <summary>EJ2's Triangle.</summary>
    [JsonStringEnumMemberName("Triangle")]
    Triangle,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugeGaugeTheme>))]
public enum FusionCircularGaugeGaugeTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugeHiddenLabel>))]
public enum FusionCircularGaugeHiddenLabel
{
    /// <summary>EJ2's First.</summary>
    [JsonStringEnumMemberName("First")]
    First,

    /// <summary>EJ2's Last.</summary>
    [JsonStringEnumMemberName("Last")]
    Last,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugeLegendPosition>))]
public enum FusionCircularGaugeLegendPosition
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

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionCircularGaugePdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugePointerRangePosition>))]
public enum FusionCircularGaugePointerRangePosition
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Cross.</summary>
    [JsonStringEnumMemberName("Cross")]
    Cross,

    /// <summary>EJ2's Inside.</summary>
    [JsonStringEnumMemberName("Inside")]
    Inside,

    /// <summary>EJ2's Outside.</summary>
    [JsonStringEnumMemberName("Outside")]
    Outside,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugePointerType>))]
public enum FusionCircularGaugePointerType
{
    /// <summary>EJ2's Marker.</summary>
    [JsonStringEnumMemberName("Marker")]
    Marker,

    /// <summary>EJ2's Needle.</summary>
    [JsonStringEnumMemberName("Needle")]
    Needle,

    /// <summary>EJ2's RangeBar.</summary>
    [JsonStringEnumMemberName("RangeBar")]
    RangeBar,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionCircularGaugePosition>))]
public enum FusionCircularGaugePosition
{
    /// <summary>EJ2's Cross.</summary>
    [JsonStringEnumMemberName("Cross")]
    Cross,

    /// <summary>EJ2's Inside.</summary>
    [JsonStringEnumMemberName("Inside")]
    Inside,

    /// <summary>EJ2's Outside.</summary>
    [JsonStringEnumMemberName("Outside")]
    Outside,
}
