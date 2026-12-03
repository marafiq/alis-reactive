using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Choose a color by dragging across an area and along sliders, typing any CSS color, or picking a preset.</summary>
public sealed partial class NativeWebColorPicker : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The value, as a CSS color. `setValue()`: Sets the value from any CSS color, as a user would. Returns false for text that isn't one. `focus()`: Moves focus to the area's thumb, or the first slider's.</summary>
    public ApiGetValueSetValueFocusObject Api => LiveObject<ApiGetValueSetValueFocusObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The value, as a CSS color. `setValue()`: Sets the value from any CSS color, as a user would. Returns false for text that isn't one. `focus()`: Moves focus to the area's thumb, or the first slider's.</summary>
    public ReadOnly<ApiGetValueSetValueFocusObject> ApiReference => ReadOnly<ApiGetValueSetValueFocusObject>(name: "api");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Sets the value from anywhere. Create one with `createColorPickerController()`.</summary>
    public ApiGetValueSetValueFocusObject Controller => LiveObject<ApiGetValueSetValueFocusObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Sets the value from anywhere. Create one with `createColorPickerController()`.</summary>
    public Property<ApiGetValueSetValueFocusObject?> ControllerReference => Property<ApiGetValueSetValueFocusObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The value at first, when uncontrolled. A form reset returns to it.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>Disables every part: they can't be focused or changed, and the value isn't submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>How the value is written: `"hex"`, or a space in its CSS syntax, like `"oklch"`.</summary>
    public Property<FormatChoice?> Format => Property<FormatChoice?>(name: "format");

    /// <summary>The colors the value can hold. A drag can go past the edge, and the value is the closest color inside it; once the drag ends, the picker moves there too. `"p3"` allows wide-gamut screens' colors, and `false` any color.</summary>
    public Property<NativeWebChoice<GamutChoice, bool>?> Gamut => Property<NativeWebChoice<GamutChoice, bool>?>(name: "gamut");

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>The name the value submits under. Without one, the picker submits nothing.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Keeps the parts focusable and the value submitted, but stops changes.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Marks it required, with `data-required`. A color picker always has a value, so it never blocks a form.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>The space the parts edit in, which decides their channels: `"hsv"` has hue, saturation and brightness, `"hsl"` hue, saturation and lightness, `"srgb"` red, green and blue, `"oklch"` lightness, chroma and hue.</summary>
    public Property<SpaceChoice?> Space => Property<SpaceChoice?>(name: "space");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The value, as a CSS color, like `"#0ea5e9"` or `"oklch(0.62 0.19 259)"`. Pass it to control the picker.</summary>
    public Property<string> Value => Property<string>(name: "value");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs while the value changes: on every step of a drag or a key. `event.detail.color` is the color, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>Runs once an interaction that changed the value ends: the pointer lifts, a key is pressed, a swatch is picked. For saving.</summary>
    public Event<ValueCommitEventArgs> ValueCommit => Event<ValueCommitEventArgs>("valuecommit");

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>drag</summary>
        [JsonStringEnumMemberName("drag")]
        Drag,

        /// <summary>eye-dropper-pick</summary>
        [JsonStringEnumMemberName("eye-dropper-pick")]
        EyeDropperPick,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-commit</summary>
        [JsonStringEnumMemberName("input-commit")]
        InputCommit,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>restore</summary>
        [JsonStringEnumMemberName("restore")]
        Restore,

        /// <summary>step-key</summary>
        [JsonStringEnumMemberName("step-key")]
        StepKey,

        /// <summary>track-press</summary>
        [JsonStringEnumMemberName("track-press")]
        TrackPress,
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

    /// <summary>The ColorPickerChangeOptions object.</summary>
    public sealed class ColorPickerChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getValue: () =&gt; string; setValue: (value: string, options?: ColorPickerChangeOptions | undefined) =&gt; boolean; focus: () =&gt; void; } object.</summary>
    public sealed class ApiGetValueSetValueFocusObject : JsObject
    {
        /// <summary>The value, as a CSS color.</summary>
        public MethodResult<string> GetValue() => Method<string>(name: "getValue");

        /// <summary>Sets the value from any CSS color, as a user would. Returns false for text that isn't one.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Sets the value from any CSS color, as a user would. Returns false for text that isn't one.</summary>
        public MethodResult<bool> SetValue(Arg<string> @value, TypedSource<ColorPickerChangeOptionsObject> @options) => Method<bool>([@value, (Arg<ColorPickerChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Moves focus to the area's thumb, or the first slider's.</summary>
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

    /// <summary>The values UI SDK accepts for Format.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FormatChoice>))]
    public enum FormatChoice
    {
        /// <summary>display-p3</summary>
        [JsonStringEnumMemberName("display-p3")]
        DisplayP3,

        /// <summary>hex</summary>
        [JsonStringEnumMemberName("hex")]
        Hex,

        /// <summary>hsl</summary>
        [JsonStringEnumMemberName("hsl")]
        Hsl,

        /// <summary>hwb</summary>
        [JsonStringEnumMemberName("hwb")]
        Hwb,

        /// <summary>lab</summary>
        [JsonStringEnumMemberName("lab")]
        Lab,

        /// <summary>lch</summary>
        [JsonStringEnumMemberName("lch")]
        Lch,

        /// <summary>oklab</summary>
        [JsonStringEnumMemberName("oklab")]
        Oklab,

        /// <summary>oklch</summary>
        [JsonStringEnumMemberName("oklch")]
        Oklch,

        /// <summary>srgb</summary>
        [JsonStringEnumMemberName("srgb")]
        Srgb,

        /// <summary>srgb-linear</summary>
        [JsonStringEnumMemberName("srgb-linear")]
        SrgbLinear,

        /// <summary>xyz-d50</summary>
        [JsonStringEnumMemberName("xyz-d50")]
        XyzD50,

        /// <summary>xyz-d65</summary>
        [JsonStringEnumMemberName("xyz-d65")]
        XyzD65,
    }

    /// <summary>The values UI SDK accepts for Gamut.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<GamutChoice>))]
    public enum GamutChoice
    {
        /// <summary>p3</summary>
        [JsonStringEnumMemberName("p3")]
        P3,

        /// <summary>srgb</summary>
        [JsonStringEnumMemberName("srgb")]
        Srgb,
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

    /// <summary>The values UI SDK accepts for Space.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SpaceChoice>))]
    public enum SpaceChoice
    {
        /// <summary>hsl</summary>
        [JsonStringEnumMemberName("hsl")]
        Hsl,

        /// <summary>hsv</summary>
        [JsonStringEnumMemberName("hsv")]
        Hsv,

        /// <summary>oklch</summary>
        [JsonStringEnumMemberName("oklch")]
        Oklch,

        /// <summary>srgb</summary>
        [JsonStringEnumMemberName("srgb")]
        Srgb,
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

    /// <summary>The Event | PointerEvent | MouseEvent | FocusEvent | KeyboardEvent object.</summary>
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

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailColorSpace.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailColorSpaceChoice>))]
    public enum ValuechangeEventDetailColorSpaceChoice
    {
        /// <summary>display-p3</summary>
        [JsonStringEnumMemberName("display-p3")]
        DisplayP3,

        /// <summary>hsl</summary>
        [JsonStringEnumMemberName("hsl")]
        Hsl,

        /// <summary>hsv</summary>
        [JsonStringEnumMemberName("hsv")]
        Hsv,

        /// <summary>hwb</summary>
        [JsonStringEnumMemberName("hwb")]
        Hwb,

        /// <summary>lab</summary>
        [JsonStringEnumMemberName("lab")]
        Lab,

        /// <summary>lch</summary>
        [JsonStringEnumMemberName("lch")]
        Lch,

        /// <summary>oklab</summary>
        [JsonStringEnumMemberName("oklab")]
        Oklab,

        /// <summary>oklch</summary>
        [JsonStringEnumMemberName("oklch")]
        Oklch,

        /// <summary>srgb</summary>
        [JsonStringEnumMemberName("srgb")]
        Srgb,

        /// <summary>srgb-linear</summary>
        [JsonStringEnumMemberName("srgb-linear")]
        SrgbLinear,

        /// <summary>xyz-d50</summary>
        [JsonStringEnumMemberName("xyz-d50")]
        XyzD50,

        /// <summary>xyz-d65</summary>
        [JsonStringEnumMemberName("xyz-d65")]
        XyzD65,
    }

    /// <summary>The [number | null, number | null, number | null] object.</summary>
    public sealed class ValuechangeEventDetailColorCoordsObject : JsObject
    {
        /// <summary>Accesses length.</summary>
        public Property<double> Length => Property<double>(name: "length");
    }

    /// <summary>The Color object.</summary>
    public sealed class ColorObject : JsObject
    {
        /// <summary>The space the channels are in.</summary>
        public Property<ValuechangeEventDetailColorSpaceChoice> Space => Property<ValuechangeEventDetailColorSpaceChoice>(name: "space");

        /// <summary>The three channels, in the order CSS writes them.</summary>
        public ValuechangeEventDetailColorCoordsObject Coords => LiveObject<ValuechangeEventDetailColorCoordsObject>(name: "coords");

        /// <summary>The three channels, in the order CSS writes them.</summary>
        public Property<ValuechangeEventDetailColorCoordsObject> CoordsReference => Property<ValuechangeEventDetailColorCoordsObject>(name: "coords");

        /// <summary>How opaque the color is, from 0 to 1.</summary>
        public Property<double> Alpha => Property<double>(name: "alpha");
    }

    /// <summary>The UiChangeDetail&lt;string, ColorPickerValueChangeDetails&gt; object.</summary>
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

        /// <summary>The new value as a color, in the picker's space, ready for `@ui-sdk/core/color`.</summary>
        public ColorObject Color => LiveObject<ColorObject>(name: "color");

        /// <summary>The new value as a color, in the picker's space, ready for `@ui-sdk/core/color`.</summary>
        public Property<ColorObject> ColorReference => Property<ColorObject>(name: "color");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailValueReasonChoice>))]
    public enum ValuechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiDetailedChangeEvent&lt;string, ColorPickerValueChangeDetails&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;string, ColorPickerValueCommitDetails&gt; object.</summary>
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

        /// <summary>The value as a color, in the picker's space.</summary>
        public ColorObject Color => LiveObject<ColorObject>(name: "color");

        /// <summary>The value as a color, in the picker's space.</summary>
        public Property<ColorObject> ColorReference => Property<ColorObject>(name: "color");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;string, ColorPickerValueCommitDetails&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-color-picker element.</summary>
