using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A progress bar: EJ2's ProgressBar, a bar that fills as a task moves toward its end.
/// </summary>
[Mirrors("@syncfusion/ej2-progressbar", "ProgressBar")]
public sealed class FusionProgressBar : FusionComponent
{
    /// <summary>Animation for the progress bar.</summary>
    public AnimationModel Animation => LiveObject<AnimationModel>();

    /// <summary>Triggers after the animation completed.</summary>
    public Event<IProgressValueEventArgs> AnimationComplete => Event<IProgressValueEventArgs>();

    /// <summary>The configuration for annotation in Progressbar.</summary>
    public LiveObjects<ProgressAnnotationSettingsModel> Annotations => LiveObjects<ProgressAnnotationSettingsModel>();

    /// <summary>Mirrors EJ2's calculateProgressRange.</summary>
    public MethodResult<double> CalculateProgressRange(Arg<double> value, Arg<double> minimum, Arg<double> maximum) => Method<double>([value, minimum, maximum]);

    /// <summary>Mirrors EJ2's calculateProgressRange.</summary>
    public MethodResult<double> CalculateProgressRange(Arg<double> value, Arg<double> minimum) => Method<double>([value, minimum]);

    /// <summary>Mirrors EJ2's calculateProgressRange.</summary>
    public MethodResult<double> CalculateProgressRange(Arg<double> value) => Method<double>([value]);

    /// <summary>Mirrors EJ2's calculateSegmentSize.</summary>
    public MethodResult<string> CalculateSegmentSize(Arg<double> width, Arg<double> thickness) => Method<string>([width, thickness]);

    /// <summary>corner type.</summary>
    public Property<FusionProgressBarCornerType> CornerRadius => Property<FusionProgressBarCornerType>();

    /// <summary>Mirrors EJ2's createClipPath.</summary>
    public ElementObject CreateClipPath(TypedSource<ElementObject?> clipPath, Arg<double> range, Arg<string> d, Arg<bool> refresh, Arg<double> thickness, Arg<bool> isLabel, Arg<bool> isMaximum) => ReturnedObject<ElementObject>([(Arg<ElementObject?>)clipPath, range, d, refresh, thickness, isLabel, isMaximum]);

    /// <summary>Mirrors EJ2's createClipPath.</summary>
    public ElementObject CreateClipPath(TypedSource<ElementObject?> clipPath, Arg<double> range, Arg<string> d, Arg<bool> refresh, Arg<double> thickness, Arg<bool> isLabel) => ReturnedObject<ElementObject>([(Arg<ElementObject?>)clipPath, range, d, refresh, thickness, isLabel]);

    /// <summary>Mirrors EJ2's createClipPath.</summary>
    public ElementObject CreateClipPath(TypedSource<ElementObject?> clipPath, Arg<double> range, Arg<string> d, Arg<bool> refresh, Arg<double> thickness) => ReturnedObject<ElementObject>([(Arg<ElementObject?>)clipPath, range, d, refresh, thickness]);

    /// <summary>Mirrors EJ2's createClipPath.</summary>
    public ElementObject CreateClipPath(TypedSource<ElementObject?> clipPath, Arg<double> range, Arg<string> d, Arg<bool> refresh) => ReturnedObject<ElementObject>([(Arg<ElementObject?>)clipPath, range, d, refresh]);

    /// <summary>Mirrors EJ2's createClipPath.</summary>
    public ElementObject CreateClipPath(TypedSource<ElementObject?> clipPath, Arg<double> range, Arg<string> d) => ReturnedObject<ElementObject>([(Arg<ElementObject?>)clipPath, range, d]);

    /// <summary>Mirrors EJ2's createClipPath.</summary>
    public ElementObject CreateClipPath(TypedSource<ElementObject?> clipPath, Arg<double> range) => ReturnedObject<ElementObject>([(Arg<ElementObject?>)clipPath, range]);

    /// <summary>Mirrors EJ2's createClipPath.</summary>
    public ElementObject CreateClipPath(TypedSource<ElementObject?> clipPath) => ReturnedObject<ElementObject>([(Arg<ElementObject?>)clipPath]);

