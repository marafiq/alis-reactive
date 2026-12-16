using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A chat: EJ2's ChatUI, a conversation of messages a person reads and sends.
/// </summary>
[Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI")]
public sealed class FusionChatUI : FusionComponent
{
    /// <summary>Appends a new message to the end of the Chat UI conversation area.</summary>
    public void AddMessage(Arg<FusionChatUIMessageModel> message) => Method([message]);

    /// <summary>Appends a new message to the end of the Chat UI conversation area.</summary>
    public void AddMessage(Arg<string> message) => Method([message]);

    /// <summary>Fires when an attachment is removed.</summary>
    public Event<RemovingEventArgs> AttachmentRemoved => Event<RemovingEventArgs>();

    /// <summary>Specifies the configuration options for attachment handling.</summary>
    public FileAttachmentSettingsModel AttachmentSettings => LiveObject<FileAttachmentSettingsModel>(nullable: true);

    /// <summary>Fires when an attachment upload fails.</summary>
    public Event<FailureEventArgs> AttachmentUploadFailure => Event<FailureEventArgs>();

    /// <summary>Fires when an attachment is uploaded successfully.</summary>
    public Event<SuccessEventArgs> AttachmentUploadSuccess => Event<SuccessEventArgs>();

    /// <summary>Specifies whether the UI should automatically scroll to the bottom when a new message is added to the Chat UI component.</summary>
    public Property<bool> AutoScrollToBottom => Property<bool>();

    /// <summary>Fires before an attachment upload begins.</summary>
    public Event<BeforeUploadEventArgs> BeforeAttachmentUpload => Event<BeforeUploadEventArgs>();

    /// <summary>Specifies custom CSS classes for the Chat UI component.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Specifies the template for rendering the empty state of the Chat UI component.</summary>
    public WriteOnly<string> EmptyChatTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for rendering the empty state of the Chat UI component. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<EmptyChatTemplateArgs, string> EmptyChatTemplateCallback => Callback<EmptyChatTemplateArgs, string>(name: "emptyChatTemplate");

    /// <summary>Specifies whether the attachments is enabled in the Chat UI component.</summary>
    public Property<bool> EnableAttachments => Property<bool>();

    /// <summary>Enables the compact mode layout in the Chat UI component.</summary>
    public Property<bool> EnableCompactMode => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Sets focus for the input textarea in the Chat UI component.</summary>
    public void Focus() => Method();

    /// <summary>Specifies the template for the footer area in the Chat UI component.</summary>
    public WriteOnly<string> FooterTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for the footer area in the Chat UI component. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<FooterTemplateArgs, string> FooterTemplateCallback => Callback<FooterTemplateArgs, string>(name: "footerTemplate");

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Specifies the CSS class for the header icon in the Chat UI component.</summary>
    public Property<string> HeaderIconCss => Property<string>();

    /// <summary>Specifies the header text to be displayed in the Chat UI component.</summary>
    public Property<string> HeaderText => Property<string>();

    /// <summary>Specifies the header toolbar settings for the Chat UI component.</summary>
    public ToolbarSettingsModel HeaderToolbar => LiveObject<ToolbarSettingsModel>(nullable: true);

    /// <summary>Specifies the height of the Chat UI component.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the Chat UI component.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Enables on-demand loading of messages, typically triggered as the user scrolls through the chat history.</summary>
    public Property<bool> LoadOnDemand => Property<bool>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Triggered when a user selects a mention from the suggestion popup in the chat UI.</summary>
    public Event<MentionSelectEventArgs> MentionSelect => Event<MentionSelectEventArgs>();

    /// <summary>Specifies the character that triggers the.</summary>
    public Property<string> MentionTriggerChar => Property<string>();

    /// <summary>Specifies the list of users available for mention in the chat UI.</summary>
    public LiveObjects<UserModel> MentionUsers => LiveObjects<UserModel>(nullable: true);

    /// <summary>Event triggered when a message is about to be sent in the Chat UI component.</summary>
    public Event<MessageSendEventArgs> MessageSend => Event<MessageSendEventArgs>();

    /// <summary>Specifies the template for rendering individual messages in the Chat UI component.</summary>
    public WriteOnly<string> MessageTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for rendering individual messages in the Chat UI component. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<MessageTemplateArgs, string> MessageTemplateCallback => Callback<MessageTemplateArgs, string>(name: "messageTemplate");

    /// <summary>Specifies the settings for the message toolbar in the Chat UI component.</summary>
    public MessageToolbarSettingsModel MessageToolbarSettings => LiveObject<MessageToolbarSettingsModel>();

    /// <summary>Specifies a collection of messages within the Chat UI component.</summary>
    public LiveObjects<MessageModel> Messages => LiveObjects<MessageModel>(nullable: true);

    /// <summary>Specifies the placeholder text for the message input textarea in the Chat UI component.</summary>
    public Property<string> Placeholder => Property<string>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Scrolls to the last message in the conversation area of the Chat UI component.</summary>
    public void ScrollToBottom() => Method();

    /// <summary>Scrolls to a specific message in the Chat UI component based on the provided message ID.</summary>
    public void ScrollToMessage(Arg<string> messageId) => Method([messageId]);

    /// <summary>Specifies whether to show or hide footer in the Chat UI component.</summary>
    public Property<bool> ShowFooter => Property<bool>();

    /// <summary>Specifies whether the header is displayed in the Chat UI component.</summary>
    public Property<bool> ShowHeader => Property<bool>();

    /// <summary>Specifies whether time breaks are enabled for grouping chat messages by date.</summary>
    public Property<bool> ShowTimeBreak => Property<bool>();

    /// <summary>Specifies whether timestamps are displayed alongside each message in the Chat UI component.</summary>
    public Property<bool> ShowTimeStamp => Property<bool>();

    /// <summary>Specifies the template for rendering suggestion items in the Chat UI component.</summary>
    public WriteOnly<string> SuggestionTemplate => WriteOnly<string>();

    /// <summary>Specifies the template for rendering suggestion items in the Chat UI component. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<SuggestionTemplateArgs, string> SuggestionTemplateCallback => Callback<SuggestionTemplateArgs, string>(name: "suggestionTemplate");

    /// <summary>Specifies the list of message suggestions displayed above the input textarea in the Chat UI component.</summary>
    public Property<IReadOnlyList<string>?> Suggestions => Property<IReadOnlyList<string>?>();

    /// <summary>Defines a custom template for rendering time breaks in the Chat UI component.</summary>
    public WriteOnly<string> TimeBreakTemplate => WriteOnly<string>();

    /// <summary>Defines a custom template for rendering time breaks in the Chat UI component. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TimeBreakTemplateArgs, string> TimeBreakTemplateCallback => Callback<TimeBreakTemplateArgs, string>(name: "timeBreakTemplate");

    /// <summary>Specifies the format of the value that to be displayed in component.</summary>
    public Property<string> TimeStampFormat => Property<string>();

    /// <summary>Specifies a list of users who are currently typing in the chat.</summary>
    public LiveObjects<UserModel> TypingUsers => LiveObjects<UserModel>(nullable: true);

    /// <summary>Template for displaying users currently typing in the chat interface.</summary>
    public WriteOnly<string> TypingUsersTemplate => WriteOnly<string>();

    /// <summary>Template for displaying users currently typing in the chat interface. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TypingUsersTemplateArgs, string> TypingUsersTemplateCallback => Callback<TypingUsersTemplateArgs, string>(name: "typingUsersTemplate");

    /// <summary>Updates an existing message in the Chat UI component.</summary>
    public void UpdateMessage(Arg<FusionChatUIMessageModel> message, Arg<string> msgId) => Method([message, msgId]);

    /// <summary>Represents the current user interacting with the Chat UI.</summary>
    public UserModel User => LiveObject<UserModel>(nullable: true);

    /// <summary>Event triggered when the user is typing a message in the Chat UI component.</summary>
    public Event<TypingEventArgs> UserTyping => Event<TypingEventArgs>();

    /// <summary>Specifies the width of the Chat UI component.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the Chat UI component.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>What EJ2 passes or holds as RemovingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RemovingEventArgs")]
    public sealed class RemovingEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the list of files’ details that will be removed.</summary>
        public LiveObjects<FileInfo> FilesData => LiveObjects<FileInfo>();

        /// <summary>Defines whether the selected raw file send to server remove action.</summary>
        public Property<bool> PostRawFile => Property<bool>(optional: true);

        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>();

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemovingEventArgsFile File => LiveObject<RemovingEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemovingEventArgsResponse Response => LiveObject<RemovingEventArgsResponse>();
    }

    /// <summary>Interface for a class FileAttachmentSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "FileAttachmentSettingsModel")]
    public sealed class FileAttachmentSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed file types for attachments.</summary>
        public Property<string> AllowedFileTypes => Property<string>(optional: true);

        /// <summary>Specifies a custom template for rendering attachments in footer.</summary>
        public WriteOnly<string> AttachmentTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies whether drag and drop is enabled for attachments.</summary>
        public Property<bool> EnableDragAndDrop => Property<bool>(optional: true);

        /// <summary>Specifies the maximum file size (in bytes) for attachments.</summary>
        public Property<double> MaxFileSize => Property<double>(optional: true);

        /// <summary>Specifies the maximum number of attachments allowed per message.</summary>
        public Property<int> MaximumCount => Property<int>(optional: true);

        /// <summary>Specifies the path for storing and displaying images.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Specifies a custom template for rendering attachment previews.</summary>
        public WriteOnly<string> PreviewTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the URL to remove the files from the server.</summary>
        public Property<string> RemoveUrl => Property<string>(optional: true);

        /// <summary>Specifies the format in which the attachment will be saved.</summary>
        public Property<FusionChatUISaveFormat> SaveFormat => Property<FusionChatUISaveFormat>(optional: true);

        /// <summary>Specifies the URL to save the uploaded files.</summary>
        public Property<string> SaveUrl => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as FailureEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "FailureEventArgs")]
    public sealed class FailureEventArgs : JsObject
    {
        /// <summary>Returns the upload chunk index.</summary>
        public Property<int> ChunkIndex => Property<int>(optional: true);

        /// <summary>Returns the upload chunk size.</summary>
        public Property<double> ChunkSize => Property<double>(optional: true);

        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>(optional: true);

        /// <summary>Returns the details about upload file.</summary>
        public FileInfo File => LiveObject<FileInfo>(optional: true);

        /// <summary>Returns the upload event operation.</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Returns the upload event operation.</summary>
        public ResponseEventArgs Response => LiveObject<ResponseEventArgs>(optional: true);

        /// <summary>Returns the upload status.</summary>
        public Property<string> StatusText => Property<string>(optional: true);

        /// <summary>Returns the total chunk size.</summary>
        public Property<double> TotalChunk => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as SuccessEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SuccessEventArgs")]
    public sealed class SuccessEventArgs : JsObject
    {
        /// <summary>Returns the upload chunk index.</summary>
        public Property<int> ChunkIndex => Property<int>(optional: true);

        /// <summary>Returns the upload chunk size.</summary>
        public Property<double> ChunkSize => Property<double>(optional: true);

        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>(optional: true);

        /// <summary>Returns the details about upload file.</summary>
        public FileInfo File => LiveObject<FileInfo>(optional: true);

        /// <summary>Returns the upload event operation.</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Returns the upload event operation.</summary>
        public ResponseEventArgs Response => LiveObject<ResponseEventArgs>(optional: true);

        /// <summary>Returns the upload status.</summary>
        public Property<string> StatusText => Property<string>(optional: true);

        /// <summary>Returns the total chunk size.</summary>
        public Property<double> TotalChunk => Property<double>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>What EJ2 passes or holds as ChatUI.emptyChatTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.emptyChatTemplate")]
    public sealed class EmptyChatTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as ChatUI.footerTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.footerTemplate")]
    public sealed class FooterTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>Interface for a class ToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ToolbarSettingsModel")]
    public sealed class ToolbarSettingsModel : JsObject
    {
        /// <summary>Specifies the collection of toolbar items in the component.</summary>
        public LiveObjects<ToolbarItemModel> Items => LiveObjects<ToolbarItemModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as MentionSelectEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "MentionSelectEventArgs")]
    public sealed class MentionSelectEventArgs : JsObject
    {
        /// <summary>Specifies whether the default mention insertion behavior should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>The native event that triggered the mention selection.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Indicates whether the mention selection was triggered by user interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Returns the selected item data from the data source.</summary>
        public Property<TRow> ItemData<TRow>() => Property<TRow>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class User.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "UserModel")]
    public sealed class UserModel : JsObject
    {
        /// <summary>Defines the background color for the user's avatar in the Chat UI component.</summary>
        public Property<string> AvatarBgColor => Property<string>(optional: true);

        /// <summary>Specifies the URL of the user's avatar image.</summary>
        public Property<string> AvatarUrl => Property<string>(optional: true);

        /// <summary>Represents additional CSS classes to style the user's messages in the Chat UI component.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies the unique identifier for each user in the Chat UI component.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the CSS class for the status bar icon in the Chat UI component.</summary>
        public Property<string> StatusIconCss => Property<string>(optional: true);

        /// <summary>Represents the display name of the user in the Chat UI component.</summary>
        public Property<string> User => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as MessageSendEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "MessageSendEventArgs")]
    public sealed class MessageSendEventArgs : JsObject
    {
        /// <summary>Indicates whether the message sending action should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Represents the message that is intended to be sent.</summary>
        public MessageModel Message => LiveObject<MessageModel>(optional: true, nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ChatUI.messageTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.messageTemplate")]
    public sealed class MessageTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets message, which EJ2 passes here at run time (seen by the probe).</summary>
        public MessageTemplateArgsMessage Message => LiveObject<MessageTemplateArgsMessage>();
    }

    /// <summary>Interface for a class MessageToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "MessageToolbarSettingsModel")]
    public sealed class MessageToolbarSettingsModel : JsObject
    {
        /// <summary>Specifies the collection of toolbar items in the message toolbar of the Chat UI component.</summary>
        public LiveObjects<ToolbarItemModel> Items => LiveObjects<ToolbarItemModel>(optional: true, nullable: true);

        /// <summary>Specifies the width of the message toolbar in the Chat UI component.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the message toolbar in the Chat UI component.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class Message.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "MessageModel")]
    public sealed class MessageModel : JsObject
    {
        /// <summary>Specifies the list of files attached within the Chat UI.</summary>
        public FileInfo AttachedFile => LiveObject<FileInfo>(optional: true, nullable: true);

        /// <summary>Specifies the author of the message in the Chat UI component.</summary>
        public UserModel Author => LiveObject<UserModel>(optional: true, nullable: true);

        /// <summary>Specifies the unique identifier for each message sent in the Chat UI component.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies whether the message has been forwarded.</summary>
        public Property<bool> IsForwarded => Property<bool>(optional: true);

        /// <summary>Specifies whether the message is pinned.</summary>
        public Property<bool> IsPinned => Property<bool>(optional: true);

        /// <summary>Represents an array of users mentioned in the message.</summary>
        public LiveObjects<UserModel> MentionUsers => LiveObjects<UserModel>(optional: true);

        /// <summary>Specifies the reference to the original message when this message is a reply.</summary>
        public MessageReplyModel ReplyTo => LiveObject<MessageReplyModel>(optional: true, nullable: true);

        /// <summary>Specifies the status of the message in the Chat UI component.</summary>
        public MessageStatusModel Status => LiveObject<MessageStatusModel>(optional: true, nullable: true);

        /// <summary>Represents the content of the message sent by a user in the Chat UI component.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the timestamp of when the message was sent.</summary>
        public Property<DateTime> TimeStamp => Property<DateTime>(optional: true);

        /// <summary>Specifies the format of the timestamp for displaying the message's sending time.</summary>
        public Property<string> TimeStampFormat => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ChatUI.suggestionTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.suggestionTemplate")]
    public sealed class SuggestionTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets index, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets suggestion, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Suggestion => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as ChatUI.timeBreakTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.timeBreakTemplate")]
    public sealed class TimeBreakTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as ChatUI.typingUsersTemplate.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.typingUsersTemplate")]
    public sealed class TypingUsersTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);
    }

    /// <summary>What EJ2 passes or holds as TypingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "TypingEventArgs")]
    public sealed class TypingEventArgs : JsObject
    {
        /// <summary>Specifies the event object associated with the input event args.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Specifies the whether the user is typing in the chat UI component.</summary>
        public Property<bool> IsTyping => Property<bool>(optional: true);

        /// <summary>Represents the content of the message sent by a user in the Chat UI component.</summary>
        public Property<string> Message => Property<string>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Represents the current user in the Chat UI component.</summary>
        public UserModel User => LiveObject<UserModel>(optional: true, nullable: true);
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
        public HTMLElement List => LiveObject<HTMLElement>(optional: true);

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

    /// <summary>What EJ2 passes or holds as ChatUI.RemovingEventArgs.file.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ChatUI.RemovingEventArgs.file")]
    public sealed class RemovingEventArgsFile : JsObject
    {
        /// <summary>Gets fileSource, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FileSource => Property<string>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rawFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public BrowserFile RawFile => LiveObject<BrowserFile>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets status, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusCode => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets validationMessages, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemovingEventArgsFileValidationMessages ValidationMessages => LiveObject<RemovingEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as ChatUI.RemovingEventArgs.response.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ChatUI.RemovingEventArgs.response")]
    public sealed class RemovingEventArgsResponse : JsObject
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

    /// <summary>What EJ2 passes or holds as ResponseEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ResponseEventArgs")]
    public sealed class ResponseEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's headers.</summary>
        public Property<string> Headers => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's statusText.</summary>
        public Property<string> StatusText => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's withCredentials.</summary>
        public Property<bool> WithCredentials => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ChatUI.BeforeUploadEventArgs.fileData.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ChatUI.BeforeUploadEventArgs.fileData")]
    public sealed class BeforeUploadEventArgsFileData : JsObject
    {
        /// <summary>Gets fileSource, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FileSource => Property<string>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rawFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public BrowserFile RawFile => LiveObject<BrowserFile>();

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

    /// <summary>Interface for a class ToolbarItem.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ToolbarItemModel")]
    public sealed class ToolbarItemModel : JsObject
    {
        /// <summary>Specifies the alignment of the toolbar item.</summary>
        public Property<FusionChatUIItemAlign> Align => Property<FusionChatUIItemAlign>(optional: true);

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
        public Property<FusionChatUIItemType> Type => Property<FusionChatUIItemType>(optional: true);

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

    /// <summary>What EJ2 passes or holds as ChatUI.messageTemplate.message.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.messageTemplate.message")]
    public sealed class MessageTemplateArgsMessage : JsObject
    {
        /// <summary>Gets author, which EJ2 passes here at run time (seen by the probe).</summary>
        public MessageTemplateArgsMessageAuthor Author => LiveObject<MessageTemplateArgsMessageAuthor>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isForwarded, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsForwarded => Property<bool>();

        /// <summary>Gets replyTo, which EJ2 passes here at run time (seen by the probe).</summary>
        public MessageTemplateArgsMessageReplyTo ReplyTo => LiveObject<MessageTemplateArgsMessageReplyTo>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets timeStampFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TimeStampFormat => Property<string>();
    }

    /// <summary>Interface for a class MessageReply.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "MessageReplyModel")]
    public sealed class MessageReplyModel : JsObject
    {
        /// <summary>Represents the attached files of the message sent by a user in the Chat UI component.</summary>
        public FileInfo AttachedFile => LiveObject<FileInfo>(optional: true, nullable: true);

        /// <summary>Represents the mentioned Users of the message sent by the replied user in the Chat UI component.</summary>
        public LiveObjects<UserModel> MentionUsers => LiveObjects<UserModel>(optional: true);

        /// <summary>Represents the id of the message sent by the replied user in the Chat UI component.</summary>
        public Property<string> MessageID => Property<string>(optional: true);

        /// <summary>Represents the content of the message sent by a user in the Chat UI component.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the timestamp of when the replied message was sent.</summary>
        public Property<DateTime> Timestamp => Property<DateTime>(optional: true);

        /// <summary>Specifies the format of the timestamp for displaying the reply message's sending time.</summary>
        public Property<string> TimestampFormat => Property<string>(optional: true);

        /// <summary>Specifies the author of the message in the Chat UI component.</summary>
        public UserModel User => LiveObject<UserModel>(optional: true, nullable: true);
    }

    /// <summary>Interface for a class MessageStatus.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "MessageStatusModel")]
    public sealed class MessageStatusModel : JsObject
    {
        /// <summary>Specifies the icon CSS class for the message status shown in messages.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the text associated with the message status.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the tooltip text for the message status icon.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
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

    /// <summary>What EJ2 passes or holds as ChatUI.RemovingEventArgs.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ChatUI.RemovingEventArgs.file.validationMessages")]
    public sealed class RemovingEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ChatUI.BeforeUploadEventArgs.fileData.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ChatUI.BeforeUploadEventArgs.fileData.validationMessages")]
    public sealed class BeforeUploadEventArgsFileDataValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ChatUI.messageTemplate.message.author.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.messageTemplate.message.author")]
    public sealed class MessageTemplateArgsMessageAuthor : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ChatUI.messageTemplate.message.replyTo.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ChatUI.messageTemplate.message.replyTo")]
    public sealed class MessageTemplateArgsMessageReplyTo : JsObject
    {
    }
}

/// <summary>Interface for a class Message.</summary>
[Mirrors("@syncfusion/ej2-interactive-chat", "MessageModel")]
public sealed class FusionChatUIMessageModel
{
    /// <summary>Specifies the author of the message in the Chat UI component.</summary>
    [JsonPropertyName("author")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionChatUIUserModel? Author { get; init; }

    /// <summary>Specifies the unique identifier for each message sent in the Chat UI component.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies whether the message has been forwarded.</summary>
    [JsonPropertyName("isForwarded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsForwarded { get; init; }

    /// <summary>Specifies whether the message is pinned.</summary>
    [JsonPropertyName("isPinned")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsPinned { get; init; }

    /// <summary>Represents an array of users mentioned in the message.</summary>
    [JsonPropertyName("mentionUsers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionChatUIUserModel>? MentionUsers { get; init; }

    /// <summary>Specifies the reference to the original message when this message is a reply.</summary>
    [JsonPropertyName("replyTo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionChatUIMessageReplyModel? ReplyTo { get; init; }

    /// <summary>Specifies the status of the message in the Chat UI component.</summary>
    [JsonPropertyName("status")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionChatUIMessageStatusModel? Status { get; init; }

    /// <summary>Represents the content of the message sent by a user in the Chat UI component.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies the timestamp of when the message was sent.</summary>
    [JsonPropertyName("timeStamp")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? TimeStamp { get; init; }

    /// <summary>Specifies the format of the timestamp for displaying the message's sending time.</summary>
    [JsonPropertyName("timeStampFormat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TimeStampFormat { get; init; }
}

/// <summary>Interface for a class MessageReply.</summary>
[Mirrors("@syncfusion/ej2-interactive-chat", "MessageReplyModel")]
public sealed class FusionChatUIMessageReplyModel
{
    /// <summary>Represents the mentioned Users of the message sent by the replied user in the Chat UI component.</summary>
    [JsonPropertyName("mentionUsers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionChatUIUserModel>? MentionUsers { get; init; }

    /// <summary>Represents the id of the message sent by the replied user in the Chat UI component.</summary>
    [JsonPropertyName("messageID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MessageID { get; init; }

    /// <summary>Represents the content of the message sent by a user in the Chat UI component.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies the timestamp of when the replied message was sent.</summary>
    [JsonPropertyName("timestamp")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? Timestamp { get; init; }

    /// <summary>Specifies the format of the timestamp for displaying the reply message's sending time.</summary>
    [JsonPropertyName("timestampFormat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TimestampFormat { get; init; }

    /// <summary>Specifies the author of the message in the Chat UI component.</summary>
    [JsonPropertyName("user")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionChatUIUserModel? User { get; init; }
}

/// <summary>Interface for a class MessageStatus.</summary>
[Mirrors("@syncfusion/ej2-interactive-chat", "MessageStatusModel")]
public sealed class FusionChatUIMessageStatusModel
{
    /// <summary>Specifies the icon CSS class for the message status shown in messages.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the text associated with the message status.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies the tooltip text for the message status icon.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }
}

/// <summary>Interface for a class User.</summary>
[Mirrors("@syncfusion/ej2-interactive-chat", "UserModel")]
public sealed class FusionChatUIUserModel
{
    /// <summary>Defines the background color for the user's avatar in the Chat UI component.</summary>
    [JsonPropertyName("avatarBgColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AvatarBgColor { get; init; }

    /// <summary>Specifies the URL of the user's avatar image.</summary>
    [JsonPropertyName("avatarUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AvatarUrl { get; init; }

    /// <summary>Represents additional CSS classes to style the user's messages in the Chat UI component.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Specifies the unique identifier for each user in the Chat UI component.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the CSS class for the status bar icon in the Chat UI component.</summary>
    [JsonPropertyName("statusIconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StatusIconCss { get; init; }

    /// <summary>Represents the display name of the user in the Chat UI component.</summary>
    [JsonPropertyName("user")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? User { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionChatUIItemAlign>))]
public enum FusionChatUIItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionChatUIItemType>))]
public enum FusionChatUIItemType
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionChatUISaveFormat>))]
public enum FusionChatUISaveFormat
{
    /// <summary>EJ2's Base64.</summary>
    [JsonStringEnumMemberName("Base64")]
    Base64,

    /// <summary>EJ2's Blob.</summary>
    [JsonStringEnumMemberName("Blob")]
    Blob,
}
