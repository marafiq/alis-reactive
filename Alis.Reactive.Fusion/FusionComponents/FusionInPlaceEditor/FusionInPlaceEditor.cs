using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// An in-place editor: EJ2's InPlaceEditor, a value shown as text that a person clicks to edit and saves.
/// </summary>
[Mirrors("@syncfusion/ej2-inplace-editor", "InPlaceEditor")]
public sealed class FusionInPlaceEditor<TValue> : FusionComponent, IInputComponent
{
    /// <summary>The event will be fired before the data submitted to the server.</summary>
    public Event<ActionBeginEventArgs> ActionBegin => Event<ActionBeginEventArgs>();

    /// <summary>The event will be fired when data submission failed.</summary>
    public Event<ActionEventArgs> ActionFailure => Event<ActionEventArgs>();

    /// <summary>Specifies the action to be perform when user clicks outside the container, that is focus out of editable content.</summary>
    public Property<FusionInPlaceEditorActionBlur> ActionOnBlur => Property<FusionInPlaceEditorActionBlur>();

    /// <summary>The event will be fired when data submitted successfully to the server.</summary>
    public Event<ActionEventArgs> ActionSuccess => Event<ActionEventArgs>();

    /// <summary>Specifies the adaptor type that are used DataManager to communicate with DataSource.</summary>
    public Property<FusionInPlaceEditorAdaptorType> Adaptor => Property<FusionInPlaceEditorAdaptorType>();

    /// <summary>Event triggers before sanitize the value.</summary>
    public Event<FusionInPlaceEditor.BeforeSanitizeHtmlArgs> BeforeSanitizeHtml => Event<FusionInPlaceEditor.BeforeSanitizeHtmlArgs>();

    /// <summary>The event will be fired before changing the mode from default to edit mode.</summary>
    public Event<FusionInPlaceEditor.BeginEditEventArgs> BeginEdit => Event<FusionInPlaceEditor.BeginEditEventArgs>();

    /// <summary>Used to customize the "Cancel" button UI appearance by defining Button model configuration.</summary>
    public FusionInPlaceEditor.ButtonModel CancelButton => LiveObject<FusionInPlaceEditor.ButtonModel>();

    /// <summary>Event triggers when click the cancel button.</summary>
    public Event<FusionInPlaceEditor.MouseEvent> CancelClick => Event<FusionInPlaceEditor.MouseEvent>();

    /// <summary>The event will be fired when the integrated component value has changed that render based on the type property in the In-place editor.</summary>
    public Event<ChangeEventArgs> Change => Event<ChangeEventArgs>();

    /// <summary>Defines single/multiple classes (separated by space) to be used for customization of In-place editor.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Removes the control from the DOM and also removes all its related events.</summary>
    public void Destroy() => Method();

    /// <summary>The event will be fired when the component gets destroyed.</summary>
    public Event<FusionInPlaceEditor.EventObject> Destroyed => Event<FusionInPlaceEditor.EventObject>();

    /// <summary>Specifies whether to enable editing mode or not.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Specifies the event action of input to enter edit mode instead of using edit icon.</summary>
    public Property<FusionInPlaceEditorEditableType> EditableOn => Property<FusionInPlaceEditorEditableType>();

    /// <summary>Mirrors EJ2's element.</summary>
    public FusionInPlaceEditor.HTMLElement Element => LiveObject<FusionInPlaceEditor.HTMLElement>();

    /// <summary>Sets the text to be shown when an element has 'Empty' value.</summary>
    public Property<string> EmptyText => Property<string>();

    /// <summary>Specifies to show/hide the editing mode.</summary>
    public Property<bool> EnableEditMode => Property<bool>();

    /// <summary>It enables or disables the parsing of HTML string content into HTML DOM elements for In-place Editor.</summary>
    public Property<bool> EnableHtmlParse => Property<bool>();

