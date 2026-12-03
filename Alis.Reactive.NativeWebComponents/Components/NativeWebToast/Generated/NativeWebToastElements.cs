using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Part of `&lt;ui-toast-region&gt;`.</summary>
public sealed partial class NativeWebToast : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-toast element.</summary>
public sealed partial class NativeWebToastMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toast");

    internal NativeWebToastMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToastMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToastMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToastMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-toast-region&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToastMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebToastMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Runs the toast's action. Without one, an `action` attribute fires a cancelable `action` event; pass a Promise to `event.detail.waitUntil()` to keep the toast open, and the button pending, until it settles.</summary>
public sealed partial class NativeWebToastAction : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Whether pressing it dismisses the toast.</summary>
    public Property<bool> Dismiss => Property<bool>(name: "dismiss");

    /// <summary>Runs when it's pressed, instead of the toast's own `action.onAction`. A returned Promise marks it pending. `event.detail.source` says how it was pressed, for changes made after an `await`.</summary>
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

/// <summary>Builds the server-rendered ui-toast-action element.</summary>
public sealed partial class NativeWebToastActionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toast-action");

    internal NativeWebToastActionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToastActionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToastActionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToastActionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Whether pressing it dismisses the toast.</summary>
    public NativeWebToastActionMarkup Dismiss(bool value)
    {
        Markup.Boolean("dismiss", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-toast-region&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToastActionMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Closes the toast. With an `action` attribute, fires `action` first, like the action part.</summary>
public sealed partial class NativeWebToastClose : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Runs before the toast closes. A returned Promise keeps it open and the button pending until it settles. `event.detail.source` says how it was pressed, for changes made after an `await`.</summary>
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

/// <summary>Builds the server-rendered ui-toast-close element.</summary>
public sealed partial class NativeWebToastCloseMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toast-close");

    internal NativeWebToastCloseMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToastCloseMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToastCloseMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToastCloseMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-toast-region&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToastCloseMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-toast-region&gt;`.</summary>
public sealed partial class NativeWebToastDescription : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-toast-description element.</summary>
public sealed partial class NativeWebToastDescriptionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toast-description");

    internal NativeWebToastDescriptionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToastDescriptionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToastDescriptionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToastDescriptionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-toast-region&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToastDescriptionMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebToastDescriptionMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>&lt;ui-toast-region&gt; shows a toaster's toasts. Place it once. Without children it renders each toast from its data. With a &lt;template&gt; holding a &lt;ui-toast&gt;, it clones that for each toast, and parts without content of their own show the toast's. An empty close button shows the toast's cancel, and hides without one: &lt;ui-toast-region side="bottom" align="end"&gt; &lt;template&gt; &lt;ui-toast class="toast"&gt; &lt;ui-toast-title&gt;&lt;/ui-toast-title&gt; &lt;ui-toast-description&gt;&lt;/ui-toast-description&gt; &lt;ui-toast-action&gt;&lt;button&gt;&lt;/button&gt;&lt;/ui-toast-action&gt; &lt;ui-toast-close&gt;&lt;button&gt;&lt;/button&gt;&lt;/ui-toast-close&gt; &lt;/ui-toast&gt; &lt;/template&gt; &lt;/ui-toast-region&gt;</summary>
public sealed partial class NativeWebToastRegion : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Where along that edge. `"start"` and `"end"` follow the writing direction, and swiping toward them dismisses too.</summary>
    public Property<AlignChoice?> Align => Property<AlignChoice?>(name: "align");

    /// <summary>The controller's methods, undefined until the element connects. `focus()`: Moves focus to the newest toast, or back where it was when focus is already in the region. Returns whether it moved. `pause()`: Pauses every timer in the region for a reason, until `resume(reason)`. Other reasons keep their own hold. `resume()`: Clears one pause reason. Timers run again once no reason is left.</summary>
    public PickObject Api => LiveObject<PickObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `focus()`: Moves focus to the newest toast, or back where it was when focus is already in the region. Returns whether it moved. `pause()`: Pauses every timer in the region for a reason, until `resume(reason)`. Other reasons keep their own hold. `resume()`: Clears one pause reason. Timers run again once no reason is left.</summary>
    public ReadOnly<PickObject> ApiReference => ReadOnly<PickObject>(name: "api");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>Whether the stack is always expanded. Otherwise it expands while the pointer or focus is in it.</summary>
    public Property<bool> Expanded => Property<bool>(name: "expanded");

    /// <summary>How many toasts show at once. Older ones wait, with their timers stopped, until there's room.</summary>
    public Property<double?> MaxVisible => Property<double?>(name: "maxVisible");

    /// <summary>What screen readers hear once a toast's action or close button has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public Property<string?> PendingAnnouncement => Property<string?>(name: "pendingAnnouncement");

    /// <summary>The key that moves focus into the region and back, like `"F6"` or `"alt+t"`. `null` turns it off.</summary>
    public Property<string?> Shortcut => Property<string?>(name: "shortcut");

    /// <summary>The edge of the viewport it sits on. Swiping toward it dismisses a toast.</summary>
    public Property<SideChoice?> Side => Property<SideChoice?>(name: "side");

    /// <summary>The queue it shows. A second toaster, from `createToaster()`, gives a second region its own toasts.</summary>
    public ToasterObject Toaster => LiveObject<ToasterObject>(name: "toaster", optional: true, nullable: true);

    /// <summary>The queue it shows. A second toaster, from `createToaster()`, gives a second region its own toasts.</summary>
    public Property<ToasterObject?> ToasterReference => Property<ToasterObject?>(name: "toaster", optional: true);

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

    /// <summary>The Pick&lt;ToastRegionApi, "focus" | "pause" | "resume"&gt; object.</summary>
    public sealed class PickObject : JsObject
    {
        /// <summary>Moves focus to the newest toast, or back where it was when focus is already in the region. Returns whether it moved.</summary>
        public MethodResult<bool> Focus() => Method<bool>(name: "focus");

        /// <summary>Pauses every timer in the region for a reason, until `resume(reason)`. Other reasons keep their own hold.</summary>
        public void Pause(Arg<string> @reason) => Method([@reason], name: "pause");

        /// <summary>Clears one pause reason. Timers run again once no reason is left.</summary>
        public void Resume(Arg<string> @reason) => Method([@reason], name: "resume");
    }

    /// <summary>The Node object.</summary>
    public sealed class NodeObject : JsObject
    {
        /// <summary>The **`textContent`** property of the Node interface represents the text content of the node and its descendants.</summary>
        public Property<string?> TextContent => Property<string?>(name: "textContent");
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

    /// <summary>The values UI SDK accepts for RenderToastToastActionOnActionDetailsSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<RenderToastToastActionOnActionDetailsSourceChoice>))]
    public enum RenderToastToastActionOnActionDetailsSourceChoice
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

    /// <summary>The ActionDetails object.</summary>
    public sealed class ActionDetailsObject : JsObject
    {
        /// <summary>How it was pressed, like `"mouse"`, `"keyboard"` or `"agent"`. When an</summary>
        public Property<RenderToastToastActionOnActionDetailsSourceChoice> Source => Property<RenderToastToastActionOnActionDetailsSourceChoice>(name: "source");
    }

    /// <summary>Data accepted by RenderToastToastActionOnActionDetails.</summary>
    public sealed record ActionDetailsData
    {
        /// <summary>How it was pressed, like `"mouse"`, `"keyboard"` or `"agent"`. When an</summary>
        [JsonPropertyName("source")]
        public required RenderToastToastActionOnActionDetailsSourceChoice Source { get; init; }
    }

    /// <summary>The ToastAction&lt;ToastContent&gt; object.</summary>
    public sealed class ToastActionObject : JsObject
    {
        /// <summary>The button's text.</summary>
        public Property<string> LabelText => Property<string>(name: "label");

        /// <summary>The button's text.</summary>
        public NodeObject LabelNodeObject => LiveObject<NodeObject>(name: "label");

        /// <summary>The button's text.</summary>
        public Property<NodeObject> LabelNodeObjectReference => Property<NodeObject>(name: "label");

        /// <summary>Runs when it's pressed. A returned Promise marks the action pending, then</summary>
        public MethodResult<TResult> OnAction<TResult>(TypedSource<EventObject> @event, Arg<ActionDetailsData> @details) => Method<TResult>([(Arg<EventObject>)@event, @details], name: "onAction", optional: true);

        /// <summary>Makes the action a link.</summary>
        public Property<string?> Href => Property<string?>(name: "href", optional: true);

        /// <summary>Whether pressing it dismisses the toast.</summary>
        public Property<bool?> Dismiss => Property<bool?>(name: "dismiss", optional: true);
    }

    /// <summary>The (event: Event | undefined, details: ActionDetails) =&gt; void object.</summary>
    public sealed class RenderToastToastCancelOnCancelFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke(TypedSource<EventObject> @event, Arg<ActionDetailsData> @details) => CallItself([(Arg<EventObject>)@event, @details]);
    }

    /// <summary>Arguments supplied to RenderToastToastCancelOnCancel.</summary>
    public sealed class RenderToastToastCancelOnCancelInvocation : JsObject
    {
        /// <summary>event</summary>
        public EventObject EventValue => LiveObject<EventObject>("0", optional: true);

        /// <summary>details</summary>
        public ActionDetailsObject Details => LiveObject<ActionDetailsObject>("1");
    }

    /// <summary>Supplies a JavaScript listener for RenderToastToastCancelOnCancel.</summary>
    public sealed class RenderToastToastCancelOnCancelListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<RenderToastToastCancelOnCancelFunctionObject> Function => ReadOnly<RenderToastToastCancelOnCancelFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event<RenderToastToastCancelOnCancelInvocation> Invoked => Event<RenderToastToastCancelOnCancelInvocation>(name: "invoked");
    }

    /// <summary>The ToastCancel&lt;ToastContent&gt; object.</summary>
    public sealed class ToastCancelObject : JsObject
    {
        /// <summary>The button's text.</summary>
        public Property<string> LabelText => Property<string>(name: "label");

        /// <summary>The button's text.</summary>
        public NodeObject LabelNodeObject => LiveObject<NodeObject>(name: "label");

        /// <summary>The button's text.</summary>
        public Property<NodeObject> LabelNodeObjectReference => Property<NodeObject>(name: "label");

        /// <summary>Runs when it's pressed, before the toast closes. `details.source` says how it was pressed.</summary>
        public Property<RenderToastToastCancelOnCancelFunctionObject?> OnCancel => Property<RenderToastToastCancelOnCancelFunctionObject?>(name: "onCancel", optional: true);
    }

    /// <summary>The values UI SDK accepts for RenderToastToastOnDismissDetailsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<RenderToastToastOnDismissDetailsReasonChoice>))]
    public enum RenderToastToastOnDismissDetailsReasonChoice
    {
        /// <summary>action</summary>
        [JsonStringEnumMemberName("action")]
        Action,

        /// <summary>close-press</summary>
        [JsonStringEnumMemberName("close-press")]
        ClosePress,

        /// <summary>escape-key</summary>
        [JsonStringEnumMemberName("escape-key")]
        EscapeKey,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>swipe</summary>
        [JsonStringEnumMemberName("swipe")]
        Swipe,

        /// <summary>timeout</summary>
        [JsonStringEnumMemberName("timeout")]
        Timeout,
    }

    /// <summary>The PointerEvent | MouseEvent | KeyboardEvent | SubmitEvent | TouchEvent object.</summary>
    public sealed class RenderToastToastOnDismissDetailsEventObject : JsObject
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

    /// <summary>The () =&gt; void object.</summary>
    public sealed class RenderToastToastOnDismissDetailsCancelFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>Supplies a JavaScript listener for RenderToastToastOnDismissDetailsCancel.</summary>
    public sealed class RenderToastToastOnDismissDetailsCancelListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<RenderToastToastOnDismissDetailsCancelFunctionObject> Function => ReadOnly<RenderToastToastOnDismissDetailsCancelFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event Invoked => Event(name: "invoked");
    }

    /// <summary>The ToastDismissDetails object.</summary>
    public sealed class ToastDismissDetailsObject : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<RenderToastToastOnDismissDetailsReasonChoice> Reason => Property<RenderToastToastOnDismissDetailsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public RenderToastToastOnDismissDetailsEventObject EventValue => LiveObject<RenderToastToastOnDismissDetailsEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<RenderToastToastOnDismissDetailsEventObject?> EventValueReference => Property<RenderToastToastOnDismissDetailsEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<RenderToastToastActionOnActionDetailsSourceChoice> Source => Property<RenderToastToastActionOnActionDetailsSourceChoice>(name: "source");

        /// <summary>Stops the change. A controlled component ignores it, since the next value comes from you.</summary>
        public Property<RenderToastToastOnDismissDetailsCancelFunctionObject> Cancel => Property<RenderToastToastOnDismissDetailsCancelFunctionObject>(name: "cancel");

        /// <summary>Whether `cancel()` was called.</summary>
        public ReadOnly<bool> Canceled => ReadOnly<bool>(name: "canceled");
    }

    /// <summary>The values UI SDK accepts for RenderToastToastOnDismissFunctionInvokeDetailsValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<RenderToastToastOnDismissFunctionInvokeDetailsValueReasonChoice>))]
    public enum RenderToastToastOnDismissFunctionInvokeDetailsValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The (details: ToastDismissDetails) =&gt; void object.</summary>
    public sealed class RenderToastToastOnDismissFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke(TypedSource<ToastDismissDetailsObject> @details) => CallItself([(Arg<ToastDismissDetailsObject>)@details]);
    }

    /// <summary>Arguments supplied to RenderToastToastOnDismiss.</summary>
    public sealed class RenderToastToastOnDismissInvocation : JsObject
    {
        /// <summary>details</summary>
        public ToastDismissDetailsObject Details => LiveObject<ToastDismissDetailsObject>("0");
    }

    /// <summary>Supplies a JavaScript listener for RenderToastToastOnDismiss.</summary>
    public sealed class RenderToastToastOnDismissListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<RenderToastToastOnDismissFunctionObject> Function => ReadOnly<RenderToastToastOnDismissFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event<RenderToastToastOnDismissInvocation> Invoked => Event<RenderToastToastOnDismissInvocation>(name: "invoked");
    }

    /// <summary>The values UI SDK accepts for RenderToastToastType.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<RenderToastToastTypeChoice>))]
    public enum RenderToastToastTypeChoice
    {
        /// <summary>default</summary>
        [JsonStringEnumMemberName("default")]
        Default,

        /// <summary>error</summary>
        [JsonStringEnumMemberName("error")]
        Error,

        /// <summary>info</summary>
        [JsonStringEnumMemberName("info")]
        Info,

        /// <summary>loading</summary>
        [JsonStringEnumMemberName("loading")]
        Loading,

        /// <summary>success</summary>
        [JsonStringEnumMemberName("success")]
        Success,

        /// <summary>warning</summary>
        [JsonStringEnumMemberName("warning")]
        Warning,
    }

    /// <summary>The values UI SDK accepts for RenderToastToastPriority.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<RenderToastToastPriorityChoice>))]
    public enum RenderToastToastPriorityChoice
    {
        /// <summary>assertive</summary>
        [JsonStringEnumMemberName("assertive")]
        Assertive,

        /// <summary>polite</summary>
        [JsonStringEnumMemberName("polite")]
        Polite,
    }

    /// <summary>The Toast&lt;ToastContent&gt; object.</summary>
    public sealed class ToastObject : JsObject
    {
        /// <summary>A button that does something, like Undo.</summary>
        public ToastActionObject Action => LiveObject<ToastActionObject>(name: "action", optional: true, nullable: true);

        /// <summary>A button that does something, like Undo.</summary>
        public Property<ToastActionObject?> ActionReference => Property<ToastActionObject?>(name: "action", optional: true);

        /// <summary>More detail, under the title.</summary>
        public Property<string?> DescriptionText => Property<string?>(name: "description", optional: true);

        /// <summary>More detail, under the title.</summary>
        public NodeObject DescriptionNodeObject => LiveObject<NodeObject>(name: "description", optional: true, nullable: true);

        /// <summary>More detail, under the title.</summary>
        public Property<NodeObject?> DescriptionNodeObjectReference => Property<NodeObject?>(name: "description", optional: true);

        /// <summary>The main message.</summary>
        public Property<string?> TitleText => Property<string?>(name: "title", optional: true);

        /// <summary>The main message.</summary>
        public NodeObject TitleNodeObject => LiveObject<NodeObject>(name: "title", optional: true, nullable: true);

        /// <summary>The main message.</summary>
        public Property<NodeObject?> TitleNodeObjectReference => Property<NodeObject?>(name: "title", optional: true);

        /// <summary>A button that dismisses it, like Cancel.</summary>
        public ToastCancelObject Cancel => LiveObject<ToastCancelObject>(name: "cancel", optional: true, nullable: true);

        /// <summary>A button that dismisses it, like Cancel.</summary>
        public Property<ToastCancelObject?> CancelReference => Property<ToastCancelObject?>(name: "cancel", optional: true);

        /// <summary>Whether the user can dismiss it: swiping, Escape and Close parts. Timers and `dismiss()` still close it.</summary>
        public Property<bool?> Dismissible => Property<bool?>(name: "dismissible", optional: true);

        /// <summary>Anything else, for your own rendering, like an avatar.</summary>
        public Property<TValue> Data<TValue>() => Property<TValue>(name: "data", optional: true);

        /// <summary>Runs when it closes, with why. Calling `details.cancel()` keeps it.</summary>
        public Property<RenderToastToastOnDismissFunctionObject?> OnDismiss => Property<RenderToastToastOnDismissFunctionObject?>(name: "onDismiss", optional: true);

        /// <summary>Unique within its toaster.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>What it's about.</summary>
        public Property<RenderToastToastTypeChoice> Type => Property<RenderToastToastTypeChoice>(name: "type");

        /// <summary>How long it shows, in ms.</summary>
        public Property<double> Duration => Property<double>(name: "duration");

        /// <summary>How screen readers announce it.</summary>
        public Property<RenderToastToastPriorityChoice> Priority => Property<RenderToastToastPriorityChoice>(name: "priority");

        /// <summary>Increases with every update, so a region announces it again and restarts its timer.</summary>
        public Property<double> Version => Property<double>(name: "version");

        /// <summary>When it was added, relative to the others. Newer toasts have a higher order.</summary>
        public Property<double> Order => Property<double>(name: "order");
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

    /// <summary>Arguments passed to renderToast.</summary>
    public sealed class RenderToastArguments : JsObject
    {
        /// <summary>toast</summary>
        public ReadOnly<ToastObject> Toast => Argument<ToastObject>(0);

        /// <summary>el</summary>
        public ReadOnly<HTMLElementObject> El => Argument<HTMLElementObject>(1);
    }

    /// <summary>The values UI SDK accepts for Side.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<SideChoice>))]
    public enum SideChoice
    {
        /// <summary>bottom</summary>
        [JsonStringEnumMemberName("bottom")]
        Bottom,

        /// <summary>top</summary>
        [JsonStringEnumMemberName("top")]
        Top,
    }

    /// <summary>The ToastOptions&lt;ToastContent&gt; object.</summary>
    public sealed class ToastOptionsObject : JsObject
    {
        /// <summary>Reuses a toast: a toast with this id that's still showing is updated instead of added again.</summary>
        public Property<string?> Id => Property<string?>(name: "id", optional: true);

        /// <summary>The main message.</summary>
        public Property<string?> TitleText => Property<string?>(name: "title", optional: true);

        /// <summary>The main message.</summary>
        public NodeObject TitleNodeObject => LiveObject<NodeObject>(name: "title", optional: true, nullable: true);

        /// <summary>The main message.</summary>
        public Property<NodeObject?> TitleNodeObjectReference => Property<NodeObject?>(name: "title", optional: true);

        /// <summary>More detail, under the title.</summary>
        public Property<string?> DescriptionText => Property<string?>(name: "description", optional: true);

        /// <summary>More detail, under the title.</summary>
        public NodeObject DescriptionNodeObject => LiveObject<NodeObject>(name: "description", optional: true, nullable: true);

        /// <summary>More detail, under the title.</summary>
        public Property<NodeObject?> DescriptionNodeObjectReference => Property<NodeObject?>(name: "description", optional: true);

        /// <summary>What it's about, for styling through `data-type`, and for how it's announced.</summary>
        public Property<RenderToastToastTypeChoice?> Type => Property<RenderToastToastTypeChoice?>(name: "type", optional: true);

        /// <summary>How long it shows, in ms, while nothing pauses it. `Infinity` keeps it until dismissed.</summary>
        public Property<double?> Duration => Property<double?>(name: "duration", optional: true);

        /// <summary>How screen readers announce it: `"polite"` waits for a pause, `"assertive"` interrupts.</summary>
        public Property<RenderToastToastPriorityChoice?> Priority => Property<RenderToastToastPriorityChoice?>(name: "priority", optional: true);

        /// <summary>A button that does something, like Undo.</summary>
        public ToastActionObject Action => LiveObject<ToastActionObject>(name: "action", optional: true, nullable: true);

        /// <summary>A button that does something, like Undo.</summary>
        public Property<ToastActionObject?> ActionReference => Property<ToastActionObject?>(name: "action", optional: true);

        /// <summary>A button that dismisses it, like Cancel.</summary>
        public ToastCancelObject Cancel => LiveObject<ToastCancelObject>(name: "cancel", optional: true, nullable: true);

        /// <summary>A button that dismisses it, like Cancel.</summary>
        public Property<ToastCancelObject?> CancelReference => Property<ToastCancelObject?>(name: "cancel", optional: true);

        /// <summary>Whether the user can dismiss it: swiping, Escape and Close parts. Timers and `dismiss()` still close it.</summary>
        public Property<bool?> Dismissible => Property<bool?>(name: "dismissible", optional: true);

        /// <summary>Anything else, for your own rendering, like an avatar.</summary>
        public Property<TValue> Data<TValue>() => Property<TValue>(name: "data", optional: true);

        /// <summary>Runs when it closes, with why. Calling `details.cancel()` keeps it.</summary>
        public Property<RenderToastToastOnDismissFunctionObject?> OnDismiss => Property<RenderToastToastOnDismissFunctionObject?>(name: "onDismiss", optional: true);
    }

    /// <summary>The { loading: ToastContent | ToastOptions&lt;ToastContent&gt;; success?: PromiseMessage&lt;ToastContent, Value&gt; | undefined; error?: PromiseMessage&lt;...&gt; | undefined; } object.</summary>
    public sealed class ToasterPromiseMessagesLoadingSuccessErrorObject : JsObject
    {
        /// <summary>While it's pending.</summary>
        public Property<string> LoadingText => Property<string>(name: "loading");

        /// <summary>While it's pending.</summary>
        public NodeObject LoadingNodeObject => LiveObject<NodeObject>(name: "loading");

        /// <summary>While it's pending.</summary>
        public Property<NodeObject> LoadingNodeObjectReference => Property<NodeObject>(name: "loading");

        /// <summary>While it's pending.</summary>
        public ToastOptionsObject LoadingToastOptionsObject => LiveObject<ToastOptionsObject>(name: "loading");

        /// <summary>While it's pending.</summary>
        public Property<ToastOptionsObject> LoadingToastOptionsObjectReference => Property<ToastOptionsObject>(name: "loading");

        /// <summary>Once it resolves. Without it, the toast closes.</summary>
        public Property<string?> SuccessText => Property<string?>(name: "success", optional: true);

        /// <summary>Once it resolves. Without it, the toast closes.</summary>
        public NodeObject SuccessNodeObject => LiveObject<NodeObject>(name: "success", optional: true, nullable: true);

        /// <summary>Once it resolves. Without it, the toast closes.</summary>
        public Property<NodeObject?> SuccessNodeObjectReference => Property<NodeObject?>(name: "success", optional: true);

        /// <summary>Once it resolves. Without it, the toast closes.</summary>
        public ToastOptionsObject SuccessToastOptionsObject => LiveObject<ToastOptionsObject>(name: "success", optional: true, nullable: true);

        /// <summary>Once it resolves. Without it, the toast closes.</summary>
        public Property<ToastOptionsObject?> SuccessToastOptionsObjectReference => Property<ToastOptionsObject?>(name: "success", optional: true);

        /// <summary>Once it rejects. Without it, the toast closes.</summary>
        public Property<string?> ErrorText => Property<string?>(name: "error", optional: true);

        /// <summary>Once it rejects. Without it, the toast closes.</summary>
        public NodeObject ErrorNodeObject => LiveObject<NodeObject>(name: "error", optional: true, nullable: true);

        /// <summary>Once it rejects. Without it, the toast closes.</summary>
        public Property<NodeObject?> ErrorNodeObjectReference => Property<NodeObject?>(name: "error", optional: true);

        /// <summary>Once it rejects. Without it, the toast closes.</summary>
        public ToastOptionsObject ErrorToastOptionsObject => LiveObject<ToastOptionsObject>(name: "error", optional: true, nullable: true);

        /// <summary>Once it rejects. Without it, the toast closes.</summary>
        public Property<ToastOptionsObject?> ErrorToastOptionsObjectReference => Property<ToastOptionsObject?>(name: "error", optional: true);
    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class ToasterSubscribeResultObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>The () =&gt; void object.</summary>
    public sealed class ToasterSubscribeListenerFunctionObject : JsObject
    {
        /// <summary>Calls the function.</summary>
        public void Invoke() => CallItself([]);
    }

    /// <summary>Supplies a JavaScript listener for ToasterSubscribeListener.</summary>
    public sealed class ToasterSubscribeListener : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>The callback to pass to UI SDK.</summary>
        public ReadOnly<ToasterSubscribeListenerFunctionObject> Function => ReadOnly<ToasterSubscribeListenerFunctionObject>(name: "listener");

        /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>
        public Event Invoked => Event(name: "invoked");
    }

    /// <summary>The Toaster&lt;ToastContent&gt; object.</summary>
    public sealed class ToasterObject : JsObject
    {
        /// <summary>Shows a success toast. Returns its id.</summary>
        public MethodResult<string> Success(Arg<string> @message) => Method<string>([@message], name: "success");

        /// <summary>Shows a success toast. Returns its id.</summary>
        public MethodResult<string> Success(TypedSource<NodeObject> @message) => Method<string>([(Arg<NodeObject>)@message], name: "success");

        /// <summary>Shows a success toast. Returns its id.</summary>
        public MethodResult<string> Success(TypedSource<ToastOptionsObject> @message) => Method<string>([(Arg<ToastOptionsObject>)@message], name: "success");

        /// <summary>Shows a success toast. Returns its id.</summary>
        public MethodResult<string> Success(Arg<string> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([@message, (Arg<ToastOptionsObject>)@options], name: "success");

        /// <summary>Shows a success toast. Returns its id.</summary>
        public MethodResult<string> Success(TypedSource<NodeObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<NodeObject>)@message, (Arg<ToastOptionsObject>)@options], name: "success");

        /// <summary>Shows a success toast. Returns its id.</summary>
        public MethodResult<string> Success(TypedSource<ToastOptionsObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<ToastOptionsObject>)@message, (Arg<ToastOptionsObject>)@options], name: "success");

        /// <summary>Shows an error toast, announced assertively. Returns its id.</summary>
        public MethodResult<string> Error(Arg<string> @message) => Method<string>([@message], name: "error");

        /// <summary>Shows an error toast, announced assertively. Returns its id.</summary>
        public MethodResult<string> Error(TypedSource<NodeObject> @message) => Method<string>([(Arg<NodeObject>)@message], name: "error");

        /// <summary>Shows an error toast, announced assertively. Returns its id.</summary>
        public MethodResult<string> Error(TypedSource<ToastOptionsObject> @message) => Method<string>([(Arg<ToastOptionsObject>)@message], name: "error");

        /// <summary>Shows an error toast, announced assertively. Returns its id.</summary>
        public MethodResult<string> Error(Arg<string> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([@message, (Arg<ToastOptionsObject>)@options], name: "error");

        /// <summary>Shows an error toast, announced assertively. Returns its id.</summary>
        public MethodResult<string> Error(TypedSource<NodeObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<NodeObject>)@message, (Arg<ToastOptionsObject>)@options], name: "error");

        /// <summary>Shows an error toast, announced assertively. Returns its id.</summary>
        public MethodResult<string> Error(TypedSource<ToastOptionsObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<ToastOptionsObject>)@message, (Arg<ToastOptionsObject>)@options], name: "error");

        /// <summary>Shows an informational toast. Returns its id.</summary>
        public MethodResult<string> Info(Arg<string> @message) => Method<string>([@message], name: "info");

        /// <summary>Shows an informational toast. Returns its id.</summary>
        public MethodResult<string> Info(TypedSource<NodeObject> @message) => Method<string>([(Arg<NodeObject>)@message], name: "info");

        /// <summary>Shows an informational toast. Returns its id.</summary>
        public MethodResult<string> Info(TypedSource<ToastOptionsObject> @message) => Method<string>([(Arg<ToastOptionsObject>)@message], name: "info");

        /// <summary>Shows an informational toast. Returns its id.</summary>
        public MethodResult<string> Info(Arg<string> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([@message, (Arg<ToastOptionsObject>)@options], name: "info");

        /// <summary>Shows an informational toast. Returns its id.</summary>
        public MethodResult<string> Info(TypedSource<NodeObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<NodeObject>)@message, (Arg<ToastOptionsObject>)@options], name: "info");

        /// <summary>Shows an informational toast. Returns its id.</summary>
        public MethodResult<string> Info(TypedSource<ToastOptionsObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<ToastOptionsObject>)@message, (Arg<ToastOptionsObject>)@options], name: "info");

        /// <summary>Shows a warning toast. Returns its id.</summary>
        public MethodResult<string> Warning(Arg<string> @message) => Method<string>([@message], name: "warning");

        /// <summary>Shows a warning toast. Returns its id.</summary>
        public MethodResult<string> Warning(TypedSource<NodeObject> @message) => Method<string>([(Arg<NodeObject>)@message], name: "warning");

        /// <summary>Shows a warning toast. Returns its id.</summary>
        public MethodResult<string> Warning(TypedSource<ToastOptionsObject> @message) => Method<string>([(Arg<ToastOptionsObject>)@message], name: "warning");

        /// <summary>Shows a warning toast. Returns its id.</summary>
        public MethodResult<string> Warning(Arg<string> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([@message, (Arg<ToastOptionsObject>)@options], name: "warning");

        /// <summary>Shows a warning toast. Returns its id.</summary>
        public MethodResult<string> Warning(TypedSource<NodeObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<NodeObject>)@message, (Arg<ToastOptionsObject>)@options], name: "warning");

        /// <summary>Shows a warning toast. Returns its id.</summary>
        public MethodResult<string> Warning(TypedSource<ToastOptionsObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<ToastOptionsObject>)@message, (Arg<ToastOptionsObject>)@options], name: "warning");

        /// <summary>Shows a loading toast, which stays until you update or dismiss it. Returns its id.</summary>
        public MethodResult<string> Loading(Arg<string> @message) => Method<string>([@message], name: "loading");

        /// <summary>Shows a loading toast, which stays until you update or dismiss it. Returns its id.</summary>
        public MethodResult<string> Loading(TypedSource<NodeObject> @message) => Method<string>([(Arg<NodeObject>)@message], name: "loading");

        /// <summary>Shows a loading toast, which stays until you update or dismiss it. Returns its id.</summary>
        public MethodResult<string> Loading(TypedSource<ToastOptionsObject> @message) => Method<string>([(Arg<ToastOptionsObject>)@message], name: "loading");

        /// <summary>Shows a loading toast, which stays until you update or dismiss it. Returns its id.</summary>
        public MethodResult<string> Loading(Arg<string> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([@message, (Arg<ToastOptionsObject>)@options], name: "loading");

        /// <summary>Shows a loading toast, which stays until you update or dismiss it. Returns its id.</summary>
        public MethodResult<string> Loading(TypedSource<NodeObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<NodeObject>)@message, (Arg<ToastOptionsObject>)@options], name: "loading");

        /// <summary>Shows a loading toast, which stays until you update or dismiss it. Returns its id.</summary>
        public MethodResult<string> Loading(TypedSource<ToastOptionsObject> @message, TypedSource<ToastOptionsObject> @options) => Method<string>([(Arg<ToastOptionsObject>)@message, (Arg<ToastOptionsObject>)@options], name: "loading");

        /// <summary>Accesses update.</summary>
        public MethodResult<bool> Update(Arg<string> @id, Arg<string> @options) => Method<bool>([@id, @options], name: "update");

        /// <summary>Accesses update.</summary>
        public MethodResult<bool> Update(Arg<string> @id, TypedSource<NodeObject> @options) => Method<bool>([@id, (Arg<NodeObject>)@options], name: "update");

        /// <summary>Accesses update.</summary>
        public MethodResult<bool> Update(Arg<string> @id, TypedSource<ToastOptionsObject> @options) => Method<bool>([@id, (Arg<ToastOptionsObject>)@options], name: "update");

        /// <summary>Closes one toast by id, or every toast without one.</summary>
        public void Dismiss() => Method(name: "dismiss");

        /// <summary>Closes one toast by id, or every toast without one.</summary>
        public void Dismiss(Arg<string> @id) => Method([@id], name: "dismiss");

        /// <summary>The toasts in the queue, newest first. The same array until something changes.</summary>
        public LiveObjects<ToastObject> Toasts() => ReturnedObjects<ToastObject>(name: "toasts");

        /// <summary>Calls `listener` whenever a toast is added, updated or closed. Returns a function that stops it.</summary>
        public ToasterSubscribeResultObject Subscribe(TypedSource<ToasterSubscribeListenerFunctionObject> @listener) => ReturnedObject<ToasterSubscribeResultObject>([(Arg<ToasterSubscribeListenerFunctionObject>)@listener], name: "subscribe");

        /// <summary>Calls the function.</summary>
        public MethodResult<string> Invoke(Arg<string> @message) => CallItself<string>([@message]);

        /// <summary>Calls the function.</summary>
        public MethodResult<string> Invoke(TypedSource<NodeObject> @message) => CallItself<string>([(Arg<NodeObject>)@message]);

        /// <summary>Calls the function.</summary>
        public MethodResult<string> Invoke(TypedSource<ToastOptionsObject> @message) => CallItself<string>([(Arg<ToastOptionsObject>)@message]);

        /// <summary>Calls the function.</summary>
        public MethodResult<string> Invoke(Arg<string> @message, TypedSource<ToastOptionsObject> @options) => CallItself<string>([@message, (Arg<ToastOptionsObject>)@options]);

        /// <summary>Calls the function.</summary>
        public MethodResult<string> Invoke(TypedSource<NodeObject> @message, TypedSource<ToastOptionsObject> @options) => CallItself<string>([(Arg<NodeObject>)@message, (Arg<ToastOptionsObject>)@options]);

        /// <summary>Calls the function.</summary>
        public MethodResult<string> Invoke(TypedSource<ToastOptionsObject> @message, TypedSource<ToastOptionsObject> @options) => CallItself<string>([(Arg<ToastOptionsObject>)@message, (Arg<ToastOptionsObject>)@options]);
    }

    /// <summary>Listens to callbacks invoked by the element.</summary>
    public sealed class CallbackHandlers : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>Runs when UI SDK calls renderToast.</summary>
        public Event<RenderToastArguments> RenderToast => Event<RenderToastArguments>("renderToast");
    }
}

/// <summary>Builds the server-rendered ui-toast-region element.</summary>
public sealed partial class NativeWebToastRegionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toast-region");

    internal NativeWebToastRegionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToastRegionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToastRegionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToastRegionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The edge of the viewport it sits on. Swiping toward it dismisses a toast.</summary>
    public NativeWebToastRegionMarkup Side(NativeWebToastRegionSideOption value)
    {
        Markup.Set("side", value switch
        {
            NativeWebToastRegionSideOption.Top => "top",
            NativeWebToastRegionSideOption.Bottom => "bottom",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Where along that edge. `"start"` and `"end"` follow the writing direction, and swiping toward them dismisses too.</summary>
    public NativeWebToastRegionMarkup Align(NativeWebToastRegionAlignOption value)
    {
        Markup.Set("align", value switch
        {
            NativeWebToastRegionAlignOption.Center => "center",
            NativeWebToastRegionAlignOption.Start => "start",
            NativeWebToastRegionAlignOption.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How many toasts show at once. Older ones wait, with their timers stopped, until there's room.</summary>
    public NativeWebToastRegionMarkup MaxVisible(double value)
    {
        Markup.Number("max-visible", value);
        return this;
    }

    /// <summary>Whether the stack is always expanded. Otherwise it expands while the pointer or focus is in it.</summary>
    public NativeWebToastRegionMarkup Expanded(bool value)
    {
        Markup.Boolean("expanded", value);
        return this;
    }

    /// <summary>The key that moves focus into the region and back, like `"F6"` or `"alt+t"`. `null` turns it off.</summary>
    public NativeWebToastRegionMarkup Shortcut(string value)
    {
        Markup.Set("shortcut", value);
        return this;
    }

    /// <summary>What screen readers hear once a toast's action or close button has been pending for a second, so a slow action doesn't pass in silence. Set it in the page's language. An empty string says nothing.</summary>
    public NativeWebToastRegionMarkup PendingAnnouncement(string value)
    {
        Markup.Set("pending-announcement", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebToastRegionMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }
}

/// <summary>Values for side.</summary>
public enum NativeWebToastRegionSideOption
{
    /// <summary>top</summary>
    Top,
    /// <summary>bottom</summary>
    Bottom
}

/// <summary>Values for align.</summary>
public enum NativeWebToastRegionAlignOption
{
    /// <summary>center</summary>
    Center,
    /// <summary>start</summary>
    Start,
    /// <summary>end</summary>
    End
}

/// <summary>Part of `&lt;ui-toast-region&gt;`.</summary>
public sealed partial class NativeWebToastTitle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-toast-title element.</summary>
public sealed partial class NativeWebToastTitleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-toast-title");

    internal NativeWebToastTitleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebToastTitleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebToastTitleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebToastTitleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-toast-region&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebToastTitleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebToastTitleMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}
