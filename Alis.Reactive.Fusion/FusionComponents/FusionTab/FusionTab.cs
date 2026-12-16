using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A tab set: EJ2's Tab, panels a person switches between by their headers.
/// </summary>
[Mirrors("@syncfusion/ej2-navigations", "Tab")]
public sealed class FusionTab : FusionComponent
{
    /// <summary>The event will be fired after adding the item to the Tab.</summary>
    public Event<AddEventArgs> Added => Event<AddEventArgs>();

    /// <summary>The event will be fired before adding the item to the Tab.</summary>
    public Event<AddEventArgs> Adding => Event<AddEventArgs>();

    /// <summary>Sets true to allow drag and drop the Tab items.</summary>
    public Property<bool> AllowDragAndDrop => Property<bool>();

    /// <summary>Specifies the animation configuration settings while showing the content of the Tab.</summary>
    public TabAnimationSettingsModel Animation => LiveObject<TabAnimationSettingsModel>();

    /// <summary>Specifies whether the templates need to be cleared or not while changing the Tab items dynamically.</summary>
    public Property<bool> ClearTemplates => Property<bool>();

    /// <summary>Sets the CSS classes to root element of the Tab that helps to customize component styles.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers, attributes and classes.</summary>
    public void Destroy() => Method();

    /// <summary>The event will be fired when the component gets destroyed.</summary>
    public Event<EventObject> Destroyed => Event<EventObject>();

    /// <summary>Specifies the value to disable/enable the Tab component.</summary>
    public void Disable(Arg<bool> value) => Method([value]);

    /// <summary>Defines the area in which the draggable element movement will be occurring.</summary>
    public Property<string?> DragArea => Property<string?>();

    /// <summary>The event will be fired after dropping the Tab item.</summary>
    public Event<DragEventArgs> Dragged => Event<DragEventArgs>();

    /// <summary>The event will be fired while dragging the Tab item.</summary>
    public Event<DragEventArgs> Dragging => Event<DragEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Tab component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables or disables the specified Tab item.</summary>
    public void EnableTab(Arg<int> index, Arg<bool> value) => Method([index, value]);