public sealed partial class NativeWebColorPickerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker");

    internal NativeWebColorPickerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The value, as a CSS color, like `"#0ea5e9"` or `"oklch(0.62 0.19 259)"`. Pass it to control the picker.</summary>
    public NativeWebColorPickerMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value at first, when uncontrolled. A form reset returns to it.</summary>
    public NativeWebColorPickerMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>The space the parts edit in, which decides their channels: `"hsv"` has hue, saturation and brightness, `"hsl"` hue, saturation and lightness, `"srgb"` red, green and blue, `"oklch"` lightness, chroma and hue.</summary>
    public NativeWebColorPickerMarkup Space(NativeWebColorPickerSpaceOption value)
    {
        Markup.Set("space", value switch
        {
            NativeWebColorPickerSpaceOption.Hsv => "hsv",
            NativeWebColorPickerSpaceOption.Hsl => "hsl",
            NativeWebColorPickerSpaceOption.Srgb => "srgb",
            NativeWebColorPickerSpaceOption.Oklch => "oklch",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the value is written: `"hex"`, or a space in its CSS syntax, like `"oklch"`.</summary>
    public NativeWebColorPickerMarkup Format(NativeWebColorPickerFormatOption value)
    {
        Markup.Set("format", value switch
        {
            NativeWebColorPickerFormatOption.Hsl => "hsl",
            NativeWebColorPickerFormatOption.Srgb => "srgb",
            NativeWebColorPickerFormatOption.Oklch => "oklch",
            NativeWebColorPickerFormatOption.SrgbLinear => "srgb-linear",
            NativeWebColorPickerFormatOption.DisplayP3 => "display-p3",
            NativeWebColorPickerFormatOption.Hwb => "hwb",
            NativeWebColorPickerFormatOption.Lab => "lab",
            NativeWebColorPickerFormatOption.Lch => "lch",
            NativeWebColorPickerFormatOption.Oklab => "oklab",
            NativeWebColorPickerFormatOption.XyzD65 => "xyz-d65",
            NativeWebColorPickerFormatOption.XyzD50 => "xyz-d50",
            NativeWebColorPickerFormatOption.Hex => "hex",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The colors the value can hold. A drag can go past the edge, and the value is the closest color inside it; once the drag ends, the picker moves there too. `"p3"` allows wide-gamut screens' colors, and `false` any color.</summary>
    public NativeWebColorPickerMarkup Gamut(NativeWebColorPickerGamutOption value)
    {
        Markup.Set("gamut", value switch
        {
            NativeWebColorPickerGamutOption.False => "false",
            NativeWebColorPickerGamutOption.Srgb => "srgb",
            NativeWebColorPickerGamutOption.P3 => "p3",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Disables every part: they can't be focused or changed, and the value isn't submitted.</summary>
    public NativeWebColorPickerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps the parts focusable and the value submitted, but stops changes.</summary>
    public NativeWebColorPickerMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Marks it required, with `data-required`. A color picker always has a value, so it never blocks a form.</summary>
    public NativeWebColorPickerMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name the value submits under. Without one, the picker submits nothing.</summary>
    public NativeWebColorPickerMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when it isn't inside that form.</summary>
    public NativeWebColorPickerMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebColorPickerMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-color-picker-area in the documented composition.</summary>
    public NativeWebColorPickerMarkup Area(Action<NativeWebColorPickerAreaMarkup> configure)
    {
        var part = new NativeWebColorPickerAreaMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-color-picker-channel-input in the documented composition.</summary>
    public NativeWebColorPickerMarkup ChannelInput(Action<NativeWebColorPickerChannelInputMarkup> configure)
    {
        var part = new NativeWebColorPickerChannelInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-color-picker-eye-dropper in the documented composition.</summary>
    public NativeWebColorPickerMarkup EyeDropper(Action<NativeWebColorPickerEyeDropperMarkup> configure)
    {
        var part = new NativeWebColorPickerEyeDropperMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-color-picker-input in the documented composition.</summary>
    public NativeWebColorPickerMarkup Input(Action<NativeWebColorPickerInputMarkup> configure)
    {
        var part = new NativeWebColorPickerInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-color-picker-slider in the documented composition.</summary>
    public NativeWebColorPickerMarkup Slider(Action<NativeWebColorPickerSliderMarkup> configure)
    {
        var part = new NativeWebColorPickerSliderMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-color-picker-swatch in the documented composition.</summary>
    public NativeWebColorPickerMarkup Swatch(Action<NativeWebColorPickerSwatchMarkup> configure)
    {
        var part = new NativeWebColorPickerSwatchMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-color-picker-swatches in the documented composition.</summary>
    public NativeWebColorPickerMarkup Swatches(Action<NativeWebColorPickerSwatchesMarkup> configure)
    {
        var part = new NativeWebColorPickerSwatchesMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for space.</summary>
public enum NativeWebColorPickerSpaceOption
{
    /// <summary>hsv</summary>
    Hsv,
    /// <summary>hsl</summary>
    Hsl,
    /// <summary>srgb</summary>
    Srgb,
    /// <summary>oklch</summary>
    Oklch
}

/// <summary>Values for format.</summary>
public enum NativeWebColorPickerFormatOption
{
    /// <summary>hsl</summary>
    Hsl,
    /// <summary>srgb</summary>
    Srgb,
    /// <summary>oklch</summary>
    Oklch,
    /// <summary>srgb-linear</summary>
    SrgbLinear,
    /// <summary>display-p3</summary>
    DisplayP3,
    /// <summary>hwb</summary>
    Hwb,
    /// <summary>lab</summary>
    Lab,
    /// <summary>lch</summary>
    Lch,
    /// <summary>oklab</summary>
    Oklab,
    /// <summary>xyz-d65</summary>
    XyzD65,
    /// <summary>xyz-d50</summary>
    XyzD50,
    /// <summary>hex</summary>
    Hex
}

/// <summary>Values for gamut.</summary>
public enum NativeWebColorPickerGamutOption
{
    /// <summary>false</summary>
    False,
    /// <summary>srgb</summary>
    Srgb,
    /// <summary>p3</summary>
    P3
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerArea : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The channel across, left to right.</summary>
    public Property<XChoice?> X => Property<XChoice?>(name: "x");

    /// <summary>The channel up, bottom to top.</summary>
    public Property<XChoice?> Y => Property<XChoice?>(name: "y");

    /// <summary>The values UI SDK accepts for X.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<XChoice>))]
    public enum XChoice
    {
        /// <summary>alpha</summary>
        [JsonStringEnumMemberName("alpha")]
        Alpha,

        /// <summary>blue</summary>
        [JsonStringEnumMemberName("blue")]
        Blue,

        /// <summary>brightness</summary>
        [JsonStringEnumMemberName("brightness")]
        Brightness,

        /// <summary>chroma</summary>
        [JsonStringEnumMemberName("chroma")]
        Chroma,

        /// <summary>green</summary>
        [JsonStringEnumMemberName("green")]
        Green,

        /// <summary>hue</summary>
        [JsonStringEnumMemberName("hue")]
        Hue,

        /// <summary>lightness</summary>
        [JsonStringEnumMemberName("lightness")]
        Lightness,

        /// <summary>red</summary>
        [JsonStringEnumMemberName("red")]
        Red,

        /// <summary>saturation</summary>
        [JsonStringEnumMemberName("saturation")]
        Saturation,
    }
}

/// <summary>Builds the server-rendered ui-color-picker-area element.</summary>
public sealed partial class NativeWebColorPickerAreaMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-area");

    internal NativeWebColorPickerAreaMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerAreaMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerAreaMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerAreaMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The channel across, left to right.</summary>
    public NativeWebColorPickerAreaMarkup X(NativeWebColorPickerAreaXOption value)
    {
        Markup.Set("x", value switch
        {
            NativeWebColorPickerAreaXOption.Alpha => "alpha",
            NativeWebColorPickerAreaXOption.Hue => "hue",
            NativeWebColorPickerAreaXOption.Saturation => "saturation",
            NativeWebColorPickerAreaXOption.Brightness => "brightness",
            NativeWebColorPickerAreaXOption.Lightness => "lightness",
            NativeWebColorPickerAreaXOption.Chroma => "chroma",
            NativeWebColorPickerAreaXOption.Red => "red",
            NativeWebColorPickerAreaXOption.Green => "green",
            NativeWebColorPickerAreaXOption.Blue => "blue",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The channel up, bottom to top.</summary>
    public NativeWebColorPickerAreaMarkup Y(NativeWebColorPickerAreaYOption value)
    {
        Markup.Set("y", value switch
        {
            NativeWebColorPickerAreaYOption.Alpha => "alpha",
            NativeWebColorPickerAreaYOption.Hue => "hue",
            NativeWebColorPickerAreaYOption.Saturation => "saturation",
            NativeWebColorPickerAreaYOption.Brightness => "brightness",
            NativeWebColorPickerAreaYOption.Lightness => "lightness",
            NativeWebColorPickerAreaYOption.Chroma => "chroma",
            NativeWebColorPickerAreaYOption.Red => "red",
            NativeWebColorPickerAreaYOption.Green => "green",
            NativeWebColorPickerAreaYOption.Blue => "blue",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerAreaMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebColorPickerAreaMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-color-picker-area-canvas in the documented composition.</summary>
    public NativeWebColorPickerAreaMarkup AreaCanvas(Action<NativeWebColorPickerAreaCanvasMarkup> configure)
    {
        var part = new NativeWebColorPickerAreaCanvasMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-color-picker-area-thumb in the documented composition.</summary>
    public NativeWebColorPickerAreaMarkup AreaThumb(Action<NativeWebColorPickerAreaThumbMarkup> configure)
    {
        var part = new NativeWebColorPickerAreaThumbMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for x.</summary>
public enum NativeWebColorPickerAreaXOption
{
    /// <summary>alpha</summary>
    Alpha,
    /// <summary>hue</summary>
    Hue,
    /// <summary>saturation</summary>
    Saturation,
    /// <summary>brightness</summary>
    Brightness,
    /// <summary>lightness</summary>
    Lightness,
    /// <summary>chroma</summary>
    Chroma,
    /// <summary>red</summary>
    Red,
    /// <summary>green</summary>
    Green,
    /// <summary>blue</summary>
    Blue
}

/// <summary>Values for y.</summary>
public enum NativeWebColorPickerAreaYOption
{
    /// <summary>alpha</summary>
    Alpha,
    /// <summary>hue</summary>
    Hue,
    /// <summary>saturation</summary>
    Saturation,
    /// <summary>brightness</summary>
    Brightness,
    /// <summary>lightness</summary>
    Lightness,
    /// <summary>chroma</summary>
    Chroma,
    /// <summary>red</summary>
    Red,
    /// <summary>green</summary>
    Green,
    /// <summary>blue</summary>
    Blue
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerAreaCanvas : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-color-picker-area-canvas element.</summary>
public sealed partial class NativeWebColorPickerAreaCanvasMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-area-canvas");

    internal NativeWebColorPickerAreaCanvasMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerAreaCanvasMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerAreaCanvasMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerAreaCanvasMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerAreaCanvasMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerAreaThumb : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-color-picker-area-thumb element.</summary>
public sealed partial class NativeWebColorPickerAreaThumbMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-area-thumb");

    internal NativeWebColorPickerAreaThumbMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerAreaThumbMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerAreaThumbMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerAreaThumbMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerAreaThumbMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebColorPickerAreaThumbMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerChannelInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The channel the input edits, like `"hue"` or `"alpha"`.</summary>
    public Property<ChannelChoice?> Channel => Property<ChannelChoice?>(name: "channel");

    /// <summary>The values UI SDK accepts for Channel.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ChannelChoice>))]
    public enum ChannelChoice
    {
        /// <summary>alpha</summary>
        [JsonStringEnumMemberName("alpha")]
        Alpha,

        /// <summary>blue</summary>
        [JsonStringEnumMemberName("blue")]
        Blue,

        /// <summary>brightness</summary>
        [JsonStringEnumMemberName("brightness")]
        Brightness,

        /// <summary>chroma</summary>
        [JsonStringEnumMemberName("chroma")]
        Chroma,

        /// <summary>green</summary>
        [JsonStringEnumMemberName("green")]
        Green,

        /// <summary>hue</summary>
        [JsonStringEnumMemberName("hue")]
        Hue,

        /// <summary>lightness</summary>
        [JsonStringEnumMemberName("lightness")]
        Lightness,

        /// <summary>red</summary>
        [JsonStringEnumMemberName("red")]
        Red,

        /// <summary>saturation</summary>
        [JsonStringEnumMemberName("saturation")]
        Saturation,
    }
}

/// <summary>Builds the server-rendered ui-color-picker-channel-input element.</summary>
public sealed partial class NativeWebColorPickerChannelInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-channel-input");

    internal NativeWebColorPickerChannelInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerChannelInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerChannelInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerChannelInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The channel the input edits, like `"hue"` or `"alpha"`.</summary>
    public NativeWebColorPickerChannelInputMarkup Channel(NativeWebColorPickerChannelInputChannelOption value)
    {
        Markup.Set("channel", value switch
        {
            NativeWebColorPickerChannelInputChannelOption.Alpha => "alpha",
            NativeWebColorPickerChannelInputChannelOption.Hue => "hue",
            NativeWebColorPickerChannelInputChannelOption.Saturation => "saturation",
            NativeWebColorPickerChannelInputChannelOption.Brightness => "brightness",
            NativeWebColorPickerChannelInputChannelOption.Lightness => "lightness",
            NativeWebColorPickerChannelInputChannelOption.Chroma => "chroma",
            NativeWebColorPickerChannelInputChannelOption.Red => "red",
            NativeWebColorPickerChannelInputChannelOption.Green => "green",
            NativeWebColorPickerChannelInputChannelOption.Blue => "blue",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerChannelInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Values for channel.</summary>
public enum NativeWebColorPickerChannelInputChannelOption
{
    /// <summary>alpha</summary>
    Alpha,
    /// <summary>hue</summary>
    Hue,
    /// <summary>saturation</summary>
    Saturation,
    /// <summary>brightness</summary>
    Brightness,
    /// <summary>lightness</summary>
    Lightness,
    /// <summary>chroma</summary>
    Chroma,
    /// <summary>red</summary>
    Red,
    /// <summary>green</summary>
    Green,
    /// <summary>blue</summary>
    Blue
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerEyeDropper : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-color-picker-eye-dropper element.</summary>
public sealed partial class NativeWebColorPickerEyeDropperMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-eye-dropper");

    internal NativeWebColorPickerEyeDropperMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerEyeDropperMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerEyeDropperMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerEyeDropperMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerEyeDropperMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-color-picker-input element.</summary>
public sealed partial class NativeWebColorPickerInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-input");

    internal NativeWebColorPickerInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerSlider : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The channel the slider edits, like `"hue"` or `"alpha"`.</summary>
    public Property<ChannelChoice?> Channel => Property<ChannelChoice?>(name: "channel");

    /// <summary>The slider's axis. Vertical sliders grow upward.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>The values UI SDK accepts for Channel.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ChannelChoice>))]
    public enum ChannelChoice
    {
        /// <summary>alpha</summary>
        [JsonStringEnumMemberName("alpha")]
        Alpha,

        /// <summary>blue</summary>
        [JsonStringEnumMemberName("blue")]
        Blue,

        /// <summary>brightness</summary>
        [JsonStringEnumMemberName("brightness")]
        Brightness,

        /// <summary>chroma</summary>
        [JsonStringEnumMemberName("chroma")]
        Chroma,

        /// <summary>green</summary>
        [JsonStringEnumMemberName("green")]
        Green,

        /// <summary>hue</summary>
        [JsonStringEnumMemberName("hue")]
        Hue,

        /// <summary>lightness</summary>
        [JsonStringEnumMemberName("lightness")]
        Lightness,

        /// <summary>red</summary>
        [JsonStringEnumMemberName("red")]
        Red,

        /// <summary>saturation</summary>
        [JsonStringEnumMemberName("saturation")]
        Saturation,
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
}

/// <summary>Builds the server-rendered ui-color-picker-slider element.</summary>
public sealed partial class NativeWebColorPickerSliderMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-slider");

    internal NativeWebColorPickerSliderMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerSliderMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerSliderMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerSliderMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The channel the slider edits, like `"hue"` or `"alpha"`.</summary>
    public NativeWebColorPickerSliderMarkup Channel(NativeWebColorPickerSliderChannelOption value)
    {
        Markup.Set("channel", value switch
        {
            NativeWebColorPickerSliderChannelOption.Alpha => "alpha",
            NativeWebColorPickerSliderChannelOption.Hue => "hue",
            NativeWebColorPickerSliderChannelOption.Saturation => "saturation",
            NativeWebColorPickerSliderChannelOption.Brightness => "brightness",
            NativeWebColorPickerSliderChannelOption.Lightness => "lightness",
            NativeWebColorPickerSliderChannelOption.Chroma => "chroma",
            NativeWebColorPickerSliderChannelOption.Red => "red",
            NativeWebColorPickerSliderChannelOption.Green => "green",
            NativeWebColorPickerSliderChannelOption.Blue => "blue",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The slider's axis. Vertical sliders grow upward.</summary>
    public NativeWebColorPickerSliderMarkup Orientation(NativeWebColorPickerSliderOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebColorPickerSliderOrientationOption.Horizontal => "horizontal",
            NativeWebColorPickerSliderOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerSliderMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebColorPickerSliderMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-color-picker-slider-thumb in the documented composition.</summary>
    public NativeWebColorPickerSliderMarkup SliderThumb(Action<NativeWebColorPickerSliderThumbMarkup> configure)
    {
        var part = new NativeWebColorPickerSliderThumbMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for channel.</summary>
public enum NativeWebColorPickerSliderChannelOption
{
    /// <summary>alpha</summary>
    Alpha,
    /// <summary>hue</summary>
    Hue,
    /// <summary>saturation</summary>
    Saturation,
    /// <summary>brightness</summary>
    Brightness,
    /// <summary>lightness</summary>
    Lightness,
    /// <summary>chroma</summary>
    Chroma,
    /// <summary>red</summary>
    Red,
    /// <summary>green</summary>
    Green,
    /// <summary>blue</summary>
    Blue
}

/// <summary>Values for orientation.</summary>
public enum NativeWebColorPickerSliderOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerSliderThumb : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-color-picker-slider-thumb element.</summary>
public sealed partial class NativeWebColorPickerSliderThumbMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-slider-thumb");

    internal NativeWebColorPickerSliderThumbMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerSliderThumbMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerSliderThumbMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerSliderThumbMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerSliderThumbMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebColorPickerSliderThumbMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerSwatch : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-color-picker-swatch element.</summary>
public sealed partial class NativeWebColorPickerSwatchMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-swatch");

    internal NativeWebColorPickerSwatchMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerSwatchMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerSwatchMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerSwatchMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerSwatchMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebColorPickerSwatchMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerSwatchItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The color it picks, as any CSS color.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-color-picker-swatch-item element.</summary>
public sealed partial class NativeWebColorPickerSwatchItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-swatch-item");

    internal NativeWebColorPickerSwatchItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerSwatchItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerSwatchItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerSwatchItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The color it picks, as any CSS color.</summary>
    public NativeWebColorPickerSwatchItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerSwatchItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-color-picker&gt;`.</summary>
public sealed partial class NativeWebColorPickerSwatches : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-color-picker-swatches element.</summary>
public sealed partial class NativeWebColorPickerSwatchesMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-color-picker-swatches");

    internal NativeWebColorPickerSwatchesMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebColorPickerSwatchesMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebColorPickerSwatchesMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebColorPickerSwatchesMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-color-picker&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebColorPickerSwatchesMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebColorPickerSwatchesMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-color-picker-swatch-item in the documented composition.</summary>
    public NativeWebColorPickerSwatchesMarkup SwatchItem(Action<NativeWebColorPickerSwatchItemMarkup> configure)
    {
        var part = new NativeWebColorPickerSwatchItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}