    /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>The event will be fired when the edit action is finished and begin to submit/cancel the current value.</summary>
    public Event<FusionInPlaceEditor.EndEditEventArgs> EndEdit => Event<FusionInPlaceEditor.EndEditEventArgs>();

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<DateTime> val) => Method([val]);

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<FusionInPlaceEditorDateRange> val) => Method([val]);

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<string> val) => Method([val]);

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<IReadOnlyList<string>> val) => Method([val]);

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<bool> val) => Method([val]);

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<IReadOnlyList<DateTime>> val) => Method([val]);

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<IReadOnlyList<bool>> val) => Method([val]);

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<double> val) => Method([val]);

    /// <summary>Mirrors EJ2's extendModelValue.</summary>
    public void ExtendModelValue(Arg<IReadOnlyList<double>> val) => Method([val]);

    /// <summary>Returns the route element of the component.</summary>
    public FusionInPlaceEditor.HTMLElement GetRootElement() => ReturnedObject<FusionInPlaceEditor.HTMLElement>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies the mode to be render while editing.</summary>
    public Property<FusionInPlaceEditorRenderMode> Mode => Property<FusionInPlaceEditorRenderMode>();

    /// <summary>Specifies the name of the field which is used to map data to the server.</summary>
    public Property<string> Name => Property<string>();

    /// <summary>Specifies the object to customize popup display settings like positions, animation etc.</summary>
    public FusionInPlaceEditor.PopupSettingsModel PopupSettings => LiveObject<FusionInPlaceEditor.PopupSettingsModel>();

    /// <summary>Defines the unique primary key of editable field which can be used for saving data in data-base.</summary>
    public WriteOnly<double> PrimaryKeyNumber => WriteOnly<double>(name: "primaryKey");

    /// <summary>Defines the unique primary key of editable field which can be used for saving data in data-base.</summary>
    public WriteOnly<string> PrimaryKey => WriteOnly<string>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Submit the edited input value to the server.</summary>
    public void Save() => Method();

    /// <summary>Used to customize the "Save" button UI appearance by defining Button model configuration.</summary>
    public FusionInPlaceEditor.ButtonModel SaveButton => LiveObject<FusionInPlaceEditor.ButtonModel>();

    /// <summary>Mirrors EJ2's setValue.</summary>
    public void SetValue() => Method();

    /// <summary>Used to show/hide the ok/cancel buttons of In-place editor.</summary>
    public Property<bool> ShowButtons => Property<bool>();

    /// <summary>Event triggers when click the submit button.</summary>
    public Event<FusionInPlaceEditor.MouseEvent> SubmitClick => Event<FusionInPlaceEditor.MouseEvent>();

    /// <summary>Sets to trigger the submit action with enter key pressing of input.</summary>
    public Property<bool> SubmitOnEnter => Property<bool>();

    /// <summary>Specifies the HTML element ID as a string that can be added as a editable field.</summary>
    public WriteOnly<string> Template => WriteOnly<string>();

    /// <summary>Specifies the HTML element ID as a string that can be added as a editable field.</summary>
    public Callback<FusionInPlaceEditor.TemplateArgs, string> TemplateCallback => Callback<FusionInPlaceEditor.TemplateArgs, string>(name: "template");

    /// <summary>Specifies the option to be set on initial rendering.</summary>
    public Property<FusionInPlaceEditorTextOption> TextOption => Property<FusionInPlaceEditorTextOption>();

    /// <summary>Specifies the type of components that integrated with In-place editor to make it as editable.</summary>
    public Property<FusionInPlaceEditorInputType> Type => Property<FusionInPlaceEditorInputType>();

    /// <summary>Gets the url for server submit action.</summary>
    public Property<string> Url => Property<string>();

    /// <summary>Validate current editor value.</summary>
    public void Validate() => Method();

    /// <summary>The event will be fired while validating current value.</summary>
    public Event<ValidateEventArgs> Validating => Event<ValidateEventArgs>();

    /// <summary>Specifies the display value for input when original input value is empty.</summary>
    public Property<TValue?> Value => Property<TValue?>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: EndEdit);

    /// <summary>Provides information about a ActionBegin event.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "ActionBeginEventArgs")]
    public sealed class ActionBeginEventArgs : JsObject
    {
        /// <summary>Prevent the submit action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsData Data => LiveObject<ActionBeginEventArgsData>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about a Action event.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "ActionEventArgs")]
    public sealed class ActionEventArgs : JsObject
    {
        /// <summary>Prevents the current value render in the editor.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public FusionInPlaceEditor.ActionEventArgsData Data => LiveObject<FusionInPlaceEditor.ActionEventArgsData>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TValue> Value => Property<TValue>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about the Change event.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "ChangeEventArgs")]
    public sealed class ChangeEventArgs : JsObject
    {
        /// <summary>Returns the selected item as JSON Object from the AutoComplete/ComboBox/DropDownList data source.</summary>
        public Property<TRow> ItemData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Returns the previous selected item as JSON Object from the AutoComplete/ComboBox/DropDownList data source.</summary>
        public Property<TRow> PreviousItemData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Gets previousValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TValue> PreviousValue => Property<TValue>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about a Validate event.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "ValidateEventArgs")]
    public sealed class ValidateEventArgs : JsObject
    {
        /// <summary>Prevent the submit action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public ValidateEventArgsData Data => LiveObject<ValidateEventArgsData>();

        /// <summary>Defines form validation error message.</summary>
        public Property<string> ErrorMessage => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as InPlaceEditor.ActionBeginEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "InPlaceEditor.ActionBeginEventArgs.data")]
    public sealed class ActionBeginEventArgsData : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets primaryKey, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PrimaryKey => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TValue> Value => Property<TValue>();
    }

    /// <summary>What EJ2 passes or holds as InPlaceEditor.ValidateEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "InPlaceEditor.ValidateEventArgs.data")]
    public sealed class ValidateEventArgsData : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets primaryKey, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PrimaryKey => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<TValue> Value => Property<TValue>();
    }
}