    /// <summary>Mirrors EJ2's createClipPath.</summary>
    public ElementObject CreateClipPath() => ReturnedObject<ElementObject>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>To destroy the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>pie view.</summary>
    public Property<bool> EnablePieProgress => Property<bool>();

    /// <summary>disable the trackSegment.</summary>
    public Property<bool> EnableProgressSegments => Property<bool>();

    /// <summary>right to left.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>endAngle for circular progress bar.</summary>
    public Property<double> EndAngle => Property<double>();

    /// <summary>gapwidth of the segment.</summary>
    public Property<double?> GapWidth => Property<double?>();

    /// <summary>Mirrors EJ2's getModuleName.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Mirrors EJ2's getPathLine.</summary>
    public MethodResult<string> GetPathLine(Arg<double> x, Arg<double> width, Arg<double> thickness) => Method<string>([x, width, thickness]);

    /// <summary>Mirrors EJ2's getPersistData.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>height of the progress bar.</summary>
    public Property<string?> Height => Property<string?>();

    /// <summary>Mirrors EJ2's hide.</summary>
    public void Hide() => Method();

    /// <summary>progress radius for circular.</summary>
    public Property<string> InnerRadius => Property<string>();

    /// <summary>Active state.</summary>
    public Property<bool> IsActive => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>gradient.</summary>
    public Property<bool> IsGradient => Property<bool>();

    /// <summary>Indeterminate progress.</summary>
    public Property<bool> IsIndeterminate => Property<bool>();

    /// <summary>striped.</summary>
    public Property<bool> IsStriped => Property<bool>();

    /// <summary>labelOnTrack.</summary>
    public Property<bool> LabelOnTrack => Property<bool>();

    /// <summary>Option for customizing the label text.</summary>
    public FontModel LabelStyle => LiveObject<FontModel>();

    /// <summary>Triggers before the progress bar get rendered.</summary>
    public Event<ILoadedEventArgs> Load => Event<ILoadedEventArgs>();

    /// <summary>Triggers after the progress bar has loaded.</summary>
    public Event<ILoadedEventArgs> Loaded => Event<ILoadedEventArgs>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>margin size.</summary>
    public MarginModel Margin => LiveObject<MarginModel>();

    /// <summary>maximum progress value.</summary>
    public Property<double> Maximum => Property<double>();

    /// <summary>minimum progress value.</summary>
    public Property<double> Minimum => Property<double>();

    /// <summary>Trigger after mouse click.</summary>
    public Event<IMouseEventArgs> MouseClick => Event<IMouseEventArgs>();

    /// <summary>Trigger after mouse down.</summary>
    public Event<IMouseEventArgs> MouseDown => Event<IMouseEventArgs>();

    /// <summary>Trigger after mouse down.</summary>
    public Event<IMouseEventArgs> MouseLeave => Event<IMouseEventArgs>();

    /// <summary>Trigger after mouse move.</summary>
    public Event<IMouseEventArgs> MouseMove => Event<IMouseEventArgs>();

    /// <summary>Trigger after mouse up.</summary>
    public Event<IMouseEventArgs> MouseUp => Event<IMouseEventArgs>();

    /// <summary>Mirrors EJ2's onPropertyChanged.</summary>
    public void OnPropertyChanged(TypedSource<ProgressBarModel> newProp, TypedSource<ProgressBarModel> oldProp) => Method([(Arg<ProgressBarModel>)newProp, (Arg<ProgressBarModel>)oldProp]);

    /// <summary>ProgressAnnotation module to use annotations.</summary>
    public ProgressAnnotation ProgressAnnotationModule => LiveObject<ProgressAnnotation>();

    /// <summary>progressColor.</summary>
    public Property<string?> ProgressColor => Property<string?>();

    /// <summary>Triggers after the progress value completed.</summary>
    public Event<IProgressValueEventArgs> ProgressCompleted => Event<IProgressValueEventArgs>();

    /// <summary>progress thickness.</summary>
    public Property<double> ProgressThickness => Property<double>();

