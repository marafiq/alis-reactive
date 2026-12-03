using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Page through slides with native scrolling, keyboard controls, and optional rotation.</summary>
public sealed partial class NativeWebCarousel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Where a page lines up in the viewport.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>The controller's methods, undefined until the element connects. `getPage()`: The current page, from 1. `getPageCount()`: How many pages there are, or null before the carousel has measured its slides. `setPage()`: Goes to a page, from 1, clamped to the pages there are. Returns false when canceled or already there. `next()`: Goes to the next page, or the first one after the last with `loop`. Returns false at the end. `previous()`: Goes to the previous page, or the last one before the first with `loop`. Returns false at the start. `canNext()`: Whether there's a next page, always with `loop`. `canPrevious()`: Whether there's a previous page, always with `loop`. `getProgress()`: How far the slides have scrolled, from 0 at the first page to 1 at the last, or round the loop. Also `--carousel-progress` on the root. `isPlaying()`: Whether it rotates on its own. `setPlaying()`: Starts or stops rotation. Returns false when canceled or unchanged. `play()`: Starts rotation. `pause()`: Stops rotation.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getPage()`: The current page, from 1. `getPageCount()`: How many pages there are, or null before the carousel has measured its slides. `setPage()`: Goes to a page, from 1, clamped to the pages there are. Returns false when canceled or already there. `next()`: Goes to the next page, or the first one after the last with `loop`. Returns false at the end. `previous()`: Goes to the previous page, or the last one before the first with `loop`. Returns false at the start. `canNext()`: Whether there's a next page, always with `loop`. `canPrevious()`: Whether there's a previous page, always with `loop`. `getProgress()`: How far the slides have scrolled, from 0 at the first page to 1 at the last, or round the loop. Also `--carousel-progress` on the root. `isPlaying()`: Whether it rotates on its own. `setPlaying()`: Starts or stops rotation. Returns false when canceled or unchanged. `play()`: Starts rotation. `pause()`: Stops rotation.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Pages the carousel from anywhere. Create one with `createCarouselController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Pages the carousel from anywhere. Create one with `createCarouselController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The page it starts on, from 1, when uncontrolled.</summary>
    public Property<double?> DefaultPage => Property<double?>(name: "defaultPage");

    /// <summary>Whether it starts rotating, when uncontrolled. It doesn't when the user prefers reduced motion; the play toggle still starts it.</summary>
    public Property<bool> DefaultPlaying => Property<bool>(name: "defaultPlaying");

    /// <summary>Whether it stops being a carousel for now, like at a breakpoint where the slides lay out as a grid. The parts drop their roles, inline styles and listeners, and the controls hide.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>Whether swiping, dragging and scrolling move the slides. Without it, only the parts, keys and controllers do.</summary>
    public Property<bool> Drag => Property<bool>(name: "drag");

    /// <summary>Whether swipes and drags coast to wherever they stop instead of a page. The nearest page becomes the current one.</summary>
    public Property<bool> DragFree => Property<bool>(name: "dragFree");

    /// <summary>How long each page shows while rotating, in ms. Hovering, a hidden tab and scrolling the carousel out of view pause it.</summary>
    public Property<double?> Interval => Property<double?>(name: "interval");

    /// <summary>Whether the slides go round: Next on the last page goes to the first, which comes in after the last, and a swipe back from the first page reaches the last. With fewer than a page of slides to either side, Next on the last page scrolls back to the first instead.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>Which way the slides scroll, and which arrow keys page.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

    /// <summary>The current page, from 1. Pass it to control the carousel.</summary>
    public Property<double> Page => Property<double>(name: "page");

    /// <summary>Whether it rotates through the pages on its own. Pass it to control rotation.</summary>
    public Property<bool> Playing => Property<bool>(name: "playing");

    /// <summary>Whether a fast swipe can pass over pages. Without it, one swipe moves one page.</summary>
    public Property<bool> SkipSnaps => Property<bool>(name: "skipSnaps");

    /// <summary>How many slides one page holds: Next moves this many, and each indicator stands for this many. `"auto"` fits as many as the viewport shows.</summary>
    public Property<NativeWebChoice<SlidesPerPageChoice, double>?> SlidesPerPage => Property<NativeWebChoice<SlidesPerPageChoice, double>?>(name: "slidesPerPage");

    /// <summary>Runs when the page wants to change. `event.detail.reason` says why, and `event.preventDefault()` stays on the page.</summary>
    public Event<PageChangeEventArgs> PageChange => Event<PageChangeEventArgs>("pagechange");

    /// <summary>Runs once the slides come to rest on a page, after a spring, a drag or a scroll, with that page. Start work there that would stutter the motion.</summary>
    public Event<PageChangeCompleteEventArgs> PageChangeComplete => Event<PageChangeCompleteEventArgs>("pagechangecomplete");

    /// <summary>Runs when rotation wants to start or stop. Keyboard focus moving in and the user paging stop it, as the carousel pattern asks.</summary>
    public Event<PlayingChangeEventArgs> PlayingChange => Event<PlayingChangeEventArgs>("playingchange");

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

    /// <summary>The values UI SDK accepts for ApiSetPageOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetPageOptionsReasonChoice>))]
    public enum ApiSetPageOptionsReasonChoice
    {
        /// <summary>content-resize</summary>
        [JsonStringEnumMemberName("content-resize")]
        ContentResize,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

        /// <summary>next-press</summary>
        [JsonStringEnumMemberName("next-press")]
        NextPress,

        /// <summary>previous-press</summary>
        [JsonStringEnumMemberName("previous-press")]
        PreviousPress,

        /// <summary>scroll</summary>
        [JsonStringEnumMemberName("scroll")]
        Scroll,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>timeout</summary>
        [JsonStringEnumMemberName("timeout")]
        Timeout,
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

    /// <summary>The CarouselPageOptions object.</summary>
    public sealed class CarouselPageOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetPageOptionsReasonChoice?> Reason => Property<ApiSetPageOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetPlayingOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetPlayingOptionsReasonChoice>))]
    public enum ApiSetPlayingOptionsReasonChoice
    {
        /// <summary>focus-in</summary>
        [JsonStringEnumMemberName("focus-in")]
        FocusIn,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

        /// <summary>next-press</summary>
        [JsonStringEnumMemberName("next-press")]
        NextPress,

        /// <summary>previous-press</summary>
        [JsonStringEnumMemberName("previous-press")]
        PreviousPress,

        /// <summary>scroll</summary>
        [JsonStringEnumMemberName("scroll")]
        Scroll,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>toggle-press</summary>
        [JsonStringEnumMemberName("toggle-press")]
        TogglePress,
    }

    /// <summary>The CarouselPlayingOptions object.</summary>
    public sealed class CarouselPlayingOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetPlayingOptionsReasonChoice?> Reason => Property<ApiSetPlayingOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getPage: () =&gt; number; getPageCount: () =&gt; number | null; setPage: (page: number, options?: CarouselPageOptions | undefined) =&gt; boolean; next: (options?: CarouselPageOptions | undefined) =&gt; boolean; ... 7 more ...; pause: (options?: CarouselPlayingOptions | undefined) =&gt; boolean; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The current page, from 1.</summary>
        public MethodResult<double> GetPage() => Method<double>(name: "getPage");

        /// <summary>How many pages there are, or null before the carousel has measured its slides.</summary>
        public MethodResult<double?> GetPageCount() => Method<double?>(name: "getPageCount");

        /// <summary>Goes to a page, from 1, clamped to the pages there are. Returns false when canceled or already there.</summary>
        public MethodResult<bool> SetPage(Arg<double> @page) => Method<bool>([@page], name: "setPage");

        /// <summary>Goes to a page, from 1, clamped to the pages there are. Returns false when canceled or already there.</summary>
        public MethodResult<bool> SetPage(Arg<double> @page, TypedSource<CarouselPageOptionsObject> @options) => Method<bool>([@page, (Arg<CarouselPageOptionsObject>)@options], name: "setPage");

        /// <summary>Goes to the next page, or the first one after the last with `loop`. Returns false at the end.</summary>
        public MethodResult<bool> Next() => Method<bool>(name: "next");

        /// <summary>Goes to the next page, or the first one after the last with `loop`. Returns false at the end.</summary>
        public MethodResult<bool> Next(TypedSource<CarouselPageOptionsObject> @options) => Method<bool>([(Arg<CarouselPageOptionsObject>)@options], name: "next");

        /// <summary>Goes to the previous page, or the last one before the first with `loop`. Returns false at the start.</summary>
        public MethodResult<bool> Previous() => Method<bool>(name: "previous");

        /// <summary>Goes to the previous page, or the last one before the first with `loop`. Returns false at the start.</summary>
        public MethodResult<bool> Previous(TypedSource<CarouselPageOptionsObject> @options) => Method<bool>([(Arg<CarouselPageOptionsObject>)@options], name: "previous");

        /// <summary>Whether there's a next page, always with `loop`.</summary>
        public MethodResult<bool> CanNext() => Method<bool>(name: "canNext");

        /// <summary>Whether there's a previous page, always with `loop`.</summary>
        public MethodResult<bool> CanPrevious() => Method<bool>(name: "canPrevious");

        /// <summary>How far the slides have scrolled, from 0 at the first page to 1 at the last, or round the loop. Also `--carousel-progress` on the root.</summary>
        public MethodResult<double> GetProgress() => Method<double>(name: "getProgress");

        /// <summary>Whether it rotates on its own.</summary>
        public MethodResult<bool> IsPlaying() => Method<bool>(name: "isPlaying");

        /// <summary>Starts or stops rotation. Returns false when canceled or unchanged.</summary>
        public MethodResult<bool> SetPlaying(Arg<bool> @playing) => Method<bool>([@playing], name: "setPlaying");

        /// <summary>Starts or stops rotation. Returns false when canceled or unchanged.</summary>
        public MethodResult<bool> SetPlaying(Arg<bool> @playing, TypedSource<CarouselPlayingOptionsObject> @options) => Method<bool>([@playing, (Arg<CarouselPlayingOptionsObject>)@options], name: "setPlaying");

        /// <summary>Starts rotation.</summary>
        public MethodResult<bool> Play() => Method<bool>(name: "play");

        /// <summary>Starts rotation.</summary>
        public MethodResult<bool> Play(TypedSource<CarouselPlayingOptionsObject> @options) => Method<bool>([(Arg<CarouselPlayingOptionsObject>)@options], name: "play");

        /// <summary>Stops rotation.</summary>
        public MethodResult<bool> Pause() => Method<bool>(name: "pause");

        /// <summary>Stops rotation.</summary>
        public MethodResult<bool> Pause(TypedSource<CarouselPlayingOptionsObject> @options) => Method<bool>([(Arg<CarouselPlayingOptionsObject>)@options], name: "pause");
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

    /// <summary>The values UI SDK accepts for SlidesPerPage.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SlidesPerPageChoice>))]
    public enum SlidesPerPageChoice
    {
        /// <summary>auto</summary>
        [JsonStringEnumMemberName("auto")]
        Auto,
    }

    /// <summary>The Event | PointerEvent | MouseEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class PagechangeEventDetailEventObject : JsObject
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

    /// <summary>The values UI SDK accepts for PagechangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PagechangeEventDetailSourceChoice>))]
    public enum PagechangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;number, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "swipe"; event?: PointerEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 6 more ... | { ...; }&gt; object.</summary>
    public sealed class PageChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetPageOptionsReasonChoice> Reason => Property<ApiSetPageOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PagechangeEventDetailEventObject EventValue => LiveObject<PagechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PagechangeEventDetailEventObject?> EventValueReference => Property<PagechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PagechangeEventDetailSourceChoice> Source => Property<PagechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<double> Value => Property<double>(name: "value");
    }

    /// <summary>The values UI SDK accepts for PagechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PagechangeEventDetailValueReasonChoice>))]
    public enum PagechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;number, CarouselPageChangeReason&gt; object.</summary>
    public sealed class PageChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public PageChangeDetail Detail => LiveObject<PageChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<PageChangeDetail> DetailReference => ReadOnly<PageChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The { value: number; } object.</summary>
    public sealed class PageChangeCompleteDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<double> Value => Property<double>(name: "value");
    }

    /// <summary>Data accepted by PagechangecompleteEventDetail.</summary>
    public sealed record PagechangecompleteEventDetailValueData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required double Value { get; init; }
    }

    /// <summary>The CustomEvent&lt;{ value: number; }&gt; object.</summary>
    public sealed class PageChangeCompleteEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public PageChangeCompleteDetail Detail => LiveObject<PageChangeCompleteDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<PageChangeCompleteDetail> DetailReference => ReadOnly<PageChangeCompleteDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The Event | PointerEvent | MouseEvent | FocusEvent | KeyboardEvent | TouchEvent object.</summary>
    public sealed class PlayingchangeEventDetailEventObject : JsObject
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

    /// <summary>The UiChangeDetail&lt;boolean, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "swipe"; event?: PointerEvent | TouchEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | ... 6 more ... | { ...; }&gt; object.</summary>
    public sealed class PlayingChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetPlayingOptionsReasonChoice> Reason => Property<ApiSetPlayingOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PlayingchangeEventDetailEventObject EventValue => LiveObject<PlayingchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PlayingchangeEventDetailEventObject?> EventValueReference => Property<PlayingchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PagechangeEventDetailSourceChoice> Source => Property<PagechangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<bool> Value => Property<bool>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;boolean, CarouselPlayingChangeReason&gt; object.</summary>
    public sealed class PlayingChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public PlayingChangeDetail Detail => LiveObject<PlayingChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<PlayingChangeDetail> DetailReference => ReadOnly<PlayingChangeDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-carousel element.</summary>