/// <summary>
/// The EJ2 objects <see cref="FusionInPlaceEditor{TValue}"/> reads and passes that do not depend on its value type.
/// </summary>
public static class FusionInPlaceEditor
{

    /// <summary>Provides information about a BeforeSanitizeHtml event.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "BeforeSanitizeHtmlArgs")]
    public sealed class BeforeSanitizeHtmlArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the selectors object which carrying both tags and attributes selectors to block list of cross-site scripting attack.</summary>
        public SanitizeSelectors Selectors => LiveObject<SanitizeSelectors>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about a BeginEdit event.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "BeginEditEventArgs")]
    public sealed class BeginEditEventArgs : JsObject
    {
        /// <summary>Specifies whether to cancel the open action of the editor.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies whether to cancel the focus action, before open a editor.</summary>
        public Property<bool> CancelFocus => Property<bool>(optional: true);

        /// <summary>Defines the current editor mode.</summary>
        public Property<FusionInPlaceEditorRenderMode> Mode => Property<FusionInPlaceEditorRenderMode>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class Button.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ButtonModel")]
    public sealed class ButtonModel : JsObject
    {
        /// <summary>Defines the text content of the Button element.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Triggers once the component rendering is completed.</summary>
        public Event<EventObject> Created => Event<EventObject>();

        /// <summary>Defines class/multiple classes separated by a space in the Button element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the Button is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Button component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the Button that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Positions the icon before/after the text content in the Button.</summary>
        public Property<FusionInPlaceEditorIconPosition> IconPosition => Property<FusionInPlaceEditorIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);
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

    /// <summary>Provides information about the EndEdit event.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "EndEditEventArgs")]
    public sealed class EndEditEventArgs : JsObject
    {
        /// <summary>Defines the type of action ends the edit.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Specifies whether to cancel the end edit action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current editor mode.</summary>
        public Property<FusionInPlaceEditorRenderMode> Mode => Property<FusionInPlaceEditorRenderMode>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class PopupSettings.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "PopupSettingsModel")]
    public sealed class PopupSettingsModel : JsObject
    {
        /// <summary>Specifies model for editor popup customization like position, animation,etc.</summary>
        public TooltipModel Model => LiveObject<TooltipModel>(optional: true, nullable: true);

        /// <summary>Specifies title for the editor popup.</summary>
        public Property<string> Title => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as InPlaceEditor.template.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "InPlaceEditor.template")]
    public sealed class TemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as InPlaceEditor.ActionEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "InPlaceEditor.ActionEventArgs.data")]
    public sealed class ActionEventArgsData : JsObject
    {
        /// <summary>Gets error, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionEventArgsDataError Error => LiveObject<ActionEventArgsDataError>(optional: true);

        /// <summary>Gets query, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionEventArgsDataQuery Query => LiveObject<ActionEventArgsDataQuery>(optional: true);
    }

    /// <summary>Provides information about a SanitizeSelectors.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "SanitizeSelectors")]
    public sealed class SanitizeSelectors : JsObject
    {
        /// <summary>Returns the attributes.</summary>
        public LiveObjects<SanitizeRemoveAttrs> Attributes => LiveObjects<SanitizeRemoveAttrs>(optional: true);

        /// <summary>Returns the tags.</summary>
        public Property<IReadOnlyList<string>> Tags => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>Interface for a class Tooltip.</summary>
    [Mirrors("@syncfusion/ej2-popups", "TooltipModel")]
    public sealed class TooltipModel : JsObject
    {
        /// <summary>We can trigger afterClose event when the Tooltip Component gets closed.</summary>
        public Event<TooltipEventArgs> AfterClose => Event<TooltipEventArgs>();

        /// <summary>We can trigger afterOpen event after the Tooltip Component gets opened.</summary>
        public Event<TooltipEventArgs> AfterOpen => Event<TooltipEventArgs>();

        /// <summary>We can set the same or different animation option to Tooltip while it is in open or close state.</summary>
        public AnimationModel Animation => LiveObject<AnimationModel>(optional: true);

        /// <summary>We can trigger beforeClose event before the Tooltip hides from the screen.</summary>
        public Event<TooltipEventArgs> BeforeClose => Event<TooltipEventArgs>();

        /// <summary>We can trigger beforeCollision event for every collision fit calculation.</summary>
        public Event<TooltipEventArgs> BeforeCollision => Event<TooltipEventArgs>();

        /// <summary>We can trigger beforeOpen event before the Tooltip is displayed over the target element.</summary>
        public Event<TooltipEventArgs> BeforeOpen => Event<TooltipEventArgs>();

        /// <summary>We can trigger beforeRender event before the Tooltip and its contents are added to the DOM.</summary>
        public Event<TooltipEventArgs> BeforeRender => Event<TooltipEventArgs>();

        /// <summary>It is used to close the Tooltip after a specified delay in milliseconds.</summary>
        public Property<double> CloseDelay => Property<double>(optional: true);

        /// <summary>It is used to set the container element in which the Tooltip’s pop-up will be appended.</summary>
        public Property<string> Container => Property<string>(optional: true);

        /// <summary>It is used to set the container element in which the Tooltip’s pop-up will be appended.</summary>
        public HTMLElement ContainerElement => LiveObject<HTMLElement>(name: "container", optional: true);

        /// <summary>It is used to display the content of Tooltip which can be both string and HTML Elements.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>It is used to customize the Tooltip which accepts custom CSS class names that defines specific user-defined styles and themes to be applied on the Tooltip element.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>We can trigger destroyed event when the Tooltip component is destroyed.</summary>
        public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

        /// <summary>It enables or disables the parsing of HTML string content into HTML DOM elements for Tooltip.</summary>
        public Property<bool> EnableHtmlParse => Property<bool>(optional: true);

        /// <summary>Specifies whether to display or remove the untrusted HTML values in the Tooltip component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>It is used to set the height of Tooltip component which accepts both string and number values.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>It is used to set the height of Tooltip component which accepts both string and number values.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Allows additional HTML attributes such as tabindex, title, name, etc.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>It is used to display the Tooltip in an open state until closed by manually.</summary>
        public Property<bool> IsSticky => Property<bool>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>It allows the Tooltip to follow the mouse pointer movement over the specified target element.</summary>
        public Property<bool> MouseTrail => Property<bool>(optional: true);

        /// <summary>It sets the space between the target and Tooltip element in X axis.</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>It sets the space between the target and Tooltip element in Y axis.</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>It is used to open the Tooltip after the specified delay in milliseconds.</summary>
        public Property<double> OpenDelay => Property<double>(optional: true);

        /// <summary>It is used to determine the device mode to display the Tooltip content.</summary>
        public Property<string> OpensOn => Property<string>(optional: true);

        /// <summary>It is used to set the position of Tooltip element, with respect to Target element.</summary>
        public Property<FusionInPlaceEditorPosition> Position => Property<FusionInPlaceEditorPosition>(optional: true);

        /// <summary>It is used to show or hide the tip pointer of Tooltip.</summary>
        public Property<bool> ShowTipPointer => Property<bool>(optional: true);

        /// <summary>It is used to denote the target selector where the Tooltip need to be displayed.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>It is used to set the position of tip pointer on tooltip.</summary>
        public Property<FusionInPlaceEditorTipPointerPosition> TipPointerPosition => Property<FusionInPlaceEditorTipPointerPosition>(optional: true);

        /// <summary>It is used to set the width of Tooltip component which accepts both string and number values.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>It is used to set the width of Tooltip component which accepts both string and number values.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>It is used to set the collision target element as page viewport (window) or Tooltip element, when using the target.</summary>
        public Property<bool> WindowCollision => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as InPlaceEditor.ActionEventArgs.data.error.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "InPlaceEditor.ActionEventArgs.data.error")]
    public sealed class ActionEventArgsDataError : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as InPlaceEditor.ActionEventArgs.data.query.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "InPlaceEditor.ActionEventArgs.data.query")]
    public sealed class ActionEventArgsDataQuery : JsObject
    {
    }

    /// <summary>Provides information about a SanitizeRemoveAttributes.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "SanitizeRemoveAttrs")]
    public sealed class SanitizeRemoveAttrs : JsObject
    {
        /// <summary>Defines the attribute name to sanitize.</summary>
        public Property<string> Attribute => Property<string>(optional: true);

        /// <summary>Defines the selector that sanitize the specified attributes within the selector.</summary>
        public Property<string> Selector => Property<string>(optional: true);
    }

    /// <summary>Interface for Tooltip event arguments.</summary>
    [Mirrors("@syncfusion/ej2-popups", "TooltipEventArgs")]
    public sealed class TooltipEventArgs : JsObject
    {
        /// <summary>It illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>It is used to denote the Collided Tooltip position.</summary>
        public Property<string> CollidedPosition => Property<string>(optional: true);

        /// <summary>It is used to denote the Tooltip element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>It is used to specify the current event object.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>It is used to denote the current target element where the Tooltip is to be displayed.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>It is used to denote the type of the triggered event.</summary>
        public Property<string> Type => Property<string>();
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

    /// <summary>What EJ2 passes or holds as InPlaceEditor.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-inplace-editor", "InPlaceEditor.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
        public Property<FusionInPlaceEditorEffect> Effect => Property<FusionInPlaceEditorEffect>(optional: true);
    }
}

