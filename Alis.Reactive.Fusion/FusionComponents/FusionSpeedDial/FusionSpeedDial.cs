using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A speed dial: EJ2's SpeedDial, a floating button a person presses to open a set of related actions and pick one.
/// </summary>
[Mirrors("@syncfusion/ej2-buttons", "SpeedDial")]
public sealed class FusionSpeedDial : FusionComponent
{
    /// <summary>Provides options to customize the animation applied while opening and closing the popup of speed dial {% codeBlock src='speeddial/animation/index.md' %}{% endcodeBlock %}.</summary>
    public SpeedDialAnimationSettingsModel Animation => LiveObject<SpeedDialAnimationSettingsModel>();

    /// <summary>Event callback that is raised before the speed dial popup is closed.</summary>
    public Event<SpeedDialBeforeOpenCloseEventArgs> BeforeClose => Event<SpeedDialBeforeOpenCloseEventArgs>();

    /// <summary>Event callback that is raised before rendering the speed dial item.</summary>
    public Event<SpeedDialItemEventArgs> BeforeItemRender => Event<SpeedDialItemEventArgs>();

    /// <summary>Event callback that is raised before the speed dial popup is opened.</summary>
    public Event<SpeedDialBeforeOpenCloseEventArgs> BeforeOpen => Event<SpeedDialBeforeOpenCloseEventArgs>();

    /// <summary>Event callback that is raised when a speed dial action item is clicked.</summary>
    public Event<SpeedDialItemEventArgs> Clicked => Event<SpeedDialItemEventArgs>();

    /// <summary>Defines one or more CSS classes to include an icon or image to denote the speed dial is opened and displaying menu items.</summary>
    public Property<string> CloseIconCss => Property<string>();

    /// <summary>Defines the content for the button of SpeedDial.</summary>
    public Property<string> Content => Property<string>();

    /// <summary>Mirrors EJ2's createPopup.</summary>
    public void CreatePopup() => Method();

    /// <summary>Defines one or more CSS classes to customize the appearance of SpeedDial.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Defines the speed dial item display direction when mode is linear .</summary>
    public Property<FusionSpeedDialLinearDirection> Direction => Property<FusionSpeedDialLinearDirection>();

    /// <summary>Defines whether to enable or disable the SpeedDial.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLButtonElement Element => LiveObject<HTMLButtonElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Closes the SpeedDial popup.</summary>
    public void Hide() => Method();

    /// <summary>Defines the position of icon in the button of speed dial.</summary>
    public Property<FusionSpeedDialIconPosition> IconPosition => Property<FusionSpeedDialIconPosition>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies whether the SpeedDial acts as the primary.</summary>
    public Property<bool> IsPrimary => Property<bool>();

    /// <summary>Defines the template content for the speed dial item.</summary>
    public WriteOnly<string> ItemTemplate => WriteOnly<string>();

    /// <summary>Defines the template content for the speed dial item. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<ItemTemplateArgs, string> ItemTemplateCallback => Callback<ItemTemplateArgs, string>(name: "itemTemplate");

    /// <summary>Defines the list of SpeedDial items.</summary>
    public LiveObjects<SpeedDialItemModel> Items => LiveObjects<SpeedDialItemModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Defines whether the speed dial popup can be displayed as modal or modal less.</summary>
    public Property<bool> Modal => Property<bool>();

    /// <summary>Defines the display mode of speed dial action items.</summary>
    public Property<FusionSpeedDialSpeedDialMode> Mode => Property<FusionSpeedDialSpeedDialMode>();

    /// <summary>Event callback that is raised when the SpeedDial popup is closed.</summary>
    public Event<SpeedDialOpenCloseEventArgs> OnClose => Event<SpeedDialOpenCloseEventArgs>();

    /// <summary>Event callback that is raised when the SpeedDial popup is opened.</summary>
    public Event<SpeedDialOpenCloseEventArgs> OnOpen => Event<SpeedDialOpenCloseEventArgs>();

    /// <summary>Defines one or more CSS classes to include an icon or image for the button of SpeedDial when it's closed.</summary>
    public Property<string> OpenIconCss => Property<string>();

    /// <summary>Defines whether to open the popup when the button of SpeedDial is hovered.</summary>
    public Property<bool> OpensOnHover => Property<bool>();

    /// <summary>Defines a template content for popup of SpeedDial.</summary>
    public WriteOnly<string> PopupTemplate => WriteOnly<string>();

