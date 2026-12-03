using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A chip list: EJ2's ChipList, a row of chips a person clicks, chooses or deletes.
/// </summary>
[Mirrors("@syncfusion/ej2-buttons", "ChipList")]
public sealed class FusionChipList : FusionComponent
{
    /// <summary>Allows adding the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Add(TypedSource<ChipModel> chipsData) => Method([(Arg<ChipModel>)chipsData]);

    /// <summary>Allows adding the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Add(Arg<double> chipsData) => Method([chipsData]);

    /// <summary>Allows adding the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Add(Arg<IReadOnlyList<double>> chipsData) => Method([chipsData]);

    /// <summary>Allows adding the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Add(Arg<string> chipsData) => Method([chipsData]);

    /// <summary>Allows adding the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Add(Arg<IReadOnlyList<string>> chipsData) => Method([chipsData]);

    /// <summary>Specifies a boolean value that indicates whether the chip item can be dragged and reordered.</summary>
    public Property<bool> AllowDragAndDrop => Property<bool>();

    /// <summary>Specifies the icon CSS class for the avatar in the chip.</summary>
    public Property<string> AvatarIconCss => Property<string>();

    /// <summary>Specifies the customized text value for the avatar in the chip.</summary>
    public Property<string> AvatarText => Property<string>();

    /// <summary>Triggers before the click event of the chip is fired.</summary>
    public Event<ClickEventArgs> BeforeClick => Event<ClickEventArgs>();

    /// <summary>Triggers when a chip is clicked.</summary>
    public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

    /// <summary>Specifies the custom classes to be added to the chip element used to customize the ChipList component.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Fires before removing the chip element.</summary>
    public Event<DeleteEventArgs> Delete => Event<DeleteEventArgs>();

    /// <summary>Triggers when the chip item is removed.</summary>
    public Event<ChipDeletedEventArgs> Deleted => Event<ChipDeletedEventArgs>();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
    public Property<string?> DragArea => Property<string?>();

    /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
    public HTEle DragAreaElement => LiveObject<HTEle>(name: "dragArea", nullable: true);

    /// <summary>Fires when a chip item starts moving due to a drag action.</summary>
    public Event<DragAndDropEventArgs> DragStart => Event<DragAndDropEventArgs>();

    /// <summary>Fires when a chip item is reordered after completing a drag action.</summary>
    public Event<DragAndDropEventArgs> DragStop => Event<DragAndDropEventArgs>();

    /// <summary>Fires while a chip item is being dragged.</summary>
    public Event<DragAndDropEventArgs> Dragging => Event<DragAndDropEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTEle Element => LiveObject<HTEle>();

    /// <summary>Enables or disables the delete functionality of a chip.</summary>
    public Property<bool> EnableDelete => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies a value that indicates whether the chip component is enabled or not.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>A function that finds chip based on given input.</summary>
    public ChipDataArgs Find(TypedSource<HTEle> fields) => ReturnedObject<ChipDataArgs>([(Arg<HTEle>)fields]);

    /// <summary>A function that finds chip based on given input.</summary>
    public ChipDataArgs Find(Arg<double> fields) => ReturnedObject<ChipDataArgs>([fields]);

    /// <summary>Mirrors EJ2's getModuleName.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Mirrors EJ2's getPersistData.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTEle GetRootElement() => ReturnedObject<HTEle>();

    /// <summary>Returns the selected chip(s) data.</summary>
    public SelectedItems GetSelectedChips() => ReturnedObject<SelectedItems>(nullable: true);

    /// <summary>Allows additional HTML attributes such as aria labels, title, name, etc., and accepts n number of attributes in a key-value pair format.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the leading icon CSS class for the chip.</summary>
    public Property<string> LeadingIconCss => Property<string>();

    /// <summary>Specifies the leading icon url for the chip.</summary>
    public Property<string> LeadingIconUrl => Property<string>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's multiSelectedChip.</summary>
    public Property<IReadOnlyList<double>> MultiSelectedChip => Property<IReadOnlyList<double>>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Allows removing the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Remove(TypedSource<HTEle> fields) => Method([(Arg<HTEle>)fields]);

    /// <summary>Allows removing the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Remove(Arg<double> fields) => Method([fields]);

    /// <summary>Allows removing the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Remove(Arg<IReadOnlyList<double>> fields) => Method([fields]);

    /// <summary>Allows selecting the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Select(TypedSource<HTEle> fields, Arg<FusionChipListSelectionType> selectionType) => Method([(Arg<HTEle>)fields, selectionType]);

    /// <summary>Allows selecting the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Select(Arg<double> fields, Arg<FusionChipListSelectionType> selectionType) => Method([fields, selectionType]);

    /// <summary>Allows selecting the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Select(Arg<IReadOnlyList<double>> fields, Arg<FusionChipListSelectionType> selectionType) => Method([fields, selectionType]);

    /// <summary>Allows selecting the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Select(Arg<IReadOnlyList<string>> fields, Arg<FusionChipListSelectionType> selectionType) => Method([fields, selectionType]);

    /// <summary>Allows selecting the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Select(TypedSource<HTEle> fields) => Method([(Arg<HTEle>)fields]);

    /// <summary>Allows selecting the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Select(Arg<double> fields) => Method([fields]);

    /// <summary>Allows selecting the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Select(Arg<IReadOnlyList<double>> fields) => Method([fields]);

    /// <summary>Allows selecting the chip item(s) by passing a single or array of string, number, or ChipModel values.</summary>
    public void Select(Arg<IReadOnlyList<string>> fields) => Method([fields]);

    /// <summary>Defines the selection type of the chip.</summary>
    public Property<FusionChipListSelection> Selection => Property<FusionChipListSelection>();

