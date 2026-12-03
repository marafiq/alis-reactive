using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Choose the part of an image to keep by moving and resizing a selection, or by panning and zooming the image under it.</summary>
public sealed partial class NativeWebImageCropper : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The controller's methods, undefined until the element connects. `getCrop()`: The crop, or null until the image loads. `setCrop()`: Sets the crop, as a user would. Returns whether it changed. `rotate()`: Turns the image a quarter clockwise, or counterclockwise with `-1`. `flip()`: Mirrors the image left to right, or top to bottom with `"vertical"`. `getZoom()`: How far the crop magnifies: 1 when it's as large as the image allows at its ratio. `setZoom()`: Zooms to a level, about the crop's middle, within 1 and `maxZoom`. `focus()`: Moves focus to the selection.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getCrop()`: The crop, or null until the image loads. `setCrop()`: Sets the crop, as a user would. Returns whether it changed. `rotate()`: Turns the image a quarter clockwise, or counterclockwise with `-1`. `flip()`: Mirrors the image left to right, or top to bottom with `"vertical"`. `getZoom()`: How far the crop magnifies: 1 when it's as large as the image allows at its ratio. `setZoom()`: Zooms to a level, about the crop's middle, within 1 and `maxZoom`. `focus()`: Moves focus to the selection.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Keeps the crop's width over its height, like `1` for a square or `16 / 9`. Changing it fits the crop to the new ratio.</summary>
    public Property<double?> AspectRatio => Property<double?>(name: "aspectRatio");

    /// <summary>Sets the crop from anywhere. Create one with `createImageCropperController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Sets the crop from anywhere. Create one with `createImageCropperController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>The crop, in the image's own pixels, from the top left of the image as it shows once turned and flipped, with its `rotation`, `flipX` and `flipY`. Pass it straight to `cropImage`. Pass it to control the cropper.</summary>
    public RequiredObject Crop => LiveObject<RequiredObject>(name: "crop", nullable: true);

    /// <summary>The crop, in the image's own pixels, from the top left of the image as it shows once turned and flipped, with its `rotation`, `flipX` and `flipY`. Pass it straight to `cropImage`. Pass it to control the cropper.</summary>
    public Property<RequiredData?> CropData => Property<RequiredData?>(name: "crop");

    /// <summary>The crop, in the image's own pixels, from the top left of the image as it shows once turned and flipped, with its `rotation`, `flipX` and `flipY`. Pass it straight to `cropImage`. Pass it to control the cropper.</summary>
    public Property<RequiredObject?> CropReference => Property<RequiredObject?>(name: "crop");

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The crop at first, when uncontrolled.</summary>
    public ImageCropObject DefaultCrop => LiveObject<ImageCropObject>(name: "defaultCrop", optional: true, nullable: true);

    /// <summary>The crop at first, when uncontrolled.</summary>
    public Property<ImageCropData?> DefaultCropData => Property<ImageCropData?>(name: "defaultCrop", optional: true);

    /// <summary>The crop at first, when uncontrolled.</summary>
    public Property<ImageCropObject?> DefaultCropReference => Property<ImageCropObject?>(name: "defaultCrop", optional: true);

    /// <summary>Stops every change: the selection can't be focused, and the buttons and zoom are disabled.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>How far the crop magnifies the image, where 1 is the largest crop the image allows.</summary>
    public Property<double?> MaxZoom => Property<double?>(name: "maxZoom");

    /// <summary>The shortest the crop gets, in image pixels.</summary>
    public Property<double?> MinHeight => Property<double?>(name: "minHeight");

    /// <summary>The narrowest the crop gets, in image pixels.</summary>
    public Property<double?> MinWidth => Property<double?>(name: "minWidth");

    /// <summary>`"box"` moves and resizes a selection over the whole image. `"frame"` keeps the selection still and as large as it fits, and pans and zooms the image under it, like an avatar editor.</summary>
    public Property<ModeChoice?> Mode => Property<ModeChoice?>(name: "mode");

    /// <summary>The selection's shape, as `data-shape`. A circle is still a box to the crop, so pass `shape: "circle"` to `cropImage` too.</summary>
    public Property<ShapeChoice?> Shape => Property<ShapeChoice?>(name: "shape");

    /// <summary>The image's URL, like an object URL for a file someone picked.</summary>
    public Property<string?> Src => Property<string?>(name: "src");

    /// <summary>Runs while the crop changes: on every step of a drag, a key or the wheel, and once an image loads. `event.preventDefault()` stops it.</summary>
    public Event<CropChangeEventArgs> CropChange => Event<CropChangeEventArgs>("cropchange");

    /// <summary>Runs once an interaction that changed the crop ends: the pointer lifts, a key is pressed, the wheel pauses. For saving.</summary>
    public Event<CropCommitEventArgs> CropCommit => Event<CropCommitEventArgs>("cropcommit");

    /// <summary>The Required&lt;ImageCrop&gt; object.</summary>
    public sealed class RequiredObject : JsObject
    {
        /// <summary>Pixels from the left edge of the turned image.</summary>
        public Property<double> X => Property<double>(name: "x");

        /// <summary>Pixels from the top edge of the turned image.</summary>
        public Property<double> Y => Property<double>(name: "y");

        /// <summary>The region's width, in the image's own pixels.</summary>
        public Property<double> Width => Property<double>(name: "width");

        /// <summary>The region's height, in the image's own pixels.</summary>
        public Property<double> Height => Property<double>(name: "height");

        /// <summary>Turns the image clockwise before the region is taken.</summary>
        public Property<double> Rotation => Property<double>(name: "rotation");

        /// <summary>Mirrors the turned image left to right.</summary>
        public Property<bool> FlipX => Property<bool>(name: "flipX");

        /// <summary>Mirrors the turned image top to bottom.</summary>
        public Property<bool> FlipY => Property<bool>(name: "flipY");
    }

    /// <summary>Data accepted by ApiGetCropResult.</summary>
    public sealed record RequiredData
    {
        /// <summary>Pixels from the left edge of the turned image.</summary>
        [JsonPropertyName("x")]
        public required double X { get; init; }

        /// <summary>Pixels from the top edge of the turned image.</summary>
        [JsonPropertyName("y")]
        public required double Y { get; init; }

        /// <summary>The region's width, in the image's own pixels.</summary>
        [JsonPropertyName("width")]
        public required double Width { get; init; }

        /// <summary>The region's height, in the image's own pixels.</summary>
        [JsonPropertyName("height")]
        public required double Height { get; init; }

        /// <summary>Turns the image clockwise before the region is taken.</summary>
        [JsonPropertyName("rotation")]
        public required double Rotation { get; init; }

        /// <summary>Mirrors the turned image left to right.</summary>
        [JsonPropertyName("flipX")]
        public required bool FlipX { get; init; }

        /// <summary>Mirrors the turned image top to bottom.</summary>
        [JsonPropertyName("flipY")]
        public required bool FlipY { get; init; }
    }

    /// <summary>The ImageCrop object.</summary>
    public sealed class ImageCropObject : JsObject
    {
        /// <summary>Pixels from the left edge of the turned image.</summary>
        public Property<double> X => Property<double>(name: "x");

        /// <summary>Pixels from the top edge of the turned image.</summary>
        public Property<double> Y => Property<double>(name: "y");

        /// <summary>The region's width, in the image's own pixels.</summary>
        public Property<double> Width => Property<double>(name: "width");

        /// <summary>The region's height, in the image's own pixels.</summary>
        public Property<double> Height => Property<double>(name: "height");

        /// <summary>Turns the image clockwise before the region is taken.</summary>
        public Property<double?> Rotation => Property<double?>(name: "rotation", optional: true);

        /// <summary>Mirrors the turned image left to right.</summary>
        public Property<bool?> FlipX => Property<bool?>(name: "flipX", optional: true);

        /// <summary>Mirrors the turned image top to bottom.</summary>
        public Property<bool?> FlipY => Property<bool?>(name: "flipY", optional: true);
    }

    /// <summary>Data accepted by ApiSetCropCrop.</summary>
    public sealed record ImageCropData
    {
        /// <summary>Pixels from the left edge of the turned image.</summary>
        [JsonPropertyName("x")]
        public required double X { get; init; }

        /// <summary>Pixels from the top edge of the turned image.</summary>
        [JsonPropertyName("y")]
        public required double Y { get; init; }

        /// <summary>The region's width, in the image's own pixels.</summary>
        [JsonPropertyName("width")]
        public required double Width { get; init; }

        /// <summary>The region's height, in the image's own pixels.</summary>
        [JsonPropertyName("height")]
        public required double Height { get; init; }

        /// <summary>Turns the image clockwise before the region is taken.</summary>
        [JsonPropertyName("rotation")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Rotation { get; init; }

        /// <summary>Mirrors the turned image left to right.</summary>
        [JsonPropertyName("flipX")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? FlipX { get; init; }

        /// <summary>Mirrors the turned image top to bottom.</summary>
        [JsonPropertyName("flipY")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? FlipY { get; init; }
    }

    /// <summary>The values UI SDK accepts for ApiSetCropOptionsReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiSetCropOptionsReasonChoice>))]
    public enum ApiSetCropOptionsReasonChoice
    {
        /// <summary>aspect-ratio-change</summary>
        [JsonStringEnumMemberName("aspect-ratio-change")]
        AspectRatioChange,

        /// <summary>drag</summary>
        [JsonStringEnumMemberName("drag")]
        Drag,

        /// <summary>flip-press</summary>
        [JsonStringEnumMemberName("flip-press")]
        FlipPress,

        /// <summary>image-load</summary>
        [JsonStringEnumMemberName("image-load")]
        ImageLoad,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>pinch</summary>
        [JsonStringEnumMemberName("pinch")]
        Pinch,

        /// <summary>rotate-key</summary>
        [JsonStringEnumMemberName("rotate-key")]
        RotateKey,

        /// <summary>rotate-press</summary>
        [JsonStringEnumMemberName("rotate-press")]
        RotatePress,

        /// <summary>step-key</summary>
        [JsonStringEnumMemberName("step-key")]
        StepKey,

        /// <summary>wheel</summary>
        [JsonStringEnumMemberName("wheel")]
        Wheel,

        /// <summary>zoom-input</summary>
        [JsonStringEnumMemberName("zoom-input")]
        ZoomInput,

        /// <summary>zoom-key</summary>
        [JsonStringEnumMemberName("zoom-key")]
        ZoomKey,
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

    /// <summary>The ImageCropperChangeOptions object.</summary>
    public sealed class ImageCropperChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<ApiSetCropOptionsReasonChoice?> Reason => Property<ApiSetCropOptionsReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The values UI SDK accepts for ApiFlipDirection.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ApiFlipDirectionChoice>))]
    public enum ApiFlipDirectionChoice
    {
        /// <summary>horizontal</summary>
        [JsonStringEnumMemberName("horizontal")]
        Horizontal,

        /// <summary>vertical</summary>
        [JsonStringEnumMemberName("vertical")]
        Vertical,
    }

    /// <summary>The { getCrop: () =&gt; Required&lt;ImageCrop&gt; | null; setCrop: (crop: ImageCrop, options?: ImageCropperChangeOptions | undefined) =&gt; boolean; ... 4 more ...; focus: () =&gt; void; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The crop, or null until the image loads.</summary>
        public MethodResult<RequiredData?> GetCrop() => Method<RequiredData?>(name: "getCrop");

        /// <summary>Sets the crop, as a user would. Returns whether it changed.</summary>
        public MethodResult<bool> SetCrop(Arg<ImageCropData> @crop) => Method<bool>([@crop], name: "setCrop");

        /// <summary>Sets the crop, as a user would. Returns whether it changed.</summary>
        public MethodResult<bool> SetCrop(Arg<ImageCropData> @crop, TypedSource<ImageCropperChangeOptionsObject> @options) => Method<bool>([@crop, (Arg<ImageCropperChangeOptionsObject>)@options], name: "setCrop");

        /// <summary>Turns the image a quarter clockwise, or counterclockwise with `-1`.</summary>
        public MethodResult<bool> Rotate() => Method<bool>(name: "rotate");

        /// <summary>Turns the image a quarter clockwise, or counterclockwise with `-1`.</summary>
        public MethodResult<bool> Rotate(Arg<double> @direction) => Method<bool>([@direction], name: "rotate");

        /// <summary>Turns the image a quarter clockwise, or counterclockwise with `-1`.</summary>
        public MethodResult<bool> Rotate(Arg<double> @direction, TypedSource<ImageCropperChangeOptionsObject> @options) => Method<bool>([@direction, (Arg<ImageCropperChangeOptionsObject>)@options], name: "rotate");

        /// <summary>Mirrors the image left to right, or top to bottom with `"vertical"`.</summary>
        public MethodResult<bool> Flip() => Method<bool>(name: "flip");

        /// <summary>Mirrors the image left to right, or top to bottom with `"vertical"`.</summary>
        public MethodResult<bool> Flip(Arg<ApiFlipDirectionChoice> @direction) => Method<bool>([@direction], name: "flip");

        /// <summary>Mirrors the image left to right, or top to bottom with `"vertical"`.</summary>
        public MethodResult<bool> Flip(Arg<ApiFlipDirectionChoice> @direction, TypedSource<ImageCropperChangeOptionsObject> @options) => Method<bool>([@direction, (Arg<ImageCropperChangeOptionsObject>)@options], name: "flip");

        /// <summary>How far the crop magnifies: 1 when it's as large as the image allows at its ratio.</summary>
        public MethodResult<double> GetZoom() => Method<double>(name: "getZoom");

        /// <summary>Zooms to a level, about the crop's middle, within 1 and `maxZoom`.</summary>
        public MethodResult<bool> SetZoom(Arg<double> @zoom) => Method<bool>([@zoom], name: "setZoom");

        /// <summary>Zooms to a level, about the crop's middle, within 1 and `maxZoom`.</summary>
        public MethodResult<bool> SetZoom(Arg<double> @zoom, TypedSource<ImageCropperChangeOptionsObject> @options) => Method<bool>([@zoom, (Arg<ImageCropperChangeOptionsObject>)@options], name: "setZoom");

        /// <summary>Moves focus to the selection.</summary>
        public void Focus() => Method(name: "focus");
    }

    /// <summary>The values UI SDK accepts for Mode.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ModeChoice>))]
    public enum ModeChoice
    {
        /// <summary>box</summary>
        [JsonStringEnumMemberName("box")]
        Box,

        /// <summary>frame</summary>
        [JsonStringEnumMemberName("frame")]
        Frame,
    }

    /// <summary>The values UI SDK accepts for Shape.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ShapeChoice>))]
    public enum ShapeChoice
    {
        /// <summary>circle</summary>
        [JsonStringEnumMemberName("circle")]
        Circle,

        /// <summary>rectangle</summary>
        [JsonStringEnumMemberName("rectangle")]
        Rectangle,
    }

    /// <summary>The Event | PointerEvent | KeyboardEvent | WheelEvent object.</summary>
    public sealed class CropchangeEventDetailEventObject : JsObject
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

    /// <summary>The values UI SDK accepts for CropchangeEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CropchangeEventDetailSourceChoice>))]
    public enum CropchangeEventDetailSourceChoice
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

    /// <summary>The UiChangeDetail&lt;Required&lt;ImageCrop&gt;, ImageCropperCropChangeDetails&gt; object.</summary>
    public sealed class CropChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<ApiSetCropOptionsReasonChoice> Reason => Property<ApiSetCropOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public CropchangeEventDetailEventObject EventValue => LiveObject<CropchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<CropchangeEventDetailEventObject?> EventValueReference => Property<CropchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<CropchangeEventDetailSourceChoice> Source => Property<CropchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public RequiredObject Value => LiveObject<RequiredObject>(name: "value");

        /// <summary>Accesses value.</summary>
        public Property<RequiredData> ValueData => Property<RequiredData>(name: "value");

        /// <summary>Accesses value.</summary>
        public Property<RequiredObject> ValueReference => Property<RequiredObject>(name: "value");
    }

    /// <summary>The values UI SDK accepts for CropchangeEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CropchangeEventDetailValueReasonChoice>))]
    public enum CropchangeEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiDetailedChangeEvent&lt;Required&lt;ImageCrop&gt;, ImageCropperCropChangeDetails&gt; object.</summary>
    public sealed class CropChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public CropChangeDetail Detail => LiveObject<CropChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<CropChangeDetail> DetailReference => ReadOnly<CropChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiChangeDetail&lt;Required&lt;ImageCrop&gt;, ImageCropperCropCommitDetails&gt; object.</summary>
    public sealed class CropCommitDetail : JsObject
    {
        /// <summary>What changed the value, like `"drag"` or `"step-key"`.</summary>
        public Property<ApiSetCropOptionsReasonChoice> Reason => Property<ApiSetCropOptionsReasonChoice>(name: "reason");

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public CropchangeEventDetailEventObject EventValue => LiveObject<CropchangeEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public Property<CropchangeEventDetailEventObject?> EventValueReference => Property<CropchangeEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it, like `"mouse"` or `"keyboard"`.</summary>
        public Property<CropchangeEventDetailSourceChoice> Source => Property<CropchangeEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public RequiredObject Value => LiveObject<RequiredObject>(name: "value");

        /// <summary>Accesses value.</summary>
        public Property<RequiredData> ValueData => Property<RequiredData>(name: "value");

        /// <summary>Accesses value.</summary>
        public Property<RequiredObject> ValueReference => Property<RequiredObject>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;Required&lt;ImageCrop&gt;, ImageCropperCropCommitDetails&gt; object.</summary>
    public sealed class CropCommitEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public CropCommitDetail Detail => LiveObject<CropCommitDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<CropCommitDetail> DetailReference => ReadOnly<CropCommitDetail>(name: "detail");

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

/// <summary>Builds the server-rendered ui-image-cropper element.</summary>
public sealed partial class NativeWebImageCropperMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper");

    internal NativeWebImageCropperMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The image's URL, like an object URL for a file someone picked.</summary>
    public NativeWebImageCropperMarkup Src(string value)
    {
        Markup.Set("src", value);
        return this;
    }

    /// <summary>`"box"` moves and resizes a selection over the whole image. `"frame"` keeps the selection still and as large as it fits, and pans and zooms the image under it, like an avatar editor.</summary>
    public NativeWebImageCropperMarkup Mode(NativeWebImageCropperModeOption value)
    {
        Markup.Set("mode", value switch
        {
            NativeWebImageCropperModeOption.Frame => "frame",
            NativeWebImageCropperModeOption.Box => "box",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Keeps the crop's width over its height, like `1` for a square or `16 / 9`. Changing it fits the crop to the new ratio.</summary>
    public NativeWebImageCropperMarkup AspectRatio(double value)
    {
        Markup.Number("aspect-ratio", value);
        return this;
    }

    /// <summary>The selection's shape, as `data-shape`. A circle is still a box to the crop, so pass `shape: "circle"` to `cropImage` too.</summary>
    public NativeWebImageCropperMarkup Shape(NativeWebImageCropperShapeOption value)
    {
        Markup.Set("shape", value switch
        {
            NativeWebImageCropperShapeOption.Circle => "circle",
            NativeWebImageCropperShapeOption.Rectangle => "rectangle",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The narrowest the crop gets, in image pixels.</summary>
    public NativeWebImageCropperMarkup MinWidth(double value)
    {
        Markup.Number("min-width", value);
        return this;
    }

    /// <summary>The shortest the crop gets, in image pixels.</summary>
    public NativeWebImageCropperMarkup MinHeight(double value)
    {
        Markup.Number("min-height", value);
        return this;
    }

    /// <summary>How far the crop magnifies the image, where 1 is the largest crop the image allows.</summary>
    public NativeWebImageCropperMarkup MaxZoom(double value)
    {
        Markup.Number("max-zoom", value);
        return this;
    }

    /// <summary>Stops every change: the selection can't be focused, and the buttons and zoom are disabled.</summary>
    public NativeWebImageCropperMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebImageCropperMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-image-cropper-flip in the documented composition.</summary>
    public NativeWebImageCropperMarkup Flip(Action<NativeWebImageCropperFlipMarkup> configure)
    {
        var part = new NativeWebImageCropperFlipMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-image-cropper-rotate in the documented composition.</summary>
    public NativeWebImageCropperMarkup Rotate(Action<NativeWebImageCropperRotateMarkup> configure)
    {
        var part = new NativeWebImageCropperRotateMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-image-cropper-viewport in the documented composition.</summary>
    public NativeWebImageCropperMarkup Viewport(Action<NativeWebImageCropperViewportMarkup> configure)
    {
        var part = new NativeWebImageCropperViewportMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-image-cropper-zoom in the documented composition.</summary>
    public NativeWebImageCropperMarkup Zoom(Action<NativeWebImageCropperZoomMarkup> configure)
    {
        var part = new NativeWebImageCropperZoomMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for mode.</summary>
public enum NativeWebImageCropperModeOption
{
    /// <summary>frame</summary>
    Frame,
    /// <summary>box</summary>
    Box
}

/// <summary>Values for shape.</summary>
public enum NativeWebImageCropperShapeOption
{
    /// <summary>circle</summary>
    Circle,
    /// <summary>rectangle</summary>
    Rectangle
}

/// <summary>Part of `&lt;ui-image-cropper&gt;`.</summary>
public sealed partial class NativeWebImageCropperFlip : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Which way it mirrors the image.</summary>
    public Property<DirectionChoice?> Direction => Property<DirectionChoice?>(name: "direction");

    /// <summary>The values UI SDK accepts for Direction.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<DirectionChoice>))]
    public enum DirectionChoice
    {
        /// <summary>horizontal</summary>
        [JsonStringEnumMemberName("horizontal")]
        Horizontal,

        /// <summary>vertical</summary>
        [JsonStringEnumMemberName("vertical")]
        Vertical,
    }
}

/// <summary>Builds the server-rendered ui-image-cropper-flip element.</summary>
public sealed partial class NativeWebImageCropperFlipMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper-flip");

    internal NativeWebImageCropperFlipMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperFlipMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperFlipMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperFlipMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Which way it mirrors the image.</summary>
    public NativeWebImageCropperFlipMarkup Direction(NativeWebImageCropperFlipDirectionOption value)
    {
        Markup.Set("direction", value switch
        {
            NativeWebImageCropperFlipDirectionOption.Horizontal => "horizontal",
            NativeWebImageCropperFlipDirectionOption.Vertical => "vertical",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The id of the &lt;ui-image-cropper&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebImageCropperFlipMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Values for direction.</summary>
public enum NativeWebImageCropperFlipDirectionOption
{
    /// <summary>horizontal</summary>
    Horizontal,
    /// <summary>vertical</summary>
    Vertical
}

/// <summary>Part of `&lt;ui-image-cropper&gt;`.</summary>
public sealed partial class NativeWebImageCropperGrid : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-image-cropper-grid element.</summary>
public sealed partial class NativeWebImageCropperGridMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper-grid");

    internal NativeWebImageCropperGridMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperGridMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperGridMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperGridMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-image-cropper&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebImageCropperGridMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebImageCropperGridMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-image-cropper&gt;`.</summary>
public sealed partial class NativeWebImageCropperHandle : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The edge or corner it resizes, like `"nw"` for the top left corner.</summary>
    public Property<PositionChoice?> Position => Property<PositionChoice?>(name: "position");

    /// <summary>The values UI SDK accepts for Position.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<PositionChoice>))]
    public enum PositionChoice
    {
        /// <summary>e</summary>
        [JsonStringEnumMemberName("e")]
        E,

        /// <summary>n</summary>
        [JsonStringEnumMemberName("n")]
        N,

        /// <summary>ne</summary>
        [JsonStringEnumMemberName("ne")]
        Ne,

        /// <summary>nw</summary>
        [JsonStringEnumMemberName("nw")]
        Nw,

        /// <summary>s</summary>
        [JsonStringEnumMemberName("s")]
        S,

        /// <summary>se</summary>
        [JsonStringEnumMemberName("se")]
        Se,

        /// <summary>sw</summary>
        [JsonStringEnumMemberName("sw")]
        Sw,

        /// <summary>w</summary>
        [JsonStringEnumMemberName("w")]
        W,
    }
}

/// <summary>Builds the server-rendered ui-image-cropper-handle element.</summary>
public sealed partial class NativeWebImageCropperHandleMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper-handle");

    internal NativeWebImageCropperHandleMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperHandleMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperHandleMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperHandleMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The edge or corner it resizes, like `"nw"` for the top left corner.</summary>
    public NativeWebImageCropperHandleMarkup Position(NativeWebImageCropperHandlePositionOption value)
    {
        Markup.Set("position", value switch
        {
            NativeWebImageCropperHandlePositionOption.S => "s",
            NativeWebImageCropperHandlePositionOption.E => "e",
            NativeWebImageCropperHandlePositionOption.N => "n",
            NativeWebImageCropperHandlePositionOption.W => "w",
            NativeWebImageCropperHandlePositionOption.Ne => "ne",
            NativeWebImageCropperHandlePositionOption.Nw => "nw",
            NativeWebImageCropperHandlePositionOption.Se => "se",
            NativeWebImageCropperHandlePositionOption.Sw => "sw",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The id of the &lt;ui-image-cropper&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebImageCropperHandleMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebImageCropperHandleMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Values for position.</summary>
public enum NativeWebImageCropperHandlePositionOption
{
    /// <summary>s</summary>
    S,
    /// <summary>e</summary>
    E,
    /// <summary>n</summary>
    N,
    /// <summary>w</summary>
    W,
    /// <summary>ne</summary>
    Ne,
    /// <summary>nw</summary>
    Nw,
    /// <summary>se</summary>
    Se,
    /// <summary>sw</summary>
    Sw
}

/// <summary>Part of `&lt;ui-image-cropper&gt;`.</summary>
public sealed partial class NativeWebImageCropperImage : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-image-cropper-image element.</summary>
public sealed partial class NativeWebImageCropperImageMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper-image");

    internal NativeWebImageCropperImageMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperImageMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperImageMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperImageMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-image-cropper&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebImageCropperImageMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-image-cropper&gt;`.</summary>
public sealed partial class NativeWebImageCropperRotate : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-image-cropper-rotate element.</summary>
public sealed partial class NativeWebImageCropperRotateMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper-rotate");

    internal NativeWebImageCropperRotateMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperRotateMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperRotateMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperRotateMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-image-cropper&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebImageCropperRotateMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-image-cropper&gt;`.</summary>
public sealed partial class NativeWebImageCropperSelection : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-image-cropper-selection element.</summary>
public sealed partial class NativeWebImageCropperSelectionMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper-selection");

    internal NativeWebImageCropperSelectionMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperSelectionMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperSelectionMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperSelectionMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-image-cropper&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebImageCropperSelectionMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebImageCropperSelectionMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-image-cropper-grid in the documented composition.</summary>
    public NativeWebImageCropperSelectionMarkup Grid(Action<NativeWebImageCropperGridMarkup> configure)
    {
        var part = new NativeWebImageCropperGridMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-image-cropper&gt;`.</summary>
public sealed partial class NativeWebImageCropperViewport : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-image-cropper-viewport element.</summary>
public sealed partial class NativeWebImageCropperViewportMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper-viewport");

    internal NativeWebImageCropperViewportMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperViewportMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperViewportMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperViewportMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-image-cropper&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebImageCropperViewportMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebImageCropperViewportMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-image-cropper-handle in the documented composition.</summary>
    public NativeWebImageCropperViewportMarkup Handle(Action<NativeWebImageCropperHandleMarkup> configure)
    {
        var part = new NativeWebImageCropperHandleMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-image-cropper-image in the documented composition.</summary>
    public NativeWebImageCropperViewportMarkup Image(Action<NativeWebImageCropperImageMarkup> configure)
    {
        var part = new NativeWebImageCropperImageMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-image-cropper-selection in the documented composition.</summary>
    public NativeWebImageCropperViewportMarkup Selection(Action<NativeWebImageCropperSelectionMarkup> configure)
    {
        var part = new NativeWebImageCropperSelectionMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-image-cropper&gt;`.</summary>
public sealed partial class NativeWebImageCropperZoom : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-image-cropper-zoom element.</summary>
public sealed partial class NativeWebImageCropperZoomMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-image-cropper-zoom");

    internal NativeWebImageCropperZoomMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebImageCropperZoomMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebImageCropperZoomMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebImageCropperZoomMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-image-cropper&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebImageCropperZoomMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
