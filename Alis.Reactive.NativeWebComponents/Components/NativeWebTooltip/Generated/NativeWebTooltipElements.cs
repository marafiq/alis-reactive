using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Name a control or add a short hint on hover and keyboard focus.</summary>
public sealed partial class NativeWebTooltip : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger.</summary>
    public TooltipControllerObject Api => LiveObject<TooltipControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger.</summary>
    public ReadOnly<TooltipControllerObject> ApiReference => ReadOnly<TooltipControllerObject>(name: "api");

    /// <summary>Milliseconds before the tooltip closes once the pointer leaves the trigger and the tooltip.</summary>
    public Property<double?> CloseDelay => Property<double?>(name: "closeDelay");

    /// <summary>Whether pressing the trigger closes the tooltip. Set it to `false` to keep it open, like for a copy button whose tooltip turns into "Copied".</summary>
    public Property<bool> CloseOnPress => Property<bool>(name: "closeOnPress");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens, closes and inspects the tooltip from anywhere, and connects triggers outside it. Create one with `createTooltipController()`.</summary>
    public TooltipControllerObjectType Controller => LiveObject<TooltipControllerObjectType>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens, closes and inspects the tooltip from anywhere, and connects triggers outside it. Create one with `createTooltipController()`.</summary>
    public Property<TooltipControllerObjectType?> ControllerReference => Property<TooltipControllerObjectType?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the tooltip starts open, when uncontrolled.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>Milliseconds the pointer rests on the trigger before the tooltip opens. While another tooltip is open, or was a moment ago, the next one opens at once, without a provider.</summary>
    public Property<double?> Delay => Property<double?>(name: "delay");

    /// <summary>Stops the tooltip from opening. The trigger keeps working.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether the tooltip is open. Pass it to control the tooltip.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>The keyboard shortcut of what the trigger does, like `"mod+s"`, as a hint. A `TooltipShortcut` shows it, and the trigger gets `aria-keyshortcuts`. It doesn't bind the keys: the trigger's own `shortcut`, or `registerShortcut`, does.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");

    /// <summary>Whether pressing the trigger opens and closes the tooltip, so touch screens can show it too. For info buttons whose only job is the tip. The text is announced when a press opens it.</summary>
    public Property<bool> Toggleable => Property<bool>(name: "toggleable");

    /// <summary>Whether the tooltip names its trigger (`"label"`) or adds a description to it (`"description"`). By default it names a trigger that has no name of its own, like an icon button, and describes any other.</summary>
    public Property<TypeChoice?> Type => Property<TypeChoice?>(name: "type");

    /// <summary>Runs when the tooltip wants to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the tooltip has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when the payload the content shows changes: a trigger with another payload opens the tooltip, or takes the open tooltip over, which fires no `openchange`, and so does a controller's `open({ payload })` on the open tooltip. `event.preventDefault()` keeps the previous payload.</summary>
    public Event<PayloadChangeEventArgs> PayloadChange => Event<PayloadChangeEventArgs>("payloadchange");

    /// <summary>The values UI SDK accepts for ApiSetOpenOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetOpenOptionsReasonChoice>))]
    public enum ApiSetOpenOptionsReasonChoice
    {
        /// <summary>anchor-hidden</summary>
        [JsonStringEnumMemberName("anchor-hidden")]
        AnchorHidden,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>focus-out</summary>
        [JsonStringEnumMemberName("focus-out")]
        FocusOut,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>trigger-focus</summary>
        [JsonStringEnumMemberName("trigger-focus")]
        TriggerFocus,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>window-blur</summary>
        [JsonStringEnumMemberName("window-blur")]
        WindowBlur,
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

    /// <summary>The PopupChangeOptions&lt;TooltipOpenChangeReason&gt; object.</summary>
    public sealed class PopupChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiOpenResultReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenResultReasonChoice>))]
    public enum ApiOpenResultReasonChoice
    {
        /// <summary>anchor-hidden</summary>
        [JsonStringEnumMemberName("anchor-hidden")]
        AnchorHidden,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>focus-out</summary>
        [JsonStringEnumMemberName("focus-out")]
        FocusOut,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>trigger-focus</summary>
        [JsonStringEnumMemberName("trigger-focus")]
        TriggerFocus,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>unmount</summary>
        [JsonStringEnumMemberName("unmount")]
        Unmount,

        /// <summary>window-blur</summary>
        [JsonStringEnumMemberName("window-blur")]
        WindowBlur,
    }

    /// <summary>The values UI SDK accepts for ApiOpenResultSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenResultSourceChoice>))]
    public enum ApiOpenResultSourceChoice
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

    /// <summary>The PopupResult&lt;TooltipOpenChangeReason, string&gt; object.</summary>
    public sealed class PopupResultObject : JsObject
    {
        /// <summary>Why it closed, like `"escape-key"` or `"close-press"`. `"unmount"` when the component left the page while open, and `"imperative"` when the `signal` aborted.</summary>
        public Property<ApiOpenResultReasonChoice> Reason => Property<ApiOpenResultReasonChoice>(name: "reason");

        /// <summary>How the user closed it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` or `"programmatic"`.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>What closed it reported: a Close part's `value`, a form with `method="dialog"` reports its submitter's value, and `close({ returnValue })` passes its own, typed `Result`.</summary>
        public Property<string?> ReturnValue => Property<string?>(name: "returnValue", optional: true);
    }

    /// <summary>Data accepted by ApiOpenResult.</summary>
    public sealed record PopupResultData
    {
        /// <summary>Why it closed, like `"escape-key"` or `"close-press"`. `"unmount"` when the component left the page while open, and `"imperative"` when the `signal` aborted.</summary>
        [JsonPropertyName("reason")]
        public required ApiOpenResultReasonChoice Reason { get; init; }

        /// <summary>How the user closed it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` or `"programmatic"`.</summary>
        [JsonPropertyName("source")]
        public required ApiOpenResultSourceChoice Source { get; init; }

        /// <summary>What closed it reported: a Close part's `value`, a form with `method="dialog"` reports its submitter's value, and `close({ returnValue })` passes its own, typed `Result`.</summary>
        [JsonPropertyName("returnValue")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ReturnValue { get; init; }
    }

    /// <summary>The values UI SDK accepts for ApiOpenOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenOptionsReasonChoice>))]
    public enum ApiOpenOptionsReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>trigger-focus</summary>
        [JsonStringEnumMemberName("trigger-focus")]
        TriggerFocus,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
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

    /// <summary>The { x: number; y: number; width: number; height: number; } object.</summary>
    public sealed class ApiOpenOptionsAnchorVariantGetBoundingClientRectAnswerObject : JsObject
    {
        /// <summary>Accesses x.</summary>
        public Property<double> X => Property<double>(name: "x");

        /// <summary>Accesses y.</summary>
        public Property<double> Y => Property<double>(name: "y");

        /// <summary>Accesses width.</summary>
        public Property<double> Width => Property<double>(name: "width");

        /// <summary>Accesses height.</summary>
        public Property<double> Height => Property<double>(name: "height");
    }

    /// <summary>Data accepted by ApiOpenOptionsAnchorVariantGetBoundingClientRectAnswer.</summary>
    public sealed record ApiOpenOptionsAnchorVariantGetBoundingClientRectAnswerData
    {
        /// <summary>x</summary>
        [JsonPropertyName("x")]
        public required double X { get; init; }

        /// <summary>y</summary>
        [JsonPropertyName("y")]
        public required double Y { get; init; }

        /// <summary>width</summary>
        [JsonPropertyName("width")]
        public required double Width { get; init; }

        /// <summary>height</summary>
        [JsonPropertyName("height")]
        public required double Height { get; init; }
    }

    /// <summary>Arguments passed to getBoundingClientRect.</summary>
    public sealed class ApiOpenOptionsAnchorVariantGetBoundingClientRectArguments : JsObject
    {

    }

    /// <summary>The { getBoundingClientRect: () =&gt; { x: number; y: number; width: number; height: number; }; } object.</summary>
    public sealed class ApiOpenOptionsAnchorVariantGetBoundingClientRectObject : JsObject
    {
        /// <summary>Accesses getBoundingClientRect.</summary>
        public Callback<ApiOpenOptionsAnchorVariantGetBoundingClientRectArguments, ApiOpenOptionsAnchorVariantGetBoundingClientRectAnswerData> GetBoundingClientRect => Callback<ApiOpenOptionsAnchorVariantGetBoundingClientRectArguments, ApiOpenOptionsAnchorVariantGetBoundingClientRectAnswerData>(name: "getBoundingClientRect");
    }

    /// <summary>The { x: number; y: number; } object.</summary>
    public sealed class ApiOpenOptionsAnchorVariantXYObject : JsObject
    {
        /// <summary>Accesses x.</summary>
        public Property<double> X => Property<double>(name: "x");

        /// <summary>Accesses y.</summary>
        public Property<double> Y => Property<double>(name: "y");
    }

    /// <summary>Data accepted by ApiOpenOptionsAnchorVariant.</summary>
    public sealed record ApiOpenOptionsAnchorVariantXYData
    {
        /// <summary>x</summary>
        [JsonPropertyName("x")]
        public required double X { get; init; }

        /// <summary>y</summary>
        [JsonPropertyName("y")]
        public required double Y { get; init; }
    }

    /// <summary>The AbortSignal object.</summary>
    public sealed class AbortSignalObject : JsObject
    {

    }

    /// <summary>The PopupChangeOptions&lt;TooltipPayloadChangeReason&gt; &amp; { payload?: unknown; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } object.</summary>
    public sealed class ApiOpenOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiOpenOptionsReasonChoice?> Reason => Property<ApiOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Data for the content to render, like the row a menu acts on. Kept until the next open, so it stays put while the popup animates out. On an open popup it replaces the current payload, like another trigger taking it over, and an `anchor` passed with it moves the popup.</summary>
        public Property<TValue> Payload<TValue>() => Property<TValue>(name: "payload", optional: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public HTMLElementObject AnchorHTMLElementObject => LiveObject<HTMLElementObject>(name: "anchor", optional: true, nullable: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public Property<HTMLElementObject?> AnchorHTMLElementObjectReference => Property<HTMLElementObject?>(name: "anchor", optional: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public ApiOpenOptionsAnchorVariantGetBoundingClientRectObject AnchorApiOpenOptionsAnchorVariantGetBoundingClientRectObject => LiveObject<ApiOpenOptionsAnchorVariantGetBoundingClientRectObject>(name: "anchor", optional: true, nullable: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public Property<ApiOpenOptionsAnchorVariantGetBoundingClientRectObject?> AnchorApiOpenOptionsAnchorVariantGetBoundingClientRectObjectReference => Property<ApiOpenOptionsAnchorVariantGetBoundingClientRectObject?>(name: "anchor", optional: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public Property<ApiOpenOptionsAnchorVariantXYData?> AnchorValue => Property<ApiOpenOptionsAnchorVariantXYData?>(name: "anchor", optional: true);

        /// <summary>Closes the popup, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal", optional: true, nullable: true);

        /// <summary>Closes the popup, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public Property<AbortSignalObject?> SignalReference => Property<AbortSignalObject?>(name: "signal", optional: true);
    }

    /// <summary>The PopupChangeOptions&lt;TooltipOpenChangeReason&gt; &amp; { returnValue?: string | undefined; } object.</summary>
    public sealed class ApiCloseOptionsReasonEventReturnValueObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Accesses returnValue.</summary>
        public Property<string?> ReturnValue => Property<string?>(name: "returnValue", optional: true);
    }

    /// <summary>The TooltipController&lt;unknown&gt; object.</summary>
    public sealed class TooltipControllerObject : JsObject
    {
        /// <summary>Whether it's open. False as soon as it starts closing, while it still animates out.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes it. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes it. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<PopupChangeOptionsObject> @options) => Method<bool>([@open, (Arg<PopupChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly</summary>
        public MethodResult<PopupResultData> Open() => MethodAsync<PopupResultData>(name: "open");

        /// <summary>Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly</summary>
        public MethodResult<PopupResultData> Open(TypedSource<ApiOpenOptionsObject> @options) => MethodAsync<PopupResultData>([(Arg<ApiOpenOptionsObject>)@options], name: "open");

        /// <summary>Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<ApiCloseOptionsReasonEventReturnValueObject> @options) => Method<bool>([(Arg<ApiCloseOptionsReasonEventReturnValueObject>)@options], name: "close");

        /// <summary>Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle(TypedSource<PopupChangeOptionsObject> @options) => Method<bool>([(Arg<PopupChangeOptionsObject>)@options], name: "toggle");

        /// <summary>The payload of the last open, from a controller or the trigger that opened it.</summary>
        public MethodResult<TResult> GetPayload<TResult>() => Method<TResult>(name: "getPayload");

        /// <summary>Moves focus to the trigger that opened it last, or the first trigger.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The Element | DocumentFragment object.</summary>
    public sealed class ContainerObject : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id", optional: true);

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName", optional: true);

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute", optional: true);

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute", optional: true);
    }

    /// <summary>The PopupChangeOptions&lt;TooltipPayloadChangeReason&gt; &amp; { payload?: any; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } object.</summary>
    public sealed class ControllerOpenOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiOpenOptionsReasonChoice?> Reason => Property<ApiOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Data for the content to render, like the row a menu acts on. Kept until the next open, so it stays put while the popup animates out. On an open popup it replaces the current payload, like another trigger taking it over, and an `anchor` passed with it moves the popup.</summary>
        public Property<TValue> Payload<TValue>() => Property<TValue>(name: "payload", optional: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public HTMLElementObject AnchorHTMLElementObject => LiveObject<HTMLElementObject>(name: "anchor", optional: true, nullable: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public Property<HTMLElementObject?> AnchorHTMLElementObjectReference => Property<HTMLElementObject?>(name: "anchor", optional: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public ApiOpenOptionsAnchorVariantGetBoundingClientRectObject AnchorApiOpenOptionsAnchorVariantGetBoundingClientRectObject => LiveObject<ApiOpenOptionsAnchorVariantGetBoundingClientRectObject>(name: "anchor", optional: true, nullable: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public Property<ApiOpenOptionsAnchorVariantGetBoundingClientRectObject?> AnchorApiOpenOptionsAnchorVariantGetBoundingClientRectObjectReference => Property<ApiOpenOptionsAnchorVariantGetBoundingClientRectObject?>(name: "anchor", optional: true);

        /// <summary>Positions the popup against this instead of the trigger: an element, a point like `{ x, y }`, or anything with `getBoundingClientRect()`.</summary>
        public Property<ApiOpenOptionsAnchorVariantXYData?> AnchorValue => Property<ApiOpenOptionsAnchorVariantXYData?>(name: "anchor", optional: true);

        /// <summary>Closes the popup, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal", optional: true, nullable: true);

        /// <summary>Closes the popup, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public Property<AbortSignalObject?> SignalReference => Property<AbortSignalObject?>(name: "signal", optional: true);
    }

    /// <summary>The TooltipController&lt;any&gt; object.</summary>
    public sealed class TooltipControllerObjectType : JsObject
    {
        /// <summary>Whether it's open. False as soon as it starts closing, while it still animates out.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes it. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes it. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<PopupChangeOptionsObject> @options) => Method<bool>([@open, (Arg<PopupChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly</summary>
        public MethodResult<PopupResultData> Open() => MethodAsync<PopupResultData>(name: "open");

        /// <summary>Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly</summary>
        public MethodResult<PopupResultData> Open(TypedSource<ControllerOpenOptionsObject> @options) => MethodAsync<PopupResultData>([(Arg<ControllerOpenOptionsObject>)@options], name: "open");

        /// <summary>Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<ApiCloseOptionsReasonEventReturnValueObject> @options) => Method<bool>([(Arg<ApiCloseOptionsReasonEventReturnValueObject>)@options], name: "close");

        /// <summary>Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle(TypedSource<PopupChangeOptionsObject> @options) => Method<bool>([(Arg<PopupChangeOptionsObject>)@options], name: "toggle");

        /// <summary>The payload of the last open, from a controller or the trigger that opened it.</summary>
        public MethodResult<TResult> GetPayload<TResult>() => Method<TResult>(name: "getPayload");

        /// <summary>Moves focus to the trigger that opened it last, or the first trigger.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The values UI SDK accepts for Type.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TypeChoice>))]
    public enum TypeChoice
    {
        /// <summary>description</summary>
        [JsonStringEnumMemberName("description")]
        Description,

        /// <summary>label</summary>
        [JsonStringEnumMemberName("label")]
        Label,
    }

    /// <summary>The Event | PointerEvent | MouseEvent | FocusEvent | KeyboardEvent | SubmitEvent | TouchEvent object.</summary>
    public sealed class OpenchangeEventDetailEventObject : JsObject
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 9 more ... | { ...; }&gt; object.</summary>
    public sealed class OpenChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetOpenOptionsReasonChoice> Reason => Property<ApiSetOpenOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public OpenchangeEventDetailEventObject EventValue => LiveObject<OpenchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<OpenchangeEventDetailEventObject?> EventValueReference => Property<OpenchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The values UI SDK accepts for OpenchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<OpenchangeEventDetailValueReasonChoice>))]
    public enum OpenchangeEventDetailValueReasonChoice
    {
        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
    }

    /// <summary>The UiChangeEvent&lt;boolean, TooltipOpenChangeReason&gt; object.</summary>
    public sealed class OpenChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public OpenChangeDetail Detail => LiveObject<OpenChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<OpenChangeDetail> DetailReference => ReadOnly<OpenChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: boolean; } object.</summary>
    public sealed class OpenChangeCompleteDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>Data accepted by OpenchangecompleteEventDetail.</summary>
    public sealed record OpenchangecompleteEventDetailValueData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required bool Value { get; init; }
    }

    /// <summary>The UiOpenChangeCompleteEvent object.</summary>
    public sealed class OpenChangeCompleteEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public OpenChangeCompleteDetail Detail => LiveObject<OpenChangeCompleteDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<OpenChangeCompleteDetail> DetailReference => ReadOnly<OpenChangeCompleteDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The PointerEvent | MouseEvent | FocusEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class PayloadchangeEventDetailEventObject : JsObject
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

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The UiChangeDetail&lt;unknown, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class PayloadChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiOpenOptionsReasonChoice> Reason => Property<ApiOpenOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PayloadchangeEventDetailEventObject EventValue => LiveObject<PayloadchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PayloadchangeEventDetailEventObject?> EventValueReference => Property<PayloadchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;unknown, TooltipPayloadChangeReason&gt; object.</summary>
    public sealed class PayloadChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public PayloadChangeDetail Detail => LiveObject<PayloadChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<PayloadChangeDetail> DetailReference => ReadOnly<PayloadChangeDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-tooltip element.</summary>
public sealed partial class NativeWebTooltipMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tooltip");

    internal NativeWebTooltipMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTooltipMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTooltipMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTooltipMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebTooltipMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Whether the tooltip is open. Pass it to control the tooltip.</summary>
    public NativeWebTooltipMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the tooltip starts open, when uncontrolled.</summary>
    public NativeWebTooltipMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>Milliseconds the pointer rests on the trigger before the tooltip opens. While another tooltip is open, or was a moment ago, the next one opens at once, without a provider.</summary>
    public NativeWebTooltipMarkup Delay(double value)
    {
        Markup.Number("delay", value);
        return this;
    }

    /// <summary>Milliseconds before the tooltip closes once the pointer leaves the trigger and the tooltip.</summary>
    public NativeWebTooltipMarkup CloseDelay(double value)
    {
        Markup.Number("close-delay", value);
        return this;
    }

    /// <summary>Stops the tooltip from opening. The trigger keeps working.</summary>
    public NativeWebTooltipMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether pressing the trigger opens and closes the tooltip, so touch screens can show it too. For info buttons whose only job is the tip. The text is announced when a press opens it.</summary>
    public NativeWebTooltipMarkup Toggleable(bool value)
    {
        Markup.Boolean("toggleable", value);
        return this;
    }

    /// <summary>Whether pressing the trigger closes the tooltip. Set it to `false` to keep it open, like for a copy button whose tooltip turns into "Copied".</summary>
    public NativeWebTooltipMarkup CloseOnPress(bool value)
    {
        Markup.Boolean("close-on-press", value);
        return this;
    }

    /// <summary>Whether the tooltip names its trigger (`"label"`) or adds a description to it (`"description"`). By default it names a trigger that has no name of its own, like an icon button, and describes any other.</summary>
    public NativeWebTooltipMarkup Type(NativeWebTooltipTypeOption value)
    {
        Markup.Set("type", value switch
        {
            NativeWebTooltipTypeOption.Label => "label",
            NativeWebTooltipTypeOption.Description => "description",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The keyboard shortcut of what the trigger does, like `"mod+s"`, as a hint. A `TooltipShortcut` shows it, and the trigger gets `aria-keyshortcuts`. It doesn't bind the keys: the trigger's own `shortcut`, or `registerShortcut`, does.</summary>
    public NativeWebTooltipMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebTooltipMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-tooltip-content in the documented composition.</summary>
    public NativeWebTooltipMarkup Content(Action<NativeWebTooltipContentMarkup> configure)
    {
        var part = new NativeWebTooltipContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-tooltip-trigger in the documented composition.</summary>
    public NativeWebTooltipMarkup Trigger(Action<NativeWebTooltipTriggerMarkup> configure)
    {
        var part = new NativeWebTooltipTriggerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for type.</summary>
public enum NativeWebTooltipTypeOption
{
    /// <summary>label</summary>
    Label,
    /// <summary>description</summary>
    Description
}

/// <summary>Part of `&lt;ui-tooltip&gt;`.</summary>
public sealed partial class NativeWebTooltipArrow : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-tooltip-arrow element.</summary>
public sealed partial class NativeWebTooltipArrowMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tooltip-arrow");

    internal NativeWebTooltipArrowMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTooltipArrowMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTooltipArrowMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTooltipArrowMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-tooltip&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTooltipArrowMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTooltipArrowMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-tooltip&gt;`.</summary>
public sealed partial class NativeWebTooltipContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the tooltip lines up with the trigger along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<string?> Container => Property<string?>(name: "container");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the tooltip opens on.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the tooltip, in pixels.</summary>
    public Property<double?> SideOffset => Property<double?>(name: "sideOffset");

    /// <summary>The values UI SDK accepts for Align.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AlignChoice>))]
    public enum AlignChoice
    {
        /// <summary>center</summary>
        [JsonStringEnumMemberName("center")]
        Center,

        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,
    }

    /// <summary>The values UI SDK accepts for Side.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SideChoice>))]
    public enum SideChoice
    {
        /// <summary>bottom</summary>
        [JsonStringEnumMemberName("bottom")]
        Bottom,

        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,

        /// <summary>left</summary>
        [JsonStringEnumMemberName("left")]
        Left,

        /// <summary>right</summary>
        [JsonStringEnumMemberName("right")]
        Right,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,

        /// <summary>top</summary>
        [JsonStringEnumMemberName("top")]
        Top,
    }
}

/// <summary>Builds the server-rendered ui-tooltip-content element.</summary>
public sealed partial class NativeWebTooltipContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tooltip-content");

    internal NativeWebTooltipContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTooltipContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTooltipContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTooltipContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the tooltip opens on.</summary>
    public NativeWebTooltipContentMarkup Side(NativeWebTooltipContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebTooltipContentSideOption.Top => "top",
            NativeWebTooltipContentSideOption.Bottom => "bottom",
            NativeWebTooltipContentSideOption.Left => "left",
            NativeWebTooltipContentSideOption.Right => "right",
            NativeWebTooltipContentSideOption.Start => "start",
            NativeWebTooltipContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the tooltip lines up with the trigger along that side.</summary>
    public NativeWebTooltipContentMarkup Align(NativeWebTooltipContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebTooltipContentAlignOption.Center => "center",
            NativeWebTooltipContentAlignOption.Start => "start",
            NativeWebTooltipContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the tooltip, in pixels.</summary>
    public NativeWebTooltipContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels.</summary>
    public NativeWebTooltipContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebTooltipContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebTooltipContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebTooltipContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebTooltipContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-tooltip&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTooltipContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTooltipContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-tooltip-arrow in the documented composition.</summary>
    public NativeWebTooltipContentMarkup Arrow(Action<NativeWebTooltipArrowMarkup> configure)
    {
        var part = new NativeWebTooltipArrowMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-tooltip-shortcut in the documented composition.</summary>
    public NativeWebTooltipContentMarkup Shortcut(Action<NativeWebTooltipShortcutMarkup> configure)
    {
        var part = new NativeWebTooltipShortcutMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebTooltipContentSideOption
{
    /// <summary>top</summary>
    Top,
    /// <summary>bottom</summary>
    Bottom,
    /// <summary>left</summary>
    Left,
    /// <summary>right</summary>
    Right,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Values for align.</summary>
public enum NativeWebTooltipContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Shows the tooltip's shortcut, or its own `shortcut`, when it has no text of its own.</summary>
public sealed partial class NativeWebTooltipShortcut : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The keys to show, like `"mod+s"`. By default, the shortcut of its trigger or component.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");
}

/// <summary>Builds the server-rendered ui-tooltip-shortcut element.</summary>
public sealed partial class NativeWebTooltipShortcutMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tooltip-shortcut");

    internal NativeWebTooltipShortcutMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTooltipShortcutMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTooltipShortcutMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTooltipShortcutMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The keys to show, like `"mod+s"`. By default, the shortcut of its trigger or component.</summary>
    public NativeWebTooltipShortcutMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-tooltip&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTooltipShortcutMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTooltipShortcutMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>The trigger wraps the user's own button or link, so it stays one. Inside another component's trigger, like &lt;ui-menu-trigger&gt;, it's the button deepest in. With `for="tooltip-id"`, it shows that tooltip from anywhere on the page.</summary>
public sealed partial class NativeWebTooltipTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Data for the content to render when this trigger opens the tooltip, like the row it belongs to.</summary>
    public Property<TValue> Payload<TValue>() => Property<TValue>(name: "payload");
}

/// <summary>Builds the server-rendered ui-tooltip-trigger element.</summary>
public sealed partial class NativeWebTooltipTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-tooltip-trigger");

    internal NativeWebTooltipTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTooltipTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTooltipTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTooltipTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-tooltip&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTooltipTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
