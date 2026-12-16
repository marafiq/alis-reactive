using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A linear gauge: EJ2's LinearGauge, a value shown by a pointer along a straight scale that a person hovers and drags.
/// </summary>
[Mirrors("@syncfusion/ej2-lineargauge", "LinearGauge")]
public sealed class FusionLinearGauge : FusionComponent
{
    /// <summary>Enables or disables the export to image functionality in linear gauge.</summary>
    public Property<bool> AllowImageExport => Property<bool>();

    /// <summary>Enables or disables the ability of the gauge to be rendered to the complete width.</summary>
    public Property<bool> AllowMargin => Property<bool>();

    /// <summary>Enables or disables the export to PDF functionality in linear gauge.</summary>
    public Property<bool> AllowPdfExport => Property<bool>();

    /// <summary>Enables or disables the print functionality in linear gauge.</summary>
    public Property<bool> AllowPrint => Property<bool>();

    /// <summary>Triggers after completing the animation for pointer.</summary>
    public Event<IAnimationCompleteEventArgs> AnimationComplete => Event<IAnimationCompleteEventArgs>();

    /// <summary>Defines the duration of the loading animation in linear gauge, which animates the axis line, ticks, axis labels, ranges, pointers, and annotations.</summary>
    public Property<double> AnimationDuration => Property<double>();

    /// <summary>Triggers before each annotation gets rendered.</summary>
    public Event<IAnnotationRenderEventArgs> AnnotationRender => Event<IAnnotationRenderEventArgs>();

    /// <summary>Specifies the options for customizing the annotation of linear gauge.</summary>
    public LiveObjects<AnnotationModel> Annotations => LiveObjects<AnnotationModel>();

    /// <summary>Specifies the options for customizing the axis in linear gauge.</summary>
    public LiveObjects<AxisModel> Axes => LiveObjects<AxisModel>();

    /// <summary>Triggers before each axis label gets rendered.</summary>
    public Event<IAxisLabelRenderEventArgs> AxisLabelRender => Event<IAxisLabelRenderEventArgs>();

    /// <summary>Specifies the background color of the gauge.</summary>
    public Property<string> Background => Property<string>();

    /// <summary>Triggers before the print functionality gets started.</summary>
    public Event<IPrintEventArgs> BeforePrint => Event<IPrintEventArgs>();

    /// <summary>Specifies the options for customizing the style properties of the border for linear gauge.</summary>
    public BorderModel Border => LiveObject<BorderModel>();

    /// <summary>Specifies the options for customizing the container in linear gauge.</summary>
    public ContainerModel Container => LiveObject<ContainerModel>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Sets and gets the information about gauge for assistive technology.</summary>
    public Property<string?> Description => Property<string?>();

    /// <summary>This method destroys the linear gauge.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers after the pointer is dragged.</summary>
    public Event<IPointerDragEventArgs> DragEnd => Event<IPointerDragEventArgs>();

    /// <summary>Triggers while dragging the pointers.</summary>
    public Event<IPointerDragEventArgs> DragMove => Event<IPointerDragEventArgs>();

    /// <summary>Triggers before the pointer is dragged.</summary>
    public Event<IPointerDragEventArgs> DragStart => Event<IPointerDragEventArgs>();

    /// <summary>Specifies the placement of the label in linear gauge.</summary>
    public Property<FusionLinearGaugeLabelPlacement> EdgeLabelPlacement => Property<FusionLinearGaugeLabelPlacement>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>This method handles the export functionality for linear gauge.</summary>
    public MethodResult<string> Export(Arg<FusionLinearGaugeExportType> type, Arg<string> fileName, Arg<FusionLinearGaugePdfPageOrientation> orientation, Arg<bool> allowDownload) => MethodAsync<string>([type, fileName, orientation, allowDownload]);

    /// <summary>This method handles the export functionality for linear gauge.</summary>
    public MethodResult<string> Export(Arg<FusionLinearGaugeExportType> type, Arg<string> fileName, Arg<FusionLinearGaugePdfPageOrientation> orientation) => MethodAsync<string>([type, fileName, orientation]);

    /// <summary>This method handles the export functionality for linear gauge.</summary>
    public MethodResult<string> Export(Arg<FusionLinearGaugeExportType> type, Arg<string> fileName) => MethodAsync<string>([type, fileName]);

    /// <summary>Specifies the format to apply for internationalization in linear gauge.</summary>
    public Property<string?> Format => Property<string?>();

    /// <summary>Triggers when performing the mouse down operation on gauge area.</summary>
    public Event<IMouseEventArgs> GaugeMouseDown => Event<IMouseEventArgs>();

    /// <summary>Triggers when performing the mouse leave operation from the gauge area.</summary>
    public Event<IMouseEventArgs> GaugeMouseLeave => Event<IMouseEventArgs>();

    /// <summary>Triggers when performing the mouse move operation on gauge area.</summary>
    public Event<IMouseEventArgs> GaugeMouseMove => Event<IMouseEventArgs>();

