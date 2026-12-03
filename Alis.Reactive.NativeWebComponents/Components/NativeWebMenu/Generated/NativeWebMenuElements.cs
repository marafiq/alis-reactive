using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Choose actions and settings from a button or a context menu.</summary>
public sealed partial class NativeWebMenu : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger.</summary>
    public MenuControllerObject Api => LiveObject<MenuControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger.</summary>
    public ReadOnly<MenuControllerObject> ApiReference => ReadOnly<MenuControllerObject>(name: "api");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens, closes and inspects the menu from anywhere, and connects triggers outside it. Create one with `createMenuController()`.</summary>
    public MenuControllerObjectType Controller => LiveObject<MenuControllerObjectType>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens, closes and inspects the menu from anywhere, and connects triggers outside it. Create one with `createMenuController()`.</summary>
    public Property<MenuControllerObjectType?> ControllerReference => Property<MenuControllerObjectType?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the menu starts open, when uncontrolled.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>Milliseconds the pointer rests on a submenu trigger before its submenu opens.</summary>
    public Property<double?> Delay => Property<double?>(name: "delay");

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public Property<bool> Dismissible => Property<bool>(name: "dismissible");

    /// <summary>Whether a data menu runs its items' shortcuts while closed.</summary>
    public Property<bool> ItemShortcuts => Property<bool>(name: "itemShortcuts");

    /// <summary>The menu as data. Renders the content for you.</summary>
    public Property<MenuDataList?> Items => Property<MenuDataList?>(name: "items", optional: true);

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>`"pointer"`: an outside press only closes the menu. `true`: also locks scroll, traps focus and makes the rest of the page inert. `false`: outside presses reach what they hit.</summary>
    public Property<NativeWebChoice<ModalChoice, bool>?> Modal => Property<NativeWebChoice<ModalChoice, bool>?>(name: "modal");

    /// <summary>Whether the menu is open. Pass it to control the menu.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>What screen readers hear once an item has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>How the menu presents. `"sheet"` slides it up from the bottom of the screen, where it can be swiped away and submenus open in its place, and `"auto"` does that on small touch screens. Decided each time it opens; the server renders `"popover"` for `"auto"`. A context menu and a menu in a menubar are always popovers.</summary>
    public Property<PresentationChoice?> Presentation => Property<PresentationChoice?>(name: "presentation");

    /// <summary>Runs for every plain item, including items in submenus, with the item's value. Return a Promise to mark the item pending until it settles: it gets `data-pending`, `aria-busy` and `aria-disabled`, the menu stays open, and choosing it again waits. It closes once the Promise resolves, and a rejection keeps it open with the reason in the item's `error` state until the next try.</summary>
    public Event<ActionEventArgs> Action => Event<ActionEventArgs>("action");

    /// <summary>Fires on checkedchange.</summary>
    public Event<CheckedChangeEventArgs> CheckedChange => Event<CheckedChangeEventArgs>("checkedchange");

    /// <summary>Runs when `dismissible` refused a dismissal made on purpose: Escape, an outside press, back or a swipe. Focus or the window leaving is refused without it. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when the menu wants to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the menu has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when the payload the content shows changes: a trigger or context area with another payload opens the menu, or takes the open menu over, which fires no `openchange`, and so does a controller's `open({ payload })` on the open menu. `event.preventDefault()` keeps the previous payload.</summary>
    public Event<PayloadChangeEventArgs> PayloadChange => Event<PayloadChangeEventArgs>("payloadchange");

    /// <summary>Fires on valuechange.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>parent-close</summary>
        [JsonStringEnumMemberName("parent-close")]
        ParentClose,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>submenu-switch</summary>
        [JsonStringEnumMemberName("submenu-switch")]
        SubmenuSwitch,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>trigger-release</summary>
        [JsonStringEnumMemberName("trigger-release")]
        TriggerRelease,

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

    /// <summary>The PopupChangeOptions&lt;MenuOpenChangeReason&gt; object.</summary>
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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>parent-close</summary>
        [JsonStringEnumMemberName("parent-close")]
        ParentClose,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>submenu-switch</summary>
        [JsonStringEnumMemberName("submenu-switch")]
        SubmenuSwitch,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>trigger-release</summary>
        [JsonStringEnumMemberName("trigger-release")]
        TriggerRelease,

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

    /// <summary>The PopupResult&lt;MenuOpenChangeReason, string&gt; object.</summary>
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

    /// <summary>The values UI SDK accepts for ApiOpenOptionsFocus.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenOptionsFocusChoice>))]
    public enum ApiOpenOptionsFocusChoice
    {
        /// <summary>first</summary>
        [JsonStringEnumMemberName("first")]
        First,

        /// <summary>last</summary>
        [JsonStringEnumMemberName("last")]
        Last,

        /// <summary>none</summary>
        [JsonStringEnumMemberName("none")]
        None,

        /// <summary>popup</summary>
        [JsonStringEnumMemberName("popup")]
        Popup,
    }

    /// <summary>The PopupChangeOptions&lt;MenuPayloadChangeReason&gt; &amp; { payload?: unknown; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } &amp; MenuOpenOptions object.</summary>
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

        /// <summary>Where focus goes once it opens: the first or last item, the menu itself, or nowhere.</summary>
        public Property<ApiOpenOptionsFocusChoice?> Focus => Property<ApiOpenOptionsFocusChoice?>(name: "focus", optional: true);
    }

    /// <summary>The PopupChangeOptions&lt;MenuOpenChangeReason&gt; &amp; { returnValue?: string | undefined; } object.</summary>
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

    /// <summary>The MenuController&lt;unknown&gt; object.</summary>
    public sealed class MenuControllerObject : JsObject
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

    /// <summary>The PopupChangeOptions&lt;MenuPayloadChangeReason&gt; &amp; { payload?: any; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } &amp; MenuOpenOptions object.</summary>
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

        /// <summary>Where focus goes once it opens: the first or last item, the menu itself, or nowhere.</summary>
        public Property<ApiOpenOptionsFocusChoice?> Focus => Property<ApiOpenOptionsFocusChoice?>(name: "focus", optional: true);
    }

    /// <summary>The MenuController&lt;any&gt; object.</summary>
    public sealed class MenuControllerObjectType : JsObject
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

    /// <summary>The values UI SDK accepts for ItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ItemsEntryValueTypeChoice>))]
    public enum ItemsEntryValueTypeChoice
    {
        /// <summary>item</summary>
        [JsonStringEnumMemberName("item")]
        Item,
    }

    /// <summary>Data accepted by ItemsEntryValue.</summary>
    public sealed record ItemsEntryValueData
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }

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

        /// <summary>type</summary>
        [JsonPropertyName("type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ItemsEntryValueTypeChoice? Type { get; init; }

        /// <summary>closeOnSelect</summary>
        [JsonPropertyName("closeOnSelect")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? CloseOnSelect { get; init; }

        /// <summary>shortcut</summary>
        [JsonPropertyName("shortcut")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Shortcut { get; init; }

        /// <summary>destructive</summary>
        [JsonPropertyName("destructive")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Destructive { get; init; }
    }

    /// <summary>The values UI SDK accepts for ItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ItemsEntryValueTypeChoiceType>))]
    public enum ItemsEntryValueTypeChoiceType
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
        public required ItemsEntryValueTypeChoiceType Type { get; init; }
    }

    /// <summary>The values UI SDK accepts for ItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ItemsEntryValueTypeChoiceTypeType>))]
    public enum ItemsEntryValueTypeChoiceTypeType
    {
        /// <summary>group</summary>
        [JsonStringEnumMemberName("group")]
        Group,
    }

    /// <summary>Data accepted by ItemsEntryValue.</summary>
    public sealed record ItemsEntryValueGroupData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required ItemsEntryValueTypeChoiceTypeType Type { get; init; }

        /// <summary>label</summary>
        [JsonPropertyName("label")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Label { get; init; }

        /// <summary>items</summary>
        [JsonPropertyName("items")]
        public required MenuDataList Items { get; init; }
    }

    /// <summary>The values UI SDK accepts for ItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ItemsEntryValueTypeChoiceTypeTypeType>))]
    public enum ItemsEntryValueTypeChoiceTypeTypeType
    {
        /// <summary>checkbox</summary>
        [JsonStringEnumMemberName("checkbox")]
        Checkbox,
    }

    /// <summary>Data accepted by ItemsEntryValue.</summary>
    public sealed record ItemsEntryValueCheckboxData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required ItemsEntryValueTypeChoiceTypeTypeType Type { get; init; }

        /// <summary>closeOnSelect</summary>
        [JsonPropertyName("closeOnSelect")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? CloseOnSelect { get; init; }

        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }

        /// <summary>label</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }

        /// <summary>checked</summary>
        [JsonPropertyName("checked")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Checked { get; init; }

        /// <summary>defaultChecked</summary>
        [JsonPropertyName("defaultChecked")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? DefaultChecked { get; init; }

        /// <summary>disabled</summary>
        [JsonPropertyName("disabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Disabled { get; init; }
    }

    /// <summary>The values UI SDK accepts for ItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ItemsEntryValueTypeChoiceTypeTypeTypeType>))]
    public enum ItemsEntryValueTypeChoiceTypeTypeTypeType
    {
        /// <summary>radio-group</summary>
        [JsonStringEnumMemberName("radio-group")]
        RadioGroup,
    }

    /// <summary>Data accepted by ItemsEntryValueItemsEntry.</summary>
    public sealed record ItemsEntryValueItemsEntryValueLabelDisabledData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }

        /// <summary>label</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }

        /// <summary>disabled</summary>
        [JsonPropertyName("disabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Disabled { get; init; }
    }

    /// <summary>Data accepted by ItemsEntryValue.</summary>
    public sealed record ItemsEntryValueRadioGroupData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required ItemsEntryValueTypeChoiceTypeTypeTypeType Type { get; init; }

        /// <summary>name</summary>
        [JsonPropertyName("name")]
        public required string Name { get; init; }

        /// <summary>label</summary>
        [JsonPropertyName("label")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Label { get; init; }

        /// <summary>value</summary>
        [JsonPropertyName("value")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Value { get; init; }

        /// <summary>defaultValue</summary>
        [JsonPropertyName("defaultValue")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? DefaultValue { get; init; }

        /// <summary>items</summary>
        [JsonPropertyName("items")]
        public required ItemsEntryValueItemsEntryValueLabelDisabledData[] Items { get; init; }
    }

    /// <summary>The values UI SDK accepts for ItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ItemsEntryValueTypeChoiceTypeTypeTypeTypeType>))]
    public enum ItemsEntryValueTypeChoiceTypeTypeTypeTypeType
    {
        /// <summary>submenu</summary>
        [JsonStringEnumMemberName("submenu")]
        Submenu,
    }

    /// <summary>Data accepted by ItemsEntryValue.</summary>
    public sealed record ItemsEntryValueSubmenuData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required ItemsEntryValueTypeChoiceTypeTypeTypeTypeType Type { get; init; }

        /// <summary>label</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }

        /// <summary>items</summary>
        [JsonPropertyName("items")]
        public required MenuDataList Items { get; init; }

        /// <summary>disabled</summary>
        [JsonPropertyName("disabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Disabled { get; init; }
    }

    /// <summary>Items accepted by MenuData.</summary>
    public sealed class MenuDataList : System.Collections.Generic.List<NativeWebChoice<string, NativeWebChoice<ItemsEntryValueData, NativeWebChoice<ListSeparatorData, NativeWebChoice<ItemsEntryValueGroupData, NativeWebChoice<ItemsEntryValueCheckboxData, NativeWebChoice<ItemsEntryValueRadioGroupData, ItemsEntryValueSubmenuData>>>>>>>
    {
    }

    /// <summary>The values UI SDK accepts for Modal.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModalChoice>))]
    public enum ModalChoice
    {
        /// <summary>pointer</summary>
        [JsonStringEnumMemberName("pointer")]
        Pointer,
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

    /// <summary>The { value: string; event?: Event | undefined; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; } object.</summary>
    public sealed class ActionDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>Accesses event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Accesses event.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The CustomEvent&lt;{ value: string; event?: Event | undefined; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; }&gt; object.</summary>
    public sealed class ActionEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ActionDetail Detail => LiveObject<ActionDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ActionDetail> DetailReference => ReadOnly<ActionDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiDetailedChangeEvent&lt;boolean, MenuCheckedChangeDetails&gt; object.</summary>
    public sealed class CheckedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<string> Detail => ReadOnly<string>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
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

    /// <summary>The UiDismissAttemptEvent&lt;MenuDismissReason&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 14 more ... | { ...; }&gt; object.</summary>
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

    /// <summary>The UiChangeEvent&lt;boolean, MenuOpenChangeReason&gt; object.</summary>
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

    /// <summary>The UiChangeEvent&lt;unknown, MenuPayloadChangeReason&gt; object.</summary>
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

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailReasonChoice>))]
    public enum ValuechangeEventDetailReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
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

    /// <summary>The UiChangeDetail&lt;string, MenuValueChangeDetails&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>The radio group's `name` in a data menu, or a generated id for a composed group.</summary>
        public Property<string> Group => Property<string>(name: "group");

        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ValuechangeEventDetailReasonChoice> Reason => Property<ValuechangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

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

    /// <summary>The UiDetailedChangeEvent&lt;string, MenuValueChangeDetails&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-menu element.</summary>
public sealed partial class NativeWebMenuMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu");

    internal NativeWebMenuMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebMenuMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Whether the menu is open. Pass it to control the menu.</summary>
    public NativeWebMenuMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the menu starts open, when uncontrolled.</summary>
    public NativeWebMenuMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>What screen readers hear once an item has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebMenuMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>Whether a data menu runs its items' shortcuts while closed.</summary>
    public NativeWebMenuMarkup ItemShortcuts(bool value)
    {
        Markup.Boolean("item-shortcuts", value);
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public NativeWebMenuMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Milliseconds the pointer rests on a submenu trigger before its submenu opens.</summary>
    public NativeWebMenuMarkup Delay(double value)
    {
        Markup.Number("delay", value);
        return this;
    }

    /// <summary>How the menu presents. `"sheet"` slides it up from the bottom of the screen, where it can be swiped away and submenus open in its place, and `"auto"` does that on small touch screens. Decided each time it opens; the server renders `"popover"` for `"auto"`. A context menu and a menu in a menubar are always popovers.</summary>
    public NativeWebMenuMarkup Presentation(NativeWebMenuPresentationOption value)
    {
        Markup.Set("presentation", value switch
        {
            NativeWebMenuPresentationOption.Popover => "popover",
            NativeWebMenuPresentationOption.Sheet => "sheet",
            NativeWebMenuPresentationOption.Auto => "auto",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>`"pointer"`: an outside press only closes the menu. `true`: also locks scroll, traps focus and makes the rest of the page inert. `false`: outside presses reach what they hit.</summary>
    public NativeWebMenuMarkup Modal(bool value)
    {
        Markup.Boolean("modal", value);
        return this;
    }

    /// <summary>`"pointer"`: an outside press only closes the menu. `true`: also locks scroll, traps focus and makes the rest of the page inert. `false`: outside presses reach what they hit.</summary>
    public NativeWebMenuMarkup Modal(NativeWebMenuModalOption value)
    {
        Markup.Set("modal", value switch
        {
            NativeWebMenuModalOption.Pointer => "pointer",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public NativeWebMenuMarkup Dismissible(bool value)
    {
        Markup.Boolean("dismissible", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebMenuMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-menu-content in the documented composition.</summary>
    public NativeWebMenuMarkup Content(Action<NativeWebMenuContentMarkup> configure)
    {
        var part = new NativeWebMenuContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-menu-trigger in the documented composition.</summary>
    public NativeWebMenuMarkup Trigger(Action<NativeWebMenuTriggerMarkup> configure)
    {
        var part = new NativeWebMenuTriggerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for presentation.</summary>
public enum NativeWebMenuPresentationOption
{
    /// <summary>popover</summary>
    Popover,
    /// <summary>sheet</summary>
    Sheet,
    /// <summary>auto</summary>
    Auto
}

/// <summary>Values for modal.</summary>
public enum NativeWebMenuModalOption
{
    /// <summary>pointer</summary>
    Pointer
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuCheckboxItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the item is checked. Pass it to control the item.</summary>
    public Property<bool> Checked => Property<bool>(name: "checked");

    /// <summary>Whether toggling closes the menu.</summary>
    public Property<bool> CloseOnSelect => Property<bool>(name: "closeOnSelect");

    /// <summary>Whether the item starts checked, when uncontrolled.</summary>
    public Property<bool> DefaultChecked => Property<bool>(name: "defaultChecked");

    /// <summary>Keeps the item focusable but stops it from toggling, as the menu pattern asks.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The text typeahead matches, when the content isn't plain text. It isn't the accessible name: use `aria-label` for that.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>Identifies the item, in the menu's `checkedchange`.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when the item wants to toggle. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<CheckedChangeEventArgs> CheckedChange => Event<CheckedChangeEventArgs>("checkedchange");

    /// <summary>The values UI SDK accepts for CheckedchangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CheckedchangeEventDetailReasonChoice>))]
    public enum CheckedchangeEventDetailReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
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

    /// <summary>The UiChangeDetail&lt;boolean, ChangeDetails&lt;MenuCheckedChangeReason&gt;&gt; object.</summary>
    public sealed class CheckedChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<CheckedchangeEventDetailReasonChoice> Reason => Property<CheckedchangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public CheckedchangeEventDetailEventObject EventValue => LiveObject<CheckedchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<CheckedchangeEventDetailEventObject?> EventValueReference => Property<CheckedchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<CheckedchangeEventDetailSourceChoice> Source => Property<CheckedchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The values UI SDK accepts for CheckedchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CheckedchangeEventDetailValueReasonChoice>))]
    public enum CheckedchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The CustomEvent&lt;UiChangeDetail&lt;boolean, ChangeDetails&lt;MenuCheckedChangeReason&gt;&gt;&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-menu-checkbox-item element.</summary>
public sealed partial class NativeWebMenuCheckboxItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-checkbox-item");

    internal NativeWebMenuCheckboxItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuCheckboxItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuCheckboxItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuCheckboxItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Identifies the item, in the menu's `checkedchange`.</summary>
    public NativeWebMenuCheckboxItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The text typeahead matches, when the content isn't plain text. It isn't the accessible name: use `aria-label` for that.</summary>
    public NativeWebMenuCheckboxItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>Keeps the item focusable but stops it from toggling, as the menu pattern asks.</summary>
    public NativeWebMenuCheckboxItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether the item is checked. Pass it to control the item.</summary>
    public NativeWebMenuCheckboxItemMarkup Checked(bool value)
    {
        Markup.Boolean("checked", value);
        return this;
    }

    /// <summary>Whether the item starts checked, when uncontrolled.</summary>
    public NativeWebMenuCheckboxItemMarkup DefaultChecked(bool value)
    {
        Markup.Boolean("default-checked", value);
        return this;
    }

    /// <summary>Whether toggling closes the menu.</summary>
    public NativeWebMenuCheckboxItemMarkup CloseOnSelect(bool value)
    {
        Markup.Boolean("close-on-select", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuCheckboxItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuCheckboxItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the menu lines up with the trigger along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels. Submenus default to lining up their first item with the trigger.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<string?> Container => Property<string?>(name: "container");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public Property<FinalFocusChoice?> FinalFocusAsChoice => Property<FinalFocusChoice?>(name: "finalFocus");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public HTMLElementObject FinalFocusHTMLElementObject => LiveObject<HTMLElementObject>(name: "finalFocus", nullable: true);

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public Property<HTMLElementObject?> FinalFocusHTMLElementObjectReference => Property<HTMLElementObject?>(name: "finalFocus");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public Property<string?> FinalFocusText => Property<string?>(name: "finalFocus");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public Callback<FinalFocusCallbackArguments, HTMLElementObject?> FinalFocusCallback => Callback<FinalFocusCallbackArguments, HTMLElementObject?>(name: "finalFocus");

    /// <summary>Whether the menu stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the menu opens on. Submenus open to the side, mirrored in right-to-left layouts.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the menu, in pixels.</summary>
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

/// <summary>Builds the server-rendered ui-menu-content element.</summary>
public sealed partial class NativeWebMenuContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-content");

    internal NativeWebMenuContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the menu opens on. Submenus open to the side, mirrored in right-to-left layouts.</summary>
    public NativeWebMenuContentMarkup Side(NativeWebMenuContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebMenuContentSideOption.Top => "top",
            NativeWebMenuContentSideOption.Bottom => "bottom",
            NativeWebMenuContentSideOption.Left => "left",
            NativeWebMenuContentSideOption.Right => "right",
            NativeWebMenuContentSideOption.Start => "start",
            NativeWebMenuContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the menu lines up with the trigger along that side.</summary>
    public NativeWebMenuContentMarkup Align(NativeWebMenuContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebMenuContentAlignOption.Center => "center",
            NativeWebMenuContentAlignOption.Start => "start",
            NativeWebMenuContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the menu, in pixels.</summary>
    public NativeWebMenuContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels. Submenus default to lining up their first item with the trigger.</summary>
    public NativeWebMenuContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebMenuContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebMenuContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebMenuContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebMenuContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public NativeWebMenuContentMarkup FinalFocus(string value)
    {
        Markup.Set("final-focus", value);
        return this;
    }

    /// <summary>Whether the menu stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public NativeWebMenuContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-menu-item in the documented composition.</summary>
    public NativeWebMenuContentMarkup Item(Action<NativeWebMenuItemMarkup> configure)
    {
        var part = new NativeWebMenuItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebMenuContentSideOption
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
public enum NativeWebMenuContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>An area that opens the menu at the pointer on a right-click or a long press, and on Shift+F10.</summary>
public sealed partial class NativeWebMenuContextTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops a right-click, a long press or Shift+F10 from opening the menu here. The browser's own menu shows instead.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Data for the content to render when this area opens the menu, like the row it belongs to.</summary>
    public Property<TValue> Payload<TValue>() => Property<TValue>(name: "payload");
}

/// <summary>Builds the server-rendered ui-menu-context-trigger element.</summary>
public sealed partial class NativeWebMenuContextTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-context-trigger");

    internal NativeWebMenuContextTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuContextTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuContextTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuContextTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops a right-click, a long press or Shift+F10 from opening the menu here. The browser's own menu shows instead.</summary>
    public NativeWebMenuContextTriggerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuContextTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuContextTriggerMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-menu-group element.</summary>
public sealed partial class NativeWebMenuGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-group");

    internal NativeWebMenuGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuGroupLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-menu-group-label element.</summary>
public sealed partial class NativeWebMenuGroupLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-group-label");

    internal NativeWebMenuGroupLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuGroupLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuGroupLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuGroupLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuGroupLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuGroupLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether running the item closes the menu.</summary>
    public Property<bool> CloseOnSelect => Property<bool>(name: "closeOnSelect");

    /// <summary>Styles the item as dangerous, like Delete. Sets `data-destructive`.</summary>
    public Property<bool> Destructive => Property<bool>(name: "destructive");

    /// <summary>Keeps the item focusable but stops it from running, as the menu pattern asks. Sets `data-disabled` and `aria-disabled`.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The text typeahead matches, when the content isn't plain text. It isn't the accessible name: use `aria-label` for that.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>A keyboard shortcut like `"mod+n"`. Shows `⌘N` on Apple platforms and `Ctrl+N` elsewhere, and sets `aria-keyshortcuts`.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");

    /// <summary>Passed to `action` when the item runs.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when the item is selected, by pointer or keyboard, with the event that selected it, or a new `select` Event when no DOM event did. Call `event.preventDefault()` to keep the menu open and skip `action`. Return a Promise to mark the item pending until it settles, like `action`.</summary>
    public Event<SelectEventArgs> Select => Event<SelectEventArgs>("select");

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

    /// <summary>The { value: Event; } &amp; Pick&lt;UiActionDetail, "waitUntil"&gt; object.</summary>
    public sealed class SelectDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public EventObject Value => LiveObject<EventObject>(name: "value");

        /// <summary>Accesses value.</summary>
        public Property<EventObject> ValueReference => Property<EventObject>(name: "value");
    }

    /// <summary>The CustomEvent&lt;{ value: Event; } &amp; Pick&lt;UiActionDetail, "waitUntil"&gt;&gt; object.</summary>
    public sealed class SelectEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public SelectDetail Detail => LiveObject<SelectDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<SelectDetail> DetailReference => ReadOnly<SelectDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-menu-item element.</summary>
public sealed partial class NativeWebMenuItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-item");

    internal NativeWebMenuItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Passed to `action` when the item runs.</summary>
    public NativeWebMenuItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The text typeahead matches, when the content isn't plain text. It isn't the accessible name: use `aria-label` for that.</summary>
    public NativeWebMenuItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>Keeps the item focusable but stops it from running, as the menu pattern asks. Sets `data-disabled` and `aria-disabled`.</summary>
    public NativeWebMenuItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Styles the item as dangerous, like Delete. Sets `data-destructive`.</summary>
    public NativeWebMenuItemMarkup Destructive(bool value)
    {
        Markup.Boolean("destructive", value);
        return this;
    }

    /// <summary>A keyboard shortcut like `"mod+n"`. Shows `⌘N` on Apple platforms and `Ctrl+N` elsewhere, and sets `aria-keyshortcuts`.</summary>
    public NativeWebMenuItemMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>Whether running the item closes the menu.</summary>
    public NativeWebMenuItemMarkup CloseOnSelect(bool value)
    {
        Markup.Boolean("close-on-select", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>An icon inside an item. Screen readers and typeahead skip it.</summary>
public sealed partial class NativeWebMenuItemIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-menu-item-icon element.</summary>
public sealed partial class NativeWebMenuItemIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-item-icon");

    internal NativeWebMenuItemIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuItemIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuItemIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuItemIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebMenuItemIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuItemIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuItemIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>The check or dot inside a checkbox or radio item.</summary>
public sealed partial class NativeWebMenuItemIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the indicator stays in the page while its item is unchecked, so it can be styled or animated in both states.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-menu-item-indicator element.</summary>
public sealed partial class NativeWebMenuItemIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-item-indicator");

    internal NativeWebMenuItemIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuItemIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuItemIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuItemIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the indicator stays in the page while its item is unchecked, so it can be styled or animated in both states.</summary>
    public NativeWebMenuItemIndicatorMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuItemIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuItemIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuRadioGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The value selected at first, when uncontrolled.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>The selected value. Pass it to control the group. `null` selects nothing.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when the selection wants to change. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailReasonChoice>))]
    public enum ValuechangeEventDetailReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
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

    /// <summary>The UiChangeDetail&lt;string, ChangeDetails&lt;MenuValueChangeReason&gt;&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ValuechangeEventDetailReasonChoice> Reason => Property<ValuechangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ValuechangeEventDetailSourceChoice> Source => Property<ValuechangeEventDetailSourceChoice>(name: "source");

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

    /// <summary>The CustomEvent&lt;UiChangeDetail&lt;string, ChangeDetails&lt;MenuValueChangeReason&gt;&gt;&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-menu-radio-group element.</summary>
public sealed partial class NativeWebMenuRadioGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-radio-group");

    internal NativeWebMenuRadioGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuRadioGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuRadioGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuRadioGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The selected value. Pass it to control the group. `null` selects nothing.</summary>
    public NativeWebMenuRadioGroupMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value selected at first, when uncontrolled.</summary>
    public NativeWebMenuRadioGroupMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuRadioGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuRadioGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuRadioItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether choosing the item closes the menu.</summary>
    public Property<bool> CloseOnSelect => Property<bool>(name: "closeOnSelect");

    /// <summary>Keeps the item focusable but stops it from being chosen, as the menu pattern asks.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The text typeahead matches, when the content isn't plain text. It isn't the accessible name: use `aria-label` for that.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>Selected in the group when the item is chosen.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-menu-radio-item element.</summary>
public sealed partial class NativeWebMenuRadioItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-radio-item");

    internal NativeWebMenuRadioItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuRadioItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuRadioItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuRadioItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Selected in the group when the item is chosen.</summary>
    public NativeWebMenuRadioItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The text typeahead matches, when the content isn't plain text. It isn't the accessible name: use `aria-label` for that.</summary>
    public NativeWebMenuRadioItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>Keeps the item focusable but stops it from being chosen, as the menu pattern asks.</summary>
    public NativeWebMenuRadioItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Whether choosing the item closes the menu.</summary>
    public NativeWebMenuRadioItemMarkup CloseOnSelect(bool value)
    {
        Markup.Boolean("close-on-select", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuRadioItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuRadioItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-menu-separator element.</summary>
public sealed partial class NativeWebMenuSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-separator");

    internal NativeWebMenuSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuShortcut : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-menu-shortcut element.</summary>
public sealed partial class NativeWebMenuShortcutMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-shortcut");

    internal NativeWebMenuShortcutMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuShortcutMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuShortcutMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuShortcutMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuShortcutMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuShortcutMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A submenu inside the menu: its &lt;ui-menu-sub-trigger&gt; is an item that opens its &lt;ui-menu-sub-content&gt; beside it.</summary>
public sealed partial class NativeWebMenuSub : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger.</summary>
    public MenuControllerObject Api => LiveObject<MenuControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger.</summary>
    public ReadOnly<MenuControllerObject> ApiReference => ReadOnly<MenuControllerObject>(name: "api");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the menu starts open, when uncontrolled.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>Milliseconds the pointer rests on a submenu trigger before its submenu opens.</summary>
    public Property<double?> Delay => Property<double?>(name: "delay");

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>Whether the menu is open. Pass it to control the menu.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>What screen readers hear once an item has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>Runs for every plain item, including items in submenus, with the item's value. Return a Promise to mark the item pending until it settles: it gets `data-pending`, `aria-busy` and `aria-disabled`, the menu stays open, and choosing it again waits. It closes once the Promise resolves, and a rejection keeps it open with the reason in the item's `error` state until the next try.</summary>
    public Event<ActionEventArgs> Action => Event<ActionEventArgs>("action");

    /// <summary>Runs when any checkbox item in the menu or its submenus toggles, with the item's value in `event.detail.value`. Made for data menus.</summary>
    public Event<CheckedChangeEventArgs> CheckedChange => Event<CheckedChangeEventArgs>("checkedchange");

    /// <summary>Runs when `dismissible` refused a dismissal made on purpose: Escape, an outside press, back or a swipe. Focus or the window leaving is refused without it. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when the menu wants to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the menu has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when the payload the content shows changes: a trigger or context area with another payload opens the menu, or takes the open menu over, which fires no `openchange`, and so does a controller's `open({ payload })` on the open menu. `event.preventDefault()` keeps the previous payload.</summary>
    public Event<PayloadChangeEventArgs> PayloadChange => Event<PayloadChangeEventArgs>("payloadchange");

    /// <summary>Runs when any radio group in the menu or its submenus changes, with the group in `event.detail.group`. Made for data menus.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>parent-close</summary>
        [JsonStringEnumMemberName("parent-close")]
        ParentClose,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>submenu-switch</summary>
        [JsonStringEnumMemberName("submenu-switch")]
        SubmenuSwitch,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>trigger-release</summary>
        [JsonStringEnumMemberName("trigger-release")]
        TriggerRelease,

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

    /// <summary>The PopupChangeOptions&lt;MenuOpenChangeReason&gt; object.</summary>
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

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>parent-close</summary>
        [JsonStringEnumMemberName("parent-close")]
        ParentClose,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>submenu-switch</summary>
        [JsonStringEnumMemberName("submenu-switch")]
        SubmenuSwitch,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-hover</summary>
        [JsonStringEnumMemberName("trigger-hover")]
        TriggerHover,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>trigger-release</summary>
        [JsonStringEnumMemberName("trigger-release")]
        TriggerRelease,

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

    /// <summary>The PopupResult&lt;MenuOpenChangeReason, string&gt; object.</summary>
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

    /// <summary>The values UI SDK accepts for ApiOpenOptionsFocus.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiOpenOptionsFocusChoice>))]
    public enum ApiOpenOptionsFocusChoice
    {
        /// <summary>first</summary>
        [JsonStringEnumMemberName("first")]
        First,

        /// <summary>last</summary>
        [JsonStringEnumMemberName("last")]
        Last,

        /// <summary>none</summary>
        [JsonStringEnumMemberName("none")]
        None,

        /// <summary>popup</summary>
        [JsonStringEnumMemberName("popup")]
        Popup,
    }

    /// <summary>The PopupChangeOptions&lt;MenuPayloadChangeReason&gt; &amp; { payload?: unknown; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } &amp; MenuOpenOptions object.</summary>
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

        /// <summary>Where focus goes once it opens: the first or last item, the menu itself, or nowhere.</summary>
        public Property<ApiOpenOptionsFocusChoice?> Focus => Property<ApiOpenOptionsFocusChoice?>(name: "focus", optional: true);
    }

    /// <summary>The PopupChangeOptions&lt;MenuOpenChangeReason&gt; &amp; { returnValue?: string | undefined; } object.</summary>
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

    /// <summary>The MenuController object.</summary>
    public sealed class MenuControllerObject : JsObject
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

    /// <summary>The { value: string; event?: Event | undefined; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; } object.</summary>
    public sealed class ActionDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>Accesses event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Accesses event.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The CustomEvent&lt;{ value: string; event?: Event | undefined; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; }&gt; object.</summary>
    public sealed class ActionEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ActionDetail Detail => LiveObject<ActionDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ActionDetail> DetailReference => ReadOnly<ActionDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiDetailedChangeEvent&lt;boolean, MenuCheckedChangeDetails&gt; object.</summary>
    public sealed class CheckedChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<string> Detail => ReadOnly<string>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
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

    /// <summary>The UiDismissAttemptEvent&lt;MenuDismissReason&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 14 more ... | { ...; }&gt; object.</summary>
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

    /// <summary>The UiChangeEvent&lt;boolean, MenuOpenChangeReason&gt; object.</summary>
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

    /// <summary>The UiChangeEvent&lt;unknown, MenuPayloadChangeReason&gt; object.</summary>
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

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailReasonChoice>))]
    public enum ValuechangeEventDetailReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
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

    /// <summary>The UiChangeDetail&lt;string, MenuValueChangeDetails&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>The radio group's `name` in a data menu, or a generated id for a composed group.</summary>
        public Property<string> Group => Property<string>(name: "group");

        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ValuechangeEventDetailReasonChoice> Reason => Property<ValuechangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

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

    /// <summary>The UiDetailedChangeEvent&lt;string, MenuValueChangeDetails&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-menu-sub element.</summary>
public sealed partial class NativeWebMenuSubMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-sub");

    internal NativeWebMenuSubMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuSubMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuSubMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuSubMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the menu is open. Pass it to control the menu.</summary>
    public NativeWebMenuSubMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the menu starts open, when uncontrolled.</summary>
    public NativeWebMenuSubMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>What screen readers hear once an item has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebMenuSubMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public NativeWebMenuSubMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Milliseconds the pointer rests on a submenu trigger before its submenu opens.</summary>
    public NativeWebMenuSubMarkup Delay(double value)
    {
        Markup.Number("delay", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebMenuSubMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuSubContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the menu lines up with the trigger along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels. Submenus default to lining up their first item with the trigger.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public Property<FinalFocusChoice> FinalFocusAsChoice => Property<FinalFocusChoice>(name: "finalFocus");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public HTMLElementObject FinalFocusHTMLElementObject => LiveObject<HTMLElementObject>(name: "finalFocus");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public Property<HTMLElementObject> FinalFocusHTMLElementObjectReference => Property<HTMLElementObject>(name: "finalFocus");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public Property<string> FinalFocusText => Property<string>(name: "finalFocus");

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public Callback<FinalFocusCallbackArguments, HTMLElementObject?> FinalFocusCallback => Callback<FinalFocusCallbackArguments, HTMLElementObject?>(name: "finalFocus");

    /// <summary>Whether the menu stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the menu opens on. Submenus open to the side, mirrored in right-to-left layouts.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the menu, in pixels.</summary>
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

/// <summary>Builds the server-rendered ui-menu-sub-content element.</summary>
public sealed partial class NativeWebMenuSubContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-sub-content");

    internal NativeWebMenuSubContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuSubContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuSubContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuSubContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the menu opens on. Submenus open to the side, mirrored in right-to-left layouts.</summary>
    public NativeWebMenuSubContentMarkup Side(NativeWebMenuSubContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebMenuSubContentSideOption.Top => "top",
            NativeWebMenuSubContentSideOption.Bottom => "bottom",
            NativeWebMenuSubContentSideOption.Left => "left",
            NativeWebMenuSubContentSideOption.Right => "right",
            NativeWebMenuSubContentSideOption.Start => "start",
            NativeWebMenuSubContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the menu lines up with the trigger along that side.</summary>
    public NativeWebMenuSubContentMarkup Align(NativeWebMenuSubContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebMenuSubContentAlignOption.Center => "center",
            NativeWebMenuSubContentAlignOption.Start => "start",
            NativeWebMenuSubContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the menu, in pixels.</summary>
    public NativeWebMenuSubContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels. Submenus default to lining up their first item with the trigger.</summary>
    public NativeWebMenuSubContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebMenuSubContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebMenuSubContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebMenuSubContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Where focus goes when the menu closes while focus is inside it. `"trigger"` returns it to the trigger and `"none"` leaves it. A CSS selector, an element or a function picks a specific element.</summary>
    public NativeWebMenuSubContentMarkup FinalFocus(string value)
    {
        Markup.Set("final-focus", value);
        return this;
    }

    /// <summary>Whether the menu stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public NativeWebMenuSubContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuSubContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuSubContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebMenuSubContentSideOption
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
public enum NativeWebMenuSubContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-menu&gt;` or `&lt;ui-menu-sub&gt;`.</summary>
public sealed partial class NativeWebMenuSubTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the trigger from opening the menu. A native button can't be focused or pressed, unless `focusableWhenDisabled` is set.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Keeps a disabled trigger in the tab order with `aria-disabled` instead of the native attribute, so it can host a tooltip that says why. Presses still do nothing.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");

    /// <summary>Data for the content to render when this trigger opens the menu, like the row it belongs to.</summary>
    public Property<TValue> Payload<TValue>() => Property<TValue>(name: "payload");

    /// <summary>A keyboard shortcut that opens the menu from anywhere, like `"mod+j"`. `mod` is Command on Apple platforms and Control elsewhere. Sets `aria-keyshortcuts`.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");
}

/// <summary>Builds the server-rendered ui-menu-sub-trigger element.</summary>
public sealed partial class NativeWebMenuSubTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-sub-trigger");

    internal NativeWebMenuSubTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuSubTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuSubTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuSubTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops the trigger from opening the menu. A native button can't be focused or pressed, unless `focusableWhenDisabled` is set.</summary>
    public NativeWebMenuSubTriggerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps a disabled trigger in the tab order with `aria-disabled` instead of the native attribute, so it can host a tooltip that says why. Presses still do nothing.</summary>
    public NativeWebMenuSubTriggerMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>A keyboard shortcut that opens the menu from anywhere, like `"mod+j"`. `mod` is Command on Apple platforms and Control elsewhere. Sets `aria-keyshortcuts`.</summary>
    public NativeWebMenuSubTriggerMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuSubTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebMenuSubTriggerMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the trigger stays a real button with its built-in behavior. With `for="menu-id"`, it opens that menu from anywhere on the page.</summary>
public sealed partial class NativeWebMenuTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the trigger from opening the menu. A native button can't be focused or pressed, unless `focusableWhenDisabled` is set.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Keeps a disabled trigger in the tab order with `aria-disabled` instead of the native attribute, so it can host a tooltip that says why. Presses still do nothing.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");

    /// <summary>Data for the content to render when this trigger opens the menu, like the row it belongs to.</summary>
    public Property<TValue> Payload<TValue>() => Property<TValue>(name: "payload");

    /// <summary>A keyboard shortcut that opens the menu from anywhere, like `"mod+j"`. `mod` is Command on Apple platforms and Control elsewhere. Sets `aria-keyshortcuts`.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");
}

/// <summary>Builds the server-rendered ui-menu-trigger element.</summary>
public sealed partial class NativeWebMenuTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-menu-trigger");

    internal NativeWebMenuTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebMenuTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebMenuTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebMenuTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops the trigger from opening the menu. A native button can't be focused or pressed, unless `focusableWhenDisabled` is set.</summary>
    public NativeWebMenuTriggerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps a disabled trigger in the tab order with `aria-disabled` instead of the native attribute, so it can host a tooltip that says why. Presses still do nothing.</summary>
    public NativeWebMenuTriggerMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>A keyboard shortcut that opens the menu from anywhere, like `"mod+j"`. `mod` is Command on Apple platforms and Control elsewhere. Sets `aria-keyshortcuts`.</summary>
    public NativeWebMenuTriggerMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-menu&gt; or &lt;ui-menu-sub&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebMenuTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
