using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>&lt;ui-overlay-host&gt; renders what toast() and confirm() open, from anywhere. Mount it once. Set `toast` to `{ attributes, template }` for the toast regions it renders.</summary>
public sealed partial class NativeWebOverlayHost : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The registry whose toasts and confirms it renders. The shared one by default.</summary>
    public OverlaysObject Overlays => LiveObject<OverlaysObject>(name: "overlays", optional: true, nullable: true);

    /// <summary>The registry whose toasts and confirms it renders. The shared one by default.</summary>
    public Property<OverlaysObject?> OverlaysReference => Property<OverlaysObject?>(name: "overlays", optional: true);

    /// <summary>What it sets on the toast regions it renders.</summary>
    public OverlayHostToastOptionsObject Toast => LiveObject<OverlayHostToastOptionsObject>(name: "toast", optional: true, nullable: true);

    /// <summary>What it sets on the toast regions it renders.</summary>
    public Property<OverlayHostToastOptionsObject?> ToastReference => Property<OverlayHostToastOptionsObject?>(name: "toast", optional: true);

    /// <summary>The () =&gt; boolean object.</summary>
    public sealed class OverlaysMountRenderedObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public MethodResult<bool> Invoke() => CallItself<bool>([]);
    }

    /// <summary>The OverlayEntry object.</summary>
    public sealed class OverlayEntryObject : JsObject
    {
        /// <summary>Unique within its registry.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>What kind of overlay it is, which picks the component that renders it: `"toaster"` or `"confirm"`.</summary>
        public Property<string> Type => Property<string>(name: "type");

        /// <summary>What the renderer needs, like the toaster whose region it shows.</summary>
        public Property<TValue> Data<TValue>() => Property<TValue>(name: "data");
    }

    /// <summary>Data accepted by OverlaysEntriesResultEntry.</summary>
    public sealed record OverlayEntryData<TData>
    {
        /// <summary>Unique within its registry.</summary>
        [JsonPropertyName("id")]
        public required string Id { get; init; }

        /// <summary>What kind of overlay it is, which picks the component that renders it: `"toaster"` or `"confirm"`.</summary>
        [JsonPropertyName("type")]
        public required string Type { get; init; }

        /// <summary>What the renderer needs, like the toaster whose region it shows.</summary>
        [JsonPropertyName("data")]
        public required TData Data { get; init; }
    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class OverlaysSubscribeResultObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class OverlaysSubscribeListenerFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>Supplies a JavaScript listener for OverlaysSubscribeListener.</summary>
    public sealed class OverlaysSubscribeListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<OverlaysSubscribeListenerFunctionObject> Function => ReadOnly<OverlaysSubscribeListenerFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event Invoked => Event(name: "invoked");
    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class OverlaysAttachHostResultObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>The { mount(type: string, data: unknown, rendered?: (() =&gt; boolean) | undefined): string; unmount: (id: string) =&gt; void; entries: () =&gt; readonly OverlayEntry[]; subscribe(listener: () =&gt; void): () =&gt; void; attachHost(): () =&gt; void; hasHost: () =&gt; boolean; } object.</summary>
    public sealed class OverlaysObject : JsObject
    {
        /// <summary>Adds an overlay for the hosts to render. Returns its id; pass it to</summary>
        public MethodResult<string> Mount<TData>(Arg<string> @type, Arg<TData> @data) => Method<string>([@type, @data], name: "mount");

        /// <summary>Adds an overlay for the hosts to render. Returns its id; pass it to</summary>
        public MethodResult<string> Mount<TData>(Arg<string> @type, Arg<TData> @data, Func<OverlaysMountRenderedObject, TypedSource<bool>> @rendered) => Method<string>([@type, @data, Answer<OverlaysMountRenderedObject, bool>(@rendered)], name: "mount");

        /// <summary>Removes an overlay.</summary>
        public void Unmount(Arg<string> @id) => Method([@id], name: "unmount");

        /// <summary>The overlays to render, oldest first. The same array until something changes.</summary>
        public MethodResult<OverlayEntryData<TData>[]> Entries<TData>() => Method<OverlayEntryData<TData>[]>(name: "entries");

        /// <summary>Calls `listener` whenever an overlay is added or removed. Returns a function that stops it.</summary>
        public OverlaysSubscribeResultObject Subscribe(TypedSource<OverlaysSubscribeListenerFunctionObject> @listener) => ReturnedObject<OverlaysSubscribeResultObject>([(Arg<OverlaysSubscribeListenerFunctionObject>)@listener], name: "subscribe");

        /// <summary>Counts a host that renders this registry. Hosts call it while mounted. Returns a release.</summary>
        public OverlaysAttachHostResultObject AttachHost() => ReturnedObject<OverlaysAttachHostResultObject>(name: "attachHost");

        /// <summary>Whether a host is mounted to render the overlays.</summary>
        public MethodResult<bool> HasHost() => Method<bool>(name: "hasHost");
    }

    /// <summary>The FocusOptions object.</summary>
    public sealed class FocusOptionsObject : JsObject
    {

    }

    /// <summary>The HTMLTemplateElement object.</summary>
    public sealed class HTMLTemplateElementObject : JsObject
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

    /// <summary>The OverlayHostToastOptions object.</summary>
    public sealed class OverlayHostToastOptionsObject : JsObject
    {
        /// <summary>Attributes for the region, like `side`, `align`, `max` and `class`.</summary>
        public Property<System.Collections.Generic.Dictionary<string, string>?> Attributes => Property<System.Collections.Generic.Dictionary<string, string>?>(name: "attributes", optional: true);

        /// <summary>What each toast renders, like a `&lt;template&gt;` inside `&lt;ui-toast-region&gt;`.</summary>
        public HTMLTemplateElementObject Template => LiveObject<HTMLTemplateElementObject>(name: "template", optional: true, nullable: true);

        /// <summary>What each toast renders, like a `&lt;template&gt;` inside `&lt;ui-toast-region&gt;`.</summary>
        public Property<HTMLTemplateElementObject?> TemplateReference => Property<HTMLTemplateElementObject?>(name: "template", optional: true);
    }
}

/// <summary>Builds the server-rendered ui-overlay-host element.</summary>
public sealed partial class NativeWebOverlayHostMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-overlay-host");

    internal NativeWebOverlayHostMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebOverlayHostMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebOverlayHostMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebOverlayHostMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }
}
