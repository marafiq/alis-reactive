using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Edit or explore something beside its trigger.</summary>
public sealed partial class NativeWebPopover : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger.</summary>
    public PopoverControllerObject Api => LiveObject<PopoverControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger.</summary>
    public ReadOnly<PopoverControllerObject> ApiReference => ReadOnly<PopoverControllerObject>(name: "api");

    /// <summary>Milliseconds before the popover closes once the pointer leaves it and its trigger, with `openOnHover`.</summary>
    public Property<double?> CloseDelay => Property<double?>(name: "closeDelay");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens, closes and inspects the popover from anywhere, and connects triggers outside it. Create one with `createPopoverController()`.</summary>
    public PopoverControllerObjectType Controller => LiveObject<PopoverControllerObjectType>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens, closes and inspects the popover from anywhere, and connects triggers outside it. Create one with `createPopoverController()`.</summary>
    public Property<PopoverControllerObjectType?> ControllerReference => Property<PopoverControllerObjectType?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the popover starts open, when uncontrolled.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>Milliseconds the pointer rests on the trigger before the popover opens, with `openOnHover`.</summary>
    public Property<double?> Delay => Property<double?>(name: "delay");

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public Property<bool> Dismissible => Property<bool>(name: "dismissible");

    /// <summary>`false`: the rest of the page stays usable, and focus leaving the popover closes it. `true`: also traps focus, locks scroll and makes the rest of the page inert, and an outside press only closes the popover. `"trap-focus"`: traps focus but leaves the page scrollable and clickable.</summary>
    public Property<NativeWebChoice<ModalChoice, bool>?> Modal => Property<NativeWebChoice<ModalChoice, bool>?>(name: "modal");

    /// <summary>Whether the popover is open. Pass it to control the popover.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>Whether resting the pointer on the trigger opens the popover. Pressing the trigger still opens it, so keyboard and touch users can too.</summary>
    public Property<bool> OpenOnHover => Property<bool>(name: "openOnHover");

    /// <summary>How the popover presents. `"sheet"` slides it up from the bottom of the screen, where it can be swiped away, and `"auto"` does that on small touch screens. Decided each time it opens; the server renders `"popover"` for `"auto"`.</summary>
    public Property<PresentationChoice?> Presentation => Property<PresentationChoice?>(name: "presentation");

    /// <summary>Runs when `dismissible` refused a dismissal made on purpose: Escape, an outside press, back or a swipe. Focus or the window leaving is refused without it. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when the popover wants to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the popover has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when the payload the content shows changes: a trigger with another payload opens the popover, or takes the open popover over, which fires no `openchange`, and so does a controller's `open({ payload })` on the open popover. `event.preventDefault()` keeps the previous payload.</summary>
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

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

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

    /// <summary>The PopupChangeOptions&lt;PopoverOpenChangeReason&gt; object.</summary>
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

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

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

    /// <summary>The PopupResult&lt;PopoverOpenChangeReason, string&gt; object.</summary>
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

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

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

    /// <summary>The PopupChangeOptions&lt;PopoverPayloadChangeReason&gt; &amp; { payload?: unknown; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } object.</summary>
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

    /// <summary>The PopupChangeOptions&lt;PopoverOpenChangeReason&gt; &amp; { returnValue?: string | undefined; } object.</summary>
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

    /// <summary>The PopoverController&lt;unknown&gt; object.</summary>
    public sealed class PopoverControllerObject : JsObject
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

    /// <summary>The PopupChangeOptions&lt;PopoverPayloadChangeReason&gt; &amp; { payload?: any; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } object.</summary>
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

    /// <summary>The PopoverController&lt;any&gt; object.</summary>
    public sealed class PopoverControllerObjectType : JsObject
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

    /// <summary>The values UI SDK accepts for Modal.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModalChoice>))]
    public enum ModalChoice
    {
        /// <summary>trap-focus</summary>
        [JsonStringEnumMemberName("trap-focus")]
        TrapFocus,
    }

    /// <summary>The values UI SDK accepts for Presentation.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PresentationChoice>))]
    public enum PresentationChoice
    {
        /// <summary>auto</summary>
        [JsonStringEnumMemberName("auto")]
        Auto,

        /// <summary>popover</summary>
        [JsonStringEnumMemberName("popover")]
        Popover,

        /// <summary>sheet</summary>
        [JsonStringEnumMemberName("sheet")]
        Sheet,
    }

    /// <summary>The values UI SDK accepts for DismissattemptEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DismissattemptEventDetailReasonChoice>))]
    public enum DismissattemptEventDetailReasonChoice
    {
        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,
    }

    /// <summary>The Event | PointerEvent | MouseEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class DismissattemptEventDetailEventObject : JsObject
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

    /// <summary>The { reason: "outside-press"; event?: MouseEvent | undefined; } | { reason: "escape-key"; event?: KeyboardEvent | undefined; } | { reason: "back"; event?: Event | undefined; } | { ...; } object.</summary>
    public sealed class DismissAttemptDetail : JsObject
    {
        /// <summary>How the user tried to dismiss it, like `"escape-key"`.</summary>
        public Property<DismissattemptEventDetailReasonChoice> Reason => Property<DismissattemptEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it.</summary>
        public DismissattemptEventDetailEventObject EventValue => LiveObject<DismissattemptEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it.</summary>
        public Property<DismissattemptEventDetailEventObject?> EventValueReference => Property<DismissattemptEventDetailEventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for DismissattemptEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DismissattemptEventDetailValueReasonChoice>))]
    public enum DismissattemptEventDetailValueReasonChoice
    {
        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,
    }

    /// <summary>The UiDismissAttemptEvent&lt;PopoverDismissReason&gt; object.</summary>
    public sealed class DismissAttemptEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public DismissAttemptDetail Detail => LiveObject<DismissAttemptDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<DismissAttemptDetail> DetailReference => ReadOnly<DismissAttemptDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 10 more ... | { ...; }&gt; object.</summary>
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

    /// <summary>The UiChangeEvent&lt;boolean, PopoverOpenChangeReason&gt; object.</summary>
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

    /// <summary>The PointerEvent | MouseEvent | KeyboardEvent | TouchEvent object.</summary>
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

    /// <summary>The UiChangeEvent&lt;unknown, PopoverPayloadChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-popover element.</summary>
