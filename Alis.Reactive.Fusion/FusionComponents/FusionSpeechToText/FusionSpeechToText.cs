using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A speech-to-text button: EJ2's SpeechToText, a button a person presses to speak and presses again to stop, which writes what it heard.
/// </summary>
[Mirrors("@syncfusion/ej2-inputs", "SpeechToText")]
public sealed class FusionSpeechToText : FusionComponent
{
    /// <summary>Determines whether interim results should be provided during speech recognition.</summary>
    public Property<bool> AllowInterimResults => Property<bool>();

    /// <summary>Customizes the appearance and functionality of the record button.</summary>
    public ButtonSettingsModel ButtonSettings => LiveObject<ButtonSettingsModel>(nullable: true);

    /// <summary>Specifies additional CSS classes for customizing the component's appearance.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroy the SpeechToText.</summary>
    public void Destroy() => Method();

    /// <summary>Indicates whether the component is disabled.</summary>
    public Property<bool> Disabled => Property<bool>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Allows additional HTML attributes to be added to the root element of the SpeechToText button.</summary>
    public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>The language and locale used for speech recognition.</summary>
    public Property<string> Lang => Property<string>();

    /// <summary>Represents the current operational state of the component.</summary>
    public Property<FusionSpeechToTextSpeechToTextState> ListeningState => Property<FusionSpeechToTextSpeechToTextState>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Triggered when an error occurs during speech recognition or listening, this event provides details to handle exceptions, display messages, and troubleshoot issues like microphone failures, network errors, or unsupported browsers and language models.</summary>
    public Event<ErrorEventArgs> OnError => Event<ErrorEventArgs>();

    /// <summary>Triggered when speech recognition begins listening for audio input.</summary>
    public Event<StartListeningEventArgs> OnStart => Event<StartListeningEventArgs>();

    /// <summary>Triggered when speech recognition stops listening for audio input.</summary>
    public Event<StopListeningEventArgs> OnStop => Event<StopListeningEventArgs>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Determines whether the tooltip should be displayed on hover over the SpeechToText button.</summary>
    public Property<bool> ShowTooltip => Property<bool>();

    /// <summary>Begins the audio capture process by listening to the user's microphone input.</summary>
    public void StartListening() => Method();

    /// <summary>Stops the audio capture process and finalizes the speech recognition.</summary>
    public void StopListening() => Method();

    /// <summary>Defines tooltip content and positioning for guiding user interactions.</summary>
    public TooltipSettingsModel TooltipSettings => LiveObject<TooltipSettingsModel>(nullable: true);

    /// <summary>The transcribed text from the speech-to-text process.</summary>
    public Property<string> Transcript => Property<string>();

    /// <summary>Triggered when the transcript is updated during the speech recognition process.</summary>
    public Event<TranscriptChangedEventArgs> TranscriptChanged => Event<TranscriptChangedEventArgs>();

    /// <summary>Interface for a class ButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ButtonSettingsModel")]
    public sealed class ButtonSettingsModel : JsObject
    {
        /// <summary>Specifies the text content to be displayed when the SpeechToText button is in the "start" state.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the CSS classes for the icon displayed on the SpeechToText button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the position of the icon relative to the button text content in the SpeechToText component.</summary>
        public Property<FusionSpeechToTextIconPosition> IconPosition => Property<FusionSpeechToTextIconPosition>(optional: true);

        /// <summary>Specifies whether the button should be styled as a primary action button in the SpeechToText component.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Specifies the text content to be displayed when the SpeechToText button is in the "stop" state.</summary>
        public Property<string> StopContent => Property<string>(optional: true);

        /// <summary>Specifies the CSS classes for the icon displayed when the SpeechToText button is in the "stop" state.</summary>
        public Property<string> StopIconCss => Property<string>(optional: true);
    }