    /// <summary>Triggers when performing mouse up operation on gauge area.</summary>
    public Event<IMouseEventArgs> GaugeMouseUp => Event<IMouseEventArgs>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the height of the linear gauge as a string in order to provide input as both like '100px' or '100%'.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Triggers before the gauge gets rendered.</summary>
    public Event<ILoadEventArgs> Load => Event<ILoadEventArgs>();

    /// <summary>Triggers after the gauge gets rendered.</summary>
    public Event<ILoadedEventArgs> Loaded => Event<ILoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies the options to customize the margins of the linear gauge.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>Specifies the orientation of the rendering of the linear gauge.</summary>
    public Property<FusionLinearGaugeOrientation> Orientation => Property<FusionLinearGaugeOrientation>();

    /// <summary>This method handles the print functionality for linear gauge.</summary>
    public void Print(TypedSource<ElementObject?> id) => Method([(Arg<ElementObject?>)id]);

    /// <summary>This method handles the print functionality for linear gauge.</summary>
    public void Print(Arg<string> id) => Method([id]);

    /// <summary>This method handles the print functionality for linear gauge.</summary>
    public void Print(Arg<IReadOnlyList<string>> id) => Method([id]);

    /// <summary>This method handles the print functionality for linear gauge.</summary>
    public void Print() => Method();

    /// <summary>Specifies the color palette for axis ranges in linear gauge.</summary>
    public Property<IReadOnlyList<string>> RangePalettes => Property<IReadOnlyList<string>>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Triggers to notify the resize of the linear gauge when the window is resized.</summary>
    public Event<IResizeEventArgs> Resized => Event<IResizeEventArgs>();

    /// <summary>This method is used to set the annotation value in the linear gauge.</summary>
    public void SetAnnotationValue(Arg<int> annotationIndex, Arg<string> content, Arg<double> axisValue) => Method([annotationIndex, content, axisValue]);

    /// <summary>This method is used to set the annotation value in the linear gauge.</summary>
    public void SetAnnotationValue(Arg<int> annotationIndex, Arg<string> content) => Method([annotationIndex, content]);

    /// <summary>This method is used to set the pointer value in the linear gauge.</summary>
    public void SetPointerValue(Arg<int> axisIndex, Arg<int> pointerIndex, Arg<double> value) => Method([axisIndex, pointerIndex, value]);

    /// <summary>Specifies the tab index value for the linear gauge.</summary>
    public Property<int> TabIndex => Property<int>();

    /// <summary>Sets and gets the theme styles supported for linear gauge.</summary>
    public Property<FusionLinearGaugeLinearGaugeTheme> Theme => Property<FusionLinearGaugeLinearGaugeTheme>();

    /// <summary>Specifies the title for linear gauge.</summary>
    public Property<string> Title => Property<string>();

    /// <summary>Specifies the options for customizing the appearance of title for linear gauge.</summary>
    public FontModel TitleStyle => LiveObject<FontModel>();

    /// <summary>Specifies the options for customizing the tooltip in linear gauge.</summary>
    public TooltipSettingsModel Tooltip => LiveObject<TooltipSettingsModel>();

    /// <summary>Triggers before the tooltip get rendered.</summary>
    public Event<ITooltipRenderEventArgs> TooltipRender => Event<ITooltipRenderEventArgs>();

    /// <summary>Enables or disables a grouping separator should be used for a number.</summary>
    public Property<bool> UseGroupingSeparator => Property<bool>();

    /// <summary>Triggers while changing the value of the pointer by UI interaction.</summary>
    public Event<IValueChangeEventArgs> ValueChange => Event<IValueChangeEventArgs>();

    /// <summary>Specifies the width of the linear gauge as a string in order to provide input as both like '100px' or '100%'.</summary>
    public Property<string?> Width => Property<string?>();

    /// <summary>Specifies the event arguments for animation completed event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "IAnimationCompleteEventArgs")]
    public sealed class IAnimationCompleteEventArgs : JsObject
    {
        /// <summary>Specifies the instance of axis in linear gauge.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the instance of pointer in linear gauge.</summary>
        public Pointer Pointer => LiveObject<Pointer>();
    }

