using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Choose one value or several from a popup list.</summary>
public sealed partial class NativeWebSelect
{
    /// <summary>What screen readers hear after typing pauses in the search field, when no `SelectStatus` is rendered. Return null for nothing.</summary>
    public Callback<ListAnnouncementObject, string?> Announcement => Callback<ListAnnouncementObject, string?>(name: "announcement", optional: true);

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether the list is open. `setOpen()`: Opens or closes the list. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the select leaves the page. `close()`: Closes the list. Returns false when the close was canceled or it was already closed. `toggle()`: Opens the list when it's closed, and closes it when it's open. Returns false when the change was canceled. `getValue()`: The selected value. `setValue()`: Selects a value, as a user would. A disabled or read-only select ignores it. Returns false when the change was canceled, ignored or the value was already selected. `clear()`: Selects nothing: `null`, or an empty list with `multiple`. Returns false when nothing changed. `getQuery()`: The text in the search field. `setQuery()`: Changes the text in the search field, which filters the list. Returns false when nothing changed. `focus()`: Moves focus to the trigger.</summary>
    public SelectControllerObject Api => LiveObject<SelectControllerObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `isOpen()`: Whether the list is open. `setOpen()`: Opens or closes the list. Returns false when the change was canceled or it was already open or closed. `open()`: Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never rejects: on the next close from any source, when `signal` aborts, or with reason `"unmount"` when the select leaves the page. `close()`: Closes the list. Returns false when the close was canceled or it was already closed. `toggle()`: Opens the list when it's closed, and closes it when it's open. Returns false when the change was canceled. `getValue()`: The selected value. `setValue()`: Selects a value, as a user would. A disabled or read-only select ignores it. Returns false when the change was canceled, ignored or the value was already selected. `clear()`: Selects nothing: `null`, or an empty list with `multiple`. Returns false when nothing changed. `getQuery()`: The text in the search field. `setQuery()`: Changes the text in the search field, which filters the list. Returns false when nothing changed. `focus()`: Moves focus to the trigger.</summary>
    public ReadOnly<SelectControllerObject> ApiReference => ReadOnly<SelectControllerObject>(name: "api");

    /// <summary>A hint for the browser's autofill, like `"country"`.</summary>
    public Property<string?> AutoComplete => Property<string?>(name: "autoComplete");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public ContainerObject Container => LiveObject<ContainerObject>(name: "container", nullable: true);

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public Property<ContainerObject?> ContainerReference => Property<ContainerObject?>(name: "container");

    /// <summary>Opens, closes, reads and sets the select from anywhere. Create one with `createSelectController()`.</summary>
    public SelectControllerObjectType Controller => LiveObject<SelectControllerObjectType>(name: "controller", optional: true, nullable: true);

    /// <summary>Opens, closes, reads and sets the select from anywhere. Create one with `createSelectController()`.</summary>
    public Property<SelectControllerObjectType?> ControllerReference => Property<SelectControllerObjectType?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the list starts open, when uncontrolled.</summary>
    public Property<bool> DefaultOpen => Property<bool>(name: "defaultOpen");

    /// <summary>The search field's text at first, when uncontrolled.</summary>
    public Property<string?> DefaultQuery => Property<string?>(name: "defaultQuery");

    /// <summary>The value or values selected at first, when uncontrolled. A form reset returns to it.</summary>
    public Property<TValue> DefaultValue<TValue>() => Property<TValue>(name: "defaultValue");

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public Property<bool> Dismissible => Property<bool>(name: "dismissible");

    /// <summary>Items shown instead of `items` while the search field is empty, like recent choices. Groups work, like `{ type: "group", label: "Recent", items }`. Needs `items` and a `SelectInput`.</summary>
    public Property<ListDataList<TData>?> EmptyItems<TData>() => Property<ListDataList<TData>?>(name: "emptyItems", optional: true);

    /// <summary>How a `SelectInput` narrows the list: `"contains"`, `"startsWith"`, a function of the item and the text, whose numeric result also sorts data items, or `false` to keep every item, for results a server already filtered.</summary>
    public Property<bool?> FilterBoolean => Property<bool?>(name: "filter", optional: true);

    /// <summary>How a `SelectInput` narrows the list: `"contains"`, `"startsWith"`, a function of the item and the text, whose numeric result also sorts data items, or `false` to keep every item, for results a server already filtered.</summary>
    public Property<FilterChoice?> FilterAsChoice => Property<FilterChoice?>(name: "filter", optional: true);