public sealed partial class NativeWebCarouselMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel");

    internal NativeWebCarouselMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The current page, from 1. Pass it to control the carousel.</summary>
    public NativeWebCarouselMarkup Page(double value)
    {
        Markup.Number("page", value);
        return this;
    }

    /// <summary>The page it starts on, from 1, when uncontrolled.</summary>
    public NativeWebCarouselMarkup DefaultPage(double value)
    {
        Markup.Number("default-page", value);
        return this;
    }

    /// <summary>Whether it rotates through the pages on its own. Pass it to control rotation.</summary>
    public NativeWebCarouselMarkup Playing(bool value)
    {
        Markup.Boolean("playing", value);
        return this;
    }

    /// <summary>Whether it starts rotating, when uncontrolled. It doesn't when the user prefers reduced motion; the play toggle still starts it.</summary>
    public NativeWebCarouselMarkup DefaultPlaying(bool value)
    {
        Markup.Boolean("default-playing", value);
        return this;
    }

    /// <summary>How long each page shows while rotating, in ms. Hovering, a hidden tab and scrolling the carousel out of view pause it.</summary>
    public NativeWebCarouselMarkup Interval(double value)
    {
        Markup.Number("interval", value);
        return this;
    }

    /// <summary>Which way the slides scroll, and which arrow keys page.</summary>
    public NativeWebCarouselMarkup Orientation(NativeWebCarouselOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebCarouselOrientationOption.Horizontal => "horizontal",
            NativeWebCarouselOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Where a page lines up in the viewport.</summary>
    public NativeWebCarouselMarkup Align(NativeWebCarouselAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebCarouselAlignOption.Center => "center",
            NativeWebCarouselAlignOption.Start => "start",
            NativeWebCarouselAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How many slides one page holds: Next moves this many, and each indicator stands for this many. `"auto"` fits as many as the viewport shows.</summary>
    public NativeWebCarouselMarkup SlidesPerPage(double value)
    {
        Markup.Number("slides-per-page", value);
        return this;
    }

    /// <summary>How many slides one page holds: Next moves this many, and each indicator stands for this many. `"auto"` fits as many as the viewport shows.</summary>
    public NativeWebCarouselMarkup SlidesPerPage(NativeWebCarouselSlidesPerPageOption value)
    {
        Markup.Set("slides-per-page", value switch
        {
            NativeWebCarouselSlidesPerPageOption.Auto => "auto",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether the slides go round: Next on the last page goes to the first, which comes in after the last, and a swipe back from the first page reaches the last. With fewer than a page of slides to either side, Next on the last page scrolls back to the first instead.</summary>
    public NativeWebCarouselMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Whether a fast swipe can pass over pages. Without it, one swipe moves one page.</summary>
    public NativeWebCarouselMarkup SkipSnaps(bool value)
    {
        Markup.Boolean("skip-snaps", value);
        return this;
    }

    /// <summary>Whether swipes and drags coast to wherever they stop instead of a page. The nearest page becomes the current one.</summary>
    public NativeWebCarouselMarkup DragFree(bool value)
    {
        Markup.Boolean("drag-free", value);
        return this;
    }

    /// <summary>Whether swiping, dragging and scrolling move the slides. Without it, only the parts, keys and controllers do.</summary>
    public NativeWebCarouselMarkup Drag(bool value)
    {
        Markup.Boolean("drag", value);
        return this;
    }

    /// <summary>Whether it stops being a carousel for now, like at a breakpoint where the slides lay out as a grid. The parts drop their roles, inline styles and listeners, and the controls hide.</summary>
    public NativeWebCarouselMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebCarouselMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-carousel-next in the documented composition.</summary>
    public NativeWebCarouselMarkup Next(Action<NativeWebCarouselNextMarkup> configure)
    {
        var part = new NativeWebCarouselNextMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-carousel-previous in the documented composition.</summary>
    public NativeWebCarouselMarkup Previous(Action<NativeWebCarouselPreviousMarkup> configure)
    {
        var part = new NativeWebCarouselPreviousMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-carousel-viewport in the documented composition.</summary>
    public NativeWebCarouselMarkup Viewport(Action<NativeWebCarouselViewportMarkup> configure)
    {
        var part = new NativeWebCarouselViewportMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebCarouselOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Values for align.</summary>
public enum NativeWebCarouselAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Values for slides-per-page.</summary>
public enum NativeWebCarouselSlidesPerPageOption
{
    /// <summary>auto</summary>
    Auto
}

/// <summary>Part of `&lt;ui-carousel&gt;`.</summary>
public sealed partial class NativeWebCarouselContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-carousel-content element.</summary>
public sealed partial class NativeWebCarouselContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel-content");

    internal NativeWebCarouselContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-carousel&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCarouselContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCarouselContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-carousel-item in the documented composition.</summary>
    public NativeWebCarouselContentMarkup Item(Action<NativeWebCarouselItemMarkup> configure)
    {
        var part = new NativeWebCarouselItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-carousel&gt;`.</summary>
public sealed partial class NativeWebCarouselIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The page it shows and selects, from 1. Inferred from the indicators' order when left out.</summary>
    public Property<double?> Page => Property<double?>(name: "page");
}

/// <summary>Builds the server-rendered ui-carousel-indicator element.</summary>
public sealed partial class NativeWebCarouselIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel-indicator");

    internal NativeWebCarouselIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The page it shows and selects, from 1. Inferred from the indicators' order when left out.</summary>
    public NativeWebCarouselIndicatorMarkup Page(double value)
    {
        Markup.Number("page", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-carousel&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCarouselIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-carousel&gt;`.</summary>
public sealed partial class NativeWebCarouselIndicatorGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-carousel-indicator-group element.</summary>
public sealed partial class NativeWebCarouselIndicatorGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel-indicator-group");

    internal NativeWebCarouselIndicatorGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselIndicatorGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselIndicatorGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselIndicatorGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-carousel&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCarouselIndicatorGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCarouselIndicatorGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-carousel&gt;`.</summary>
public sealed partial class NativeWebCarouselItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-carousel-item element.</summary>
public sealed partial class NativeWebCarouselItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel-item");

    internal NativeWebCarouselItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-carousel&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCarouselItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCarouselItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-carousel&gt;`.</summary>
public sealed partial class NativeWebCarouselNext : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-carousel-next element.</summary>
public sealed partial class NativeWebCarouselNextMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel-next");

    internal NativeWebCarouselNextMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselNextMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselNextMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselNextMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-carousel&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCarouselNextMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-carousel&gt;`.</summary>
public sealed partial class NativeWebCarouselPlayToggle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-carousel-play-toggle element.</summary>
public sealed partial class NativeWebCarouselPlayToggleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel-play-toggle");

    internal NativeWebCarouselPlayToggleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselPlayToggleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselPlayToggleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselPlayToggleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-carousel&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCarouselPlayToggleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-carousel&gt;`.</summary>
public sealed partial class NativeWebCarouselPrevious : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-carousel-previous element.</summary>
public sealed partial class NativeWebCarouselPreviousMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel-previous");

    internal NativeWebCarouselPreviousMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselPreviousMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselPreviousMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselPreviousMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-carousel&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCarouselPreviousMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-carousel&gt;`.</summary>
public sealed partial class NativeWebCarouselViewport : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-carousel-viewport element.</summary>
public sealed partial class NativeWebCarouselViewportMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-carousel-viewport");

    internal NativeWebCarouselViewportMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCarouselViewportMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCarouselViewportMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCarouselViewportMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-carousel&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCarouselViewportMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCarouselViewportMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-carousel-content in the documented composition.</summary>
    public NativeWebCarouselViewportMarkup Content(Action<NativeWebCarouselContentMarkup> configure)
    {
        var part = new NativeWebCarouselContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}