    /// <summary>Gets the item index from the Tab.</summary>
    public MethodResult<int> GetItemIndex(Arg<string> tabItemId) => Method<int>([tabItemId]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the orientation of Tab header.</summary>
    public Property<FusionTabHeaderPosition> HeaderPlacement => Property<FusionTabHeaderPosition>();

    /// <summary>Specifies the height of the Tab component.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the Tab component.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Specifies the height style for Tab content.</summary>
    public Property<FusionTabHeightStyles> HeightAdjustMode => Property<FusionTabHeightStyles>();

    /// <summary>Shows or hides the Tab that is in the specified index.</summary>
    public void HideTab(Arg<int> index, Arg<bool> value) => Method([index, value]);

    /// <summary>Shows or hides the Tab that is in the specified index.</summary>
    public void HideTab(Arg<int> index) => Method([index]);

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>An array of object that is used to configure the Tab component.</summary>
    public LiveObjects<TabItemModel> Items => LiveObjects<TabItemModel>();

    /// <summary>Specifies the modes for Tab content.</summary>
    public Property<FusionTabContentLoad> LoadOn => Property<FusionTabContentLoad>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>The event will be fired before dragging the item from Tab.</summary>
    public Event<DragEventArgs> OnDragStart => Event<DragEventArgs>();

    /// <summary>Specifies the Tab display mode when Tab content exceeds the viewing area.</summary>
    public Property<FusionTabOverflowMode> OverflowMode => Property<FusionTabOverflowMode>();

    /// <summary>Refresh the tab component.</summary>
    public void Refresh() => Method();

    /// <summary>To refresh the active tab contents.</summary>
    public void RefreshActiveTab() => Method();

    /// <summary>To refresh the active tab indicator.</summary>
    public void RefreshActiveTabBorder() => Method();

    /// <summary>Reorganizes and adjusts the Tab headers to fit the available width without re-rendering the entire Tab component.</summary>
    public void RefreshOverflow() => Method();

    /// <summary>Removes the items in the Tab from the specified index.</summary>
    public void RemoveTab(Arg<int> index) => Method([index]);

    /// <summary>The event will be fired after removing the item from the Tab.</summary>
    public Event<RemoveEventArgs> Removed => Event<RemoveEventArgs>();

    /// <summary>The event will be fired before removing the item from the Tab.</summary>
    public Event<RemoveEventArgs> Removing => Event<RemoveEventArgs>();

    /// <summary>Determines whether to re-order tab items to show active tab item in the header area or popup when OverflowMode is Popup.</summary>
    public Property<bool> ReorderActiveTab => Property<bool>();

    /// <summary>Specifies the scrolling distance in scroller.</summary>
    public Property<double?> ScrollStep => Property<double?>();

    /// <summary>Specifies the index or HTMLElement to select an item from the Tab.</summary>
    public void Select(TypedSource<HTMLElement> args, TypedSource<EventObject?> @event) => Method([(Arg<HTMLElement>)args, (Arg<EventObject?>)@event]);

    /// <summary>Specifies the index or HTMLElement to select an item from the Tab.</summary>
    public void Select(Arg<double> args, TypedSource<EventObject?> @event) => Method([args, (Arg<EventObject?>)@event]);

    /// <summary>Specifies the index or HTMLElement to select an item from the Tab.</summary>
    public void Select(TypedSource<HTMLElement> args) => Method([(Arg<HTMLElement>)args]);

    /// <summary>Specifies the index or HTMLElement to select an item from the Tab.</summary>
    public void Select(Arg<double> args) => Method([args]);

    /// <summary>The event will be fired after the item gets selected.</summary>
    public Event<SelectEventArgs> Selected => Event<SelectEventArgs>();

    /// <summary>Specifies the index for activating the current Tab item.</summary>
    public Property<double> SelectedItem => Property<double>();

    /// <summary>The event will be fired before the item gets selected.</summary>
    public Event<SelectingEventArgs> Selecting => Event<SelectingEventArgs>();

    /// <summary>Specifies whether to show the close button for header items to remove the item from the Tab.</summary>
    public Property<bool> ShowCloseButton => Property<bool>();

    /// <summary>Defines whether the tab transition should occur or not when performing Touch/Mouse swipe action.</summary>
    public Property<FusionTabTabSwipeMode> SwipeMode => Property<FusionTabTabSwipeMode>();

    /// <summary>Mirrors EJ2's tabId.</summary>
    public Property<string> TabId => Property<string>();

    /// <summary>Specifies the width of the Tab component.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the Tab component.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>An interface that holds options to control the adding and added item action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "AddEventArgs")]
    public sealed class AddEventArgs : JsObject
    {
        /// <summary>Defines the added Tab item element.</summary>
        public LiveObjects<TabItemModel> AddedItems => LiveObjects<TabItemModel>();

        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class TabAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TabAnimationSettingsModel")]
    public sealed class TabAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the animation to appear while moving to next Tab content.</summary>
        public TabActionSettingsModel Next => LiveObject<TabActionSettingsModel>(optional: true);

        /// <summary>Specifies the animation to appear while moving to previous Tab content.</summary>
        public TabActionSettingsModel Previous => LiveObject<TabActionSettingsModel>(optional: true);
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The stopImmediatePropagation() method of the Event interface prevents other listeners of the same event from being called.</summary>
        public void StopImmediatePropagation() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The read-only target property of the Event interface is a reference to the object onto which the event was dispatched.</summary>
        public EventTarget Target => LiveObject<EventTarget>(nullable: true);

        /// <summary>The timeStamp read-only property of the Event interface returns the time (in milliseconds) at which the event was created.</summary>
        public ReadOnly<double> TimeStamp => ReadOnly<double>();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>An interface that holds option to control the dragging and dragged item action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DragEventArgs")]
    public sealed class DragEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Return the clone element.</summary>
        public HTMLElement ClonedElement => LiveObject<HTMLElement>(nullable: true);

        /// <summary>Defines the current dragged Tab item.</summary>
        public HTMLElement DraggedItem => LiveObject<HTMLElement>();

        /// <summary>Defines the dropped Tab item.</summary>
        public HTMLElement DroppedItem => LiveObject<HTMLElement>(nullable: true);

        /// <summary>Return the actual event.</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>defines the Dragged Tab item index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Return the target element.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>Return the clone element.</summary>
        public ReadOnly<HTMLElement?> ClonedElementSource => ReadOnly<HTMLElement?>(name: "clonedElement");

        /// <summary>Defines the current dragged Tab item.</summary>
        public ReadOnly<HTMLElement> DraggedItemSource => ReadOnly<HTMLElement>(name: "draggedItem");

        /// <summary>Defines the dropped Tab item.</summary>
        public ReadOnly<HTMLElement?> DroppedItemSource => ReadOnly<HTMLElement?>(name: "droppedItem");

        /// <summary>Return the target element.</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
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

    /// <summary>Interface for a class TabItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TabItemModel")]
    public sealed class TabItemModel : JsObject
    {
        /// <summary>Specifies the content of Tab item, that is displayed when concern item header is selected.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Sets the CSS classes to the Tab item to customize its styles.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Sets true to disable user interactions of the Tab item.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>The object used for configuring the Tab item header properties.</summary>
        public HeaderModel Header => LiveObject<HeaderModel>(optional: true);

        /// <summary>Specifies the header text of Tab item.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Sets unique ID to Tab item.</summary>
        public Property<string?> Id => Property<string?>(optional: true);

        /// <summary>Specifies the tab order of the Tabs items.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Sets false to hide the Tab item.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>An interface that holds options to control the removing and removed item action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "RemoveEventArgs")]
    public sealed class RemoveEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the removed Tab item index.</summary>
        public Property<int> RemovedIndex => Property<int>();

        /// <summary>Defines the removed Tab item element.</summary>
        public HTMLElement RemovedItem => LiveObject<HTMLElement>();

        /// <summary>Defines the removed Tab item element.</summary>
        public ReadOnly<HTMLElement> RemovedItemSource => ReadOnly<HTMLElement>(name: "removedItem");
    }

    /// <summary>An interface that holds options to control the selected item action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "SelectEventArgs")]
    public sealed class SelectEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Determines whether the event is triggered via user interaction or programmatic way.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the content selection done through swiping.</summary>
        public Property<bool> IsSwiped => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Determines whether the Tab item needs to focus or not after it is selected.</summary>
        public Property<bool> PreventFocus => Property<bool>(optional: true);

        /// <summary>Defines the previous Tab item index.</summary>
        public Property<int> PreviousIndex => Property<int>();

        /// <summary>Defines the previous Tab item element.</summary>
        public HTMLElement PreviousItem => LiveObject<HTMLElement>();

        /// <summary>Defines the selected content.</summary>
        public HTMLElement SelectedContent => LiveObject<HTMLElement>();

        /// <summary>Defines the selected Tab item index.</summary>
        public Property<int> SelectedIndex => Property<int>();

        /// <summary>Defines the selected Tab item element.</summary>
        public HTMLElement SelectedItem => LiveObject<HTMLElement>();

        /// <summary>Defines the previous Tab item element.</summary>
        public ReadOnly<HTMLElement> PreviousItemSource => ReadOnly<HTMLElement>(name: "previousItem");

        /// <summary>Defines the selected content.</summary>
        public ReadOnly<HTMLElement> SelectedContentSource => ReadOnly<HTMLElement>(name: "selectedContent");

        /// <summary>Defines the selected Tab item element.</summary>
        public ReadOnly<HTMLElement> SelectedItemSource => ReadOnly<HTMLElement>(name: "selectedItem");
    }

    /// <summary>An interface that holds options to control the selecting item action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "SelectingEventArgs")]
    public sealed class SelectingEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the type of the event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Determines whether the event is triggered via user interaction or programmatic way.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Defines the content selection done through swiping.</summary>
        public Property<bool> IsSwiped => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Determines whether the Tab item needs to focus or not after it is selected.</summary>
        public Property<bool> PreventFocus => Property<bool>(optional: true);

        /// <summary>Defines the previous Tab item index.</summary>
        public Property<int> PreviousIndex => Property<int>();

        /// <summary>Defines the previous Tab item element.</summary>
        public HTMLElement PreviousItem => LiveObject<HTMLElement>();

        /// <summary>Defines the selected content.</summary>
        public HTMLElement SelectedContent => LiveObject<HTMLElement>();

        /// <summary>Defines the selected Tab item index.</summary>
        public Property<int> SelectedIndex => Property<int>();

        /// <summary>Defines the selected Tab item element.</summary>
        public HTMLElement SelectedItem => LiveObject<HTMLElement>();

        /// <summary>Defines the selecting Tab item content.</summary>
        public HTMLElement SelectingContent => LiveObject<HTMLElement>(nullable: true);

        /// <summary>Defines the selecting Tab item index.</summary>
        public Property<int> SelectingIndex => Property<int>();

        /// <summary>Defines the selecting Tab item element.</summary>
        public HTMLElement SelectingItem => LiveObject<HTMLElement>();

        /// <summary>Defines the type of the event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Defines the previous Tab item element.</summary>
        public ReadOnly<HTMLElement> PreviousItemSource => ReadOnly<HTMLElement>(name: "previousItem");

        /// <summary>Defines the selected content.</summary>
        public ReadOnly<HTMLElement> SelectedContentSource => ReadOnly<HTMLElement>(name: "selectedContent");

        /// <summary>Defines the selected Tab item element.</summary>
        public ReadOnly<HTMLElement> SelectedItemSource => ReadOnly<HTMLElement>(name: "selectedItem");

        /// <summary>Defines the selecting Tab item content.</summary>
        public ReadOnly<HTMLElement?> SelectingContentSource => ReadOnly<HTMLElement?>(name: "selectingContent");

        /// <summary>Defines the selecting Tab item element.</summary>
        public ReadOnly<HTMLElement> SelectingItemSource => ReadOnly<HTMLElement>(name: "selectingItem");
    }

