using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A tooltip: EJ2's Tooltip, a note that appears beside an element a person points at.
/// </summary>
[Mirrors("@syncfusion/ej2-popups", "Tooltip")]
public sealed class FusionTooltip : FusionComponent
{
    /// <summary>We can trigger afterClose event when the Tooltip Component gets closed.</summary>
    public Event<TooltipEventArgs> AfterClose => Event<TooltipEventArgs>();

    /// <summary>We can trigger afterOpen event after the Tooltip Component gets opened.</summary>
    public Event<TooltipEventArgs> AfterOpen => Event<TooltipEventArgs>();

    /// <summary>We can set the same or different animation option to Tooltip while it is in open or close state.</summary>
    public AnimationModel Animation => LiveObject<AnimationModel>();

    /// <summary>We can trigger beforeClose event before the Tooltip hides from the screen.</summary>
    public Event<TooltipEventArgs> BeforeClose => Event<TooltipEventArgs>();

    /// <summary>We can trigger beforeCollision event for every collision fit calculation.</summary>
    public Event<TooltipEventArgs> BeforeCollision => Event<TooltipEventArgs>();

    /// <summary>We can trigger beforeOpen event before the Tooltip is displayed over the target element.</summary>
    public Event<TooltipEventArgs> BeforeOpen => Event<TooltipEventArgs>();

    /// <summary>We can trigger beforeRender event before the Tooltip and its contents are added to the DOM.</summary>
    public Event<TooltipEventArgs> BeforeRender => Event<TooltipEventArgs>();

    /// <summary>It is used to hide the Tooltip with specific animation effect.</summary>
    public void Close(Arg<FusionTooltipTooltipAnimationSettings> animation) => Method([animation]);

    /// <summary>It is used to hide the Tooltip with specific animation effect.</summary>
    public void Close() => Method();

    /// <summary>It is used to close the Tooltip after a specified delay in milliseconds.</summary>
    public Property<double> CloseDelay => Property<double>();

    /// <summary>It is used to set the container element in which the Tooltip’s pop-up will be appended.</summary>
    public Property<string> Container => Property<string>();

    /// <summary>It is used to set the container element in which the Tooltip’s pop-up will be appended.</summary>
    public HTMLElement ContainerElement => LiveObject<HTMLElement>(name: "container");

    /// <summary>It is used to display the content of Tooltip which can be both string and HTML Elements.</summary>
    public WriteOnly<string> Content => WriteOnly<string>();

    /// <summary>It is used to display the content of Tooltip which can be both string and HTML Elements. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<ContentArgs, string> ContentCallback => Callback<ContentArgs, string>(name: "content");

    /// <summary>It is used to customize the Tooltip which accepts custom CSS class names that defines specific user-defined styles and themes to be applied on the Tooltip element.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>It is used to destroy the Tooltip component.</summary>
    public void Destroy() => Method();

    /// <summary>We can trigger destroyed event when the Tooltip component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>It enables or disables the parsing of HTML string content into HTML DOM elements for Tooltip.</summary>
    public Property<bool> EnableHtmlParse => Property<bool>();

    /// <summary>Specifies whether to display or remove the untrusted HTML values in the Tooltip component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>It is used to set the height of Tooltip component which accepts both string and number values.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>It is used to set the height of Tooltip component which accepts both string and number values.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Allows additional HTML attributes such as tabindex, title, name, etc.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>It is used to display the Tooltip in an open state until closed by manually.</summary>
    public Property<bool> IsSticky => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>It allows the Tooltip to follow the mouse pointer movement over the specified target element.</summary>
    public Property<bool> MouseTrail => Property<bool>();

    /// <summary>It sets the space between the target and Tooltip element in X axis.</summary>
    public Property<double> OffsetX => Property<double>();

    /// <summary>It sets the space between the target and Tooltip element in Y axis.</summary>
    public Property<double> OffsetY => Property<double>();

    /// <summary>It is used to show the Tooltip on the specified target with specific animation settings.</summary>
    public void Open(TypedSource<HTMLElement?> element, Arg<FusionTooltipTooltipAnimationSettings> animation) => Method([(Arg<HTMLElement?>)element, animation]);

