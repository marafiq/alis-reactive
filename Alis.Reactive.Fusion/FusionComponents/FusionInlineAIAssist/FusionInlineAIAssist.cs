using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// An inline AI assist: EJ2's InlineAIAssist, a popup beside a passage of text a person asks an AI to rewrite.
/// </summary>
[Mirrors("@syncfusion/ej2-interactive-chat", "InlineAIAssist")]
public sealed class FusionInlineAIAssist : FusionComponent
{
    /// <summary>Appends or sets the generated response content in the component.</summary>
    public void AddResponse(Arg<string> response, Arg<bool> isFinalUpdate) => Method([response, isFinalUpdate]);

    /// <summary>Appends or sets the generated response content in the component.</summary>
    public void AddResponse(Arg<string> response) => Method([response]);

    /// <summary>Triggers when the popup or inline response area is closed or hidden.</summary>
    public Event<CloseEventArgs> Close => Event<CloseEventArgs>();

    /// <summary>Specifies the configuration for available AI commands and suggestions.</summary>
    public CommandSettingsModel CommandSettings => LiveObject<CommandSettingsModel>(nullable: true);

    /// <summary>Specifies one or more custom CSS class names for the root element of the component.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Specifies a custom template (string or function) for rendering the prompt input area.</summary>
    public WriteOnly<string> EditorTemplate => WriteOnly<string>();

    /// <summary>Specifies a custom template (string or function) for rendering the prompt input area. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<EditorTemplateArgs, string> EditorTemplateCallback => Callback<EditorTemplateArgs, string>(name: "editorTemplate");

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Specifies whether right-to-left (RTL) text direction is enabled for the component.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies whether the prompt response need to be added through streaming in the component.</summary>
    public Property<bool> EnableStreaming => Property<bool>();

