using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// An AI assist view: EJ2's AIAssistView, a conversation of prompts and the responses the app gives them.
/// </summary>
[Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView")]
public sealed class FusionAIAssistView : FusionComponent
{
    /// <summary>Specifies the index of the active view in the AIAssistView component.</summary>
    public Property<double> ActiveView => Property<double>();

    /// <summary>Adds a response to the last prompt or appends a new prompt data in the AIAssistView component.</summary>
    public void AddPromptResponse(Arg<string> outputResponse, Arg<bool> isFinalUpdate) => Method([outputResponse, isFinalUpdate]);

    /// <summary>Adds a response to the last prompt or appends a new prompt data in the AIAssistView component.</summary>
    public void AddPromptResponse(Arg<string> outputResponse) => Method([outputResponse]);

    /// <summary>Event triggered when an attachment is removed.</summary>
    public Event<AttachmentRemovedEventArgs> AttachmentRemoved => Event<AttachmentRemovedEventArgs>();

    /// <summary>Specifies the settings for the attachments in the AIAssistView component.</summary>
    public AttachmentSettingsModel AttachmentSettings => LiveObject<AttachmentSettingsModel>(nullable: true);

    /// <summary>Event triggered on attachment upload failure.</summary>
    public Event<AttachmentUploadFailureEventArgs> AttachmentUploadFailure => Event<AttachmentUploadFailureEventArgs>();

    /// <summary>Event triggered on successful attachment upload.</summary>
    public Event<AttachmentUploadSuccessEventArgs> AttachmentUploadSuccess => Event<AttachmentUploadSuccessEventArgs>();

    /// <summary>Specifies the template for the banner in the AIAssistView component.</summary>
    public WriteOnly<string> BannerTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for the banner in the AIAssistView component.</summary>
    public Callback<BannerTemplateArgs, string> BannerTemplateCallback => Callback<BannerTemplateArgs, string>(name: "bannerTemplate");

    /// <summary>Event triggered before an attachment upload is initiated.</summary>
    public Event<BeforeUploadEventArgs> BeforeAttachmentUpload => Event<BeforeUploadEventArgs>();

    /// <summary>Specifies custom CSS classes for the AIAssistView component.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTEle Element => LiveObject<HTEle>();

    /// <summary>Specifies whether the attachments is enabled in the AIAssistView component.</summary>
    public Property<bool> EnableAttachments => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Specifies whether to show a scroll-to-bottom indicator (typically a floating icon/button) when the user has scrolled up away from the latest message in the AI AssistView.</summary>
    public Property<bool> EnableScrollToBottom => Property<bool>();

    /// <summary>Specifies whether the prompt response need to be added through streaming in the component.</summary>
    public Property<bool> EnableStreaming => Property<bool>();

    /// <summary>Executes the specified prompt in the AIAssistView component.</summary>
    public void ExecutePrompt(Arg<string> prompt) => Method([prompt]);

    /// <summary>Specifies the template for the footer in the AIAssistView component.</summary>
    public WriteOnly<string> FooterTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for the footer in the AIAssistView component.</summary>
    public Callback<FooterTemplateArgs, string> FooterTemplateCallback => Callback<FooterTemplateArgs, string>(name: "footerTemplate");

    /// <summary>Configuration object for rendering a Syncfusion Toolbar in the footer.</summary>
    public FooterToolbarSettingsModel FooterToolbarSettings => LiveObject<FooterToolbarSettingsModel>(nullable: true);

    /// <summary>Returns the route element of the component.</summary>
    public HTEle GetRootElement() => ReturnedObject<HTEle>();

    /// <summary>Specifies the height of the AIAssistView component.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the AIAssistView component.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Specifies the text input prompt for the AIAssistView component.</summary>
    public Property<string> Prompt => Property<string>();

    /// <summary>Event triggered when the prompt text changed in the AIAssistView component.</summary>
    public Event<PromptChangedEventArgs> PromptChanged => Event<PromptChangedEventArgs>();

    /// <summary>Specifies the CSS class for the prompter avatar in the AIAssistView component.</summary>
    public Property<string?> PromptIconCss => Property<string?>();

    /// <summary>Specifies the template for rendering prompt items in the AIAssistView component.</summary>
    public WriteOnly<string> PromptItemTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for rendering prompt items in the AIAssistView component.</summary>
    public Callback<PromptItemTemplateArgs, string> PromptItemTemplateCallback => Callback<PromptItemTemplateArgs, string>(name: "promptItemTemplate");

    /// <summary>Specifies the placeholder text for the prompt input text area in the AIAssistView component.</summary>
    public Property<string> PromptPlaceholder => Property<string>();

    /// <summary>Event triggered when a prompt request is made in the AIAssistView component.</summary>
    public Event<PromptRequestEventArgs> PromptRequest => Event<PromptRequestEventArgs>();

    /// <summary>Specifies the template for rendering prompt suggestion items in the AIAssistView component.</summary>
    public WriteOnly<string> PromptSuggestionItemTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for rendering prompt suggestion items in the AIAssistView component.</summary>
    public Callback<PromptSuggestionItemTemplateArgs, string> PromptSuggestionItemTemplateCallback => Callback<PromptSuggestionItemTemplateArgs, string>(name: "promptSuggestionItemTemplate");

    /// <summary>Specifies the list of prompt suggestions in the AIAssistView component.</summary>
    public Property<IReadOnlyList<string>?> PromptSuggestions => Property<IReadOnlyList<string>?>();

    /// <summary>Specifies the header text for the prompt suggestions in the AIAssistView component.</summary>
    public Property<string> PromptSuggestionsHeader => Property<string>();

    /// <summary>Specifies the settings for the prompt toolbar in the AIAssistView component.</summary>
    public PromptToolbarSettingsModel PromptToolbarSettings => LiveObject<PromptToolbarSettingsModel>(nullable: true);

    /// <summary>Specifies the collection of prompts and their responses in the AIAssistView component.</summary>
    public LiveObjects<PromptModel> Prompts => LiveObjects<PromptModel>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Specifies the CSS class for the responder avatar in the AIAssistView component.</summary>
    public Property<string?> ResponseIconCss => Property<string?>();

    /// <summary>Specifies the template for rendering response items in the AIAssistView component.</summary>
    public WriteOnly<string> ResponseItemTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for rendering response items in the AIAssistView component.</summary>
    public Callback<ResponseItemTemplateArgs, string> ResponseItemTemplateCallback => Callback<ResponseItemTemplateArgs, string>(name: "responseItemTemplate");

    /// <summary>Specifies the settings for the response toolbar in the AIAssistView component.</summary>
    public ResponseToolbarSettingsModel ResponseToolbarSettings => LiveObject<ResponseToolbarSettingsModel>();

    /// <summary>Scrolls the view to the bottom to display the most recent response in the AIAssistView component.</summary>
    public void ScrollToBottom() => Method();

    /// <summary>Specifies whether the clear button of text area is displayed in the AIAssistView component.</summary>
    public Property<bool> ShowClearButton => Property<bool>();

    /// <summary>Specifies whether the header is displayed in the AIAssistView component.</summary>
    public Property<bool> ShowHeader => Property<bool>();

    /// <summary>Configuration object for rendering Speech-to-Text in the AssistView footer.</summary>
    public SpeechToTextSettingsModel SpeechToTextSettings => LiveObject<SpeechToTextSettingsModel>();

    /// <summary>Triggers when the 'Stop Responding' button is clicked while a prompt request is in progress.</summary>
    public Event<StopRespondingEventArgs> StopRespondingClick => Event<StopRespondingEventArgs>();

    /// <summary>Specifies the toolbar settings for the AIAssistView component.</summary>
    public ToolbarSettingsModel ToolbarSettings => LiveObject<ToolbarSettingsModel>();

    /// <summary>Specifies the collection of assist view models in the AIAssistView component.</summary>
    public LiveObjects<AssistViewModel> Views => LiveObjects<AssistViewModel>(nullable: true);

    /// <summary>Specifies the width of the AIAssistView component.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the AIAssistView component.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentRemoved.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentRemoved")]
    public sealed class AttachmentRemovedEventArgs : JsObject
    {
        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>();

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentRemovedEventArgsFile File => LiveObject<AttachmentRemovedEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentRemovedEventArgsResponse Response => LiveObject<AttachmentRemovedEventArgsResponse>();
    }

    /// <summary>Interface for a class AttachmentSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AttachmentSettingsModel")]
    public sealed class AttachmentSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed file types for attachments.</summary>
        public Property<string> AllowedFileTypes => Property<string>(optional: true);

        /// <summary>Event raised when a attachment item is clicked in the assistview component either before sending or after the attachment is sent.</summary>
        public Event<AttachmentClickEventArgs> AttachmentClick => Event<AttachmentClickEventArgs>();

        /// <summary>Specifies the maximum file size allowed for attachments in bytes.</summary>
        public Property<double> MaxFileSize => Property<double>(optional: true);

        /// <summary>Specifies the maximum number of attachments allowed per prompt.</summary>
        public Property<int> MaximumCount => Property<int>(optional: true);

        /// <summary>Specifies the URL to remove the files from the server.</summary>
        public Property<string> RemoveUrl => Property<string>(optional: true);

        /// <summary>Specifies the URL to save the uploaded files.</summary>
        public Property<string> SaveUrl => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadFailure.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadFailure")]
    public sealed class AttachmentUploadFailureEventArgs : JsObject
    {
        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>();

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentUploadFailureEventArgsFile File => LiveObject<AttachmentUploadFailureEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentUploadFailureEventArgsResponse Response => LiveObject<AttachmentUploadFailureEventArgsResponse>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadSuccess.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadSuccess")]
    public sealed class AttachmentUploadSuccessEventArgs : JsObject
    {
        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>();

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentUploadSuccessEventArgsFile File => LiveObject<AttachmentUploadSuccessEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentUploadSuccessEventArgsResponse Response => LiveObject<AttachmentUploadSuccessEventArgsResponse>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.bannerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.bannerTemplate")]
    public sealed class BannerTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as BeforeUploadEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "BeforeUploadEventArgs")]
    public sealed class BeforeUploadEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the XMLHttpRequest instance that is associated with upload action.</summary>
        public Property<IReadOnlyList<IReadOnlyDictionary<string, string>>> CurrentRequest => Property<IReadOnlyList<IReadOnlyDictionary<string, string>>>(optional: true);

        /// <summary>Gets fileData, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeUploadEventArgsFileData FileData => LiveObject<BeforeUploadEventArgsFileData>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as HTEle.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "HTEle")]
    public sealed class HTEle : JsObject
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

    /// <summary>What EJ2 passes or holds as AIAssistView.footerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.footerTemplate")]
    public sealed class FooterTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>Interface for a class FooterToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "FooterToolbarSettingsModel")]
    public sealed class FooterToolbarSettingsModel : JsObject
    {
        /// <summary>Event raised when a toolbar item is clicked in the footer toolbar of the AIAssistView component.</summary>
        public Event<ToolbarItemClickedEventArgs> ItemClick => Event<ToolbarItemClickedEventArgs>();

        /// <summary>Specifies the collection of toolbar items in the footer toolbar of the AIAssistView component.</summary>
        public LiveObjects<ToolbarItemModel> Items => LiveObjects<ToolbarItemModel>(optional: true, nullable: true);

        /// <summary>Specifies the position of the footer toolbar in the editor.</summary>
        public Property<FusionAIAssistViewToolbarPosition> ToolbarPosition => Property<FusionAIAssistViewToolbarPosition>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PromptChangedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "PromptChangedEventArgs")]
    public sealed class PromptChangedEventArgs : JsObject
    {
        /// <summary>Specifies the HTML element of the text area container.</summary>
        public HTEle Element => LiveObject<HTEle>(optional: true);

        /// <summary>Specifies the event object associated with the prompt change.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the previous value of the prompt before the change.</summary>
        public Property<string?> PreviousValue => Property<string?>(optional: true);

        /// <summary>Specifies the current value of the prompt.</summary>
        public Property<string?> Value => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.promptItemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.promptItemTemplate")]
    public sealed class PromptItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets prompt, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Prompt => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PromptRequestEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "PromptRequestEventArgs")]
    public sealed class PromptRequestEventArgs : JsObject
    {
        /// <summary>Specifies the files attached with the prompt request.</summary>
        public LiveObjects<FileInfo> AttachedFiles => LiveObjects<FileInfo>(optional: true);

        /// <summary>Specifies whether the prompt request should be cancelled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the text of the prompt request.</summary>
        public Property<string?> Prompt => Property<string?>(optional: true);

        /// <summary>Specifies the list of prompt suggestions.</summary>
        public Property<IReadOnlyList<string>?> PromptSuggestions => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Specifies the toolbar items for the output view in the AIAssistView component.</summary>
        public LiveObjects<ToolbarItemModel> ResponseToolbarItems => LiveObjects<ToolbarItemModel>(optional: true, nullable: true);
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.promptSuggestionItemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.promptSuggestionItemTemplate")]
    public sealed class PromptSuggestionItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets promptSuggestion, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PromptSuggestion => Property<string>();
    }

    /// <summary>Interface for a class PromptToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "PromptToolbarSettingsModel")]
    public sealed class PromptToolbarSettingsModel : JsObject
    {
        /// <summary>Event raised when a toolbar item is clicked in the prompt toolbar of the AIAssistView component.</summary>
        public Event<ToolbarItemClickedEventArgs> ItemClicked => Event<ToolbarItemClickedEventArgs>();

        /// <summary>Specifies the collection of toolbar items in the prompt toolbar of the AIAssistView component.</summary>
        public LiveObjects<ToolbarItemModel> Items => LiveObjects<ToolbarItemModel>(optional: true, nullable: true);

        /// <summary>Specifies the width of the prompt toolbar in the AIAssistView component.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the prompt toolbar in the AIAssistView component.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class Prompt.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "PromptModel")]
    public sealed class PromptModel : JsObject
    {
        /// <summary>Specifies the list of files attached within the AI assist view.</summary>
        public LiveObjects<FileInfo> AttachedFiles => LiveObjects<FileInfo>(optional: true, nullable: true);

        /// <summary>Indicates if the response is considered helpful.</summary>
        public Property<bool?> IsResponseHelpful => Property<bool?>(optional: true);

        /// <summary>Specifies the prompt text.</summary>
        public Property<string?> Prompt => Property<string?>(optional: true);

        /// <summary>Specifies the response associated with the prompt.</summary>
        public Property<string> Response => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.responseItemTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.responseItemTemplate")]
    public sealed class ResponseItemTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets prompt, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Prompt => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Response => Property<string>();
    }

    /// <summary>Interface for a class ResponseToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ResponseToolbarSettingsModel")]
    public sealed class ResponseToolbarSettingsModel : JsObject
    {
        /// <summary>Event raised when a toolbar item is clicked in the response toolbar of the AIAssistView component.</summary>
        public Event<ToolbarItemClickedEventArgs> ItemClicked => Event<ToolbarItemClickedEventArgs>();

        /// <summary>Specifies the collection of toolbar items in the response toolbar of the AIAssistView component.</summary>
        public LiveObjects<ToolbarItemModel> Items => LiveObjects<ToolbarItemModel>(optional: true, nullable: true);

        /// <summary>Specifies the width of the response toolbar in the AIAssistView component.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the response toolbar in the AIAssistView component.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class SpeechToTextSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "SpeechToTextSettingsModel")]
    public sealed class SpeechToTextSettingsModel : JsObject
    {
        /// <summary>Specifies whether interim results should be captured during speech recognition.</summary>
        public Property<bool> AllowInterimResults => Property<bool>(optional: true);

        /// <summary>Configuration object for the mic button appearance and behavior.</summary>
        public ButtonSettingsModel ButtonSettings => LiveObject<ButtonSettingsModel>(optional: true);

        /// <summary>Applies custom CSS classes to the speech-to-text component.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether the speech-to-text control is disabled.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether speech-to-text functionality is enabled.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies the language for speech recognition using ISO language codes.</summary>
        public Property<string> Lang => Property<string>(optional: true);

        /// <summary>Indicates whether the component is currently listening.</summary>
        public Property<FusionAIAssistViewSpeechToTextState> ListeningState => Property<FusionAIAssistViewSpeechToTextState>(optional: true);

        /// <summary>Event raised when an error occurs during speech recognition.</summary>
        public Event<ErrorEventArgs> OnError => Event<ErrorEventArgs>();

        /// <summary>Event raised when speech recognition starts.</summary>
        public Event<StartListeningEventArgs> OnStart => Event<StartListeningEventArgs>();

        /// <summary>Event raised when speech recognition stops.</summary>
        public Event<StopListeningEventArgs> OnStop => Event<StopListeningEventArgs>();

        /// <summary>Specifies whether to show tooltip for the mic button.</summary>
        public Property<bool> ShowTooltip => Property<bool>(optional: true);

        /// <summary>Configuration object for tooltip appearance and behavior.</summary>
        public TooltipSettingsModel TooltipSettings => LiveObject<TooltipSettingsModel>(optional: true);

        /// <summary>Stores the recognized speech transcript.</summary>
        public Property<string> Transcript => Property<string>(optional: true);

        /// <summary>Event raised when the transcript changes during speech recognition.</summary>
        public Event<TranscriptChangedEventArgs> TranscriptChanged => Event<TranscriptChangedEventArgs>();
    }

    /// <summary>What EJ2 passes or holds as StopRespondingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "StopRespondingEventArgs")]
    public sealed class StopRespondingEventArgs : JsObject
    {
        /// <summary>Specifies the index of the prompt in the prompt list.</summary>
        public Property<int> DataIndex => Property<int>(optional: true);

        /// <summary>Specifies the event object associated with the stop responding action.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the prompt text associated with the request.</summary>
        public Property<string> Prompt => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ToolbarSettingsModel")]
    public sealed class ToolbarSettingsModel : JsObject
    {
        /// <summary>Event raised when a toolbar item is clicked in the component.</summary>
        public Event<ToolbarItemClickedEventArgs> ItemClicked => Event<ToolbarItemClickedEventArgs>();

        /// <summary>Specifies the collection of toolbar items in the component.</summary>
        public LiveObjects<ToolbarItemModel> Items => LiveObjects<ToolbarItemModel>(optional: true);
    }

    /// <summary>Interface for a class AssistView.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AssistViewModel")]
    public sealed class AssistViewModel : JsObject
    {
        /// <summary>Specifies the icon CSS for the assist view.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Specifies the name of the assist view.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the type of the assist view.</summary>
        public Property<FusionAIAssistViewAssistViewType> Type => Property<FusionAIAssistViewAssistViewType>(optional: true);

        /// <summary>Specifies the template for the view of the assist view.</summary>
        public WriteOnly<string> ViewTemplate => WriteOnly<string>(optional: true);
    }

    /// <summary>The ProgressEvent interface represents events that measure the progress of an underlying process, like an HTTP request (e.g., an XMLHttpRequest, or the loading of the underlying resource of an , , , or ).</summary>
    [Mirrors("lib.dom", "ProgressEvent")]
    public sealed class ProgressEvent : JsObject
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

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentRemoved.file.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentRemoved.file")]
    public sealed class AttachmentRemovedEventArgsFile : JsObject
    {
        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rawFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentRemovedEventArgsFileRawFile RawFile => LiveObject<AttachmentRemovedEventArgsFileRawFile>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets status, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusCode => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets validationMessages, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentRemovedEventArgsFileValidationMessages ValidationMessages => LiveObject<AttachmentRemovedEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentRemoved.response.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentRemoved.response")]
    public sealed class AttachmentRemovedEventArgsResponse : JsObject
    {
        /// <summary>Gets headers, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Headers => Property<string>();

        /// <summary>Gets readyState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ReadyState => Property<double>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> StatusCode => Property<double>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>();

        /// <summary>Gets withCredentials, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> WithCredentials => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as AttachmentClickEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AttachmentClickEventArgs")]
    public sealed class AttachmentClickEventArgs : JsObject
    {
        /// <summary>Specifies the event object associated with the click event args.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Represents the file that is intended to be previewed.</summary>
        public FileInfo File => LiveObject<FileInfo>(optional: true, nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadFailure.file.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadFailure.file")]
    public sealed class AttachmentUploadFailureEventArgsFile : JsObject
    {
        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rawFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentUploadFailureEventArgsFileRawFile RawFile => LiveObject<AttachmentUploadFailureEventArgsFileRawFile>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets status, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusCode => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets validationMessages, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentUploadFailureEventArgsFileValidationMessages ValidationMessages => LiveObject<AttachmentUploadFailureEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadFailure.response.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadFailure.response")]
    public sealed class AttachmentUploadFailureEventArgsResponse : JsObject
    {
        /// <summary>Gets headers, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Headers => Property<string>();

        /// <summary>Gets readyState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ReadyState => Property<double>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> StatusCode => Property<double>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>();

        /// <summary>Gets withCredentials, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> WithCredentials => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadSuccess.file.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadSuccess.file")]
    public sealed class AttachmentUploadSuccessEventArgsFile : JsObject
    {
        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rawFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentUploadSuccessEventArgsFileRawFile RawFile => LiveObject<AttachmentUploadSuccessEventArgsFileRawFile>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets status, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusCode => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets validationMessages, which EJ2 passes here at run time (seen by the probe).</summary>
        public AttachmentUploadSuccessEventArgsFileValidationMessages ValidationMessages => LiveObject<AttachmentUploadSuccessEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadSuccess.response.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadSuccess.response")]
    public sealed class AttachmentUploadSuccessEventArgsResponse : JsObject
    {
        /// <summary>Gets headers, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Headers => Property<string>();

        /// <summary>Gets readyState, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ReadyState => Property<double>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> StatusCode => Property<double>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>();

        /// <summary>Gets withCredentials, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> WithCredentials => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.BeforeUploadEventArgs.fileData.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "AIAssistView.BeforeUploadEventArgs.fileData")]
    public sealed class BeforeUploadEventArgsFileData : JsObject
    {
        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rawFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeUploadEventArgsFileDataRawFile RawFile => LiveObject<BeforeUploadEventArgsFileDataRawFile>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets status, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusCode => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets validationMessages, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeUploadEventArgsFileDataValidationMessages ValidationMessages => LiveObject<BeforeUploadEventArgsFileDataValidationMessages>();
    }

    /// <summary>Represents the event arguments for a toolbar item click event in the component.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ToolbarItemClickedEventArgs")]
    public sealed class ToolbarItemClickedEventArgs : JsObject
    {
        /// <summary>Specifies whether the click event should be cancelled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the index of the message data associated with the toolbar item click event.</summary>
        public Property<int> DataIndex => Property<int>(optional: true);

        /// <summary>Specifies the event object associated with the toolbar item click.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Specifies the toolbar item that was clicked.</summary>
        public ToolbarItemModel Item => LiveObject<ToolbarItemModel>(optional: true, nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ToolbarItem.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ToolbarItemModel")]
    public sealed class ToolbarItemModel : JsObject
    {
        /// <summary>Specifies the alignment of the toolbar item.</summary>
        public Property<FusionAIAssistViewItemAlign> Align => Property<FusionAIAssistViewItemAlign>(optional: true);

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
        public Property<FusionAIAssistViewItemType> Type => Property<FusionAIAssistViewItemType>(optional: true);

        /// <summary>Specifies whether the toolbar item is visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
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

    /// <summary>What EJ2 passes or holds as FileInfo.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "FileInfo")]
    public sealed class FileInfo : JsObject
    {
        /// <summary>Returns where the file selected from, to upload.</summary>
        public Property<string> FileSource => Property<string>(optional: true);

        /// <summary>Returns the unique upload file name ID.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Returns the input element mapped with file list item.</summary>
        public HTMLInputElement InputValue => LiveObject<HTMLInputElement>(name: "input", optional: true);

        /// <summary>Returns the respective file list item.</summary>
        public HTEle List => LiveObject<HTEle>(optional: true);

        /// <summary>Returns the upload file name.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the size of file in bytes.</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Returns the status of the file.</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Returns the current state of the file such as Failed, Canceled, Selected, Uploaded, or Uploading.</summary>
        public Property<string> StatusCode => Property<string>();

        /// <summary>Returns the MIME type of file as a string.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Returns the list of validation errors (if any).</summary>
        public ValidationMessages ValidationMessages => LiveObject<ValidationMessages>();
    }

    /// <summary>Interface for a class ButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ButtonSettingsModel")]
    public sealed class ButtonSettingsModel : JsObject
    {
        /// <summary>Specifies the text content to be displayed when the SpeechToText button is in the "start" state.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the CSS classes for the icon displayed on the SpeechToText button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the position of the icon relative to the button text content in the SpeechToText component.</summary>
        public Property<FusionAIAssistViewIconPosition> IconPosition => Property<FusionAIAssistViewIconPosition>(optional: true);

        /// <summary>Specifies whether the button should be styled as a primary action button in the SpeechToText component.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Specifies the text content to be displayed when the SpeechToText button is in the "stop" state.</summary>
        public Property<string> StopContent => Property<string>(optional: true);

        /// <summary>Specifies the CSS classes for the icon displayed when the SpeechToText button is in the "stop" state.</summary>
        public Property<string> StopIconCss => Property<string>(optional: true);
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
        public Property<FusionAIAssistViewSpeechToTextState> ListeningState => Property<FusionAIAssistViewSpeechToTextState>();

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
        public Property<FusionAIAssistViewSpeechToTextState> ListeningState => Property<FusionAIAssistViewSpeechToTextState>();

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
        public Property<FusionAIAssistViewTooltipPosition> Position => Property<FusionAIAssistViewTooltipPosition>(optional: true);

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

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentRemoved.file.rawFile.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentRemoved.file.rawFile")]
    public sealed class AttachmentRemovedEventArgsFileRawFile : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentRemoved.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentRemoved.file.validationMessages")]
    public sealed class AttachmentRemovedEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadFailure.file.rawFile.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadFailure.file.rawFile")]
    public sealed class AttachmentUploadFailureEventArgsFileRawFile : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadFailure.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadFailure.file.validationMessages")]
    public sealed class AttachmentUploadFailureEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadSuccess.file.rawFile.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadSuccess.file.rawFile")]
    public sealed class AttachmentUploadSuccessEventArgsFileRawFile : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.attachmentUploadSuccess.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView.attachmentUploadSuccess.file.validationMessages")]
    public sealed class AttachmentUploadSuccessEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.BeforeUploadEventArgs.fileData.rawFile.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "AIAssistView.BeforeUploadEventArgs.fileData.rawFile")]
    public sealed class BeforeUploadEventArgsFileDataRawFile : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as AIAssistView.BeforeUploadEventArgs.fileData.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "AIAssistView.BeforeUploadEventArgs.fileData.validationMessages")]
    public sealed class BeforeUploadEventArgsFileDataValidationMessages : JsObject
    {
    }

    /// <summary>The HTMLInputElement interface provides special properties and methods for manipulating the options, layout, and presentation of elements.</summary>
    [Mirrors("lib.dom", "HTMLInputElement")]
    public sealed class HTMLInputElement : JsObject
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

    /// <summary>What EJ2 passes or holds as ValidationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ValidationMessages")]
    public sealed class ValidationMessages : JsObject
    {
        /// <summary>Returns the maximum file size validation message, if selected file size is less than specified maxFileSize property.</summary>
        public Property<string> MaxSize => Property<string>(optional: true);

        /// <summary>Returns the minimum file size validation message, if selected file size is less than specified minFileSize property.</summary>
        public Property<string> MinSize => Property<string>(optional: true);
    }
}

/// <summary>Specifies the type of assist view.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionAIAssistViewAssistViewType>))]
public enum FusionAIAssistViewAssistViewType
{
    /// <summary>EJ2's Assist.</summary>
    [JsonStringEnumMemberName("Assist")]
    Assist,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,
}

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionAIAssistViewIconPosition>))]
public enum FusionAIAssistViewIconPosition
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionAIAssistViewItemAlign>))]
public enum FusionAIAssistViewItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionAIAssistViewItemType>))]
public enum FusionAIAssistViewItemType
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

/// <summary>Enum representing the operational states of the SpeechToText component.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionAIAssistViewSpeechToTextState>))]
public enum FusionAIAssistViewSpeechToTextState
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

/// <summary>Specifies the type of footer.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionAIAssistViewToolbarPosition>))]
public enum FusionAIAssistViewToolbarPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Inline.</summary>
    [JsonStringEnumMemberName("Inline")]
    Inline,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionAIAssistViewTooltipPosition>))]
public enum FusionAIAssistViewTooltipPosition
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