    /// <summary>It is used to show the Tooltip on the specified target with specific animation settings.</summary>
    public void Open(TypedSource<HTMLElement?> element) => Method([(Arg<HTMLElement?>)element]);

    /// <summary>It is used to show the Tooltip on the specified target with specific animation settings.</summary>
    public void Open() => Method();

    /// <summary>It is used to open the Tooltip after the specified delay in milliseconds.</summary>
    public Property<double> OpenDelay => Property<double>();

    /// <summary>It is used to determine the device mode to display the Tooltip content.</summary>
    public Property<string> OpensOn => Property<string>();

    /// <summary>It is used to set the position of Tooltip element, with respect to Target element.</summary>
    public Property<FusionTooltipPosition> Position => Property<FusionTooltipPosition>();

    /// <summary>It is used to refresh the Tooltip content and its position.</summary>
    public void Refresh(TypedSource<HTMLElement?> target) => Method([(Arg<HTMLElement?>)target]);

    /// <summary>It is used to refresh the Tooltip content and its position.</summary>
    public void Refresh() => Method();

    /// <summary>It is used to show or hide the tip pointer of Tooltip.</summary>
    public Property<bool> ShowTipPointer => Property<bool>();

    /// <summary>It is used to denote the target selector where the Tooltip need to be displayed.</summary>
    public Property<string> Target => Property<string>();

    /// <summary>It is used to set the position of tip pointer on tooltip.</summary>
    public Property<FusionTooltipTipPointerPosition> TipPointerPosition => Property<FusionTooltipTipPointerPosition>();

    /// <summary>It is used to set the width of Tooltip component which accepts both string and number values.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>It is used to set the width of Tooltip component which accepts both string and number values.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>It is used to set the collision target element as page viewport (window) or Tooltip element, when using the target.</summary>
    public Property<bool> WindowCollision => Property<bool>();

    /// <summary>It is used to set the container element in which the Tooltip’s pop-up will be appended.</summary>
    public ReadOnly<HTMLElement> ContainerElementSource => ReadOnly<HTMLElement>(name: "container");

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Interface for Tooltip event arguments.</summary>
    [Mirrors("@syncfusion/ej2-popups", "TooltipEventArgs")]
    public sealed class TooltipEventArgs : JsObject
    {
        /// <summary>It illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>It is used to denote the Collided Tooltip position.</summary>
        public Property<string> CollidedPosition => Property<string>(optional: true);

        /// <summary>It is used to denote the Tooltip element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(nullable: true);

        /// <summary>It is used to specify the current event object.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>It is used to denote the current target element where the Tooltip is to be displayed.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>It is used to denote the type of the triggered event.</summary>
        public ReadOnly<string?> Type => ReadOnly<string?>();

        /// <summary>It is used to denote the Tooltip element.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element");

        /// <summary>It is used to denote the current target element where the Tooltip is to be displayed.</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
    }

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-popups", "AnimationModel")]
    public sealed class AnimationModel : JsObject
    {
        /// <summary>Animation settings to be applied on the Tooltip, when it is closed.</summary>
        public TooltipAnimationSettings Close => LiveObject<TooltipAnimationSettings>(optional: true);

        /// <summary>Animation settings to be applied on the Tooltip, while it is being shown over the target.</summary>
        public TooltipAnimationSettings Open => LiveObject<TooltipAnimationSettings>(optional: true);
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

