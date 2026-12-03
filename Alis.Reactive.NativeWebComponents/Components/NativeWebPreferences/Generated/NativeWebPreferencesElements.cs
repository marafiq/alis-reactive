using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Apply user preferences to data attributes so your styles can follow them.</summary>
public sealed partial class NativeWebPreferences : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The preferences to show, from `createPreference` or `createColorScheme`.</summary>
    public LiveObjects<PreferenceLikeObject> Preferences => LiveObjects<PreferenceLikeObject>(name: "preferences");

    /// <summary>The preferences to show, from `createPreference` or `createColorScheme`.</summary>
    public Property<PreferenceLikeObject[]> PreferencesReference => Property<PreferenceLikeObject[]>(name: "preferences");

    /// <summary>The values UI SDK accepts for PreferencesItemStorageKind.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PreferencesItemStorageKindChoice>))]
    public enum PreferencesItemStorageKindChoice
    {
        /// <summary>cookie</summary>
        [JsonStringEnumMemberName("cookie")]
        Cookie,

        /// <summary>local</summary>
        [JsonStringEnumMemberName("local")]
        Local,

        /// <summary>session</summary>
        [JsonStringEnumMemberName("session")]
        Session,
    }

    /// <summary>The StorageScriptOptions object.</summary>
    public sealed class StorageScriptOptionsObject : JsObject
    {
        /// <summary>The attribute that shows the value, which has to start with `data-`, like `"data-color-scheme"`.</summary>
        public Property<string> Attribute => Property<string>(name: "attribute");

        /// <summary>The values it may show. Anything else saved under the ID leaves the root as the server rendered it.</summary>
        public Property<string[]> Values => Property<string[]>(name: "values");
    }

    /// <summary>Data accepted by PreferencesItemStorageScriptOptions.</summary>
    public sealed record StorageScriptOptionsData
    {
        /// <summary>The attribute that shows the value, which has to start with `data-`, like `"data-color-scheme"`.</summary>
        [JsonPropertyName("attribute")]
        public required string Attribute { get; init; }

        /// <summary>The values it may show. Anything else saved under the ID leaves the root as the server rendered it.</summary>
        [JsonPropertyName("values")]
        public required string[] Values { get; init; }
    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class PreferencesItemStorageSubscribeResultObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>The (value: string | null) =&gt; void object.</summary>
    public sealed class PreferencesItemStorageSubscribeListenerFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke(Arg<string?> @value) => CallItself([@value]);
    }

    /// <summary>Arguments supplied to PreferencesItemStorageSubscribeListener.</summary>
    public sealed class PreferencesItemStorageSubscribeListenerInvocation : JsObject
    {
        /// <summary>value</summary>
        public ReadOnly<string?> Value => ReadOnly<string?>("0", optional: true);
    }

    /// <summary>Supplies a JavaScript listener for PreferencesItemStorageSubscribeListener.</summary>
    public sealed class PreferencesItemStorageSubscribeListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<PreferencesItemStorageSubscribeListenerFunctionObject> Function => ReadOnly<PreferencesItemStorageSubscribeListenerFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event<PreferencesItemStorageSubscribeListenerInvocation> Invoked => Event<PreferencesItemStorageSubscribeListenerInvocation>(name: "invoked");
    }

    /// <summary>The { id: string; kind: Kind; readsOnServer: boolean; script: (options: StorageScriptOptions) =&gt; string | undefined; available: () =&gt; boolean; get: () =&gt; string | null; set: (value: string) =&gt; boolean; remove: () =&gt; boolean; subscribe(listener: (value: string | null) =&gt; void): () =&gt; void; } object.</summary>
    public sealed class PreferencesItemStorageObject : JsObject
    {
        /// <summary>The ID the value is kept under: the localStorage or sessionStorage key, or the cookie's name.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>Where the value is kept: `"local"`, `"session"` or `"cookie"`.</summary>
        public Property<PreferencesItemStorageKindChoice> Kind => Property<PreferencesItemStorageKindChoice>(name: "kind");

        /// <summary>Whether the server reads the value too, so it renders right from the first render. True for cookies.</summary>
        public Property<bool> ReadsOnServer => Property<bool>(name: "readsOnServer");

        /// <summary>The inline script a component renders right after its root, which puts</summary>
        public MethodResult<string?> Script(Arg<StorageScriptOptionsData> @options) => Method<string?>([@options], name: "script");

        /// <summary>Whether storage appears available. A later write can still fail.</summary>
        public MethodResult<bool> Available() => Method<bool>(name: "available");

        /// <summary>The value kept under the ID, or null when nothing is, or the storage is unavailable.</summary>
        public MethodResult<string?> Get() => Method<string?>(name: "get");

        /// <summary>Saves a value under the ID. Returns false when writing is unavailable or</summary>
        public MethodResult<bool> Set(Arg<string> @value) => Method<bool>([@value], name: "set");

        /// <summary>Removes the value. Returns false when writing is unavailable or the</summary>
        public MethodResult<bool> Remove() => Method<bool>(name: "remove");

        /// <summary>Hears the value change, through another storage with the same ID on the</summary>
        public PreferencesItemStorageSubscribeResultObject Subscribe(TypedSource<PreferencesItemStorageSubscribeListenerFunctionObject> @listener) => ReturnedObject<PreferencesItemStorageSubscribeResultObject>([(Arg<PreferencesItemStorageSubscribeListenerFunctionObject>)@listener], name: "subscribe");
    }

    /// <summary>The { value: string; } object.</summary>
    public sealed class PreferencesItemInitialStateValueObject : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>Data accepted by PreferencesItemInitialState.</summary>
    public sealed record PreferencesItemInitialStateValueData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }
    }

    /// <summary>The { value: string; } object.</summary>
    public sealed class PreferencesItemGetAnswerValueObject : JsObject
    {
        /// <summary>Accesses value.</summary>
        public Property<string> Value => Property<string>(name: "value");
    }

    /// <summary>Data accepted by PreferencesItemGetAnswer.</summary>
    public sealed record PreferencesItemGetAnswerValueData
    {
        /// <summary>value</summary>
        [JsonPropertyName("value")]
        public required string Value { get; init; }
    }

    /// <summary>Arguments passed to get.</summary>
    public sealed class PreferencesItemGetArguments : JsObject
    {

    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class PreferencesItemSubscribeResultObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class PreferencesItemSubscribeListenerFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>Supplies a JavaScript listener for PreferencesItemSubscribeListener.</summary>
    public sealed class PreferencesItemSubscribeListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<PreferencesItemSubscribeListenerFunctionObject> Function => ReadOnly<PreferencesItemSubscribeListenerFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event Invoked => Event(name: "invoked");
    }

    /// <summary>The PreferenceLike object.</summary>
    public sealed class PreferenceLikeObject : JsObject
    {
        /// <summary>The attribute that shows the value.</summary>
        public Property<string> Attribute => Property<string>(name: "attribute");

        /// <summary>Whether the attribute goes on `&lt;html&gt;`.</summary>
        public Property<bool> Global => Property<bool>(name: "global");

        /// <summary>Every value it allows.</summary>
        public Property<string[]> Values => Property<string[]>(name: "values");

        /// <summary>The value when nothing allowed is saved.</summary>
        public Property<string> DefaultValue => Property<string>(name: "defaultValue");

        /// <summary>Where the value is kept.</summary>
        public PreferencesItemStorageObject Storage => LiveObject<PreferencesItemStorageObject>(name: "storage", optional: true, nullable: true);

        /// <summary>Where the value is kept.</summary>
        public Property<PreferencesItemStorageObject?> StorageReference => Property<PreferencesItemStorageObject?>(name: "storage", optional: true);

        /// <summary>What the server and the first client render show.</summary>
        public PreferencesItemInitialStateValueObject InitialState => LiveObject<PreferencesItemInitialStateValueObject>(name: "initialState");

        /// <summary>What the server and the first client render show.</summary>
        public Property<PreferencesItemInitialStateValueData> InitialStateData => Property<PreferencesItemInitialStateValueData>(name: "initialState");

        /// <summary>What the server and the first client render show.</summary>
        public Property<PreferencesItemInitialStateValueObject> InitialStateReference => Property<PreferencesItemInitialStateValueObject>(name: "initialState");

        /// <summary>The current state.</summary>
        public Callback<PreferencesItemGetArguments, PreferencesItemGetAnswerValueData> Get => Callback<PreferencesItemGetArguments, PreferencesItemGetAnswerValueData>(name: "get");

        /// <summary>Hears every change. Returns the function that stops it.</summary>
        public PreferencesItemSubscribeResultObject Subscribe(TypedSource<PreferencesItemSubscribeListenerFunctionObject> @listener) => ReturnedObject<PreferencesItemSubscribeResultObject>([(Arg<PreferencesItemSubscribeListenerFunctionObject>)@listener], name: "subscribe");
    }
}

/// <summary>Builds the server-rendered ui-preferences element.</summary>
public sealed partial class NativeWebPreferencesMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-preferences");

    internal NativeWebPreferencesMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebPreferencesMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebPreferencesMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebPreferencesMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }
}