    /// <summary>Defines a template content for popup of SpeedDial. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<PopupTemplateArgs, string> PopupTemplateCallback => Callback<PopupTemplateArgs, string>(name: "popupTemplate");

    /// <summary>Defines the position of the button of Speed Dial relative to target.</summary>
    public Property<FusionSpeedDialFabPosition> Position => Property<FusionSpeedDialFabPosition>();

    /// <summary>Provides the options to customize the speed dial action buttons when mode of speed dial is radial {% codeBlock src='speeddial/radialSettings/index.md' %}{% endcodeBlock %}.</summary>
    public RadialSettingsModel RadialSettings => LiveObject<RadialSettingsModel>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Refreshes the button position of speed dial.</summary>
    public void RefreshPosition() => Method();

    /// <summary>Opens the SpeedDial popup to display to display the speed dial items or the popupTemplate.</summary>
    public void Show() => Method();

    /// <summary>Defines the selector that points to the element in which the button of SpeedDial will be positioned.</summary>
    public Property<string> Target => Property<string>();

    /// <summary>Defines the selector that points to the element in which the button of SpeedDial will be positioned.</summary>
    public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target");

    /// <summary>Defines whether the SpeedDial is visible or hidden.</summary>
    public Property<bool> Visible => Property<bool>();

    /// <summary>Interface for a class SpeedDialAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "SpeedDialAnimationSettingsModel")]
    public sealed class SpeedDialAnimationSettingsModel : JsObject
    {
        /// <summary>Defines the delay before starting the animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Defines the duration in milliseconds that the animation takes to open or close the popup.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Defines the type of animation effect used for opening and closing of the Speed Dial items.</summary>
        public Property<FusionSpeedDialSpeedDialAnimationEffect> Effect => Property<FusionSpeedDialSpeedDialAnimationEffect>(optional: true);
    }

    /// <summary>Provides information about the beforeOpen and beforeClose event callback.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "SpeedDialBeforeOpenCloseEventArgs")]
    public sealed class SpeedDialBeforeOpenCloseEventArgs : JsObject
    {
        /// <summary>Defines whether the to cancel the open/close action of speed dial.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Provides the popup element of the speed dial.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event which triggered the open/close action of speed dial.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Provides information about the beforeItemRender and clicked event callback.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "SpeedDialItemEventArgs")]
    public sealed class SpeedDialItemEventArgs : JsObject
    {
        /// <summary>Provides speed dial item element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Provides the original event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Provides speed dial item.</summary>
        public SpeedDialItemModel Item => LiveObject<SpeedDialItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>The HTMLButtonElement interface provides properties and methods (beyond the regular HTMLElement interface it also has available to it by inheritance) for manipulating elements.</summary>
    [Mirrors("lib.dom", "HTMLButtonElement")]
    public sealed class HTMLButtonElement : JsObject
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

    /// <summary>What EJ2 passes or holds as SpeedDial.itemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "SpeedDial.itemTemplate")]
    public sealed class ItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets iconCss, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> IconCss => Property<string>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class SpeedDialItem.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "SpeedDialItemModel")]
    public sealed class SpeedDialItemModel : JsObject
    {
        /// <summary>Defines whether to enable or disable the SpeedDialItem.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines one or more CSS classes to include an icon or image in speed dial item.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines a unique value for the SpeedDialItem which can be used to identify the item in event args.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the text content of SpeedDialItem.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines the title of SpeedDialItem to display tooltip.</summary>
        public Property<string> Title => Property<string>(optional: true);
    }

    /// <summary>Provides information about the open and close event callback.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "SpeedDialOpenCloseEventArgs")]
    public sealed class SpeedDialOpenCloseEventArgs : JsObject
    {
        /// <summary>Provides the popup element of the speed dial.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SpeedDial.popupTemplate.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "SpeedDial.popupTemplate")]
    public sealed class PopupTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>Interface for a class RadialSettings.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "RadialSettingsModel")]
    public sealed class RadialSettingsModel : JsObject
    {
        /// <summary>Defines speed dial action items placement order.</summary>
        public Property<FusionSpeedDialRadialDirection> Direction => Property<FusionSpeedDialRadialDirection>(optional: true);

        /// <summary>Defines end angle of speed dial items placement.</summary>
        public Property<double> EndAngle => Property<double>(optional: true);

        /// <summary>Defines distance of speed dial items placement from the button of Speed Dial.</summary>
        public WriteOnly<double> OffsetNumber => WriteOnly<double>(name: "offset", optional: true);

        /// <summary>Defines distance of speed dial items placement from the button of Speed Dial.</summary>
        public WriteOnly<string> Offset => WriteOnly<string>(optional: true);

        /// <summary>Defines start angle of speed dial items placement.</summary>
        public Property<double> StartAngle => Property<double>(optional: true);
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
}