    /// <summary>What EJ2 passes or holds as Tooltip.content.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Tooltip.content")]
    public sealed class ContentArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as Tooltip.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Tooltip.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Animation options that are common for both open and close actions of the Tooltip.</summary>
    [Mirrors("@syncfusion/ej2-popups", "TooltipAnimationSettings")]
    public sealed class TooltipAnimationSettings : JsObject
    {
        /// <summary>It is used to denote the delay value in milliseconds and indicating the waiting time before animation begins.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>It is used to denote the duration of the animation that is completed per animation cycle.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>It is used to apply the Animation effect on the Tooltip, during open and close actions.</summary>
        public Property<FusionTooltipEffect> Effect => Property<FusionTooltipEffect>(optional: true);
    }
}

/// <summary>Animation options that are common for both open and close actions of the Tooltip.</summary>
[Mirrors("@syncfusion/ej2-popups", "TooltipAnimationSettings")]
public sealed class FusionTooltipTooltipAnimationSettings
{
    /// <summary>It is used to denote the delay value in milliseconds and indicating the waiting time before animation begins.</summary>
    [JsonPropertyName("delay")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Delay { get; init; }

    /// <summary>It is used to denote the duration of the animation that is completed per animation cycle.</summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Duration { get; init; }

    /// <summary>It is used to apply the Animation effect on the Tooltip, during open and close actions.</summary>
    [JsonPropertyName("effect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionTooltipEffect? Effect { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTooltipEffect>))]
public enum FusionTooltipEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's FadeOut.</summary>
    [JsonStringEnumMemberName("FadeOut")]
    FadeOut,

    /// <summary>EJ2's FadeZoomIn.</summary>
    [JsonStringEnumMemberName("FadeZoomIn")]
    FadeZoomIn,

    /// <summary>EJ2's FadeZoomOut.</summary>
    [JsonStringEnumMemberName("FadeZoomOut")]
    FadeZoomOut,

    /// <summary>EJ2's FlipXDownIn.</summary>
    [JsonStringEnumMemberName("FlipXDownIn")]
    FlipXDownIn,

    /// <summary>EJ2's FlipXDownOut.</summary>
    [JsonStringEnumMemberName("FlipXDownOut")]
    FlipXDownOut,

    /// <summary>EJ2's FlipXUpIn.</summary>
    [JsonStringEnumMemberName("FlipXUpIn")]
    FlipXUpIn,

    /// <summary>EJ2's FlipXUpOut.</summary>
    [JsonStringEnumMemberName("FlipXUpOut")]
    FlipXUpOut,

    /// <summary>EJ2's FlipYLeftIn.</summary>
    [JsonStringEnumMemberName("FlipYLeftIn")]
    FlipYLeftIn,

    /// <summary>EJ2's FlipYLeftOut.</summary>
    [JsonStringEnumMemberName("FlipYLeftOut")]
    FlipYLeftOut,

    /// <summary>EJ2's FlipYRightIn.</summary>
    [JsonStringEnumMemberName("FlipYRightIn")]
    FlipYRightIn,

    /// <summary>EJ2's FlipYRightOut.</summary>
    [JsonStringEnumMemberName("FlipYRightOut")]
    FlipYRightOut,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTooltipPosition>))]
public enum FusionTooltipPosition
{
    /// <summary>EJ2's BottomCenter.</summary>
    [JsonStringEnumMemberName("BottomCenter")]
    BottomCenter,

    /// <summary>EJ2's BottomLeft.</summary>
    [JsonStringEnumMemberName("BottomLeft")]
    BottomLeft,

    /// <summary>EJ2's BottomRight.</summary>
    [JsonStringEnumMemberName("BottomRight")]
    BottomRight,

    /// <summary>EJ2's LeftBottom.</summary>
    [JsonStringEnumMemberName("LeftBottom")]
    LeftBottom,

    /// <summary>EJ2's LeftCenter.</summary>
    [JsonStringEnumMemberName("LeftCenter")]
    LeftCenter,

    /// <summary>EJ2's LeftTop.</summary>
    [JsonStringEnumMemberName("LeftTop")]
    LeftTop,

    /// <summary>EJ2's RightBottom.</summary>
    [JsonStringEnumMemberName("RightBottom")]
    RightBottom,

    /// <summary>EJ2's RightCenter.</summary>
    [JsonStringEnumMemberName("RightCenter")]
    RightCenter,

    /// <summary>EJ2's RightTop.</summary>
    [JsonStringEnumMemberName("RightTop")]
    RightTop,

    /// <summary>EJ2's TopCenter.</summary>
    [JsonStringEnumMemberName("TopCenter")]
    TopCenter,

    /// <summary>EJ2's TopLeft.</summary>
    [JsonStringEnumMemberName("TopLeft")]
    TopLeft,

    /// <summary>EJ2's TopRight.</summary>
    [JsonStringEnumMemberName("TopRight")]
    TopRight,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTooltipTipPointerPosition>))]
public enum FusionTooltipTipPointerPosition
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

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
