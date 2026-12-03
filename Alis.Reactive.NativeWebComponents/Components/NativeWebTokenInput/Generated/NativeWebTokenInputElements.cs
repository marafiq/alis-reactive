using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Mix editable text with tokens for files, people, tags, and other references.</summary>
public sealed partial class NativeWebTokenInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The value: text and tokens. `setValue()`: Replaces the value as one undoable step. Returns false when the change was canceled or nothing changed. `getText()`: The value as codec text, like `Ask [@Ada](mention:ada)`. `getLabel()`: The value as people read it, with each token's label. `insert()`: Inserts text, a token or a value at the caret, the end or a range, as one undoable step. With `resolve`, a token is pending until it settles: updated with what it resolves to, removed if it rejects. Returns false when the change was canceled. `updateToken()`: Changes a token's status, data or label without an undo step or a caret move. Returns false when there's no such token or nothing changed. `removeToken()`: Removes a token as one undoable step. Returns false when the change was canceled or nothing changed. `undo()`: Undoes the last step. Returns false when there was none or the change was canceled. `redo()`: Redoes the last undone step. Returns false when there was none or the change was canceled. `canUndo()`: Whether there's a step to undo. `canRedo()`: Whether there's a step to redo. `clear()`: Empties the input as one undoable step. Returns false when the change was canceled or nothing changed. `focus()`: Focuses the editor, with the caret at its start or end.</summary>
    public OmitObject Api => LiveObject<OmitObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The value: text and tokens. `setValue()`: Replaces the value as one undoable step. Returns false when the change was canceled or nothing changed. `getText()`: The value as codec text, like `Ask [@Ada](mention:ada)`. `getLabel()`: The value as people read it, with each token's label. `insert()`: Inserts text, a token or a value at the caret, the end or a range, as one undoable step. With `resolve`, a token is pending until it settles: updated with what it resolves to, removed if it rejects. Returns false when the change was canceled. `updateToken()`: Changes a token's status, data or label without an undo step or a caret move. Returns false when there's no such token or nothing changed. `removeToken()`: Removes a token as one undoable step. Returns false when the change was canceled or nothing changed. `undo()`: Undoes the last step. Returns false when there was none or the change was canceled. `redo()`: Redoes the last undone step. Returns false when there was none or the change was canceled. `canUndo()`: Whether there's a step to undo. `canRedo()`: Whether there's a step to redo. `clear()`: Empties the input as one undoable step. Returns false when the change was canceled or nothing changed. `focus()`: Focuses the editor, with the caret at its start or end.</summary>
    public ReadOnly<OmitObject> ApiReference => ReadOnly<OmitObject>(name: "api");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>How tokens become text and back.</summary>
    public TokenCodecObject Codec => LiveObject<TokenCodecObject>(name: "codec", optional: true, nullable: true);

    /// <summary>How tokens become text and back.</summary>
    public Property<TokenCodecObject?> CodecReference => Property<TokenCodecObject?>(name: "codec", optional: true);

    /// <summary>Reads, edits and focuses the input from anywhere. Create one with `createTokenInputController()`.</summary>
    public ControllerObject Controller => LiveObject<ControllerObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Reads, edits and focuses the input from anywhere. Create one with `createTokenInputController()`.</summary>
    public Property<ControllerObject?> ControllerReference => Property<ControllerObject?>(name: "controller", optional: true);

    /// <summary>What copying writes as plain text: `"codec"` keeps tokens through any app that pastes text, `"label"` writes what people read.</summary>
    public Property<CopyChoice?> Copy => Property<CopyChoice?>(name: "copy");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The value at first, which a form reset returns to. The `value` attribute sets it as codec text.</summary>
    public Property<TokenInputValueList<TData>?> DefaultValue<TData>() => Property<TokenInputValueList<TData>?>(name: "defaultValue", optional: true);

    /// <summary>Disables the input: it can't be focused or changed, and isn't submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>What a token says to screen readers besides its label.</summary>
    public Callback<TokenObject, string> GetTokenDescription => Callback<TokenObject, string>(name: "getTokenDescription", optional: true);

    /// <summary>Undo history: how many steps it keeps, and how long a typing pause starts a new step.</summary>
    public UndoStackOptionsObject History => LiveObject<UndoStackOptionsObject>(name: "history", optional: true, nullable: true);

    /// <summary>Undo history: how many steps it keeps, and how long a typing pause starts a new step.</summary>
    public Property<UndoStackOptionsData?> HistoryData => Property<UndoStackOptionsData?>(name: "history", optional: true);

    /// <summary>Undo history: how many steps it keeps, and how long a typing pause starts a new step.</summary>
    public Property<UndoStackOptionsObject?> HistoryReference => Property<UndoStackOptionsObject?>(name: "history", optional: true);

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>The name the codec text submits under. Without one, the input submits nothing.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Keeps the input focusable and submitted, but stops changes.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Blocks form submission while the input is empty.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>Which keys submit: `"enter"`, with Shift+Enter for a new line, or `"mod+enter"`, with Enter for a new line, which many Japanese and Chinese writers prefer.</summary>
    public Property<SubmitShortcutChoice?> SubmitShortcut => Property<SubmitShortcutChoice?>(name: "submitShortcut");

    /// <summary>How Backspace and Delete treat a token next to the caret. `"whole"` removes it in one press, `"select"` selects it first and removes it on the second, and `"revert"` turns it back into its text, so a trigger menu opens on it again.</summary>
    public Property<TokenDeletionChoice?> TokenDeletion => Property<TokenDeletionChoice?>(name: "tokenDeletion");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The value. Pass it to control the input.</summary>
    public Property<TokenInputValueList<TData>> Value<TData>() => Property<TokenInputValueList<TData>>(name: "value");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs when typing, pasting, a menu, undo or a controller wants to change the value. `event.detail.reason` says why, `event.detail.removed` lists removed tokens, and `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for ApiFocusOptionsAt.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiFocusOptionsAtChoice>))]
    public enum ApiFocusOptionsAtChoice
    {
        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,

        /// <summary>start</summary>
        [JsonStringEnumMemberName("start")]
        Start,
    }

    /// <summary>The { at?: "start" | "end" | undefined; } object.</summary>
    public sealed class ApiFocusOptionsAtObject : JsObject
    {
        /// <summary>Accesses at.</summary>
        public Property<ApiFocusOptionsAtChoice?> At => Property<ApiFocusOptionsAtChoice?>(name: "at", optional: true);
    }

    /// <summary>Data accepted by ApiFocusOptions.</summary>
    public sealed record ApiFocusOptionsAtData
    {
        /// <summary>at</summary>
        [JsonPropertyName("at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ApiFocusOptionsAtChoice? At { get; init; }
    }

    /// <summary>The values UI SDK accepts for ApiClearOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiClearOptionsReasonChoice>))]
    public enum ApiClearOptionsReasonChoice
    {
        /// <summary>cut</summary>
        [JsonStringEnumMemberName("cut")]
        Cut,

        /// <summary>drop</summary>
        [JsonStringEnumMemberName("drop")]
        Drop,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>input-change</summary>
        [JsonStringEnumMemberName("input-change")]
        InputChange,

        /// <summary>item-press</summary>
        [JsonStringEnumMemberName("item-press")]
        ItemPress,

        /// <summary>paste</summary>
        [JsonStringEnumMemberName("paste")]
        Paste,

        /// <summary>redo</summary>
        [JsonStringEnumMemberName("redo")]
        Redo,

        /// <summary>remove-press</summary>
        [JsonStringEnumMemberName("remove-press")]
        RemovePress,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,

        /// <summary>restore</summary>
        [JsonStringEnumMemberName("restore")]
        Restore,

        /// <summary>undo</summary>
        [JsonStringEnumMemberName("undo")]
        Undo,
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

    /// <summary>The TokenInputChangeOptions object.</summary>
    public sealed class TokenInputChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiClearOptionsReasonChoice?> Reason => Property<ApiClearOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiGetValueResultEntryValueStatus.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiGetValueResultEntryValueStatusChoice>))]
    public enum ApiGetValueResultEntryValueStatusChoice
    {
        /// <summary>pending</summary>
        [JsonStringEnumMemberName("pending")]
        Pending,

        /// <summary>unresolved</summary>
        [JsonStringEnumMemberName("unresolved")]
        Unresolved,
    }

    /// <summary>Data accepted by ApiGetValueResultEntryValue.</summary>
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
        public ApiGetValueResultEntryValueStatusChoice? Status { get; init; }

        /// <summary>What the chip renders from, like an icon or a run state. Never serialized.</summary>
        [JsonPropertyName("data")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public System.Collections.Generic.Dictionary<string, TData>? Data { get; init; }
    }

    /// <summary>Items accepted by TokenInputValue.</summary>
    public sealed class TokenInputValueList<TData> : System.Collections.Generic.List<NativeWebChoice<string, TokenData<TData>>>
    {
    }

    /// <summary>The Token object.</summary>
    public sealed class TokenObject : JsObject
    {
        /// <summary>Kind, like `"mention"`, `"file"` or `"skill"`.</summary>
        public Property<string> Type => Property<string>(name: "type");

        /// <summary>The id it stands for.</summary>
        public Property<string> Value => Property<string>(name: "value");

        /// <summary>The text it shows, reads as and falls back to.</summary>
        public Property<string> Label => Property<string>(name: "label");

        /// <summary>Stable identity, generated when missing.</summary>
        public Property<string?> Id => Property<string?>(name: "id", optional: true);

        /// <summary>`"pending"` while it loads, `"unresolved"` when it needs the user, like an ambiguous mention.</summary>
        public Property<ApiGetValueResultEntryValueStatusChoice?> Status => Property<ApiGetValueResultEntryValueStatusChoice?>(name: "status", optional: true);

        /// <summary>What the chip renders from, like an icon or a run state. Never serialized.</summary>
        public Property<System.Collections.Generic.Dictionary<string, TData>?> Data<TData>() => Property<System.Collections.Generic.Dictionary<string, TData>?>(name: "data", optional: true);
    }

    /// <summary>Arguments passed to escape.</summary>
    public sealed class ApiGetTextCodecEscapeArguments : JsObject
    {
        /// <summary>text</summary>
        public ReadOnly<string> Text => Argument<string>(0);

        /// <summary>next</summary>
        public ReadOnly<TokenObject?> Next => Argument<TokenObject?>(1);
    }

    /// <summary>The TokenCodec object.</summary>
    public sealed class TokenCodecObject : JsObject
    {
        /// <summary>The text a token is written as.</summary>
        public Callback<TokenObject, string> Format => Callback<TokenObject, string>(name: "format");

        /// <summary>Text back into a value, with tokens wherever their text appears.</summary>
        public MethodResult<TokenInputValueList<TData>> Parse<TData>(Arg<string> @text) => Method<TokenInputValueList<TData>>([@text], name: "parse");

        /// <summary>How plain text is written so `parse` reads it back as text. `next` is the token that follows it, if any. Defaults to the text as is.</summary>
        public Callback<ApiGetTextCodecEscapeArguments, string> Escape => Callback<ApiGetTextCodecEscapeArguments, string>(name: "escape", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiInsertOptionsAt.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiInsertOptionsAtChoice>))]
    public enum ApiInsertOptionsAtChoice
    {
        /// <summary>caret</summary>
        [JsonStringEnumMemberName("caret")]
        Caret,

        /// <summary>end</summary>
        [JsonStringEnumMemberName("end")]
        End,
    }

    /// <summary>Data accepted by ApiInsertOptionsAtValue.</summary>
    public sealed record TextRangeData
    {
        /// <summary>start</summary>
        [JsonPropertyName("start")]
        public required double Start { get; init; }

        /// <summary>end</summary>
        [JsonPropertyName("end")]
        public required double End { get; init; }
    }

    /// <summary>The TokenInputChangeOptions &amp; { at?: "end" | "caret" | TextRange | undefined; resolve?: PromiseLike&lt;void | Partial&lt;Token&gt;&gt; | undefined; } object.</summary>
    public sealed class ApiInsertOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiClearOptionsReasonChoice?> Reason => Property<ApiClearOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);

        /// <summary>Where it goes.</summary>
        public Property<NativeWebChoice<ApiInsertOptionsAtChoice, TextRangeData>?> At => Property<NativeWebChoice<ApiInsertOptionsAtChoice, TextRangeData>?>(name: "at", optional: true);
    }

    /// <summary>The Partial&lt;Omit&lt;Token, "id"&gt;&gt; object.</summary>
    public sealed class PartialObject : JsObject
    {
        /// <summary>The text it shows, reads as and falls back to.</summary>
        public Property<string?> Label => Property<string?>(name: "label", optional: true);

        /// <summary>The id it stands for.</summary>
        public Property<string?> Value => Property<string?>(name: "value", optional: true);

        /// <summary>`"pending"` while it loads, `"unresolved"` when it needs the user, like an ambiguous mention.</summary>
        public Property<ApiGetValueResultEntryValueStatusChoice?> Status => Property<ApiGetValueResultEntryValueStatusChoice?>(name: "status", optional: true);

        /// <summary>Kind, like `"mention"`, `"file"` or `"skill"`.</summary>
        public Property<string?> Type => Property<string?>(name: "type", optional: true);

        /// <summary>What the chip renders from, like an icon or a run state. Never serialized.</summary>
        public Property<System.Collections.Generic.Dictionary<string, TData>?> Data<TData>() => Property<System.Collections.Generic.Dictionary<string, TData>?>(name: "data", optional: true);
    }

    /// <summary>Data accepted by ApiUpdateTokenPatch.</summary>
    public sealed record PartialData<TData>
    {
        /// <summary>The text it shows, reads as and falls back to.</summary>
        [JsonPropertyName("label")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Label { get; init; }

        /// <summary>The id it stands for.</summary>
        [JsonPropertyName("value")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Value { get; init; }

        /// <summary>`"pending"` while it loads, `"unresolved"` when it needs the user, like an ambiguous mention.</summary>
        [JsonPropertyName("status")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ApiGetValueResultEntryValueStatusChoice? Status { get; init; }

        /// <summary>Kind, like `"mention"`, `"file"` or `"skill"`.</summary>
        [JsonPropertyName("type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Type { get; init; }

        /// <summary>What the chip renders from, like an icon or a run state. Never serialized.</summary>
        [JsonPropertyName("data")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public System.Collections.Generic.Dictionary<string, TData>? Data { get; init; }
    }

    /// <summary>The Omit&lt;{ getValue: () =&gt; TokenInputValue; setValue: (value: TokenInputValue, options?: TokenInputChangeOptions | undefined) =&gt; boolean; ... 11 more ...; editor: TextEditorAdapter; }, "editor"&gt; object.</summary>
    public sealed class OmitObject : JsObject
    {
        /// <summary>Focuses the editor, with the caret at its start or end.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Focuses the editor, with the caret at its start or end.</summary>
        public void Focus(Arg<ApiFocusOptionsAtData> @options) => Method([@options], name: "focus");

        /// <summary>Empties the input as one undoable step.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Empties the input as one undoable step.</summary>
        public MethodResult<bool> Clear(TypedSource<TokenInputChangeOptionsObject> @options) => Method<bool>([(Arg<TokenInputChangeOptionsObject>)@options], name: "clear");

        /// <summary>Undoes the last step. Returns false when there was none or the change was canceled.</summary>
        public MethodResult<bool> Undo() => Method<bool>(name: "undo");

        /// <summary>Redoes the last undone step. Returns false when there was none or the change was canceled.</summary>
        public MethodResult<bool> Redo() => Method<bool>(name: "redo");

        /// <summary>The value: text and tokens.</summary>
        public MethodResult<TokenInputValueList<TData>> GetValue<TData>() => Method<TokenInputValueList<TData>>(name: "getValue");

        /// <summary>Replaces the value as one undoable step.</summary>
        public MethodResult<bool> SetValue<TData>(Arg<TokenInputValueList<TData>> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Replaces the value as one undoable step.</summary>
        public MethodResult<bool> SetValue<TData>(Arg<TokenInputValueList<TData>> @value, TypedSource<TokenInputChangeOptionsObject> @options) => Method<bool>([@value, (Arg<TokenInputChangeOptionsObject>)@options], name: "setValue");

        /// <summary>The value as codec text, like `Ask [@Ada](mention:ada)`.</summary>
        public MethodResult<string> GetText() => Method<string>(name: "getText");

        /// <summary>The value as codec text, like `Ask [@Ada](mention:ada)`.</summary>
        public MethodResult<string> GetText(TypedSource<TokenCodecObject> @codec) => Method<string>([(Arg<TokenCodecObject>)@codec], name: "getText");

        /// <summary>The value as people read it, with each token's label.</summary>
        public MethodResult<string> GetLabel() => Method<string>(name: "getLabel");

        /// <summary>Inserts text, a token or a value at the caret, the end or a range, as one undoable step. With</summary>
        public MethodResult<bool> Insert<TData>(Arg<NativeWebChoice<string, NativeWebChoice<TokenInputValueList<TData>, TokenData<TData>>>> @content) => Method<bool>([@content], name: "insert");

        /// <summary>Inserts text, a token or a value at the caret, the end or a range, as one undoable step. With</summary>
        public MethodResult<bool> Insert<TData>(Arg<NativeWebChoice<string, NativeWebChoice<TokenInputValueList<TData>, TokenData<TData>>>> @content, TypedSource<ApiInsertOptionsObject> @options) => Method<bool>([@content, (Arg<ApiInsertOptionsObject>)@options], name: "insert");

        /// <summary>Changes a token's status, data or label without an undo step or a caret move.</summary>
        public MethodResult<bool> UpdateToken<TData>(Arg<string> @id, Arg<PartialData<TData>> @patch) => Method<bool>([@id, @patch], name: "updateToken");

        /// <summary>Removes a token as one undoable step.</summary>
        public MethodResult<bool> RemoveToken(Arg<string> @id) => Method<bool>([@id], name: "removeToken");

        /// <summary>Removes a token as one undoable step.</summary>
        public MethodResult<bool> RemoveToken(Arg<string> @id, TypedSource<TokenInputChangeOptionsObject> @options) => Method<bool>([@id, (Arg<TokenInputChangeOptionsObject>)@options], name: "removeToken");

        /// <summary>Whether there's a step to undo.</summary>
        public MethodResult<bool> CanUndo() => Method<bool>(name: "canUndo");

        /// <summary>Whether there's a step to redo.</summary>
        public MethodResult<bool> CanRedo() => Method<bool>(name: "canRedo");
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
    public sealed class ControllerEditorTextBeforeAnswerTextOffsetObject : JsObject
    {
        /// <summary>Accesses text.</summary>
        public Property<string> Text => Property<string>(name: "text");

        /// <summary>Accesses offset.</summary>
        public Property<double> Offset => Property<double>(name: "offset");
    }

    /// <summary>Data accepted by ControllerEditorTextBeforeAnswer.</summary>
    public sealed record ControllerEditorTextBeforeAnswerTextOffsetData
    {
        /// <summary>text</summary>
        [JsonPropertyName("text")]
        public required string Text { get; init; }

        /// <summary>offset</summary>
        [JsonPropertyName("offset")]
        public required double Offset { get; init; }
    }

    /// <summary>Arguments passed to textBefore.</summary>
    public sealed class ControllerEditorTextBeforeArguments : JsObject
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

    /// <summary>Arguments passed to selection.</summary>
    public sealed class ControllerEditorSelectionArguments : JsObject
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

    /// <summary>Data accepted by ControllerEditorRectAtAnswer.</summary>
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
    public sealed class ControllerEditorRectAtArguments : JsObject
    {
        /// <summary>offset</summary>
        public ReadOnly<double> Offset => Argument<double>(0);
    }

    /// <summary>The EditorReplaceOptions object.</summary>
    public sealed class EditorReplaceOptionsObject : JsObject
    {

    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class ControllerEditorSubscribeResultObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>The values UI SDK accepts for ControllerEditorSubscribeListenerChangeType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ControllerEditorSubscribeListenerChangeTypeChoice>))]
    public enum ControllerEditorSubscribeListenerChangeTypeChoice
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
        public Property<ControllerEditorSubscribeListenerChangeTypeChoice> Type => Property<ControllerEditorSubscribeListenerChangeTypeChoice>(name: "type");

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

    /// <summary>The values UI SDK accepts for ControllerEditorSubscribeListenerFunctionInvokeChangeValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ControllerEditorSubscribeListenerFunctionInvokeChangeValueTypeChoice>))]
    public enum ControllerEditorSubscribeListenerFunctionInvokeChangeValueTypeChoice
    {
        /// <summary>input</summary>
        [JsonStringEnumMemberName("input")]
        Input,
    }

    /// <summary>Data accepted by ControllerEditorSubscribeListenerFunctionInvokeChangeValue.</summary>
    public sealed record ControllerEditorSubscribeListenerFunctionInvokeChangeValueInputData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required ControllerEditorSubscribeListenerFunctionInvokeChangeValueTypeChoice Type { get; init; }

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

    /// <summary>The values UI SDK accepts for ControllerEditorSubscribeListenerFunctionInvokeChangeValueType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ControllerEditorSubscribeListenerFunctionInvokeChangeValueTypeChoiceType>))]
    public enum ControllerEditorSubscribeListenerFunctionInvokeChangeValueTypeChoiceType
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

    /// <summary>Data accepted by ControllerEditorSubscribeListenerFunctionInvokeChangeValue.</summary>
    public sealed record ControllerEditorSubscribeListenerFunctionInvokeChangeValueTypeData
    {
        /// <summary>type</summary>
        [JsonPropertyName("type")]
        public required ControllerEditorSubscribeListenerFunctionInvokeChangeValueTypeChoiceType Type { get; init; }
    }

    /// <summary>The (change: EditorChange) =&gt; void object.</summary>
    public sealed class ControllerEditorSubscribeListenerFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke(Arg<NativeWebChoice<ControllerEditorSubscribeListenerFunctionInvokeChangeValueInputData, ControllerEditorSubscribeListenerFunctionInvokeChangeValueTypeData>> @change) => CallItself([@change]);
    }

    /// <summary>Arguments supplied to ControllerEditorSubscribeListener.</summary>
    public sealed class ControllerEditorSubscribeListenerInvocation : JsObject
    {
        /// <summary>change</summary>
        public EditorChangeObject Change => LiveObject<EditorChangeObject>("0");
    }

    /// <summary>Supplies a JavaScript listener for ControllerEditorSubscribeListener.</summary>
    public sealed class ControllerEditorSubscribeListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<ControllerEditorSubscribeListenerFunctionObject> Function => ReadOnly<ControllerEditorSubscribeListenerFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event<ControllerEditorSubscribeListenerInvocation> Invoked => Event<ControllerEditorSubscribeListenerInvocation>(name: "invoked");
    }

    /// <summary>Arguments passed to composing.</summary>
    public sealed class ControllerEditorComposingArguments : JsObject
    {

    }

    /// <summary>The (event?: Event | undefined) =&gt; void object.</summary>
    public sealed class ControllerEditorSubmitFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);

        /// <summary>Calls the function.</summary>
        public void Invoke(TypedSource<EventObject> @event) => CallItself([(Arg<EventObject>)@event]);
    }

    /// <summary>Arguments supplied to ControllerEditorSubmit.</summary>
    public sealed class ControllerEditorSubmitInvocation : JsObject
    {
        /// <summary>event</summary>
        public EventObject EventValue => LiveObject<EventObject>("0", optional: true);
    }

    /// <summary>Supplies a JavaScript listener for ControllerEditorSubmit.</summary>
    public sealed class ControllerEditorSubmitListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<ControllerEditorSubmitFunctionObject> Function => ReadOnly<ControllerEditorSubmitFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event<ControllerEditorSubmitInvocation> Invoked => Event<ControllerEditorSubmitInvocation>(name: "invoked");
    }

    /// <summary>The TextEditorAdapter object.</summary>
    public sealed class TextEditorAdapterObject : JsObject
    {
        /// <summary>The focused element that gets keys and the menu's ARIA. Undefined until it's in the page.</summary>
        public HTMLElementObject Element => LiveObject<HTMLElementObject>(name: "element", nullable: true);

        /// <summary>The focused element that gets keys and the menu's ARIA. Undefined until it's in the page.</summary>
        public ReadOnly<HTMLElementObject?> ElementReference => ReadOnly<HTMLElementObject?>(name: "element");

        /// <summary>Up to `length` characters before the caret, and the offset they start at. A token reads as U+FFFC.</summary>
        public Callback<ControllerEditorTextBeforeArguments, ControllerEditorTextBeforeAnswerTextOffsetData?> TextBefore => Callback<ControllerEditorTextBeforeArguments, ControllerEditorTextBeforeAnswerTextOffsetData?>(name: "textBefore");

        /// <summary>The selection as text offsets, or null while unfocused.</summary>
        public Callback<ControllerEditorSelectionArguments, TextRangeData?> Selection => Callback<ControllerEditorSelectionArguments, TextRangeData?>(name: "selection");

        /// <summary>The rectangle at a text offset, for anchoring.</summary>
        public Callback<ControllerEditorRectAtArguments, TextRectData?> RectAt => Callback<ControllerEditorRectAtArguments, TextRectData?>(name: "rectAt");

        /// <summary>Replaces a range with text or a token as one undoable step, and puts the caret after it.</summary>
        public void Replace<TData>(Arg<TextRangeData> @range, Arg<NativeWebChoice<string, TokenData<TData>>> @content) => Method([@range, @content], name: "replace");

        /// <summary>Replaces a range with text or a token as one undoable step, and puts the caret after it.</summary>
        public void Replace<TData>(Arg<TextRangeData> @range, Arg<NativeWebChoice<string, TokenData<TData>>> @content, TypedSource<EditorReplaceOptionsObject> @options) => Method([@range, @content, (Arg<EditorReplaceOptionsObject>)@options], name: "replace");

        /// <summary>Calls `listener` for text edits, caret moves and composition. Returns a cleanup.</summary>
        public ControllerEditorSubscribeResultObject Subscribe(TypedSource<ControllerEditorSubscribeListenerFunctionObject> @listener) => ReturnedObject<ControllerEditorSubscribeResultObject>([(Arg<ControllerEditorSubscribeListenerFunctionObject>)@listener], name: "subscribe");

        /// <summary>Whether an input method is composing.</summary>
        public Callback<ControllerEditorComposingArguments, bool> Composing => Callback<ControllerEditorComposingArguments, bool>(name: "composing");

        /// <summary>Whether `replace` accepts tokens.</summary>
        public Property<bool?> Tokens => Property<bool?>(name: "tokens", optional: true);

        /// <summary>Sends what's typed, like a form submit, for items that end with `after: "submit"`.</summary>
        public Property<ControllerEditorSubmitFunctionObject?> Submit => Property<ControllerEditorSubmitFunctionObject?>(name: "submit", optional: true);
    }

    /// <summary>The { getValue: () =&gt; TokenInputValue; setValue: (value: TokenInputValue, options?: TokenInputChangeOptions | undefined) =&gt; boolean; ... 11 more ...; editor: TextEditorAdapter; } object.</summary>
    public sealed class ControllerObject : JsObject
    {
        /// <summary>The value: text and tokens.</summary>
        public MethodResult<TokenInputValueList<TData>> GetValue<TData>() => Method<TokenInputValueList<TData>>(name: "getValue");

        /// <summary>Replaces the value as one undoable step.</summary>
        public MethodResult<bool> SetValue<TData>(Arg<TokenInputValueList<TData>> @value) => Method<bool>([@value], name: "setValue");

        /// <summary>Replaces the value as one undoable step.</summary>
        public MethodResult<bool> SetValue<TData>(Arg<TokenInputValueList<TData>> @value, TypedSource<TokenInputChangeOptionsObject> @options) => Method<bool>([@value, (Arg<TokenInputChangeOptionsObject>)@options], name: "setValue");

        /// <summary>The value as codec text, like `Ask [@Ada](mention:ada)`.</summary>
        public MethodResult<string> GetText() => Method<string>(name: "getText");

        /// <summary>The value as codec text, like `Ask [@Ada](mention:ada)`.</summary>
        public MethodResult<string> GetText(TypedSource<TokenCodecObject> @codec) => Method<string>([(Arg<TokenCodecObject>)@codec], name: "getText");

        /// <summary>The value as people read it, with each token's label.</summary>
        public MethodResult<string> GetLabel() => Method<string>(name: "getLabel");

        /// <summary>Inserts text, a token or a value at the caret, the end or a range, as one undoable step. With</summary>
        public MethodResult<bool> Insert<TData>(Arg<NativeWebChoice<string, NativeWebChoice<TokenInputValueList<TData>, TokenData<TData>>>> @content) => Method<bool>([@content], name: "insert");

        /// <summary>Inserts text, a token or a value at the caret, the end or a range, as one undoable step. With</summary>
        public MethodResult<bool> Insert<TData>(Arg<NativeWebChoice<string, NativeWebChoice<TokenInputValueList<TData>, TokenData<TData>>>> @content, TypedSource<ApiInsertOptionsObject> @options) => Method<bool>([@content, (Arg<ApiInsertOptionsObject>)@options], name: "insert");

        /// <summary>Changes a token's status, data or label without an undo step or a caret move.</summary>
        public MethodResult<bool> UpdateToken<TData>(Arg<string> @id, Arg<PartialData<TData>> @patch) => Method<bool>([@id, @patch], name: "updateToken");

        /// <summary>Removes a token as one undoable step.</summary>
        public MethodResult<bool> RemoveToken(Arg<string> @id) => Method<bool>([@id], name: "removeToken");

        /// <summary>Removes a token as one undoable step.</summary>
        public MethodResult<bool> RemoveToken(Arg<string> @id, TypedSource<TokenInputChangeOptionsObject> @options) => Method<bool>([@id, (Arg<TokenInputChangeOptionsObject>)@options], name: "removeToken");

        /// <summary>Undoes the last step. Returns false when there was none or the change was canceled.</summary>
        public MethodResult<bool> Undo() => Method<bool>(name: "undo");

        /// <summary>Redoes the last undone step. Returns false when there was none or the change was canceled.</summary>
        public MethodResult<bool> Redo() => Method<bool>(name: "redo");

        /// <summary>Whether there's a step to undo.</summary>
        public MethodResult<bool> CanUndo() => Method<bool>(name: "canUndo");

        /// <summary>Whether there's a step to redo.</summary>
        public MethodResult<bool> CanRedo() => Method<bool>(name: "canRedo");

        /// <summary>Empties the input as one undoable step.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Empties the input as one undoable step.</summary>
        public MethodResult<bool> Clear(TypedSource<TokenInputChangeOptionsObject> @options) => Method<bool>([(Arg<TokenInputChangeOptionsObject>)@options], name: "clear");

        /// <summary>Focuses the editor, with the caret at its start or end.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Focuses the editor, with the caret at its start or end.</summary>
        public void Focus(Arg<ApiFocusOptionsAtData> @options) => Method([@options], name: "focus");

        /// <summary>The editor a TriggerMenu outside the token input reads and writes. A menu inside it finds it on its own.</summary>
        public TextEditorAdapterObject Editor => LiveObject<TextEditorAdapterObject>(name: "editor");

        /// <summary>The editor a TriggerMenu outside the token input reads and writes. A menu inside it finds it on its own.</summary>
        public Property<TextEditorAdapterObject> EditorReference => Property<TextEditorAdapterObject>(name: "editor");
    }

    /// <summary>The values UI SDK accepts for Copy.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CopyChoice>))]
    public enum CopyChoice
    {
        /// <summary>codec</summary>
        [JsonStringEnumMemberName("codec")]
        Codec,

        /// <summary>label</summary>
        [JsonStringEnumMemberName("label")]
        Label,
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

    /// <summary>The UndoStackOptions object.</summary>
    public sealed class UndoStackOptionsObject : JsObject
    {
        /// <summary>How many entries are kept.</summary>
        public Property<double?> Limit => Property<double?>(name: "limit", optional: true);

        /// <summary>Milliseconds of pause after which typing starts a new entry.</summary>
        public Property<double?> GroupDelay => Property<double?>(name: "groupDelay", optional: true);
    }

    /// <summary>Data accepted by History.</summary>
    public sealed record UndoStackOptionsData
    {
        /// <summary>How many entries are kept.</summary>
        [JsonPropertyName("limit")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Limit { get; init; }

        /// <summary>Milliseconds of pause after which typing starts a new entry.</summary>
        [JsonPropertyName("groupDelay")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? GroupDelay { get; init; }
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

    /// <summary>Arguments passed to renderToken.</summary>
    public sealed class RenderTokenArguments : JsObject
    {
        /// <summary>token</summary>
        public ReadOnly<TokenObject> Token => Argument<TokenObject>(0);

        /// <summary>host</summary>
        public ReadOnly<HTMLElementObject> Host => Argument<HTMLElementObject>(1);
    }

    /// <summary>The values UI SDK accepts for SubmitShortcut.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SubmitShortcutChoice>))]
    public enum SubmitShortcutChoice
    {
        /// <summary>enter</summary>
        [JsonStringEnumMemberName("enter")]
        Enter,

        /// <summary>mod+enter</summary>
        [JsonStringEnumMemberName("mod+enter")]
        ModEnter,
    }

    /// <summary>The values UI SDK accepts for TokenDeletion.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TokenDeletionChoice>))]
    public enum TokenDeletionChoice
    {
        /// <summary>revert</summary>
        [JsonStringEnumMemberName("revert")]
        Revert,

        /// <summary>select</summary>
        [JsonStringEnumMemberName("select")]
        Select,

        /// <summary>whole</summary>
        [JsonStringEnumMemberName("whole")]
        Whole,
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

    /// <summary>The Event | MouseEvent | InputEvent | ClipboardEvent | DragEvent | KeyboardEvent object.</summary>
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

    /// <summary>The UiChangeDetail&lt;TokenInputValue, TokenInputValueChangeDetails&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiClearOptionsReasonChoice> Reason => Property<ApiClearOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public ValuechangeEventDetailEventObject EventValue => LiveObject<ValuechangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<ValuechangeEventDetailEventObject?> EventValueReference => Property<ValuechangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<ValuechangeEventDetailSourceChoice> Source => Property<ValuechangeEventDetailSourceChoice>(name: "source");

        /// <summary>The tokens the old value held and the new one doesn't, matched by id.</summary>
        public LiveObjects<TokenObject> Removed => LiveObjects<TokenObject>(name: "removed");

        /// <summary>The tokens the old value held and the new one doesn't, matched by id.</summary>
        public Property<TokenData<TData>[]> RemovedData<TData>() => Property<TokenData<TData>[]>(name: "removed");

        /// <summary>The tokens the old value held and the new one doesn't, matched by id.</summary>
        public Property<TokenObject[]> RemovedReference => Property<TokenObject[]>(name: "removed");

        /// <summary>The browser's input type for typing, like `"insertText"` or `"deleteContentBackward"`.</summary>
        public Property<string?> InputType => Property<string?>(name: "inputType", optional: true);

        /// <summary>Accesses value.</summary>
        public Property<TokenInputValueList<TData>> Value<TData>() => Property<TokenInputValueList<TData>>(name: "value");
    }

    /// <summary>The values UI SDK accepts for ValuechangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ValuechangeEventDetailValueReasonChoice>))]
    public enum ValuechangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiDetailedChangeEvent&lt;TokenInputValue, TokenInputValueChangeDetails&gt; object.</summary>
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

    /// <summary>Listens to callbacks invoked by the element.</summary>
    public sealed class CallbackHandlers : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>Runs when UI SDK calls renderToken.</summary>
        public Event<RenderTokenArguments> RenderToken => Event<RenderTokenArguments>("renderToken");
    }
}

/// <summary>Builds the server-rendered ui-token-input element.</summary>
public sealed partial class NativeWebTokenInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-token-input");

    internal NativeWebTokenInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTokenInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTokenInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTokenInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The value. Pass it to control the input.</summary>
    public NativeWebTokenInputMarkup Value(string value)
    {
        Markup.Set("value", value);
        return this;
    }

    /// <summary>Which keys submit: `"enter"`, with Shift+Enter for a new line, or `"mod+enter"`, with Enter for a new line, which many Japanese and Chinese writers prefer.</summary>
    public NativeWebTokenInputMarkup SubmitShortcut(NativeWebTokenInputSubmitShortcutOption value)
    {
        Markup.Set("submit-shortcut", value switch
        {
            NativeWebTokenInputSubmitShortcutOption.Enter => "enter",
            NativeWebTokenInputSubmitShortcutOption.ModEnter => "mod+enter",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How Backspace and Delete treat a token next to the caret. `"whole"` removes it in one press, `"select"` selects it first and removes it on the second, and `"revert"` turns it back into its text, so a trigger menu opens on it again.</summary>
    public NativeWebTokenInputMarkup TokenDeletion(NativeWebTokenInputTokenDeletionOption value)
    {
        Markup.Set("token-deletion", value switch
        {
            NativeWebTokenInputTokenDeletionOption.Select => "select",
            NativeWebTokenInputTokenDeletionOption.Whole => "whole",
            NativeWebTokenInputTokenDeletionOption.Revert => "revert",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>What copying writes as plain text: `"codec"` keeps tokens through any app that pastes text, `"label"` writes what people read.</summary>
    public NativeWebTokenInputMarkup Copy(NativeWebTokenInputCopyOption value)
    {
        Markup.Set("copy", value switch
        {
            NativeWebTokenInputCopyOption.Label => "label",
            NativeWebTokenInputCopyOption.Codec => "codec",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Disables the input: it can't be focused or changed, and isn't submitted.</summary>
    public NativeWebTokenInputMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Keeps the input focusable and submitted, but stops changes.</summary>
    public NativeWebTokenInputMarkup ReadOnly(bool value)
    {
        Markup.Boolean("read-only", value);
        return this;
    }

    /// <summary>Blocks form submission while the input is empty.</summary>
    public NativeWebTokenInputMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>The name the codec text submits under. Without one, the input submits nothing.</summary>
    public NativeWebTokenInputMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when the input isn't inside it.</summary>
    public NativeWebTokenInputMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebTokenInputMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-token-input-editor in the documented composition.</summary>
    public NativeWebTokenInputMarkup Editor(Action<NativeWebTokenInputEditorMarkup> configure)
    {
        var part = new NativeWebTokenInputEditorMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for submit-shortcut.</summary>
public enum NativeWebTokenInputSubmitShortcutOption
{
    /// <summary>enter</summary>
    Enter,
    /// <summary>mod+enter</summary>
    ModEnter
}

/// <summary>Values for token-deletion.</summary>
public enum NativeWebTokenInputTokenDeletionOption
{
    /// <summary>select</summary>
    Select,
    /// <summary>whole</summary>
    Whole,
    /// <summary>revert</summary>
    Revert
}

/// <summary>Values for copy.</summary>
public enum NativeWebTokenInputCopyOption
{
    /// <summary>label</summary>
    Label,
    /// <summary>codec</summary>
    Codec
}

/// <summary>Part of `&lt;ui-token-input&gt;`.</summary>
public sealed partial class NativeWebTokenInputEditor : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Text shown while the input is empty, through `aria-placeholder`. Show it with `data-empty:before:content-[attr(aria-placeholder)]`.</summary>
    public Property<string?> Placeholder => Property<string?>(name: "placeholder");
}

/// <summary>Builds the server-rendered ui-token-input-editor element.</summary>
public sealed partial class NativeWebTokenInputEditorMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-token-input-editor");

    internal NativeWebTokenInputEditorMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTokenInputEditorMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTokenInputEditorMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTokenInputEditorMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Text shown while the input is empty, through `aria-placeholder`. Show it with `data-empty:before:content-[attr(aria-placeholder)]`.</summary>
    public NativeWebTokenInputEditorMarkup Placeholder(string value)
    {
        Markup.Set("placeholder", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-token-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTokenInputEditorMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTokenInputEditorMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-token-input&gt;`.</summary>