    /// <summary>Specifies the event arguments for annotation render event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "IAnnotationRenderEventArgs")]
    public sealed class IAnnotationRenderEventArgs : JsObject
    {
        /// <summary>Specifies the instance of annotation.</summary>
        public Annotation Annotation => LiveObject<Annotation>();

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the content for the annotation.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the options to customize the text in annotation.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>Interface for a class Annotation.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "AnnotationModel")]
    public sealed class AnnotationModel : JsObject
    {
        /// <summary>Sets and gets the axis index which places the annotation in the specified axis in the linear gauge.</summary>
        public Property<int?> AxisIndex => Property<int?>(optional: true);

        /// <summary>Sets and gets the value of axis which places the annotation near the specified axis value.</summary>
        public Property<double?> AxisValue => Property<double?>(optional: true);

        /// <summary>Sets and gets the content for the annotation.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the options to customize the font of the annotation in linear gauge.</summary>
        public FontModel Font => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the horizontal alignment of annotation.</summary>
        public Property<FusionLinearGaugePlacement> HorizontalAlignment => Property<FusionLinearGaugePlacement>(optional: true);

        /// <summary>Sets and gets the vertical alignment of annotation.</summary>
        public Property<FusionLinearGaugePlacement> VerticalAlignment => Property<FusionLinearGaugePlacement>(optional: true);

        /// <summary>Sets and gets the x position for the annotation in linear gauge.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Sets and gets the y position for the annotation in linear gauge.</summary>
        public Property<double> Y => Property<double>(optional: true);

        /// <summary>Sets and gets the z-index of the annotation.</summary>
        public Property<string> ZIndex => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Axis.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "AxisModel")]
    public sealed class AxisModel : JsObject
    {
        /// <summary>Enables or disables the inversed axis.</summary>
        public Property<bool> IsInversed => Property<bool>(optional: true);

        /// <summary>Sets and gets the options for customizing the appearance of the label in axis.</summary>
        public LabelModel LabelStyle => LiveObject<LabelModel>(optional: true);

        /// <summary>Sets and gets the options for customizing the appearance of the axis line.</summary>
        public LineModel Line => LiveObject<LineModel>(optional: true);

        /// <summary>Sets and gets the options for customizing the major tick lines.</summary>
        public TickModel MajorTicks => LiveObject<TickModel>(optional: true);

        /// <summary>Sets and gets the maximum value for the axis.</summary>
        public Property<double> Maximum => Property<double>(optional: true);

        /// <summary>Sets and gets the minimum value for the axis.</summary>
        public Property<double> Minimum => Property<double>(optional: true);

        /// <summary>Sets and gets the options for customizing the minor tick lines.</summary>
        public TickModel MinorTicks => LiveObject<TickModel>(optional: true);

        /// <summary>Enables or disables the opposed position of the axis in the linear gauge.</summary>
        public Property<bool> OpposedPosition => Property<bool>(optional: true);

        /// <summary>Sets and gets the options for customizing the pointers of an axis.</summary>
        public LiveObjects<PointerModel> Pointers => LiveObjects<PointerModel>(optional: true);

        /// <summary>Sets and gets the options for customizing the ranges of an axis.</summary>
        public LiveObjects<RangeModel> Ranges => LiveObjects<RangeModel>(optional: true);

        /// <summary>Shows or hides the last label in the axis of the linear gauge.</summary>
        public Property<bool> ShowLastLabel => Property<bool>(optional: true);
    }

    /// <summary>Specifies the event arguments for axis label rendering event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "IAxisLabelRenderEventArgs")]
    public sealed class IAxisLabelRenderEventArgs : JsObject
    {
        /// <summary>Specifies the instance of axis in linear gauge.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the text of the axis label.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies the axis value of the axis label.</summary>
        public Property<double> Value => Property<double>();
    }

    /// <summary>Specifies the event arguments for print event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "IPrintEventArgs")]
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
    [Mirrors("@syncfusion/ej2-lineargauge", "BorderModel")]
    public sealed class BorderModel : JsObject
    {
        /// <summary>Sets and gets the color of the border.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Sets and gets the dash-array of the border.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Sets and gets the width of the border.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Container.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "ContainerModel")]
    public sealed class ContainerModel : JsObject
    {
        /// <summary>Sets and gets the background color of the container in linear gauge.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Sets and gets the options to customize the border of container.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the height of the container in linear gauge.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets and gets the offset value from where the container must be placed in the linear gauge.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Sets and gets the corner radius for the rounded rectangle container in linear gauge.</summary>
        public Property<double> RoundedCornerRadius => Property<double>(optional: true);

        /// <summary>Sets and gets the type of container in linear gauge.</summary>
        public Property<FusionLinearGaugeContainerType> Type => Property<FusionLinearGaugeContainerType>(optional: true);

        /// <summary>Sets and gets the width of the container in linear gauge.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Specifies the event arguments for pointer drag event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "IPointerDragEventArgs")]
    public sealed class IPointerDragEventArgs : JsObject
    {
        /// <summary>Specifies the axis instance in linear gauge.</summary>
        public Axis Axis => LiveObject<Axis>(optional: true);

        /// <summary>Specifies the index value of the axis on which the pointer is dragged.</summary>
        public Property<int> AxisIndex => Property<int>();

        /// <summary>Specifies the value of the pointer after dragging the pointer.</summary>
        public Property<double> CurrentValue => Property<double>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the pointer instance in linear gauge.</summary>
        public Pointer Pointer => LiveObject<Pointer>(optional: true);

        /// <summary>Specifies the index value of the pointer that is dragged in linear gauge.</summary>
        public Property<int> PointerIndex => Property<int>();

        /// <summary>Specifies the value of the pointer before dragging the pointer.</summary>
        public Property<double> PreviousValue => Property<double>(optional: true);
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

    /// <summary>Specifies the event arguments for mouse events in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "IMouseEventArgs")]
    public sealed class IMouseEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the target element on which the mouse operation is performed.</summary>
        public ElementObject Target => LiveObject<ElementObject>();

        /// <summary>Specifies the x position of the mouse event.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Specifies the y position of the mouse event.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Specifies the target element on which the mouse operation is performed.</summary>
        public ReadOnly<ElementObject> TargetSource => ReadOnly<ElementObject>(name: "target");
    }

    /// <summary>Specifies the event arguments for load event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "ILoadEventArgs")]
    public sealed class ILoadEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Specifies the event arguments for loaded event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "ILoadedEventArgs")]
    public sealed class ILoadedEventArgs : JsObject
    {
        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>Sets and gets the bottom margin for linear gauge.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Sets and gets the left margin for linear gauge.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Sets and gets the right margin for linear gauge.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Sets and gets the top margin for linear gauge.</summary>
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

    /// <summary>Specifies the event arguments for resize event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "IResizeEventArgs")]
    public sealed class IResizeEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the resize event or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the size of the linear gauge after resizing.</summary>
        public Size CurrentSize => LiveObject<Size>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the size of the linear gauge before resizing.</summary>
        public Size PreviousSize => LiveObject<Size>();
    }

    /// <summary>Interface for a class Font.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "FontModel")]
    public sealed class FontModel : JsObject
    {
        /// <summary>Sets and gets the font color for text.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Sets and gets the font-family for text.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Sets and gets the font style for the text.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Sets and gets the font weight of the text.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Sets and gets the opacity of the text.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets and gets the size of the font in text.</summary>
        public Property<string> Size => Property<string>(optional: true);
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the border for tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables the visibility of tooltip.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Enables or disables the animation for the tooltip while moving from one place to another.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Sets and gets the color of the tooltip.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Sets and gets the format of the tooltip content in linear gauge.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Sets and gets the position type to place the tooltip in the axis.</summary>
        public Property<FusionLinearGaugeTooltipPosition> Position => Property<FusionLinearGaugeTooltipPosition>(optional: true);

        /// <summary>Sets and gets the options to customize the range tooltip.</summary>
        public RangeTooltipModel RangeSettings => LiveObject<RangeTooltipModel>(optional: true);

        /// <summary>Enables and disables to show the tooltip of the pointer at mouse position.</summary>
        public Property<bool> ShowAtMousePosition => Property<bool>(optional: true);

        /// <summary>Sets and gets the custom template to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the options to customize the text in tooltip.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the option to display the tooltip for range and pointer.</summary>
        public Property<IReadOnlyList<string>> Type => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Specifies the event arguments for tooltip event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "ITooltipRenderEventArgs")]
    public sealed class ITooltipRenderEventArgs : JsObject
    {
        /// <summary>Specifies the instance of axis.</summary>
        public Axis Axis => LiveObject<Axis>();

        /// <summary>Specifies the cancel state for the event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the content for the tooltip.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the mouse pointer event.</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event");

        /// <summary>Specifies the location of the tooltip in linear gauge.</summary>
        public GaugeLocation Location => LiveObject<GaugeLocation>(optional: true);

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the instance of pointer.</summary>
        public Pointer Pointer => LiveObject<Pointer>();

        /// <summary>Specifies the options to customize the tooltip.</summary>
        public TooltipSettings Tooltip => LiveObject<TooltipSettings>(optional: true);
    }

    /// <summary>Specifies the event arguments for value change event in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "IValueChangeEventArgs")]
    public sealed class IValueChangeEventArgs : JsObject
    {
        /// <summary>Specifies the axis instance of linear gauge.</summary>
        public Axis Axis => LiveObject<Axis>(optional: true);

        /// <summary>specifies the index value of the current axis in which the pointer value is changed.</summary>
        public Property<int> AxisIndex => Property<int>();

        /// <summary>Specifies the element of the linear gauge.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the pointer instance of linear gauge in which the pointer value is changed.</summary>
        public Pointer Pointer => LiveObject<Pointer>(optional: true);

        /// <summary>Specifies the current index of the pointer in which the pointer value is changed.</summary>
        public Property<int> PointerIndex => Property<int>();

        /// <summary>Specifies the current value.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Specifies the element of the linear gauge.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");
    }

    /// <summary>Sets and gets the options for customizing the axis of a gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "Axis")]
    public sealed class Axis : JsObject
    {
        /// <summary>Enables or disables the inversed axis.</summary>
        public Property<bool> IsInversed => Property<bool>();

        /// <summary>Sets and gets the options for customizing the appearance of the label in axis.</summary>
        public LabelModel LabelStyle => LiveObject<LabelModel>();

        /// <summary>Sets and gets the options for customizing the appearance of the axis line.</summary>
        public LineModel Line => LiveObject<LineModel>();

        /// <summary>Sets and gets the options for customizing the major tick lines.</summary>
        public TickModel MajorTicks => LiveObject<TickModel>();

        /// <summary>Sets and gets the maximum value for the axis.</summary>
        public Property<double> Maximum => Property<double>();

        /// <summary>Sets and gets the minimum value for the axis.</summary>
        public Property<double> Minimum => Property<double>();

        /// <summary>Sets and gets the options for customizing the minor tick lines.</summary>
        public TickModel MinorTicks => LiveObject<TickModel>();

        /// <summary>Enables or disables the opposed position of the axis in the linear gauge.</summary>
        public Property<bool> OpposedPosition => Property<bool>();

        /// <summary>Sets and gets the options for customizing the pointers of an axis.</summary>
        public LiveObjects<PointerModel> Pointers => LiveObjects<PointerModel>();

        /// <summary>Sets and gets the options for customizing the ranges of an axis.</summary>
        public LiveObjects<RangeModel> Ranges => LiveObjects<RangeModel>();

        /// <summary>Shows or hides the last label in the axis of the linear gauge.</summary>
        public Property<bool> ShowLastLabel => Property<bool>();
    }

    /// <summary>Sets and gets the options for customizing the pointers of an axis in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "Pointer")]
    public sealed class Pointer : JsObject
    {
        /// <summary>Sets and gets the duration of animation in pointer.</summary>
        public Property<double> AnimationDuration => Property<double>();

        /// <summary>Sets and gets the options to customize the style properties of the border for pointers.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Sets and gets the color of the pointer.</summary>
        public Property<string?> Color => Property<string?>();

        /// <summary>Sets and gets the description for the pointer.</summary>
        public Property<string?> Description => Property<string?>();

        /// <summary>Enables or disables the drag movement of pointer to update the pointer value.</summary>
        public Property<bool> EnableDrag => Property<bool>();

        /// <summary>Sets and gets the height of the pointer.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets and gets the URL path for the image in marker when the marker type is set as image.</summary>
        public Property<string?> ImageUrl => Property<string?>();

        /// <summary>Sets and gets the properties to render a linear gradient for the pointer.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(nullable: true);

        /// <summary>Sets and gets the type of the marker for pointers in axis.</summary>
        public Property<FusionLinearGaugeMarkerType> MarkerType => Property<FusionLinearGaugeMarkerType>();

        /// <summary>Sets and gets the value to position the pointer from the axis.</summary>
        public WriteOnly<double> OffsetNumber => WriteOnly<double>(name: "offset");

        /// <summary>Sets and gets the value to position the pointer from the axis.</summary>
        public WriteOnly<string> Offset => WriteOnly<string>();

        /// <summary>Sets and gets the opacity of pointer in linear gauge.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Sets and gets the place of the pointer.</summary>
        public Property<FusionLinearGaugePlacement> Placement => Property<FusionLinearGaugePlacement>();

        /// <summary>Sets and gets the position of the pointer.</summary>
        public Property<FusionLinearGaugePosition> Position => Property<FusionLinearGaugePosition>();

        /// <summary>Sets and gets the properties to render a radial gradient for the pointer.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(nullable: true);

        /// <summary>Sets and gets the corner radius for pointer.</summary>
        public Property<double> RoundedCornerRadius => Property<double>();

        /// <summary>Specifies the text that will be displayed as the pointer in Linear Gauge.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Defines the font properties such as font-size, font family and others for the text pointer.</summary>
        public TextStyleModel TextStyle => LiveObject<TextStyleModel>();

        /// <summary>Sets and gets the type of pointer in axis.</summary>
        public Property<FusionLinearGaugePoint> Type => Property<FusionLinearGaugePoint>();

        /// <summary>Sets and gets the value of the pointer in axis.</summary>
        public Property<double?> Value => Property<double?>();

        /// <summary>Sets and gets the width of the pointer.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Sets and gets the options for customizing the annotation in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "Annotation")]
    public sealed class Annotation : JsObject
    {
        /// <summary>Sets and gets the axis index which places the annotation in the specified axis in the linear gauge.</summary>
        public Property<int?> AxisIndex => Property<int?>();

        /// <summary>Sets and gets the value of axis which places the annotation near the specified axis value.</summary>
        public Property<double?> AxisValue => Property<double?>();

        /// <summary>Sets and gets the content for the annotation.</summary>
        public WriteOnly<string> Content => WriteOnly<string>();

        /// <summary>Sets and gets the options to customize the font of the annotation in linear gauge.</summary>
        public FontModel Font => LiveObject<FontModel>();

        /// <summary>Sets and gets the horizontal alignment of annotation.</summary>
        public Property<FusionLinearGaugePlacement> HorizontalAlignment => Property<FusionLinearGaugePlacement>();

        /// <summary>Sets and gets the vertical alignment of annotation.</summary>
        public Property<FusionLinearGaugePlacement> VerticalAlignment => Property<FusionLinearGaugePlacement>();

        /// <summary>Sets and gets the x position for the annotation in linear gauge.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Sets and gets the y position for the annotation in linear gauge.</summary>
        public Property<double> Y => Property<double>();

        /// <summary>Sets and gets the z-index of the annotation.</summary>
        public Property<string> ZIndex => Property<string>();
    }

    /// <summary>Interface for a class Label.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "LabelModel")]
    public sealed class LabelModel : JsObject
    {
        /// <summary>Sets and gets the options for customizing the style of the text in axis labels.</summary>
        public FontModel Font => LiveObject<FontModel>(optional: true);

        /// <summary>Sets and gets the format for the axis label.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>Sets and gets the offset value from where the labels must be placed from the axis in linear gauge.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Sets and gets the position of the axis label in linear gauge.</summary>
        public Property<FusionLinearGaugePosition> Position => Property<FusionLinearGaugePosition>(optional: true);

        /// <summary>Enables or disables to use the color of the ranges in the labels of the linear gauge.</summary>
        public Property<bool> UseRangeColor => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Line.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "LineModel")]
    public sealed class LineModel : JsObject
    {
        /// <summary>Sets and gets the color for the axis line.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the dash-array of the axis line.</summary>
        public Property<string> DashArray => Property<string>(optional: true);

        /// <summary>Sets and gets the height of the axis line.</summary>
        public Property<double?> Height => Property<double?>(optional: true);

        /// <summary>Sets and gets the offset value from where the axis line must be placed in linear gauge.</summary>
        public Property<double> Offset => Property<double>(optional: true);

        /// <summary>Sets and gets the width of the axis line.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Tick.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "TickModel")]
    public sealed class TickModel : JsObject
    {
        /// <summary>Sets and gets the color for the major or minor tick line.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the height of the tick line in the axis.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets and gets the gap between the ticks in the axis.</summary>
        public Property<double?> Interval => Property<double?>(optional: true);

        /// <summary>Sets and gets the offset value from where the ticks must be placed from the axis in linear gauge.</summary>
        public Property<double?> Offset => Property<double?>(optional: true);

        /// <summary>Sets and gets the value to place the ticks in the axis.</summary>
        public Property<FusionLinearGaugePosition> Position => Property<FusionLinearGaugePosition>(optional: true);

        /// <summary>Sets and gets the width of the tick line in the axis.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Pointer.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "PointerModel")]
    public sealed class PointerModel : JsObject
    {
        /// <summary>Sets and gets the duration of animation in pointer.</summary>
        public Property<double> AnimationDuration => Property<double>(optional: true);

        /// <summary>Sets and gets the options to customize the style properties of the border for pointers.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the color of the pointer.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>Sets and gets the description for the pointer.</summary>
        public Property<string?> Description => Property<string?>(optional: true);

        /// <summary>Enables or disables the drag movement of pointer to update the pointer value.</summary>
        public Property<bool> EnableDrag => Property<bool>(optional: true);

        /// <summary>Sets and gets the height of the pointer.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets and gets the URL path for the image in marker when the marker type is set as image.</summary>
        public Property<string?> ImageUrl => Property<string?>(optional: true);

        /// <summary>Sets and gets the properties to render a linear gradient for the pointer.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the type of the marker for pointers in axis.</summary>
        public Property<FusionLinearGaugeMarkerType> MarkerType => Property<FusionLinearGaugeMarkerType>(optional: true);

        /// <summary>Sets and gets the value to position the pointer from the axis.</summary>
        public WriteOnly<double> OffsetNumber => WriteOnly<double>(name: "offset", optional: true);

        /// <summary>Sets and gets the value to position the pointer from the axis.</summary>
        public WriteOnly<string> Offset => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the opacity of pointer in linear gauge.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets and gets the place of the pointer.</summary>
        public Property<FusionLinearGaugePlacement> Placement => Property<FusionLinearGaugePlacement>(optional: true);

        /// <summary>Sets and gets the position of the pointer.</summary>
        public Property<FusionLinearGaugePosition> Position => Property<FusionLinearGaugePosition>(optional: true);

        /// <summary>Sets and gets the properties to render a radial gradient for the pointer.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the corner radius for pointer.</summary>
        public Property<double> RoundedCornerRadius => Property<double>(optional: true);

        /// <summary>Specifies the text that will be displayed as the pointer in Linear Gauge.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the font properties such as font-size, font family and others for the text pointer.</summary>
        public TextStyleModel TextStyle => LiveObject<TextStyleModel>(optional: true);

        /// <summary>Sets and gets the type of pointer in axis.</summary>
        public Property<FusionLinearGaugePoint> Type => Property<FusionLinearGaugePoint>(optional: true);

        /// <summary>Sets and gets the value of the pointer in axis.</summary>
        public Property<double?> Value => Property<double?>(optional: true);

        /// <summary>Sets and gets the width of the pointer.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Range.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "RangeModel")]
    public sealed class RangeModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the style properties of the border for the axis range.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Sets and gets the color of the axis range.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Sets and gets the end value for the range in axis.</summary>
        public Property<double> End => Property<double>(optional: true);

        /// <summary>Sets and gets the width for the end of the range in axis.</summary>
        public Property<double> EndWidth => Property<double>(optional: true);

        /// <summary>Sets and gets the properties to render a linear gradient for the range.</summary>
        public LinearGradientModel LinearGradient => LiveObject<LinearGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the offset value from where the range must be placed from the axis in linear gauge.</summary>
        public WriteOnly<double> OffsetNumber => WriteOnly<double>(name: "offset", optional: true);

        /// <summary>Sets and gets the offset value from where the range must be placed from the axis in linear gauge.</summary>
        public WriteOnly<string> Offset => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the position to place the ranges in the axis.</summary>
        public Property<FusionLinearGaugePosition> Position => Property<FusionLinearGaugePosition>(optional: true);

        /// <summary>Sets and gets the properties to render a radial gradient for the range.</summary>
        public RadialGradientModel RadialGradient => LiveObject<RadialGradientModel>(optional: true, nullable: true);

        /// <summary>Sets and gets the start value for the range in axis.</summary>
        public Property<double> Start => Property<double>(optional: true);

        /// <summary>Sets and gets the width for the start of the range in axis.</summary>
        public Property<double> StartWidth => Property<double>(optional: true);
    }

    /// <summary>Specifies the size information of an element.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Specifies the height of an element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Specifies the width of an element.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class RangeTooltip.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "RangeTooltipModel")]
    public sealed class RangeTooltipModel : JsObject
    {
        /// <summary>Sets and gets the options to customize the border for range tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>Enables or disables the animation for the range tooltip when moved from one place to another.</summary>
        public Property<bool> EnableAnimation => Property<bool>(optional: true);

        /// <summary>Sets and gets the fill color of the range tooltip, which accepts the value in hex code, rgba string as a valid CSS color string.</summary>
        public Property<string?> Fill => Property<string?>(optional: true);

        /// <summary>Sets and gets the format for the tooltip content of the range.</summary>
        public Property<string?> Format => Property<string?>(optional: true);

        /// <summary>Sets and gets the position type to place the tooltip in the axis .</summary>
        public Property<FusionLinearGaugeTooltipPosition> Position => Property<FusionLinearGaugeTooltipPosition>(optional: true);

        /// <summary>Enables and disables to show the tooltip of the range at mouse position.</summary>
        public Property<bool> ShowAtMousePosition => Property<bool>(optional: true);

        /// <summary>Sets and gets the custom template to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Sets and gets the options to customize the tooltip text of range in axis.</summary>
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

    /// <summary>Specifies the location of the element in the linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "GaugeLocation")]
    public sealed class GaugeLocation : JsObject
    {
        /// <summary>Specifies the x position of the location in pixels.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Specifies the y position of the location in pixels.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Sets and gets the options for customizing the tooltip in linear gauge.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "TooltipSettings")]
    public sealed class TooltipSettings : JsObject
    {
        /// <summary>Sets and gets the options to customize the border for tooltip.</summary>
        public BorderModel Border => LiveObject<BorderModel>();

        /// <summary>Enables or disables the visibility of tooltip.</summary>
        public Property<bool> Enable => Property<bool>();

        /// <summary>Enables or disables the animation for the tooltip while moving from one place to another.</summary>
        public Property<bool> EnableAnimation => Property<bool>();

        /// <summary>Sets and gets the color of the tooltip.</summary>
        public Property<string> Fill => Property<string>();

        /// <summary>Sets and gets the format of the tooltip content in linear gauge.</summary>
        public Property<string?> Format => Property<string?>();

        /// <summary>Sets and gets the position type to place the tooltip in the axis.</summary>
        public Property<FusionLinearGaugeTooltipPosition> Position => Property<FusionLinearGaugeTooltipPosition>();

        /// <summary>Sets and gets the options to customize the range tooltip.</summary>
        public RangeTooltipModel RangeSettings => LiveObject<RangeTooltipModel>();

        /// <summary>Enables and disables to show the tooltip of the pointer at mouse position.</summary>
        public Property<bool> ShowAtMousePosition => Property<bool>();

        /// <summary>Sets and gets the custom template to format the tooltip content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Sets and gets the options to customize the text in tooltip.</summary>
        public FontModel TextStyle => LiveObject<FontModel>();

        /// <summary>Sets and gets the option to display the tooltip for range and pointer.</summary>
        public Property<IReadOnlyList<string>> Type => Property<IReadOnlyList<string>>();
    }

    /// <summary>Interface for a class LinearGradient.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "LinearGradientModel")]
    public sealed class LinearGradientModel : JsObject
    {
        /// <summary>Specifies the color, opacity, offset and style of the linear gradient.</summary>
        public LiveObjects<ColorStopModel> ColorStop => LiveObjects<ColorStopModel>(optional: true);

        /// <summary>Specifies the end value of the linear gradient.</summary>
        public Property<string> EndValue => Property<string>(optional: true);

        /// <summary>Specifies the start value of the linear gradient.</summary>
        public Property<string> StartValue => Property<string>(optional: true);
    }

    /// <summary>Interface for a class RadialGradient.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "RadialGradientModel")]
    public sealed class RadialGradientModel : JsObject
    {
        /// <summary>Specifies the color, opacity, offset and style of the radial gradient.</summary>
        public LiveObjects<ColorStopModel> ColorStop => LiveObjects<ColorStopModel>(optional: true);

        /// <summary>Specifies the inner position of the radial gradient.</summary>
        public GradientPositionModel InnerPosition => LiveObject<GradientPositionModel>(optional: true);

        /// <summary>Specifies the outer position of the radial gradient.</summary>
        public GradientPositionModel OuterPosition => LiveObject<GradientPositionModel>(optional: true);

        /// <summary>Specifies the radius of the radial gradient.</summary>
        public Property<string> Radius => Property<string>(optional: true);
    }

    /// <summary>Interface for a class TextStyle.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "TextStyleModel")]
    public sealed class TextStyleModel : JsObject
    {
        /// <summary>Defines the font-family of the text pointer.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Defines the font-style of the text pointer.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Defines the font-weight of the text pointer.</summary>
        public Property<string> FontWeight => Property<string>(optional: true);

        /// <summary>Defines the font-size of the text pointer.</summary>
        public Property<string> Size => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ColorStop.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "ColorStopModel")]
    public sealed class ColorStopModel : JsObject
    {
        /// <summary>Specifies the color of the gradient.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the offset of the gradient.</summary>
        public Property<string> Offset => Property<string>(optional: true);

        /// <summary>Specifies the opacity of the gradient.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the style of the gradient.</summary>
        public Property<string> Style => Property<string>(optional: true);
    }

    /// <summary>Interface for a class GradientPosition.</summary>
    [Mirrors("@syncfusion/ej2-lineargauge", "GradientPositionModel")]
    public sealed class GradientPositionModel : JsObject
    {
        /// <summary>Specifies the horizontal position of the gradient.</summary>
        public Property<string> X => Property<string>(optional: true);

        /// <summary>Specifies the vertical position of the gradient.</summary>
        public Property<string> Y => Property<string>(optional: true);
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugeContainerType>))]
public enum FusionLinearGaugeContainerType
{
    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,

    /// <summary>EJ2's RoundedRectangle.</summary>
    [JsonStringEnumMemberName("RoundedRectangle")]
    RoundedRectangle,

    /// <summary>EJ2's Thermometer.</summary>
    [JsonStringEnumMemberName("Thermometer")]
    Thermometer,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugeExportType>))]
