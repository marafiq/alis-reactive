using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Choose one or several options from an always-visible list.</summary>
public sealed partial class NativeWebListbox : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the selection follows focus. `"automatic"`: arrow keys, Home, End and typing select the option they move to, and with `multiple` a press replaces the selection while Ctrl or ⌘ adds to it, like a native multiple select. `"manual"`: keys only move focus, and Space, Enter or a press selects, or toggles with `multiple`.</summary>
    public Property<ActivationChoice?> Activation => Property<ActivationChoice?>(name: "activation");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected value. `setValue()`: Selects a value, as a user would. A disabled or read-only listbox ignores it. Returns false when the change was canceled or nothing changed. `clear()`: Selects nothing: `null`, or an empty list with `multiple`. Returns false when the change was canceled or nothing changed. `selectAll()`: Selects every enabled item, with `multiple`. Returns false when the change was canceled or nothing changed. `focus()`: Moves focus into the list, onto the option that holds its tab stop.</summary>
    public ListboxControllerObject Api => LiveObject<ListboxControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The selected value. `setValue()`: Selects a value, as a user would. A disabled or read-only listbox ignores it. Returns false when the change was canceled or nothing changed. `clear()`: Selects nothing: `null`, or an empty list with `multiple`. Returns false when the change was canceled or nothing changed. `selectAll()`: Selects every enabled item, with `multiple`. Returns false when the change was canceled or nothing changed. `focus()`: Moves focus into the list, onto the option that holds its tab stop.</summary>
    public ReadOnly<ListboxControllerObject> ApiReference => ReadOnly<ListboxControllerObject>(name: "api");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Reads and sets the listbox from anywhere. Create one with `createListboxController()`.</summary>
    public ListboxControllerObjectType Controller => LiveObject<ListboxControllerObjectType>(name: "controller", optional: true, nullable: true);

    /// <summary>Reads and sets the listbox from anywhere. Create one with `createListboxController()`.</summary>
    public Property<ListboxControllerObjectType?> ControllerReference => Property<ListboxControllerObjectType?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The value or values selected at first, when uncontrolled. A form reset returns to it.</summary>
    public Property<TValue> DefaultValue<TValue>() => Property<TValue>(name: "defaultValue");

    /// <summary>Whether pressing the selected item of a single listbox unselects it, so nothing is selected.</summary>
    public Property<bool> Deselectable => Property<bool>(name: "deselectable");

    /// <summary>Disables the listbox like a native control: its items can't be focused or chosen, and the value isn't submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>Whether an item's value is the selected value, for object values that aren't the same object.</summary>
    public Callback<IsItemEqualToValueArguments, bool> IsItemEqualToValue => Callback<IsItemEqualToValueArguments, bool>(name: "isItemEqualToValue", optional: true);

    /// <summary>The string an item's value submits as and is identified by, for object values. Strings pass through, and objects use their `value` or `id`.</summary>
    public Callback<ItemToValueArguments, string> ItemToValue => Callback<ItemToValueArguments, string>(name: "itemToValue", optional: true);

    /// <summary>The items as data. Renders them for you.</summary>
    public Property<ListDataList<TData>?> Items<TData>() => Property<ListDataList<TData>?>(name: "items", optional: true);

    /// <summary>Whether the list scrolls the option keys move to into view, and the selected option when it first shows. Turn it off when something else scrolls the list, like `bindScrollPicker`.</summary>
    public Property<bool> KeepInView => Property<bool>(name: "keepInView");

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>Whether arrow keys wrap from the last item to the first. Shift with an arrow never wraps.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>Whether several items can be selected.</summary>
    public Property<bool> Multiple => Property<bool>(name: "multiple");

    /// <summary>The name the value submits under. Without one, the listbox submits nothing.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Which arrow keys move between items. Horizontal lists use Left and Right, swapped in right-to-left text.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>Keeps the listbox focusable and its value submitted, but stops changes.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Blocks form submission until a value is selected, with the browser's own message.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The selected value. A string names an item by its key, comma-separated with `multiple`.</summary>
    public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");

    /// <summary>Keeps focus on the list itself, which points at the highlighted option with `aria-activedescendant`, instead of moving focus onto the options.</summary>
    public Property<bool> VirtualFocus => Property<bool>(name: "virtualFocus");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs when focus moves to another item, with its index among the items, so a virtualized list can scroll to it.</summary>
    public Event<HighlightEventArgs> Highlight => Event<HighlightEventArgs>("highlight");

    /// <summary>Runs when a user, a form reset or a controller wants to change the value. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for Activation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ActivationChoice>))]
    public enum ActivationChoice
    {
        /// <summary>automatic</summary>
        [JsonStringEnumMemberName("automatic")]
        Automatic,

        /// <summary>manual</summary>
        [JsonStringEnumMemberName("manual")]
        Manual,
    }

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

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

    /// <summary>The ListboxChangeOptions object.</summary>
    public sealed class ListboxChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The ListboxController&lt;unknown, boolean&gt; object.</summary>
    public sealed class ListboxControllerObject : JsObject
    {
        /// <summary>The selected value.</summary>
        public MethodResult<TResult> GetValue<TResult>() => Method<TResult>(name: "getValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only listbox ignores it.</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only listbox ignores it.</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value, TypedSource<ListboxChangeOptionsObject> @options) => Method<bool>([@value, (Arg<ListboxChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Selects nothing: `null`, or an empty list with `multiple`.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Selects nothing: `null`, or an empty list with `multiple`.</summary>
        public MethodResult<bool> Clear(TypedSource<ListboxChangeOptionsObject> @options) => Method<bool>([(Arg<ListboxChangeOptionsObject>)@options], name: "clear");

        /// <summary>Selects every enabled item, with `multiple`.</summary>
        public MethodResult<bool> SelectAll() => Method<bool>(name: "selectAll");

        /// <summary>Selects every enabled item, with `multiple`.</summary>
        public MethodResult<bool> SelectAll(TypedSource<ListboxChangeOptionsObject> @options) => Method<bool>([(Arg<ListboxChangeOptionsObject>)@options], name: "selectAll");

        /// <summary>The value of the highlighted option, or null when none is, like while focus is outside the list.</summary>
        public MethodResult<TResult> GetHighlighted<TResult>() => Method<TResult>(name: "getHighlighted");

        /// <summary>Highlights the option with this value, scrolled into view, or none with null. While focus is</summary>
        public MethodResult<bool> Highlight<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "highlight");

        /// <summary>Moves focus into the list, onto the option that holds its tab stop.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The ListboxController&lt;any, any&gt; object.</summary>
    public sealed class ListboxControllerObjectType : JsObject
    {
        /// <summary>The selected value.</summary>
        public MethodResult<TResult> GetValue<TResult>() => Method<TResult>(name: "getValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only listbox ignores it.</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only listbox ignores it.</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value, TypedSource<ListboxChangeOptionsObject> @options) => Method<bool>([@value, (Arg<ListboxChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Selects nothing: `null`, or an empty list with `multiple`.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Selects nothing: `null`, or an empty list with `multiple`.</summary>
        public MethodResult<bool> Clear(TypedSource<ListboxChangeOptionsObject> @options) => Method<bool>([(Arg<ListboxChangeOptionsObject>)@options], name: "clear");

        /// <summary>Selects every enabled item, with `multiple`.</summary>
        public MethodResult<bool> SelectAll() => Method<bool>(name: "selectAll");

        /// <summary>Selects every enabled item, with `multiple`.</summary>
        public MethodResult<bool> SelectAll(TypedSource<ListboxChangeOptionsObject> @options) => Method<bool>([(Arg<ListboxChangeOptionsObject>)@options], name: "selectAll");

        /// <summary>The value of the highlighted option, or null when none is, like while focus is outside the list.</summary>
        public MethodResult<TResult> GetHighlighted<TResult>() => Method<TResult>(name: "getHighlighted");

        /// <summary>Highlights the option with this value, scrolled into view, or none with null. While focus is</summary>
        public MethodResult<bool> Highlight<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "highlight");

        /// <summary>Moves focus into the list, onto the option that holds its tab stop.</summary>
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

    /// <summary>Arguments passed to isItemEqualToValue.</summary>
    public sealed class IsItemEqualToValueArguments : JsObject
    {
        /// <summary>itemValue</summary>
        public ReadOnly<TValue> ItemValue<TValue>() => Argument<TValue>(0);

        /// <summary>value</summary>
        public ReadOnly<TValue> Value<TValue>() => Argument<TValue>(1);
    }

    /// <summary>Arguments passed to itemToValue.</summary>
    public sealed class ItemToValueArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<TValue> Value<TValue>() => Argument<TValue>(0);
    }

    /// <summary>Data accepted by ItemsEntryValue.</summary>
    public sealed record ListItemData<TData>
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        [JsonPropertyName("value")]
        public required TData Value { get; init; }

        /// <summary>The text shown and matched by typeahead and filtering. A select's trigger shows it once chosen.</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }

        /// <summary>More words filtering matches, like `["team"]` for a plan called Pro.</summary>
        [JsonPropertyName("keywords")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[]? Keywords { get; init; }

        /// <summary>Keeps the item from being chosen. The keyboard skips it, like in a native select.</summary>
        [JsonPropertyName("disabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Disabled { get; init; }
    }

    /// <summary>The values UI SDK accepts for ItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ItemsEntryValueTypeChoice>))]
    public enum ItemsEntryValueTypeChoice
    {
        /// <summary>separator</summary>
        [JsonStringEnumMemberName("separator")]
        Separator,
    }

    /// <summary>Data accepted by ItemsEntryValue.</summary>
    public sealed record ListSeparatorData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required ItemsEntryValueTypeChoice Type { get; init; }
    }

    /// <summary>The values UI SDK accepts for ItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ItemsEntryValueTypeChoiceType>))]
    public enum ItemsEntryValueTypeChoiceType
    {
        /// <summary>group</summary>
        [JsonStringEnumMemberName("group")]
        Group,
    }

    /// <summary>Data accepted by ItemsEntryValue.</summary>
    public sealed record ListGroupData<TData>
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required ItemsEntryValueTypeChoiceType Type { get; init; }

        /// <summary>The group's heading, which names it.</summary>
        [JsonPropertyName("label")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Label { get; init; }

        /// <summary>items</summary>
        [JsonPropertyName("items")]
        public required NativeWebChoice<string, ListItemData<TData>>[] Items { get; init; }
    }

    /// <summary>Items accepted by ListData.</summary>
    public sealed class ListDataList<TData> : System.Collections.Generic.List<NativeWebChoice<string, NativeWebChoice<ListItemData<TData>, NativeWebChoice<ListSeparatorData, ListGroupData<TData>>>>>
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

    /// <summary>The ListHighlightDetails &amp; { value: unknown; } object.</summary>
    public sealed class HighlightDetail : JsObject
    {
        /// <summary>The item's index among the visible items, for a virtualizer to scroll to. -1 when nothing is highlighted.</summary>
        public Property<double> Index => Property<double>(name: "index");

        /// <summary>The event behind it, if any.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind it, if any.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Accesses value.</summary>
        public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
    }

    /// <summary>The UiHighlightEvent object.</summary>
    public sealed class HighlightEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public HighlightDetail Detail => LiveObject<HighlightDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<HighlightDetail> DetailReference => ReadOnly<HighlightDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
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

    /// <summary>The UiChangeDetail&lt;unknown, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; }&gt; object.</summary>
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
        public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailValueReasonChoice>))]
    public enum ValuechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;unknown, ListboxValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-listbox element.</summary>