    /// <summary>The HTMLElement interface represents any HTML element.</summary>
    [Mirrors("lib.dom", "HTMLElement")]
    public sealed class HTMLElement : JsObject
    {
        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/blur).</summary>
        public void Blur() => Method();

        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The HTMLElement.click() method simulates a mouse click on an element.</summary>
        public void Click() => Method();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus).</summary>
        public void Focus() => Method();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The innerText property of the HTMLElement interface represents the rendered text content of a node and its descendants.</summary>
        public Property<string> InnerText => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The offsetHeight read-only property of the HTMLElement interface returns the height of an element, including vertical padding and borders, as an integer.</summary>
        public ReadOnly<double> OffsetHeight => ReadOnly<double>();

        /// <summary>The offsetLeft read-only property of the HTMLElement interface returns the number of pixels that the upper left corner of the current element is offset to the left within the HTMLElement.offsetParent node.</summary>
        public ReadOnly<double> OffsetLeft => ReadOnly<double>();

        /// <summary>The offsetTop read-only property of the HTMLElement interface returns the distance from the outer border of the current element (including its margin) to the top padding edge of the offsetParent, the closest positioned ancestor element.</summary>
        public ReadOnly<double> OffsetTop => ReadOnly<double>();

        /// <summary>The offsetWidth read-only property of the HTMLElement interface returns the layout width of an element as an integer.</summary>
        public ReadOnly<double> OffsetWidth => ReadOnly<double>();

        /// <summary>The scrollHeight read-only property of the Element interface is a measurement of the height of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollHeight => ReadOnly<double>();

        /// <summary>The scrollLeft property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its left edge.</summary>
        public Property<double> ScrollLeft => Property<double>();

        /// <summary>The scrollTop property of the Element interface gets or sets the number of pixels by which an element's content is scrolled from its top edge.</summary>
        public Property<double> ScrollTop => Property<double>();

        /// <summary>The scrollWidth read-only property of the Element interface is a measurement of the width of an element's content, including content not visible on the screen due to overflow.</summary>
        public ReadOnly<double> ScrollWidth => ReadOnly<double>();

        /// <summary>The tagName read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>();

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent).</summary>
        public Property<string> TextContent => Property<string>();

        /// <summary>The HTMLElement.title property represents the title of the element: the text usually displayed in a 'tooltip' popup when the mouse is over the node.</summary>
        public Property<string> Title => Property<string>();
    }

    /// <summary>Represents the event arguments triggered when listening is disabled or exceptions are raised in the SpeechToText component.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ErrorEventArgs")]
    public sealed class ErrorEventArgs : JsObject
    {
        /// <summary>Represents a string describing the error type that occurred during speech-to-text actions.</summary>
        public Property<string> Error => Property<string>();

        /// <summary>A message providing further details about the error.</summary>
        public Property<string> ErrorMessage => Property<string>();

        /// <summary>Specifies the data provided when an error event is triggered during speech-to-text actions.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Represents the event arguments when a listening is started in the Speech to text component.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "StartListeningEventArgs")]
    public sealed class StartListeningEventArgs : JsObject
    {
        /// <summary>Indicates whether the listening or speech action should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the event type associated with the start listening action.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Indicates whether the listening event was triggered by user interaction (true) or programmatically (false).</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Represents the current state of the component when listening starts.</summary>
        public Property<FusionSpeechToTextSpeechToTextState> ListeningState => Property<FusionSpeechToTextSpeechToTextState>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Represents the event arguments triggered when listening stops in the SpeechToText component.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "StopListeningEventArgs")]
    public sealed class StopListeningEventArgs : JsObject
    {
        /// <summary>Specifies the event type associated with the stop listening action.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Indicates whether the listening event was triggered by user interaction (true) or programmatically (false).</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Represents the current state of the component when listening stops.</summary>
        public Property<FusionSpeechToTextSpeechToTextState> ListeningState => Property<FusionSpeechToTextSpeechToTextState>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>The text displayed when the user hovers over the button while it is in the listening state, showing the start listening option.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the position of the tooltip in the UI, indicating where the tooltip should appear.</summary>
        public Property<FusionSpeechToTextTooltipPosition> Position => Property<FusionSpeechToTextTooltipPosition>(optional: true);

        /// <summary>The text displayed when the user hovers over the button while listening is in progress, and the button shows the stop icon.</summary>
        public Property<string> StopContent => Property<string>(optional: true);
    }

    /// <summary>Represents the event arguments triggered when a transcript is updated in the SpeechToText component.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "TranscriptChangedEventArgs")]
    public sealed class TranscriptChangedEventArgs : JsObject
    {
        /// <summary>Specifies the event type associated with the transcript been update in the SpeechToText component.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Specifies whether the recognized speech result is interim or final.</summary>
        public Property<bool> IsInterimResult => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the transcribed text captured from the speech to text.</summary>
        public Property<string> Transcript => Property<string>();
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }
}

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeechToTextIconPosition>))]
public enum FusionSpeechToTextIconPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>Enum representing the operational states of the SpeechToText component.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeechToTextSpeechToTextState>))]
public enum FusionSpeechToTextSpeechToTextState
{
    /// <summary>EJ2's Inactive.</summary>
    [JsonStringEnumMemberName("Inactive")]
    Inactive,

    /// <summary>EJ2's Listening.</summary>
    [JsonStringEnumMemberName("Listening")]
    Listening,

    /// <summary>EJ2's Stopped.</summary>
    [JsonStringEnumMemberName("Stopped")]
    Stopped,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionSpeechToTextTooltipPosition>))]
public enum FusionSpeechToTextTooltipPosition
{
    /// <summary>EJ2's BottomCenter.</summary>
    [JsonStringEnumMemberName("BottomCenter")]
    BottomCenter,

    /// <summary>EJ2's BottomLeft.</summary>
    [JsonStringEnumMemberName("BottomLeft")]
    BottomLeft,

    /// <summary>EJ2's BottomRight.</summary>
    [JsonStringEnumMemberName("BottomRight")]
    BottomRight,

    /// <summary>EJ2's LeftBottom.</summary>
    [JsonStringEnumMemberName("LeftBottom")]
    LeftBottom,

    /// <summary>EJ2's LeftCenter.</summary>
    [JsonStringEnumMemberName("LeftCenter")]
    LeftCenter,

    /// <summary>EJ2's LeftTop.</summary>
    [JsonStringEnumMemberName("LeftTop")]
    LeftTop,

    /// <summary>EJ2's RightBottom.</summary>
    [JsonStringEnumMemberName("RightBottom")]
    RightBottom,

    /// <summary>EJ2's RightCenter.</summary>
    [JsonStringEnumMemberName("RightCenter")]
    RightCenter,

    /// <summary>EJ2's RightTop.</summary>
    [JsonStringEnumMemberName("RightTop")]
    RightTop,

    /// <summary>EJ2's TopCenter.</summary>
    [JsonStringEnumMemberName("TopCenter")]
    TopCenter,

    /// <summary>EJ2's TopLeft.</summary>
    [JsonStringEnumMemberName("TopLeft")]
    TopLeft,

    /// <summary>EJ2's TopRight.</summary>
    [JsonStringEnumMemberName("TopRight")]
    TopRight,
}
