using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>A sheet you can open, drag, and resize from an edge of the screen.</summary>
public sealed partial class NativeWebDrawer : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger. `getSnapPoint()`: The snap point it rests on, or null before it first opens. `setSnapPoint()`: Moves it to a snap point. While closed, it opens there next. Returns false when the change was canceled or it was already there.</summary>
    public DrawerControllerObject Api => LiveObject<DrawerControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether it's open. False as soon as it starts closing, while it still animates out. `setOpen()`: Opens or closes it. Returns false when the change was canceled or it was already open or closed. `open()`: Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the component leaves the page. `close()`: Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed. `toggle()`: Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled. `getPayload()`: The payload of the last open, from a controller or the trigger that opened it. `focus()`: Moves focus to the trigger that opened it last, or the first trigger. `getSnapPoint()`: The snap point it rests on, or null before it first opens. `setSnapPoint()`: Moves it to a snap point. While closed, it opens there next. Returns false when the change was canceled or it was already there.</summary>
    public ReadOnly<DrawerControllerObject> ApiReference => ReadOnly<DrawerControllerObject>(name: "api");

    /// <summary>Whether pressing outside the drawer, like on its backdrop, closes it.</summary>
    public Property<bool> CloseOnOutsidePress => Property<bool>(name: "closeOnOutsidePress");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens, closes and moves the drawer from anywhere, and connects triggers and outlets outside it. Create one with `createDrawerController()`.</summary>
    public DrawerControllerObjectType Controller => LiveObject<DrawerControllerObjectType>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens, closes and moves the drawer from anywhere, and connects triggers and outlets outside it. Create one with `createDrawerController()`.</summary>
    public Property<DrawerControllerObjectType?> ControllerReference => Property<DrawerControllerObjectType?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the dialog starts open, when uncontrolled. Focus moves into it once it's on the page.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>The snap point it opens at, when uncontrolled. It opens there again each time.</summary>
    public Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?> DefaultSnapPoint => Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?>(name: "defaultSnapPoint");

    /// <summary>Whether Escape, an outside press and Android's back gesture can close the dialog. Close parts, triggers and the controller always can. Pass `false` while a form has unsaved changes, and ask in `dismissattempt`.</summary>
    public Property<bool> Dismissible => Property<bool>(name: "dismissible");

    /// <summary>How it moves. `"pointer"` follows touch, mouse and pen with a spring fitted to iOS. `"scroll-snap"` uses the browser's own scrolling for bottom drawers. `"auto"` picks scroll snap for a bottom drawer on a touch screen, unless `modalAbove` is set or `expandOnScroll` is false, and the pointer driver otherwise.</summary>
    public Property<DriverChoice?> Driver => Property<DriverChoice?>(name: "driver");

    /// <summary>Whether dragging toward a larger snap point on scrollable content moves the drawer first, until it's at its largest.</summary>
    public Property<bool> ExpandOnScroll => Property<bool>(name: "expandOnScroll");

    /// <summary>`true`: the rest of the page is inert and doesn't scroll, focus is trapped, and an outside press only closes the drawer. `"trap-focus"`: traps focus and leaves the page usable. `false`: a drawer beside the page. See `modalAbove` to make it modal only above a snap point.</summary>
    public Property<NativeWebChoice<ModalChoice, bool>?> Modal => Property<NativeWebChoice<ModalChoice, bool>?>(name: "modal");

    /// <summary>At or below this snap point the page stays usable and undimmed, like Maps: no inert page, no scroll lock, no `aria-modal`, and presses beside the drawer reach the page. Above it, `modal` applies. Changes once the drawer comes to rest.</summary>
    public Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?> ModalAbove => Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?>(name: "modalAbove");

    /// <summary>Whether the dialog is open. Pass it to control the dialog.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>What screen readers hear once a Close part's action has been running for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>Elements that stay usable while the dialog makes the page inert, like a chat launcher or a password manager's button. Elements, CSS selectors, or a function that returns elements, read when the dialog opens. Presses on them never close it.</summary>
    public Callback<PersistentElementsCallbackArguments, ElementObject[]> PersistentElementsCallback => Callback<PersistentElementsCallbackArguments, ElementObject[]>(name: "persistentElements");

    /// <summary>Overrides the motion: spring, projection, rubber band and dim. Starts from `sheetPhysics.ios`.</summary>
    public PartialObject Physics => LiveObject<PartialObject>(name: "physics", optional: true, nullable: true);

    /// <summary>Overrides the motion: spring, projection, rubber band and dim. Starts from `sheetPhysics.ios`.</summary>
    public Property<PartialData?> PhysicsData => Property<PartialData?>(name: "physics", optional: true);

    /// <summary>Overrides the motion: spring, projection, rubber band and dim. Starts from `sheetPhysics.ios`.</summary>
    public Property<PartialObject?> PhysicsReference => Property<PartialObject?>(name: "physics", optional: true);

    /// <summary>Whether presses on the drawer near the screen's left and right edges are kept from starting iOS Safari's back and forward swipe. Taps right at those edges then don't click. Read when the content mounts.</summary>
    public Property<bool> PreventEdgeSwipe => Property<bool>(name: "preventEdgeSwipe");

    /// <summary>The edge it comes from. `"start"` and `"end"` follow the writing direction.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>The snap point it rests on. Pass it to control it.</summary>
    public Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?> SnapPoint => Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?>(name: "snapPoint");

    /// <summary>Where the drawer can rest, from the edge it comes from: a fraction of the screen up to 1, pixels above 1, `"…px"`, `"…rem"`, `"…%"`, or `"content"` for its own size. None can be larger than the drawer, which you size with CSS.</summary>
    public Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>[]?> SnapPoints => Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>[]?>(name: "snapPoints", optional: true);

    /// <summary>Whether `&lt;meta name="theme-color"&gt;` dims with the backdrop, so Safari's toolbars darken too. Written where motion starts and ends, never per frame.</summary>
    public Property<bool> ThemeColor => Property<bool>(name: "themeColor");

    /// <summary>Runs when a dismissal was refused because `dismissible` is false, including a swipe. The drawer resists and springs back. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when the drawer wants to open or close. `event.detail.reason` says why, `"swipe"` included, `event.preventDefault()` stops it, and `event.detail.returnValue` carries what closed it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the dialog has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when the payload the content shows changes: a trigger with another payload opens the drawer, or takes a non-modal drawer over while it's open, which fires no `openchange`, and so does a controller's `open({ payload })` on the open drawer. `event.preventDefault()` keeps the previous payload.</summary>
    public Event<PayloadChangeEventArgs> PayloadChange => Event<PayloadChangeEventArgs>("payloadchange");

    /// <summary>Runs when the drawer moves to another snap point. `event.detail.reason` says why: a swipe, the handle, the keyboard, a resize or the controller.</summary>
    public Event<SnappointChangeEventArgs> SnappointChange => Event<SnappointChangeEventArgs>("snappointchange");

    /// <summary>The values UI SDK accepts for ApiSetOpenOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetOpenOptionsReasonChoice>))]
    public enum ApiSetOpenOptionsReasonChoice
    {
        /// <summary>action</summary>
        [JsonStringEnumMemberName("action")]
        Action,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>parent-close</summary>
        [JsonStringEnumMemberName("parent-close")]
        ParentClose,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,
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

    /// <summary>The PopupChangeOptions&lt;DrawerOpenChangeReason&gt; object.</summary>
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
        /// <summary>action</summary>
        [JsonStringEnumMemberName("action")]
        Action,

        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>parent-close</summary>
        [JsonStringEnumMemberName("parent-close")]
        ParentClose,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>unmount</summary>
        [JsonStringEnumMemberName("unmount")]
        Unmount,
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

    /// <summary>The PopupResult&lt;DrawerOpenChangeReason, string&gt; object.</summary>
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

    /// <summary>The PopupChangeOptions&lt;DialogPayloadChangeReason&gt; &amp; { payload?: unknown; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } object.</summary>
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

    /// <summary>The PopupChangeOptions&lt;DrawerOpenChangeReason&gt; &amp; { returnValue?: string | undefined; } object.</summary>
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

    /// <summary>The values UI SDK accepts for ApiGetSnapPointResult.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiGetSnapPointResultChoice>))]
    public enum ApiGetSnapPointResultChoice
    {
        /// <summary>content</summary>
        [JsonStringEnumMemberName("content")]
        Content,
    }

    /// <summary>The values UI SDK accepts for ApiSetSnapPointOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetSnapPointOptionsReasonChoice>))]
    public enum ApiSetSnapPointOptionsReasonChoice
    {
        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>content-resize</summary>
        [JsonStringEnumMemberName("content-resize")]
        ContentResize,

        /// <summary>handle-key</summary>
        [JsonStringEnumMemberName("handle-key")]
        HandleKey,

        /// <summary>handle-press</summary>
        [JsonStringEnumMemberName("handle-press")]
        HandlePress,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,
    }

    /// <summary>The ChangeOptions&lt;DrawerSnapPointChangeReason&gt; object.</summary>
    public sealed class ChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetSnapPointOptionsReasonChoice?> Reason => Property<ApiSetSnapPointOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The DrawerController&lt;unknown&gt; object.</summary>
    public sealed class DrawerControllerObject : JsObject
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

        /// <summary>The snap point it rests on, or null before it first opens.</summary>
        public MethodResult<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?> GetSnapPoint() => Method<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?>(name: "getSnapPoint");

        /// <summary>Moves it to a snap point. While closed, it opens there next.</summary>
        public MethodResult<bool> SetSnapPoint(Arg<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>> @snapPoint) => Method<bool>([@snapPoint], name: "setSnapPoint");

        /// <summary>Moves it to a snap point. While closed, it opens there next.</summary>
        public MethodResult<bool> SetSnapPoint(Arg<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>> @snapPoint, TypedSource<ChangeOptionsObject> @options) => Method<bool>([@snapPoint, (Arg<ChangeOptionsObject>)@options], name: "setSnapPoint");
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

    /// <summary>The PopupResult&lt;DrawerOpenChangeReason, any&gt; object.</summary>
    public sealed class PopupResultObjectType : JsObject
    {
        /// <summary>Why it closed, like `"escape-key"` or `"close-press"`. `"unmount"` when the component left the page while open, and `"imperative"` when the `signal` aborted.</summary>
        public Property<ApiOpenResultReasonChoice> Reason => Property<ApiOpenResultReasonChoice>(name: "reason");

        /// <summary>How the user closed it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` or `"programmatic"`.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>What closed it reported: a Close part's `value`, a form with `method="dialog"` reports its submitter's value, and `close({ returnValue })` passes its own, typed `Result`.</summary>
        public Property<TValue> ReturnValue<TValue>() => Property<TValue>(name: "returnValue", optional: true);
    }

    /// <summary>Data accepted by ControllerOpenResult.</summary>
    public sealed record PopupResultDataType<TData>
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
        public TData? ReturnValue { get; init; }
    }

    /// <summary>The PopupChangeOptions&lt;DialogPayloadChangeReason&gt; &amp; { payload?: any; anchor?: Anchor | undefined; signal?: AbortSignal | undefined; } object.</summary>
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

    /// <summary>The PopupChangeOptions&lt;DrawerOpenChangeReason&gt; &amp; { returnValue?: any; } object.</summary>
    public sealed class ControllerCloseOptionsReasonEventReturnValueObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Accesses returnValue.</summary>
        public Property<TValue> ReturnValue<TValue>() => Property<TValue>(name: "returnValue", optional: true);
    }

    /// <summary>The DrawerController&lt;any, any&gt; object.</summary>
    public sealed class DrawerControllerObjectType : JsObject
    {
        /// <summary>Whether it's open. False as soon as it starts closing, while it still animates out.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes it. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes it. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<PopupChangeOptionsObject> @options) => Method<bool>([@open, (Arg<PopupChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly</summary>
        public MethodResult<PopupResultDataType<TData>> Open<TData>() => MethodAsync<PopupResultDataType<TData>>(name: "open");

        /// <summary>Opens it, and resolves once it closes, with why, how and any return value. Resolves exactly</summary>
        public MethodResult<PopupResultDataType<TData>> Open<TData>(TypedSource<ControllerOpenOptionsObject> @options) => MethodAsync<PopupResultDataType<TData>>([(Arg<ControllerOpenOptionsObject>)@options], name: "open");

        /// <summary>Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes it. `returnValue` is passed to the promise `open()` returned. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<ControllerCloseOptionsReasonEventReturnValueObject> @options) => Method<bool>([(Arg<ControllerCloseOptionsReasonEventReturnValueObject>)@options], name: "close");

        /// <summary>Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens it when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle(TypedSource<PopupChangeOptionsObject> @options) => Method<bool>([(Arg<PopupChangeOptionsObject>)@options], name: "toggle");

        /// <summary>The payload of the last open, from a controller or the trigger that opened it.</summary>
        public MethodResult<TResult> GetPayload<TResult>() => Method<TResult>(name: "getPayload");

        /// <summary>Moves focus to the trigger that opened it last, or the first trigger.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>The snap point it rests on, or null before it first opens.</summary>
        public MethodResult<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?> GetSnapPoint() => Method<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>?>(name: "getSnapPoint");

        /// <summary>Moves it to a snap point. While closed, it opens there next.</summary>
        public MethodResult<bool> SetSnapPoint(Arg<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>> @snapPoint) => Method<bool>([@snapPoint], name: "setSnapPoint");

        /// <summary>Moves it to a snap point. While closed, it opens there next.</summary>
        public MethodResult<bool> SetSnapPoint(Arg<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>> @snapPoint, TypedSource<ChangeOptionsObject> @options) => Method<bool>([@snapPoint, (Arg<ChangeOptionsObject>)@options], name: "setSnapPoint");
    }

    /// <summary>The values UI SDK accepts for Driver.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DriverChoice>))]
    public enum DriverChoice
    {
        /// <summary>auto</summary>
        [JsonStringEnumMemberName("auto")]
        Auto,

        /// <summary>pointer</summary>
        [JsonStringEnumMemberName("pointer")]
        Pointer,

        /// <summary>scroll-snap</summary>
        [JsonStringEnumMemberName("scroll-snap")]
        ScrollSnap,
    }

    /// <summary>The values UI SDK accepts for Modal.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModalChoice>))]
    public enum ModalChoice
    {
        /// <summary>trap-focus</summary>
        [JsonStringEnumMemberName("trap-focus")]
        TrapFocus,
    }

    /// <summary>The Element object.</summary>
    public sealed class ElementObject : JsObject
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
    }

    /// <summary>Arguments passed to persistentElements.</summary>
    public sealed class PersistentElementsCallbackArguments : JsObject
    {

    }

    /// <summary>The Partial&lt;SheetPhysics&gt; object.</summary>
    public sealed class PartialObject : JsObject
    {
        /// <summary>Spring period in seconds, for releases without momentum and for programmatic moves.</summary>
        public Property<double?> Response => Property<double?>(name: "response", optional: true);

        /// <summary>Damping ratio for releases without momentum and programmatic moves. 1 never overshoots.</summary>
        public Property<double?> DampingRatio => Property<double?>(name: "dampingRatio", optional: true);

        /// <summary>Damping ratio once a release carries momentum, which lets it overshoot a little.</summary>
        public Property<double?> MomentumDampingRatio => Property<double?>(name: "momentumDampingRatio", optional: true);

        /// <summary>Per-millisecond deceleration used to project where a fling would stop.</summary>
        public Property<double?> ProjectionRate => Property<double?>(name: "projectionRate", optional: true);

        /// <summary>Below this speed, in px per ms, a release settles on the nearest snap point.</summary>
        public Property<double?> MinFlingVelocity => Property<double?>(name: "minFlingVelocity", optional: true);

        /// <summary>Whether a fast fling can pass over snap points.</summary>
        public Property<bool?> SkipSnapPoints => Property<bool?>(name: "skipSnapPoints", optional: true);

        /// <summary>The rubber band's coefficient, past the largest snap point or a refused dismissal.</summary>
        public Property<double?> RubberBand => Property<double?>(name: "rubberBand", optional: true);

        /// <summary>The most the rubber band can stretch, in px, or null for the container's size.</summary>
        public Property<double?> RubberBandDimension => Property<double?>(name: "rubberBandDimension", optional: true);

        /// <summary>Travel, in px, before a touch or pen drag moves the sheet.</summary>
        public Property<double?> TouchSlop => Property<double?>(name: "touchSlop", optional: true);

        /// <summary>Travel, in px, before a mouse drag moves the sheet.</summary>
        public Property<double?> MouseSlop => Property<double?>(name: "mouseSlop", optional: true);

        /// <summary>How dark `themeColor` makes the browser's theme color, as the opacity of black.</summary>
        public Property<double?> Dim => Property<double?>(name: "dim", optional: true);

        /// <summary>How far back, in ms, the release velocity looks at input samples.</summary>
        public Property<double?> VelocityHorizon => Property<double?>(name: "velocityHorizon", optional: true);
    }

    /// <summary>Data accepted by Physics.</summary>
    public sealed record PartialData
    {
        /// <summary>Spring period in seconds, for releases without momentum and for programmatic moves.</summary>
        [JsonPropertyName("response")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Response { get; init; }

        /// <summary>Damping ratio for releases without momentum and programmatic moves. 1 never overshoots.</summary>
        [JsonPropertyName("dampingRatio")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? DampingRatio { get; init; }

        /// <summary>Damping ratio once a release carries momentum, which lets it overshoot a little.</summary>
        [JsonPropertyName("momentumDampingRatio")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? MomentumDampingRatio { get; init; }

        /// <summary>Per-millisecond deceleration used to project where a fling would stop.</summary>
        [JsonPropertyName("projectionRate")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? ProjectionRate { get; init; }

        /// <summary>Below this speed, in px per ms, a release settles on the nearest snap point.</summary>
        [JsonPropertyName("minFlingVelocity")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? MinFlingVelocity { get; init; }

        /// <summary>Whether a fast fling can pass over snap points.</summary>
        [JsonPropertyName("skipSnapPoints")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? SkipSnapPoints { get; init; }

        /// <summary>The rubber band's coefficient, past the largest snap point or a refused dismissal.</summary>
        [JsonPropertyName("rubberBand")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? RubberBand { get; init; }

        /// <summary>The most the rubber band can stretch, in px, or null for the container's size.</summary>
        [JsonPropertyName("rubberBandDimension")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? RubberBandDimension { get; init; }

        /// <summary>Travel, in px, before a touch or pen drag moves the sheet.</summary>
        [JsonPropertyName("touchSlop")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? TouchSlop { get; init; }

        /// <summary>Travel, in px, before a mouse drag moves the sheet.</summary>
        [JsonPropertyName("mouseSlop")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? MouseSlop { get; init; }

        /// <summary>How dark `themeColor` makes the browser's theme color, as the opacity of black.</summary>
        [JsonPropertyName("dim")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Dim { get; init; }

        /// <summary>How far back, in ms, the release velocity looks at input samples.</summary>
        [JsonPropertyName("velocityHorizon")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? VelocityHorizon { get; init; }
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

    /// <summary>The UiDismissAttemptEvent&lt;DrawerDismissReason&gt; object.</summary>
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

    /// <summary>The Event | PointerEvent | MouseEvent | KeyboardEvent | SubmitEvent | TouchEvent object.</summary>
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

    /// <summary>The UiChangeDetail&lt;boolean, DialogOpenChangeDetails&lt;DrawerOpenChangeReason&gt;&gt; object.</summary>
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

        /// <summary>What closed it reported: a Close part's `value`, the button that submitted a form with `method="dialog"`, or `close({ returnValue })`.</summary>
        public Property<string?> ReturnValue => Property<string?>(name: "returnValue", optional: true);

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

    /// <summary>The UiDetailedChangeEvent&lt;boolean, DialogOpenChangeDetails&lt;DrawerOpenChangeReason&gt;&gt; object.</summary>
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

    /// <summary>The MouseEvent | KeyboardEvent | TouchEvent object.</summary>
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

    /// <summary>The UiChangeDetail&lt;unknown, { reason: "trigger-press"; event?: MouseEvent | KeyboardEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; }&gt; object.</summary>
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

    /// <summary>The UiChangeEvent&lt;unknown, DialogPayloadChangeReason&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;SnapPoint, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "back"; event?: Event | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class SnappointChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetSnapPointOptionsReasonChoice> Reason => Property<ApiSetSnapPointOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public DismissattemptEventDetailEventObject EventValue => LiveObject<DismissattemptEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<DismissattemptEventDetailEventObject?> EventValueReference => Property<DismissattemptEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>> Value => Property<NativeWebChoice<ApiGetSnapPointResultChoice, NativeWebChoice<double, string>>>(name: "value");
    }

    /// <summary>The values UI SDK accepts for SnappointchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SnappointchangeEventDetailValueReasonChoice>))]
    public enum SnappointchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;SnapPoint, DrawerSnapPointChangeReason&gt; object.</summary>
    public sealed class SnappointChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public SnappointChangeDetail Detail => LiveObject<SnappointChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<SnappointChangeDetail> DetailReference => ReadOnly<SnappointChangeDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-drawer element.</summary>
public sealed partial class NativeWebDrawerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer");

    internal NativeWebDrawerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebDrawerMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Whether the dialog is open. Pass it to control the dialog.</summary>
    public NativeWebDrawerMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the dialog starts open, when uncontrolled. Focus moves into it once it's on the page.</summary>
    public NativeWebDrawerMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>Whether Escape, an outside press and Android's back gesture can close the dialog. Close parts, triggers and the controller always can. Pass `false` while a form has unsaved changes, and ask in `dismissattempt`.</summary>
    public NativeWebDrawerMarkup Dismissible(bool value)
    {
        Markup.Boolean("dismissible", value);
        return this;
    }

    /// <summary>Elements that stay usable while the dialog makes the page inert, like a chat launcher or a password manager's button. Elements, CSS selectors, or a function that returns elements, read when the dialog opens. Presses on them never close it. In the attribute, separate values with commas.</summary>
    public NativeWebDrawerMarkup PersistentElements(string value)
    {
        Markup.Set("persistent-elements", value);
        return this;
    }

    /// <summary>What screen readers hear once a Close part's action has been running for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebDrawerMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>`true`: the rest of the page is inert and doesn't scroll, focus is trapped, and an outside press only closes the drawer. `"trap-focus"`: traps focus and leaves the page usable. `false`: a drawer beside the page. See `modalAbove` to make it modal only above a snap point.</summary>
    public NativeWebDrawerMarkup Modal(bool value)
    {
        Markup.Boolean("modal", value);
        return this;
    }

    /// <summary>`true`: the rest of the page is inert and doesn't scroll, focus is trapped, and an outside press only closes the drawer. `"trap-focus"`: traps focus and leaves the page usable. `false`: a drawer beside the page. See `modalAbove` to make it modal only above a snap point.</summary>
    public NativeWebDrawerMarkup Modal(NativeWebDrawerModalOption value)
    {
        Markup.Set("modal", value switch
        {
            NativeWebDrawerModalOption.TrapFocus => "trap-focus",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether pressing outside the drawer, like on its backdrop, closes it.</summary>
    public NativeWebDrawerMarkup CloseOnOutsidePress(bool value)
    {
        Markup.Boolean("close-on-outside-press", value);
        return this;
    }

    /// <summary>Where the drawer can rest, from the edge it comes from: a fraction of the screen up to 1, pixels above 1, `"…px"`, `"…rem"`, `"…%"`, or `"content"` for its own size. None can be larger than the drawer, which you size with CSS.</summary>
    public NativeWebDrawerMarkup SnapPoints(string value)
    {
        Markup.Set("snap-points", value);
        return this;
    }

    /// <summary>The snap point it rests on. Pass it to control it.</summary>
    public NativeWebDrawerMarkup SnapPoint(double value)
    {
        Markup.Number("snap-point", value);
        return this;
    }

    /// <summary>The snap point it rests on. Pass it to control it.</summary>
    public NativeWebDrawerMarkup SnapPointPx(double value)
    {
        Markup.Number("snap-point", value, "px");
        return this;
    }

    /// <summary>The snap point it rests on. Pass it to control it.</summary>
    public NativeWebDrawerMarkup SnapPointRem(double value)
    {
        Markup.Number("snap-point", value, "rem");
        return this;
    }

    /// <summary>The snap point it rests on. Pass it to control it.</summary>
    public NativeWebDrawerMarkup SnapPointPercent(double value)
    {
        Markup.Number("snap-point", value, "%");
        return this;
    }

    /// <summary>The snap point it rests on. Pass it to control it.</summary>
    public NativeWebDrawerMarkup SnapPoint(NativeWebDrawerSnapPointOption value)
    {
        Markup.Set("snap-point", value switch
        {
            NativeWebDrawerSnapPointOption.Content => "content",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The snap point it opens at, when uncontrolled. It opens there again each time.</summary>
    public NativeWebDrawerMarkup DefaultSnapPoint(double value)
    {
        Markup.Number("default-snap-point", value);
        return this;
    }

    /// <summary>The snap point it opens at, when uncontrolled. It opens there again each time.</summary>
    public NativeWebDrawerMarkup DefaultSnapPointPx(double value)
    {
        Markup.Number("default-snap-point", value, "px");
        return this;
    }

    /// <summary>The snap point it opens at, when uncontrolled. It opens there again each time.</summary>
    public NativeWebDrawerMarkup DefaultSnapPointRem(double value)
    {
        Markup.Number("default-snap-point", value, "rem");
        return this;
    }

    /// <summary>The snap point it opens at, when uncontrolled. It opens there again each time.</summary>
    public NativeWebDrawerMarkup DefaultSnapPointPercent(double value)
    {
        Markup.Number("default-snap-point", value, "%");
        return this;
    }

    /// <summary>The snap point it opens at, when uncontrolled. It opens there again each time.</summary>
    public NativeWebDrawerMarkup DefaultSnapPoint(NativeWebDrawerDefaultSnapPointOption value)
    {
        Markup.Set("default-snap-point", value switch
        {
            NativeWebDrawerDefaultSnapPointOption.Content => "content",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The edge it comes from. `"start"` and `"end"` follow the writing direction.</summary>
    public NativeWebDrawerMarkup Side(NativeWebDrawerSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebDrawerSideOption.Top => "top",
            NativeWebDrawerSideOption.Bottom => "bottom",
            NativeWebDrawerSideOption.Left => "left",
            NativeWebDrawerSideOption.Right => "right",
            NativeWebDrawerSideOption.Start => "start",
            NativeWebDrawerSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>At or below this snap point the page stays usable and undimmed, like Maps: no inert page, no scroll lock, no `aria-modal`, and presses beside the drawer reach the page. Above it, `modal` applies. Changes once the drawer comes to rest.</summary>
    public NativeWebDrawerMarkup ModalAbove(double value)
    {
        Markup.Number("modal-above", value);
        return this;
    }

    /// <summary>At or below this snap point the page stays usable and undimmed, like Maps: no inert page, no scroll lock, no `aria-modal`, and presses beside the drawer reach the page. Above it, `modal` applies. Changes once the drawer comes to rest.</summary>
    public NativeWebDrawerMarkup ModalAbovePx(double value)
    {
        Markup.Number("modal-above", value, "px");
        return this;
    }

    /// <summary>At or below this snap point the page stays usable and undimmed, like Maps: no inert page, no scroll lock, no `aria-modal`, and presses beside the drawer reach the page. Above it, `modal` applies. Changes once the drawer comes to rest.</summary>
    public NativeWebDrawerMarkup ModalAboveRem(double value)
    {
        Markup.Number("modal-above", value, "rem");
        return this;
    }

    /// <summary>At or below this snap point the page stays usable and undimmed, like Maps: no inert page, no scroll lock, no `aria-modal`, and presses beside the drawer reach the page. Above it, `modal` applies. Changes once the drawer comes to rest.</summary>
    public NativeWebDrawerMarkup ModalAbovePercent(double value)
    {
        Markup.Number("modal-above", value, "%");
        return this;
    }

    /// <summary>At or below this snap point the page stays usable and undimmed, like Maps: no inert page, no scroll lock, no `aria-modal`, and presses beside the drawer reach the page. Above it, `modal` applies. Changes once the drawer comes to rest.</summary>
    public NativeWebDrawerMarkup ModalAbove(NativeWebDrawerModalAboveOption value)
    {
        Markup.Set("modal-above", value switch
        {
            NativeWebDrawerModalAboveOption.Content => "content",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How it moves. `"pointer"` follows touch, mouse and pen with a spring fitted to iOS. `"scroll-snap"` uses the browser's own scrolling for bottom drawers. `"auto"` picks scroll snap for a bottom drawer on a touch screen, unless `modalAbove` is set or `expandOnScroll` is false, and the pointer driver otherwise.</summary>
    public NativeWebDrawerMarkup Driver(NativeWebDrawerDriverOption value)
    {
        Markup.Set("driver", value switch
        {
            NativeWebDrawerDriverOption.Pointer => "pointer",
            NativeWebDrawerDriverOption.Auto => "auto",
            NativeWebDrawerDriverOption.ScrollSnap => "scroll-snap",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether dragging toward a larger snap point on scrollable content moves the drawer first, until it's at its largest.</summary>
    public NativeWebDrawerMarkup ExpandOnScroll(bool value)
    {
        Markup.Boolean("expand-on-scroll", value);
        return this;
    }

    /// <summary>Whether `&lt;meta name="theme-color"&gt;` dims with the backdrop, so Safari's toolbars darken too. Written where motion starts and ends, never per frame.</summary>
    public NativeWebDrawerMarkup ThemeColor(bool value)
    {
        Markup.Boolean("theme-color", value);
        return this;
    }

    /// <summary>Whether presses on the drawer near the screen's left and right edges are kept from starting iOS Safari's back and forward swipe. Taps right at those edges then don't click. Read when the content mounts.</summary>
    public NativeWebDrawerMarkup PreventEdgeSwipe(bool value)
    {
        Markup.Boolean("prevent-edge-swipe", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebDrawerMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-drawer-backdrop in the documented composition.</summary>
    public NativeWebDrawerMarkup Backdrop(Action<NativeWebDrawerBackdropMarkup> configure)
    {
        var part = new NativeWebDrawerBackdropMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-drawer-content in the documented composition.</summary>
    public NativeWebDrawerMarkup Content(Action<NativeWebDrawerContentMarkup> configure)
    {
        var part = new NativeWebDrawerContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-drawer-trigger in the documented composition.</summary>
    public NativeWebDrawerMarkup Trigger(Action<NativeWebDrawerTriggerMarkup> configure)
    {
        var part = new NativeWebDrawerTriggerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for modal.</summary>
public enum NativeWebDrawerModalOption
{
    /// <summary>trap-focus</summary>
    TrapFocus
}

/// <summary>Values for snap-point.</summary>
public enum NativeWebDrawerSnapPointOption
{
    /// <summary>content</summary>
    Content
}

/// <summary>Values for default-snap-point.</summary>
public enum NativeWebDrawerDefaultSnapPointOption
{
    /// <summary>content</summary>
    Content
}

/// <summary>Values for side.</summary>
public enum NativeWebDrawerSideOption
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

/// <summary>Values for modal-above.</summary>
public enum NativeWebDrawerModalAboveOption
{
    /// <summary>content</summary>
    Content
}

/// <summary>Values for driver.</summary>
public enum NativeWebDrawerDriverOption
{
    /// <summary>pointer</summary>
    Pointer,
    /// <summary>auto</summary>
    Auto,
    /// <summary>scroll-snap</summary>
    ScrollSnap
}

/// <summary>Part of `&lt;ui-drawer&gt;`.</summary>
public sealed partial class NativeWebDrawerBackdrop : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-drawer-backdrop element.</summary>
public sealed partial class NativeWebDrawerBackdropMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-backdrop");

    internal NativeWebDrawerBackdropMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerBackdropMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerBackdropMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerBackdropMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerBackdropMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDrawerBackdropMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-drawer&gt;`.</summary>
public sealed partial class NativeWebDrawerClose : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Reported as `returnValue` in `openchange` and by the controller's `open()`. `createConfirm()` resolves `true` for `"confirm"`.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when the part is pressed, before the dialog closes. A returned Promise keeps the dialog open while it runs: the part gets `data-pending`, `aria-busy` and `aria-disabled`, screen readers hear the dialog's `pendingAnnouncement` after a second, and nothing but the controller closes the dialog. It closes with reason `"action"` once the Promise resolves. A rejection keeps it open and puts the reason in the part's `error` state until the next press, or until the dialog opens again. `event.detail.source` says how the part was pressed, for changes made after an `await`.</summary>
    public Event<ActionEventArgs> Action => Event<ActionEventArgs>("action");

    /// <summary>The values UI SDK accepts for ActionEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ActionEventDetailSourceChoice>))]
    public enum ActionEventDetailSourceChoice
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

    /// <summary>The UiActionDetail object.</summary>
    public sealed class ActionDetail : JsObject
    {
        /// <summary>How it was pressed, like `"mouse"`, `"keyboard"` or `"agent"`. When an</summary>
        public Property<ActionEventDetailSourceChoice> Source => Property<ActionEventDetailSourceChoice>(name: "source");
    }

    /// <summary>The CustomEvent&lt;UiActionDetail&gt; object.</summary>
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
}

/// <summary>Builds the server-rendered ui-drawer-close element.</summary>
public sealed partial class NativeWebDrawerCloseMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-close");

    internal NativeWebDrawerCloseMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerCloseMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerCloseMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerCloseMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Reported as `returnValue` in `openchange` and by the controller's `open()`. `createConfirm()` resolves `true` for `"confirm"`.</summary>
    public NativeWebDrawerCloseMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerCloseMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-drawer&gt;`.</summary>
public sealed partial class NativeWebDrawerContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<string?> Container => Property<string?>(name: "container");

    /// <summary>Where focus goes when the dialog closes while focus is inside it.</summary>
    public Property<FinalFocusChoice?> FinalFocusAsChoice => Property<FinalFocusChoice?>(name: "finalFocus");

    /// <summary>Where focus goes when the dialog closes while focus is inside it.</summary>
    public HTMLElementObject FinalFocusHTMLElementObject => LiveObject<HTMLElementObject>(name: "finalFocus", nullable: true);

    /// <summary>Where focus goes when the dialog closes while focus is inside it.</summary>
    public Property<HTMLElementObject?> FinalFocusHTMLElementObjectReference => Property<HTMLElementObject?>(name: "finalFocus");

    /// <summary>Where focus goes when the dialog closes while focus is inside it.</summary>
    public Property<string?> FinalFocusText => Property<string?>(name: "finalFocus");

    /// <summary>Where focus goes when the dialog closes while focus is inside it.</summary>
    public Callback<FinalFocusCallbackArguments, HTMLElementObject?> FinalFocusCallback => Callback<FinalFocusCallbackArguments, HTMLElementObject?>(name: "finalFocus");

    /// <summary>Where focus goes when the dialog opens. Opening with touch focuses the dialog itself, so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public Property<InitialFocusChoice?> InitialFocusAsChoice => Property<InitialFocusChoice?>(name: "initialFocus");

    /// <summary>Where focus goes when the dialog opens. Opening with touch focuses the dialog itself, so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public HTMLElementObject InitialFocusHTMLElementObject => LiveObject<HTMLElementObject>(name: "initialFocus", nullable: true);

    /// <summary>Where focus goes when the dialog opens. Opening with touch focuses the dialog itself, so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public Property<HTMLElementObject?> InitialFocusHTMLElementObjectReference => Property<HTMLElementObject?>(name: "initialFocus");

    /// <summary>Where focus goes when the dialog opens. Opening with touch focuses the dialog itself, so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public Property<string?> InitialFocusText => Property<string?>(name: "initialFocus");

    /// <summary>Where focus goes when the dialog opens. Opening with touch focuses the dialog itself, so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public Callback<InitialFocusCallbackArguments, HTMLElementObject?> InitialFocusCallback => Callback<InitialFocusCallbackArguments, HTMLElementObject?>(name: "initialFocus");

    /// <summary>Whether the dialog stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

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
}

/// <summary>Builds the server-rendered ui-drawer-content element.</summary>
public sealed partial class NativeWebDrawerContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-content");

    internal NativeWebDrawerContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebDrawerContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Where focus goes when the dialog opens. Opening with touch focuses the dialog itself, so no on-screen keyboard appears, unless this is set to something other than `"auto"`.</summary>
    public NativeWebDrawerContentMarkup InitialFocus(string value)
    {
        Markup.Set("initial-focus", value);
        return this;
    }

    /// <summary>Where focus goes when the dialog closes while focus is inside it.</summary>
    public NativeWebDrawerContentMarkup FinalFocus(string value)
    {
        Markup.Set("final-focus", value);
        return this;
    }

    /// <summary>Whether the dialog stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public NativeWebDrawerContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDrawerContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-drawer-close in the documented composition.</summary>
    public NativeWebDrawerContentMarkup Close(Action<NativeWebDrawerCloseMarkup> configure)
    {
        var part = new NativeWebDrawerCloseMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-drawer-description in the documented composition.</summary>
    public NativeWebDrawerContentMarkup Description(Action<NativeWebDrawerDescriptionMarkup> configure)
    {
        var part = new NativeWebDrawerDescriptionMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-drawer-title in the documented composition.</summary>
    public NativeWebDrawerContentMarkup Title(Action<NativeWebDrawerTitleMarkup> configure)
    {
        var part = new NativeWebDrawerTitleMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-drawer&gt;`.</summary>
public sealed partial class NativeWebDrawerDescription : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-drawer-description element.</summary>
public sealed partial class NativeWebDrawerDescriptionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-description");

    internal NativeWebDrawerDescriptionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerDescriptionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerDescriptionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerDescriptionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerDescriptionMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDrawerDescriptionMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>The grabber wraps a button, like a trigger. Name the button, like aria-label="Resize".</summary>
public sealed partial class NativeWebDrawerHandle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-drawer-handle element.</summary>
public sealed partial class NativeWebDrawerHandleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-handle");

    internal NativeWebDrawerHandleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerHandleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerHandleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerHandleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerHandleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>With `for="drawer-id"`, an element anywhere, like the page's shell, follows the drawer.</summary>
public sealed partial class NativeWebDrawerOutlet : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Keyframes it plays as the drawer expands, like `{ scale: [1, 0.94] }`: the first while collapsed, the last at the largest snap point. They run on the compositor when they're transforms or opacity.</summary>
    public Property<System.Collections.Generic.Dictionary<string, NativeWebChoice<string, double>[]>?> Keyframes => Property<System.Collections.Generic.Dictionary<string, NativeWebChoice<string, double>[]>?>(name: "keyframes");
}

/// <summary>Builds the server-rendered ui-drawer-outlet element.</summary>
public sealed partial class NativeWebDrawerOutletMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-outlet");

    internal NativeWebDrawerOutletMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerOutletMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerOutletMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerOutletMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerOutletMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDrawerOutletMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-drawer&gt;`.</summary>
public sealed partial class NativeWebDrawerShortcut : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The keys to show, like `"mod+s"`. By default, the shortcut of its trigger or component.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");
}

/// <summary>Builds the server-rendered ui-drawer-shortcut element.</summary>
public sealed partial class NativeWebDrawerShortcutMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-shortcut");

    internal NativeWebDrawerShortcutMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerShortcutMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerShortcutMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerShortcutMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The keys to show, like `"mod+s"`. By default, the shortcut of its trigger or component.</summary>
    public NativeWebDrawerShortcutMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerShortcutMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDrawerShortcutMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-drawer&gt;`.</summary>
public sealed partial class NativeWebDrawerTitle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-drawer-title element.</summary>
public sealed partial class NativeWebDrawerTitleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-title");

    internal NativeWebDrawerTitleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerTitleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerTitleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerTitleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerTitleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDrawerTitleMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>With `for="drawer-id"`, it opens that drawer from anywhere on the page.</summary>
public sealed partial class NativeWebDrawerTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the trigger from opening the dialog. A native button can't be focused or pressed, unless `focusableWhenDisabled` is set.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Keeps a disabled trigger in the tab order with `aria-disabled` instead of the native attribute, so it can host a tooltip that says why. Presses still do nothing.</summary>
    public Property<bool> FocusableWhenDisabled => Property<bool>(name: "focusableWhenDisabled");

    /// <summary>Data for the content to render when this trigger opens the dialog, like the row it belongs to.</summary>
    public Property<TValue> Payload<TValue>() => Property<TValue>(name: "payload");

    /// <summary>A keyboard shortcut that presses the trigger, like `"mod+k"`. `mod` is Command on Apple platforms and Control elsewhere. Sets `aria-keyshortcuts`, and a Shortcut part inside shows it. A modal dialog pauses the page's shortcuts while it's open.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");
}

/// <summary>Builds the server-rendered ui-drawer-trigger element.</summary>
public sealed partial class NativeWebDrawerTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-trigger");

    internal NativeWebDrawerTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops the trigger from opening the dialog. A native button can't be focused or pressed, unless `focusableWhenDisabled` is set.</summary>
    public NativeWebDrawerTriggerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps a disabled trigger in the tab order with `aria-disabled` instead of the native attribute, so it can host a tooltip that says why. Presses still do nothing.</summary>
    public NativeWebDrawerTriggerMarkup FocusableWhenDisabled(bool value)
    {
        Markup.Boolean("focusable-when-disabled", value);
        return this;
    }

    /// <summary>A keyboard shortcut that presses the trigger, like `"mod+k"`. `mod` is Command on Apple platforms and Control elsewhere. Sets `aria-keyshortcuts`, and a Shortcut part inside shows it. A modal dialog pauses the page's shortcuts while it's open.</summary>
    public NativeWebDrawerTriggerMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-drawer&gt;`.</summary>
public sealed partial class NativeWebDrawerViewport : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-drawer-viewport element.</summary>
public sealed partial class NativeWebDrawerViewportMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-drawer-viewport");

    internal NativeWebDrawerViewportMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebDrawerViewportMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebDrawerViewportMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebDrawerViewportMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-drawer&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebDrawerViewportMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebDrawerViewportMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