public sealed partial class NativeWebListboxMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-listbox");

    internal NativeWebListboxMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebListboxMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebListboxMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebListboxMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The selected value, or values with `multiple`. Pass it to control the listbox.</summary>
    public NativeWebListboxMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value or values selected at first, when uncontrolled. A form reset returns to it.</summary>
    public NativeWebListboxMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Whether several items can be selected.</summary>
    public NativeWebListboxMarkup Multiple(bool value)
    {
        Markup.Boolean("multiple", value);
        return this;
    }

    /// <summary>Whether the selection follows focus. `"automatic"`: arrow keys, Home, End and typing select the option they move to, and with `multiple` a press replaces the selection while Ctrl or ⌘ adds to it, like a native multiple select. `"manual"`: keys only move focus, and Space, Enter or a press selects, or toggles with `multiple`.</summary>
    public NativeWebListboxMarkup Activation(NativeWebListboxActivationOption value)
    {
        Markup.Set("activation", value switch
        {
            NativeWebListboxActivationOption.Automatic => "automatic",
            NativeWebListboxActivationOption.Manual => "manual",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether pressing the selected item of a single listbox unselects it, so nothing is selected.</summary>
    public NativeWebListboxMarkup Deselectable(bool value)
    {
        Markup.Boolean("deselectable", value);
        return this;
    }

    /// <summary>Which arrow keys move between items. Horizontal lists use Left and Right, swapped in right-to-left text.</summary>
    public NativeWebListboxMarkup Orientation(NativeWebListboxOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebListboxOrientationOption.Horizontal => "horizontal",
            NativeWebListboxOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last item to the first. Shift with an arrow never wraps.</summary>
    public NativeWebListboxMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Keeps focus on the list itself, which points at the highlighted option with `aria-activedescendant`, instead of moving focus onto the options.</summary>
    public NativeWebListboxMarkup VirtualFocus(bool value)
    {
        Markup.Boolean("virtual-focus", value);
        return this;
    }

    /// <summary>Whether the list scrolls the option keys move to into view, and the selected option when it first shows. Turn it off when something else scrolls the list, like `bindScrollPicker`.</summary>
    public NativeWebListboxMarkup KeepInView(bool value)
    {
        Markup.Boolean("keep-in-view", value);
        return this;
    }

    /// <summary>Disables the listbox like a native control: its items can't be focused or chosen, and the value isn't submitted.</summary>
    public NativeWebListboxMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps the listbox focusable and its value submitted, but stops changes.</summary>
    public NativeWebListboxMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Blocks form submission until a value is selected, with the browser's own message.</summary>
    public NativeWebListboxMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name the value submits under. Without one, the listbox submits nothing.</summary>
    public NativeWebListboxMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when the listbox isn't inside that form.</summary>
    public NativeWebListboxMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebListboxMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-listbox-item in the documented composition.</summary>
    public NativeWebListboxMarkup Item(Action<NativeWebListboxItemMarkup> configure)
    {
        var part = new NativeWebListboxItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for activation.</summary>
public enum NativeWebListboxActivationOption
{
    /// <summary>automatic</summary>
    Automatic,
    /// <summary>manual</summary>
    Manual
}

/// <summary>Values for orientation.</summary>
public enum NativeWebListboxOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Part of `&lt;ui-listbox&gt;`.</summary>
public sealed partial class NativeWebListboxGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-listbox-group element.</summary>
public sealed partial class NativeWebListboxGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-listbox-group");

    internal NativeWebListboxGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebListboxGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebListboxGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebListboxGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-listbox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebListboxGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebListboxGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-listbox&gt;`.</summary>
public sealed partial class NativeWebListboxGroupLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-listbox-group-label element.</summary>
public sealed partial class NativeWebListboxGroupLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-listbox-group-label");

    internal NativeWebListboxGroupLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebListboxGroupLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebListboxGroupLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebListboxGroupLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-listbox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebListboxGroupLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebListboxGroupLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-listbox&gt;`.</summary>
public sealed partial class NativeWebListboxItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Keeps the item from being chosen. Arrow keys, typing and ranges skip it. Sets `data-disabled` and `aria-disabled`.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The item's position among all items, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public Property<double?> Index => Property<double?>(name: "index");

    /// <summary>The text typing finds, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>What the value becomes when the item is chosen. A string, or any value with `itemToValue`.</summary>
    public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
}

/// <summary>Builds the server-rendered ui-listbox-item element.</summary>
public sealed partial class NativeWebListboxItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-listbox-item");

    internal NativeWebListboxItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebListboxItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebListboxItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebListboxItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>What the value becomes when the item is chosen. A string, or any value with `itemToValue`.</summary>
    public NativeWebListboxItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The text typing finds, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public NativeWebListboxItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>Keeps the item from being chosen. Arrow keys, typing and ranges skip it. Sets `data-disabled` and `aria-disabled`.</summary>
    public NativeWebListboxItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The item's position among all items, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public NativeWebListboxItemMarkup Index(double value)
    {
        Markup.Number("index", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-listbox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebListboxItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebListboxItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-listbox-item-indicator in the documented composition.</summary>
    public NativeWebListboxItemMarkup ItemIndicator(Action<NativeWebListboxItemIndicatorMarkup> configure)
    {
        var part = new NativeWebListboxItemIndicatorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>An icon inside an item. Screen readers and typeahead skip it.</summary>
public sealed partial class NativeWebListboxItemIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-listbox-item-icon element.</summary>
public sealed partial class NativeWebListboxItemIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-listbox-item-icon");

    internal NativeWebListboxItemIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebListboxItemIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebListboxItemIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebListboxItemIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebListboxItemIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-listbox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebListboxItemIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebListboxItemIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-listbox&gt;`.</summary>
public sealed partial class NativeWebListboxItemIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the indicator stays in the page while its item isn't selected, so it can be styled or animated in both states.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-listbox-item-indicator element.</summary>
public sealed partial class NativeWebListboxItemIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-listbox-item-indicator");

    internal NativeWebListboxItemIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebListboxItemIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebListboxItemIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebListboxItemIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the indicator stays in the page while its item isn't selected, so it can be styled or animated in both states.</summary>
    public NativeWebListboxItemIndicatorMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-listbox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebListboxItemIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebListboxItemIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-listbox&gt;`.</summary>
public sealed partial class NativeWebListboxSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-listbox-separator element.</summary>
public sealed partial class NativeWebListboxSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-listbox-separator");

    internal NativeWebListboxSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebListboxSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebListboxSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebListboxSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-listbox&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebListboxSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebListboxSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
