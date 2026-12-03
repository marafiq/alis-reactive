using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Enter numbers, step through values, and format them for a locale.</summary>
public sealed partial class NativeWebNumberInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The value, or null when the field is empty. `setValue()`: Sets the value, as a user would. It's clamped and snapped to the step. `increment()`: Steps the value up, by `largeStep` with `{ large: true }`. `decrement()`: Steps the value down, by `largeStep` with `{ large: true }`. `focus()`: Moves focus to the input.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The value, or null when the field is empty. `setValue()`: Sets the value, as a user would. It's clamped and snapped to the step. `increment()`: Steps the value up, by `largeStep` with `{ large: true }`. `decrement()`: Steps the value down, by `largeStep` with `{ large: true }`. `focus()`: Moves focus to the input.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Steps it from anywhere. Create one with `createNumberInputController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Steps it from anywhere. Create one with `createNumberInputController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The value at first, when uncontrolled. A form reset returns to it.</summary>
    public Property<double?> DefaultValue => Property<double?>(name: "defaultValue");

    /// <summary>Disables it like a native control: it can't be focused or changed, and isn't submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>How the value shows: `Intl.NumberFormat` options, like `{ style: "currency", currency: "USD" }`. Typing accepts the same format in the locale, and percents are fractions: 50% is 0.5.</summary>
    public NumberFormatOptionsObject Format => LiveObject<NumberFormatOptionsObject>(name: "format", optional: true, nullable: true);

    /// <summary>How the value shows: `Intl.NumberFormat` options, like `{ style: "currency", currency: "USD" }`. Typing accepts the same format in the locale, and percents are fractions: 50% is 0.5.</summary>
    public Property<NumberFormatOptionsObject?> FormatReference => Property<NumberFormatOptionsObject?>(name: "format", optional: true);

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>How far Page Up, Page Down, and Shift with an arrow key, a button, the wheel or a scrub move.</summary>
    public Property<double?> LargeStep => Property<double?>(name: "largeStep");

    /// <summary>The locale for formatting and reading typed numbers. Defaults to the page's `lang`, or the browser's language without one, once the page is interactive. Server markup uses English until then, so it never disagrees with the client.</summary>
    public Property<string?> Locale => Property<string?>(name: "locale");

    /// <summary>The highest value. Typed values above it are lowered to it when committed.</summary>
    public Property<double?> Max => Property<double?>(name: "max");

    /// <summary>The lowest value. Typed values below it are raised to it when committed.</summary>
    public Property<double?> Min => Property<double?>(name: "min");

    /// <summary>The name it submits under. The number is submitted as is, like `1234.5`, never formatted.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Keeps it focusable and submitted, but stops changes.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Blocks form submission while it's empty, with the browser's own message.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>How far Alt (Option on a Mac) with an arrow key, the wheel or a scrub moves, for fine changes. Values it reaches snap to it rather than to `step`.</summary>
    public Property<double?> SmallStep => Property<double?>(name: "smallStep");

    /// <summary>How far one step moves. Committed values snap to steps from `min`, or from 0 without one.</summary>
    public Property<double?> Step => Property<double?>(name: "step");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The value, or null for an empty field. Pass it to control the field.</summary>
    public Property<double?> Value => Property<double?>(name: "value");

    /// <summary>Lets the mouse wheel step the value while the input has focus.</summary>
    public Property<bool> Wheel => Property<bool>(name: "wheel");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs when the value changes: as a typed number becomes valid, and on every step. `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>Runs once an interaction that changed the value ends: typing is committed, a key or a button is released, or a scrub ends. For saving.</summary>
    public Event<ValueCommitEventArgs> ValueCommit => Event<ValueCommitEventArgs>("valuecommit");

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>decrement-press</summary>
        [JsonStringEnumMemberName("decrement-press")]
        DecrementPress,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>increment-press</summary>
        [JsonStringEnumMemberName("increment-press")]
        IncrementPress,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>input-commit</summary>
        [JsonStringEnumMemberName("input-commit")]
        InputCommit,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>restore</summary>
        [JsonStringEnumMemberName("restore")]
        Restore,

        /// <summary>scrub</summary>
        [JsonStringEnumMemberName("scrub")]
        Scrub,

        /// <summary>step-key</summary>
        [JsonStringEnumMemberName("step-key")]
        StepKey,

        /// <summary>wheel</summary>
        [JsonStringEnumMemberName("wheel")]
        Wheel,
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

    /// <summary>The NumberInputChangeOptions object.</summary>
    public sealed class NumberInputChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The NumberInputChangeOptions &amp; { large?: boolean | undefined; } object.</summary>
    public sealed class ApiIncrementOptionsReasonEventLargeObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Accesses large.</summary>
        public Property<bool?> Large => Property<bool?>(name: "large", optional: true);
    }

    /// <summary>The NumberInputChangeOptions &amp; { large?: boolean | undefined; } object.</summary>
    public sealed class ApiDecrementOptionsReasonEventLargeObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Accesses large.</summary>
        public Property<bool?> Large => Property<bool?>(name: "large", optional: true);
    }

    /// <summary>The { getValue: () =&gt; number | null; setValue: (value: number | null, options?: NumberInputChangeOptions | undefined) =&gt; boolean; increment: (options?: (NumberInputChangeOptions &amp; { ...; }) | undefined) =&gt; boolean; decrement: (options?: (NumberInputChangeOptions &amp; { ...; }) | undefined) =&gt; boolean; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The value, or null when the field is empty.</summary>
        public MethodResult<double?> GetValue() => Method<double?>(name: "getValue");

        /// <summary>Sets the value, as a user would. It's clamped and snapped to the step.</summary>
        public MethodResult<bool> SetValue(Arg<double?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Sets the value, as a user would. It's clamped and snapped to the step.</summary>
        public MethodResult<bool> SetValue(Arg<double?> @value, TypedSource<NumberInputChangeOptionsObject> @options) => Method<bool>([@value, (Arg<NumberInputChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Steps the value up, by `largeStep` with `{ large: true }`.</summary>
        public MethodResult<bool> Increment() => Method<bool>(name: "increment");

        /// <summary>Steps the value up, by `largeStep` with `{ large: true }`.</summary>
        public MethodResult<bool> Increment(TypedSource<ApiIncrementOptionsReasonEventLargeObject> @options) => Method<bool>([(Arg<ApiIncrementOptionsReasonEventLargeObject>)@options], name: "increment");

        /// <summary>Steps the value down, by `largeStep` with `{ large: true }`.</summary>
        public MethodResult<bool> Decrement() => Method<bool>(name: "decrement");

        /// <summary>Steps the value down, by `largeStep` with `{ large: true }`.</summary>
        public MethodResult<bool> Decrement(TypedSource<ApiDecrementOptionsReasonEventLargeObject> @options) => Method<bool>([(Arg<ApiDecrementOptionsReasonEventLargeObject>)@options], name: "decrement");

        /// <summary>Moves focus to the input.</summary>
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

    /// <summary>The NumberFormatOptions object.</summary>
    public sealed class NumberFormatOptionsObject : JsObject
    {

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

    /// <summary>The Event | PointerEvent | MouseEvent | FocusEvent | KeyboardEvent | WheelEvent object.</summary>
    public sealed class ValuechangeEventDetailEventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");

        /// <summary>The **`height`** read-only property of the PointerEvent interface represents the height of the pointer's contact geometry, along the y-axis (in CSS pixels). Depending on the source of the pointer device (for example a finger), for a given pointer, each event may produce a different value.</summary>
        public ReadOnly<double> Height => ReadOnly<double>(name: "height", optional: true);

        /// <summary>The **`width`** read-only property of the PointerEvent interface represents the width of the pointer's contact geometry along the x-axis, measured in CSS pixels. Depending on the source of the pointer device (such as a finger), for a given pointer, each event may produce a different value.</summary>
        public ReadOnly<double> Width => ReadOnly<double>(name: "width", optional: true);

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

        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail", optional: true);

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

    /// <summary>The UiChangeDetail&lt;number | null, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "input-change"; event?: Event | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 7 more ... | { ...; }&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ValuechangeEventDetailSourceChoice> Source => Property<ValuechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<double?> Value => Property<double?>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailValueReasonChoice>))]
    public enum ValuechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;number | null, NumberInputValueChangeReason&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;number | null, CommitDetails&lt;NumberInputValueChangeReason&gt;&gt; object.</summary>
    public sealed class ValueCommitDetail : JsObject
    {
        /// <summary>What changed the value, like `"drag"` or `"step-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it, like `"mouse"` or `"keyboard"`.</summary>
        public Property<ValuechangeEventDetailSourceChoice> Source => Property<ValuechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<double?> Value => Property<double?>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;number | null, CommitDetails&lt;NumberInputValueChangeReason&gt;&gt; object.</summary>
    public sealed class ValueCommitEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ValueCommitDetail Detail => LiveObject<ValueCommitDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ValueCommitDetail> DetailReference => ReadOnly<ValueCommitDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-number-input element.</summary>