/// <summary>A value EJ2 takes or answers as DateRange, built in C#.</summary>
[Mirrors("@syncfusion/ej2-calendars", "DateRange")]
public sealed class FusionInPlaceEditorDateRange
{
    /// <summary>Defines the end date.</summary>
    [JsonPropertyName("end")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? End { get; init; }

    /// <summary>Defines the start date.</summary>
    [JsonPropertyName("start")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? Start { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorActionBlur>))]
public enum FusionInPlaceEditorActionBlur
{
    /// <summary>EJ2's Cancel.</summary>
    [JsonStringEnumMemberName("Cancel")]
    Cancel,

    /// <summary>EJ2's Ignore.</summary>
    [JsonStringEnumMemberName("Ignore")]
    Ignore,

    /// <summary>EJ2's Submit.</summary>
    [JsonStringEnumMemberName("Submit")]
    Submit,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorAdaptorType>))]
public enum FusionInPlaceEditorAdaptorType
{
    /// <summary>EJ2's ODataV4Adaptor.</summary>
    [JsonStringEnumMemberName("ODataV4Adaptor")]
    ODataV4Adaptor,

    /// <summary>EJ2's UrlAdaptor.</summary>
    [JsonStringEnumMemberName("UrlAdaptor")]
    UrlAdaptor,

