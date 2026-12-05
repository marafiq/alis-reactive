using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A smart text area: EJ2's SmartTextArea, a text area that suggests how to go on with the text a person types, as the app's endpoint writes the suggestion.
/// </summary>
[Mirrors("@syncfusion/ej2-inputs", "SmartTextArea")]
public sealed class FusionSmartTextArea : FusionComponent, IInputComponent
{
    /// <summary>Specifies a collection of phrases commonly used by the user, which can be leveraged for auto-completion and suggestions.</summary>
    public Property<IReadOnlyList<string>> UserPhrases => Property<IReadOnlyList<string>>(name: "UserPhrases");

    /// <summary>Adding the multiple attributes as key-value pair to the TextArea element.</summary>
    public void AddAttributes(Arg<IReadOnlyDictionary<string, string>> attributes) => Method([attributes]);

    /// <summary>Specifies the adornment direction of textarea.</summary>
    public Property<FusionSmartTextAreaAdornmentsDirection> AdornmentFlow => Property<FusionSmartTextAreaAdornmentsDirection>();

    /// <summary>Specifies the adornment orientation of textarea.</summary>
    public Property<FusionSmartTextAreaAdornmentsDirection> AdornmentOrientation => Property<FusionSmartTextAreaAdornmentsDirection>();

    /// <summary>Triggered after suggestions are shown as the user types in the SmartTextArea component.</summary>
    public Event<AfterSuggestionInsertArgs> AfterSuggestionInsert => Event<AfterSuggestionInsertArgs>();

    /// <summary>Specifies the HTML template to append inside the TextArea wrapper.</summary>
    public WriteOnly<string> AppendTemplate => WriteOnly<string>();

    /// <summary>Specifies the HTML template to append inside the TextArea wrapper.</summary>
    public Callback<AppendTemplateArgs, string> AppendTemplateCallback => Callback<AppendTemplateArgs, string>(name: "appendTemplate");

    /// <summary>Triggered before suggestions are shown as the user types in the SmartTextArea component.</summary>
    public Event<BeforeSuggestionInsertArgs> BeforeSuggestionInsert => Event<BeforeSuggestionInsertArgs>();

    /// <summary>Triggers when the TextArea has focus-out.</summary>
    public Event<FocusOutEventArgs> Blur => Event<FocusOutEventArgs>();

    /// <summary>Triggers when the content of TextArea has changed and gets focus-out.</summary>
    public Event<ChangedEventArgs> Change => Event<ChangedEventArgs>();

    /// <summary>specifies the visible width of the textarea, measured in average character widths.</summary>
    public Property<double> Cols => Property<double>();

    /// <summary>Specifies the CSS class value that is appended to wrapper of Textbox.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the TextArea component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLTextAreaElement Element => LiveObject<HTMLTextAreaElement>();

    /// <summary>Enable or disable persisting TextArea state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies a Boolean value that indicates whether the TextArea allow user to interact with it.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>Specifies the floating label behavior of the TextArea that the placeholder text floats above the TextArea based on the below values.</summary>
    public Property<FusionSmartTextAreaFloatLabelType> FloatLabelType => Property<FusionSmartTextAreaFloatLabelType>();

    /// <summary>Triggers when the TextArea gets focus.</summary>
    public Event<FocusInEventArgs> Focus => Event<FocusInEventArgs>();

    /// <summary>Sets the focus to widget for interaction.</summary>
    public void FocusIn() => Method();

    /// <summary>Remove the focus from widget, if the widget is in focus state.</summary>
    public void FocusOut() => Method();

    /// <summary>Mirrors EJ2's getModuleName.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Gets the properties to be maintained in the persisted state.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Triggers each time when the value of TextArea has changed.</summary>
    public Event<InputEventArgs> InputValue => Event<InputEventArgs>(name: "input");

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies the maximum number of characters allowed in TextArea.</summary>
    public Property<double> MaxLength => Property<double>();

    /// <summary>Specifies the text that is shown as a hint/placeholder until the user focus or enter a value in TextArea.</summary>
    public Property<string?> Placeholder => Property<string?>();

    /// <summary>Specifies the HTML template to prepend inside the TextArea wrapper.</summary>
    public WriteOnly<string> PrependTemplate => WriteOnly<string>();

    /// <summary>Specifies the HTML template to prepend inside the TextArea wrapper.</summary>
    public Callback<PrependTemplateArgs, string> PrependTemplateCallback => Callback<PrependTemplateArgs, string>(name: "prependTemplate");

    /// <summary>Specifies the boolean value whether the TextArea allows user to change the text.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Removing the multiple attributes as key-value pair to the TextArea element.</summary>
    public void RemoveAttributes(Arg<IReadOnlyList<string>> attributes) => Method([attributes]);

