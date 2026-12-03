using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A list view: EJ2's ListView, a list of items a person selects or checks.
/// </summary>
[Mirrors("@syncfusion/ej2-lists", "ListView")]
public sealed class FusionListView : FusionComponent
{
    /// <summary>Triggers when every ListView action starts.</summary>
    public Event<ActionBeginEventArgs> ActionBegin => Event<ActionBeginEventArgs>();

    /// <summary>Triggers when every ListView actions completed.</summary>
    public Event<MouseEvent> ActionComplete => Event<MouseEvent>();

    /// <summary>Triggers, when the data fetch request from the remote server, fails.</summary>
    public Event<MouseEvent> ActionFailure => Event<MouseEvent>();

    /// <summary>Adds the new list item(s) to the current ListView.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> data, TypedSource<FieldsObject?> fields, Arg<int> index) => Method([data, (Arg<FieldsObject?>)fields, index]);

    /// <summary>Adds the new list item(s) to the current ListView.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> data, TypedSource<FieldsObject?> fields) => Method([data, (Arg<FieldsObject?>)fields]);

    /// <summary>Adds the new list item(s) to the current ListView.</summary>
    public void AddItem<TRow>(Arg<IReadOnlyList<TRow>> data) => Method([data]);

    /// <summary>The animation property provides an option to apply the different animations on the ListView component.</summary>
    public AnimationSettings Animation => LiveObject<AnimationSettings>();

    /// <summary>Switches back from the navigated sub list item.</summary>
    public void Back() => Method();

    /// <summary>Checks all the unchecked items in the ListView.</summary>
    public void CheckAllItems() => Method();

    /// <summary>The checkBoxPosition is used to set the position of check box in a list item.</summary>
    public Property<FusionListViewPosition> CheckBoxPosition => Property<FusionListViewPosition>();