public sealed partial class NativeWebTokenInputToken : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The id of the token it shows. Adapters pass it for you.</summary>
    public Property<string?> Token => Property<string?>(name: "token");
}

/// <summary>Builds the server-rendered ui-token-input-token element.</summary>
public sealed partial class NativeWebTokenInputTokenMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-token-input-token");

    internal NativeWebTokenInputTokenMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTokenInputTokenMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTokenInputTokenMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTokenInputTokenMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the token it shows. Adapters pass it for you.</summary>
    public NativeWebTokenInputTokenMarkup Token(string value)
    {
        Markup.Set("token", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-token-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTokenInputTokenMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTokenInputTokenMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-token-input-token-remove in the documented composition.</summary>
    public NativeWebTokenInputTokenMarkup TokenRemove(Action<NativeWebTokenInputTokenRemoveMarkup> configure)
    {
        var part = new NativeWebTokenInputTokenRemoveMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-token-input&gt;`.</summary>
public sealed partial class NativeWebTokenInputTokenRemove : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The id of the token it shows. Adapters pass it for you.</summary>
    public Property<string?> Token => Property<string?>(name: "token");
}

/// <summary>Builds the server-rendered ui-token-input-token-remove element.</summary>
public sealed partial class NativeWebTokenInputTokenRemoveMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-token-input-token-remove");

    internal NativeWebTokenInputTokenRemoveMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebTokenInputTokenRemoveMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebTokenInputTokenRemoveMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebTokenInputTokenRemoveMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the token it shows. Adapters pass it for you.</summary>
    public NativeWebTokenInputTokenRemoveMarkup Token(string value)
    {
        Markup.Set("token", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-token-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebTokenInputTokenRemoveMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebTokenInputTokenRemoveMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