    /// <summary>How a `SelectInput` narrows the list: `"contains"`, `"startsWith"`, a function of the item and the text, whose numeric result also sorts data items, or `false` to keep every item, for results a server already filtered.</summary>
    public Callback<FilterCallbackArguments, NativeWebChoice<double, bool>> FilterCallback => Callback<FilterCallbackArguments, NativeWebChoice<double, bool>>(name: "filter", optional: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>Whether an item's value is the selected value, for object values that aren't the same object.</summary>
    public Callback<IsItemEqualToValueArguments, bool> IsItemEqualToValue => Callback<IsItemEqualToValueArguments, bool>(name: "isItemEqualToValue", optional: true);

    /// <summary>The text a value shows in the trigger, for values whose item isn't rendered, like async results.</summary>
    public Callback<ItemToLabelArguments, string> ItemToLabel => Callback<ItemToLabelArguments, string>(name: "itemToLabel", optional: true);

    /// <summary>The string an item's value submits as and is identified by, for object values. Strings pass through, and objects use their `value` or `id`.</summary>
    public Callback<ItemToValueArguments, string> ItemToValue => Callback<ItemToValueArguments, string>(name: "itemToValue", optional: true);

    /// <summary>The items as data. Renders the content for you.</summary>
    public Property<ListDataList<TData>?> ItemData<TData>() => Property<ListDataList<TData>?>(name: "items", optional: true);

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>`"pointer"`: an outside press only closes the list. `true`: also locks scroll and makes the rest of the page inert. `false`: outside presses reach what they hit.</summary>
    public Property<NativeWebChoice<ModalChoice, bool>?> Modal => Property<NativeWebChoice<ModalChoice, bool>?>(name: "modal");

    /// <summary>Whether several items can be selected.</summary>
    public Property<bool> Multiple => Property<bool>(name: "multiple");

    /// <summary>The name the value submits under. Without one, the select submits nothing.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Whether the list is open. Pass it to control it.</summary>
    public Property<bool> Open => Property<bool>(name: "open");

    /// <summary>What the value shows while nothing is selected.</summary>
    public Property<string?> Placeholder => Property<string?>(name: "placeholder");

    /// <summary>How the list presents. `"sheet"` slides it up from the bottom of the screen, where it can be swiped away, and `"auto"` does that on small touch screens. Decided each time it opens; the server renders `"popover"` for `"auto"`.</summary>
    public Property<PresentationChoice?> Presentation => Property<PresentationChoice?>(name: "presentation");

    /// <summary>The text in the search field.</summary>
    public Property<string> Query => Property<string>(name: "query");

    /// <summary>Keeps the select focusable and its value submitted, but stops changes.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Blocks form submission until a value is selected, with the browser's own message.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>Whether results are loading or failed, for the status and empty parts. Sets `aria-busy` on the list while loading.</summary>
    public Property<StatusChoice?> Status => Property<StatusChoice?>(name: "status");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The selected value. A string names an item by its key, comma-separated with `multiple`.</summary>
    public Property<TValue> ValueAs<TValue>() => Property<TValue>(name: "value");

    /// <summary>Keeps focus on the trigger while the list is open, as on a native select: arrow keys, Home, End and typing move the highlight, and the trigger points at the highlighted item with `aria-activedescendant`. A search field in the list still takes focus.</summary>
    public Property<bool> VirtualFocus => Property<bool>(name: "virtualFocus");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs when `dismissible` refused a dismissal made on purpose: Escape, an outside press, back or a swipe. Focus or the window leaving is refused without it. Ask "Discard changes?" here.</summary>
    public Event<DismissAttemptEventArgs> DismissAttempt => Event<DismissAttemptEventArgs>("dismissattempt");

    /// <summary>Runs when the highlight moves, with the item's index among the visible items, so a virtualized list can scroll to it.</summary>
    public Event<HighlightEventArgs> Highlight => Event<HighlightEventArgs>("highlight");

    /// <summary>Runs when the highlight or scrolling reaches the last item, so the next page can load, like `createAsyncOptions`'s `loadMore`. Not again for the same items, unless the last load failed.</summary>
    public Event<LoadMoreEventArgs> LoadMore => Event<LoadMoreEventArgs>("loadmore");

    /// <summary>Runs when the list wants to open or close. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<OpenChangeEventArgs> OpenChange => Event<OpenChangeEventArgs>("openchange");

    /// <summary>Runs once the list has finished opening or closing, after any animation.</summary>
    public Event<OpenChangeCompleteEventArgs> OpenChangeComplete => Event<OpenChangeCompleteEventArgs>("openchangecomplete");

    /// <summary>Runs when the search field's text wants to change: typing, or closing the list, which empties it.</summary>
    public Event<QueryChangeEventArgs> QueryChange => Event<QueryChangeEventArgs>("querychange");

    /// <summary>Runs when a user, a form reset or a controller wants to change the value. `event.detail.reason` says why, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChangeEvent => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for AnnouncementChangeType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AnnouncementChangeTypeChoice>))]
    public enum AnnouncementChangeTypeChoice
    {
        /// <summary>removed</summary>
        [JsonStringEnumMemberName("removed")]
        Removed,

        /// <summary>results</summary>
        [JsonStringEnumMemberName("results")]
        Results,
    }

    /// <summary>The ListAnnouncement object.</summary>
    public sealed class ListAnnouncementObject : JsObject
    {
        /// <summary>Accesses type.</summary>
        public Property<AnnouncementChangeTypeChoice> Type => Property<AnnouncementChangeTypeChoice>(name: "type");

        /// <summary>How many items match.</summary>
        public Property<double> Count => Property<double>(name: "count", optional: true);

        /// <summary>The text they match.</summary>
        public Property<string> Query => Property<string>(name: "query", optional: true);

        /// <summary>Whether results are still loading.</summary>
        public Property<bool> Loading => Property<bool>(name: "loading", optional: true);

        /// <summary>The label of the value that was removed.</summary>
        public Property<string> Label => Property<string>(name: "label", optional: true);
    }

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

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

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

    /// <summary>The SelectChangeOptions&lt;SelectOpenChangeReason&gt; object.</summary>
    public sealed class SelectChangeOptionsObject : JsObject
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

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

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

    /// <summary>The PopupResult&lt;SelectOpenChangeReason, never&gt; object.</summary>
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

    /// <summary>The SelectChangeOptions&lt;SelectOpenChangeReason&gt; &amp; { signal?: AbortSignal | undefined; } object.</summary>
    public sealed class ApiOpenOptionsReasonEventSignalObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetOpenOptionsReasonChoice?> Reason => Property<ApiSetOpenOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Closes the list, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public AbortSignalObject Signal => LiveObject<AbortSignalObject>(name: "signal", optional: true, nullable: true);

        /// <summary>Closes the list, with reason `"imperative"`, when it aborts. An already aborted signal never opens it.</summary>
        public Property<AbortSignalObject?> SignalReference => Property<AbortSignalObject?>(name: "signal", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>clear-press</summary>
        [JsonStringEnumMemberName("clear-press")]
        ClearPress,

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

    /// <summary>The SelectChangeOptions&lt;SelectValueChangeReason&gt; object.</summary>
    public sealed class SelectChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetValueOptionsReasonChoice?> Reason => Property<ApiSetValueOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetQueryOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetQueryOptionsReasonChoice>))]
    public enum ApiSetQueryOptionsReasonChoice
    {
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

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>outside-press</summary>
        [JsonStringEnumMemberName("outside-press")]
        OutsidePress,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>trigger-press</summary>
        [JsonStringEnumMemberName("trigger-press")]
        TriggerPress,

        /// <summary>window-blur</summary>
        [JsonStringEnumMemberName("window-blur")]
        WindowBlur,
    }

    /// <summary>The SelectChangeOptions&lt;SelectQueryChangeReason&gt; object.</summary>
    public sealed class SelectChangeOptionsObjectTypeType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetQueryOptionsReasonChoice?> Reason => Property<ApiSetQueryOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The SelectController&lt;unknown, boolean&gt; object.</summary>
    public sealed class SelectControllerObject : JsObject
    {
        /// <summary>Whether the list is open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes the list. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes the list. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<SelectChangeOptionsObject> @options) => Method<bool>([@open, (Arg<SelectChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open() => MethodAsync<PopupResultObject>(name: "open");

        /// <summary>Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open(TypedSource<ApiOpenOptionsReasonEventSignalObject> @options) => MethodAsync<PopupResultObject>([(Arg<ApiOpenOptionsReasonEventSignalObject>)@options], name: "open");

        /// <summary>Closes the list. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the list. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<SelectChangeOptionsObject> @options) => Method<bool>([(Arg<SelectChangeOptionsObject>)@options], name: "close");

        /// <summary>Opens the list when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens the list when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle(TypedSource<SelectChangeOptionsObject> @options) => Method<bool>([(Arg<SelectChangeOptionsObject>)@options], name: "toggle");

        /// <summary>The selected value.</summary>
        public MethodResult<TResult> GetValue<TResult>() => Method<TResult>(name: "getValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only select ignores it. Returns false when</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only select ignores it. Returns false when</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value, TypedSource<SelectChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<SelectChangeOptionsObjectType>)@options], name: "setValue");

        /// <summary>Selects nothing: `null`, or an empty list with `multiple`. Returns false when nothing changed.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Selects nothing: `null`, or an empty list with `multiple`. Returns false when nothing changed.</summary>
        public MethodResult<bool> Clear(TypedSource<SelectChangeOptionsObjectType> @options) => Method<bool>([(Arg<SelectChangeOptionsObjectType>)@options], name: "clear");

        /// <summary>The text in the search field.</summary>
        public MethodResult<string> GetQuery() => Method<string>(name: "getQuery");

        /// <summary>Changes the text in the search field, which filters the list. Returns false when nothing changed.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query) => Method<bool>([@query], name: "setQuery");

        /// <summary>Changes the text in the search field, which filters the list. Returns false when nothing changed.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query, TypedSource<SelectChangeOptionsObjectTypeType> @options) => Method<bool>([@query, (Arg<SelectChangeOptionsObjectTypeType>)@options], name: "setQuery");

        /// <summary>Moves focus to the trigger.</summary>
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

    /// <summary>The SelectController&lt;any, any&gt; object.</summary>
    public sealed class SelectControllerObjectType : JsObject
    {
        /// <summary>Whether the list is open.</summary>
        public MethodResult<bool> IsOpen() => Method<bool>(name: "isOpen");

        /// <summary>Opens or closes the list. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open) => Method<bool>([@open], name: "setOpen");

        /// <summary>Opens or closes the list. Returns false when the change was canceled or it was already open or closed.</summary>
        public MethodResult<bool> SetOpen(Arg<bool> @open, TypedSource<SelectChangeOptionsObject> @options) => Method<bool>([@open, (Arg<SelectChangeOptionsObject>)@options], name: "setOpen");

        /// <summary>Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open() => MethodAsync<PopupResultObject>(name: "open");

        /// <summary>Opens the list, and resolves once it closes, with why and how. Resolves exactly once and never</summary>
        public MethodResult<PopupResultObject> Open(TypedSource<ApiOpenOptionsReasonEventSignalObject> @options) => MethodAsync<PopupResultObject>([(Arg<ApiOpenOptionsReasonEventSignalObject>)@options], name: "open");

        /// <summary>Closes the list. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close() => Method<bool>(name: "close");

        /// <summary>Closes the list. Returns false when the close was canceled or it was already closed.</summary>
        public MethodResult<bool> Close(TypedSource<SelectChangeOptionsObject> @options) => Method<bool>([(Arg<SelectChangeOptionsObject>)@options], name: "close");

        /// <summary>Opens the list when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle() => Method<bool>(name: "toggle");

        /// <summary>Opens the list when it's closed, and closes it when it's open. Returns false when the change was canceled.</summary>
        public MethodResult<bool> Toggle(TypedSource<SelectChangeOptionsObject> @options) => Method<bool>([(Arg<SelectChangeOptionsObject>)@options], name: "toggle");

        /// <summary>The selected value.</summary>
        public MethodResult<TResult> GetValue<TResult>() => Method<TResult>(name: "getValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only select ignores it. Returns false when</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Selects a value, as a user would. A disabled or read-only select ignores it. Returns false when</summary>
        public MethodResult<bool> SetValue<TValue>(Arg<TValue> @value, TypedSource<SelectChangeOptionsObjectType> @options) => Method<bool>([@value, (Arg<SelectChangeOptionsObjectType>)@options], name: "setValue");

        /// <summary>Selects nothing: `null`, or an empty list with `multiple`. Returns false when nothing changed.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Selects nothing: `null`, or an empty list with `multiple`. Returns false when nothing changed.</summary>
        public MethodResult<bool> Clear(TypedSource<SelectChangeOptionsObjectType> @options) => Method<bool>([(Arg<SelectChangeOptionsObjectType>)@options], name: "clear");

        /// <summary>The text in the search field.</summary>
        public MethodResult<string> GetQuery() => Method<string>(name: "getQuery");

        /// <summary>Changes the text in the search field, which filters the list. Returns false when nothing changed.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query) => Method<bool>([@query], name: "setQuery");

        /// <summary>Changes the text in the search field, which filters the list. Returns false when nothing changed.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query, TypedSource<SelectChangeOptionsObjectTypeType> @options) => Method<bool>([@query, (Arg<SelectChangeOptionsObjectTypeType>)@options], name: "setQuery");

        /// <summary>Moves focus to the trigger.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>Data accepted by EmptyItemsEntryValue.</summary>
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

    /// <summary>The values UI SDK accepts for EmptyItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<EmptyItemsEntryValueTypeChoice>))]
    public enum EmptyItemsEntryValueTypeChoice
    {
        /// <summary>separator</summary>
        [JsonStringEnumMemberName("separator")]
        Separator,
    }

    /// <summary>Data accepted by EmptyItemsEntryValue.</summary>
    public sealed record ListSeparatorData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required EmptyItemsEntryValueTypeChoice Type { get; init; }
    }

    /// <summary>The values UI SDK accepts for EmptyItemsEntryValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<EmptyItemsEntryValueTypeChoiceType>))]
    public enum EmptyItemsEntryValueTypeChoiceType
    {
        /// <summary>group</summary>
        [JsonStringEnumMemberName("group")]
        Group,
    }

    /// <summary>Data accepted by EmptyItemsEntryValue.</summary>
    public sealed record ListGroupData<TData>
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required EmptyItemsEntryValueTypeChoiceType Type { get; init; }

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

    /// <summary>The values UI SDK accepts for Filter.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FilterChoice>))]
    public enum FilterChoice
    {
        /// <summary>contains</summary>
        [JsonStringEnumMemberName("contains")]
        Contains,

        /// <summary>startsWith</summary>
        [JsonStringEnumMemberName("startsWith")]
        StartsWith,
    }

    /// <summary>The ListItem&lt;unknown&gt; object.</summary>
    public sealed class ListItemObject : JsObject
    {
        /// <summary>Identifies the item, and is what choosing it reports. A string, or any value with `itemToValue`.</summary>
        public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");

        /// <summary>The text shown and matched by typeahead and filtering. A select's trigger shows it once chosen.</summary>
        public Property<string> Label => Property<string>(name: "label");

        /// <summary>More words filtering matches, like `["team"]` for a plan called Pro.</summary>
        public Property<string[]?> Keywords => Property<string[]?>(name: "keywords", optional: true);

        /// <summary>Keeps the item from being chosen. The keyboard skips it, like in a native select.</summary>
        public Property<bool?> Disabled => Property<bool?>(name: "disabled", optional: true);
    }

    /// <summary>Arguments passed to filter.</summary>
    public sealed class FilterCallbackArguments : JsObject
    {
        /// <summary>item</summary>
        public ReadOnly<ListItemObject> Item => Argument<ListItemObject>(0);

        /// <summary>query</summary>
        public ReadOnly<string> Query => Argument<string>(1);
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

    /// <summary>Arguments passed to itemToLabel.</summary>
    public sealed class ItemToLabelArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<TValue> Value<TValue>() => Argument<TValue>(0);
    }

    /// <summary>Arguments passed to itemToValue.</summary>
    public sealed class ItemToValueArguments : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<TValue> Value<TValue>() => Argument<TValue>(0);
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

    /// <summary>The UiDismissAttemptEvent&lt;SelectDismissReason&gt; object.</summary>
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

    /// <summary>The {} object.</summary>
    public sealed class LoadMoreDetail : JsObject
    {

    }

    /// <summary>The UiLoadMoreEvent object.</summary>
    public sealed class LoadMoreEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public LoadMoreDetail Detail => LiveObject<LoadMoreDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<LoadMoreDetail> DetailReference => ReadOnly<LoadMoreDetail>(name: "detail");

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

    /// <summary>The UiChangeEvent&lt;boolean, SelectOpenChangeReason&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;string, TextChangeDetails&lt;SelectQueryChangeReason&gt;&gt; object.</summary>
    public sealed class QueryChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetQueryOptionsReasonChoice> Reason => Property<ApiSetQueryOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public OpenchangeEventDetailEventObject EventValue => LiveObject<OpenchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<OpenchangeEventDetailEventObject?> EventValueReference => Property<OpenchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Whether an input method is still converting the text, like a half-typed `とうk` on its way to `東京`. Search once it's `false`: when a conversion ends, its text is reported again with `false`. Android keyboards and Hangul compose plain typing, so it stays `false` for them.</summary>
        public Property<bool> Composing => Property<bool>(name: "composing");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The values UI SDK accepts for QuerychangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<QuerychangeEventDetailValueReasonChoice>))]
    public enum QuerychangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiDetailedChangeEvent&lt;string, TextChangeDetails&lt;SelectQueryChangeReason&gt;&gt; object.</summary>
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

    /// <summary>The UiChangeDetail&lt;unknown, { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "item-press"; event?: MouseEvent | KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; }... object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ApiOpenResultSourceChoice> Source => Property<ApiOpenResultSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
    }

    /// <summary>The UiChangeEvent&lt;unknown, SelectValueChangeReason&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-select element.</summary>
