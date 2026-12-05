using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A sidebar: EJ2's Sidebar, a panel that slides in beside the page and out again.
/// </summary>
[Mirrors("@syncfusion/ej2-navigations", "Sidebar")]
public sealed class FusionSidebar : FusionComponent
{
    /// <summary>Enable or disable the animation transitions on expanding or collapsing the Sidebar.</summary>
    public Property<bool> Animate => Property<bool>();

    /// <summary>Triggers when the state(expand/collapse) of the component is changed.</summary>
    public Event<ChangeEventArgs> Change => Event<ChangeEventArgs>();

    /// <summary>Triggers when component is closed.</summary>
    public Event<EventArgs> Close => Event<EventArgs>();

    /// <summary>Specifies whether the Sidebar need to be closed or not when document area is clicked.</summary>
    public Property<bool> CloseOnDocumentClick => Property<bool>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Mirrors EJ2's defaultBackdropDiv.</summary>
    public HTMLElement DefaultBackdropDiv => LiveObject<HTMLElement>();

    /// <summary>Removes the control from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when component gets destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Specifies the size of the Sidebar in dock state.</summary>
    public WriteOnly<double> DockSizeNumber => WriteOnly<double>(name: "dockSize");

    /// <summary>Specifies the size of the Sidebar in dock state.</summary>
    public WriteOnly<string> DockSize => WriteOnly<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Specifies the docking state of the component.</summary>
    public Property<bool> EnableDock => Property<bool>();

    /// <summary>Enables the expand or collapse while swiping in touch devices.</summary>
    public Property<bool> EnableGestures => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Specifies the Sidebar in RTL mode that displays the content in the right-to-left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Hide the Sidebar component, if it is in an open state.</summary>
    public void Hide(TypedSource<EventObject?> e) => Method([(Arg<EventObject?>)e]);

    /// <summary>Hide the Sidebar component, if it is in an open state.</summary>
    public void Hide() => Method();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Gets or sets the Sidebar component is open or close.</summary>
    public Property<bool> IsOpen => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Triggers when component is opened.</summary>
    public Event<EventArgs> Open => Event<EventArgs>();

    /// <summary>Specifies the position of the Sidebar (Left/Right) corresponding to the main content.</summary>
    public Property<FusionSidebarSidebarPosition> Position => Property<FusionSidebarSidebarPosition>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Shows the Sidebar component, if it is in closed state.</summary>
    public void Show(TypedSource<EventObject?> e) => Method([(Arg<EventObject?>)e]);

    /// <summary>Shows the Sidebar component, if it is in closed state.</summary>
    public void Show() => Method();

    /// <summary>Specifies the whether to apply overlay options to main content when the Sidebar is in an open state.</summary>
    public Property<bool> ShowBackdrop => Property<bool>();

    /// <summary>Allows to place the sidebar inside the target element.</summary>
    public Property<string?> Target => Property<string?>();

    /// <summary>Allows to place the sidebar inside the target element.</summary>
    public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", nullable: true);

    /// <summary>Shows or hides the Sidebar based on the current state.</summary>
    public void Toggle() => Method();

    /// <summary>Specifies the expanding types of the Sidebar.</summary>
    public Property<FusionSidebarSidebarType> Type => Property<FusionSidebarSidebarType>();

    /// <summary>Specifies the width of the Sidebar.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the Sidebar.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Specifies the z-index of the Sidebar.</summary>
    public WriteOnly<int> ZIndexNumber => WriteOnly<int>(name: "zIndex");

    /// <summary>Specifies the z-index of the Sidebar.</summary>
    public WriteOnly<string> ZIndex => WriteOnly<string>();

    /// <summary>Defines the event arguments for the event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ChangeEventArgs")]
    public sealed class ChangeEventArgs : JsObject
    {
        /// <summary>Defines the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Returns event name.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as EventArgs.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "EventArgs")]
    public sealed class EventArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Defines the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Defines the boolean that returns true when the Sidebar is closed by user interaction, otherwise returns false.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the Sidebar model.</summary>
        public SidebarModel Model => LiveObject<SidebarModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines the original event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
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

    /// <summary>What EJ2 passes or holds as Sidebar.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "Sidebar.destroyed")]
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

    /// <summary>Interface for a class Sidebar.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "SidebarModel")]
    public sealed class SidebarModel : JsObject
    {
        /// <summary>Enable or disable the animation transitions on expanding or collapsing the Sidebar.</summary>
        public Property<bool> Animate => Property<bool>(optional: true);

        /// <summary>Triggers when the state(expand/collapse) of the component is changed.</summary>
        public Event<ChangeEventArgs> Change => Event<ChangeEventArgs>();

        /// <summary>Triggers when component is closed.</summary>
        public Event<EventArgs> Close => Event<EventArgs>();

        /// <summary>Specifies whether the Sidebar need to be closed or not when document area is clicked.</summary>
        public Property<bool> CloseOnDocumentClick => Property<bool>(optional: true);

        /// <summary>Triggers when component gets destroyed.</summary>
        public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

        /// <summary>Specifies the size of the Sidebar in dock state.</summary>
        public WriteOnly<double> DockSizeNumber => WriteOnly<double>(name: "dockSize", optional: true);

        /// <summary>Specifies the size of the Sidebar in dock state.</summary>
        public WriteOnly<string> DockSize => WriteOnly<string>(optional: true);

        /// <summary>Specifies the docking state of the component.</summary>
        public Property<bool> EnableDock => Property<bool>(optional: true);

        /// <summary>Enables the expand or collapse while swiping in touch devices.</summary>
        public Property<bool> EnableGestures => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Specifies the Sidebar in RTL mode that displays the content in the right-to-left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Gets or sets the Sidebar component is open or close.</summary>
        public Property<bool> IsOpen => Property<bool>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Triggers when component is opened.</summary>
        public Event<EventArgs> Open => Event<EventArgs>();

        /// <summary>Specifies the position of the Sidebar (Left/Right) corresponding to the main content.</summary>
        public Property<FusionSidebarSidebarPosition> Position => Property<FusionSidebarSidebarPosition>(optional: true);

        /// <summary>Specifies the whether to apply overlay options to main content when the Sidebar is in an open state.</summary>
        public Property<bool> ShowBackdrop => Property<bool>(optional: true);

        /// <summary>Allows to place the sidebar inside the target element.</summary>
        public Property<string?> Target => Property<string?>(optional: true);

        /// <summary>Allows to place the sidebar inside the target element.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true, nullable: true);

        /// <summary>Specifies the expanding types of the Sidebar.</summary>
        public Property<FusionSidebarSidebarType> Type => Property<FusionSidebarSidebarType>(optional: true);

        /// <summary>Specifies the width of the Sidebar.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Sidebar.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>Specifies the z-index of the Sidebar.</summary>
        public WriteOnly<int> ZIndexNumber => WriteOnly<int>(name: "zIndex", optional: true);

        /// <summary>Specifies the z-index of the Sidebar.</summary>
        public WriteOnly<string> ZIndex => WriteOnly<string>(optional: true);
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSidebarSidebarPosition>))]
public enum FusionSidebarSidebarPosition
{
    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSidebarSidebarType>))]
public enum FusionSidebarSidebarType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Over.</summary>
    [JsonStringEnumMemberName("Over")]
    Over,

    /// <summary>EJ2's Push.</summary>
    [JsonStringEnumMemberName("Push")]
    Push,

    /// <summary>EJ2's Slide.</summary>
    [JsonStringEnumMemberName("Slide")]
    Slide,
}
