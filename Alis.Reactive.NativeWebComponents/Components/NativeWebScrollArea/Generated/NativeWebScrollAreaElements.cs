using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Add styled scrollbars, edge indicators, and follow-to-end behavior to native scrolling.</summary>
public sealed partial class NativeWebScrollArea : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `scrollToEnd()`: Scrolls to the end: the bottom, or the inline end when only the horizontal axis overflows. With `stickToEnd`, it sticks to the end again. `scrollToStart()`: Scrolls to the start: the top, or the inline start when only the horizontal axis overflows. `isAtEnd()`: Whether the view is at the end now, even in a scroll event, before the attributes catch up. `isAtStart()`: Whether the view is at the start now, even in a scroll event, before the attributes catch up. `isSticking()`: Whether the view follows the end as the content grows, with `stickToEnd`.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `scrollToEnd()`: Scrolls to the end: the bottom, or the inline end when only the horizontal axis overflows. With `stickToEnd`, it sticks to the end again. `scrollToStart()`: Scrolls to the start: the top, or the inline start when only the horizontal axis overflows. `isAtEnd()`: Whether the view is at the end now, even in a scroll event, before the attributes catch up. `isAtStart()`: Whether the view is at the start now, even in a scroll event, before the attributes catch up. `isSticking()`: Whether the view follows the end as the content grows, with `stickToEnd`.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Drives it from anywhere. Create one with `createScrollAreaController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Drives it from anywhere. Create one with `createScrollAreaController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>How long scrollbars stay after they stop being needed, in ms, with "scroll" and "hover".</summary>
    public Property<double?> ScrollHideDelay => Property<double?>(name: "scrollHideDelay");

    /// <summary>Keeps the end in view while the content grows, like a chat or streamed output: it starts at the bottom and stays there. Scrolling toward the top lets go, and scrolling back to the bottom sticks again.</summary>
    public Property<bool> StickToEnd => Property<bool>(name: "stickToEnd");

    /// <summary>When the scrollbars show: "auto" whenever the content overflows, "always" even when it doesn't, "scroll" while scrolling, and "hover" while scrolling or while the pointer is over the scroll area. Each scrollbar has `data-visible` while it should show; style that.</summary>
    public Property<TypeChoice?> Type => Property<TypeChoice?>(name: "type");

    /// <summary>The values UI SDK accepts for ApiScrollToEndOptionsBehavior.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiScrollToEndOptionsBehaviorChoice>))]
    public enum ApiScrollToEndOptionsBehaviorChoice
    {
        /// <summary>instant</summary>
        [JsonStringEnumMemberName("instant")]
        Instant,

        /// <summary>smooth</summary>
        [JsonStringEnumMemberName("smooth")]
        Smooth,
    }

    /// <summary>The ScrollAreaScrollOptions object.</summary>
    public sealed class ScrollAreaScrollOptionsObject : JsObject
    {
        /// <summary>"smooth" eases there, following content that keeps growing. It's instant</summary>
        public Property<ApiScrollToEndOptionsBehaviorChoice?> Behavior => Property<ApiScrollToEndOptionsBehaviorChoice?>(name: "behavior", optional: true);
    }

    /// <summary>Data accepted by ApiScrollToEndOptions.</summary>
    public sealed record ScrollAreaScrollOptionsData
    {
        /// <summary>"smooth" eases there, following content that keeps growing. It's instant</summary>
        [JsonPropertyName("behavior")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ApiScrollToEndOptionsBehaviorChoice? Behavior { get; init; }
    }

    /// <summary>The { scrollToEnd: (options?: ScrollAreaScrollOptions | undefined) =&gt; void; scrollToStart: (options?: ScrollAreaScrollOptions | undefined) =&gt; void; isAtEnd: () =&gt; boolean; isAtStart: () =&gt; boolean; isSticking: () =&gt; boolean; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>Scrolls to the end: the bottom, or the inline end when only the horizontal axis overflows. With `stickToEnd`, it sticks to the end again.</summary>
        public void ScrollToEnd() => Method(name: "scrollToEnd");

        /// <summary>Scrolls to the end: the bottom, or the inline end when only the horizontal axis overflows. With `stickToEnd`, it sticks to the end again.</summary>
        public void ScrollToEnd(Arg<ScrollAreaScrollOptionsData> @options) => Method([@options], name: "scrollToEnd");

        /// <summary>Scrolls to the start: the top, or the inline start when only the horizontal axis overflows.</summary>
        public void ScrollToStart() => Method(name: "scrollToStart");

        /// <summary>Scrolls to the start: the top, or the inline start when only the horizontal axis overflows.</summary>
        public void ScrollToStart(Arg<ScrollAreaScrollOptionsData> @options) => Method([@options], name: "scrollToStart");

        /// <summary>Whether the view is at the end now, even in a scroll event, before the attributes catch up.</summary>
        public MethodResult<bool> IsAtEnd() => Method<bool>(name: "isAtEnd");

        /// <summary>Whether the view is at the start now, even in a scroll event, before the attributes catch up.</summary>
        public MethodResult<bool> IsAtStart() => Method<bool>(name: "isAtStart");

        /// <summary>Whether the view follows the end as the content grows, with `stickToEnd`.</summary>
        public MethodResult<bool> IsSticking() => Method<bool>(name: "isSticking");
    }

    /// <summary>The values UI SDK accepts for Type.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TypeChoice>))]
    public enum TypeChoice
    {
        /// <summary>always</summary>
        [JsonStringEnumMemberName("always")]
        Always,

        /// <summary>auto</summary>
        [JsonStringEnumMemberName("auto")]
        Auto,

        /// <summary>hover</summary>
        [JsonStringEnumMemberName("hover")]
        Hover,

        /// <summary>scroll</summary>
        [JsonStringEnumMemberName("scroll")]
        Scroll,
    }
}