public sealed partial class NativeWebSelectMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select");

    internal NativeWebSelectMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebSelectMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>The selected value, or values with `multiple`. Pass it to control the select.</summary>
    public NativeWebSelectMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The value or values selected at first, when uncontrolled. A form reset returns to it.</summary>
    public NativeWebSelectMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>Whether the list is open. Pass it to control it.</summary>
    public NativeWebSelectMarkup Open(bool value)
    {
        Markup.Boolean("open", value);
        return this;
    }

    /// <summary>Whether the list starts open, when uncontrolled.</summary>
    public NativeWebSelectMarkup DefaultOpen(bool value)
    {
        Markup.Boolean("default-open", value);
        return this;
    }

    /// <summary>Whether several items can be selected.</summary>
    public NativeWebSelectMarkup Multiple(bool value)
    {
        Markup.Boolean("multiple", value);
        return this;
    }

    /// <summary>The text in the search field, which filters the list. Pass it to control it. Closing the list empties it.</summary>
    public NativeWebSelectMarkup Query(string value)
    {
        Markup.Set("query", value);
        return this;
    }

    /// <summary>The search field's text at first, when uncontrolled.</summary>
    public NativeWebSelectMarkup DefaultQuery(string value)
    {
        Markup.Set("default-query", value);
        return this;
    }

    /// <summary>How a `SelectInput` narrows the list: `"contains"`, `"startsWith"`, a function of the item and the text, whose numeric result also sorts data items, or `false` to keep every item, for results a server already filtered.</summary>
    public NativeWebSelectMarkup Filter(NativeWebSelectFilterOption value)
    {
        Markup.Set("filter", value switch
        {
            NativeWebSelectFilterOption.False => "false",
            NativeWebSelectFilterOption.StartsWith => "startsWith",
            NativeWebSelectFilterOption.Contains => "contains",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether results are loading or failed, for the status and empty parts. Sets `aria-busy` on the list while loading.</summary>
    public NativeWebSelectMarkup Status(NativeWebSelectStatusOption value)
    {
        Markup.Set("status", value switch
        {
            NativeWebSelectStatusOption.Error => "error",
            NativeWebSelectStatusOption.Idle => "idle",
            NativeWebSelectStatusOption.Loading => "loading",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>What the value shows while nothing is selected.</summary>
    public NativeWebSelectMarkup Placeholder(string value)
    {
        Markup.Set("placeholder", value);
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last item to the first.</summary>
    public NativeWebSelectMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Keeps focus on the trigger while the list is open, as on a native select: arrow keys, Home, End and typing move the highlight, and the trigger points at the highlighted item with `aria-activedescendant`. A search field in the list still takes focus.</summary>
    public NativeWebSelectMarkup VirtualFocus(bool value)
    {
        Markup.Boolean("virtual-focus", value);
        return this;
    }

    /// <summary>`"pointer"`: an outside press only closes the list. `true`: also locks scroll and makes the rest of the page inert. `false`: outside presses reach what they hit.</summary>
    public NativeWebSelectMarkup Modal(bool value)
    {
        Markup.Boolean("modal", value);
        return this;
    }

    /// <summary>`"pointer"`: an outside press only closes the list. `true`: also locks scroll and makes the rest of the page inert. `false`: outside presses reach what they hit.</summary>
    public NativeWebSelectMarkup Modal(NativeWebSelectModalOption value)
    {
        Markup.Set("modal", value switch
        {
            NativeWebSelectModalOption.Pointer => "pointer",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the list presents. `"sheet"` slides it up from the bottom of the screen, where it can be swiped away, and `"auto"` does that on small touch screens. Decided each time it opens; the server renders `"popover"` for `"auto"`.</summary>
    public NativeWebSelectMarkup Presentation(NativeWebSelectPresentationOption value)
    {
        Markup.Set("presentation", value switch
        {
            NativeWebSelectPresentationOption.Popover => "popover",
            NativeWebSelectPresentationOption.Sheet => "sheet",
            NativeWebSelectPresentationOption.Auto => "auto",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Disables the select like a native one: it can't be focused or changed, and the value isn't submitted.</summary>
    public NativeWebSelectMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps the select focusable and its value submitted, but stops changes.</summary>
    public NativeWebSelectMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Blocks form submission until a value is selected, with the browser's own message.</summary>
    public NativeWebSelectMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name the value submits under. Without one, the select submits nothing.</summary>
    public NativeWebSelectMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when the select isn't inside that form.</summary>
    public NativeWebSelectMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>A hint for the browser's autofill, like `"country"`.</summary>
    public NativeWebSelectMarkup AutoComplete(string value)
    {
        Markup.Set("auto-complete", value);
        return this;
    }

    /// <summary>Whether Escape, an outside press, focus or the window leaving, Android's back gesture and a sheet's swipe can close it. Triggers, Close parts and the controller always can. Pass `false` while it holds unsaved work, and ask in `dismissattempt`.</summary>
    public NativeWebSelectMarkup Dismissible(bool value)
    {
        Markup.Boolean("dismissible", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebSelectMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-select-content in the documented composition.</summary>
    public NativeWebSelectMarkup Content(Action<NativeWebSelectContentMarkup> configure)
    {
        var part = new NativeWebSelectContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-select-label in the documented composition.</summary>
    public NativeWebSelectMarkup Label(Action<NativeWebSelectLabelMarkup> configure)
    {
        var part = new NativeWebSelectLabelMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-select-trigger in the documented composition.</summary>
    public NativeWebSelectMarkup Trigger(Action<NativeWebSelectTriggerMarkup> configure)
    {
        var part = new NativeWebSelectTriggerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for filter.</summary>
public enum NativeWebSelectFilterOption
{
    /// <summary>false</summary>
    False,
    /// <summary>startsWith</summary>
    StartsWith,
    /// <summary>contains</summary>
    Contains
}

/// <summary>Values for status.</summary>
public enum NativeWebSelectStatusOption
{
    /// <summary>error</summary>
    Error,
    /// <summary>idle</summary>
    Idle,
    /// <summary>loading</summary>
    Loading
}

/// <summary>Values for modal.</summary>
public enum NativeWebSelectModalOption
{
    /// <summary>pointer</summary>
    Pointer
}

/// <summary>Values for presentation.</summary>
public enum NativeWebSelectPresentationOption
{
    /// <summary>popover</summary>
    Popover,
    /// <summary>sheet</summary>
    Sheet,
    /// <summary>auto</summary>
    Auto
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectArrow : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-arrow element.</summary>
public sealed partial class NativeWebSelectArrowMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-arrow");

    internal NativeWebSelectArrowMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectArrowMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectArrowMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectArrowMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectArrowMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectArrowMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectClear : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the clear button stays in the page while nothing is selected.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-select-clear element.</summary>
public sealed partial class NativeWebSelectClearMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-clear");

    internal NativeWebSelectClearMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectClearMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectClearMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectClearMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the clear button stays in the page while nothing is selected.</summary>
    public NativeWebSelectClearMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectClearMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the list lines up with the trigger along that side.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>Whether the list overlaps the trigger so the selected item sits on it, like a native select on macOS. Falls back to opening below when there isn't room, and for touch.</summary>
    public Property<bool> AlignItemWithTrigger => Property<bool>(name: "alignItemWithTrigger");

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

    /// <summary>Whether the list stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the list opens on.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the list, in pixels.</summary>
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

/// <summary>Builds the server-rendered ui-select-content element.</summary>
public sealed partial class NativeWebSelectContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-content");

    internal NativeWebSelectContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which side of the anchor the popup opens on. Flips to the other side when there isn't room. Which side of the trigger the list opens on.</summary>
    public NativeWebSelectContentMarkup Side(NativeWebSelectContentSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebSelectContentSideOption.Top => "top",
            NativeWebSelectContentSideOption.Bottom => "bottom",
            NativeWebSelectContentSideOption.Left => "left",
            NativeWebSelectContentSideOption.Right => "right",
            NativeWebSelectContentSideOption.Start => "start",
            NativeWebSelectContentSideOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How the popup lines up with the anchor along that side. `start` and `end` follow the reading direction. How the list lines up with the trigger along that side.</summary>
    public NativeWebSelectContentMarkup Align(NativeWebSelectContentAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebSelectContentAlignOption.Center => "center",
            NativeWebSelectContentAlignOption.Start => "start",
            NativeWebSelectContentAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Gap between the anchor and the popup, in pixels. Gap between the trigger and the list, in pixels.</summary>
    public NativeWebSelectContentMarkup SideOffset(double value)
    {
        Markup.Number("side-offset", value);
        return this;
    }

    /// <summary>Shift along the anchor, in pixels. Shift along the trigger, in pixels.</summary>
    public NativeWebSelectContentMarkup AlignOffset(double value)
    {
        Markup.Number("align-offset", value);
        return this;
    }

    /// <summary>Space to keep from the viewport edges, in pixels.</summary>
    public NativeWebSelectContentMarkup CollisionPadding(double value)
    {
        Markup.Number("collision-padding", value);
        return this;
    }

    /// <summary>Space to keep between the arrow and the popup's corners, in pixels.</summary>
    public NativeWebSelectContentMarkup ArrowPadding(double value)
    {
        Markup.Number("arrow-padding", value);
        return this;
    }

    /// <summary>Renders the popup into this element instead of in place, like a container inside a shadow root or an iframe. On web components, a CSS selector. Nested popups stay inside their parent.</summary>
    public NativeWebSelectContentMarkup Container(string value)
    {
        Markup.Set("container", value);
        return this;
    }

    /// <summary>Positions the popup against this instead of its trigger: an element, a CSS selector, a point like `{ x, y }`, or anything with `getBoundingClientRect()`. It's read on every check, so it can move. A controller's `open({ anchor })` wins for that open.</summary>
    public NativeWebSelectContentMarkup Anchor(string value)
    {
        Markup.Set("anchor", value);
        return this;
    }

    /// <summary>Whether the list overlaps the trigger so the selected item sits on it, like a native select on macOS. Falls back to opening below when there isn't room, and for touch.</summary>
    public NativeWebSelectContentMarkup AlignItemWithTrigger(bool value)
    {
        Markup.Boolean("align-item-with-trigger", value);
        return this;
    }

    /// <summary>Whether the list stays in the page, hidden, while closed. Its content keeps its state between opens.</summary>
    public NativeWebSelectContentMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-select-item in the documented composition.</summary>
    public NativeWebSelectContentMarkup Item(Action<NativeWebSelectItemMarkup> configure)
    {
        var part = new NativeWebSelectItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebSelectContentSideOption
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
public enum NativeWebSelectContentAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectEmpty : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-empty element.</summary>
public sealed partial class NativeWebSelectEmptyMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-empty");

    internal NativeWebSelectEmptyMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectEmptyMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectEmptyMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectEmptyMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectEmptyMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectEmptyMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-group element.</summary>
public sealed partial class NativeWebSelectGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-group");

    internal NativeWebSelectGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectGroupLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-group-label element.</summary>
public sealed partial class NativeWebSelectGroupLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-group-label");

    internal NativeWebSelectGroupLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectGroupLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectGroupLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectGroupLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectGroupLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectGroupLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the search field stays a real input.</summary>
public sealed partial class NativeWebSelectInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-input element.</summary>
public sealed partial class NativeWebSelectInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-input");

    internal NativeWebSelectInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Keeps the item from being chosen. The keyboard and the pointer skip it. Sets `data-disabled` and `aria-disabled`.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The item's position among all items, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public Property<double?> Index => Property<double?>(name: "index");

    /// <summary>The text the trigger shows and typing finds, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>What the value becomes when the item is chosen. A string, or any value with `itemToValue`.</summary>
    public Property<TValue> Value<TValue>() => Property<TValue>(name: "value");
}

/// <summary>Builds the server-rendered ui-select-item element.</summary>
public sealed partial class NativeWebSelectItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-item");

    internal NativeWebSelectItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The text the trigger shows and typing finds, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public NativeWebSelectItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>Keeps the item from being chosen. The keyboard and the pointer skip it. Sets `data-disabled` and `aria-disabled`.</summary>
    public NativeWebSelectItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The item's position among all items, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public NativeWebSelectItemMarkup Index(double value)
    {
        Markup.Number("index", value);
        return this;
    }

    /// <summary>What the value becomes when the item is chosen. A string, or any value with `itemToValue`.</summary>
    public NativeWebSelectItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>An icon inside an item. Screen readers, typeahead and the search skip it.</summary>
public sealed partial class NativeWebSelectItemIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-select-item-icon element.</summary>
public sealed partial class NativeWebSelectItemIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-item-icon");

    internal NativeWebSelectItemIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectItemIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectItemIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectItemIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebSelectItemIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectItemIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectItemIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectItemIndicator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether the indicator stays in the page while its item isn't selected, so it can be styled or animated in both states.</summary>
    public Property<bool> KeepMounted => Property<bool>(name: "keepMounted");
}

/// <summary>Builds the server-rendered ui-select-item-indicator element.</summary>
public sealed partial class NativeWebSelectItemIndicatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-item-indicator");

    internal NativeWebSelectItemIndicatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectItemIndicatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectItemIndicatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectItemIndicatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether the indicator stays in the page while its item isn't selected, so it can be styled or animated in both states.</summary>
    public NativeWebSelectItemIndicatorMarkup KeepMounted(bool value)
    {
        Markup.Boolean("keep-mounted", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectItemIndicatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectItemIndicatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Its text, with what the search matched in &lt;mark&gt;. It holds text only.</summary>
public sealed partial class NativeWebSelectItemText : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-item-text element.</summary>
public sealed partial class NativeWebSelectItemTextMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-item-text");

    internal NativeWebSelectItemTextMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectItemTextMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectItemTextMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectItemTextMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectItemTextMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectItemTextMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-label element.</summary>
public sealed partial class NativeWebSelectLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-label");

    internal NativeWebSelectLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-list element.</summary>
public sealed partial class NativeWebSelectListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-list");

    internal NativeWebSelectListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Selects every item that matches, in its &lt;ui-select-group&gt; or in the whole list.</summary>
public sealed partial class NativeWebSelectSelectAll : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-select-all element.</summary>
public sealed partial class NativeWebSelectSelectAllMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-select-all");

    internal NativeWebSelectSelectAllMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectSelectAllMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectSelectAllMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectSelectAllMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectSelectAllMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectSelectAllMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-separator element.</summary>
public sealed partial class NativeWebSelectSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-separator");

    internal NativeWebSelectSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectStatus : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-status element.</summary>
public sealed partial class NativeWebSelectStatusMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-status");

    internal NativeWebSelectStatusMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectStatusMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectStatusMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectStatusMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectStatusMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectStatusMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the trigger stays a real button. An empty button shows the value.</summary>
public sealed partial class NativeWebSelectTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Stops the trigger from opening the list. A native button can't be focused or pressed.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");
}

/// <summary>Builds the server-rendered ui-select-trigger element.</summary>
public sealed partial class NativeWebSelectTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-trigger");

    internal NativeWebSelectTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Stops the trigger from opening the list. A native button can't be focused or pressed.</summary>
    public NativeWebSelectTriggerMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-select&gt;`.</summary>
public sealed partial class NativeWebSelectValue : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The words for the labels past `maxLabels`.</summary>
    public Callback<GetMoreLabelArguments, string> GetMoreLabel => Callback<GetMoreLabelArguments, string>(name: "getMoreLabel");

    /// <summary>With `multiple`, how many labels show before the rest are counted, as in "Apple, Banana and 2 more", joined the way the page's language joins lists, or in English with the default `getMoreLabel`.</summary>
    public Property<double?> MaxLabels => Property<double?>(name: "maxLabels");

    /// <summary>What shows while nothing is selected. Overrides the select's `placeholder`.</summary>
    public Property<string?> Placeholder => Property<string?>(name: "placeholder");

    /// <summary>Arguments passed to getMoreLabel.</summary>
    public sealed class GetMoreLabelArguments : JsObject
    {
        /// <summary>count</summary>
        public ReadOnly<double> Count => Argument<double>(0);
    }
}

/// <summary>Builds the server-rendered ui-select-value element.</summary>
public sealed partial class NativeWebSelectValueMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-value");

    internal NativeWebSelectValueMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectValueMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectValueMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectValueMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>What shows while nothing is selected. Overrides the select's `placeholder`.</summary>
    public NativeWebSelectValueMarkup Placeholder(string value)
    {
        Markup.Set("placeholder", value);
        return this;
    }

    /// <summary>With `multiple`, how many labels show before the rest are counted, as in "Apple, Banana and 2 more", joined the way the page's language joins lists, or in English with the default `getMoreLabel`.</summary>
    public NativeWebSelectValueMarkup MaxLabels(double value)
    {
        Markup.Number("max-labels", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectValueMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectValueMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>The selected item's icon, copied from its &lt;ui-select-item-icon&gt;, like before the value in the trigger.</summary>
public sealed partial class NativeWebSelectValueIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-select-value-icon element.</summary>
public sealed partial class NativeWebSelectValueIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-select-value-icon");

    internal NativeWebSelectValueIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebSelectValueIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebSelectValueIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebSelectValueIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-select&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebSelectValueIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebSelectValueIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