    /// <summary>ProgressTooltip module to use tooltip.</summary>
    public ProgressTooltip ProgressTooltipModule => LiveObject<ProgressTooltip>();

    /// <summary>track radius for circular.</summary>
    public Property<string> Radius => Property<string>();

    /// <summary>RangeColor in Progressbar.</summary>
    public LiveObjects<RangeColorModel> RangeColors => LiveObjects<RangeColorModel>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Mirrors EJ2's removeSvg.</summary>
    public void RemoveSvg() => Method();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<ModuleDeclaration> RequiredModules() => ReturnedObjects<ModuleDeclaration>();

    /// <summary>modes of linear progress.</summary>
    public Property<FusionProgressBarModeType?> Role => Property<FusionProgressBarModeType?>();

    /// <summary>secondary progress value.</summary>
    public Property<double?> SecondaryProgress => Property<double?>();

    /// <summary>Defines color for the secondary progress bar.</summary>
    public Property<string> SecondaryProgressColor => Property<string>();

    /// <summary>Defines thickness for the secondary progress bar.</summary>
    public Property<double?> SecondaryProgressThickness => Property<double?>();

    /// <summary>Segment color.</summary>
    public Property<IReadOnlyList<string>?> SegmentColor => Property<IReadOnlyList<string>?>();

    /// <summary>segmentCount of the progress bar.</summary>
    public Property<int> SegmentCount => Property<int>();

    /// <summary>Mirrors EJ2's show.</summary>
    public void Show() => Method();

    /// <summary>label of the progress bar.</summary>
    public Property<bool> ShowProgressValue => Property<bool>();

    /// <summary>startAngle for circular progress bar.</summary>
    public Property<double> StartAngle => Property<double>();

    /// <summary>Triggers before the progress bar label renders.</summary>
    public Event<ITextRenderEventArgs> TextRender => Event<ITextRenderEventArgs>();

    /// <summary>theme style.</summary>
    public Property<FusionProgressBarProgressTheme> Theme => Property<FusionProgressBarProgressTheme>();

    /// <summary>Options for customizing the tooltip of progressbar.</summary>
    public TooltipSettingsModel Tooltip => LiveObject<TooltipSettingsModel>();

    /// <summary>Triggers before the tooltip for series is rendered.</summary>
    public Event<ITooltipRenderEventArgs> TooltipRender => Event<ITooltipRenderEventArgs>();

    /// <summary>trackColor.</summary>
    public Property<string?> TrackColor => Property<string?>();

    /// <summary>track thickness.</summary>
    public Property<double> TrackThickness => Property<double>();

    /// <summary>type of the progress bar.</summary>
    public Property<FusionProgressBarProgressType> Type => Property<FusionProgressBarProgressType>();

    /// <summary>progress value.</summary>
    public Property<double?> Value => Property<double?>();

    /// <summary>Triggers after the value has changed.</summary>
    public Event<IProgressValueEventArgs> ValueChanged => Event<IProgressValueEventArgs>();