public sealed partial class NativeWebNumberInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-number-input");

    internal NativeWebNumberInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNumberInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNumberInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNumberInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The value, or null for an empty field. Pass it to control the field.</summary>
    public NativeWebNumberInputMarkup Value(double value)
    {
        Markup.Number("value", value);
        return this;
    }

    /// <summary>The value at first, when uncontrolled. A form reset returns to it.</summary>
    public NativeWebNumberInputMarkup DefaultValue(double value)
    {
        Markup.Number("default-value", value);
        return this;
    }

    /// <summary>The lowest value. Typed values below it are raised to it when committed.</summary>
    public NativeWebNumberInputMarkup Min(double value)
    {
        Markup.Number("min", value);
        return this;
    }

    /// <summary>The highest value. Typed values above it are lowered to it when committed.</summary>
    public NativeWebNumberInputMarkup Max(double value)
    {
        Markup.Number("max", value);
        return this;
    }

    /// <summary>How far one step moves. Committed values snap to steps from `min`, or from 0 without one.</summary>
    public NativeWebNumberInputMarkup Step(double value)
    {
        Markup.Number("step", value);
        return this;
    }

    /// <summary>How far Page Up, Page Down, and Shift with an arrow key, a button, the wheel or a scrub move.</summary>
    public NativeWebNumberInputMarkup LargeStep(double value)
    {
        Markup.Number("large-step", value);
        return this;
    }

    /// <summary>How far Alt (Option on a Mac) with an arrow key, the wheel or a scrub moves, for fine changes. Values it reaches snap to it rather than to `step`.</summary>
    public NativeWebNumberInputMarkup SmallStep(double value)
    {
        Markup.Number("small-step", value);
        return this;
    }

    /// <summary>The locale for formatting and reading typed numbers. Defaults to the page's `lang`, or the browser's language without one, once the page is interactive. Server markup uses English until then, so it never disagrees with the client.</summary>
    public NativeWebNumberInputMarkup Locale(string value)
    {
        Markup.Set("locale", value);
        return this;
    }

    /// <summary>Lets the mouse wheel step the value while the input has focus.</summary>
    public NativeWebNumberInputMarkup Wheel(bool value)
    {
        Markup.Boolean("wheel", value);
        return this;
    }

    /// <summary>Disables it like a native control: it can't be focused or changed, and isn't submitted.</summary>
    public NativeWebNumberInputMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps it focusable and submitted, but stops changes.</summary>
    public NativeWebNumberInputMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Blocks form submission while it's empty, with the browser's own message.</summary>
    public NativeWebNumberInputMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name it submits under. The number is submitted as is, like `1234.5`, never formatted.</summary>
    public NativeWebNumberInputMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when it isn't inside that form.</summary>
    public NativeWebNumberInputMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebNumberInputMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-number-input-group in the documented composition.</summary>
    public NativeWebNumberInputMarkup Group(Action<NativeWebNumberInputGroupMarkup> configure)
    {
        var part = new NativeWebNumberInputGroupMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-number-input-scrub-area in the documented composition.</summary>
    public NativeWebNumberInputMarkup ScrubArea(Action<NativeWebNumberInputScrubAreaMarkup> configure)
    {
        var part = new NativeWebNumberInputScrubAreaMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>These wrap your own &lt;input&gt; and &lt;button&gt;s, so they keep their native behavior. `disabled` on a step button's element or on its &lt;button&gt; disables it.</summary>
public sealed partial class NativeWebNumberInputControl : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-number-input-control element.</summary>
public sealed partial class NativeWebNumberInputControlMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-number-input-control");

    internal NativeWebNumberInputControlMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNumberInputControlMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNumberInputControlMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNumberInputControlMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-number-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNumberInputControlMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-number-input&gt;`.</summary>
public sealed partial class NativeWebNumberInputDecrement : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Turns off this button alone. Pressing, clicking or holding it doesn't step.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");
}

/// <summary>Builds the server-rendered ui-number-input-decrement element.</summary>
public sealed partial class NativeWebNumberInputDecrementMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-number-input-decrement");

    internal NativeWebNumberInputDecrementMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNumberInputDecrementMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNumberInputDecrementMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNumberInputDecrementMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Turns off this button alone. Pressing, clicking or holding it doesn't step.</summary>
    public NativeWebNumberInputDecrementMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-number-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNumberInputDecrementMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-number-input&gt;`.</summary>
public sealed partial class NativeWebNumberInputGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-number-input-group element.</summary>
public sealed partial class NativeWebNumberInputGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-number-input-group");

    internal NativeWebNumberInputGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNumberInputGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNumberInputGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNumberInputGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-number-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNumberInputGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNumberInputGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-number-input-control in the documented composition.</summary>
    public NativeWebNumberInputGroupMarkup Control(Action<NativeWebNumberInputControlMarkup> configure)
    {
        var part = new NativeWebNumberInputControlMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-number-input-decrement in the documented composition.</summary>
    public NativeWebNumberInputGroupMarkup Decrement(Action<NativeWebNumberInputDecrementMarkup> configure)
    {
        var part = new NativeWebNumberInputDecrementMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-number-input-increment in the documented composition.</summary>
    public NativeWebNumberInputGroupMarkup Increment(Action<NativeWebNumberInputIncrementMarkup> configure)
    {
        var part = new NativeWebNumberInputIncrementMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-number-input&gt;`.</summary>
public sealed partial class NativeWebNumberInputIncrement : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Turns off this button alone. Pressing, clicking or holding it doesn't step.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");
}

/// <summary>Builds the server-rendered ui-number-input-increment element.</summary>
public sealed partial class NativeWebNumberInputIncrementMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-number-input-increment");

    internal NativeWebNumberInputIncrementMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNumberInputIncrementMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNumberInputIncrementMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNumberInputIncrementMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Turns off this button alone. Pressing, clicking or holding it doesn't step.</summary>
    public NativeWebNumberInputIncrementMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-number-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNumberInputIncrementMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Any number of scrub areas, anywhere inside, or anywhere on the page with `for="&lt;number input id&gt;"`, like an icon in a toolbar.</summary>
public sealed partial class NativeWebNumberInputScrubArea : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Which way to drag: right and up increase.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>How far the pointer moves for one step, in CSS pixels.</summary>
    public Property<double?> PixelsPerStep => Property<double?>(name: "pixelsPerStep");

    /// <summary>The values UI SDK accepts for Orientation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OrientationChoice>))]
    public enum OrientationChoice
    {
        /// <summary>horizontal</summary>
        [JsonStringEnumMemberName("horizontal")]
        Horizontal,

        /// <summary>vertical</summary>
        [JsonStringEnumMemberName("vertical")]
        Vertical,
    }
}

/// <summary>Builds the server-rendered ui-number-input-scrub-area element.</summary>
public sealed partial class NativeWebNumberInputScrubAreaMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-number-input-scrub-area");

    internal NativeWebNumberInputScrubAreaMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNumberInputScrubAreaMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNumberInputScrubAreaMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNumberInputScrubAreaMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which way to drag: right and up increase.</summary>
    public NativeWebNumberInputScrubAreaMarkup Orientation(NativeWebNumberInputScrubAreaOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebNumberInputScrubAreaOrientationOption.Horizontal => "horizontal",
            NativeWebNumberInputScrubAreaOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How far the pointer moves for one step, in CSS pixels.</summary>
    public NativeWebNumberInputScrubAreaMarkup PixelsPerStep(double value)
    {
        Markup.Number("pixels-per-step", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-number-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNumberInputScrubAreaMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNumberInputScrubAreaMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-number-input-scrub-area-cursor in the documented composition.</summary>
    public NativeWebNumberInputScrubAreaMarkup ScrubAreaCursor(Action<NativeWebNumberInputScrubAreaCursorMarkup> configure)
    {
        var part = new NativeWebNumberInputScrubAreaCursorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebNumberInputScrubAreaOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Part of `&lt;ui-number-input&gt;`.</summary>
public sealed partial class NativeWebNumberInputScrubAreaCursor : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-number-input-scrub-area-cursor element.</summary>
public sealed partial class NativeWebNumberInputScrubAreaCursorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-number-input-scrub-area-cursor");

    internal NativeWebNumberInputScrubAreaCursorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebNumberInputScrubAreaCursorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebNumberInputScrubAreaCursorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebNumberInputScrubAreaCursorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-number-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebNumberInputScrubAreaCursorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebNumberInputScrubAreaCursorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