    /// <summary>Executes the specified prompt as if the user typed and submitted it.</summary>
    public void ExecutePrompt(Arg<string> prompt) => Method([prompt]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Hides the command popup displayed below the prompt input area.</summary>
    public void HideCommandPopup() => Method();

    /// <summary>Closes/hides the popup UI or collapses the inline response area.</summary>
    public void HidePopup() => Method();

    /// <summary>Specifies the configuration for the toolbar displayed in the inline prompt input.</summary>
    public InlineToolbarSettingsModel InlineToolbarSettings => LiveObject<InlineToolbarSettingsModel>(nullable: true);

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies the locale code used for UI text localization.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Triggers when the popup or inline response area becomes visible.</summary>
    public Event<OpenEventArgs> Open => Event<OpenEventArgs>();

    /// <summary>Specifies the placeholder text displayed when the prompt input is empty.</summary>
    public Property<string> Placeholder => Property<string>();

    /// <summary>Specifies the height of the popup container.</summary>
    public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight");

    /// <summary>Specifies the height of the popup container.</summary>
    public WriteOnly<string> PopupHeight => WriteOnly<string>();

    /// <summary>Specifies the width of the popup container.</summary>
    public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth");

    /// <summary>Specifies the width of the popup container.</summary>
    public WriteOnly<string> PopupWidth => WriteOnly<string>();

    /// <summary>Specifies the current text value of the prompt input field.</summary>
    public Property<string> Prompt => Property<string>();

    /// <summary>Triggers when the user submits a prompt by pressing Enter or clicking Generate.</summary>
    public Event<InlinePromptRequestEventArgs> PromptRequest => Event<InlinePromptRequestEventArgs>();

    /// <summary>Specifies the collection of prompts and their corresponding responses.</summary>
    public LiveObjects<PromptResponseModel> Prompts => LiveObjects<PromptResponseModel>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Specifies the element relative to which the InlineAIAssist popup is positioned.</summary>
    public Property<string> RelateTo => Property<string>();

    /// <summary>Specifies the element relative to which the InlineAIAssist popup is positioned.</summary>
    public HTMLElement RelateToElement => LiveObject<HTMLElement>(name: "relateTo");

    /// <summary>Specifies how the AI response is displayed.</summary>
    public Property<FusionInlineAIAssistResponseMode> ResponseMode => Property<FusionInlineAIAssistResponseMode>();

    /// <summary>Specifies the configuration for the toolbar displayed with the generated response.</summary>
    public ResponseSettingsModel ResponseSettings => LiveObject<ResponseSettingsModel>(nullable: true);

    /// <summary>Specifies a custom template (string or function) for rendering AI-generated response content.</summary>
    public WriteOnly<string> ResponseTemplate => WriteOnly<string>();

    /// <summary>Specifies a custom template (string or function) for rendering AI-generated response content. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<ResponseTemplateArgs, string> ResponseTemplateCallback => Callback<ResponseTemplateArgs, string>(name: "responseTemplate");

    /// <summary>Opens the command popup below the prompt input area.</summary>
    public void ShowCommandPopup() => Method();

    /// <summary>Opens the popup UI and optionally positions it at the given screen coordinates.</summary>
    public void ShowPopup(Arg<double> x, Arg<double> y) => Method([x, y]);

    /// <summary>Opens the popup UI and optionally positions it at the given screen coordinates.</summary>
    public void ShowPopup(Arg<double> x) => Method([x]);

    /// <summary>Opens the popup UI and optionally positions it at the given screen coordinates.</summary>
    public void ShowPopup() => Method();

    /// <summary>Specifies the element or CSS selector where the InlineAIAssist will be appended.</summary>
    public Property<string> Target => Property<string>();

    /// <summary>Specifies the element or CSS selector where the InlineAIAssist will be appended.</summary>
    public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target");

    /// <summary>Specifies the z-index value applied to the popup or overlay layer.</summary>
    public Property<int> ZIndex => Property<int>();

    /// <summary>Provides information about a Close event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "CloseEventArgs")]
    public sealed class CloseEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Returns the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Determines whether the event is triggered by interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Specify the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class CommandSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "CommandSettingsModel")]
    public sealed class CommandSettingsModel : JsObject
    {
        /// <summary>Specifies the collection of command items displayed in the command menu.</summary>
        public LiveObjects<CommandItemModel> Commands => LiveObjects<CommandItemModel>(optional: true);

        /// <summary>Specifies the height of the command menu popup.</summary>
        public Property<string> PopupHeight => Property<string>(optional: true);

        /// <summary>SSpecifies the width of the command menu popup.</summary>
        public Property<string> PopupWidth => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as InlineAIAssist.editorTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "InlineAIAssist.editorTemplate")]
    public sealed class EditorTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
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

    /// <summary>Interface for a class InlineToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "InlineToolbarSettingsModel")]
    public sealed class InlineToolbarSettingsModel : JsObject
    {
        /// <summary>Specifies the collection of toolbar items rendered in the response toolbar.</summary>
        public LiveObjects<ToolbarItemModel> Items => LiveObjects<ToolbarItemModel>(optional: true, nullable: true);

        /// <summary>Specifies the position of the footer toolbar in the editor.</summary>
        public Property<FusionInlineAIAssistToolbarPosition> ToolbarPosition => Property<FusionInlineAIAssistToolbarPosition>(optional: true);
    }

    /// <summary>Provides information about a DialogOpen event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "OpenEventArgs")]
    public sealed class OpenEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specify the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Defines whether the focus action can be prevented in dialog.</summary>
        public Property<bool> PreventFocus => Property<bool>();
    }

    /// <summary>Represents the event arguments for a prompt request in the InlineAIAssist component.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "InlinePromptRequestEventArgs")]
    public sealed class InlinePromptRequestEventArgs : JsObject
    {
        /// <summary>Specifies whether the prompt request should be cancelled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the text of the prompt request.</summary>
        public Property<string> Prompt => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PromptResponse.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "PromptResponseModel")]
    public sealed class PromptResponseModel : JsObject
    {
        /// <summary>Specifies the prompt text for this item in the prompts collection.</summary>
        public Property<string> Prompt => Property<string>(optional: true);

        /// <summary>Specifies the response associated with the corresponding prompt.</summary>
        public Property<string> Response => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ResponseSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ResponseSettingsModel")]
    public sealed class ResponseSettingsModel : JsObject
    {
        /// <summary>Specifies the collection of toolbar items rendered in the response toolbar.</summary>
        public LiveObjects<ResponseItemModel> Items => LiveObjects<ResponseItemModel>(optional: true, nullable: true);
    }

    /// <summary>What EJ2 passes or holds as InlineAIAssist.responseTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "InlineAIAssist.responseTemplate")]
    public sealed class ResponseTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Response => Property<string>();
    }

    /// <summary>Element is the most general base class from which all element objects (i.e., objects that represent elements) in a Document inherit.</summary>
    [Mirrors("lib.dom", "Element")]
    public sealed class ElementObject : JsObject
    {
        /// <summary>The className property of the Element interface gets and sets the value of the class attribute of the specified element.</summary>
        public Property<string> ClassName => Property<string>();

        /// <summary>The clientHeight read-only property of the Element interface is zero for elements with no CSS or inline layout boxes; otherwise, it's the inner height of an element in pixels.</summary>
        public ReadOnly<double> ClientHeight => ReadOnly<double>();

        /// <summary>The clientWidth read-only property of the Element interface is zero for inline elements and elements with no CSS; otherwise, it's the inner width of an element in pixels.</summary>
        public ReadOnly<double> ClientWidth => ReadOnly<double>();

        /// <summary>The getAttribute() method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> qualifiedName) => Method<string?>([qualifiedName]);

        /// <summary>The Element.hasAttribute() method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> qualifiedName) => Method<bool>([qualifiedName]);

        /// <summary>The id property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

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

    /// <summary>Interface for a class CommandItem.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "CommandItemModel")]
    public sealed class CommandItemModel : JsObject
    {
        /// <summary>Specifies whether the command item is disabled.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies the header text for the command item.</summary>
        public Property<string> GroupBy => Property<string>(optional: true);

        /// <summary>Specifies the CSS classes for the icon associated with the item.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the unique identifier of the command item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the display label for the command item.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Specifies the prompt or command text sent to the AI service when selected.</summary>
        public Property<string> Prompt => Property<string>(optional: true);

        /// <summary>Specifies the title of the item.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ToolbarItem.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ToolbarItemModel")]
    public sealed class ToolbarItemModel : JsObject
    {
        /// <summary>Specifies the alignment of the toolbar item.</summary>
        public Property<FusionInlineAIAssistItemAlign> Align => Property<FusionInlineAIAssistItemAlign>(optional: true);

        /// <summary>Specifies the CSS class for styling the toolbar item.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether the toolbar item is disabled.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies the CSS class for the icon of the toolbar item.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the tab order of the toolbar items.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the template that defines the appearance of the toolbar item.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text of the toolbar item.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Specifies the tooltip text for the toolbar item.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Specifies the type of the toolbar item.</summary>
        public Property<FusionInlineAIAssistItemType> Type => Property<FusionInlineAIAssistItemType>(optional: true);

        /// <summary>Specifies whether the toolbar item is visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class ResponseItem.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ResponseItemModel")]
    public sealed class ResponseItemModel : JsObject
    {
        /// <summary>Specifies whether the response item is disabled.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies the header text for the response item.</summary>
        public Property<string> GroupBy => Property<string>(optional: true);

        /// <summary>Specifies the CSS classes for the icon associated with the item.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the unique identifier of the response item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the display label for the response item.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Specifies the title of the item.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInlineAIAssistItemAlign>))]
public enum FusionInlineAIAssistItemAlign
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInlineAIAssistItemType>))]
public enum FusionInlineAIAssistItemType
{
    /// <summary>EJ2's Button.</summary>
    [JsonStringEnumMemberName("Button")]
    Button,

    /// <summary>EJ2's Input.</summary>
    [JsonStringEnumMemberName("Input")]
    Input,

    /// <summary>EJ2's Separator.</summary>
    [JsonStringEnumMemberName("Separator")]
    Separator,
}

/// <summary>Specifies the mode of inline ai assist.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInlineAIAssistResponseMode>))]
public enum FusionInlineAIAssistResponseMode
{
    /// <summary>EJ2's Inline.</summary>
    [JsonStringEnumMemberName("Inline")]
    Inline,

    /// <summary>EJ2's Popup.</summary>
    [JsonStringEnumMemberName("Popup")]
    Popup,
}

/// <summary>Specifies the type of footer.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionInlineAIAssistToolbarPosition>))]
public enum FusionInlineAIAssistToolbarPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Inline.</summary>
    [JsonStringEnumMemberName("Inline")]
    Inline,
}