/// <summary>Builds the server-rendered ui-scroll-area element.</summary>
public sealed partial class NativeWebScrollAreaMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-scroll-area");

    internal NativeWebScrollAreaMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebScrollAreaMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebScrollAreaMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebScrollAreaMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>When the scrollbars show: "auto" whenever the content overflows, "always" even when it doesn't, "scroll" while scrolling, and "hover" while scrolling or while the pointer is over the scroll area. Each scrollbar has `data-visible` while it should show; style that.</summary>
    public NativeWebScrollAreaMarkup Type(NativeWebScrollAreaTypeOption value)
    {
        Markup.Set("type", value switch
        {
            NativeWebScrollAreaTypeOption.Scroll => "scroll",
            NativeWebScrollAreaTypeOption.Always => "always",
            NativeWebScrollAreaTypeOption.Auto => "auto",
            NativeWebScrollAreaTypeOption.Hover => "hover",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>How long scrollbars stay after they stop being needed, in ms, with "scroll" and "hover".</summary>
    public NativeWebScrollAreaMarkup ScrollHideDelay(double value)
    {
        Markup.Number("scroll-hide-delay", value);
        return this;
    }

    /// <summary>Keeps the end in view while the content grows, like a chat or streamed output: it starts at the bottom and stays there. Scrolling toward the top lets go, and scrolling back to the bottom sticks again.</summary>
    public NativeWebScrollAreaMarkup StickToEnd(bool value)
    {
        Markup.Boolean("stick-to-end", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebScrollAreaMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-scroll-area-scrollbar in the documented composition.</summary>
    public NativeWebScrollAreaMarkup Scrollbar(Action<NativeWebScrollAreaScrollbarMarkup> configure)
    {
        var part = new NativeWebScrollAreaScrollbarMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-scroll-area-viewport in the documented composition.</summary>
    public NativeWebScrollAreaMarkup Viewport(Action<NativeWebScrollAreaViewportMarkup> configure)
    {
        var part = new NativeWebScrollAreaViewportMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for type.</summary>
public enum NativeWebScrollAreaTypeOption
{
    /// <summary>scroll</summary>
    Scroll,
    /// <summary>always</summary>
    Always,
    /// <summary>auto</summary>
    Auto,
    /// <summary>hover</summary>
    Hover
}

/// <summary>Part of `&lt;ui-scroll-area&gt;`.</summary>
public sealed partial class NativeWebScrollAreaContent : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-scroll-area-content element.</summary>
public sealed partial class NativeWebScrollAreaContentMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-scroll-area-content");

    internal NativeWebScrollAreaContentMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebScrollAreaContentMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebScrollAreaContentMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebScrollAreaContentMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-scroll-area&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebScrollAreaContentMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebScrollAreaContentMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-scroll-area&gt;`.</summary>
public sealed partial class NativeWebScrollAreaCorner : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-scroll-area-corner element.</summary>
public sealed partial class NativeWebScrollAreaCornerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-scroll-area-corner");

    internal NativeWebScrollAreaCornerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebScrollAreaCornerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebScrollAreaCornerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebScrollAreaCornerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-scroll-area&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebScrollAreaCornerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebScrollAreaCornerMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>A wrapper, so the button stays a real button with its built-in behavior.</summary>
public sealed partial class NativeWebScrollAreaScrollToEnd : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-scroll-area-scroll-to-end element.</summary>
public sealed partial class NativeWebScrollAreaScrollToEndMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-scroll-area-scroll-to-end");

    internal NativeWebScrollAreaScrollToEndMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebScrollAreaScrollToEndMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebScrollAreaScrollToEndMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebScrollAreaScrollToEndMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-scroll-area&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebScrollAreaScrollToEndMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-scroll-area&gt;`.</summary>
public sealed partial class NativeWebScrollAreaScrollbar : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The axis the scrollbar scrolls.</summary>
    public Property<OrientationChoice?> Orientation => Property<OrientationChoice?>(name: "orientation");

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
}

/// <summary>Builds the server-rendered ui-scroll-area-scrollbar element.</summary>
public sealed partial class NativeWebScrollAreaScrollbarMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-scroll-area-scrollbar");

    internal NativeWebScrollAreaScrollbarMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebScrollAreaScrollbarMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebScrollAreaScrollbarMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebScrollAreaScrollbarMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The axis the scrollbar scrolls.</summary>
    public NativeWebScrollAreaScrollbarMarkup Orientation(NativeWebScrollAreaScrollbarOrientationOption value)
    {
        Markup.Set("orientation", value switch
        {
            NativeWebScrollAreaScrollbarOrientationOption.Horizontal => "horizontal",
            NativeWebScrollAreaScrollbarOrientationOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The id of the &lt;ui-scroll-area&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebScrollAreaScrollbarMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebScrollAreaScrollbarMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-scroll-area-thumb in the documented composition.</summary>
    public NativeWebScrollAreaScrollbarMarkup Thumb(Action<NativeWebScrollAreaThumbMarkup> configure)
    {
        var part = new NativeWebScrollAreaThumbMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for orientation.</summary>
public enum NativeWebScrollAreaScrollbarOrientationOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Part of `&lt;ui-scroll-area&gt;`.</summary>
public sealed partial class NativeWebScrollAreaThumb : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-scroll-area-thumb element.</summary>
public sealed partial class NativeWebScrollAreaThumbMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-scroll-area-thumb");

    internal NativeWebScrollAreaThumbMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebScrollAreaThumbMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebScrollAreaThumbMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebScrollAreaThumbMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-scroll-area&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebScrollAreaThumbMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebScrollAreaThumbMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-scroll-area&gt;`.</summary>
public sealed partial class NativeWebScrollAreaViewport : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-scroll-area-viewport element.</summary>
public sealed partial class NativeWebScrollAreaViewportMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-scroll-area-viewport");

    internal NativeWebScrollAreaViewportMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebScrollAreaViewportMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebScrollAreaViewportMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebScrollAreaViewportMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-scroll-area&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebScrollAreaViewportMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebScrollAreaViewportMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-scroll-area-content in the documented composition.</summary>
    public NativeWebScrollAreaViewportMarkup Content(Action<NativeWebScrollAreaContentMarkup> configure)
    {
        var part = new NativeWebScrollAreaContentMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}