    /// <summary>Checks the specific list item by passing the unchecked fields as an argument to this method.</summary>
    public void CheckItem(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Checks the specific list item by passing the unchecked fields as an argument to this method.</summary>
    public void CheckItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Checks the specific list item by passing the unchecked fields as an argument to this method.</summary>
    public void CheckItem(TypedSource<HTEle> item) => Method([(Arg<HTEle>)item]);

    /// <summary>The cssClass property is used to add a user-preferred class name in the root element of the ListView, using which we can customize the component (both CSS and functionality customization) {% codeBlock src='listview/cssClass/index.md' %}{% endcodeBlock %}.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>The dataSource provides the data to render the ListView component which is mapped with the fields of ListView.</summary>
    public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>It is used to destroy the ListView component.</summary>
    public void Destroy() => Method();

    /// <summary>Enables rendering of raw text content in the ListView component without HTML encoding.</summary>
    public Property<bool> DisableHtmlEncode => Property<bool>();

    /// <summary>Disables the list items by passing the Id and text fields.</summary>
    public void DisableItem(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Disables the list items by passing the Id and text fields.</summary>
    public void DisableItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Disables the list items by passing the Id and text fields.</summary>
    public void DisableItem(TypedSource<HTEle> item) => Method([(Arg<HTEle>)item]);

    /// <summary>Mirrors EJ2's element.</summary>
    public HTEle Element => LiveObject<HTEle>();

    /// <summary>If enable set to true, the list items are enabled.</summary>
    public Property<bool> Enable => Property<bool>();

    /// <summary>Specifies whether to display or remove the untrusted HTML values in the ListView component.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enables the disabled list items by passing the Id and text fields.</summary>
    public void EnableItem(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Enables the disabled list items by passing the Id and text fields.</summary>
    public void EnableItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Enables the disabled list items by passing the Id and text fields.</summary>
    public void EnableItem(TypedSource<HTEle> item) => Method([(Arg<HTEle>)item]);

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>If enableVirtualization set to true, which will increase the ListView performance, while loading a large amount of data.</summary>
    public Property<bool> EnableVirtualization => Property<bool>();

    /// <summary>If enabled set to true, the list items are enabled.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>The fields is used to map keys from the dataSource which extracts the appropriate data from the dataSource with specified mapped with the column fields to render the ListView.</summary>
    public FieldSettingsModel Fields => LiveObject<FieldSettingsModel>();

    /// <summary>Finds out an item details from the current list.</summary>
    public SelectedItem FindItem(TypedSource<ElementObject> item) => ReturnedObject<SelectedItem>([(Arg<ElementObject>)item]);

    /// <summary>Finds out an item details from the current list.</summary>
    public SelectedItem FindItem<TRow>(Arg<TRow> item) => ReturnedObject<SelectedItem>([item]);

    /// <summary>Finds out an item details from the current list.</summary>
    public SelectedItem FindItem(TypedSource<HTEle> item) => ReturnedObject<SelectedItem>([(Arg<HTEle>)item]);

    /// <summary>Returns the route element of the component.</summary>
    public HTEle GetRootElement() => ReturnedObject<HTEle>();

    /// <summary>The ListView has an option to custom design the group header title with the help of groupTemplate property.</summary>
    public WriteOnly<string> GroupTemplate => WriteOnly<string>();

    /// <summary>The ListView has an option to custom design the group header title with the help of groupTemplate property.</summary>
    public Callback<GroupTemplateArgs, string> GroupTemplateCallback => Callback<GroupTemplateArgs, string>(name: "groupTemplate");

    /// <summary>The ListView has an option to custom design the ListView header title with the help of headerTemplate property.</summary>
    public WriteOnly<string> HeaderTemplate => WriteOnly<string>();

    /// <summary>The ListView has an option to custom design the ListView header title with the help of headerTemplate property.</summary>
    public Callback<HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<HeaderTemplateArgs, string>(name: "headerTemplate");

    /// <summary>The headerTitle is used to set the title of the ListView component.</summary>
    public Property<string> HeaderTitle => Property<string>();

    /// <summary>Defines the height of the ListView component which accepts both string and number values.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the height of the ListView component which accepts both string and number values.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Hides an list item from the ListView.</summary>
    public void HideItem(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Hides an list item from the ListView.</summary>
    public void HideItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Hides an list item from the ListView.</summary>
    public void HideItem(TypedSource<HTEle> item) => Method([(Arg<HTEle>)item]);

    /// <summary>The htmlAttributes allows additional attributes such as id, class, etc., and accepts n number of attributes in a key-value pair format.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>The query is used to fetch the specific data from dataSource by using where and select keywords.</summary>
    public QueryObject Query => LiveObject<QueryObject>(nullable: true);

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Refresh the height of the list item only on enabling the virtualization property.</summary>
    public void RefreshItemHeight() => Method();

    /// <summary>Removes the list item from the data source based on a passed element like fields: { text: 'Name', tooltip: 'Name', id:'id'}.</summary>
    public void RemoveItem(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Removes the list item from the data source based on a passed element like fields: { text: 'Name', tooltip: 'Name', id:'id'}.</summary>
    public void RemoveItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Removes the list item from the data source based on a passed element like fields: { text: 'Name', tooltip: 'Name', id:'id'}.</summary>
    public void RemoveItem(TypedSource<HTEle> item) => Method([(Arg<HTEle>)item]);

    /// <summary>Removes multiple items from the ListView by passing the array of elements or array of field objects.</summary>
    public void RemoveMultipleItems<TRow>(Arg<IReadOnlyList<TRow>> item) => Method([item]);

    /// <summary>Initializes the ListView component rendering.</summary>
    public void Render() => Method();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<ModuleDeclaration> RequiredModules() => ReturnedObjects<ModuleDeclaration>();

    /// <summary>Triggers when scrollbar of the ListView component reaches to the top or bottom.</summary>
    public Event<ScrolledEventArgs> Scroll => Event<ScrolledEventArgs>();

    /// <summary>Triggers when we select the list item in the component.</summary>
    public Event<SelectEventArgs> Select => Event<SelectEventArgs>();

    /// <summary>Selects the list item from the ListView by passing the elements or field object.</summary>
    public void SelectItem(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Selects the list item from the ListView by passing the elements or field object.</summary>
    public void SelectItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Selects the list item from the ListView by passing the elements or field object.</summary>
    public void SelectItem(TypedSource<HTEle> item) => Method([(Arg<HTEle>)item]);

    /// <summary>Selects multiple list items from the ListView.</summary>
    public void SelectMultipleItems<TRow>(Arg<IReadOnlyList<TRow>> item) => Method([item]);

    /// <summary>If showCheckBox set to true, which will show or hide the checkbox.</summary>
    public Property<bool> ShowCheckBox => Property<bool>();

    /// <summary>If showHeader set to true, which will show or hide the header of the ListView component.</summary>
    public Property<bool> ShowHeader => Property<bool>();

    /// <summary>If showIcon set to true, which will show or hide the icon of the list item.</summary>
    public Property<bool> ShowIcon => Property<bool>();

    /// <summary>Shows the hide list item from the ListView.</summary>
    public void ShowItem(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Shows the hide list item from the ListView.</summary>
    public void ShowItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Shows the hide list item from the ListView.</summary>
    public void ShowItem(TypedSource<HTEle> item) => Method([(Arg<HTEle>)item]);

    /// <summary>The sortOrder is used to sort the data source.</summary>
    public Property<FusionListViewSortOrder> SortOrder => Property<FusionListViewSortOrder>();

    /// <summary>Mirrors EJ2's targetElement.</summary>
    public ElementObject TargetElement => LiveObject<ElementObject>();

    /// <summary>The ListView component supports to customize the content of each list items with the help of template property.</summary>
    public WriteOnly<string> Template => WriteOnly<string>();

    /// <summary>The ListView component supports to customize the content of each list items with the help of template property.</summary>
    public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template");

    /// <summary>Uncheck all the checked items in ListView.</summary>
    public void UncheckAllItems() => Method();

    /// <summary>Uncheck the specific list item by passing the checked fields as an argument to this method.</summary>
    public void UncheckItem(TypedSource<ElementObject> item) => Method([(Arg<ElementObject>)item]);

    /// <summary>Uncheck the specific list item by passing the checked fields as an argument to this method.</summary>
    public void UncheckItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>Uncheck the specific list item by passing the checked fields as an argument to this method.</summary>
    public void UncheckItem(TypedSource<HTEle> item) => Method([(Arg<HTEle>)item]);

    /// <summary>This method allows for deselecting a list item within the ListView.</summary>
    public void UnselectItem(TypedSource<ElementObject?> item) => Method([(Arg<ElementObject?>)item]);

    /// <summary>This method allows for deselecting a list item within the ListView.</summary>
    public void UnselectItem<TRow>(Arg<TRow> item) => Method([item]);

    /// <summary>This method allows for deselecting a list item within the ListView.</summary>
    public void UnselectItem(TypedSource<HTEle?> item) => Method([(Arg<HTEle?>)item]);

    /// <summary>This method allows for deselecting a list item within the ListView.</summary>
    public void UnselectItem() => Method();

    /// <summary>Mirrors EJ2's virtualizationModule.</summary>
    public Virtualization VirtualizationModule => LiveObject<Virtualization>();

    /// <summary>Defines the width of the ListView component which accepts both string and number values.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the width of the ListView component which accepts both string and number values.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

    /// <summary>Mirrors EJ2's targetElement.</summary>
    public ReadOnly<ElementObject> TargetElementSource => ReadOnly<ElementObject>(name: "targetElement");

    /// <summary>What EJ2 passes or holds as ListView.actionBegin.</summary>
    [Mirrors("@syncfusion/ej2-lists", "ListView.actionBegin")]
    public sealed class ActionBeginEventArgs : JsObject
    {
    }

    /// <summary>The MouseEvent interface represents events that occur due to the user interacting with a pointing device (such as a mouse).</summary>
    [Mirrors("lib.dom", "MouseEvent")]
    public sealed class MouseEvent : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>The MouseEvent.altKey read-only property is a boolean value that indicates whether the alt key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The MouseEvent.button read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>();

        /// <summary>The MouseEvent.buttons read-only property indicates which buttons are pressed on the mouse (or other input device) when a mouse event is triggered.</summary>
        public ReadOnly<double> Buttons => ReadOnly<double>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The clientX read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>();

        /// <summary>The clientY read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The MouseEvent.ctrlKey read-only property is a boolean value that indicates whether the ctrl key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The UIEvent.detail read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The MouseEvent.getModifierState() method returns the current state of the specified modifier key: true if the modifier is active (i.e., the modifier key is pressed or locked), otherwise, false.</summary>
        public MethodResult<bool> GetModifierState(Arg<string> keyArg) => Method<bool>([keyArg]);

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The MouseEvent.layerX read-only property returns the horizontal coordinate of the event relative to the current layer.</summary>
        public ReadOnly<double> LayerX => ReadOnly<double>();

        /// <summary>The MouseEvent.layerY read-only property returns the vertical coordinate of the event relative to the current layer.</summary>
        public ReadOnly<double> LayerY => ReadOnly<double>();

        /// <summary>The MouseEvent.metaKey read-only property is a boolean value that indicates whether the meta key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The movementX read-only property of the MouseEvent interface provides the difference in the X coordinate of the mouse (or pointer) between the given move event and the previous move event of the same type.</summary>
        public ReadOnly<double> MovementX => ReadOnly<double>();

        /// <summary>The movementY read-only property of the MouseEvent interface provides the difference in the Y coordinate of the mouse (or pointer) between the given move event and the previous move event of the same type.</summary>
        public ReadOnly<double> MovementY => ReadOnly<double>();

        /// <summary>The offsetX read-only property of the MouseEvent interface provides the offset in the X coordinate of the mouse pointer between that event and the padding edge of the target node.</summary>
        public ReadOnly<double> OffsetX => ReadOnly<double>();

        /// <summary>The offsetY read-only property of the MouseEvent interface provides the offset in the Y coordinate of the mouse pointer between that event and the padding edge of the target node.</summary>
        public ReadOnly<double> OffsetY => ReadOnly<double>();

        /// <summary>The pageX read-only property of the MouseEvent interface returns the X (horizontal) coordinate (in pixels) at which the mouse was clicked, relative to the left edge of the entire document.</summary>
        public ReadOnly<double> PageX => ReadOnly<double>();

        /// <summary>The pageY read-only property of the MouseEvent interface returns the Y (vertical) coordinate (in pixels) at which the mouse was clicked, relative to the top edge of the entire document.</summary>
        public ReadOnly<double> PageY => ReadOnly<double>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The MouseEvent.relatedTarget read-only property is the secondary target for the mouse event, if there is one.</summary>
        public EventTarget RelatedTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The screenX read-only property of the MouseEvent interface provides the horizontal coordinate (offset) of the mouse pointer in screen coordinates.</summary>
        public ReadOnly<double> ScreenX => ReadOnly<double>();

        /// <summary>The screenY read-only property of the MouseEvent interface provides the vertical coordinate (offset) of the mouse pointer in screen coordinates.</summary>
        public ReadOnly<double> ScreenY => ReadOnly<double>();

        /// <summary>The MouseEvent.shiftKey read-only property is a boolean value that indicates whether the shift key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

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

        /// <summary>The MouseEvent.x property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>();

        /// <summary>The MouseEvent.y property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>();
    }

    /// <summary>An interface that holds options of fields.</summary>
    [Mirrors("@syncfusion/ej2-lists", "Fields")]
    public sealed class FieldsObject : JsObject
    {
        /// <summary>Specifies the id field mapped in dataSource.</summary>
        public WriteOnly<double> IdNumber => WriteOnly<double>(name: "id", optional: true);

        /// <summary>Specifies the id field mapped in dataSource.</summary>
        public WriteOnly<string> Id => WriteOnly<string>(optional: true);

        /// <summary>The text property is used to map the text value from the data source for each list item.</summary>
        public WriteOnly<double> TextNumber => WriteOnly<double>(name: "text", optional: true);

        /// <summary>The text property is used to map the text value from the data source for each list item.</summary>
        public WriteOnly<string> Text => WriteOnly<string>(optional: true);
    }

    /// <summary>An interface that holds animation settings.</summary>
    [Mirrors("@syncfusion/ej2-lists", "AnimationSettings")]
    public sealed class AnimationSettings : JsObject
    {
        /// <summary>It is used to specify the time duration of transform object.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>It is used to specify the easing effect applied while transform.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>It is used to specify the effect which is shown in sub list transform.</summary>
        public Property<FusionListViewListViewEffect> Effect => Property<FusionListViewListViewEffect>(optional: true);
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

    /// <summary>Interface for a class FieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-lists", "FieldSettingsModel")]
    public sealed class FieldSettingsModel : JsObject
    {
        /// <summary>The child property is used for nested navigation of listed items.</summary>
        public Property<string> Child => Property<string>(optional: true);

        /// <summary>Specifies the enabled state of the ListView component.</summary>
        public Property<string> Enabled => Property<string>(optional: true);

        /// <summary>The groupBy property is used to wraps the ListView elements into a group.</summary>
        public Property<string> GroupBy => Property<string>(optional: true);

        /// <summary>The htmlAttributes allows additional attributes such as id, class, etc., and accepts n number of attributes in a key-value pair format.</summary>
        public Property<string> HtmlAttributes => Property<string>(optional: true);

        /// <summary>The iconCss is used to customize the icon to the list items dynamically.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the id field mapped in dataSource.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>The isChecked property is used to check whether the list items are in checked state or not.</summary>
        public Property<string> IsChecked => Property<string>(optional: true);

        /// <summary>The isVisible property is used to check whether the list items are in visible state or not.</summary>
        public Property<string> IsVisible => Property<string>(optional: true);

        /// <summary>The sortBy property used to enable the sorting of list items to be ascending or descending order.</summary>
        public Property<string> SortBy => Property<string>(optional: true);

        /// <summary>Specifies the tableName used to fetch data from a specific table in the server.</summary>
        public Property<string> TableName => Property<string>(optional: true);

        /// <summary>The text property is used to map the text value from the data source for each list item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>The tooltip is used to display the information about the target element while hovering on list items.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
    }

    /// <summary>An interface that holds selected item.</summary>
    [Mirrors("@syncfusion/ej2-lists", "SelectedItem")]
    public sealed class SelectedItem : JsObject
    {
        /// <summary>It denotes the selected item list element.</summary>
        public HTMLElement Item => LiveObject<HTMLElement>();

        /// <summary>It denotes the selected item text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ListView.groupTemplate.</summary>
    [Mirrors("@syncfusion/ej2-lists", "ListView.groupTemplate")]
    public sealed class GroupTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets isHeader, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsHeader => Property<bool>();

        /// <summary>Gets items, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ListView.headerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-lists", "ListView.headerTemplate")]
    public sealed class HeaderTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>Query class is used to build query which is used by the DataManager to communicate with datasource.</summary>
    [Mirrors("@syncfusion/ej2-data", "Query")]
    public sealed class QueryObject : JsObject
    {
        /// <summary>Adds additional parameter which will be sent along with the request which will be generated while DataManager execute.</summary>
        public MethodResult<QueryObject> AddParams(Arg<string> key, Arg<string?> value) => Method<QueryObject>([key, value]);

        /// <summary>Aggregate the data with given type and field name.</summary>
        public MethodResult<QueryObject> Aggregate(Arg<string> type, Arg<Field> field) => Method<QueryObject>([type, field]);

        /// <summary>Creates deep copy of the Query object.</summary>
        public QueryObject Clone() => ReturnedObject<QueryObject>();

        /// <summary>Expands the related table.</summary>
        public MethodResult<QueryObject> Expand(Arg<string> tables) => Method<QueryObject>([tables]);

        /// <summary>Sets the foreign key which is used to get data from the related table.</summary>
        public MethodResult<QueryObject> ForeignKey(Arg<string> key) => Method<QueryObject>([key]);

        /// <summary>Specifies the name of table to retrieve data in query execution.</summary>
        public MethodResult<QueryObject> From(Arg<string> tableName) => Method<QueryObject>([tableName]);

        /// <summary>Groups data with the given field name.</summary>
        public MethodResult<QueryObject> Group(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Gets data based on the given page index and size.</summary>
        public MethodResult<QueryObject> Page(Arg<int> pageIndex, Arg<int> pageSize) => Method<QueryObject>([pageIndex, pageSize]);

        /// <summary>Gets data based on the given start and end index.</summary>
        public MethodResult<QueryObject> Range(Arg<double> start, Arg<double> end) => Method<QueryObject>([start, end]);

        /// <summary>It is used to get total number of records in the DataManager execution result.</summary>
        public MethodResult<QueryObject> RequiresCount() => Method<QueryObject>();

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<QueryObject>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<QueryObject>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey, Arg<Field> fieldNames) => Method<QueryObject>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<bool> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<double> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<QueryObject> Search(Arg<string> searchKey) => Method<QueryObject>([searchKey]);

        /// <summary>Selects specified columns from the data source.</summary>
        public MethodResult<QueryObject> Select(Arg<Field> fieldNames) => Method<QueryObject>([fieldNames]);

        /// <summary>Sets the primary key.</summary>
        public MethodResult<QueryObject> SetKey(Arg<Field> field) => Method<QueryObject>([field]);

        /// <summary>Skips data with given number of records count from the top of the data source.</summary>
        public MethodResult<QueryObject> Skip(Arg<double> nos) => Method<QueryObject>([nos]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<QueryObject>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName, Arg<string> comparer) => Method<QueryObject>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortBy(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Sorts data in descending order.</summary>
        public MethodResult<QueryObject> SortByDesc(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction, Arg<string> foreignKeyValue) => Method<QueryObject>([fieldName, comparer, isFromGroup, direction, foreignKeyValue]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction) => Method<QueryObject>([fieldName, comparer, isFromGroup, direction]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<QueryObject>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer) => Method<QueryObject>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<QueryObject> SortByForeignKey(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);

        /// <summary>Gets data from the top of the data source based on given number of records count.</summary>
        public MethodResult<QueryObject> Take(Arg<double> nos) => Method<QueryObject>([nos]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<QueryObject>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<QueryObject>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value) => Method<QueryObject>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName, Arg<string> @operator) => Method<QueryObject>([(Arg<Predicate>)fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName, Arg<string> @operator) => Method<QueryObject>([fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(TypedSource<Predicate> fieldName) => Method<QueryObject>([(Arg<Predicate>)fieldName]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<QueryObject> Where(Arg<Field> fieldName) => Method<QueryObject>([fieldName]);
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

    /// <summary>An interface that holds scrolled event arguments.</summary>
    [Mirrors("@syncfusion/ej2-lists", "ScrolledEventArgs")]
    public sealed class ScrolledEventArgs : JsObject
    {
        /// <summary>Specifies the distance from the scrollbar to the top and bottom ends.</summary>
        public Property<double> DistanceY => Property<double>();

        /// <summary>Specifies the default scroll event arguments.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>();

        /// <summary>Specifies the direction “Top” or “Bottom” in which the scrolling occurs.</summary>
        public Property<FusionListViewScrollDirection> ScrollDirection => Property<FusionListViewScrollDirection>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the default scroll event arguments.</summary>
        public ReadOnly<EventObject> OriginalEventSource => ReadOnly<EventObject>(name: "originalEvent");
    }

    /// <summary>An interface that holds selected event arguments.</summary>
    [Mirrors("@syncfusion/ej2-lists", "SelectEventArgs")]
    public sealed class SelectEventArgs : JsObject
    {
        /// <summary>Cancels the item selection if the value is true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>();

        /// <summary>Specifies that event argument when event raised by other event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>It is used to denote the index of the selected element.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>It is used to check whether the element is checked or not.</summary>
        public Property<bool> IsChecked => Property<bool>(optional: true);

        /// <summary>Specifies that event has triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>It denotes the selected item list element.</summary>
        public HTMLElement Item => LiveObject<HTMLElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>It denotes the selected item text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies that event argument when event raised by other event.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>What EJ2 passes or holds as ListView.template.</summary>
    [Mirrors("@syncfusion/ej2-lists", "ListView.template")]
    public sealed class TemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>What EJ2 passes or holds as Virtualization.</summary>
    [Mirrors("@syncfusion/ej2-lists", "Virtualization")]
    public sealed class Virtualization : JsObject
    {
        /// <summary>Mirrors EJ2's checkedItem.</summary>
        public void CheckedItem(Arg<bool> @checked) => Method([@checked]);

        /// <summary>Mirrors EJ2's createUIItem.</summary>
        public void CreateUIItem(TypedSource<ItemCreatedArgs> args) => Method([(Arg<ItemCreatedArgs>)args]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's disableItem.</summary>
        public void DisableItem(TypedSource<ElementObject> obj) => Method([(Arg<ElementObject>)obj]);

        /// <summary>Mirrors EJ2's disableItem.</summary>
        public void DisableItem(TypedSource<FieldsObject> obj) => Method([(Arg<FieldsObject>)obj]);

        /// <summary>Mirrors EJ2's disableItem.</summary>
        public void DisableItem(TypedSource<HTEle> obj) => Method([(Arg<HTEle>)obj]);

        /// <summary>Mirrors EJ2's enableItem.</summary>
        public void EnableItem(TypedSource<ElementObject> obj) => Method([(Arg<ElementObject>)obj]);

        /// <summary>Mirrors EJ2's enableItem.</summary>
        public void EnableItem(TypedSource<FieldsObject> obj) => Method([(Arg<FieldsObject>)obj]);

        /// <summary>Mirrors EJ2's enableItem.</summary>
        public void EnableItem(TypedSource<HTEle> obj) => Method([(Arg<HTEle>)obj]);

        /// <summary>Mirrors EJ2's getModuleName.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Mirrors EJ2's getSelectedItems.</summary>
        public UISelectedItem GetSelectedItems() => ReturnedObject<UISelectedItem>();

        /// <summary>Mirrors EJ2's hideItem.</summary>
        public void HideItem(TypedSource<ElementObject> obj) => Method([(Arg<ElementObject>)obj]);

        /// <summary>Mirrors EJ2's hideItem.</summary>
        public void HideItem(TypedSource<FieldsObject> obj) => Method([(Arg<FieldsObject>)obj]);

        /// <summary>Mirrors EJ2's hideItem.</summary>
        public void HideItem(TypedSource<HTEle> obj) => Method([(Arg<HTEle>)obj]);

        /// <summary>Mirrors EJ2's listItemHeight.</summary>
        public Property<double> ListItemHeight => Property<double>();

        /// <summary>Mirrors EJ2's reRenderUiVirtualization.</summary>
        public void ReRenderUiVirtualization() => Method();

        /// <summary>Mirrors EJ2's refreshItemHeight.</summary>
        public void RefreshItemHeight() => Method();

        /// <summary>Mirrors EJ2's removeItem.</summary>
        public void RemoveItem(TypedSource<ElementObject> obj) => Method([(Arg<ElementObject>)obj]);

        /// <summary>Mirrors EJ2's removeItem.</summary>
        public void RemoveItem(TypedSource<FieldsObject> obj) => Method([(Arg<FieldsObject>)obj]);

        /// <summary>Mirrors EJ2's removeItem.</summary>
        public void RemoveItem(TypedSource<HTEle> obj) => Method([(Arg<HTEle>)obj]);

        /// <summary>Mirrors EJ2's selectItem.</summary>
        public void SelectItem(TypedSource<ElementObject> obj) => Method([(Arg<ElementObject>)obj]);

        /// <summary>Mirrors EJ2's selectItem.</summary>
        public void SelectItem(TypedSource<FieldsObject> obj) => Method([(Arg<FieldsObject>)obj]);

        /// <summary>Mirrors EJ2's selectItem.</summary>
        public void SelectItem(TypedSource<HTEle> obj) => Method([(Arg<HTEle>)obj]);

        /// <summary>Mirrors EJ2's setCheckboxLI.</summary>
        public void SetCheckboxLI(TypedSource<ElementObject> li, TypedSource<EventObject?> e) => Method([(Arg<ElementObject>)li, (Arg<EventObject?>)e]);

        /// <summary>Mirrors EJ2's setCheckboxLI.</summary>
        public void SetCheckboxLI(TypedSource<HTEle> li, TypedSource<EventObject?> e) => Method([(Arg<HTEle>)li, (Arg<EventObject?>)e]);

        /// <summary>Mirrors EJ2's setCheckboxLI.</summary>
        public void SetCheckboxLI(TypedSource<ElementObject> li) => Method([(Arg<ElementObject>)li]);

        /// <summary>Mirrors EJ2's setCheckboxLI.</summary>
        public void SetCheckboxLI(TypedSource<HTEle> li) => Method([(Arg<HTEle>)li]);

        /// <summary>Mirrors EJ2's setSelectLI.</summary>
        public void SetSelectLI(TypedSource<ElementObject> li, TypedSource<EventObject?> e) => Method([(Arg<ElementObject>)li, (Arg<EventObject?>)e]);

        /// <summary>Mirrors EJ2's setSelectLI.</summary>
        public void SetSelectLI(TypedSource<HTEle> li, TypedSource<EventObject?> e) => Method([(Arg<HTEle>)li, (Arg<EventObject?>)e]);

        /// <summary>Mirrors EJ2's setSelectLI.</summary>
        public void SetSelectLI(TypedSource<ElementObject> li) => Method([(Arg<ElementObject>)li]);

        /// <summary>Mirrors EJ2's setSelectLI.</summary>
        public void SetSelectLI(TypedSource<HTEle> li) => Method([(Arg<HTEle>)li]);

        /// <summary>Mirrors EJ2's showItem.</summary>
        public void ShowItem(TypedSource<ElementObject> obj) => Method([(Arg<ElementObject>)obj]);

        /// <summary>Mirrors EJ2's showItem.</summary>
        public void ShowItem(TypedSource<FieldsObject> obj) => Method([(Arg<FieldsObject>)obj]);

        /// <summary>Mirrors EJ2's showItem.</summary>
        public void ShowItem(TypedSource<HTEle> obj) => Method([(Arg<HTEle>)obj]);

        /// <summary>Mirrors EJ2's uiFirstIndex.</summary>
        public Property<int> UiFirstIndex => Property<int>();

        /// <summary>Mirrors EJ2's updateDOMItemCount.</summary>
        public void UpdateDOMItemCount() => Method();
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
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

    /// <summary>Predicate class is used to generate complex filter criteria.</summary>
    [Mirrors("@syncfusion/ej2-data", "Predicate")]
    public sealed class Predicate : JsObject
    {
        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Converts predicates to plain JavaScript.</summary>
        public MethodResult<TRow?> ToJson<TRow>() => Method<TRow?>();

        /// <summary>Validate the record based on the predicates.</summary>
        public MethodResult<bool> Validate<TRow>(Arg<TRow> record) => Method<bool>([record]);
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

    /// <summary>An interface that holds item created event arguments.</summary>
    [Mirrors("@syncfusion/ej2-lists", "ItemCreatedArgs")]
    public sealed class ItemCreatedArgs : JsObject
    {
        /// <summary>Mirrors EJ2's dataSource.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's fields.</summary>
        public FieldsMapping Fields => LiveObject<FieldsMapping>();

        /// <summary>Mirrors EJ2's item.</summary>
        public HTEle Item => LiveObject<HTEle>();

        /// <summary>Mirrors EJ2's options.</summary>
        public ListBaseOptions Options => LiveObject<ListBaseOptions>();

        /// <summary>Mirrors EJ2's text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Mirrors EJ2's item.</summary>
        public ReadOnly<HTEle> ItemSource => ReadOnly<HTEle>(name: "item");
    }

    /// <summary>An interface that holds UI selected item.</summary>
    [Mirrors("@syncfusion/ej2-lists", "UISelectedItem")]
    public sealed class UISelectedItem : JsObject
    {
        /// <summary>It denotes the selected item dataSource JSON object or object collection.</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>It is used to denote the index of the selected element.</summary>
        public Property<int> Index => Property<int>(optional: true);

        /// <summary>It is used to denote the index of the selected element.</summary>
        public Property<IReadOnlyList<int>> IndexList => Property<IReadOnlyList<int>>(name: "index", optional: true);

        /// <summary>It is used to check whether the element is checked or not.</summary>
        public Property<bool> IsChecked => Property<bool>(optional: true);
    }

    /// <summary>An interface that holds the field mappings.</summary>
    [Mirrors("@syncfusion/ej2-lists", "FieldsMapping")]
    public sealed class FieldsMapping : JsObject
    {
        /// <summary>Mirrors EJ2's child.</summary>
        public Property<string> Child => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's enabled.</summary>
        public Property<string> Enabled => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's expanded.</summary>
        public Property<string> Expanded => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's groupBy.</summary>
        public Property<string> GroupBy => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's hasChildren.</summary>
        public Property<string> HasChildren => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's htmlAttributes.</summary>
        public Property<string> HtmlAttributes => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's iconCss.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's imageAttributes.</summary>
        public Property<string> ImageAttributes => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's imageUrl.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's isChecked.</summary>
        public Property<string> IsChecked => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's isVisible.</summary>
        public Property<string> IsVisible => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's selected.</summary>
        public Property<string> Selected => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's sortBy.</summary>
        public Property<string> SortBy => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's url.</summary>
        public Property<string> Url => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's urlAttributes.</summary>
        public Property<string> UrlAttributes => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>Basic ListBase Options.</summary>
    [Mirrors("@syncfusion/ej2-lists", "ListBaseOptions")]
    public sealed class ListBaseOptions : JsObject
    {
        /// <summary>Specifies the aria attributes.</summary>
        public AriaAttributesMapping AriaAttributes => LiveObject<AriaAttributesMapping>(optional: true);

        /// <summary>Enables rendering of raw text content without HTML encoding.</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>(optional: true);

        /// <summary>Defines whether to allow the cross scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Specifies to show collapsible icon.</summary>
        public Property<bool> ExpandCollapse => Property<bool>(optional: true);

        /// <summary>Specifies the customizable expand icon class.</summary>
        public Property<string> ExpandIconClass => Property<string>(optional: true);

        /// <summary>Specifies the expand/collapse icon position.</summary>
        public Property<FusionListViewPosition> ExpandIconPosition => Property<FusionListViewPosition>(optional: true);

        /// <summary>Specifies that fields that mapped in dataSource.</summary>
        public FieldsMapping Fields => LiveObject<FieldsMapping>(optional: true);

        /// <summary>Specifies the group header template.</summary>
        public WriteOnly<string> GroupTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the group header template.</summary>
        public Callback<GroupTemplateArgs, string> GroupTemplateCallback => Callback<GroupTemplateArgs, string>(name: "groupTemplate", optional: true);

        /// <summary>Specifies the groupTemplate ID.</summary>
        public Property<string> GroupTemplateID => Property<string>(optional: true);

        /// <summary>Specifies the ListView header template.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the ListView header template.</summary>
        public Callback<HeaderTemplateArgs, string> HeaderTemplateCallback => Callback<HeaderTemplateArgs, string>(name: "headerTemplate", optional: true);

        /// <summary>Force template compiler to compile as string template.</summary>
        public Property<string> IsStringTemplate => Property<string>(optional: true);

        /// <summary>Specifies when need to add additional LI item class.</summary>
        public Property<string> ItemClass => Property<string>(optional: true);

        /// <summary>If set true to this property then the entire list will be navigate-able instead of text element.</summary>
        public Property<bool> ItemNavigable => Property<bool>(optional: true);

        /// <summary>Specifies when need to add additional UL list class.</summary>
        public Property<string> ListClass => Property<string>(optional: true);

        /// <summary>Specifies the customized class name based on their module name.</summary>
        public Property<string> ModuleName => Property<string>(optional: true);

        /// <summary>Enables when need process depth child processing.</summary>
        public Property<bool> ProcessSubChild => Property<bool>(optional: true);

        /// <summary>Specifies to show checkBox.</summary>
        public Property<bool> ShowCheckBox => Property<bool>(optional: true);

        /// <summary>Specifies to show icon.</summary>
        public Property<bool> ShowIcon => Property<bool>(optional: true);

        /// <summary>Specifies the sort order.</summary>
        public Property<FusionListViewSortOrder> SortOrder => Property<FusionListViewSortOrder>(optional: true);

        /// <summary>Specifies the item template.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the item template.</summary>
        public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template", optional: true);

        /// <summary>Specifies the template ID.</summary>
        public Property<string> TemplateID => Property<string>(optional: true);
    }

    /// <summary>An interface that holds item aria attributes mapping.</summary>
    [Mirrors("@syncfusion/ej2-lists", "AriaAttributesMapping")]
    public sealed class AriaAttributesMapping : JsObject
    {
        /// <summary>Mirrors EJ2's groupItemRole.</summary>
        public Property<string> GroupItemRole => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's itemRole.</summary>
        public Property<string> ItemRole => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's itemText.</summary>
        public Property<string> ItemText => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's level.</summary>
        public Property<double> Level => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's listRole.</summary>
        public Property<string> ListRole => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's wrapperRole.</summary>
        public Property<string> WrapperRole => Property<string>(optional: true);
    }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionListViewDateFormatOptions
{
    /// <summary>Specifies the calendar mode other than gregorian.</summary>
    [JsonPropertyName("calendar")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Calendar { get; init; }

    /// <summary>Specifies custom date formatting to be used.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Enable server side date formating.</summary>
    [JsonPropertyName("isServerRendered")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsServerRendered { get; init; }

    /// <summary>Specifies the skeleton for date formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies the type of date formatting either date, dateTime or time.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionListViewNumberFormatOptions
{
    /// <summary>Species which currency symbol to consider.</summary>
    [JsonPropertyName("altSymbol")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AltSymbol { get; init; }

    /// <summary>Specifies the currency code to be used for formatting.</summary>
    [JsonPropertyName("currency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Currency { get; init; }

    /// <summary>Specifies custom number format for formatting.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Specifies whether to ignore currency symbol in formatted value,.</summary>
    [JsonPropertyName("ignoreCurrency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreCurrency { get; init; }

    /// <summary>Specifies maximum fraction digits in formatted value.</summary>
    [JsonPropertyName("maximumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumFractionDigits { get; init; }

    /// <summary>Specifies maximum significant digits in formatted value.</summary>
    [JsonPropertyName("maximumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumSignificantDigits { get; init; }

    /// <summary>Specifies minimum fraction digits in formatted value.</summary>
    [JsonPropertyName("minimumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumFractionDigits { get; init; }

    /// <summary>Specifies minimum integer digits in formatted value.</summary>
    [JsonPropertyName("minimumIntegerDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumIntegerDigits { get; init; }

    /// <summary>Specifies minimum significant digits in formatted value.</summary>
    [JsonPropertyName("minimumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumSignificantDigits { get; init; }

    /// <summary>Specifies the skeleton for perform formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies whether to use grouping or not in formatted value,.</summary>
    [JsonPropertyName("useGrouping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UseGrouping { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionListViewListViewEffect>))]
public enum FusionListViewListViewEffect
{
    /// <summary>EJ2's Fade.</summary>
    [JsonStringEnumMemberName("Fade")]
    Fade,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's Zoom.</summary>
    [JsonStringEnumMemberName("Zoom")]
    Zoom,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionListViewPosition>))]
public enum FusionListViewPosition
{
    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionListViewScrollDirection>))]
public enum FusionListViewScrollDirection
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionListViewSortOrder>))]
public enum FusionListViewSortOrder
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}