    /// <summary>EJ2's WebApiAdaptor.</summary>
    [JsonStringEnumMemberName("WebApiAdaptor")]
    WebApiAdaptor,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorEditableType>))]
public enum FusionInPlaceEditorEditableType
{
    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's DblClick.</summary>
    [JsonStringEnumMemberName("DblClick")]
    DblClick,

    /// <summary>EJ2's EditIconClick.</summary>
    [JsonStringEnumMemberName("EditIconClick")]
    EditIconClick,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorEffect>))]
public enum FusionInPlaceEditorEffect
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

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorIconPosition>))]
public enum FusionInPlaceEditorIconPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorInputType>))]
public enum FusionInPlaceEditorInputType
{
    /// <summary>EJ2's AutoComplete.</summary>
    [JsonStringEnumMemberName("AutoComplete")]
    AutoComplete,

    /// <summary>EJ2's Color.</summary>
    [JsonStringEnumMemberName("Color")]
    Color,

    /// <summary>EJ2's ComboBox.</summary>
    [JsonStringEnumMemberName("ComboBox")]
    ComboBox,

    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's DateRange.</summary>
    [JsonStringEnumMemberName("DateRange")]
    DateRange,

    /// <summary>EJ2's DateTime.</summary>
    [JsonStringEnumMemberName("DateTime")]
    DateTime,

