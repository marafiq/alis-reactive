using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Choose one or more options, individually or as a group.</summary>
public sealed partial class NativeWebCheckbox : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getChecked()`: Whether it's checked: `true`, `false` or `"indeterminate"`. `setChecked()`: Sets whether it's checked, as a user would. `toggle()`: Checks it, or unchecks it. An indeterminate checkbox becomes checked. `focus()`: Moves focus to it.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getChecked()`: Whether it's checked: `true`, `false` or `"indeterminate"`. `setChecked()`: Sets whether it's checked, as a user would. `toggle()`: Checks it, or unchecks it. An indeterminate checkbox becomes checked. `focus()`: Moves focus to it.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Whether it's checked. Pass it to control the checkbox.</summary>
    public Property<NativeWebChoice<ApiGetCheckedResultChoice, bool>> Checked => Property<NativeWebChoice<ApiGetCheckedResultChoice, bool>>(name: "checked");

    /// <summary>Toggles it from anywhere. Create one with `createCheckboxController()`.</summary>
    public ControllerObject Controller => LiveObject<ControllerObject>(name: "controller");

    /// <summary>Toggles it from anywhere. Create one with `createCheckboxController()`.</summary>
    public Property<ControllerObject> ControllerReference => Property<ControllerObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether it's checked at first, when uncontrolled. A form reset returns to it.</summary>
    public Property<NativeWebChoice<ApiGetCheckedResultChoice, bool>?> DefaultChecked => Property<NativeWebChoice<ApiGetCheckedResultChoice, bool>?>(name: "defaultChecked");

    /// <summary>Disables it like a native control: it can't be focused or changed, and isn't submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>The name it submits under. Without one, it submits nothing.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Makes it the parent of its group: it checks or unchecks every checkbox in the group, and shows checked, unchecked or indeterminate from them.</summary>
    public Property<bool> Parent => Property<bool>(name: "parent");

    /// <summary>Keeps it focusable and submitted, but stops changes.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Blocks form submission until it's checked, with the browser's own message.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>What it submits while checked.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs when a user or a form reset wants to change it. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<CheckedChangeEventArgs> CheckedChange => Event<CheckedChangeEventArgs>("checkedchange");

    /// <summary>The values UI SDK accepts for ApiToggleDetailsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiToggleDetailsReasonChoice>))]
    public enum ApiToggleDetailsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>press</summary>
        [JsonStringEnumMemberName("press")]
        Press,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>restore</summary>
        [JsonStringEnumMemberName("restore")]
        Restore,
    }

    /// <summary>The Event object.</summary>
    public sealed class EventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The CheckboxChangeOptions object.</summary>
    public sealed class CheckboxChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiToggleDetailsReasonChoice?> Reason => Property<ApiToggleDetailsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiGetCheckedResult.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiGetCheckedResultChoice>))]
    public enum ApiGetCheckedResultChoice
    {
        /// <summary>indeterminate</summary>
        [JsonStringEnumMemberName("indeterminate")]
        Indeterminate,
    }

    /// <summary>The { toggle: (details?: CheckboxChangeOptions | undefined) =&gt; boolean; getChecked: () =&gt; CheckedState; setChecked: (checked: CheckedState, details?: CheckboxChangeOptions | undefined) =&gt; boolean; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>Checks it, or unchecks it. An indeterminate checkbox becomes checked.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Checks it, or unchecks it. An indeterminate checkbox becomes checked.</summary>
        public MethodResult<bool> Toggle(TypedSource<CheckboxChangeOptionsObject> @details) => Method<bool>([(Arg<CheckboxChangeOptionsObject>)@details], name: "toggle");

        /// <summary>Whether it's checked: `true`, `false` or `"indeterminate"`.</summary>
        public MethodResult<NativeWebChoice<ApiGetCheckedResultChoice, bool>> GetChecked() => Method<NativeWebChoice<ApiGetCheckedResultChoice, bool>>(name: "getChecked");

        /// <summary>Sets whether it's checked, as a user would.</summary>
        public MethodResult<bool> SetChecked(Arg<NativeWebChoice<ApiGetCheckedResultChoice, bool>> @checked) => Method<bool>([@checked], name: "setChecked");

        /// <summary>Sets whether it's checked, as a user would.</summary>
        public MethodResult<bool> SetChecked(Arg<NativeWebChoice<ApiGetCheckedResultChoice, bool>> @checked, TypedSource<CheckboxChangeOptionsObject> @details) => Method<bool>([@checked, (Arg<CheckboxChangeOptionsObject>)@details], name: "setChecked");

        /// <summary>Moves focus to it.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The AlisCatalogType36 object.</summary>
    public sealed class ControllerObject : JsObject
    {
        /// <summary>Accesses toggle.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Accesses toggle.</summary>
        public MethodResult<bool> Toggle<TDetails>(Arg<TDetails> @details) => Method<bool>([@details], name: "toggle");

        /// <summary>Accesses getChecked.</summary>
        public MethodResult<TResult> GetChecked<TResult>() => Method<TResult>(name: "getChecked");

        /// <summary>Accesses setChecked.</summary>
        public MethodResult<bool> SetChecked<TChecked>(Arg<TChecked> @checked) => Method<bool>([@checked], name: "setChecked");

        /// <summary>Accesses setChecked.</summary>
        public MethodResult<bool> SetChecked<TChecked, TDetails>(Arg<TChecked> @checked, Arg<TDetails> @details) => Method<bool>([@checked, @details], name: "setChecked");

        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The FocusOptions object.</summary>
    public sealed class FocusOptionsObject : JsObject
    {

    }

    /// <summary>The HTMLElement object.</summary>
    public sealed class HTMLElementObject : JsObject
    {
        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The HTMLFormElement object.</summary>
    public sealed class HTMLFormElementObject : JsObject
    {
        /// <summary>The **`HTMLFormElement.length`** read-only property returns the number of controls in the &lt;form&gt; element.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>The **`HTMLFormElement.name`** property represents the name of the current &lt;form&gt; element as a string.</summary>
        public Property<string> Name => Property<string>(name: "name");

        /// <summary>The **`checkValidity()`** method of the HTMLFormElement interface returns a boolean value which indicates if all associated controls meet any constraint validation rules applied to them. The method also fires an invalid event on each invalid element, but not on the form element itself. Because there's no default browser behavior for checkValidity(), canceling this invalid event has no effect.</summary>
        public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

        /// <summary>The **`reportValidity()`** method of the HTMLFormElement interface performs the same validity checking steps as the checkValidity() method. In addition, for each invalid event that was fired and not canceled, the browser displays the problem to the user.</summary>
        public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit() => Method(name: "requestSubmit");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit(TypedSource<HTMLElementObject> @submitter) => Method([(Arg<HTMLElementObject>)@submitter], name: "requestSubmit");

        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The Node object.</summary>
    public sealed class NodeObject : JsObject
    {
        /// <summary>The **`textContent`** property of the Node interface represents the text content of the node and its descendants.</summary>
        public Property<string?> TextContent => Property<string?>(name: "textContent");
    }

    /// <summary>The NodeList object.</summary>
    public sealed class NodeListObject : JsObject
    {
        /// <summary>The **`NodeList.length`** property returns the number of items in a NodeList.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>Returns a node from a NodeList by index. This method doesn't throw exceptions as long as you provide arguments. A value of null is returned if the index is out of range, and a TypeError is thrown if no argument is provided.</summary>
        public NodeObject Item(Arg<double> @index) => ReturnedObject<NodeObject>([@index], name: "item", nullable: true);
    }

    /// <summary>The ValidityState object.</summary>
    public sealed class ValidityStateObject : JsObject
    {
        /// <summary>The read-only **`badInput`** property of the ValidityState interface indicates if the user has provided input that the browser is unable to convert. For example, if you have a number input element whose content is a string.</summary>
        public ReadOnly<bool> BadInput => ReadOnly<bool>(name: "badInput");

        /// <summary>The read-only **`customError`** property of the ValidityState interface returns true if an element doesn't meet the validation required in the custom validity set by the element's setCustomValidity() method.</summary>
        public ReadOnly<bool> CustomError => ReadOnly<bool>(name: "customError");

        /// <summary>The read-only **`patternMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's pattern attribute.</summary>
        public ReadOnly<bool> PatternMismatch => ReadOnly<bool>(name: "patternMismatch");

        /// <summary>The read-only **`rangeOverflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's max attribute.</summary>
        public ReadOnly<bool> RangeOverflow => ReadOnly<bool>(name: "rangeOverflow");

        /// <summary>The read-only **`rangeUnderflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's min attribute.</summary>
        public ReadOnly<bool> RangeUnderflow => ReadOnly<bool>(name: "rangeUnderflow");

        /// <summary>The read-only **`stepMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's step attribute.</summary>
        public ReadOnly<bool> StepMismatch => ReadOnly<bool>(name: "stepMismatch");

        /// <summary>The read-only **`tooLong`** property of the ValidityState interface indicates if the value of an &lt;input&gt; or &lt;textarea&gt;, after having been edited by the user, exceeds the maximum code-unit length established by the element's maxlength attribute.</summary>
        public ReadOnly<bool> TooLong => ReadOnly<bool>(name: "tooLong");

        /// <summary>The read-only **`tooShort`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, &lt;button&gt;, &lt;select&gt;, &lt;output&gt;, &lt;fieldset&gt; or &lt;textarea&gt;, after having been edited by the user, is less than the minimum code-unit length established by the element's minlength attribute.</summary>
        public ReadOnly<bool> TooShort => ReadOnly<bool>(name: "tooShort");

        /// <summary>The read-only **`typeMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's type attribute.</summary>
        public ReadOnly<bool> TypeMismatch => ReadOnly<bool>(name: "typeMismatch");

        /// <summary>The read-only **`valid`** property of the ValidityState interface indicates if the value of an &lt;input&gt; element meets all its validation constraints, and is therefore considered to be valid.</summary>
        public ReadOnly<bool> Valid => ReadOnly<bool>(name: "valid");

        /// <summary>The read-only **`valueMissing`** property of the ValidityState interface indicates if a required control, such as an &lt;input&gt;, &lt;select&gt;, or &lt;textarea&gt;, has an empty value.</summary>
        public ReadOnly<bool> ValueMissing => ReadOnly<bool>(name: "valueMissing");
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class CheckedchangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");

        /// <summary>The **`MouseEvent.button`** read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>(name: "button", optional: true);

        /// <summary>The **`clientX`** read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>(name: "clientX", optional: true);

        /// <summary>The **`clientY`** read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>(name: "clientY", optional: true);

        /// <summary>The **`MouseEvent.x`** property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>(name: "x", optional: true);

        /// <summary>The **`MouseEvent.y`** property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>(name: "y", optional: true);

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The values UI SDK accepts for CheckedchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CheckedchangeEventDetailSourceChoice>))]
    public enum CheckedchangeEventDetailSourceChoice
    {
        /// <summary>agent</summary>
        [JsonStringEnumMemberName("agent")]
        Agent,

        /// <summary>keyboard</summary>
        [JsonStringEnumMemberName("keyboard")]
        Keyboard,

        /// <summary>mouse</summary>
        [JsonStringEnumMemberName("mouse")]
        Mouse,

        /// <summary>pen</summary>
        [JsonStringEnumMemberName("pen")]
        Pen,

        /// <summary>programmatic</summary>
        [JsonStringEnumMemberName("programmatic")]
        Programmatic,

        /// <summary>touch</summary>
        [JsonStringEnumMemberName("touch")]
        Touch,

        /// <summary>virtual</summary>
        [JsonStringEnumMemberName("virtual")]
        Virtual,
    }

    /// <summary>The UiChangeDetail&lt;boolean | "indeterminate", { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "reset"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class CheckedChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiToggleDetailsReasonChoice> Reason => Property<ApiToggleDetailsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public CheckedchangeEventDetailEventObject EventValue => LiveObject<CheckedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<CheckedchangeEventDetailEventObject?> EventValueReference => Property<CheckedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<CheckedchangeEventDetailSourceChoice> Source => Property<CheckedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<NativeWebChoice<ApiGetCheckedResultChoice, bool>> Value => Property<NativeWebChoice<ApiGetCheckedResultChoice, bool>>(name: "value");
    }

    /// <summary>The values UI SDK accepts for CheckedchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CheckedchangeEventDetailValueReasonChoice>))]
    public enum CheckedchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;boolean | "indeterminate", CheckboxCheckedChangeReason&gt; object.</summary>
    public sealed class CheckedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public CheckedChangeDetail Detail => LiveObject<CheckedChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<CheckedChangeDetail> DetailReference => ReadOnly<CheckedChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }
}