    /// <summary>Specifies the text content for the chip.</summary>
    public Property<string> Text => Property<string>();

    /// <summary>Specifies the trailing icon CSS class for the chip.</summary>
    public Property<string> TrailingIconCss => Property<string>();

    /// <summary>Specifies the trailing icon url for the chip.</summary>
    public Property<string> TrailingIconUrl => Property<string>();

    /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
    public ReadOnly<HTEle?> DragAreaElementSource => ReadOnly<HTEle?>(name: "dragArea");

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

    /// <summary>What EJ2 passes or holds as ChipModel.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ChipModel")]
    public sealed class ChipModel : JsObject
    {
        /// <summary>Specifies the icon CSS class for the avatar in the chip.</summary>
        public Property<string> AvatarIconCss => Property<string>(optional: true);

        /// <summary>Specifies the customized text value for the avatar in the chip.</summary>
        public Property<string> AvatarText => Property<string>(optional: true);

        /// <summary>Specifies the custom classes to be added to the chip element used to customize the ChipList component.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the chip component is enabled or not.</summary>
        public Property<bool> Enabled => Property<bool>(optional: true);

        /// <summary>Specifies the additional HTML attributes, such as title, styles, class, id, and name, in a key-value pair format and appended to the chip item element of the Chip component.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Specifies the leading icon CSS class for the chip.</summary>
        public Property<string> LeadingIconCss => Property<string>(optional: true);

        /// <summary>Specifies the leading icon url for the chip.</summary>
        public Property<string> LeadingIconUrl => Property<string>(optional: true);

        /// <summary>Specifies the template content to be rendered for each individual chip item.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text content for the chip.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the trailing icon CSS class for the chip.</summary>
        public Property<string> TrailingIconCss => Property<string>(optional: true);

        /// <summary>Specifies the trailing icon url for the chip.</summary>
        public Property<string> TrailingIconUrl => Property<string>(optional: true);

        /// <summary>Defines the value of the chip.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Defines the value of the chip.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ClickEventArgs")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>It denotes whether the item can be clicked or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Data => Property<string>();

        /// <summary>It denotes the clicked item element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event");

        /// <summary>It denotes the clicked item index.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>It denotes whether the clicked item is selected or not.</summary>
        public Property<bool> Selected => Property<bool>(optional: true);

        /// <summary>It denotes the clicked item text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>It denotes the clicked item element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as DeleteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "DeleteEventArgs")]
    public sealed class DeleteEventArgs : JsObject
    {
        /// <summary>It denotes whether the item can be deleted or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Data => Property<string>();

        /// <summary>It denotes the deleted Item element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event");

        /// <summary>It denotes the deleted item index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>It denotes the deleted item text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>It denotes the deleted Item element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as ChipDeletedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ChipDeletedEventArgs")]
    public sealed class ChipDeletedEventArgs : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Data => Property<string>();

        /// <summary>Specifies the index value of the deleted chip item.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Specifies the text value of the deleted chip item.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as HTEle.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "HTEle")]
    public sealed class HTEle : JsObject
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

    /// <summary>What EJ2 passes or holds as DragAndDropEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "DragAndDropEventArgs")]
    public sealed class DragAndDropEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Return the currently dragged chip item.</summary>
        public HTEle DraggedItem => LiveObject<HTEle>();

        /// <summary>Gets draggedItemData, which EJ2 passes here at run time (seen by the probe).</summary>
        public DragAndDropEventArgsDraggedItemData DraggedItemData => LiveObject<DragAndDropEventArgsDraggedItemData>();

        /// <summary>Return the dragged element destination target.</summary>
        public HTEle DropTarget => LiveObject<HTEle>(nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Return the currently dragged chip item.</summary>
        public ReadOnly<HTEle> DraggedItemSource => ReadOnly<HTEle>(name: "draggedItem");

        /// <summary>Return the dragged element destination target.</summary>
        public ReadOnly<HTEle?> DropTargetSource => ReadOnly<HTEle?>(name: "dropTarget");
    }

    /// <summary>What EJ2 passes or holds as ChipDataArgs.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ChipDataArgs")]
    public sealed class ChipDataArgs : JsObject
    {
        /// <summary>It denotes the item element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>It denotes the Item index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>It denotes the item text.</summary>
        public ReadOnly<string?> Text => ReadOnly<string?>();

        /// <summary>It denotes the item element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as SelectedItems.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "SelectedItems")]
    public sealed class SelectedItems : JsObject
    {
        /// <summary>It denotes the selected items index.</summary>
        public Property<IReadOnlyList<int>> Indexes => Property<IReadOnlyList<int>>(name: "Indexes");

        /// <summary>It denotes the selected items element.</summary>
        public LiveObjects<HTEle> Elements => LiveObjects<HTEle>();

        /// <summary>It denotes the selected items text.</summary>
        public Property<IReadOnlyList<string>> Texts => Property<IReadOnlyList<string>>();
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

    /// <summary>What EJ2 passes or holds as ChipList.DragAndDropEventArgs.draggedItemData.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ChipList.DragAndDropEventArgs.draggedItemData")]
    public sealed class DragAndDropEventArgsDraggedItemData : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Data => Property<string>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionChipListSelection>))]
public enum FusionChipListSelection
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionChipListSelectionType>))]
public enum FusionChipListSelectionType
{
    /// <summary>EJ2's index.</summary>
    [JsonStringEnumMemberName("index")]
    Index,

    /// <summary>EJ2's text.</summary>
    [JsonStringEnumMemberName("text")]
    Text,

    /// <summary>EJ2's value.</summary>
    [JsonStringEnumMemberName("value")]
    Value,
}