/// <summary>Defines the position of FAB (Floating Action Button) in target.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeedDialFabPosition>))]
public enum FusionSpeedDialFabPosition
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

    /// <summary>EJ2's MiddleCenter.</summary>
    [JsonStringEnumMemberName("MiddleCenter")]
    MiddleCenter,

    /// <summary>EJ2's MiddleLeft.</summary>
    [JsonStringEnumMemberName("MiddleLeft")]
    MiddleLeft,

    /// <summary>EJ2's MiddleRight.</summary>
    [JsonStringEnumMemberName("MiddleRight")]
    MiddleRight,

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

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeedDialIconPosition>))]
public enum FusionSpeedDialIconPosition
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

/// <summary>Defines the speed dial action items display direction when mode is Linear.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeedDialLinearDirection>))]
public enum FusionSpeedDialLinearDirection
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Down.</summary>
    [JsonStringEnumMemberName("Down")]
    Down,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Up.</summary>
    [JsonStringEnumMemberName("Up")]
    Up,
}

/// <summary>Defines the speed dial action items order, when mode is Radial.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeedDialRadialDirection>))]
public enum FusionSpeedDialRadialDirection
{
    /// <summary>EJ2's AntiClockwise.</summary>
    [JsonStringEnumMemberName("AntiClockwise")]
    AntiClockwise,

    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Clockwise.</summary>
    [JsonStringEnumMemberName("Clockwise")]
    Clockwise,
}

/// <summary>Defines the animation effect applied when open and close the speed dial items.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeedDialSpeedDialAnimationEffect>))]
public enum FusionSpeedDialSpeedDialAnimationEffect
{
    /// <summary>EJ2's Fade.</summary>
    [JsonStringEnumMemberName("Fade")]
    Fade,

    /// <summary>EJ2's FadeZoom.</summary>
    [JsonStringEnumMemberName("FadeZoom")]
    FadeZoom,

    /// <summary>EJ2's FlipLeftDown.</summary>
    [JsonStringEnumMemberName("FlipLeftDown")]
    FlipLeftDown,

    /// <summary>EJ2's FlipLeftUp.</summary>
    [JsonStringEnumMemberName("FlipLeftUp")]
    FlipLeftUp,

    /// <summary>EJ2's FlipRightDown.</summary>
    [JsonStringEnumMemberName("FlipRightDown")]
    FlipRightDown,

    /// <summary>EJ2's FlipRightUp.</summary>
    [JsonStringEnumMemberName("FlipRightUp")]
    FlipRightUp,

    /// <summary>EJ2's FlipXDown.</summary>
    [JsonStringEnumMemberName("FlipXDown")]
    FlipXDown,

    /// <summary>EJ2's FlipXUp.</summary>
    [JsonStringEnumMemberName("FlipXUp")]
    FlipXUp,

    /// <summary>EJ2's FlipYLeft.</summary>
    [JsonStringEnumMemberName("FlipYLeft")]
    FlipYLeft,

    /// <summary>EJ2's FlipYRight.</summary>
    [JsonStringEnumMemberName("FlipYRight")]
    FlipYRight,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideBottom.</summary>
    [JsonStringEnumMemberName("SlideBottom")]
    SlideBottom,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideTop.</summary>
    [JsonStringEnumMemberName("SlideTop")]
    SlideTop,

    /// <summary>EJ2's Zoom.</summary>
    [JsonStringEnumMemberName("Zoom")]
    Zoom,
}

/// <summary>Defines the display mode of speed dial action items in SpeedDial.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeedDialSpeedDialMode>))]
public enum FusionSpeedDialSpeedDialMode
{
    /// <summary>EJ2's Linear.</summary>
    [JsonStringEnumMemberName("Linear")]
    Linear,

    /// <summary>EJ2's Radial.</summary>
    [JsonStringEnumMemberName("Radial")]
    Radial,
}