/// <summary>Builds the server-rendered ui-checkbox element.</summary>
public sealed partial class NativeWebCheckboxMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-checkbox");

    internal NativeWebCheckboxMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCheckboxMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCheckboxMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCheckboxMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether it's checked. Pass it to control the checkbox.</summary>
    public NativeWebCheckboxMarkup Checked(bool value)
    {
        Markup.Boolean("checked", value);
        return this;
    }

    /// <summary>Whether it's checked. Pass it to control the checkbox.</summary>
    public NativeWebCheckboxMarkup Checked(NativeWebCheckboxCheckedOption value)
    {
        Markup.Set("checked", value switch
        {
            NativeWebCheckboxCheckedOption.Indeterminate => "indeterminate",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether it's checked at first, when uncontrolled. A form reset returns to it.</summary>
    public NativeWebCheckboxMarkup DefaultChecked(bool value)
    {
        Markup.Boolean("default-checked", value);
        return this;
    }

    /// <summary>Whether it's checked at first, when uncontrolled. A form reset returns to it.</summary>
    public NativeWebCheckboxMarkup DefaultChecked(NativeWebCheckboxDefaultCheckedOption value)
    {
        Markup.Set("default-checked", value switch
        {
            NativeWebCheckboxDefaultCheckedOption.Indeterminate => "indeterminate",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Disables it like a native control: it can't be focused or changed, and isn't submitted.</summary>
    public NativeWebCheckboxMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps it focusable and submitted, but stops changes.</summary>
    public NativeWebCheckboxMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Blocks form submission until it's checked, with the browser's own message.</summary>
    public NativeWebCheckboxMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name it submits under. Without one, it submits nothing.</summary>
    public NativeWebCheckboxMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>What it submits while checked.</summary>
    public NativeWebCheckboxMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when it isn't inside that form.</summary>
    public NativeWebCheckboxMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Makes it the parent of its group: it checks or unchecks every checkbox in the group, and shows checked, unchecked or indeterminate from them.</summary>
    public NativeWebCheckboxMarkup Parent(bool value)
    {
        Markup.Boolean("parent", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebCheckboxMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-checkbox-indicator in the documented composition.</summary>
    public NativeWebCheckboxMarkup Indicator(Action<NativeWebCheckboxIndicatorMarkup> configure)
    {
        var part = new NativeWebCheckboxIndicatorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for checked.</summary>
public enum NativeWebCheckboxCheckedOption
{
    /// <summary>indeterminate</summary>
    Indeterminate
}

/// <summary>Values for default-checked.</summary>
public enum NativeWebCheckboxDefaultCheckedOption
{
    /// <summary>indeterminate</summary>
    Indeterminate
}

/// <summary>&lt;ui-checkbox-group&gt; takes part in forms like native checkboxes that share a name: it submits every checked value under its `name`.</summary>
public sealed partial class NativeWebCheckboxGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Every value a parent checkbox checks. Without it, the parent checks the checkboxes in the group. Pass it to render the parent right on the server.</summary>
    public Property<string[]?> AllValues => Property<string[]?>(name: "allValues");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The checked values. `setValue()`: Sets the checked values, as a user would. A disabled group ignores it. `focus()`: Moves focus to the first enabled checkbox.</summary>
    public CheckboxGroupControllerObject Api => LiveObject<CheckboxGroupControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The checked values. `setValue()`: Sets the checked values, as a user would. A disabled group ignores it. `focus()`: Moves focus to the first enabled checkbox.</summary>
    public ReadOnly<CheckboxGroupControllerObject> ApiReference => ReadOnly<CheckboxGroupControllerObject>(name: "api");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Checks values from anywhere. Create one with `createCheckboxGroupController()`.</summary>
    public ControllerGetValueSetValueFocusObject Controller => LiveObject<ControllerGetValueSetValueFocusObject>(name: "controller");

    /// <summary>Checks values from anywhere. Create one with `createCheckboxGroupController()`.</summary>
    public Property<ControllerGetValueSetValueFocusObject> ControllerReference => Property<ControllerGetValueSetValueFocusObject>(name: "controller");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The values checked at first, when uncontrolled. A form reset returns to them.</summary>
    public Property<string[]?> DefaultValue => Property<string[]?>(name: "defaultValue");

    /// <summary>Disables every checkbox in the group, and leaves them out of the form.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>The name every checkbox in the group submits under.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Makes every checkbox in the group read-only: focusable and submitted, but presses don't change it.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Blocks form submission until at least one checkbox is checked, with the browser's own message.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The checked checkboxes' values. Pass it to control the group.</summary>
    public Property<string[]> Value => Property<string[]>(name: "value");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs when a user or a form reset wants to change the value. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for ApiSetValueDetailsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueDetailsReasonChoice>))]
    public enum ApiSetValueDetailsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>restore</summary>
        [JsonStringEnumMemberName("restore")]
        Restore,
    }

    /// <summary>The Event object.</summary>
    public sealed class EventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The CheckboxGroupChangeOptions object.</summary>
    public sealed class CheckboxGroupChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueDetailsReasonChoice?> Reason => Property<ApiSetValueDetailsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The CheckboxGroupController object.</summary>
    public sealed class CheckboxGroupControllerObject : JsObject
    {
        /// <summary>The checked values.</summary>
        public MethodResult<string[]> GetValue() => Method<string[]>(name: "getValue");

        /// <summary>Sets the checked values, as a user would. A disabled group ignores it.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Sets the checked values, as a user would. A disabled group ignores it.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value, TypedSource<CheckboxGroupChangeOptionsObject> @details) => Method<bool>([@value, (Arg<CheckboxGroupChangeOptionsObject>)@details], name: "setValue");

        /// <summary>Moves focus to the first enabled checkbox.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The AlisCatalogType41 object.</summary>
    public sealed class ControllerGetValueSetValueFocusObject : JsObject
    {
        /// <summary>Accesses getValue.</summary>
        public MethodResult<string[]> GetValue() => Method<string[]>(name: "getValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue(Arg<string[]> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Accesses setValue.</summary>
        public MethodResult<bool> SetValue<TDetails>(Arg<string[]> @value, Arg<TDetails> @details) => Method<bool>([@value, @details], name: "setValue");

        /// <summary>Accesses focus.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The FocusOptions object.</summary>
    public sealed class FocusOptionsObject : JsObject
    {

    }

    /// <summary>The HTMLElement object.</summary>
    public sealed class HTMLElementObject : JsObject
    {
        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The HTMLFormElement object.</summary>
    public sealed class HTMLFormElementObject : JsObject
    {
        /// <summary>The **`HTMLFormElement.length`** read-only property returns the number of controls in the &lt;form&gt; element.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>The **`HTMLFormElement.name`** property represents the name of the current &lt;form&gt; element as a string.</summary>
        public Property<string> Name => Property<string>(name: "name");

        /// <summary>The **`checkValidity()`** method of the HTMLFormElement interface returns a boolean value which indicates if all associated controls meet any constraint validation rules applied to them. The method also fires an invalid event on each invalid element, but not on the form element itself. Because there's no default browser behavior for checkValidity(), canceling this invalid event has no effect.</summary>
        public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

        /// <summary>The **`reportValidity()`** method of the HTMLFormElement interface performs the same validity checking steps as the checkValidity() method. In addition, for each invalid event that was fired and not canceled, the browser displays the problem to the user.</summary>
        public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit() => Method(name: "requestSubmit");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit(TypedSource<HTMLElementObject> @submitter) => Method([(Arg<HTMLElementObject>)@submitter], name: "requestSubmit");

        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The Node object.</summary>
    public sealed class NodeObject : JsObject
    {
        /// <summary>The **`textContent`** property of the Node interface represents the text content of the node and its descendants.</summary>
        public Property<string?> TextContent => Property<string?>(name: "textContent");
    }

    /// <summary>The NodeList object.</summary>
    public sealed class NodeListObject : JsObject
    {
        /// <summary>The **`NodeList.length`** property returns the number of items in a NodeList.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>Returns a node from a NodeList by index. This method doesn't throw exceptions as long as you provide arguments. A value of null is returned if the index is out of range, and a TypeError is thrown if no argument is provided.</summary>
        public NodeObject Item(Arg<double> @index) => ReturnedObject<NodeObject>([@index], name: "item", nullable: true);
    }

    /// <summary>The ValidityState object.</summary>
    public sealed class ValidityStateObject : JsObject
    {
        /// <summary>The read-only **`badInput`** property of the ValidityState interface indicates if the user has provided input that the browser is unable to convert. For example, if you have a number input element whose content is a string.</summary>
        public ReadOnly<bool> BadInput => ReadOnly<bool>(name: "badInput");

        /// <summary>The read-only **`customError`** property of the ValidityState interface returns true if an element doesn't meet the validation required in the custom validity set by the element's setCustomValidity() method.</summary>
        public ReadOnly<bool> CustomError => ReadOnly<bool>(name: "customError");

        /// <summary>The read-only **`patternMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's pattern attribute.</summary>
        public ReadOnly<bool> PatternMismatch => ReadOnly<bool>(name: "patternMismatch");

        /// <summary>The read-only **`rangeOverflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's max attribute.</summary>
        public ReadOnly<bool> RangeOverflow => ReadOnly<bool>(name: "rangeOverflow");

        /// <summary>The read-only **`rangeUnderflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's min attribute.</summary>
        public ReadOnly<bool> RangeUnderflow => ReadOnly<bool>(name: "rangeUnderflow");

        /// <summary>The read-only **`stepMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's step attribute.</summary>
        public ReadOnly<bool> StepMismatch => ReadOnly<bool>(name: "stepMismatch");

        /// <summary>The read-only **`tooLong`** property of the ValidityState interface indicates if the value of an &lt;input&gt; or &lt;textarea&gt;, after having been edited by the user, exceeds the maximum code-unit length established by the element's maxlength attribute.</summary>
        public ReadOnly<bool> TooLong => ReadOnly<bool>(name: "tooLong");

        /// <summary>The read-only **`tooShort`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, &lt;button&gt;, &lt;select&gt;, &lt;output&gt;, &lt;fieldset&gt; or &lt;textarea&gt;, after having been edited by the user, is less than the minimum code-unit length established by the element's minlength attribute.</summary>
        public ReadOnly<bool> TooShort => ReadOnly<bool>(name: "tooShort");

        /// <summary>The read-only **`typeMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's type attribute.</summary>
        public ReadOnly<bool> TypeMismatch => ReadOnly<bool>(name: "typeMismatch");

        /// <summary>The read-only **`valid`** property of the ValidityState interface indicates if the value of an &lt;input&gt; element meets all its validation constraints, and is therefore considered to be valid.</summary>
        public ReadOnly<bool> Valid => ReadOnly<bool>(name: "valid");

        /// <summary>The read-only **`valueMissing`** property of the ValidityState interface indicates if a required control, such as an &lt;input&gt;, &lt;select&gt;, or &lt;textarea&gt;, has an empty value.</summary>
        public ReadOnly<bool> ValueMissing => ReadOnly<bool>(name: "valueMissing");
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class ValuechangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");

        /// <summary>The **`MouseEvent.button`** read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>(name: "button", optional: true);

        /// <summary>The **`clientX`** read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>(name: "clientX", optional: true);

        /// <summary>The **`clientY`** read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>(name: "clientY", optional: true);

        /// <summary>The **`MouseEvent.x`** property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>(name: "x", optional: true);

        /// <summary>The **`MouseEvent.y`** property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>(name: "y", optional: true);

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailSourceChoice>))]
    public enum ValuechangeEventDetailSourceChoice
    {
        /// <summary>agent</summary>
        [JsonStringEnumMemberName("agent")]
        Agent,

        /// <summary>keyboard</summary>
        [JsonStringEnumMemberName("keyboard")]
        Keyboard,

        /// <summary>mouse</summary>
        [JsonStringEnumMemberName("mouse")]
        Mouse,

        /// <summary>pen</summary>
        [JsonStringEnumMemberName("pen")]
        Pen,

        /// <summary>programmatic</summary>
        [JsonStringEnumMemberName("programmatic")]
        Programmatic,

        /// <summary>touch</summary>
        [JsonStringEnumMemberName("touch")]
        Touch,

        /// <summary>virtual</summary>
        [JsonStringEnumMemberName("virtual")]
        Virtual,
    }

    /// <summary>The UiChangeDetail&lt;string[], { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueDetailsReasonChoice> Reason => Property<ApiSetValueDetailsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ValuechangeEventDetailSourceChoice> Source => Property<ValuechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string[]> Value => Property<string[]>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailValueReasonChoice>))]
    public enum ValuechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;string[], CheckboxGroupValueChangeReason&gt; object.</summary>
    public sealed class ValueChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ValueChangeDetail Detail => LiveObject<ValueChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ValueChangeDetail> DetailReference => ReadOnly<ValueChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }
}

/// <summary>Builds the server-rendered ui-checkbox-group element.</summary>
public sealed partial class NativeWebCheckboxGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-checkbox-group");

    internal NativeWebCheckboxGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCheckboxGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCheckboxGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCheckboxGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The checked checkboxes' values. Pass it to control the group. In the attribute, separate values with commas.</summary>
    public NativeWebCheckboxGroupMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The values checked at first, when uncontrolled. A form reset returns to them. In the attribute, separate values with commas.</summary>
    public NativeWebCheckboxGroupMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Every value a parent checkbox checks. Without it, the parent checks the checkboxes in the group. Pass it to render the parent right on the server. In the attribute, separate values with commas.</summary>
    public NativeWebCheckboxGroupMarkup AllValues(string value)
    {
        Markup.Set("all-values", value);
        return this;
    }

    /// <summary>Disables every checkbox in the group, and leaves them out of the form.</summary>
    public NativeWebCheckboxGroupMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Makes every checkbox in the group read-only: focusable and submitted, but presses don't change it.</summary>
    public NativeWebCheckboxGroupMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Blocks form submission until at least one checkbox is checked, with the browser's own message.</summary>
    public NativeWebCheckboxGroupMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name every checkbox in the group submits under.</summary>
    public NativeWebCheckboxGroupMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when the group isn't inside that form.</summary>
    public NativeWebCheckboxGroupMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebCheckboxGroupMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-checkbox&gt;`.</summary>
public sealed partial class NativeWebCheckboxIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the indicator stays in the page while unchecked, so it can be styled or animated in both states.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-checkbox-indicator element.</summary>
public sealed partial class NativeWebCheckboxIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-checkbox-indicator");

    internal NativeWebCheckboxIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCheckboxIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCheckboxIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCheckboxIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the indicator stays in the page while unchecked, so it can be styled or animated in both states.</summary>
    public NativeWebCheckboxIndicatorMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-checkbox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCheckboxIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCheckboxIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