public sealed partial class NativeWebPopoverMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-popover");

    internal NativeWebPopoverMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPopoverMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPopoverMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPopoverMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebPopoverMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Whether the popover is open. Pass it to control the popover.</summary>
    public NativeWebPopoverMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the popover starts open, when uncontrolled.</summary>
    public NativeWebPopoverMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>`false`: the rest of the page stays usable, and focus leaving the popover closes it. `true`: also traps focus, locks scroll and makes the rest of the page inert, and an outside press only closes the popover. `"trap-focus"`: traps focus but leaves the page scrollable and clickable.</summary>
    public NativeWebPopoverMarkup Modal(bool value)
    {
        Markup.Boolean("modal", value);
        return this;
    }

    /// <summary>`false`: the rest of the page stays usable, and focus leaving the popover closes it. `true`: also traps focus, locks scroll and makes the rest of the page inert, and an outside press only closes the popover. `"trap-focus"`: traps focus but leaves the page scrollable and clickable.</summary>
    public NativeWebPopoverMarkup Modal(NativeWebPopoverModalOption value)
    {
        Markup.Set("modal", value switch
        {
            NativeWebPopoverModalOption.TrapFocus => "trap-focus",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether resting the pointer on the trigger opens the popover. Pressing the trigger still opens it, so keyboard and touch users can too.</summary>
    public NativeWebPopoverMarkup OpenOnHover(bool value)
    {
        Markup.Boolean("open-on-hover", value);
        return this;
    }

    /// <summary>Milliseconds the pointer rests on the trigger before the popover opens, with `openOnHover`.</summary>
    public NativeWebPopoverMarkup Delay(double value)
    {
        Markup.Number("delay", value);
        return this;
    }

    /// <summary>Milliseconds before the popover closes once the pointer leaves it and its trigger, with `openOnHover`.</summary>
    public NativeWebPopoverMarkup CloseDelay(double value)
    {
        Markup.Number("close-delay", value);
        return this;
    }

    /// <summary>How the popover presents. `"sheet"` slides it up from the bottom of the screen, where it can be swiped away, and `"auto"` does that on small touch screens. Decided each time it opens; the server renders `"popover"` for `"auto"`.</summary>
    public NativeWebPopoverMarkup Presentation(NativeWebPopoverPresentationOption value)
    {
        Markup.Set("presentation", value switch
        {
            NativeWebPopoverPresentationOption.Popover => "popover",
            NativeWebPopoverPresentationOption.Sheet => "sheet",
            NativeWebPopoverPresentationOption.Auto => "auto",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public NativeWebPopoverMarkup Dismissible(bool value)
    {
        Markup.Boolean("dismissible", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebPopoverMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-popover-content in the documented composition.</summary>
    public NativeWebPopoverMarkup Content(Action<NativeWebPopoverContentMarkup> configure)
    {
        var part = new NativeWebPopoverContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-popover-trigger in the documented composition.</summary>
    public NativeWebPopoverMarkup Trigger(Action<NativeWebPopoverTriggerMarkup> configure)
    {
        var part = new NativeWebPopoverTriggerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for modal.</summary>
public enum NativeWebPopoverModalOption
{
    /// <summary>trap-focus</summary>
    TrapFocus
}

/// <summary>Values for presentation.</summary>
public enum NativeWebPopoverPresentationOption
{
    /// <summary>popover</summary>
    Popover,
    /// <summary>sheet</summary>
    Sheet,
    /// <summary>auto</summary>
    Auto
}

/// <summary>Part of `&lt;ui-popover&gt;`.</summary>
public sealed partial class NativeWebPopoverArrow : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-popover-arrow element.</summary>
public sealed partial class NativeWebPopoverArrowMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-popover-arrow");

    internal NativeWebPopoverArrowMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPopoverArrowMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPopoverArrowMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPopoverArrowMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-popover&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPopoverArrowMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebPopoverArrowMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-popover&gt;`.</summary>
public sealed partial class NativeWebPopoverClose : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-popover-close element.</summary>
public sealed partial class NativeWebPopoverCloseMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-popover-close");

    internal NativeWebPopoverCloseMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPopoverCloseMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPopoverCloseMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPopoverCloseMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-popover&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPopoverCloseMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-popover&gt;`.</summary>
public sealed partial class NativeWebPopoverContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the popover lines up with the trigger along that side.</summary>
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

    /// <summary>Where focus goes when the popover closes while focus is inside it.</summary>
    public Property<FinalFocusChoice?> FinalFocusAsChoice => Property<FinalFocusChoice?>(name: "finalFocus");

    /// <summary>Where focus goes when the popover closes while focus is inside it.</summary>
    public HTMLElementObject FinalFocusHTMLElementObject => LiveObject<HTMLElementObject>(name: "finalFocus", nullable: true);

    /// <summary>Where focus goes when the popover closes while focus is inside it.</summary>
    public Property<HTMLElementObject?> FinalFocusHTMLElementObjectReference => Property<HTMLElementObject?>(name: "finalFocus");

    /// <summary>Where focus goes when the popover closes while focus is inside it.</summary>
    public Property<string?> FinalFocusText => Property<string?>(name: "finalFocus");

    /// <summary>Where focus goes when the popover closes while focus is inside it.</summary>
    public Callback<FinalFocusCallbackArguments, HTMLElementObject?> FinalFocusCallback => Callback<FinalFocusCallbackArguments, HTMLElementObject?>(name: "finalFocus");

    /// <summary>Where focus goes when the popover opens. Opening on hover never moves focus, and opening with touch focuses the popover itself so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public Property<InitialFocusChoice?> InitialFocusAsChoice => Property<InitialFocusChoice?>(name: "initialFocus");

    /// <summary>Where focus goes when the popover opens. Opening on hover never moves focus, and opening with touch focuses the popover itself so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public HTMLElementObject InitialFocusHTMLElementObject => LiveObject<HTMLElementObject>(name: "initialFocus", nullable: true);

    /// <summary>Where focus goes when the popover opens. Opening on hover never moves focus, and opening with touch focuses the popover itself so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public Property<HTMLElementObject?> InitialFocusHTMLElementObjectReference => Property<HTMLElementObject?>(name: "initialFocus");

    /// <summary>Where focus goes when the popover opens. Opening on hover never moves focus, and opening with touch focuses the popover itself so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public Property<string?> InitialFocusText => Property<string?>(name: "initialFocus");

    /// <summary>Where focus goes when the popover opens. Opening on hover never moves focus, and opening with touch focuses the popover itself so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public Callback<InitialFocusCallbackArguments, HTMLElementObject?> InitialFocusCallback => Callback<InitialFocusCallbackArguments, HTMLElementObject?>(name: "initialFocus");

    /// <summary>Renders the popover where it is in the page instead of above it, inside its parent's layout and stacking, and leaves placing it to your CSS: `side`, `align` and the offsets don't apply.</summary>
    public Property<bool> Inline => Property<bool>(name: "inline");

    /// <summary>Whether the popover stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the popover opens on.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the popover, in pixels.</summary>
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

    /// <summary>The values UI SDK accepts for FinalFocus.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FinalFocusChoice>))]
    public enum FinalFocusChoice
    {
        /// <summary>none</summary>
        [JsonStringEnumMemberName("none")]
        None,

        /// <summary>trigger</summary>
        [JsonStringEnumMemberName("trigger")]
        Trigger,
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

    /// <summary>Arguments passed to finalFocus.</summary>
    public sealed class FinalFocusCallbackArguments : JsObject
    {

    }

    /// <summary>The values UI SDK accepts for InitialFocus.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<InitialFocusChoice>))]
    public enum InitialFocusChoice
    {
        /// <summary>auto</summary>
        [JsonStringEnumMemberName("auto")]
        Auto,

        /// <summary>content</summary>
        [JsonStringEnumMemberName("content")]
        Content,

        /// <summary>none</summary>
        [JsonStringEnumMemberName("none")]
        None,
    }

    /// <summary>Arguments passed to initialFocus.</summary>
    public sealed class InitialFocusCallbackArguments : JsObject
    {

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

/// <summary>Builds the server-rendered ui-popover-content element.</summary>
public sealed partial class NativeWebPopoverContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-popover-content");

    internal NativeWebPopoverContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPopoverContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPopoverContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPopoverContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the popover opens on.</summary>
    public NativeWebPopoverContentMarkup Side(NativeWebPopoverContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebPopoverContentSideOption.Top => "top",
            NativeWebPopoverContentSideOption.Bottom => "bottom",
            NativeWebPopoverContentSideOption.Left => "left",
            NativeWebPopoverContentSideOption.Right => "right",
            NativeWebPopoverContentSideOption.Start => "start",
            NativeWebPopoverContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the popover lines up with the trigger along that side.</summary>
    public NativeWebPopoverContentMarkup Align(NativeWebPopoverContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebPopoverContentAlignOption.Center => "center",
            NativeWebPopoverContentAlignOption.Start => "start",
            NativeWebPopoverContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the popover, in pixels.</summary>
    public NativeWebPopoverContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels.</summary>
    public NativeWebPopoverContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebPopoverContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebPopoverContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebPopoverContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebPopoverContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Where focus goes when the popover opens. Opening on hover never moves focus, and opening with touch focuses the popover itself so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public NativeWebPopoverContentMarkup InitialFocus(string value)
    {
        Markup.Set("initial-focus", value);
        return this;
    }

    /// <summary>Where focus goes when the popover closes while focus is inside it.</summary>
    public NativeWebPopoverContentMarkup FinalFocus(string value)
    {
        Markup.Set("final-focus", value);
        return this;
    }

    /// <summary>Whether the popover stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public NativeWebPopoverContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>Renders the popover where it is in the page instead of above it, inside its parent's layout and stacking, and leaves placing it to your CSS: `side`, `align` and the offsets don't apply.</summary>
    public NativeWebPopoverContentMarkup Inline(bool value)
    {
        Markup.Boolean("inline", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-popover&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPopoverContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebPopoverContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-popover-arrow in the documented composition.</summary>
    public NativeWebPopoverContentMarkup Arrow(Action<NativeWebPopoverArrowMarkup> configure)
    {
        var part = new NativeWebPopoverArrowMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-popover-close in the documented composition.</summary>
    public NativeWebPopoverContentMarkup Close(Action<NativeWebPopoverCloseMarkup> configure)
    {
        var part = new NativeWebPopoverCloseMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-popover-description in the documented composition.</summary>
    public NativeWebPopoverContentMarkup Description(Action<NativeWebPopoverDescriptionMarkup> configure)
    {
        var part = new NativeWebPopoverDescriptionMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-popover-title in the documented composition.</summary>
    public NativeWebPopoverContentMarkup Title(Action<NativeWebPopoverTitleMarkup> configure)
    {
        var part = new NativeWebPopoverTitleMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebPopoverContentSideOption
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
public enum NativeWebPopoverContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-popover&gt;`.</summary>
public sealed partial class NativeWebPopoverDescription : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-popover-description element.</summary>
public sealed partial class NativeWebPopoverDescriptionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-popover-description");

    internal NativeWebPopoverDescriptionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPopoverDescriptionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPopoverDescriptionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPopoverDescriptionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-popover&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPopoverDescriptionMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebPopoverDescriptionMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Shows the shortcut of the trigger it's in, or its own `shortcut`, when it has no text of its own.</summary>
public sealed partial class NativeWebPopoverShortcut : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The keys to show, like `"mod+s"`. By default, the shortcut of its trigger or component.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");
}

/// <summary>Builds the server-rendered ui-popover-shortcut element.</summary>
public sealed partial class NativeWebPopoverShortcutMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-popover-shortcut");

    internal NativeWebPopoverShortcutMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPopoverShortcutMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPopoverShortcutMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPopoverShortcutMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The keys to show, like `"mod+s"`. By default, the shortcut of its trigger or component.</summary>
    public NativeWebPopoverShortcutMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-popover&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPopoverShortcutMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebPopoverShortcutMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-popover&gt;`.</summary>
public sealed partial class NativeWebPopoverTitle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-popover-title element.</summary>
public sealed partial class NativeWebPopoverTitleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-popover-title");

    internal NativeWebPopoverTitleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPopoverTitleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPopoverTitleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPopoverTitleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-popover&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPopoverTitleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebPopoverTitleMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>With `for="popover-id"`, it opens that popover from anywhere on the page.</summary>
public sealed partial class NativeWebPopoverTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the trigger from opening the popover. A native button can't be focused or pressed, unless `focusableWhenDisabled` is set.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Keeps a disabled trigger in the tab order with `aria-disabled` instead of the native attribute, so it can host a tooltip that says why. Presses still do nothing.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");

    /// <summary>Data for the content to render when this trigger opens the popover, like the row it belongs to.</summary>
    public Property<TValue> Payload<TValue>() => Property<TValue>(name: "payload");

    /// <summary>A keyboard shortcut that presses the trigger, like `"mod+i"`. `mod` is Command on Apple platforms and Control elsewhere. Sets `aria-keyshortcuts`.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");
}

/// <summary>Builds the server-rendered ui-popover-trigger element.</summary>
public sealed partial class NativeWebPopoverTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-popover-trigger");

    internal NativeWebPopoverTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPopoverTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPopoverTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPopoverTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops the trigger from opening the popover. A native button can't be focused or pressed, unless `focusableWhenDisabled` is set.</summary>
    public NativeWebPopoverTriggerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps a disabled trigger in the tab order with `aria-disabled` instead of the native attribute, so it can host a tooltip that says why. Presses still do nothing.</summary>
    public NativeWebPopoverTriggerMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>A keyboard shortcut that presses the trigger, like `"mod+i"`. `mod` is Command on Apple platforms and Control elsewhere. Sets `aria-keyshortcuts`.</summary>
    public NativeWebPopoverTriggerMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-popover&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebPopoverTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