    /// <summary>Specifies the resize mode of textarea.</summary>
    public Property<FusionSmartTextAreaResize> ResizeMode => Property<FusionSmartTextAreaResize>();

    /// <summary>specifies the visible height of the textarea, measured in lines.</summary>
    public Property<double> Rows => Property<double>();

    /// <summary>Specifies a Boolean value that indicates whether the clear button is displayed in TextArea.</summary>
    public Property<bool> ShowClearButton => Property<bool>();

    /// <summary>Specifies whether suggestions should appear in a popup or inline within the text area.</summary>
    public Property<FusionSmartTextAreaSuggestionMode> ShowSuggestionOnPopup => Property<FusionSmartTextAreaSuggestionMode>();

    /// <summary>Represents the user's role or designation, which can be used to provide role-specific suggestions or content within the smart textarea.</summary>
    public Property<string> UserRole => Property<string>();

    /// <summary>Sets the content of the TextArea.</summary>
    public Property<string?> Value => Property<string?>();

    /// <summary>Specifies the width of the TextArea component.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the TextArea component.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);

    /// <summary>Event arguments passed after a suggestion has been successfully inserted.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "AfterSuggestionInsertArgs")]
    public sealed class AfterSuggestionInsertArgs : JsObject
    {
        /// <summary>Specifies the text that is displayed as a suggestion while typing in the SmartTextArea.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as SmartTextArea.appendTemplate.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SmartTextArea.appendTemplate")]
    public sealed class AppendTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
    }

    /// <summary>Event arguments passed before a suggestion is inserted into the textarea.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "BeforeSuggestionInsertArgs")]
    public sealed class BeforeSuggestionInsertArgs : JsObject
    {
        /// <summary>Set to true to cancel the suggestion insertion.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the text that will be displayed as a suggestion while typing in the SmartTextArea.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as FocusOutEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "FocusOutEventArgs")]
    public sealed class FocusOutEventArgs : JsObject
    {
        /// <summary>Returns the TextBox container element.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>(optional: true);

        /// <summary>Returns the event parameters from TextBox.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns the entered value of the TextBox.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ChangedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ChangedEventArgs")]
    public sealed class ChangedEventArgs : JsObject
    {
        /// <summary>Returns the TextBox container element.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>(optional: true);

        /// <summary>Returns the event parameters from TextBox.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Returns the original event.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>DEPRECATED-Returns the original event.</summary>
        public Property<bool> IsInteraction => Property<bool>(optional: true);

        /// <summary>Returns the previously entered value of the TextBox.</summary>
        public ReadOnly<string?> PreviousValue => ReadOnly<string?>(optional: true);

        /// <summary>Returns the entered value of the TextBox.</summary>
        public ReadOnly<string?> Value => ReadOnly<string?>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as SmartTextArea.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SmartTextArea.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The HTMLTextAreaElement interface provides properties and methods for manipulating the layout and presentation of elements.</summary>
    [Mirrors("lib.dom", "HTMLTextAreaElement")]
    public sealed class HTMLTextAreaElement : JsObject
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

    /// <summary>What EJ2 passes or holds as FocusInEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "FocusInEventArgs")]
    public sealed class FocusInEventArgs : JsObject
    {
        /// <summary>Returns the TextBox container element.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>(optional: true);

        /// <summary>Returns the event parameters from TextBox.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns the entered value of the TextBox.</summary>
        public ReadOnly<string?> Value => ReadOnly<string?>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>What EJ2 passes or holds as InputEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "InputEventArgs")]
    public sealed class InputEventArgs : JsObject
    {
        /// <summary>Returns the TextBox container element.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>(optional: true);

        /// <summary>Returns the event parameters from TextBox.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns the previously updated value of the TextBox.</summary>
        public ReadOnly<string?> PreviousValue => ReadOnly<string?>(optional: true);

        /// <summary>Returns the entered value of the TextBox.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as SmartTextArea.prependTemplate.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SmartTextArea.prependTemplate")]
    public sealed class PrependTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmartTextAreaAdornmentsDirection>))]
public enum FusionSmartTextAreaAdornmentsDirection
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmartTextAreaFloatLabelType>))]
public enum FusionSmartTextAreaFloatLabelType
{
    /// <summary>EJ2's Always.</summary>
    [JsonStringEnumMemberName("Always")]
    Always,

    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Never.</summary>
    [JsonStringEnumMemberName("Never")]
    Never,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmartTextAreaResize>))]
public enum FusionSmartTextAreaResize
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSmartTextAreaSuggestionMode>))]
public enum FusionSmartTextAreaSuggestionMode
{
    /// <summary>EJ2's Disable.</summary>
    [JsonStringEnumMemberName("Disable")]
    Disable,

    /// <summary>EJ2's Enable.</summary>
    [JsonStringEnumMemberName("Enable")]
    Enable,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}
