using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>"Opens suggestions at the caret when you type a trigger such as @, /, or #."</summary>
public sealed partial class NativeWebTriggerMenu : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether the menu is open. `setOpen()`: Opens or closes the menu. Opening needs a match; see `open()` for one that types the trigger. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the menu for `trigger`, typing it at the caret first unless a match for it is already there, and resolves once it closes. Resolves exactly once and never rejects. `close()`: Closes the menu. The match isn't dismissed, so typing in it opens it again. Returns false when the close was canceled or it was already closed. `getQuery()`: The text after the trigger, or after the current argument's start. Empty while closed. `getMatch()`: The current match, or null. `insert()`: Replaces the current match with text or a token, or inserts at the caret without one. `focus()`: Moves focus to the editor.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether the menu is open. `setOpen()`: Opens or closes the menu. Opening needs a match; see `open()` for one that types the trigger. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the menu for `trigger`, typing it at the caret first unless a match for it is already there, and resolves once it closes. Resolves exactly once and never rejects. `close()`: Closes the menu. The match isn't dismissed, so typing in it opens it again. Returns false when the close was canceled or it was already closed. `getQuery()`: The text after the trigger, or after the current argument's start. Empty while closed. `getMatch()`: The current match, or null. `insert()`: Replaces the current match with text or a token, or inserts at the caret without one. `focus()`: Moves focus to the editor.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Whether the first match is highlighted so Enter and Tab choose it. Visual only: screen readers hear about it once an arrow key moves the highlight, so typed characters keep being echoed.</summary>
    public Property<bool> AutoHighlight => Property<bool>(name: "autoHighlight");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens, closes and inserts from anywhere. Create one with `createTriggerMenuController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens, closes and inserts from anywhere. Create one with `createTriggerMenuController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public Property<bool> Dismissible => Property<bool>(name: "dismissible");

    /// <summary>The editor, for editors without a part of their own. A token input around the menu sets it.</summary>
    public TextEditorAdapterObject Editor => LiveObject<TextEditorAdapterObject>(name: "editor", optional: true, nullable: true);

    /// <summary>The editor, for editors without a part of their own. A token input around the menu sets it.</summary>
    public Property<TextEditorAdapterObject?> EditorReference => Property<TextEditorAdapterObject?>(name: "editor", optional: true);

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>Whether the menu is open. Pass it to control it; it shows only while there's a match.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>What screen readers hear once an `select` Promise has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>Reopens a match dismissed with Escape, with the caret in it.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");

    /// <summary>Whether items that come from outside are loading or failed, for the status and empty parts. Loaders report their own.</summary>
    public Property<StatusChoice?> Status => Property<StatusChoice?>(name: "status");

    /// <summary>The texts that open the menu, and what each one lists.</summary>
    public LiveObjects<TriggerDefinitionObject> Triggers => LiveObjects<TriggerDefinitionObject>(name: "triggers", optional: true, nullable: true);

    /// <summary>The texts that open the menu, and what each one lists.</summary>
    public Property<TriggerDefinitionObject[]?> TriggersReference => Property<TriggerDefinitionObject[]?>(name: "triggers", optional: true);

    /// <summary>Runs when `dismissible` refused a dismissal made on purpose: Escape, an outside press, back or a swipe. Focus or the window leaving is refused without it. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when an item, with every required argument, is chosen. The default insertion follows unless `event.detail.preventDefault()`. Return a Promise and a token is inserted at once as pending, updated with what it resolves to and removed if it rejects; the menu closes either way.</summary>
    public Event<ItemselectEventArgs> Itemselect => Event<ItemselectEventArgs>("itemselect");

    /// <summary>Runs when the menu wants to open or close. `event.detail.reason` says why, `event.detail.trigger` which trigger, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the menu has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when the text after the trigger changes. Read-only: it's the editor's text. `event.detail.argument` names the argument being typed.</summary>
    public Event<QueryChangeEventArgs> QueryChange => Event<QueryChangeEventArgs>("querychange");

    /// <summary>The values UI SDK accepts for ApiSetOpenOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetOpenOptionsReasonChoice>))]
    public enum ApiSetOpenOptionsReasonChoice
    {
        /// <summary>anchor-hidden</summary>
        [JsonStringEnumMemberName("anchor-hidden")]
        AnchorHidden,

        /// <summary>caret-move</summary>
        [JsonStringEnumMemberName("caret-move")]
        CaretMove,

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

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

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

    /// <summary>The TriggerMenuChangeOptions&lt;TriggerMenuOpenChangeReason&gt; object.</summary>
    public sealed class TriggerMenuChangeOptionsObject : JsObject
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

        /// <summary>caret-move</summary>
        [JsonStringEnumMemberName("caret-move")]
        CaretMove,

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

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,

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

    /// <summary>The PopupResult&lt;TriggerMenuOpenChangeReason, never&gt; object.</summary>
    public sealed class PopupResultObject : JsObject
    {
        /// <summary>Why it closed, like `"escape-key"` or `"close-press"`. `"unmount"` when the component left the page while open, and `"imperative"` when the `signal` aborted.</summary>
        public Property<ApiOpenResultReasonChoice> Reason => Property<ApiOpenResultReasonChoice>(name: "reason");

        /// <summary>How the user closed it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` or `"programmatic"`.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");
    }

    /// <summary>The AbortSignal object.</summary>
    public sealed class AbortSignalObject : JsObject
    {

    }

    /// <summary>The TriggerMenuChangeOptions&lt;TriggerMenuOpenChangeReason&gt; &amp; { trigger?: string | undefined; signal?: AbortSignal | undefined; } object.</summary>
    public sealed class ApiOpenOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>The trigger to open, like `"/"`. Defaults to the first trigger.</summary>
        public Property<string?> Trigger => Property<string?>(name: "trigger", optional: true);

        /// <summary>Closes the menu, with reason `"imperative"`, when it aborts.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal", optional: true, nullable: true);

        /// <summary>Closes the menu, with reason `"imperative"`, when it aborts.</summary>
        public Property<AbortSignalObject?> SignalReference => Property<AbortSignalObject?>(name: "signal", optional: true);
    }

    /// <summary>The TriggerMatch object.</summary>
    public sealed class TriggerMatchObject : JsObject
    {
        /// <summary>The trigger's text, like `"@"`.</summary>
        public Property<string> Trigger => Property<string>(name: "trigger");

        /// <summary>Where the trigger starts.</summary>
        public Property<double> Start => Property<double>(name: "start");

        /// <summary>The caret: where the query ends.</summary>
        public Property<double> End => Property<double>(name: "end");

        /// <summary>The text between the trigger and the caret.</summary>
        public Property<string> Query => Property<string>(name: "query");
    }

    /// <summary>Data accepted by ApiGetMatchResult.</summary>
    public sealed record TriggerMatchData
    {
        /// <summary>The trigger's text, like `"@"`.</summary>
        [JsonPropertyName("trigger")]
        public required string Trigger { get; init; }

        /// <summary>Where the trigger starts.</summary>
        [JsonPropertyName("start")]
        public required double Start { get; init; }

        /// <summary>The caret: where the query ends.</summary>
        [JsonPropertyName("end")]
        public required double End { get; init; }

        /// <summary>The text between the trigger and the caret.</summary>
        [JsonPropertyName("query")]
        public required string Query { get; init; }
    }

    /// <summary>The values UI SDK accepts for ApiInsertContentValueStatus.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiInsertContentValueStatusChoice>))]
    public enum ApiInsertContentValueStatusChoice
    {
        /// <summary>pending</summary>
        [JsonStringEnumMemberName("pending")]
        Pending,

        /// <summary>unresolved</summary>
        [JsonStringEnumMemberName("unresolved")]
        Unresolved,
    }

    /// <summary>Data accepted by ApiInsertContentValue.</summary>
    public sealed record TokenData<TData>
    {
        /// <summary>Kind, like `"mention"`, `"file"` or `"skill"`.</summary>
        [JsonPropertyName("type")]
        public required string Type { get; init; }

        /// <summary>The id it stands for.</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }

        /// <summary>The text it shows, reads as and falls back to.</summary>
        [JsonPropertyName("label")]
        public required string Label { get; init; }

        /// <summary>Stable identity, generated when missing.</summary>
        [JsonPropertyName("id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Id { get; init; }

        /// <summary>`"pending"` while it loads, `"unresolved"` when it needs the user, like an ambiguous mention.</summary>
        [JsonPropertyName("status")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ApiInsertContentValueStatusChoice? Status { get; init; }

        /// <summary>What the chip renders from, like an icon or a run state. Never serialized.</summary>
        [JsonPropertyName("data")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public System.Collections.Generic.Dictionary<string, TData>? Data { get; init; }
    }

    /// <summary>The { isOpen: () =&gt; boolean; setOpen: (open: boolean, options?: TriggerMenuChangeOptions&lt;TriggerMenuOpenChangeReason&gt; | undefined) =&gt; boolean; ... 5 more ...; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>Whether the menu is open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes the menu. Opening needs a match; see `open()` for one that types the trigger.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes the menu. Opening needs a match; see `open()` for one that types the trigger.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<TriggerMenuChangeOptionsObject> @options) => Method<bool>([@open, (Arg<TriggerMenuChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens the menu for `trigger`, typing it at the caret first unless a match for it is already</summary>
        public MethodResult<PopupResultObject> Open() => MethodAsync<PopupResultObject>(name: "open");

        /// <summary>Opens the menu for `trigger`, typing it at the caret first unless a match for it is already</summary>
        public MethodResult<PopupResultObject> Open(TypedSource<ApiOpenOptionsObject> @options) => MethodAsync<PopupResultObject>([(Arg<ApiOpenOptionsObject>)@options], name: "open");

        /// <summary>Closes the menu. The match isn't dismissed, so typing in it opens it again.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the menu. The match isn't dismissed, so typing in it opens it again.</summary>
        public MethodResult<bool> Close(TypedSource<TriggerMenuChangeOptionsObject> @options) => Method<bool>([(Arg<TriggerMenuChangeOptionsObject>)@options], name: "close");

        /// <summary>The text after the trigger, or after the current argument's start. Empty while closed.</summary>
        public MethodResult<string> GetQuery() => Method<string>(name: "getQuery");

        /// <summary>The current match, or null.</summary>
        public MethodResult<TriggerMatchData?> GetMatch() => Method<TriggerMatchData?>(name: "getMatch");

        /// <summary>Replaces the current match with text or a token, or inserts at the caret without one.</summary>
        public void Insert<TData>(Arg<NativeWebChoice<string, TokenData<TData>>> @content) => Method([@content], name: "insert");

        /// <summary>Moves focus to the editor.</summary>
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

    /// <summary>The { text: string; offset: number; } object.</summary>
    public sealed class EditorTextBeforeAnswerTextOffsetObject : JsObject
    {
        /// <summary>Accesses text.</summary>
        public Property<string> Text => Property<string>(name: "text");

        /// <summary>Accesses offset.</summary>
        public Property<double> Offset => Property<double>(name: "offset");
    }

    /// <summary>Data accepted by EditorTextBeforeAnswer.</summary>
    public sealed record EditorTextBeforeAnswerTextOffsetData
    {
        /// <summary>text</summary>
        [JsonPropertyName("text")]
        public required string Text { get; init; }

        /// <summary>offset</summary>
        [JsonPropertyName("offset")]
        public required double Offset { get; init; }
    }

    /// <summary>Arguments passed to textBefore.</summary>
    public sealed class EditorTextBeforeArguments : JsObject
    {
        /// <summary>length</summary>
        public ReadOnly<double> Length => Argument<double>(0);
    }

    /// <summary>The TextRange object.</summary>
    public sealed class TextRangeObject : JsObject
    {
        /// <summary>Accesses start.</summary>
        public Property<double> Start => Property<double>(name: "start");

        /// <summary>Accesses end.</summary>
        public Property<double> End => Property<double>(name: "end");
    }

    /// <summary>Data accepted by EditorSelectionAnswer.</summary>
    public sealed record TextRangeData
    {
        /// <summary>start</summary>
        [JsonPropertyName("start")]
        public required double Start { get; init; }

        /// <summary>end</summary>
        [JsonPropertyName("end")]
        public required double End { get; init; }
    }

    /// <summary>Arguments passed to selection.</summary>
    public sealed class EditorSelectionArguments : JsObject
    {

    }

    /// <summary>The TextRect object.</summary>
    public sealed class TextRectObject : JsObject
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

    /// <summary>Data accepted by EditorRectAtAnswer.</summary>
    public sealed record TextRectData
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

    /// <summary>Arguments passed to rectAt.</summary>
    public sealed class EditorRectAtArguments : JsObject
    {
        /// <summary>offset</summary>
        public ReadOnly<double> Offset => Argument<double>(0);
    }

    /// <summary>The EditorReplaceOptions object.</summary>
    public sealed class EditorReplaceOptionsObject : JsObject
    {

    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class EditorSubscribeResultObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>The values UI SDK accepts for EditorSubscribeListenerChangeType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<EditorSubscribeListenerChangeTypeChoice>))]
    public enum EditorSubscribeListenerChangeTypeChoice
    {
        /// <summary>compositionend</summary>
        [JsonStringEnumMemberName("compositionend")]
        Compositionend,

        /// <summary>compositionstart</summary>
        [JsonStringEnumMemberName("compositionstart")]
        Compositionstart,

        /// <summary>input</summary>
        [JsonStringEnumMemberName("input")]
        Input,

        /// <summary>selection</summary>
        [JsonStringEnumMemberName("selection")]
        Selection,
    }

    /// <summary>The EditorChange object.</summary>
    public sealed class EditorChangeObject : JsObject
    {
        /// <summary>Accesses type.</summary>
        public Property<EditorSubscribeListenerChangeTypeChoice> Type => Property<EditorSubscribeListenerChangeTypeChoice>(name: "type");

        /// <summary>The text the edit put in, where `range` was.</summary>
        public Property<string> Inserted => Property<string>(name: "inserted", optional: true);

        /// <summary>The range the edit replaced, in offsets from before the edit.</summary>
        public TextRangeObject Range => LiveObject<TextRangeObject>(name: "range", optional: true);

        /// <summary>The range the edit replaced, in offsets from before the edit.</summary>
        public Property<TextRangeData> RangeData => Property<TextRangeData>(name: "range", optional: true);

        /// <summary>The range the edit replaced, in offsets from before the edit.</summary>
        public Property<TextRangeObject> RangeReference => Property<TextRangeObject>(name: "range", optional: true);

        /// <summary>Whether a person typed, pasted or dictated it. A collaborator's or a program's edit is `false`, and never opens a menu.</summary>
        public Property<bool> User => Property<bool>(name: "user", optional: true);
    }

    /// <summary>The values UI SDK accepts for EditorSubscribeListenerFunctionInvokeChangeValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<EditorSubscribeListenerFunctionInvokeChangeValueTypeChoice>))]
    public enum EditorSubscribeListenerFunctionInvokeChangeValueTypeChoice
    {
        /// <summary>input</summary>
        [JsonStringEnumMemberName("input")]
        Input,
    }

    /// <summary>Data accepted by EditorSubscribeListenerFunctionInvokeChangeValue.</summary>
    public sealed record EditorSubscribeListenerFunctionInvokeChangeValueInputData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required EditorSubscribeListenerFunctionInvokeChangeValueTypeChoice Type { get; init; }

        /// <summary>The text the edit put in, where `range` was.</summary>
        [JsonPropertyName("inserted")]
        public required string Inserted { get; init; }

        /// <summary>The range the edit replaced, in offsets from before the edit.</summary>
        [JsonPropertyName("range")]
        public required TextRangeData Range { get; init; }

        /// <summary>Whether a person typed, pasted or dictated it. A collaborator's or a program's edit is `false`, and never opens a menu.</summary>
        [JsonPropertyName("user")]
        public required bool User { get; init; }
    }

    /// <summary>The values UI SDK accepts for EditorSubscribeListenerFunctionInvokeChangeValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<EditorSubscribeListenerFunctionInvokeChangeValueTypeChoiceType>))]
    public enum EditorSubscribeListenerFunctionInvokeChangeValueTypeChoiceType
    {
        /// <summary>compositionend</summary>
        [JsonStringEnumMemberName("compositionend")]
        Compositionend,

        /// <summary>compositionstart</summary>
        [JsonStringEnumMemberName("compositionstart")]
        Compositionstart,

        /// <summary>selection</summary>
        [JsonStringEnumMemberName("selection")]
        Selection,
    }

    /// <summary>Data accepted by EditorSubscribeListenerFunctionInvokeChangeValue.</summary>
    public sealed record EditorSubscribeListenerFunctionInvokeChangeValueTypeData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required EditorSubscribeListenerFunctionInvokeChangeValueTypeChoiceType Type { get; init; }
    }

    /// <summary>The (change: EditorChange) =&gt; void object.</summary>
    public sealed class EditorSubscribeListenerFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke(Arg<NativeWebChoice<EditorSubscribeListenerFunctionInvokeChangeValueInputData, EditorSubscribeListenerFunctionInvokeChangeValueTypeData>> @change) => CallItself([@change]);
    }

    /// <summary>Arguments supplied to EditorSubscribeListener.</summary>
    public sealed class EditorSubscribeListenerInvocation : JsObject
    {
        /// <summary>change</summary>
        public EditorChangeObject Change => LiveObject<EditorChangeObject>("0");
    }

    /// <summary>Supplies a JavaScript listener for EditorSubscribeListener.</summary>
    public sealed class EditorSubscribeListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<EditorSubscribeListenerFunctionObject> Function => ReadOnly<EditorSubscribeListenerFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event<EditorSubscribeListenerInvocation> Invoked => Event<EditorSubscribeListenerInvocation>(name: "invoked");
    }

    /// <summary>Arguments passed to composing.</summary>
    public sealed class EditorComposingArguments : JsObject
    {

    }

    /// <summary>The (event?: Event | undefined) =&gt; void object.</summary>
    public sealed class EditorSubmitFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);

        /// <summary>Calls the function.</summary>
        public void Invoke(TypedSource<EventObject> @event) => CallItself([(Arg<EventObject>)@event]);
    }

    /// <summary>Arguments supplied to EditorSubmit.</summary>
    public sealed class EditorSubmitInvocation : JsObject
    {
        /// <summary>event</summary>
        public EventObject EventValue => LiveObject<EventObject>("0", optional: true);
    }

    /// <summary>Supplies a JavaScript listener for EditorSubmit.</summary>
    public sealed class EditorSubmitListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<EditorSubmitFunctionObject> Function => ReadOnly<EditorSubmitFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event<EditorSubmitInvocation> Invoked => Event<EditorSubmitInvocation>(name: "invoked");
    }

    /// <summary>The TextEditorAdapter object.</summary>
    public sealed class TextEditorAdapterObject : JsObject
    {
        /// <summary>The focused element that gets keys and the menu's ARIA. Undefined until it's in the page.</summary>
        public HTMLElementObject Element => LiveObject<HTMLElementObject>(name: "element", nullable: true);

        /// <summary>The focused element that gets keys and the menu's ARIA. Undefined until it's in the page.</summary>
        public ReadOnly<HTMLElementObject?> ElementReference => ReadOnly<HTMLElementObject?>(name: "element");

        /// <summary>Up to `length` characters before the caret, and the offset they start at. A token reads as U+FFFC.</summary>
        public Callback<EditorTextBeforeArguments, EditorTextBeforeAnswerTextOffsetData?> TextBefore => Callback<EditorTextBeforeArguments, EditorTextBeforeAnswerTextOffsetData?>(name: "textBefore");

        /// <summary>The selection as text offsets, or null while unfocused.</summary>
        public Callback<EditorSelectionArguments, TextRangeData?> Selection => Callback<EditorSelectionArguments, TextRangeData?>(name: "selection");

        /// <summary>The rectangle at a text offset, for anchoring.</summary>
        public Callback<EditorRectAtArguments, TextRectData?> RectAt => Callback<EditorRectAtArguments, TextRectData?>(name: "rectAt");

        /// <summary>Replaces a range with text or a token as one undoable step, and puts the caret after it.</summary>
        public void Replace<TData>(Arg<TextRangeData> @range, Arg<NativeWebChoice<string, TokenData<TData>>> @content) => Method([@range, @content], name: "replace");

        /// <summary>Replaces a range with text or a token as one undoable step, and puts the caret after it.</summary>
        public void Replace<TData>(Arg<TextRangeData> @range, Arg<NativeWebChoice<string, TokenData<TData>>> @content, TypedSource<EditorReplaceOptionsObject> @options) => Method([@range, @content, (Arg<EditorReplaceOptionsObject>)@options], name: "replace");

        /// <summary>Calls `listener` for text edits, caret moves and composition. Returns a cleanup.</summary>
        public EditorSubscribeResultObject Subscribe(TypedSource<EditorSubscribeListenerFunctionObject> @listener) => ReturnedObject<EditorSubscribeResultObject>([(Arg<EditorSubscribeListenerFunctionObject>)@listener], name: "subscribe");

        /// <summary>Whether an input method is composing.</summary>
        public Callback<EditorComposingArguments, bool> Composing => Callback<EditorComposingArguments, bool>(name: "composing");

        /// <summary>Whether `replace` accepts tokens.</summary>
        public Property<bool?> Tokens => Property<bool?>(name: "tokens", optional: true);

        /// <summary>Sends what's typed, like a form submit, for items that end with `after: "submit"`.</summary>
        public Property<EditorSubmitFunctionObject?> Submit => Property<EditorSubmitFunctionObject?>(name: "submit", optional: true);
    }

    /// <summary>The values UI SDK accepts for Status.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<StatusChoice>))]
    public enum StatusChoice
    {
        /// <summary>error</summary>
        [JsonStringEnumMemberName("error")]
        Error,

        /// <summary>idle</summary>
        [JsonStringEnumMemberName("idle")]
        Idle,

        /// <summary>loading</summary>
        [JsonStringEnumMemberName("loading")]
        Loading,
    }

    /// <summary>The values UI SDK accepts for TriggersItemBoundary.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TriggersItemBoundaryChoice>))]
    public enum TriggersItemBoundaryChoice
    {
        /// <summary>anywhere</summary>
        [JsonStringEnumMemberName("anywhere")]
        Anywhere,

        /// <summary>line</summary>
        [JsonStringEnumMemberName("line")]
        Line,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,

        /// <summary>word</summary>
        [JsonStringEnumMemberName("word")]
        Word,
    }

    /// <summary>The RegExp object.</summary>
    public sealed class RegExpObject : JsObject
    {

    }

    /// <summary>The values UI SDK accepts for TriggersItemItemsValueEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TriggersItemItemsValueEntryValueTypeChoice>))]
    public enum TriggersItemItemsValueEntryValueTypeChoice
    {
        /// <summary>separator</summary>
        [JsonStringEnumMemberName("separator")]
        Separator,
    }

    /// <summary>Data accepted by TriggersItemItemsValueEntryValue.</summary>
    public sealed record ListSeparatorData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required TriggersItemItemsValueEntryValueTypeChoice Type { get; init; }
    }

    /// <summary>The values UI SDK accepts for TriggersItemItemsValueEntryValueAfter.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TriggersItemItemsValueEntryValueAfterChoice>))]
    public enum TriggersItemItemsValueEntryValueAfterChoice
    {
        /// <summary>compose</summary>
        [JsonStringEnumMemberName("compose")]
        Compose,

        /// <summary>continue</summary>
        [JsonStringEnumMemberName("continue")]
        Continue,

        /// <summary>submit</summary>
        [JsonStringEnumMemberName("submit")]
        Submit,
    }

    /// <summary>The AsyncOptionsContext object.</summary>
    public sealed class AsyncOptionsContextObject : JsObject
    {
        /// <summary>Aborted when a newer load replaces this one. Pass it to `fetch`.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal");

        /// <summary>Aborted when a newer load replaces this one. Pass it to `fetch`.</summary>
        public Property<AbortSignalObject> SignalReference => Property<AbortSignalObject>(name: "signal");

        /// <summary>Which page to load: 0 first, then 1, 2… from `loadMore()`.</summary>
        public Property<double> Page => Property<double>(name: "page");
    }

    /// <summary>The values UI SDK accepts for TriggersItemFilter.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TriggersItemFilterChoice>))]
    public enum TriggersItemFilterChoice
    {
        /// <summary>contains</summary>
        [JsonStringEnumMemberName("contains")]
        Contains,

        /// <summary>startsWith</summary>
        [JsonStringEnumMemberName("startsWith")]
        StartsWith,
    }

    /// <summary>The ListItem&lt;string&gt; object.</summary>
    public sealed class ListItemObject : JsObject
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>The text shown and matched by typeahead and filtering. A select's trigger shows it once chosen.</summary>
        public Property<string> Label => Property<string>(name: "label");

        /// <summary>More words filtering matches, like `["team"]` for a plan called Pro.</summary>
        public Property<string[]?> Keywords => Property<string[]?>(name: "keywords", optional: true);

        /// <summary>Keeps the item from being chosen. The keyboard skips it, like in a native select.</summary>
        public Property<bool?> Disabled => Property<bool?>(name: "disabled", optional: true);
    }

    /// <summary>Arguments passed to filter.</summary>
    public sealed class TriggersItemFilterCallbackArguments : JsObject
    {
        /// <summary>item</summary>
        public ReadOnly<ListItemObject> Item => Argument<ListItemObject>(0);

        /// <summary>query</summary>
        public ReadOnly<string> Query => Argument<string>(1);
    }

    /// <summary>The TriggerArgument object.</summary>
    public sealed class TriggerArgumentObject : JsObject
    {
        /// <summary>The name it's reported under in `details.arguments`.</summary>
        public Property<string> Name => Property<string>(name: "name");

        /// <summary>Ghost text shown at the caret until it's typed. Defaults to `&lt;name&gt;`.</summary>
        public Property<string?> Hint => Property<string?>(name: "hint", optional: true);

        /// <summary>Whether Enter can finish the command without it.</summary>
        public Property<bool?> Required => Property<bool?>(name: "required", optional: true);

        /// <summary>Whether text that matches no suggestion is accepted, like a combobox's custom value.</summary>
        public Property<bool?> AllowCustomValue => Property<bool?>(name: "allowCustomValue", optional: true);
    }

    /// <summary>The TriggerMenuDataItem&lt;string&gt; object.</summary>
    public sealed class TriggerMenuDataItemObject : JsObject
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>The text shown and matched by typeahead and filtering. A select's trigger shows it once chosen.</summary>
        public Property<string> Label => Property<string>(name: "label");

        /// <summary>More words filtering matches, like `["team"]` for a plan called Pro.</summary>
        public Property<string[]?> Keywords => Property<string[]?>(name: "keywords", optional: true);

        /// <summary>Keeps the item from being chosen. The keyboard skips it, like in a native select.</summary>
        public Property<bool?> Disabled => Property<bool?>(name: "disabled", optional: true);

        /// <summary>After choosing it: `"compose"` closes the menu, `"continue"` keeps it open and lists the same</summary>
        public Property<TriggersItemItemsValueEntryValueAfterChoice?> After => Property<TriggersItemItemsValueEntryValueAfterChoice?>(name: "after", optional: true);

        /// <summary>Typed arguments asked for in order once it's chosen, like `/model &lt;name&gt;`.</summary>
        public LiveObjects<TriggerArgumentObject> Arguments => LiveObjects<TriggerArgumentObject>(name: "arguments", optional: true, nullable: true);

        /// <summary>Typed arguments asked for in order once it's chosen, like `/model &lt;name&gt;`.</summary>
        public Property<TriggerArgumentObject[]?> ArgumentsReference => Property<TriggerArgumentObject[]?>(name: "arguments", optional: true);
    }

    /// <summary>The { match: TriggerMatch; arguments: Record&lt;string, string&gt;; } object.</summary>
    public sealed class TriggersItemInsertDetailsMatchArgumentsObject : JsObject
    {
        /// <summary>Accesses match.</summary>
        public TriggerMatchObject Match => LiveObject<TriggerMatchObject>(name: "match");

        /// <summary>Accesses match.</summary>
        public Property<TriggerMatchData> MatchData => Property<TriggerMatchData>(name: "match");

        /// <summary>Accesses match.</summary>
        public Property<TriggerMatchObject> MatchReference => Property<TriggerMatchObject>(name: "match");

        /// <summary>Accesses arguments.</summary>
        public Property<System.Collections.Generic.Dictionary<string, string>> Arguments => Property<System.Collections.Generic.Dictionary<string, string>>(name: "arguments");
    }

    /// <summary>Data accepted by TriggersItemInsertDetails.</summary>
    public sealed record TriggersItemInsertDetailsMatchArgumentsData
    {
        /// <summary>match</summary>
        [JsonPropertyName("match")]
        public required TriggerMatchData Match { get; init; }

        /// <summary>arguments</summary>
        [JsonPropertyName("arguments")]
        public required System.Collections.Generic.Dictionary<string, string> Arguments { get; init; }
    }

    /// <summary>The TriggerDefinition&lt;string&gt; object.</summary>
    public sealed class TriggerDefinitionObject : JsObject
    {
        /// <summary>The text that starts a match: `"@"`, `"/"`, `"#"`, or several characters like `"[["`.</summary>
        public Property<string> Char => Property<string>(name: "char");

        /// <summary>Where a match may start.</summary>
        public Property<TriggersItemBoundaryChoice?> Boundary => Property<TriggersItemBoundaryChoice?>(name: "boundary", optional: true);

        /// <summary>Whether the query may contain spaces, or up to how many words, like `@next Wednesday`.</summary>
        public Property<NativeWebChoice<double, bool>?> Spaces => Property<NativeWebChoice<double, bool>?>(name: "spaces", optional: true);

        /// <summary>Characters a query may contain, tested one at a time.</summary>
        public RegExpObject Pattern => LiveObject<RegExpObject>(name: "pattern", optional: true, nullable: true);

        /// <summary>Characters a query may contain, tested one at a time.</summary>
        public Property<RegExpObject?> PatternReference => Property<RegExpObject?>(name: "pattern", optional: true);

        /// <summary>The longest query before the match ends.</summary>
        public Property<double?> MaxLength => Property<double?>(name: "maxLength", optional: true);

        /// <summary>The kind of token choosing an item inserts, where the editor takes tokens.</summary>
        public Property<string?> Type => Property<string?>(name: "type", optional: true);

        /// <summary>How typing narrows data items. Loaded items aren't filtered.</summary>
        public Property<bool?> FilterBoolean => Property<bool?>(name: "filter", optional: true);

        /// <summary>How typing narrows data items. Loaded items aren't filtered.</summary>
        public Property<TriggersItemFilterChoice?> FilterAsChoice => Property<TriggersItemFilterChoice?>(name: "filter", optional: true);

        /// <summary>How typing narrows data items. Loaded items aren't filtered.</summary>
        public Callback<TriggersItemFilterCallbackArguments, NativeWebChoice<double, bool>> FilterCallback => Callback<TriggersItemFilterCallbackArguments, NativeWebChoice<double, bool>>(name: "filter", optional: true);

        /// <summary>What replaces the trigger and query. Defaults to a token where the editor takes tokens, else the trigger, the label and a space.</summary>
        public MethodResult<NativeWebChoice<string, TokenData<TData>>> Insert<TData>(TypedSource<TriggerMenuDataItemObject> @item, Arg<TriggersItemInsertDetailsMatchArgumentsData> @details) => Method<NativeWebChoice<string, TokenData<TData>>>([(Arg<TriggerMenuDataItemObject>)@item, @details], name: "insert", optional: true);
    }

    /// <summary>The values UI SDK accepts for DismissattemptEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DismissattemptEventDetailReasonChoice>))]
    public enum DismissattemptEventDetailReasonChoice
    {
        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,
    }

    /// <summary>The MouseEvent | KeyboardEvent object.</summary>
    public sealed class DismissattemptEventDetailEventObject : JsObject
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

    /// <summary>The { reason: "outside-press"; event?: MouseEvent | undefined; } | { reason: "escape-key"; event?: KeyboardEvent | undefined; } object.</summary>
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

    /// <summary>The UiDismissAttemptEvent&lt;TriggerMenuDismissReason&gt; object.</summary>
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

    /// <summary>The Omit&lt;TriggerMenuSelectDetails&lt;string&gt;, "preventDefault" | "defaultPrevented"&gt; &amp; { value: string; } object.</summary>
    public sealed class ItemselectDetail : JsObject
    {
        /// <summary>The trigger that opened the menu, like `"@"`.</summary>
        public Property<string> Trigger => Property<string>(name: "trigger");

        /// <summary>The trigger, the query and their range in the text, which the insertion replaces.</summary>
        public TriggerMatchObject Match => LiveObject<TriggerMatchObject>(name: "match");

        /// <summary>The trigger, the query and their range in the text, which the insertion replaces.</summary>
        public Property<TriggerMatchData> MatchData => Property<TriggerMatchData>(name: "match");

        /// <summary>The trigger, the query and their range in the text, which the insertion replaces.</summary>
        public Property<TriggerMatchObject> MatchReference => Property<TriggerMatchObject>(name: "match");

        /// <summary>The chosen item.</summary>
        public TriggerMenuDataItemObject Item => LiveObject<TriggerMenuDataItemObject>(name: "item");

        /// <summary>The chosen item.</summary>
        public Property<TriggerMenuDataItemObject> ItemReference => Property<TriggerMenuDataItemObject>(name: "item");

        /// <summary>The key or click that chose it.</summary>
        public DismissattemptEventDetailEventObject EventValue => LiveObject<DismissattemptEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The key or click that chose it.</summary>
        public Property<DismissattemptEventDetailEventObject?> EventValueReference => Property<DismissattemptEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user chose it.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Replaces the match with your own text or token now, instead of the default insertion.</summary>
        public void Insert<TData>(Arg<NativeWebChoice<string, TokenData<TData>>> @content) => Method([@content], name: "insert");

        /// <summary>The arguments typed or chosen for it, by name.</summary>
        public Property<System.Collections.Generic.Dictionary<string, string>> Arguments => Property<System.Collections.Generic.Dictionary<string, string>>(name: "arguments");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The CustomEvent&lt;Omit&lt;TriggerMenuSelectDetails&lt;string&gt;, "preventDefault" | "defaultPrevented"&gt; &amp; { value: string; }&gt; object.</summary>
    public sealed class ItemselectEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ItemselectDetail Detail => LiveObject<ItemselectDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ItemselectDetail> DetailReference => ReadOnly<ItemselectDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The Event | PointerEvent | MouseEvent | FocusEvent | KeyboardEvent | SubmitEvent object.</summary>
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

    /// <summary>The UiChangeDetail&lt;boolean, ChangeDetails&lt;TriggerMenuOpenChangeReason&gt; &amp; { trigger: string | null; }&gt; object.</summary>
    public sealed class OpenChangeDetail : JsObject
    {
        /// <summary>Accesses trigger.</summary>
        public Property<string?> Trigger => Property<string?>(name: "trigger");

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
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiDetailedChangeEvent&lt;boolean, ChangeDetails&lt;TriggerMenuOpenChangeReason&gt; &amp; { trigger: string | null; }&gt; object.</summary>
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

    /// <summary>The values UI SDK accepts for QuerychangeEventDetailReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<QuerychangeEventDetailReasonChoice>))]
    public enum QuerychangeEventDetailReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,
    }

    /// <summary>The Event | MouseEvent | KeyboardEvent object.</summary>
    public sealed class QuerychangeEventDetailEventObject : JsObject
    {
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

        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail", optional: true);

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The UiChangeDetail&lt;string, ChangeDetails&lt;TriggerMenuQueryChangeReason&gt; &amp; { trigger: string; argument?: string | undefined; }&gt; object.</summary>
    public sealed class QueryChangeDetail : JsObject
    {
        /// <summary>Accesses trigger.</summary>
        public Property<string> Trigger => Property<string>(name: "trigger");

        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<QuerychangeEventDetailReasonChoice> Reason => Property<QuerychangeEventDetailReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public QuerychangeEventDetailEventObject EventValue => LiveObject<QuerychangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<QuerychangeEventDetailEventObject?> EventValueReference => Property<QuerychangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses argument.</summary>
        public Property<string?> Argument => Property<string?>(name: "argument", optional: true);

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;string, ChangeDetails&lt;TriggerMenuQueryChangeReason&gt; &amp; { trigger: string; argument?: string | undefined; }&gt; object.</summary>
    public sealed class QueryChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public QueryChangeDetail Detail => LiveObject<QueryChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<QueryChangeDetail> DetailReference => ReadOnly<QueryChangeDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-trigger-menu element.</summary>
public sealed partial class NativeWebTriggerMenuMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu");

    internal NativeWebTriggerMenuMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebTriggerMenuMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Whether the menu is open. Pass it to control it; it shows only while there's a match.</summary>
    public NativeWebTriggerMenuMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>What screen readers hear once an `select` Promise has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebTriggerMenuMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>Whether items that come from outside are loading or failed, for the status and empty parts. Loaders report their own.</summary>
    public NativeWebTriggerMenuMarkup Status(NativeWebTriggerMenuStatusOption value)
    {
        Markup.Set("status", value switch
        {
            NativeWebTriggerMenuStatusOption.Error => "error",
            NativeWebTriggerMenuStatusOption.Idle => "idle",
            NativeWebTriggerMenuStatusOption.Loading => "loading",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether the first match is highlighted so Enter and Tab choose it. Visual only: screen readers hear about it once an arrow key moves the highlight, so typed characters keep being echoed.</summary>
    public NativeWebTriggerMenuMarkup AutoHighlight(bool value)
    {
        Markup.Boolean("auto-highlight", value);
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public NativeWebTriggerMenuMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Reopens a match dismissed with Escape, with the caret in it.</summary>
    public NativeWebTriggerMenuMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public NativeWebTriggerMenuMarkup Dismissible(bool value)
    {
        Markup.Boolean("dismissible", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebTriggerMenuMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-trigger-menu-content in the documented composition.</summary>
    public NativeWebTriggerMenuMarkup Content(Action<NativeWebTriggerMenuContentMarkup> configure)
    {
        var part = new NativeWebTriggerMenuContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-trigger-menu-input in the documented composition.</summary>
    public NativeWebTriggerMenuMarkup Input(Action<NativeWebTriggerMenuInputMarkup> configure)
    {
        var part = new NativeWebTriggerMenuInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-trigger-menu-status in the documented composition.</summary>
    public NativeWebTriggerMenuMarkup Status(Action<NativeWebTriggerMenuStatusMarkup> configure)
    {
        var part = new NativeWebTriggerMenuStatusMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for status.</summary>
public enum NativeWebTriggerMenuStatusOption
{
    /// <summary>error</summary>
    Error,
    /// <summary>idle</summary>
    Idle,
    /// <summary>loading</summary>
    Loading
}

/// <summary>Part of `&lt;ui-trigger-menu&gt;`.</summary>
public sealed partial class NativeWebTriggerMenuContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the list lines up with the trigger along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Shift along the anchor, in pixels. Shift along the text, in pixels.</summary>
    public Property<double?> AlignOffset => Property<double?>(name: "alignOffset");

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public Property<string?> Anchor => Property<string?>(name: "anchor");

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public Property<double?> ArrowPadding => Property<double?>(name: "arrowPadding");

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public Property<double?> CollisionPadding => Property<double?>(name: "collisionPadding");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<string?> Container => Property<string?>(name: "container");

    /// <summary>Whether the list stays in the page, hidden, while closed.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the list opens on.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the line of text and the list, in pixels.</summary>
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

/// <summary>Builds the server-rendered ui-trigger-menu-content element.</summary>
public sealed partial class NativeWebTriggerMenuContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-content");

    internal NativeWebTriggerMenuContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the list opens on.</summary>
    public NativeWebTriggerMenuContentMarkup Side(NativeWebTriggerMenuContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebTriggerMenuContentSideOption.Top => "top",
            NativeWebTriggerMenuContentSideOption.Bottom => "bottom",
            NativeWebTriggerMenuContentSideOption.Left => "left",
            NativeWebTriggerMenuContentSideOption.Right => "right",
            NativeWebTriggerMenuContentSideOption.Start => "start",
            NativeWebTriggerMenuContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the list lines up with the trigger along that side.</summary>
    public NativeWebTriggerMenuContentMarkup Align(NativeWebTriggerMenuContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebTriggerMenuContentAlignOption.Center => "center",
            NativeWebTriggerMenuContentAlignOption.Start => "start",
            NativeWebTriggerMenuContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the line of text and the list, in pixels.</summary>
    public NativeWebTriggerMenuContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the text, in pixels.</summary>
    public NativeWebTriggerMenuContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebTriggerMenuContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebTriggerMenuContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebTriggerMenuContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebTriggerMenuContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Whether the list stays in the page, hidden, while closed.</summary>
    public NativeWebTriggerMenuContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-trigger-menu-empty in the documented composition.</summary>
    public NativeWebTriggerMenuContentMarkup Empty(Action<NativeWebTriggerMenuEmptyMarkup> configure)
    {
        var part = new NativeWebTriggerMenuEmptyMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-trigger-menu-list in the documented composition.</summary>
    public NativeWebTriggerMenuContentMarkup List(Action<NativeWebTriggerMenuListMarkup> configure)
    {
        var part = new NativeWebTriggerMenuListMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebTriggerMenuContentSideOption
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
public enum NativeWebTriggerMenuContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-trigger-menu&gt;`.</summary>
public sealed partial class NativeWebTriggerMenuEmpty : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-trigger-menu-empty element.</summary>
public sealed partial class NativeWebTriggerMenuEmptyMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-empty");

    internal NativeWebTriggerMenuEmptyMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuEmptyMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuEmptyMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuEmptyMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuEmptyMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuEmptyMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-trigger-menu&gt;`.</summary>
public sealed partial class NativeWebTriggerMenuGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-trigger-menu-group element.</summary>
public sealed partial class NativeWebTriggerMenuGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-group");

    internal NativeWebTriggerMenuGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-trigger-menu&gt;`.</summary>
public sealed partial class NativeWebTriggerMenuGroupLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-trigger-menu-group-label element.</summary>
public sealed partial class NativeWebTriggerMenuGroupLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-group-label");

    internal NativeWebTriggerMenuGroupLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuGroupLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuGroupLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuGroupLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuGroupLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuGroupLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Without content, the hint shows the arguments to type.</summary>
public sealed partial class NativeWebTriggerMenuHint : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-trigger-menu-hint element.</summary>
public sealed partial class NativeWebTriggerMenuHintMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-hint");

    internal NativeWebTriggerMenuHintMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuHintMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuHintMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuHintMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuHintMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuHintMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the field stays a real textarea or input.</summary>
public sealed partial class NativeWebTriggerMenuInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-trigger-menu-input element.</summary>
public sealed partial class NativeWebTriggerMenuInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-input");

    internal NativeWebTriggerMenuInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-trigger-menu&gt;`.</summary>
public sealed partial class NativeWebTriggerMenuItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Keeps the item from being chosen. It can still be highlighted, as the listbox pattern asks.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>More words filtering matches.</summary>
    public Property<string[]?> Keywords => Property<string[]?>(name: "keywords");

    /// <summary>The text inserted and matched, when the content isn't plain text.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>What `select` receives when the item is chosen.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-trigger-menu-item element.</summary>
public sealed partial class NativeWebTriggerMenuItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-item");

    internal NativeWebTriggerMenuItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>What `select` receives when the item is chosen.</summary>
    public NativeWebTriggerMenuItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The text inserted and matched, when the content isn't plain text.</summary>
    public NativeWebTriggerMenuItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>More words filtering matches. In the attribute, separate values with commas.</summary>
    public NativeWebTriggerMenuItemMarkup Keywords(string value)
    {
        Markup.Set("keywords", value);
        return this;
    }

    /// <summary>Keeps the item from being chosen. It can still be highlighted, as the listbox pattern asks.</summary>
    public NativeWebTriggerMenuItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>An icon inside a suggestion. Screen readers and filtering skip it.</summary>
public sealed partial class NativeWebTriggerMenuItemIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-trigger-menu-item-icon element.</summary>
public sealed partial class NativeWebTriggerMenuItemIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-item-icon");

    internal NativeWebTriggerMenuItemIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuItemIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuItemIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuItemIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebTriggerMenuItemIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuItemIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuItemIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-trigger-menu&gt;`.</summary>
public sealed partial class NativeWebTriggerMenuList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-trigger-menu-list element.</summary>
public sealed partial class NativeWebTriggerMenuListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-list");

    internal NativeWebTriggerMenuListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-trigger-menu-item in the documented composition.</summary>
    public NativeWebTriggerMenuListMarkup Item(Action<NativeWebTriggerMenuItemMarkup> configure)
    {
        var part = new NativeWebTriggerMenuItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-trigger-menu&gt;`.</summary>
public sealed partial class NativeWebTriggerMenuSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-trigger-menu-separator element.</summary>
public sealed partial class NativeWebTriggerMenuSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-separator");

    internal NativeWebTriggerMenuSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Without content, the status says the count and the keys.</summary>
public sealed partial class NativeWebTriggerMenuStatus : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-trigger-menu-status element.</summary>
public sealed partial class NativeWebTriggerMenuStatusMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-trigger-menu-status");

    internal NativeWebTriggerMenuStatusMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTriggerMenuStatusMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTriggerMenuStatusMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTriggerMenuStatusMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-trigger-menu&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTriggerMenuStatusMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTriggerMenuStatusMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