    /// <summary>Interface for a class TabActionSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TabActionSettingsModel")]
    public sealed class TabActionSettingsModel : JsObject
    {
        /// <summary>Specifies the time duration to transform content.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies easing effect applied while transforming content.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the animation effect for displaying Tab content.</summary>
        public Property<FusionTabEffect> Effect => Property<FusionTabEffect>(optional: true);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>The MouseEvent interface represents events that occur due to the user interacting with a pointing device (such as a mouse).</summary>
    [Mirrors("lib.dom", "MouseEvent")]
    public sealed class MouseEvent : JsObject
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

    /// <summary>Interface for a class Header.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "HeaderModel")]
    public sealed class HeaderModel : JsObject
    {
        /// <summary>Specifies the icon class that is used to render an icon in the Tab header.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Options for positioning the icon in the Tab item header.</summary>
        public Property<string> IconPosition => Property<string>(optional: true);

        /// <summary>Specifies the display text of the Tab item header.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the display text of the Tab item header.</summary>
        public HTMLElement TextElement => LiveObject<HTMLElement>(name: "text", optional: true);

        /// <summary>Specifies the display text of the Tab item header.</summary>
        public ReadOnly<HTMLElement?> TextElementSource => ReadOnly<HTMLElement?>(name: "text", optional: true);
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTabContentLoad>))]
public enum FusionTabContentLoad
{
    /// <summary>EJ2's Demand.</summary>
    [JsonStringEnumMemberName("Demand")]
    Demand,