public enum FusionLinearGaugeExportType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugeLabelPlacement>))]
public enum FusionLinearGaugeLabelPlacement
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Shift.</summary>
    [JsonStringEnumMemberName("Shift")]
    Shift,

    /// <summary>EJ2's Trim.</summary>
    [JsonStringEnumMemberName("Trim")]
    Trim,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugeLinearGaugeTheme>))]
public enum FusionLinearGaugeLinearGaugeTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugeMarkerType>))]
public enum FusionLinearGaugeMarkerType
{
    /// <summary>EJ2's Arrow.</summary>
    [JsonStringEnumMemberName("Arrow")]
    Arrow,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's InvertedArrow.</summary>
    [JsonStringEnumMemberName("InvertedArrow")]
    InvertedArrow,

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
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugeOrientation>))]
public enum FusionLinearGaugeOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>public Enum for PdfPageOrientation.</summary>
public enum FusionLinearGaugePdfPageOrientation
{
    /// <summary>EJ2's 1.</summary>
    Landscape = 1,

    /// <summary>EJ2's 0.</summary>
    Portrait = 0,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugePlacement>))]
public enum FusionLinearGaugePlacement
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

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugePoint>))]
public enum FusionLinearGaugePoint
{
    /// <summary>EJ2's Bar.</summary>
    [JsonStringEnumMemberName("Bar")]
    Bar,

    /// <summary>EJ2's Marker.</summary>
    [JsonStringEnumMemberName("Marker")]
    Marker,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugePosition>))]
public enum FusionLinearGaugePosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionLinearGaugeTooltipPosition>))]
public enum FusionLinearGaugeTooltipPosition
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's End.</summary>
    [JsonStringEnumMemberName("End")]
    End,

    /// <summary>EJ2's Start.</summary>
    [JsonStringEnumMemberName("Start")]
    Start,
}