    /// <summary>width of the progress bar.</summary>
    public Property<string?> Width => Property<string?>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "AnimationModel")]
    public sealed class AnimationModel : JsObject
    {
        /// <summary>delay.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>duration.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>enable.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);
    }

    /// <summary>Event for progress bar.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "IProgressValueEventArgs")]
    public sealed class IProgressValueEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's progressColor.</summary>
        public ReadOnly<string?> ProgressColor => ReadOnly<string?>();

        /// <summary>Mirrors EJ2's trackColor.</summary>
        public ReadOnly<string?> TrackColor => ReadOnly<string?>();

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<double> Value => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class ProgressAnnotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ProgressAnnotationSettingsModel")]
    public sealed class ProgressAnnotationSettingsModel : JsObject
    {
        /// <summary>to move annotation.</summary>
        public Property<double> AnnotationAngle => Property<double>(optional: true);

        /// <summary>to move annotation.</summary>
        public Property<string> AnnotationRadius => Property<string>(optional: true);

        /// <summary>Content of the annotation, which accepts the id of the custom element.</summary>
        public Property<string?> Content => Property<string?>(optional: true);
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

    /// <summary>Interface for a class Font.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "FontModel")]
    public sealed class FontModel : JsObject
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
        public Property<double?> Opacity => Property<double?>(optional: true);

        /// <summary>Font size for the text.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>label text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>text alignment for label.</summary>
        public Property<FusionProgressBarTextAlignmentType> TextAlignment => Property<FusionProgressBarTextAlignmentType>(optional: true);
    }

    /// <summary>loadedEvent for progress bar.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ILoadedEventArgs")]
    public sealed class ILoadedEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>To customize top bottom value.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>To customize top left value.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>To customize top right value.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>To customize top margin value.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IMouseEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "IMouseEventArgs")]
    public sealed class IMouseEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's target.</summary>
        public Property<string> Target => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class ProgressBar.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ProgressBarModel")]
    public sealed class ProgressBarModel : JsObject
    {
        /// <summary>Animation for the progress bar.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>The configuration for annotation in Progressbar.</summary>
        public LiveObjects<ProgressAnnotationSettingsModel> Annotations => LiveObjects<ProgressAnnotationSettingsModel>(optional: true);

        /// <summary>corner type.</summary>
        public Property<FusionProgressBarCornerType> CornerRadius => Property<FusionProgressBarCornerType>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>pie view.</summary>
        public Property<bool> EnablePieProgress => Property<bool>(optional: true);

        /// <summary>disable the trackSegment.</summary>
        public Property<bool> EnableProgressSegments => Property<bool>(optional: true);

        /// <summary>right to left.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>endAngle for circular progress bar.</summary>
        public Property<double> EndAngle => Property<double>(optional: true);

        /// <summary>gapwidth of the segment.</summary>
        public Property<double?> GapWidth => Property<double?>(optional: true);

        /// <summary>height of the progress bar.</summary>
        public Property<string?> Height => Property<string?>(optional: true);

        /// <summary>progress radius for circular.</summary>
        public Property<string> InnerRadius => Property<string>(optional: true);

        /// <summary>Active state.</summary>
        public Property<bool> IsActive => Property<bool>(optional: true);

        /// <summary>gradient.</summary>
        public Property<bool> IsGradient => Property<bool>(optional: true);

        /// <summary>Indeterminate progress.</summary>
        public Property<bool> IsIndeterminate => Property<bool>(optional: true);

        /// <summary>striped.</summary>
        public Property<bool> IsStriped => Property<bool>(optional: true);

        /// <summary>labelOnTrack.</summary>
        public Property<bool> LabelOnTrack => Property<bool>(optional: true);

        /// <summary>Option for customizing the label text.</summary>
        public FontModel LabelStyle => LiveObject<FontModel>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>margin size.</summary>
        public MarginModel Margin => LiveObject<MarginModel>(optional: true);

        /// <summary>maximum progress value.</summary>
        public Property<double> Maximum => Property<double>(optional: true);

        /// <summary>minimum progress value.</summary>
        public Property<double> Minimum => Property<double>(optional: true);

        /// <summary>progressColor.</summary>
        public Property<string?> ProgressColor => Property<string?>(optional: true);

        /// <summary>progress thickness.</summary>
        public Property<double> ProgressThickness => Property<double>(optional: true);

        /// <summary>track radius for circular.</summary>
        public Property<string> Radius => Property<string>(optional: true);

        /// <summary>RangeColor in Progressbar.</summary>
        public LiveObjects<RangeColorModel> RangeColors => LiveObjects<RangeColorModel>(optional: true);

        /// <summary>modes of linear progress.</summary>
        public Property<FusionProgressBarModeType?> Role => Property<FusionProgressBarModeType?>(optional: true);

        /// <summary>secondary progress value.</summary>
        public Property<double?> SecondaryProgress => Property<double?>(optional: true);

        /// <summary>Defines color for the secondary progress bar.</summary>
        public Property<string> SecondaryProgressColor => Property<string>(optional: true);

        /// <summary>Defines thickness for the secondary progress bar.</summary>
        public Property<double?> SecondaryProgressThickness => Property<double?>(optional: true);

        /// <summary>Segment color.</summary>
        public Property<IReadOnlyList<string>?> SegmentColor => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>segmentCount of the progress bar.</summary>
        public Property<int> SegmentCount => Property<int>(optional: true);

        /// <summary>label of the progress bar.</summary>
        public Property<bool> ShowProgressValue => Property<bool>(optional: true);

        /// <summary>startAngle for circular progress bar.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);

        /// <summary>theme style.</summary>
        public Property<FusionProgressBarProgressTheme> Theme => Property<FusionProgressBarProgressTheme>(optional: true);

        /// <summary>Options for customizing the tooltip of progressbar.</summary>
        public TooltipSettingsModel Tooltip => LiveObject<TooltipSettingsModel>(optional: true);

        /// <summary>trackColor.</summary>
        public Property<string?> TrackColor => Property<string?>(optional: true);

        /// <summary>track thickness.</summary>
        public Property<double> TrackThickness => Property<double>(optional: true);

        /// <summary>type of the progress bar.</summary>
        public Property<FusionProgressBarProgressType> Type => Property<FusionProgressBarProgressType>(optional: true);

        /// <summary>progress value.</summary>
        public Property<double?> Value => Property<double?>(optional: true);

        /// <summary>width of the progress bar.</summary>
        public Property<string?> Width => Property<string?>(optional: true);
    }

    /// <summary>Class for progress annotation.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ProgressAnnotation")]
    public sealed class ProgressAnnotation : JsObject
    {
        /// <summary>Mirrors EJ2's parentElement.</summary>
        public HTMLElement ParentElement => LiveObject<HTMLElement>();

        /// <summary>To process the annotation.</summary>
        public void ProcessAnnotation(TypedSource<ProgressAnnotationSettings> annotation, Arg<int> index, TypedSource<HTMLElement> parentElement) => Method([(Arg<ProgressAnnotationSettings>)annotation, index, (Arg<HTMLElement>)parentElement]);

        /// <summary>Mirrors EJ2's render.</summary>
        public HTMLElement Render(TypedSource<ProgressAnnotationSettings> annotation, Arg<int> index) => ReturnedObject<HTMLElement>([(Arg<ProgressAnnotationSettings>)annotation, index]);

        /// <summary>Mirrors EJ2's setElementStyle.</summary>
        public void SetElementStyle(TypedSource<ProgressLocation> location, TypedSource<HTMLElement> element, TypedSource<HTMLElement> parentElement) => Method([(Arg<ProgressLocation>)location, (Arg<HTMLElement>)element, (Arg<HTMLElement>)parentElement]);

        /// <summary>Mirrors EJ2's parentElement.</summary>
        public ReadOnly<HTMLElement> ParentElementSource => ReadOnly<HTMLElement>(name: "parentElement");
    }

    /// <summary>class for tooltip.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ProgressTooltip")]
    public sealed class ProgressTooltip : JsObject
    {
        /// <summary>Mirrors EJ2's isRendered.</summary>
        public Property<bool> IsRendered => Property<bool>();

        /// <summary>Function to remove tooltip.</summary>
        public void RemoveTooltip(Arg<double> duration) => Method([duration]);

        /// <summary>Method to render the tooltip for progress bar.</summary>
        public void Tooltip(TypedSource<EventObject?> e) => Method([(Arg<EventObject?>)e]);

        /// <summary>Method to render the tooltip for progress bar.</summary>
        public void Tooltip() => Method();
    }

    /// <summary>Interface for a class RangeColor.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "RangeColorModel")]
    public sealed class RangeColorModel : JsObject
    {
        /// <summary>color.</summary>
        public Property<string?> Color => Property<string?>(optional: true);

        /// <summary>end.</summary>
        public Property<double?> End => Property<double?>(optional: true);

        /// <summary>start.</summary>
        public Property<double?> Start => Property<double?>(optional: true);
    }

    /// <summary>Interface for module declaration.</summary>
    [Mirrors("@syncfusion/ej2-base", "ModuleDeclaration")]
    public sealed class ModuleDeclaration : JsObject
    {
        /// <summary>Specifies whether it is a property or not.</summary>
        public Property<bool> IsProperty => Property<bool>(optional: true);

        /// <summary>Specifies the member for module declaration.</summary>
        public Property<string> Member => Property<string>();

        /// <summary>Specifies the name for module declaration.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>loadedEvent for progress bar.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ITextRenderEventArgs")]
    public sealed class ITextRenderEventArgs : JsObject
    {
        /// <summary>Defines the text.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the color.</summary>
        public ReadOnly<string?> Color => ReadOnly<string?>();

        /// <summary>Defines the text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>Options to customize tooltip borders.</summary>
        public BorderModel Border => LiveObject<BorderModel>(optional: true);

        /// <summary>If set to true, tooltip will be displayed for the progress bar.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>The fill color of the tooltip that accepts value in hex as a valid CSS color string.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Format the tooltip content.</summary>
        public Property<string> Format => Property<string>(optional: true);

        /// <summary>If set to true, tooltip will be displayed for the progress bar on mouse hover.</summary>
        public Property<bool> ShowTooltipOnHover => Property<bool>(optional: true);

        /// <summary>Options to customize the tooltip text.</summary>
        public FontModel TextStyle => LiveObject<FontModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ITooltipRenderEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ITooltipRenderEventArgs")]
    public sealed class ITooltipRenderEventArgs : JsObject
    {
        /// <summary>Defines the event cancel status.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines tooltip text collections.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>Annotation.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ProgressAnnotationSettings")]
    public sealed class ProgressAnnotationSettings : JsObject
    {
        /// <summary>to move annotation.</summary>
        public Property<double> AnnotationAngle => Property<double>();

        /// <summary>to move annotation.</summary>
        public Property<string> AnnotationRadius => Property<string>();

        /// <summary>Content of the annotation, which accepts the id of the custom element.</summary>
        public Property<string?> Content => Property<string?>();
    }

    /// <summary>What EJ2 passes or holds as ProgressLocation.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "ProgressLocation")]
    public sealed class ProgressLocation : JsObject
    {
        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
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

    /// <summary>Interface for a class Border.</summary>
    [Mirrors("@syncfusion/ej2-progressbar", "BorderModel")]
    public sealed class BorderModel : JsObject
    {
        /// <summary>The color of the border that accepts value in hex as a valid CSS color string.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>The width of the border in pixels.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }
}

/// <summary>Interface for a class Animation.</summary>
[Mirrors("@syncfusion/ej2-progressbar", "AnimationModel")]
public sealed class FusionProgressBarAnimationModel
{
    /// <summary>delay.</summary>
    [JsonPropertyName("delay")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Delay { get; init; }

    /// <summary>duration.</summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Duration { get; init; }

    /// <summary>enable.</summary>
    [JsonPropertyName("enable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enable { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionProgressBarCornerType>))]
public enum FusionProgressBarCornerType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Round.</summary>
    [JsonStringEnumMemberName("Round")]
    Round,

    /// <summary>EJ2's Round4px.</summary>
    [JsonStringEnumMemberName("Round4px")]
    Round4px,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionProgressBarModeType>))]
public enum FusionProgressBarModeType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Danger.</summary>
    [JsonStringEnumMemberName("Danger")]
    Danger,

    /// <summary>EJ2's Info.</summary>
    [JsonStringEnumMemberName("Info")]
    Info,

    /// <summary>EJ2's Success.</summary>
    [JsonStringEnumMemberName("Success")]
    Success,

    /// <summary>EJ2's Warning.</summary>
    [JsonStringEnumMemberName("Warning")]
    Warning,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionProgressBarProgressTheme>))]
public enum FusionProgressBarProgressTheme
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionProgressBarProgressType>))]
public enum FusionProgressBarProgressType
{
    /// <summary>EJ2's Circular.</summary>
    [JsonStringEnumMemberName("Circular")]
    Circular,

    /// <summary>EJ2's Linear.</summary>
    [JsonStringEnumMemberName("Linear")]
    Linear,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionProgressBarTextAlignmentType>))]
public enum FusionProgressBarTextAlignmentType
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