    /// <summary>EJ2's Dynamic.</summary>
    [JsonStringEnumMemberName("Dynamic")]
    Dynamic,

    /// <summary>EJ2's Init.</summary>
    [JsonStringEnumMemberName("Init")]
    Init,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTabEffect>))]
public enum FusionTabEffect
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

    /// <summary>EJ2's FlipLeftDownIn.</summary>
    [JsonStringEnumMemberName("FlipLeftDownIn")]
    FlipLeftDownIn,

    /// <summary>EJ2's FlipLeftDownOut.</summary>
    [JsonStringEnumMemberName("FlipLeftDownOut")]
    FlipLeftDownOut,

    /// <summary>EJ2's FlipLeftUpIn.</summary>
    [JsonStringEnumMemberName("FlipLeftUpIn")]
    FlipLeftUpIn,

    /// <summary>EJ2's FlipLeftUpOut.</summary>
    [JsonStringEnumMemberName("FlipLeftUpOut")]
    FlipLeftUpOut,

    /// <summary>EJ2's FlipRightDownIn.</summary>
    [JsonStringEnumMemberName("FlipRightDownIn")]
    FlipRightDownIn,

    /// <summary>EJ2's FlipRightDownOut.</summary>
    [JsonStringEnumMemberName("FlipRightDownOut")]
    FlipRightDownOut,

    /// <summary>EJ2's FlipRightUpIn.</summary>
    [JsonStringEnumMemberName("FlipRightUpIn")]
    FlipRightUpIn,

    /// <summary>EJ2's FlipRightUpOut.</summary>
    [JsonStringEnumMemberName("FlipRightUpOut")]
    FlipRightUpOut,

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

    /// <summary>EJ2's SlideBottomIn.</summary>
    [JsonStringEnumMemberName("SlideBottomIn")]
    SlideBottomIn,

    /// <summary>EJ2's SlideBottomOut.</summary>
    [JsonStringEnumMemberName("SlideBottomOut")]
    SlideBottomOut,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideLeftIn.</summary>
    [JsonStringEnumMemberName("SlideLeftIn")]
    SlideLeftIn,

    /// <summary>EJ2's SlideLeftOut.</summary>
    [JsonStringEnumMemberName("SlideLeftOut")]
    SlideLeftOut,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideRightIn.</summary>
    [JsonStringEnumMemberName("SlideRightIn")]
    SlideRightIn,

    /// <summary>EJ2's SlideRightOut.</summary>
    [JsonStringEnumMemberName("SlideRightOut")]
    SlideRightOut,

    /// <summary>EJ2's SlideTopIn.</summary>
    [JsonStringEnumMemberName("SlideTopIn")]
    SlideTopIn,

    /// <summary>EJ2's SlideTopOut.</summary>
    [JsonStringEnumMemberName("SlideTopOut")]
    SlideTopOut,

    /// <summary>EJ2's SlideUp.</summary>
    [JsonStringEnumMemberName("SlideUp")]
    SlideUp,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTabHeaderPosition>))]
public enum FusionTabHeaderPosition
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTabHeightStyles>))]
public enum FusionTabHeightStyles
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Content.</summary>
    [JsonStringEnumMemberName("Content")]
    Content,

    /// <summary>EJ2's Fill.</summary>
    [JsonStringEnumMemberName("Fill")]
    Fill,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTabOverflowMode>))]
public enum FusionTabOverflowMode
{
    /// <summary>EJ2's Extended.</summary>
    [JsonStringEnumMemberName("Extended")]
    Extended,

    /// <summary>EJ2's MultiRow.</summary>
    [JsonStringEnumMemberName("MultiRow")]
    MultiRow,

    /// <summary>EJ2's Popup.</summary>
    [JsonStringEnumMemberName("Popup")]
    Popup,

    /// <summary>EJ2's Scrollable.</summary>
    [JsonStringEnumMemberName("Scrollable")]
    Scrollable,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionTabTabSwipeMode>))]
public enum FusionTabTabSwipeMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Mouse.</summary>
    [JsonStringEnumMemberName("Mouse")]
    Mouse,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Touch.</summary>
    [JsonStringEnumMemberName("Touch")]
    Touch,
}
