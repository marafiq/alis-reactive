using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Search commands, run actions, and open pages of more choices.</summary>
public sealed partial class NativeWebCommand : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>What screen readers hear after typing pauses, when no `CommandStatus` is rendered. Return null for nothing.</summary>
    public Callback<ListAnnouncementObject, string?> Announcement => Callback<ListAnnouncementObject, string?>(name: "announcement", optional: true);

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The highlighted command's value, or `null`. `setValue()`: Highlights a command, and scrolls it into view. Returns false when the change was canceled or nothing changed. `getQuery()`: The search text. `setQuery()`: Changes the search text, which filters the commands. Returns false when the change was canceled or nothing changed. `getPages()`: The stack of open pages, from the first page opened to the current one. Empty on the first page. `setPages()`: Replaces the stack of pages. Returns false when the change was canceled or nothing changed. `push()`: Opens a page on top of the current one, by the `value` of a `CommandPage` or a data command. Returns false when the change was canceled or nothing changed. `pop()`: Goes back to the previous page, and puts back the search text typed there. Returns false when the change was canceled or nothing changed. `run()`: Runs a command, as Enter would: the highlighted one, or the one with this value. `focus()`: Moves focus to the search field.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The highlighted command's value, or `null`. `setValue()`: Highlights a command, and scrolls it into view. Returns false when the change was canceled or nothing changed. `getQuery()`: The search text. `setQuery()`: Changes the search text, which filters the commands. Returns false when the change was canceled or nothing changed. `getPages()`: The stack of open pages, from the first page opened to the current one. Empty on the first page. `setPages()`: Replaces the stack of pages. Returns false when the change was canceled or nothing changed. `push()`: Opens a page on top of the current one, by the `value` of a `CommandPage` or a data command. Returns false when the change was canceled or nothing changed. `pop()`: Goes back to the previous page, and puts back the search text typed there. Returns false when the change was canceled or nothing changed. `run()`: Runs a command, as Enter would: the highlighted one, or the one with this value. `focus()`: Moves focus to the search field.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Whether the first command is highlighted while nothing else is, and the best match as the user types, so Enter runs it.</summary>
    public Property<bool> AutoHighlight => Property<bool>(name: "autoHighlight");

    /// <summary>Reads and drives the list from anywhere. Create one with `createCommandController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Reads and drives the list from anywhere. Create one with `createCommandController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The pages open at first, when uncontrolled.</summary>
    public Property<string[]?> DefaultPages => Property<string[]?>(name: "defaultPages");

    /// <summary>The search text at first, when uncontrolled.</summary>
    public Property<string?> DefaultQuery => Property<string?>(name: "defaultQuery");

    /// <summary>The command highlighted at first, when uncontrolled. Without it, the first command is, with `autoHighlight`.</summary>
    public Property<string?> DefaultValue => Property<string?>(name: "defaultValue");

    /// <summary>Commands shown instead of `items` on the first page while the search is empty, like recent or suggested ones. Groups work, like `{ type: "group", label: "Suggestions", items }`. Needs `items`.</summary>
    public Property<CommandDataList?> EmptyItems => Property<CommandDataList?>(name: "emptyItems", optional: true);

    /// <summary>How typing narrows the list: `"fuzzy"` keeps commands with the text's letters in order, best matches first; `"contains"` and `"startsWith"` match the text itself. A function returns a score (0 hides) or a boolean. `false` keeps every command, for results a server already filtered. Composed commands keep their order, and data commands are ranked by score.</summary>
    public Property<bool?> FilterBoolean => Property<bool?>(name: "filter", optional: true);

    /// <summary>How typing narrows the list: `"fuzzy"` keeps commands with the text's letters in order, best matches first; `"contains"` and `"startsWith"` match the text itself. A function returns a score (0 hides) or a boolean. `false` keeps every command, for results a server already filtered. Composed commands keep their order, and data commands are ranked by score.</summary>
    public Property<FilterChoice?> FilterAsChoice => Property<FilterChoice?>(name: "filter", optional: true);

    /// <summary>How typing narrows the list: `"fuzzy"` keeps commands with the text's letters in order, best matches first; `"contains"` and `"startsWith"` match the text itself. A function returns a score (0 hides) or a boolean. `false` keeps every command, for results a server already filtered. Composed commands keep their order, and data commands are ranked by score.</summary>
    public Callback<FilterCallbackArguments, NativeWebChoice<double, bool>> FilterCallback => Callback<FilterCallbackArguments, NativeWebChoice<double, bool>>(name: "filter", optional: true);

    /// <summary>The commands as data. Renders the list for you.</summary>
    public Property<CommandDataList?> Items => Property<CommandDataList?>(name: "items", optional: true);

    /// <summary>Whether arrow keys wrap from the last command to the first.</summary>
    public Property<bool> Loop => Property<bool>(name: "loop");

    /// <summary>The stack of open pages.</summary>
    public Property<string[]> Pages => Property<string[]>(name: "pages");

    /// <summary>What screen readers hear once a command has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>The search text.</summary>
    public Property<string> Query => Property<string>(name: "query");

    /// <summary>Whether results are loading or failed, for the empty and status parts. Sets `aria-busy` on the list while loading.</summary>
    public Property<StatusChoice?> Status => Property<StatusChoice?>(name: "status");

    /// <summary>The highlighted command's value.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when a command runs, with its value: Enter, a click, or its shortcut. Return a Promise to mark the command pending until it settles: it gets `data-pending`, `aria-busy` and `aria-disabled`, and running it again waits. A rejection puts the reason in its `error` state until the next run.</summary>
    public Event<ActionEventArgs> Action => Event<ActionEventArgs>("action");

    /// <summary>Runs when the highlight or scrolling reaches the last command, so the next page can load, like `createAsyncOptions`'s `loadMore`. Not again for the same commands, unless the last load failed.</summary>
    public Event<LoadMoreEventArgs> LoadMore => Event<LoadMoreEventArgs>("loadmore");

    /// <summary>Runs when a page opens or Backspace or Escape goes back.</summary>
    public Event<PagesChangeEventArgs> PagesChange => Event<PagesChangeEventArgs>("pageschange");

    /// <summary>Runs when the search text wants to change: typing, opening a page, going back, or a controller.</summary>
    public Event<QueryChangeEventArgs> QueryChange => Event<QueryChangeEventArgs>("querychange");

    /// <summary>Runs when the highlight moves: arrow keys, the pointer, typing, a page change or a controller. `event.detail.index` says where the command is, for virtualized lists.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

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

    /// <summary>The values UI SDK accepts for ApiSetValueOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetValueOptionsReasonChoice>))]
    public enum ApiSetValueOptionsReasonChoice
    {
        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>item-hover</summary>
        [JsonStringEnumMemberName("item-hover")]
        ItemHover,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>item-removed</summary>
        [JsonStringEnumMemberName("item-removed")]
        ItemRemoved,

        /// <summary>list-navigation</summary>
        [JsonStringEnumMemberName("list-navigation")]
        ListNavigation,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,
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

    /// <summary>The CommandChangeOptions&lt;CommandValueChangeReason&gt; object.</summary>
    public sealed class CommandChangeOptionsObject : JsObject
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

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,
    }

    /// <summary>The CommandChangeOptions&lt;CommandQueryChangeReason&gt; object.</summary>
    public sealed class CommandChangeOptionsObjectType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetQueryOptionsReasonChoice?> Reason => Property<ApiSetQueryOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiSetPagesOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetPagesOptionsReasonChoice>))]
    public enum ApiSetPagesOptionsReasonChoice
    {
        /// <summary>back</summary>
        [JsonStringEnumMemberName("back")]
        Back,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>shortcut</summary>
        [JsonStringEnumMemberName("shortcut")]
        Shortcut,
    }

    /// <summary>The CommandChangeOptions&lt;CommandPagesChangeReason&gt; object.</summary>
    public sealed class CommandChangeOptionsObjectTypeType : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetPagesOptionsReasonChoice?> Reason => Property<ApiSetPagesOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The { getValue: () =&gt; string | null; setValue: (value: string | null, options?: CommandChangeOptions&lt;CommandValueChangeReason&gt; | undefined) =&gt; boolean; ... 7 more ...; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The highlighted command's value, or `null`.</summary>
        public MethodResult<string?> GetValue() => Method<string?>(name: "getValue");

        /// <summary>Highlights a command, and scrolls it into view.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Highlights a command, and scrolls it into view.</summary>
        public MethodResult<bool> SetValue(Arg<string?> @value, TypedSource<CommandChangeOptionsObject> @options) => Method<bool>([@value, (Arg<CommandChangeOptionsObject>)@options], name: "setValue");

        /// <summary>The search text.</summary>
        public MethodResult<string> GetQuery() => Method<string>(name: "getQuery");

        /// <summary>Changes the search text, which filters the commands.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query) => Method<bool>([@query], name: "setQuery");

        /// <summary>Changes the search text, which filters the commands.</summary>
        public MethodResult<bool> SetQuery(Arg<string> @query, TypedSource<CommandChangeOptionsObjectType> @options) => Method<bool>([@query, (Arg<CommandChangeOptionsObjectType>)@options], name: "setQuery");

        /// <summary>The stack of open pages, from the first page opened to the current one. Empty on the first page.</summary>
        public MethodResult<string[]> GetPages() => Method<string[]>(name: "getPages");

        /// <summary>Replaces the stack of pages. Returns false when the change was canceled or nothing changed.</summary>
        public MethodResult<bool> SetPages(Arg<string[]> @pages) => Method<bool>([@pages], name: "setPages");

        /// <summary>Replaces the stack of pages. Returns false when the change was canceled or nothing changed.</summary>
        public MethodResult<bool> SetPages(Arg<string[]> @pages, TypedSource<CommandChangeOptionsObjectTypeType> @options) => Method<bool>([@pages, (Arg<CommandChangeOptionsObjectTypeType>)@options], name: "setPages");

        /// <summary>Opens a page on top of the current one, by the `value` of a `CommandPage` or a data command.</summary>
        public MethodResult<bool> Push(Arg<string> @page) => Method<bool>([@page], name: "push");

        /// <summary>Opens a page on top of the current one, by the `value` of a `CommandPage` or a data command.</summary>
        public MethodResult<bool> Push(Arg<string> @page, TypedSource<CommandChangeOptionsObjectTypeType> @options) => Method<bool>([@page, (Arg<CommandChangeOptionsObjectTypeType>)@options], name: "push");

        /// <summary>Goes back to the previous page, and puts back the search text typed there.</summary>
        public MethodResult<bool> Pop() => Method<bool>(name: "pop");

        /// <summary>Goes back to the previous page, and puts back the search text typed there.</summary>
        public MethodResult<bool> Pop(TypedSource<CommandChangeOptionsObjectTypeType> @options) => Method<bool>([(Arg<CommandChangeOptionsObjectTypeType>)@options], name: "pop");

        /// <summary>Runs a command, as Enter would: the highlighted one, or the one with this value.</summary>
        public void Run() => Method(name: "run");

        /// <summary>Runs a command, as Enter would: the highlighted one, or the one with this value.</summary>
        public void Run(Arg<string> @value) => Method([@value], name: "run");

        /// <summary>Moves focus to the search field.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>Data accepted by EmptyItemsEntryValue.</summary>
    public sealed record CommandDataItemData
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

        /// <summary>A keyboard shortcut that runs the command, like `"mod+p"`, while the list is in the page, whatever page it's on. Shows `⌘P` on Apple platforms and `Ctrl+P` elsewhere.</summary>
        [JsonPropertyName("shortcut")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Shortcut { get; init; }

        /// <summary>Commands on a page of their own. Choosing this command opens the page, and Backspace in the empty field goes back.</summary>
        [JsonPropertyName("items")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public CommandDataList? Items { get; init; }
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
    public sealed record ListGroupData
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
        public required NativeWebChoice<string, CommandDataItemData>[] Items { get; init; }
    }

    /// <summary>Items accepted by CommandData.</summary>
    public sealed class CommandDataList : System.Collections.Generic.List<NativeWebChoice<string, NativeWebChoice<CommandDataItemData, NativeWebChoice<ListSeparatorData, ListGroupData>>>>
    {
    }

    /// <summary>The values UI SDK accepts for Filter.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<FilterChoice>))]
    public enum FilterChoice
    {
        /// <summary>contains</summary>
        [JsonStringEnumMemberName("contains")]
        Contains,

        /// <summary>fuzzy</summary>
        [JsonStringEnumMemberName("fuzzy")]
        Fuzzy,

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
    public sealed class FilterCallbackArguments : JsObject
    {
        /// <summary>item</summary>
        public ReadOnly<ListItemObject> Item => Argument<ListItemObject>(0);

        /// <summary>query</summary>
        public ReadOnly<string> Query => Argument<string>(1);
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

    /// <summary>The { value: string; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; } object.</summary>
    public sealed class ActionDetail : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The CustomEvent&lt;{ value: string; waitUntil: (promise: Promise&lt;unknown&gt;) =&gt; void; }&gt; object.</summary>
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

    /// <summary>The Event | MouseEvent | KeyboardEvent object.</summary>
    public sealed class PageschangeEventDetailEventObject : JsObject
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

    /// <summary>The values UI SDK accepts for PageschangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PageschangeEventDetailSourceChoice>))]
    public enum PageschangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;string[], { reason: "imperative"; event?: undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { reason: "escape-key"; event?: KeyboardEvent | undefined; source: ChangeSource; cancel: () =&gt; void; readonly canceled: boolean; } | { ...; } | { ...; } | { ...; }&gt; object.</summary>
    public sealed class PagesChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetPagesOptionsReasonChoice> Reason => Property<ApiSetPagesOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PageschangeEventDetailEventObject EventValue => LiveObject<PageschangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PageschangeEventDetailEventObject?> EventValueReference => Property<PageschangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PageschangeEventDetailSourceChoice> Source => Property<PageschangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string[]> Value => Property<string[]>(name: "value");
    }

    /// <summary>The values UI SDK accepts for PageschangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PageschangeEventDetailValueReasonChoice>))]
    public enum PageschangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiChangeEvent&lt;string[], CommandPagesChangeReason&gt; object.</summary>
    public sealed class PagesChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public PagesChangeDetail Detail => LiveObject<PagesChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<PagesChangeDetail> DetailReference => ReadOnly<PagesChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiChangeDetail&lt;string, TextChangeDetails&lt;CommandQueryChangeReason&gt;&gt; object.</summary>
    public sealed class QueryChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetQueryOptionsReasonChoice> Reason => Property<ApiSetQueryOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public PageschangeEventDetailEventObject EventValue => LiveObject<PageschangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<PageschangeEventDetailEventObject?> EventValueReference => Property<PageschangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PageschangeEventDetailSourceChoice> Source => Property<PageschangeEventDetailSourceChoice>(name: "source");

        /// <summary>Whether an input method is still converting the text, like a half-typed `とうk` on its way to `東京`. Search once it's `false`: when a conversion ends, its text is reported again with `false`. Android keyboards and Hangul compose plain typing, so it stays `false` for them.</summary>
        public Property<bool> Composing => Property<bool>(name: "composing");

        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;string, TextChangeDetails&lt;CommandQueryChangeReason&gt;&gt; object.</summary>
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

    /// <summary>The Event | PointerEvent | MouseEvent | KeyboardEvent object.</summary>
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

    /// <summary>The UiChangeDetail&lt;string | null, CommandValueChangeDetails&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>The command's index among the visible commands, for a virtualized list to scroll to. -1 for none.</summary>
        public Property<double> Index => Property<double>(name: "index");

        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetValueOptionsReasonChoice> Reason => Property<ApiSetValueOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<PageschangeEventDetailSourceChoice> Source => Property<PageschangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public Property<string?> Value => Property<string?>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;string | null, CommandValueChangeDetails&gt; object.</summary>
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

/// <summary>Builds the server-rendered ui-command element.</summary>
public sealed partial class NativeWebCommandMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command");

    internal NativeWebCommandMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The highlighted command's value. Pass it to control the highlight. `null` highlights nothing.</summary>
    public NativeWebCommandMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The command highlighted at first, when uncontrolled. Without it, the first command is, with `autoHighlight`.</summary>
    public NativeWebCommandMarkup DefaultValue(string value)
    {
        Markup.Set("default-value", value);
        return this;
    }

    /// <summary>The search text, which filters the commands. Pass it to control it.</summary>
    public NativeWebCommandMarkup Query(string value)
    {
        Markup.Set("query", value);
        return this;
    }

    /// <summary>The search text at first, when uncontrolled.</summary>
    public NativeWebCommandMarkup DefaultQuery(string value)
    {
        Markup.Set("default-query", value);
        return this;
    }

    /// <summary>The stack of open pages, from the first page opened to the current one. Pass it to control it. In the attribute, separate values with commas.</summary>
    public NativeWebCommandMarkup Pages(string value)
    {
        Markup.Set("pages", value);
        return this;
    }

    /// <summary>The pages open at first, when uncontrolled. In the attribute, separate values with commas.</summary>
    public NativeWebCommandMarkup DefaultPages(string value)
    {
        Markup.Set("default-pages", value);
        return this;
    }

    /// <summary>What screen readers hear once a command has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebCommandMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>How typing narrows the list: `"fuzzy"` keeps commands with the text's letters in order, best matches first; `"contains"` and `"startsWith"` match the text itself. A function returns a score (0 hides) or a boolean. `false` keeps every command, for results a server already filtered. Composed commands keep their order, and data commands are ranked by score.</summary>
    public NativeWebCommandMarkup Filter(NativeWebCommandFilterOption value)
    {
        Markup.Set("filter", value switch
        {
            NativeWebCommandFilterOption.False => "false",
            NativeWebCommandFilterOption.StartsWith => "startsWith",
            NativeWebCommandFilterOption.Contains => "contains",
            NativeWebCommandFilterOption.Fuzzy => "fuzzy",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Whether the first command is highlighted while nothing else is, and the best match as the user types, so Enter runs it.</summary>
    public NativeWebCommandMarkup AutoHighlight(bool value)
    {
        Markup.Boolean("auto-highlight", value);
        return this;
    }

    /// <summary>Whether arrow keys wrap from the last command to the first.</summary>
    public NativeWebCommandMarkup Loop(bool value)
    {
        Markup.Boolean("loop", value);
        return this;
    }

    /// <summary>Whether results are loading or failed, for the empty and status parts. Sets `aria-busy` on the list while loading.</summary>
    public NativeWebCommandMarkup Status(NativeWebCommandStatusOption value)
    {
        Markup.Set("status", value switch
        {
            NativeWebCommandStatusOption.Error => "error",
            NativeWebCommandStatusOption.Idle => "idle",
            NativeWebCommandStatusOption.Loading => "loading",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebCommandMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-command-empty in the documented composition.</summary>
    public NativeWebCommandMarkup Empty(Action<NativeWebCommandEmptyMarkup> configure)
    {
        var part = new NativeWebCommandEmptyMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-command-input in the documented composition.</summary>
    public NativeWebCommandMarkup Input(Action<NativeWebCommandInputMarkup> configure)
    {
        var part = new NativeWebCommandInputMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-command-list in the documented composition.</summary>
    public NativeWebCommandMarkup List(Action<NativeWebCommandListMarkup> configure)
    {
        var part = new NativeWebCommandListMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for filter.</summary>
public enum NativeWebCommandFilterOption
{
    /// <summary>false</summary>
    False,
    /// <summary>startsWith</summary>
    StartsWith,
    /// <summary>contains</summary>
    Contains,
    /// <summary>fuzzy</summary>
    Fuzzy
}

/// <summary>Values for status.</summary>
public enum NativeWebCommandStatusOption
{
    /// <summary>error</summary>
    Error,
    /// <summary>idle</summary>
    Idle,
    /// <summary>loading</summary>
    Loading
}

/// <summary>Part of `&lt;ui-command&gt;`.</summary>
public sealed partial class NativeWebCommandEmpty : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-command-empty element.</summary>
public sealed partial class NativeWebCommandEmptyMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-empty");

    internal NativeWebCommandEmptyMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandEmptyMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandEmptyMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandEmptyMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandEmptyMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandEmptyMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-command&gt;`.</summary>
public sealed partial class NativeWebCommandGroup : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-command-group element.</summary>
public sealed partial class NativeWebCommandGroupMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-group");

    internal NativeWebCommandGroupMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandGroupMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandGroupMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandGroupMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandGroupMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandGroupMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-command&gt;`.</summary>
public sealed partial class NativeWebCommandGroupLabel : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-command-group-label element.</summary>
public sealed partial class NativeWebCommandGroupLabelMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-group-label");

    internal NativeWebCommandGroupLabelMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandGroupLabelMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandGroupLabelMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandGroupLabelMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandGroupLabelMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandGroupLabelMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the field stays a real input.</summary>
public sealed partial class NativeWebCommandInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-command-input element.</summary>
public sealed partial class NativeWebCommandInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-input");

    internal NativeWebCommandInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandInputMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-command&gt;`.</summary>
public sealed partial class NativeWebCommandItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Keeps the command from running. Arrow keys and the pointer skip it. Sets `data-disabled` and `aria-disabled`.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The command's position among all visible commands, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public Property<double?> Index => Property<double?>(name: "index");

    /// <summary>More words the search matches.</summary>
    public Property<string[]?> Keywords => Property<string[]?>(name: "keywords");

    /// <summary>The text the search matches, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public Property<string?> Label => Property<string?>(name: "label");

    /// <summary>The page choosing this command opens, by the `value` of a `CommandPage`.</summary>
    public Property<string?> Page => Property<string?>(name: "page");

    /// <summary>A keyboard shortcut that runs the command while it's in the page, like `"mod+p"`. Sets `aria-keyshortcuts`, and a `CommandShortcut` inside shows it.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");

    /// <summary>Passed to `action` and `valuechange`, and identifies the command. Without it, one is generated.</summary>
    public Property<string?> Value => Property<string?>(name: "value");

    /// <summary>Runs when the command runs, before `action`, with the click or key press that ran it, or a new `select` Event for a shortcut or a controller's `run()`. Call `event.preventDefault()` to skip `action` and the page. Return a Promise to mark the command pending until it settles, like `action`.</summary>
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

/// <summary>Builds the server-rendered ui-command-item element.</summary>
public sealed partial class NativeWebCommandItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-item");

    internal NativeWebCommandItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Passed to `action` and `valuechange`, and identifies the command. Without it, one is generated.</summary>
    public NativeWebCommandItemMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The text the search matches, when the content isn't plain text. Not the accessible name: use `aria-label` for that.</summary>
    public NativeWebCommandItemMarkup Label(string value)
    {
        Markup.Set("label", value);
        return this;
    }

    /// <summary>More words the search matches. In the attribute, separate values with commas.</summary>
    public NativeWebCommandItemMarkup Keywords(string value)
    {
        Markup.Set("keywords", value);
        return this;
    }

    /// <summary>Keeps the command from running. Arrow keys and the pointer skip it. Sets `data-disabled` and `aria-disabled`.</summary>
    public NativeWebCommandItemMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>A keyboard shortcut that runs the command while it's in the page, like `"mod+p"`. Sets `aria-keyshortcuts`, and a `CommandShortcut` inside shows it.</summary>
    public NativeWebCommandItemMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The page choosing this command opens, by the `value` of a `CommandPage`.</summary>
    public NativeWebCommandItemMarkup Page(string value)
    {
        Markup.Set("page", value);
        return this;
    }

    /// <summary>The command's position among all visible commands, for virtualized lists that render only some. Sets `aria-posinset` and `aria-setsize`.</summary>
    public NativeWebCommandItemMarkup Index(double value)
    {
        Markup.Number("index", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>An icon inside a command. Screen readers and filtering skip it.</summary>
public sealed partial class NativeWebCommandItemIcon : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public Property<bool> Mirror => Property<bool>(name: "mirror");
}

/// <summary>Builds the server-rendered ui-command-item-icon element.</summary>
public sealed partial class NativeWebCommandItemIconMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-item-icon");

    internal NativeWebCommandItemIconMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandItemIconMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandItemIconMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandItemIconMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Flips the icon horizontally in right-to-left text, for icons that point a way, like arrows and chevrons. Icons that picture a thing, like a clock or a check, stay as they are.</summary>
    public NativeWebCommandItemIconMarkup Mirror(bool value)
    {
        Markup.Boolean("mirror", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandItemIconMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandItemIconMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Its text, with what the search matched in &lt;mark&gt;. It holds text only.</summary>
public sealed partial class NativeWebCommandItemText : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-command-item-text element.</summary>
public sealed partial class NativeWebCommandItemTextMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-item-text");

    internal NativeWebCommandItemTextMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandItemTextMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandItemTextMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandItemTextMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandItemTextMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandItemTextMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-command&gt;`.</summary>
public sealed partial class NativeWebCommandList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-command-list element.</summary>
public sealed partial class NativeWebCommandListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-list");

    internal NativeWebCommandListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-command-item in the documented composition.</summary>
    public NativeWebCommandListMarkup Item(Action<NativeWebCommandItemMarkup> configure)
    {
        var part = new NativeWebCommandItemMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>A wrapper that doesn't split the list for assistive technology.</summary>
public sealed partial class NativeWebCommandPage : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The page's name, which a command's `page` opens. Leave it out for the first page.</summary>
    public Property<string?> Value => Property<string?>(name: "value");
}

/// <summary>Builds the server-rendered ui-command-page element.</summary>
public sealed partial class NativeWebCommandPageMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-page");

    internal NativeWebCommandPageMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandPageMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandPageMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandPageMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The page's name, which a command's `page` opens. Leave it out for the first page.</summary>
    public NativeWebCommandPageMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandPageMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandPageMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-command&gt;`.</summary>
public sealed partial class NativeWebCommandSeparator : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-command-separator element.</summary>
public sealed partial class NativeWebCommandSeparatorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-separator");

    internal NativeWebCommandSeparatorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandSeparatorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandSeparatorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandSeparatorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandSeparatorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandSeparatorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-command&gt;`.</summary>
public sealed partial class NativeWebCommandShortcut : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The keys to show, like `"mod+p"`. Inside a command, its `shortcut`.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");
}

/// <summary>Builds the server-rendered ui-command-shortcut element.</summary>
public sealed partial class NativeWebCommandShortcutMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-shortcut");

    internal NativeWebCommandShortcutMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandShortcutMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandShortcutMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandShortcutMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The keys to show, like `"mod+p"`. Inside a command, its `shortcut`.</summary>
    public NativeWebCommandShortcutMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandShortcutMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandShortcutMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-command&gt;`.</summary>
public sealed partial class NativeWebCommandStatus : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-command-status element.</summary>
public sealed partial class NativeWebCommandStatusMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-command-status");

    internal NativeWebCommandStatusMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebCommandStatusMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebCommandStatusMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebCommandStatusMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-command&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebCommandStatusMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebCommandStatusMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