    /// <summary>EJ2's DropDownList.</summary>
    [JsonStringEnumMemberName("DropDownList")]
    DropDownList,

    /// <summary>EJ2's Mask.</summary>
    [JsonStringEnumMemberName("Mask")]
    Mask,

    /// <summary>EJ2's MultiSelect.</summary>
    [JsonStringEnumMemberName("MultiSelect")]
    MultiSelect,

    /// <summary>EJ2's Numeric.</summary>
    [JsonStringEnumMemberName("Numeric")]
    Numeric,

    /// <summary>EJ2's RTE.</summary>
    [JsonStringEnumMemberName("RTE")]
    RTE,

    /// <summary>EJ2's Slider.</summary>
    [JsonStringEnumMemberName("Slider")]
    Slider,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,

    /// <summary>EJ2's Time.</summary>
    [JsonStringEnumMemberName("Time")]
    Time,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorPosition>))]
public enum FusionInPlaceEditorPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorRenderMode>))]
public enum FusionInPlaceEditorRenderMode
{
    /// <summary>EJ2's Inline.</summary>
    [JsonStringEnumMemberName("Inline")]
    Inline,

    /// <summary>EJ2's Popup.</summary>
    [JsonStringEnumMemberName("Popup")]
    Popup,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorTextOption>))]
public enum FusionInPlaceEditorTextOption
{
    /// <summary>EJ2's Always.</summary>
    [JsonStringEnumMemberName("Always")]
    Always,

    /// <summary>EJ2's Never.</summary>
    [JsonStringEnumMemberName("Never")]
    Never,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInPlaceEditorTipPointerPosition>))]
public enum FusionInPlaceEditorTipPointerPosition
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
